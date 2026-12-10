using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Entities;

internal sealed class MockClass : Class, IEquatable<MockClass>
{
	private readonly int _mockSurfaceHash;
	private readonly Dictionary<Event, Event> _eventImplementations;
	private readonly Dictionary<Method, Method> _methodImplementations;
	private readonly Dictionary<Property, Property> _propertyImplementations;

	public MockClass(ITypeSymbol[] types, Compilation compilation, bool isDiscovered = false)
		: base(types[0], compilation.Assembly)
	{
		IAssemblySymbol sourceAssembly = compilation.Assembly;
		IsDiscovered = isDiscovered;
		IdentityKey = string.Join("|", types.Select(type =>
			type.ToDisplayString(IdentityFormat) + "@" + string.Join(",", GetAssemblyNames(type))));
		AdditionalImplementations = new EquatableArray<Class>(
			types.Skip(1).Select(x => new Class(x, sourceAssembly)).ToArray());
		HasMemberRequiredByCombination = InterfaceImplementations.FindMemberRequiredByCombination(types,
			member => Helpers.HasNonPublicPart(member) || Helpers.HasPointerInSignature(member)) is not null;

		(EquatableArray<ImplementedMember<Method>> implementedMethods,
			EquatableArray<ImplementedMember<Property>> implementedProperties,
			EquatableArray<ImplementedMember<Event>> implementedEvents) =
			ResolveImplementedMembers(types, sourceAssembly);
		ImplementedMethods = implementedMethods;
		ImplementedProperties = implementedProperties;
		ImplementedEvents = implementedEvents;
		_methodImplementations = BuildLookup(ImplementedMethods, Method.EqualityComparer);
		_propertyImplementations = BuildLookup(ImplementedProperties, Property.EqualityComparer);
		_eventImplementations = BuildLookup(ImplementedEvents, Event.EqualityComparer);

		HiddenBaseInterfaces = IsInterface
			? new EquatableArray<Class>(GetHiddenBaseInterfaces(types[0])
				.Select(x => new Class(x, sourceAssembly)).ToArray())
			: new EquatableArray<Class>([]);

		if (!IsInterface && types[0] is INamedTypeSymbol namedTypeSymbol)
		{
			IMethodSymbol[] constructors = MockGeneratorHelpers.GetMockConstructors(namedTypeSymbol, sourceAssembly);
			Constructors = new EquatableArray<Method>(constructors.Select(x => new Method(x, alreadyDefinedMethods: null, sourceAssembly)).ToArray());
			(int? withoutArguments, int? withDependencies) =
				MockGeneratorHelpers.SelectMockConstructor(constructors, compilation);
			ConstructorWithoutArguments = withoutArguments;
			if (namedTypeSymbol.TypeKind == TypeKind.Class && withDependencies is { } dependencyConstructor)
			{
				ConstructorWithDependencies = dependencyConstructor;
				ConstructorDependencies = new EquatableArray<ConstructorDependency>(
					MockGeneratorHelpers.GetConstructorDependencies(constructors[dependencyConstructor], compilation));
			}

			if (namedTypeSymbol.DelegateInvokeMethod is not null)
			{
				Delegate = new Method(namedTypeSymbol.DelegateInvokeMethod, alreadyDefinedMethods: null, sourceAssembly);
			}
		}

		IsAutoMockable = types.Length == 1 && MockGeneratorHelpers.IsAutoMockable(types[0]);
		FrameworkNamespace = IsAutoMockable ? MockGeneratorHelpers.GetFrameworkNamespace(types[0]) : null;

		_mockSurfaceHash = ComputeMockSurfaceHash();
	}

	/// <summary>
	///     Whether the combined types re-abstract a non-public member or one with a pointer type, or inherit two default
	///     implementations of it, while each interface that inherits it keeps a default implementation on its own.
	///     The combination mock cannot implement such a member, so it is not generated.
	/// </summary>
	public bool HasMemberRequiredByCombination { get; }

	/// <summary>
	///     Whether this mock can be returned as an auto-mock (see <see cref="Type.IsAutoMockable" />).
	/// </summary>
	public bool IsAutoMockable { get; }

	/// <summary>
	///     The namespace of an auto-mockable mock in a framework namespace, which is only auto-mocked when it is included.
	/// </summary>
	public string? FrameworkNamespace { get; }

	/// <summary>
	///     Whether the generator found this mock as the return type of another mock, for auto-mocking, instead of in a
	///     <c>CreateMock</c> call.
	/// </summary>
	public bool IsDiscovered { get; }

	/// <summary>
	///     The mocked types without nullable annotations and tuple element names, so that two spellings of the same
	///     runtime type share one mock, together with their assemblies, so that types with the same name from
	///     extern-aliased assemblies do not.
	/// </summary>
	public string IdentityKey { get; }

	private static readonly SymbolDisplayFormat IdentityFormat = new(
		SymbolDisplayGlobalNamespaceStyle.Included,
		SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
		SymbolDisplayGenericsOptions.IncludeTypeParameters,
		miscellaneousOptions: SymbolDisplayMiscellaneousOptions.ExpandValueTuple);

	private static IEnumerable<string?> GetAssemblyNames(ITypeSymbol type)
		=> type switch
		{
			IArrayTypeSymbol array => GetAssemblyNames(array.ElementType),
			INamedTypeSymbol named => [named.ContainingAssembly?.Identity.Name, ..named.TypeArguments.SelectMany(GetAssemblyNames),],
			_ => [],
		};

	public Method? Delegate { get; }

	public EquatableArray<Method>? Constructors { get; }

	/// <summary>
	///     The index in <see cref="Constructors" /> of the constructor that <c>CreateMock()</c> calls without
	///     constructor parameters, or <see langword="null" /> when every constructor needs arguments.
	/// </summary>
	public int? ConstructorWithoutArguments { get; }

	/// <summary>
	///     The index in <see cref="Constructors" /> of the constructor that <c>CreateMock()</c> fills with
	///     <see cref="ConstructorDependencies" /> when no constructor can be called without arguments.
	/// </summary>
	public int? ConstructorWithDependencies { get; }

	/// <summary>
	///     How <c>CreateMock()</c> fills each parameter of the <see cref="ConstructorWithDependencies" />.
	/// </summary>
	public EquatableArray<ConstructorDependency>? ConstructorDependencies { get; }

	public EquatableArray<Class> AdditionalImplementations { get; }

	/// <summary>
	///     Members of the <see cref="AdditionalImplementations" /> (and of their base interfaces) that the
	///     mocked class already implements, each paired with the implementing class member. Such a member
	///     is not really additional, so its interface surface is rebased onto the class member that
	///     implements it (see <see cref="Class.RebaseOnto" />).
	/// </summary>
	public EquatableArray<ImplementedMember<Method>> ImplementedMethods { get; }

	/// <inheritdoc cref="ImplementedMethods" />
	public EquatableArray<ImplementedMember<Property>> ImplementedProperties { get; }

	/// <inheritdoc cref="ImplementedMethods" />
	public EquatableArray<ImplementedMember<Event>> ImplementedEvents { get; }

	/// <summary>
	///     True when the mocked class implements at least one member of an additional interface, i.e. when
	///     <see cref="Class.RebaseOnto" /> has anything to do.
	/// </summary>
	public bool HasImplementedMembers
		=> ImplementedMethods.Count > 0 || ImplementedProperties.Count > 0 || ImplementedEvents.Count > 0;

	/// <summary>
	///     Base interfaces whose members are hidden (via <see langword="new" />) by the mocked
	///     interface. Their setup/verify surfaces are generated and implemented so the hidden slots are
	///     reachable through <c>.Mock.As&lt;TBase&gt;()</c>. Distinct from
	///     <see cref="AdditionalImplementations" /> (the user's explicit <c>Implementing&lt;T&gt;()</c>).
	/// </summary>
	public EquatableArray<Class> HiddenBaseInterfaces { get; }

	/// <summary>
	///     MockClass equality is keyed on <see cref="Class.ClassFullName" /> plus a content-derived
	///     hash that folds the base surface together with the mock-only fields
	///     (<see cref="AdditionalImplementations" />, <see cref="ImplementedMethods" /> and its property and
	///     event counterparts, <see cref="HiddenBaseInterfaces" />, <see cref="Constructors" />,
	///     <see cref="Delegate" />). Two mocks of the same root with different additional interfaces,
	///     different constructor surfaces, or different delegate signatures must hash apart so Roslyn's
	///     incremental cache invalidates when any of those change.
	///     <para />
	///     The implemented-member pairings carry their own weight here: adding <c>: IFoo</c> to a class
	///     whose existing virtual members already satisfy <c>IFoo</c> leaves the base surface hash
	///     untouched, and without the pairings in the hash the combination mock's generated source would
	///     go stale.
	/// </summary>
	public bool Equals(MockClass? other)
		=> ReferenceEquals(this, other) ||
		   (other is not null &&
		    _mockSurfaceHash == other._mockSurfaceHash &&
		    IsDiscovered == other.IsDiscovered &&
		    IsAutoMockable == other.IsAutoMockable &&
		    string.Equals(ClassFullName, other.ClassFullName, StringComparison.Ordinal));

	public override bool Equals(Class? other) => other is MockClass mc && Equals(mc);

	public override bool Equals(object? obj) => Equals(obj as MockClass);

	public override int GetHashCode() => _mockSurfaceHash;

	/// <summary>
	///     The member of the mocked class that implements <paramref name="interfaceMember" />, or
	///     <see langword="null" /> when the mocked class does not implement it.
	/// </summary>
	/// <remarks>
	///     The returned member is the implementation as declared. It is not necessarily part of the mock's
	///     surface - a non-virtual or otherwise unreachable implementation is reported here too, so callers
	///     must still look it up in the surface they intend to address.
	/// </remarks>
	internal Method? FindImplementation(Method interfaceMember)
		=> _methodImplementations.TryGetValue(interfaceMember, out Method? implementation)
			? implementation
			: null;

	/// <inheritdoc cref="FindImplementation(Method)" />
	internal Property? FindImplementation(Property interfaceMember)
		=> _propertyImplementations.TryGetValue(interfaceMember, out Property? implementation)
			? implementation
			: null;

	/// <inheritdoc cref="FindImplementation(Method)" />
	internal Event? FindImplementation(Event interfaceMember)
		=> _eventImplementations.TryGetValue(interfaceMember, out Event? implementation)
			? implementation
			: null;

	/// <remarks>
	///     Keyed by the member's identity comparer (name, containing type, parameters) rather than by
	///     record equality: the interface member reached through <see cref="Class.InheritedTypes" /> can
	///     carry flags the freshly built key does not, and those flags do not change which member it is.
	/// </remarks>
	private static Dictionary<TMember, TMember> BuildLookup<TMember>(
		EquatableArray<ImplementedMember<TMember>> members, IEqualityComparer<TMember> comparer)
		where TMember : notnull
	{
		Dictionary<TMember, TMember> lookup = new(comparer);
		foreach (ImplementedMember<TMember> member in members)
		{
			lookup[member.InterfaceMember] = member.ClassMember;
		}

		return lookup;
	}

	/// <summary>
	///     Pairs every member of the additional interfaces - and of their base interfaces - with the member
	///     of the mocked class that implements it.
	/// </summary>
	/// <remarks>
	///     Asking Roslyn instead of matching signatures keeps the pairing exact: it is unaffected by
	///     nullability annotations, renamed generic type parameters and covariant returns, and it never
	///     pairs two members that merely look alike. Interface mocks and mocks without additional
	///     interfaces pair nothing - an interface's inherited member already carries its declaring
	///     interface as its containing type on both surfaces, so there is nothing to rebase.
	/// </remarks>
	private static (EquatableArray<ImplementedMember<Method>> Methods,
		EquatableArray<ImplementedMember<Property>> Properties,
		EquatableArray<ImplementedMember<Event>> Events) ResolveImplementedMembers(
			ITypeSymbol[] types, IAssemblySymbol sourceAssembly)
	{
		List<ImplementedMember<Method>> methods = new();
		List<ImplementedMember<Property>> properties = new();
		List<ImplementedMember<Event>> events = new();
		if (types.Length > 1 && types[0].TypeKind != TypeKind.Interface)
		{
			HashSet<INamedTypeSymbol> visited = new(SymbolEqualityComparer.Default);
			foreach (INamedTypeSymbol @interface in types.Skip(1).SelectMany(EnumerateInterfaces))
			{
				if (!visited.Add(@interface))
				{
					continue;
				}

				foreach (ISymbol member in @interface.GetMembers())
				{
					if (member.IsStatic ||
					    types[0].FindImplementationForInterfaceMember(member) is not { } implementation)
					{
						continue;
					}

					switch (member)
					{
						case IMethodSymbol { MethodKind: MethodKind.Ordinary, } interfaceMethod
							when implementation is IMethodSymbol classMethod:
							methods.Add(new ImplementedMember<Method>(
								new Method(interfaceMethod, alreadyDefinedMethods: null, sourceAssembly),
								new Method(classMethod, alreadyDefinedMethods: null, sourceAssembly)));
							break;
						case IPropertySymbol interfaceProperty
							when implementation is IPropertySymbol classProperty:
							properties.Add(new ImplementedMember<Property>(
								new Property(interfaceProperty, alreadyDefinedProperties: null, sourceAssembly),
								new Property(classProperty, alreadyDefinedProperties: null, sourceAssembly)));
							break;
						case IEventSymbol
							{
								Type: INamedTypeSymbol { DelegateInvokeMethod: { } interfaceInvoke, },
							} interfaceEvent
							when implementation is IEventSymbol
							{
								Type: INamedTypeSymbol { DelegateInvokeMethod: { } classInvoke, },
							} classEvent:
							events.Add(new ImplementedMember<Event>(
								new Event(interfaceEvent, interfaceInvoke, alreadyDefinedEvents: null, sourceAssembly),
								new Event(classEvent, classInvoke, alreadyDefinedEvents: null, sourceAssembly)));
							break;
					}
				}
			}
		}

		return (new EquatableArray<ImplementedMember<Method>>(methods.ToArray()),
			new EquatableArray<ImplementedMember<Property>>(properties.ToArray()),
			new EquatableArray<ImplementedMember<Event>>(events.ToArray()));
	}

	private static IEnumerable<INamedTypeSymbol> EnumerateInterfaces(ITypeSymbol type)
	{
		if (type is INamedTypeSymbol namedType)
		{
			yield return namedType;
		}

		foreach (INamedTypeSymbol baseInterface in type.AllInterfaces)
		{
			yield return baseInterface;
		}
	}

	/// <inheritdoc />
	internal override bool HasAdapterOf(MockAdapterFeatures features)
		=> base.HasAdapterOf(features) ||
		   AdditionalImplementations.Any(implementation => implementation.HasAdapterOf(features)) ||
		   HiddenBaseInterfaces.Any(hiddenBaseInterface => hiddenBaseInterface.HasAdapterOf(features));

	/// <inheritdoc />
	private protected override Class CopyWithoutAdapters(MockAdapterFeatures features)
		=> new MockClass(this, features);

	/// <summary>
	///     Copies the <paramref name="original" /> without the adapters of the <paramref name="features" />, also in its
	///     <see cref="AdditionalImplementations" /> and <see cref="HiddenBaseInterfaces" />.
	/// </summary>
	private MockClass(MockClass original, MockAdapterFeatures features)
		: base(original, features)
	{
		IsAutoMockable = original.IsAutoMockable;
		HasMemberRequiredByCombination = original.HasMemberRequiredByCombination;
		FrameworkNamespace = original.FrameworkNamespace;
		IsDiscovered = original.IsDiscovered;
		IdentityKey = original.IdentityKey;
		Delegate = original.Delegate;
		Constructors = original.Constructors;
		ConstructorWithoutArguments = original.ConstructorWithoutArguments;
		ConstructorWithDependencies = original.ConstructorWithDependencies;
		ConstructorDependencies = original.ConstructorDependencies;
		ImplementedMethods = original.ImplementedMethods;
		ImplementedProperties = original.ImplementedProperties;
		ImplementedEvents = original.ImplementedEvents;
		_methodImplementations = original._methodImplementations;
		_propertyImplementations = original._propertyImplementations;
		_eventImplementations = original._eventImplementations;
		AdditionalImplementations = new EquatableArray<Class>(original.AdditionalImplementations
			.Select(implementation => implementation.WithoutAdapters(features)).ToArray());
		HiddenBaseInterfaces = new EquatableArray<Class>(original.HiddenBaseInterfaces
			.Select(hiddenBaseInterface => hiddenBaseInterface.WithoutAdapters(features)).ToArray());
		_mockSurfaceHash = ComputeMockSurfaceHash();
	}

	public IEnumerable<Class> AllImplementations()
	{
		yield return this;
		foreach (Class additionalImplementation in AdditionalImplementations)
		{
			yield return additionalImplementation;
		}

		foreach (Class hiddenBaseInterface in HiddenBaseInterfaces)
		{
			yield return hiddenBaseInterface;
		}
	}

	private int ComputeMockSurfaceHash()
	{
		int hash = base.GetHashCode();
		hash = unchecked((hash * 17) + AdditionalImplementations.GetHashCode());
		hash = unchecked((hash * 17) + ImplementedMethods.GetHashCode());
		hash = unchecked((hash * 17) + ImplementedProperties.GetHashCode());
		hash = unchecked((hash * 17) + ImplementedEvents.GetHashCode());
		hash = unchecked((hash * 17) + HiddenBaseInterfaces.GetHashCode());
		hash = unchecked((hash * 17) + (HasMemberRequiredByCombination ? 1 : 0));
		if (Constructors is { } constructors)
		{
			hash = unchecked((hash * 17) + constructors.GetHashCode());
			hash = unchecked((hash * 17) + (ConstructorWithoutArguments ?? -1));
			hash = unchecked((hash * 17) + (ConstructorWithDependencies ?? -1));
			hash = unchecked((hash * 17) + (ConstructorDependencies?.GetHashCode() ?? 0));
		}

		if (Delegate is { } @delegate)
		{
			hash = unchecked((hash * 17) + @delegate.GetHashCode());
		}

		return hash;
	}

	/// <summary>
	///     Base interfaces of <paramref name="type" /> that declare a member which a more-derived
	///     interface in the hierarchy hides (a <see langword="new" /> member with a matching signature or of
	///     another kind with the same name), or which a sibling interface declares with the same signature
	///     or name (also when they differ only in nullable annotations), or with the same setup and verify members
	///     (see <see cref="Method.HasSameSurface(Method)" />). Such a member is a separate
	///     interface slot, so its setup/verify surface must be generated explicitly. Ordinary inheritance
	///     without a collision returns nothing.
	/// </summary>
	private static IEnumerable<INamedTypeSymbol> GetHiddenBaseInterfaces(ITypeSymbol type)
	{
		ImmutableArray<INamedTypeSymbol> allInterfaces = type.AllInterfaces;
		foreach (INamedTypeSymbol baseInterface in allInterfaces)
		{
			if (baseInterface.GetMembers().Any(member => member.IsStatic))
			{
				continue;
			}

			bool hasHiddenMember = false;
			foreach (ISymbol baseMember in baseInterface.GetMembers())
			{
				if (!IsHidableMember(baseMember))
				{
					continue;
				}

				if (HidesMember(type, baseMember) ||
				    allInterfaces.Any(other =>
					    !SymbolEqualityComparer.Default.Equals(other, baseInterface) &&
					    !baseInterface.AllInterfaces.Contains(other, SymbolEqualityComparer.Default) &&
					    HidesMember(other, baseMember)))
				{
					hasHiddenMember = true;
					break;
				}
			}

			if (hasHiddenMember)
			{
				yield return baseInterface;
			}
		}
	}

	private static bool HidesMember(ITypeSymbol hidingType, ISymbol baseMember)
		=> hidingType.GetMembers(baseMember.Name)
			   .Any(candidate => !SymbolEqualityComparer.Default.Equals(candidate.ContainingType, baseMember.ContainingType) &&
			                     (SignatureMatches(candidate, baseMember, distinguishRefKinds: false) ||
			                      SurfaceMatches(candidate, baseMember) ||
			                      (candidate.Kind != baseMember.Kind && IsHidableMember(candidate)))) ||
		   (baseMember is IPropertySymbol { IsIndexer: true, }
			   ? hidingType.GetMembers(IndexerName).Any(IsHidableMember)
			   : string.Equals(baseMember.Name, IndexerName, StringComparison.Ordinal) &&
			     hidingType.GetMembers().Any(candidate => candidate is IPropertySymbol { IsIndexer: true, }));

	private static bool IsHidableMember(ISymbol member)
		=> member switch
		{
			IMethodSymbol { MethodKind: MethodKind.Ordinary, } => true,
			IPropertySymbol => true,
			IEventSymbol => true,
			_ => false,
		};
}

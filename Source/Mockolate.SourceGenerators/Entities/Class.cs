using System.Collections.Immutable;
using System.Diagnostics;
using System.Text;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Entities;

[DebuggerDisplay("{DisplayString}")]
internal class Class : IEquatable<Class>
{
	/// <summary>
	///     The name under which the mock declares every indexer, so that a member with this name clashes with it (CS0102).
	/// </summary>
	internal const string IndexerName = "Item";

	private readonly int _surfaceHash;
	private List<Event>? _allEvents;
	private List<Method>? _allMethods;
	private List<Property>? _allProperties;
	private string? _classNameWithoutDots;
	private HashSet<string>? _accessibleMemberNames;
	private HashSet<string>? _implicitMemberNames;
	private HashSet<string>? _reservedNames;
	private HashSet<string>? _setupMemberNames;

#pragma warning disable S107 // Methods should not have too many parameters
	public Class(ITypeSymbol type,
		IAssemblySymbol sourceAssembly,
		List<Method>? alreadyDefinedMethods = null,
		List<Property>? alreadyDefinedProperties = null,
		List<Event>? alreadyDefinedEvents = null,
		List<Method>? exceptMethods = null,
		List<Property>? exceptProperties = null,
		List<Event>? exceptEvents = null,
		List<Property>? filledProperties = null,
		ITypeSymbol? mockedType = null)
#pragma warning restore S107
	{
		bool isMockedType = mockedType is null;
		mockedType ??= type;
		ClassFullName = type.ToQualifiedDisplayString(Helpers.TypeDisplayFormat);
		ClassName = GetTypeName(type);
		DisplayString = GetTypeFullName(type);

		INamedTypeSymbol? containingType = type.ContainingType;
		if (containingType is not null)
		{
			List<string> ancestors = new();
			while (containingType is not null)
			{
				ancestors.Add(containingType.Name);
				containingType = containingType.ContainingType;
			}

			StringBuilder nameBuilder = new();
			for (int i = ancestors.Count - 1; i >= 0; i--)
			{
				nameBuilder.Append(ancestors[i]).Append('.');
			}

			nameBuilder.Append(ClassName);
			ClassName = nameBuilder.ToString();
		}

		XmlDocReference = Helpers.ToXmlDocReference(type.OriginalDefinition.ToCref(), type.ToCref());

		IsInterface = type.TypeKind == TypeKind.Interface;

		// See IsClosedOverMultiDimensionalArray for the runtime limitation on .NET 10 and later.
		IsClosedOverMultiDimensionalArray = isMockedType && IsInterface && ContainsMultiDimensionalArray(type);
		HasRequiredMembers = ComputeHasRequiredMembers(type);

		ImmutableArray<ISymbol> members = type.GetMembers();
		InterfaceImplementations? interfaceImplementations = IsInterface ? new InterfaceImplementations(mockedType) : null;

		List<Method> methodIncludes = new();
		List<Property> propertyIncludes = new();
		List<Event> eventIncludes = new();
		List<Method> methodExceptCandidates = new();
		List<Property> propertyExceptCandidates = new();
		List<Event> eventExceptCandidates = new();
		List<Property> propertyFilledCandidates = new();

		foreach (ISymbol member in members)
		{
			if (FindPartlyReachableFilledSlot(member, sourceAssembly) is { } partlyReachableSlot)
			{
				propertyFilledCandidates.Add(new Property(partlyReachableSlot, alreadyDefinedProperties: null, sourceAssembly));
			}

			// An interface implementation of a slot that the mock must still implement (a diamond) leaves it required.
			if (!FillsInaccessibleBaseSlot(member, sourceAssembly) ||
			    (interfaceImplementations is not null &&
			     EnumerateFilledSlots(member).Any(interfaceImplementations.IsRequired)))
			{
				continue;
			}

			switch (member)
			{
				case IMethodSymbol methodSymbol:
					methodExceptCandidates.Add(new Method(methodSymbol, alreadyDefinedMethods: null, sourceAssembly));
					break;
				case IPropertySymbol propertySymbol:
					propertyExceptCandidates.Add(new Property(propertySymbol, alreadyDefinedProperties: null, sourceAssembly));
					break;
				case IEventSymbol { Type: INamedTypeSymbol { DelegateInvokeMethod: { } eventInvoke, }, } eventSymbol:
					eventExceptCandidates.Add(new Event(eventSymbol, eventInvoke, alreadyDefinedEvents: null, sourceAssembly));
					break;
			}
		}

		foreach (ISymbol member in members)
		{
			foreach (ISymbol hidden in FindHiddenBaseOverridablesOfOtherKind(member, type, sourceAssembly))
			{
				switch (hidden)
				{
					case IMethodSymbol hiddenMethod:
						methodExceptCandidates.Add(new Method(hiddenMethod, alreadyDefinedMethods: null, sourceAssembly));
						break;
					case IPropertySymbol hiddenProperty:
						propertyExceptCandidates.Add(new Property(hiddenProperty, alreadyDefinedProperties: null, sourceAssembly));
						break;
					case IEventSymbol { Type: INamedTypeSymbol { DelegateInvokeMethod: { } hiddenInvoke, }, } hiddenEvent:
						eventExceptCandidates.Add(new Event(hiddenEvent, hiddenInvoke, alreadyDefinedEvents: null, sourceAssembly));
						break;
				}
			}

			// An explicit implementation in an interface is not a member of the mock, and it neither seals nor hides
			// the member it implements: the mock implements that member through its declaration.
			if (IsInterface && InterfaceImplementations.IsExplicitImplementation(member))
			{
				continue;
			}

			switch (member)
			{
				case IMethodSymbol methodSymbol when methodSymbol.MethodKind is MethodKind.Ordinary:
					{
						if (!methodSymbol.IsSealed && (IsInterface || methodSymbol.IsVirtual || methodSymbol.IsAbstract) &&
						    ShouldIncludeMember(methodSymbol))
						{
							Method method = new(methodSymbol, alreadyDefinedMethods, sourceAssembly)
							{
								IsAbstract = IsRequired(methodSymbol),
							};
							if (IsNameTakenByOtherKind(method.Name, methods: null, alreadyDefinedProperties, alreadyDefinedEvents))
							{
								method = method with { ExplicitImplementation = method.ContainingType, };
							}

							if (CanBeDeclaredInMock(method.ExplicitImplementation))
							{
								methodIncludes.Add(method);
							}
						}

						if (methodSymbol.IsSealed || HidesBaseOverridable(methodSymbol, type))
						{
							methodExceptCandidates.Add(new Method(methodSymbol, alreadyDefinedMethods: null, sourceAssembly));
						}

						break;
					}

				case IPropertySymbol propertySymbol:
					{
						if (!propertySymbol.IsSealed && (IsInterface || propertySymbol.IsVirtual || propertySymbol.IsAbstract) &&
						    ShouldIncludeMember(propertySymbol))
						{
							Property property = new(propertySymbol, alreadyDefinedProperties, sourceAssembly)
							{
								IsAbstract = IsRequired(propertySymbol),
							};
							if (IsNameTakenByOtherKind(property.IsIndexer ? IndexerName : property.Name, alreadyDefinedMethods,
								    alreadyDefinedProperties?.FindAll(other => other.IsIndexer != property.IsIndexer),
								    alreadyDefinedEvents))
							{
								property = property with { ExplicitImplementation = property.ContainingType, };
							}

							if (CanBeDeclaredInMock(property.ExplicitImplementation))
							{
								propertyIncludes.Add(property);
							}
						}

						if (propertySymbol.IsSealed || HidesBaseOverridable(propertySymbol, type))
						{
							propertyExceptCandidates.Add(new Property(propertySymbol, alreadyDefinedProperties: null, sourceAssembly));
						}

						break;
					}

				case IEventSymbol eventSymbol:
					{
						IMethodSymbol? invoke = (eventSymbol.Type as INamedTypeSymbol)?.DelegateInvokeMethod;
						if (invoke is null)
						{
							break;
						}

						if (!eventSymbol.IsSealed && (IsInterface || eventSymbol.IsVirtual || eventSymbol.IsAbstract) &&
						    ShouldIncludeMember(eventSymbol))
						{
							Event @event = new(eventSymbol, invoke, alreadyDefinedEvents, sourceAssembly)
							{
								IsAbstract = IsRequired(eventSymbol),
							};
							if (IsNameTakenByOtherKind(@event.Name, alreadyDefinedMethods, alreadyDefinedProperties, events: null))
							{
								@event = @event with { ExplicitImplementation = @event.ContainingType, };
							}

							if (CanBeDeclaredInMock(@event.ExplicitImplementation))
							{
								eventIncludes.Add(@event);
							}
						}

						if (eventSymbol.IsSealed || HidesBaseOverridable(eventSymbol, type))
						{
							eventExceptCandidates.Add(new Event(eventSymbol, invoke, alreadyDefinedEvents: null, sourceAssembly));
						}

						break;
					}
			}
		}

		List<Method> methods = ToListExcept(DistinctList(methodIncludes), exceptMethods, Method.ContainingTypeIndependentEqualityComparer);
		ShareSurfaceOfOverloads(methods);
		Methods = new EquatableArray<Method>(methods.ToArray());

		List<Property> properties = ToListExcept(DistinctList(propertyIncludes), exceptProperties, Property.ContainingTypeIndependentEqualityComparer);
		Properties = new EquatableArray<Property>(properties.ToArray());

		List<Event> events = ToListExcept(DistinctList(eventIncludes), exceptEvents, Event.ContainingTypeIndependentEqualityComparer);
		Events = new EquatableArray<Event>(events.ToArray());

		exceptProperties ??= new List<Property>();
		exceptProperties.AddRange(DistinctList(propertyExceptCandidates));

		exceptMethods ??= new List<Method>();
		exceptMethods.AddRange(DistinctList(methodExceptCandidates));

		exceptEvents ??= new List<Event>();
		exceptEvents.AddRange(DistinctList(eventExceptCandidates));

		filledProperties ??= new List<Property>();
		filledProperties.AddRange(DistinctList(propertyFilledCandidates));

		InheritedTypes = new EquatableArray<Class>(
			GetInheritedTypes(type).Select(t
					=> new Class(t, sourceAssembly, methods, properties, events, exceptMethods, exceptProperties,
						exceptEvents, filledProperties, mockedType))
				.ToArray());

		ReservedNames = ComputeReservedNames(type);
		(MemberNames, AccessibleMemberNames) = ComputeMemberNames(type, sourceAssembly);

		// The mock names the mocked type and every interface it implements, which a pointer type as type argument
		// only allows in an unsafe context; a base class is only named through the mocked type.
		HasInaccessibleRequiredMember = ComputeHasInaccessibleRequiredMember(filledProperties) ||
		                                ((isMockedType || IsInterface) && Helpers.UsesPointerType(type)) ||
		                                InheritedTypes.Any(inherited => inherited.HasInaccessibleRequiredMember);

		// The emitters only read the adapters of the mocked type, not of the types it inherits from.
		Adapters = new EquatableArray<MockAdapterBinding>(isMockedType
			? GetAdapterBindings(type, sourceAssembly).ToArray()
			: []);

		_surfaceHash = ComputeSurfaceHash();

		// A class member that clashes with a member of a more derived class cannot be implemented explicitly, so the
		// mock can only override the more derived one.
		bool CanBeDeclaredInMock(string? explicitImplementation)
			=> IsInterface || explicitImplementation is null;

		bool ShouldIncludeMember(ISymbol member)
		{
			if (FillsInaccessibleBaseSlot(member, sourceAssembly) || IsReabstractedIn(member, mockedType))
			{
				return false;
			}

			if (IsRequired(member))
			{
				// A required member is kept even when it cannot be restated;
				// `ComputeHasInaccessibleRequiredMember` then rejects the whole type.
				return true;
			}

			bool hasPointerInSignature = Helpers.HasPointerInSignature(member);
			if (hasPointerInSignature)
			{
				// Also for an interface: its default implementation stays in place.
				return false;
			}

			if (!Helpers.HasSatisfiableConstraints(member))
			{
				return false;
			}

			if (IsInterface)
			{
				// A class can only implement a non-public interface member explicitly, which would replace its default
				// implementation without a way to call it, so the mock leaves it in place. A sealed, private or non-virtual
				// static member cannot be implemented at all. An abstract member that an inherited interface implements is
				// implemented again, so that a mock of several interfaces that each implement it compiles (CS8705).
				return (member.IsVirtual || member is { IsAbstract: true, IsStatic: false, }) &&
				       !Helpers.HasNonPublicPart(member);
			}

			return Helpers.IsOverridableFrom(member, sourceAssembly) &&
			       Helpers.HasAccessibleSignature(member, sourceAssembly);
		}

		bool IsRequired(ISymbol member)
			=> interfaceImplementations?.IsRequired(member) ?? IsAbstractIn(member, mockedType);
	}

	private Class(Class original, EquatableArray<Method> methods, EquatableArray<Property> properties,
		EquatableArray<Event> events, EquatableArray<Class> inheritedTypes)
		: this(original, methods, properties, events, inheritedTypes, original.Adapters)
	{
	}

	private Class(Class original, EquatableArray<Method> methods, EquatableArray<Property> properties,
		EquatableArray<Event> events, EquatableArray<Class> inheritedTypes, EquatableArray<MockAdapterBinding> adapters)
	{
		ClassFullName = original.ClassFullName;
		ClassName = original.ClassName;
		DisplayString = original.DisplayString;
		XmlDocReference = original.XmlDocReference;
		IsInterface = original.IsInterface;
		IsClosedOverMultiDimensionalArray = original.IsClosedOverMultiDimensionalArray;
		Adapters = adapters;
		HasRequiredMembers = original.HasRequiredMembers;
		HasInaccessibleRequiredMember = original.HasInaccessibleRequiredMember;
		ReservedNames = original.ReservedNames;
		MemberNames = original.MemberNames;
		AccessibleMemberNames = original.AccessibleMemberNames;
		Methods = methods;
		Properties = properties;
		Events = events;
		InheritedTypes = inheritedTypes;
		_surfaceHash = ComputeSurfaceHash();
	}

	/// <summary>
	///     Returns a copy of this interface whose members carry the containing type of the
	///     <paramref name="implementor" /> member that already implements them, so both surfaces address
	///     one mock member instead of two. The replaced members are recorded in
	///     <paramref name="aliases" />.
	/// </summary>
	/// <remarks>
	///     A combination mock re-implements the additional interface, which re-maps every interface slot
	///     to the mock's own explicit implementation. That is what makes a member the class implements
	///     non-virtually (unreachable through the class) configurable through the interface - but applied
	///     to a member the mock already overrides it forks one member into two, with separate setups and
	///     separate recorded interactions.
	///     <para />
	///     Which class member implements which interface member is not guessed from signatures: it comes
	///     from <see cref="MockClass.FindImplementation(Method)" />, i.e. from the compiler. Rebasing then
	///     happens only when that implementation is also part of the mock's own surface
	///     (<see cref="AllMethods" /> and friends, which carry only members the mock can override). An
	///     implementation the mock cannot override - non-virtual, sealed, explicit, or with an
	///     inaccessible signature - is therefore left alone, and the interface member keeps its own
	///     containing type and stays re-implemented, which is the only way to reach that slot.
	///     <para />
	///     Only <see cref="Method.ContainingType" /> is rewritten; <see cref="Method.Cref" />
	///     keeps naming the interface, so generated documentation still refers to the interface member.
	///     <para />
	///     Must be called on an interface; the copy carries only the surface <see cref="Class" /> itself
	///     declares, so calling it on a <see cref="MockClass" /> would drop the mock-only fields.
	/// </remarks>
	public Class RebaseOnto(MockClass implementor, MemberAliases aliases)
		=> new(this,
			new EquatableArray<Method>(Methods.AsArray().Select(method => Rebase(method, implementor, aliases))
				.ToArray()),
			new EquatableArray<Property>(Properties.AsArray()
				.Select(property => Rebase(property, implementor, aliases)).ToArray()),
			new EquatableArray<Event>(Events.AsArray().Select(@event => Rebase(@event, implementor, aliases))
				.ToArray()),
			new EquatableArray<Class>(InheritedTypes.AsArray()
				.Select(inherited => inherited.RebaseOnto(implementor, aliases)).ToArray()));

	private static Method Rebase(Method method, MockClass implementor, MemberAliases aliases)
	{
		if (method.IsStatic ||
		    implementor.FindImplementation(method) is not { } implementation)
		{
			return method;
		}

		Method? target = implementor.AllMethods()
			.FirstOrDefault(candidate => Method.EqualityComparer.Equals(candidate, implementation));
		if (target is null || string.Equals(target.ContainingType, method.ContainingType, StringComparison.Ordinal))
		{
			return method;
		}

		Method rebased = method with { ContainingType = target.ContainingType, };
		aliases.Add(rebased, target);
		return rebased;
	}

	private static Property Rebase(Property property, MockClass implementor, MemberAliases aliases)
	{
		if (property.IsStatic ||
		    implementor.FindImplementation(property) is not { } implementation)
		{
			return property;
		}

		Property? target = implementor.AllProperties()
			.FirstOrDefault(candidate => Property.EqualityComparer.Equals(candidate, implementation));
		if (target is null || string.Equals(target.ContainingType, property.ContainingType, StringComparison.Ordinal))
		{
			return property;
		}

		Property rebased = property with { ContainingType = target.ContainingType, };
		aliases.Add(rebased, target);
		return rebased;
	}

	private static Event Rebase(Event @event, MockClass implementor, MemberAliases aliases)
	{
		if (@event.IsStatic ||
		    implementor.FindImplementation(@event) is not { } implementation)
		{
			return @event;
		}

		Event? target = implementor.AllEvents()
			.FirstOrDefault(candidate => Event.EqualityComparer.Equals(candidate, implementation));
		if (target is null || string.Equals(target.ContainingType, @event.ContainingType, StringComparison.Ordinal))
		{
			return @event;
		}

		Event rebased = @event with { ContainingType = target.ContainingType, };
		aliases.Add(rebased, target);
		return rebased;
	}

	public EquatableArray<Method> Methods { get; }
	public EquatableArray<Class> InheritedTypes { get; }

	/// <summary>
	///     Base interfaces whose members are hidden (via <see langword="new" />) by this
	///     interface. Their setup/verify surfaces are generated and implemented so the hidden slots are
	///     reachable through <c>.Mock.As&lt;TBase&gt;()</c>. Distinct from
	///     <see cref="MockClass.AdditionalImplementations" /> (the user's explicit <c>Implementing&lt;T&gt;()</c>).
	/// </summary>
	/// <remarks>
	///     Only set on the mocked type and the additional interfaces of a <see cref="MockClass" />, whose hash covers it.
	/// </remarks>
	public EquatableArray<Class> HiddenBaseInterfaces { get; init; } = new([]);

	public EquatableArray<Property> Properties { get; }
	public EquatableArray<Event> Events { get; }
	public EquatableArray<string> ReservedNames { get; }
	public EquatableArray<string> MemberNames { get; }
	public EquatableArray<string> AccessibleMemberNames { get; }

	public bool IsInterface { get; }

	/// <summary>
	///     Whether the type is an interface that is constructed with an array of rank 2 or more, directly or in a
	///     type argument. Such a type cannot be the first constraint of a generic parameter on .NET 10 and later
	///     (dotnet/runtime#137460, #137934).
	/// </summary>
	public bool IsClosedOverMultiDimensionalArray { get; }

	/// <summary>
	///     The adapters of the interfaces that the type is or implements.
	/// </summary>
	public EquatableArray<MockAdapterBinding> Adapters { get; }

	/// <summary>
	///     This type without the adapters of the <paramref name="disabledFeatures" />, so that its mock is generated like
	///     the mock of any other type.
	/// </summary>
	/// <remarks>
	///     Returns this instance when it has no such adapter, so that nothing changes without a disabled feature.
	/// </remarks>
	internal Class WithoutAdapters(MockAdapterFeatures disabledFeatures)
		=> disabledFeatures == MockAdapterFeatures.None || !HasAdapterOf(disabledFeatures)
			? this
			: CopyWithoutAdapters(disabledFeatures);

	/// <summary>
	///     Whether this type has an adapter of one of the <paramref name="features" />.
	/// </summary>
	internal virtual bool HasAdapterOf(MockAdapterFeatures features)
		=> Adapters.Any(binding => (binding.Adapter.Feature & features) != MockAdapterFeatures.None) ||
		   HiddenBaseInterfaces.Any(hiddenBaseInterface => hiddenBaseInterface.HasAdapterOf(features));

	/// <summary>
	///     A copy of this type without the adapters of the <paramref name="features" />.
	/// </summary>
	private protected virtual Class CopyWithoutAdapters(MockAdapterFeatures features)
		=> new(this, features);

	/// <summary>
	///     Copies the <paramref name="original" /> without the adapters of the <paramref name="features" />.
	/// </summary>
	private protected Class(Class original, MockAdapterFeatures features)
		: this(original, original.Methods, original.Properties, original.Events, original.InheritedTypes,
			new EquatableArray<MockAdapterBinding>(original.Adapters
				.Where(binding => (binding.Adapter.Feature & features) == MockAdapterFeatures.None)
				.ToArray()))
	{
		HiddenBaseInterfaces = new EquatableArray<Class>(original.HiddenBaseInterfaces
			.Select(hiddenBaseInterface => hiddenBaseInterface.WithoutAdapters(features)).ToArray());
	}

	public bool HasRequiredMembers { get; }
	public bool HasInaccessibleRequiredMember { get; }
	public string ClassFullName { get; }
	public string ClassName { get; }
	public string DisplayString { get; }

	/// <summary>
	///     The <c>&lt;see&gt;</c> element that references this type in generated documentation.
	/// </summary>
	public string XmlDocReference { get; }

	/// <summary>
	///     Equality is keyed on <see cref="ClassFullName" /> plus a content-derived hash of the
	///     member surface (<see cref="ComputeSurfaceHash" />). The full name alone is necessary
	///     but not sufficient as a Roslyn incremental cache key: across edits, a target type can
	///     keep its name while its members change, and a name-only comparison would let Roslyn
	///     skip downstream stages and persist stale generated source. Folding the surface into a
	///     precomputed hash keeps the comparison O(1) on the cache hot path while still
	///     invalidating on any change to the emitted member set. Hash collisions are theoretically
	///     possible but the leaf entities (<see cref="Method" />, <see cref="Property" />, and
	///     <see cref="Event" />) are records with content-based hashes that propagate through
	///     <see cref="EquatableArray{T}" />, so different surfaces almost always hash apart.
	/// </summary>
	public virtual bool Equals(Class? other)
		=> ReferenceEquals(this, other) ||
		   (other is not null &&
		    GetType() == other.GetType() &&
		    _surfaceHash == other._surfaceHash &&
		    string.Equals(ClassFullName, other.ClassFullName, StringComparison.Ordinal));

	public override bool Equals(object? obj) => Equals(obj as Class);

	public override int GetHashCode() => _surfaceHash;

	private static bool ContainsMultiDimensionalArray(ITypeSymbol type)
		=> type switch
		{
			IArrayTypeSymbol array => array.Rank > 1 || ContainsMultiDimensionalArray(array.ElementType),
			INamedTypeSymbol named => named.TypeArguments.Any(ContainsMultiDimensionalArray) ||
			                          (named.ContainingType is not null && ContainsMultiDimensionalArray(named.ContainingType)),
			_ => false,
		};

	/// <summary>
	///     Folds the member surface (methods, properties, events, recursive base/interface chain,
	///     reserved names, kind, required-member flag) into a single content-derived integer.
	///     Roslyn's incremental cache uses <see cref="Equals(Class?)" /> to decide whether a
	///     downstream stage's input changed; if equality only checked the type's name, an edit
	///     that altered the member surface but not the name would let stale generated source
	///     persist. Folding members into a hash keeps the comparison O(1) on the cache hot path
	///     while still invalidating on any surface change.
	/// </summary>
	private int ComputeSurfaceHash()
	{
		int hash = StringComparer.Ordinal.GetHashCode(ClassFullName);
		hash = unchecked((hash * 17) + Methods.GetHashCode());
		hash = unchecked((hash * 17) + Properties.GetHashCode());
		hash = unchecked((hash * 17) + Events.GetHashCode());
		hash = unchecked((hash * 17) + InheritedTypes.GetHashCode());
		hash = unchecked((hash * 17) + ReservedNames.GetHashCode());
		hash = unchecked((hash * 17) + MemberNames.GetHashCode());
		hash = unchecked((hash * 17) + AccessibleMemberNames.GetHashCode());
		hash = unchecked((hash * 17) + (IsInterface ? 1 : 0));
		hash = unchecked((hash * 17) + (IsClosedOverMultiDimensionalArray ? 1 : 0));
		hash = unchecked((hash * 17) + Adapters.GetHashCode());
		hash = unchecked((hash * 17) + (HasRequiredMembers ? 1 : 0));
		hash = unchecked((hash * 17) + (HasInaccessibleRequiredMember ? 1 : 0));
		return hash;
	}

	/// <summary>
	///     True when a member the mock is still obliged to implement is invisible to the mock's
	///     assembly - either the member itself, or a type named in its signature - names a pointer type in its
	///     signature (see <see cref="Helpers.HasPointerInSignature" />) or has type parameter constraints that no
	///     implementation can satisfy, leaving no valid code the generator could emit for it.
	/// </summary>
	/// <remarks>
	///     Deliberately reads the filtered <see cref="Methods" />/<see cref="Properties" />/
	///     <see cref="Events" /> rather than <c>type.GetMembers()</c>: an abstract member that a
	///     more-derived type already overrides has been dropped from those sets by
	///     <see cref="FillsInaccessibleBaseSlot" />, and it is no longer the mock's obligation. Judging
	///     the raw symbols instead would reject types that mock perfectly well.
	///     <para />
	///     Mirrored by <c>FindInaccessibleRequiredMember</c>, <c>FindRequiredPointerMember</c> and
	///     <c>FindUnsatisfiableRequiredMethod</c> in the <c>MockabilityAnalyzer</c>, which report
	///     Mockolate0002 for the same condition so the user gets a diagnostic instead of a silently
	///     missing mock. Keep them in sync.
	/// </remarks>
	private bool ComputeHasInaccessibleRequiredMember(List<Property> filledProperties)
		=> Methods.Any(method => method is { IsAbstract: true, IsOverridableFromMock: false, }) ||
		   Properties.Any(property => property is { IsAbstract: true, IsOverridableFromMock: false, } &&
		                              !filledProperties.Contains(property,
			                              Property.ContainingTypeIndependentEqualityComparer)) ||
		   Events.Any(@event => @event is { IsAbstract: true, IsOverridableFromMock: false, });

	/// <summary>
	///     True when <paramref name="member" /> fills a base slot (by <see langword="override" /> or by
	///     explicit interface implementation) that the mock must leave alone entirely, because the base
	///     declaration, one of its accessors, or a type in its signature is invisible to
	///     <paramref name="sourceAssembly" />.
	/// </summary>
	private static bool FillsInaccessibleBaseSlot(ISymbol member, IAssemblySymbol? sourceAssembly)
	{
		if (FindPartlyReachableFilledSlot(member, sourceAssembly) is not null)
		{
			return false;
		}

		return EnumerateFilledSlots(member).Any(slot => !IsSlotReachable(slot, sourceAssembly));
	}

	/// <summary>
	///     A filled slot the mock can still restate in part, as in
	///     <c>public abstract string P { get; internal set; }</c>: it keeps the reachable accessor and
	///     drops the other, which the filling member already implements.
	/// </summary>
	/// <remarks>
	///     Only an <see langword="override" /> qualifies; an explicit interface implementation must supply
	///     every accessor (CS0551) and cannot reach an internal one (CS0122).
	/// </remarks>
	private static IPropertySymbol? FindPartlyReachableFilledSlot(ISymbol member,
		IAssemblySymbol? sourceAssembly)
		=> member is IPropertySymbol { IsAbstract: false, OverriddenProperty: { } slot, } &&
		   Helpers.IsOverridableFrom(slot, sourceAssembly) &&
		   Helpers.HasAccessibleSignature(slot, sourceAssembly) &&
		   HasUnreachableAccessor(slot, sourceAssembly)
			? slot
			: null;

	/// <summary>
	///     Whether the slot of <paramref name="member" /> is still abstract in the <paramref name="mockedType" />, which is
	///     decided by its most derived override rather than by the declaration that represents the slot. A property is
	///     abstract as long as one of its accessors is, because an override may implement only one of them.
	/// </summary>
	private static bool IsAbstractIn(ISymbol member, ITypeSymbol mockedType)
	{
		if (!member.IsAbstract)
		{
			return false;
		}

		if (member is IPropertySymbol property)
		{
			return (property.GetMethod is { } getter && IsAbstractIn(getter, mockedType)) ||
			       (property.SetMethod is { } setter && IsAbstractIn(setter, mockedType));
		}

		List<ISymbol>? overrides = FindOverridesIn(member, mockedType);
		return overrides is null || overrides.Count == 0 || overrides[0].IsAbstract;
	}

	/// <summary>
	///     Whether a more derived <c>abstract override</c> declares the slot of <paramref name="member" /> again, so that
	///     the slot is listed under that declaration instead.
	/// </summary>
	private static bool IsReabstractedIn(ISymbol member, ITypeSymbol mockedType)
		=> FindOverridesIn(member, mockedType)?.Exists(@override => @override.IsAbstract) == true;

	/// <summary>
	///     The overrides of <paramref name="member" /> in the <paramref name="mockedType" />, from the most derived one
	///     down to, but excluding, <paramref name="member" />, or <see langword="null" /> when the slot is not found.
	/// </summary>
	private static List<ISymbol>? FindOverridesIn(ISymbol member, ITypeSymbol mockedType)
	{
		for (ITypeSymbol? current = mockedType; current is not null; current = current.BaseType)
		{
			foreach (ISymbol candidate in current.GetMembers(member.Name))
			{
				List<ISymbol> overrides = new();
				for (ISymbol? overridden = candidate; overridden is not null; overridden = GetOverridden(overridden))
				{
					if (SymbolEqualityComparer.Default.Equals(overridden.OriginalDefinition, member.OriginalDefinition))
					{
						return overrides;
					}

					overrides.Add(overridden);
				}
			}
		}

		return null;
	}

	private static ISymbol? GetOverridden(ISymbol member)
		=> member switch
		{
			IMethodSymbol method => method.OverriddenMethod,
			IPropertySymbol property => property.OverriddenProperty,
			IEventSymbol @event => @event.OverriddenEvent,
			_ => null,
		};

	private static IEnumerable<ISymbol> EnumerateFilledSlots(ISymbol member)
	{
		if (member.IsAbstract)
		{
			yield break;
		}

		switch (member)
		{
			case IMethodSymbol method:
				if (method.OverriddenMethod is { } overriddenMethod)
				{
					yield return overriddenMethod;
				}

				foreach (IMethodSymbol implemented in method.ExplicitInterfaceImplementations)
				{
					yield return implemented;
				}

				break;
			case IPropertySymbol property:
				if (property.OverriddenProperty is { } overriddenProperty)
				{
					yield return overriddenProperty;
				}

				foreach (IPropertySymbol implemented in property.ExplicitInterfaceImplementations)
				{
					yield return implemented;
				}

				break;
			case IEventSymbol @event:
				if (@event.OverriddenEvent is { } overriddenEvent)
				{
					yield return overriddenEvent;
				}

				foreach (IEventSymbol implemented in @event.ExplicitInterfaceImplementations)
				{
					yield return implemented;
				}

				break;
		}
	}

	private static bool IsSlotReachable(ISymbol slot, IAssemblySymbol? sourceAssembly)
		=> Helpers.IsOverridableFrom(slot, sourceAssembly) &&
		   Helpers.HasAccessibleSignature(slot, sourceAssembly) &&
		   (slot is not IPropertySymbol property || !HasUnreachableAccessor(property, sourceAssembly));

	private static bool HasUnreachableAccessor(IPropertySymbol property, IAssemblySymbol? sourceAssembly)
		=> IsUnreachableAccessor(property.GetMethod, sourceAssembly) ||
		   IsUnreachableAccessor(property.SetMethod, sourceAssembly);

	private static bool IsUnreachableAccessor(IMethodSymbol? accessor, IAssemblySymbol? sourceAssembly)
		=> accessor is not null && !Helpers.IsOverridableFrom(accessor, sourceAssembly);

	/// <summary>
	///     Identifiers that the mock class shares its scope with but that aren't surfaced through
	///     Methods/Properties/Events: generic type parameters of the type itself, nested types, and
	///     fields declared on the type. A generated member colliding with any of these would either
	///     fail to compile (CS0102 / type-parameter shadowing) or hide an inherited field (CS0108).
	/// </summary>
	private static EquatableArray<string> ComputeReservedNames(ITypeSymbol type)
	{
		HashSet<string> names = new();
		if (type is INamedTypeSymbol namedType)
		{
			foreach (ITypeParameterSymbol typeParameter in namedType.TypeParameters)
			{
				names.Add(typeParameter.Name);
			}
		}

		foreach (INamedTypeSymbol nested in type.GetTypeMembers())
		{
			names.Add(nested.Name);
		}

		foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
		{
			if (field.IsImplicitlyDeclared)
			{
				continue;
			}

			names.Add(field.Name);
		}

		return new EquatableArray<string>(names.ToArray());
	}

	/// <summary>
	///     The names of the non-private members and nested types that the type declares, whether a mock can override
	///     them or not, and those among them that code in the assembly of the mock can access from outside the type.
	///     A private member is neither hidden by a member of the mock class nor does it hide one.
	/// </summary>
	private static (EquatableArray<string> All, EquatableArray<string> Accessible) ComputeMemberNames(
		ITypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		// Sorted, so that reordering the members does not invalidate the incremental cache.
		SortedSet<string> names = new(StringComparer.Ordinal);
		SortedSet<string> accessibleNames = new(StringComparer.Ordinal);
		foreach (ISymbol member in type.GetMembers())
		{
			if (member.DeclaredAccessibility == Accessibility.Private ||
			    member is not (INamedTypeSymbol or IEventSymbol or IPropertySymbol { IsIndexer: false, }
				    or IFieldSymbol { IsImplicitlyDeclared: false, } or IMethodSymbol { MethodKind: MethodKind.Ordinary, }))
			{
				continue;
			}

			names.Add(member.Name);
			if (member.DeclaredAccessibility == Accessibility.Public ||
			    (member.DeclaredAccessibility is Accessibility.Internal or Accessibility.ProtectedOrInternal &&
			     Helpers.HasInternalAccess(member.ContainingAssembly, sourceAssembly)))
			{
				accessibleNames.Add(member.Name);
			}
		}

		return (new EquatableArray<string>(names.ToArray()), new EquatableArray<string>(accessibleNames.ToArray()));
	}

	/// <summary>
	///     Whether a generated member of the mock class with the name <paramref name="candidate" /> would clash with
	///     a member of the type or of a type it inherits from, whether the mock can override that member or not.
	/// </summary>
	public bool HasReservedName(string candidate)
		=> (_reservedNames ??= GetReservedNames(@class => @class.MemberNames)).Contains(candidate);

	/// <summary>
	///     Whether an extension member with the name <paramref name="candidate" /> would be hidden by a member of the
	///     type or of a type it inherits from. A member that the mock cannot override and that the calling code
	///     cannot access does not hide it; the mocked members and the names that the type itself reserves count as
	///     before.
	/// </summary>
	public bool HasAccessibleMemberNamed(string candidate)
		=> (_accessibleMemberNames ??= GetReservedNames(@class => @class.AccessibleMemberNames)).Contains(candidate);

	private HashSet<string> GetReservedNames(Func<Class, EquatableArray<string>> memberNames)
	{
		HashSet<string> names = new(ReservedNames, StringComparer.Ordinal);
		foreach (Class @class in AllClasses())
		{
			foreach (string memberName in memberNames(@class))
			{
				names.Add(memberName);
			}
		}

		names.UnionWith(GetMockedMemberNames(onlyImplicit: false));
		return names;
	}

	/// <summary>
	///     Whether the mock class declares a member with the name <paramref name="candidate" />, because it overrides
	///     or implicitly implements a member of the type. A class cannot have a member of its own name (CS0542).
	/// </summary>
	public bool HasMockedMemberNamed(string candidate)
		=> (_implicitMemberNames ??= GetMockedMemberNames(onlyImplicit: true)).Contains(candidate);

	/// <summary>
	///     Whether the setup interface of the type has a member with the name <paramref name="candidate" />, or the
	///     type itself reserves that name.
	/// </summary>
	public bool HasSetupMemberNamed(string candidate)
		=> (_setupMemberNames ??= new HashSet<string>(GetMockedMemberNames(onlyImplicit: false).Concat(ReservedNames),
			StringComparer.Ordinal)).Contains(candidate);

	private HashSet<string> GetMockedMemberNames(bool onlyImplicit)
	{
		HashSet<string> names = new(StringComparer.Ordinal);
		foreach (Method method in AllMethods())
		{
			if (!onlyImplicit || method.ExplicitImplementation is null)
			{
				names.Add(method.NameWithoutTypeParameters);
			}
		}

		foreach (Property property in AllProperties())
		{
			if (!onlyImplicit || property.ExplicitImplementation is null)
			{
				names.Add(property.Name);
			}
		}

		foreach (Event @event in AllEvents())
		{
			if (!onlyImplicit || @event.ExplicitImplementation is null)
			{
				names.Add(@event.Name);
			}
		}

		return names;
	}

	private string GetTypeName(ITypeSymbol type)
	{
		if (type is INamedTypeSymbol namedType)
		{
			if (namedType.IsGenericType)
			{
				return namedType.Name + "<" + string.Join(",",
					namedType.TypeArguments.Select(GetTypeName)) + ">";
			}

			if (TryExtractSpecialName(namedType, out string? name))
			{
				return name!;
			}
		}

		return type.Name;
	}

	private string GetTypeFullName(ITypeSymbol type)
	{
		string GetPrefix(ITypeSymbol s)
		{
			string p = "";
			INamedTypeSymbol? containingType = s.ContainingType;
			while (containingType is not null)
			{
				p = $"{containingType.Name}.{p}";
				containingType = containingType.ContainingType;
			}

			return $"{s.ContainingNamespace}.{p}";
		}

		if (type is INamedTypeSymbol namedType)
		{
			if (namedType.IsGenericType)
			{
				return GetPrefix(namedType) + namedType.Name + "<" + string.Join(",",
					namedType.TypeArguments.Select(t
						=> t.TypeKind == TypeKind.TypeParameter ? t.Name : GetTypeFullName(t))) + ">";
			}

			if (TryExtractSpecialName(namedType, out string? name))
			{
				return name!;
			}
		}

		return GetPrefix(type) + type.Name;
	}

	private static bool TryExtractSpecialName(INamedTypeSymbol namedType, out string? specialName)
	{
		(specialName, bool hasSpecialType) = namedType.SpecialType switch
		{
			SpecialType.System_Object => ("object", true),
			SpecialType.System_Boolean => ("bool", true),
			SpecialType.System_String => ("string", true),
			SpecialType.System_Char => ("char", true),
			SpecialType.System_Byte => ("byte", true),
			SpecialType.System_SByte => ("sbyte", true),
			SpecialType.System_Int16 => ("short", true),
			SpecialType.System_UInt16 => ("ushort", true),
			SpecialType.System_Int32 => ("int", true),
			SpecialType.System_UInt32 => ("uint", true),
			SpecialType.System_Int64 => ("long", true),
			SpecialType.System_UInt64 => ("ulong", true),
			SpecialType.System_Single => ("float", true),
			SpecialType.System_Double => ("double", true),
			SpecialType.System_Decimal => ("decimal", true),
			_ => (null, false),
		};
		return hasSpecialType;
	}

	private static List<T> ToListExcept<T>(IEnumerable<T> source, IEnumerable<T>? except, IEqualityComparer<T> comparer)
	{
		if (except is null)
		{
			return source.ToList();
		}

		return source.Except(except, comparer).ToList();
	}

	/// <summary>
	///     In-place deduplication of the <paramref name="list" /> that preserves insertion order and uses default equality.
	/// </summary>
	private static List<T> DistinctList<T>(List<T> list) where T : notnull
	{
		if (list.Count <= 1)
		{
			return list;
		}

		HashSet<T> seen = new();
		List<T> result = new(list.Count);
		foreach (T item in list)
		{
			if (seen.Add(item))
			{
				result.Add(item);
			}
		}

		return result;
	}

	/// <summary>
	///     True when `member` (declared on `thisType`) hides an overridable member of the same
	///     signature on a base class. The hidden base cannot be overridden from a class deriving from
	///     `thisType` — the compiler resolves the override target to the hiding member first and fails
	///     with CS0506.<br />
	///     Overrides are not hiding: they continue the virtual slot.
	/// </summary>
	private static bool HidesBaseOverridable(ISymbol member, ITypeSymbol thisType)
	{
		if (member is IMethodSymbol { IsOverride: true, } or IPropertySymbol { IsOverride: true, } or IEventSymbol { IsOverride: true, })
		{
			return false;
		}

		for (INamedTypeSymbol? b = thisType.BaseType; b is not null; b = b.BaseType)
		{
			foreach (ISymbol candidate in b.GetMembers(member.Name))
			{
				if (candidate.Kind != member.Kind || candidate.IsStatic != member.IsStatic)
				{
					continue;
				}

				if (!(candidate.IsVirtual || candidate.IsAbstract || candidate.IsOverride) || candidate.IsSealed)
				{
					continue;
				}

				if (SignatureMatches(member, candidate))
				{
					return true;
				}
			}
		}

		return false;
	}

	private static IEnumerable<ISymbol> FindHiddenBaseOverridablesOfOtherKind(ISymbol member, ITypeSymbol thisType,
		IAssemblySymbol sourceAssembly)
	{
		if (member.DeclaredAccessibility == Accessibility.Private || !Helpers.IsOverridableFrom(member, sourceAssembly))
		{
			yield break;
		}

		for (INamedTypeSymbol? b = thisType.BaseType; b is not null; b = b.BaseType)
		{
			foreach (ISymbol candidate in b.GetMembers(member.Name))
			{
				if (candidate.Kind != member.Kind && !candidate.IsSealed &&
				    (candidate.IsVirtual || candidate.IsAbstract || candidate.IsOverride))
				{
					yield return candidate;
				}
			}
		}
	}

	private static bool IsNameTakenByOtherKind(string name, List<Method>? methods, List<Property>? properties,
		List<Event>? events)
	{
		string plainName = WithoutTypeParameters(name);
		return methods?.Exists(method => string.Equals(WithoutTypeParameters(method.Name), plainName, StringComparison.Ordinal)) == true ||
		       properties?.Exists(property => string.Equals(property.IsIndexer ? IndexerName : property.Name, plainName, StringComparison.Ordinal)) == true ||
		       events?.Exists(@event => string.Equals(@event.Name, plainName, StringComparison.Ordinal)) == true;

		static string WithoutTypeParameters(string memberName)
		{
			int index = memberName.IndexOf('<');
			return index < 0 ? memberName : memberName.Substring(0, index);
		}
	}

	/// <remarks>
	///     A class can override members that differ only in which of <see langword="ref" />, <see langword="in" /> and
	///     <see langword="out" /> a parameter uses, as long as it overrides only one of them, while an interface mock
	///     must implement both and can declare only one of them implicitly (CS0663).
	/// </remarks>
	private protected static bool SignatureMatches(ISymbol a, ISymbol b, bool distinguishRefKinds = true)
		=> (a, b) switch
		{
			(IMethodSymbol ma, IMethodSymbol mb) => MethodParametersMatch(ma, mb,
				distinguishRefKinds ? Method.SameRefKind : Method.SamePassingMode),
			(IPropertySymbol pa, IPropertySymbol pb) => ParametersMatch(pa.Parameters, pb.Parameters,
				distinguishRefKinds ? Method.SameRefKind : Method.SamePassingMode),
			(IEventSymbol, IEventSymbol) => true,
			_ => false,
		};

	/// <summary>
	///     Overloads of one type that would get the same setup and verify members (see
	///     <see cref="Method.HasSameSurface(Method)" />) cannot be reached through <c>Mock.As&lt;T&gt;()</c>, so all but the
	///     first one share the setup and verify members of the first one.
	/// </summary>
	private static void ShareSurfaceOfOverloads(List<Method> methods)
	{
		for (int i = 1; i < methods.Count; i++)
		{
			Method method = methods[i];
			if (method.ExplicitImplementation is null &&
			    methods.Take(i).Any(overload => overload is { ExplicitImplementation: null, SharesSurfaceOfOverload: false, } &&
			                                    overload.HasSameSurface(method)))
			{
				methods[i] = method with { SharesSurfaceOfOverload = true, };
			}
		}
	}

	/// <inheritdoc cref="Method.HasSameSurface(Method)" />
	private protected static bool SurfaceMatches(ISymbol a, ISymbol b)
		=> a is IMethodSymbol ma && b is IMethodSymbol mb &&
		   ma.IsStatic == mb.IsStatic && IsProtected(ma) == IsProtected(mb) &&
		   (MethodParametersMatch(ma, mb, Method.SameSetupParameter) ||
		    (!HasRefReadOnlyRefStructParameter(ma) && !HasRefReadOnlyRefStructParameter(mb) &&
		     MethodParametersMatch(ma, mb, Method.SameVerifyParameter)));

	private static bool IsProtected(IMethodSymbol method)
		=> method.DeclaredAccessibility is Accessibility.Protected or Accessibility.ProtectedOrInternal
			or Accessibility.ProtectedAndInternal;

	private static bool HasRefReadOnlyRefStructParameter(IMethodSymbol method)
		=> method.Parameters.Any(parameter => parameter is { RefKind: RefKind.RefReadOnlyParameter, Type.IsRefLikeType: true, });

	private static bool MethodParametersMatch(IMethodSymbol a, IMethodSymbol b, Func<RefKind, RefKind, bool> sameRefKind)
		=> a.TypeParameters.Length == b.TypeParameters.Length &&
		   ParametersMatch(a.Parameters, Helpers.GetParametersInTermsOf(b, a), sameRefKind);

	private static bool ParametersMatch(ImmutableArray<IParameterSymbol> a, ImmutableArray<IParameterSymbol> b,
		Func<RefKind, RefKind, bool> sameRefKind)
	{
		if (a.Length != b.Length)
		{
			return false;
		}

		for (int i = 0; i < a.Length; i++)
		{
			if (!sameRefKind(a[i].RefKind, b[i].RefKind) ||
			    !Helpers.IsSameEmittedType(a[i].Type, b[i].Type))
			{
				return false;
			}
		}

		return true;
	}

	private static bool ComputeHasRequiredMembers(ITypeSymbol type)
	{
		for (ITypeSymbol? current = type;
		     current is not null && current.SpecialType != SpecialType.System_Object;
		     current = current.BaseType)
		{
			foreach (ISymbol member in current.GetMembers())
			{
				if (member is IPropertySymbol { IsRequired: true, } or IFieldSymbol { IsRequired: true, })
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <remarks>
	///     A class is only adapted when the mock overrides the members that <see cref="MockAdapter.Classes" /> requires,
	///     so that they call the hooks. No type is adapted when the adapted interface or the types around it do not have
	///     the shape that the generated code of the adapter relies on (see <see cref="MockAdapter.HasExpectedShape" />).
	/// </remarks>
	private IEnumerable<MockAdapterBinding> GetAdapterBindings(ITypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		foreach (MockAdapter adapter in MockAdapter.All)
		{
			if (adapter.FindTarget(type) is not { } target || !adapter.HasExpectedShape(target))
			{
				continue;
			}

			MockAdapterBoundMember[] members = type is INamedTypeSymbol { TypeKind: TypeKind.Class, } namedType
				? GetAdapterClassMembers(adapter, target, namedType, sourceAssembly)
				: GetAdapterInterfaceMembers(adapter, target, sourceAssembly);
			if (type.TypeKind == TypeKind.Class && adapter.Members.Any(member =>
				    (member.Kind == MockAdapterMemberKind.Intercepted || adapter.Classes == MockAdapterClasses.WithAbstractMembers) &&
				    members.All(boundMember => !string.Equals(boundMember.Member, member.Name, StringComparison.Ordinal))))
			{
				continue;
			}

			yield return new MockAdapterBinding(adapter, adapter.GetContext(type),
				new EquatableArray<MockAdapterBoundMember>(members));
		}
	}

	/// <summary>
	///     The members of the adapted interface <paramref name="target" /> with the expected signatures.
	/// </summary>
	private static MockAdapterBoundMember[] GetAdapterInterfaceMembers(MockAdapter adapter, INamedTypeSymbol target,
		IAssemblySymbol sourceAssembly)
	{
		List<MockAdapterBoundMember> members = [];
		foreach (MockAdapterMember member in adapter.Members)
		{
			if (AdapterShapes.FindMethod(target, member.Signature) is { } interfaceMember)
			{
				members.Add(new MockAdapterBoundMember(member.Name, new Method(interfaceMember, alreadyDefinedMethods: null, sourceAssembly)));
			}
		}

		return members.ToArray();
	}

	/// <remarks>
	///     Decided on the mocked <paramref name="type" />, because a base class can declare the method that only the
	///     mocked type uses to implement the adapted interface. Only the methods that the mock overrides are kept.
	/// </remarks>
	private MockAdapterBoundMember[] GetAdapterClassMembers(MockAdapter adapter, INamedTypeSymbol target,
		INamedTypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		List<MockAdapterBoundMember> classMembers = [];
		foreach (MockAdapterMember member in adapter.Members)
		{
			if (AdapterShapes.FindMethod(target, member.Signature) is { } interfaceMember &&
			    AdapterShapes.FindOverridableImplementation(type, interfaceMember,
				    adapter.Classes == MockAdapterClasses.WithAbstractMembers) is { } declaration)
			{
				Method method = new(declaration, alreadyDefinedMethods: null, sourceAssembly);
				if (AllMethods().Any(candidate => Method.EqualityComparer.Equals(candidate, method)))
				{
					classMembers.Add(new MockAdapterBoundMember(member.Name, method));
				}
			}
		}

		return classMembers.ToArray();
	}

	public static IEnumerable<ITypeSymbol> GetInheritedTypes(ITypeSymbol type)
	{
		ITypeSymbol? current = type;
		while (current != null && current.SpecialType != SpecialType.System_Object)
		{
			if (!SymbolEqualityComparer.Default.Equals(current, type))
			{
				yield return current;
			}

			if (current.TypeKind == TypeKind.Interface)
			{
				foreach (INamedTypeSymbol? @interface in current.AllInterfaces)
				{
					yield return @interface;
				}
			}

			current = current.BaseType;
		}
	}

	public IEnumerable<Property> AllProperties()
	{
		_allProperties ??= AllClasses().SelectMany(c => c.Properties).Distinct(Property.EqualityComparer).ToList();
		return _allProperties;
	}

	public IEnumerable<Method> AllMethods()
	{
		_allMethods ??= AllClasses().SelectMany(c => c.Methods).Distinct(Method.EqualityComparer).ToList();
		return _allMethods;
	}

	public IEnumerable<Event> AllEvents()
	{
		_allEvents ??= AllClasses().SelectMany(c => c.Events).Distinct(Event.EqualityComparer).ToList();
		return _allEvents;
	}

	private IEnumerable<Class> AllClasses()
	{
		yield return this;
		foreach (Class inherited in InheritedTypes)
		{
			yield return inherited;
		}
	}

	public string GetClassNameWithoutDots()
	{
		if (_classNameWithoutDots is not null)
		{
			return _classNameWithoutDots;
		}

		StringBuilder sb = new(ClassName.Length);
		foreach (char c in ClassName)
		{
			switch (c)
			{
				case ',':
				case '.':
				case '<':
					sb.Append('_');
					break;
				case '>':
				case ' ':
					break;
				default:
					sb.Append(c);
					break;
			}
		}

		return _classNameWithoutDots = sb.ToString();
	}

	public static bool operator ==(Class? left, Class? right)
	{
		return left?.Equals(right) ?? right is null;
	}

	public static bool operator !=(Class? left, Class? right)
	{
		return !(left == right);
	}
}

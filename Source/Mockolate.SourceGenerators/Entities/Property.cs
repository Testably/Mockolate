using System.Diagnostics;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Entities;

[DebuggerDisplay("{ContainingType}.{Name}")]
internal sealed record Property
{
	public Property(IPropertySymbol propertySymbol, List<Property>? alreadyDefinedProperties, IAssemblySymbol? sourceAssembly = null)
	{
		Accessibility = propertySymbol.DeclaredAccessibility;
		OverrideAccessibility = Helpers.ResolveOverrideVisibility(
			Accessibility, propertySymbol.ContainingAssembly, sourceAssembly);
		UseOverride = propertySymbol.IsVirtual || propertySymbol.IsAbstract;
		string rawName = propertySymbol.ExplicitInterfaceImplementations.Length > 0 ? propertySymbol.ExplicitInterfaceImplementations[0].Name : propertySymbol.Name;
		Name = propertySymbol.IsIndexer ? rawName : Helpers.EscapeIfKeyword(rawName);
		Type = Type.From(propertySymbol.Type);
		ContainingType = propertySymbol.ContainingType.ToQualifiedDisplayString(Helpers.TypeDisplayFormat);
		Cref = Helpers.ToMemberCref(propertySymbol.OriginalDefinition, Name);
		XmlDocReference = Helpers.ToXmlDocReference(Cref, Helpers.ToMemberCref(propertySymbol, Name));
		IsIndexer = propertySymbol.IsIndexer;
		IsAbstract = propertySymbol.IsAbstract;
		IsStatic = propertySymbol.IsStatic;
		IsRefReturn = propertySymbol.ReturnsByRef;
		IsRefReadonlyReturn = propertySymbol.ReturnsByRefReadonly;
		if (IsIndexer && propertySymbol.Parameters.Length > 0)
		{
			IndexerParameters = new EquatableArray<MethodParameter>(
				propertySymbol.Parameters.Select(parameter => MethodParameter.From(parameter).AsIndexerKey()).ToArray());
		}

		Attributes = propertySymbol.GetAttributes().ToAttributeArray(sourceAssembly, propertySymbol.ContainingType);
		HasDynamicallyAccessedMembers = propertySymbol.GetAttributes().GetDynamicallyAccessedMembers() is not null;

		if (alreadyDefinedProperties is not null)
		{
			if (alreadyDefinedProperties.Exists(HasSameSignature))
			{
				ExplicitImplementation = ContainingType;
			}

			alreadyDefinedProperties.Add(this);
		}

		bool getterOverridable = propertySymbol.GetMethod is not { } getterSymbol ||
		                         Helpers.IsOverridableFrom(getterSymbol, sourceAssembly);
		bool setterOverridable = propertySymbol.SetMethod is not { } setterSymbol ||
		                         Helpers.IsOverridableFrom(setterSymbol, sourceAssembly);
		IsOverridableFromMock = getterOverridable && setterOverridable &&
		                        Helpers.IsOverridableFrom(propertySymbol, sourceAssembly) &&
		                        Helpers.HasAccessibleSignature(propertySymbol, sourceAssembly) &&
		                        !Helpers.HasPointerInSignature(propertySymbol);

		Getter = propertySymbol.GetMethod is { } getter && getterOverridable
			? new Method(getter, alreadyDefinedMethods: null, sourceAssembly)
			: null;
		Setter = propertySymbol.SetMethod is { } setter && setterOverridable
			? new Method(setter, alreadyDefinedMethods: null, sourceAssembly)
			: null;
	}

	public static IEqualityComparer<Property> EqualityComparer { get; } = new PropertyEqualityComparer();

	public static IEqualityComparer<Property> ContainingTypeIndependentEqualityComparer { get; } =
		new ContainingTypeIndependentPropertyEqualityComparer();

	public bool IsIndexer { get; }
	public bool IsOverridableFromMock { get; }
	public bool IsAbstract { get; init; }
	public bool IsStatic { get; }
	public bool IsRefReturn { get; }
	public bool IsRefReadonlyReturn { get; }

	/// <inheritdoc cref="Method.ReturnsRefStructByReference" />
	public bool ReturnsRefStructByReference => (IsRefReturn || IsRefReadonlyReturn) && Type.IsRefStruct;

	/// <summary>
	///     Whether the value leaves the property or indexer without a setup and verify surface, so that its getter is a
	///     <c>NotSupportedException</c> stub or a passthrough: a non-span ref struct (see
	///     <c>Helpers.NeedsRefStructPipeline</c>) or any ref struct returned by reference.
	/// </summary>
	public bool HasUnsupportedValueType => Type.NeedsRefStructPipeline() || ReturnsRefStructByReference;
	public bool IsProtected => Accessibility is Accessibility.Protected or Accessibility.ProtectedOrInternal
		or Accessibility.ProtectedAndInternal;

	public MemberType MemberType => (IsStatic, IsProtected) switch
	{
		(true, _) => MemberType.Static,
		(_, true) => MemberType.Protected,
		(_, _) => MemberType.Public,
	};

	public EquatableArray<MethodParameter>? IndexerParameters { get; }
	public Type Type { get; }
	public string ContainingType { get; init; }

	/// <inheritdoc cref="Method.Cref" />
	public string Cref { get; }

	/// <inheritdoc cref="Method.XmlDocReference" />
	public string XmlDocReference { get; }

	public Method? Setter { get; }

	public Method? Getter { get; }

	public bool UseOverride { get; }

	public EquatableArray<Attribute>? Attributes { get; }

	/// <summary>
	///     Whether the <see cref="Attributes" /> require the trimmer to keep members of the value, which it cannot verify
	///     for the value of a setup.
	/// </summary>
	public bool HasDynamicallyAccessedMembers { get; }

	public Accessibility Accessibility { get; }
	public string OverrideAccessibility { get; }
	public string Name { get; }
	public string? ExplicitImplementation { get; init; }

	internal string GetUniqueNameString()
		=> $"\"{ContainingType}.{Name}\"";

	/// <summary>
	///     A property is identified by its name, while indexers share one name and are overloaded by their parameters
	///     (see <see cref="Method.HasSameSignature(Method, bool)" />).
	/// </summary>
	internal bool HasSameSignature(Property other)
		=> IsIndexer
			? other.IsIndexer && Method.HaveSameIdentity(IndexerParameters ?? new([]), xGenericParameters: null,
				other.IndexerParameters ?? new([]), yGenericParameters: null, distinguishRefKinds: false)
			: !other.IsIndexer && string.Equals(Name, other.Name, StringComparison.Ordinal);

	private sealed class PropertyEqualityComparer : IEqualityComparer<Property>
	{
		public bool Equals(Property? x, Property? y)
		{
			if (x is null)
			{
				return y is null;
			}

			if (y is null || x.IsIndexer != y.IsIndexer || !x.ContainingType.Equals(y.ContainingType, StringComparison.Ordinal))
			{
				return false;
			}

			if (x.IsIndexer)
			{
				return x.IndexerParameters!.Equals(y.IndexerParameters!);
			}

			return x.Name.Equals(y.Name, StringComparison.Ordinal);
		}

		public int GetHashCode(Property obj) => StringComparer.Ordinal.GetHashCode(obj.Name);
	}

	private sealed class ContainingTypeIndependentPropertyEqualityComparer : IEqualityComparer<Property>
	{
		public bool Equals(Property? x, Property? y)
		{
			if (x is null)
			{
				return y is null;
			}

			if (y is null || x.IsIndexer != y.IsIndexer)
			{
				return false;
			}

			if (x.IsIndexer)
			{
				return Method.HaveSameIdentity(x.IndexerParameters!, xGenericParameters: null,
					y.IndexerParameters!, yGenericParameters: null, distinguishRefKinds: true);
			}

			return x.Name.Equals(y.Name, StringComparison.Ordinal);
		}

		public int GetHashCode(Property obj) => StringComparer.Ordinal.GetHashCode(obj.Name);
	}
}

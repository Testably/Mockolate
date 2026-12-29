using System.Diagnostics;
using System.Globalization;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Entities;

[DebuggerDisplay("{ContainingType}.{Name}({Parameters})")]
internal sealed record Method
{
	public Method(IMethodSymbol methodSymbol, List<Method>? alreadyDefinedMethods, IAssemblySymbol? sourceAssembly = null)
	{
		Accessibility = methodSymbol.DeclaredAccessibility;
		OverrideAccessibility = Helpers.ResolveOverrideVisibility(
			Accessibility, methodSymbol.ContainingAssembly, sourceAssembly);
		UseOverride = methodSymbol.IsVirtual || methodSymbol.IsAbstract;
		IsOverridableFromMock = Helpers.IsOverridableFrom(methodSymbol, sourceAssembly) &&
		                        Helpers.HasAccessibleSignature(methodSymbol, sourceAssembly) &&
		                        !Helpers.HasPointerInSignature(methodSymbol) &&
		                        Helpers.HasSatisfiableConstraints(methodSymbol);
		IsAbstract = methodSymbol.IsAbstract;
		IsStatic = methodSymbol.IsStatic;
		IsInitOnly = methodSymbol.IsInitOnly;
		IsRefReturn = methodSymbol.RefKind == RefKind.Ref;
		IsRefReadonlyReturn = methodSymbol.RefKind == RefKind.RefReadOnly;
		IsDelegateInvoke = methodSymbol.MethodKind == MethodKind.DelegateInvoke;
		ReturnType = methodSymbol.ReturnsVoid ? Type.Void : Type.From(methodSymbol.ReturnType);
		Name = Helpers.EscapeIfKeyword(methodSymbol.ExplicitInterfaceImplementations.Length > 0 ? methodSymbol.ExplicitInterfaceImplementations[0].Name : methodSymbol.Name);
		ContainingType = methodSymbol.ContainingType.ToQualifiedDisplayString(Helpers.TypeDisplayFormat);
		Parameters = new EquatableArray<MethodParameter>(
			methodSymbol.Parameters.Select(MethodParameter.From).ToArray());

		if (methodSymbol.IsGenericMethod)
		{
			GenericParameters = new EquatableArray<GenericParameter>(methodSymbol.TypeArguments
				.Select(x => new GenericParameter((ITypeParameterSymbol)x)).ToArray());
			Name += $"<{string.Join(", ", GenericParameters.Select(x => x.Name))}>";
		}

		Cref = Helpers.ToMemberCref(methodSymbol.OriginalDefinition, Name);
		XmlDocReference = Helpers.ToXmlDocReference(Cref, Helpers.ToMemberCref(methodSymbol, Name));

		Attributes = methodSymbol.GetAttributes().ToAttributeArray(sourceAssembly, methodSymbol.ContainingType);
		ReturnedDynamicallyAccessedMembers = methodSymbol.GetReturnTypeAttributes().GetDynamicallyAccessedMembers();

		if (alreadyDefinedMethods is not null)
		{
			// A member of another interface with the same setup or verify members gets its own ones behind
			// Mock.As<T>(). A class mock only overrides the member of the more derived class, because base.M(value)
			// would call that one. Overloads of the same type share their setup and verify members instead
			// (see Class.ShareSurfaceOfOverloads).
			if (alreadyDefinedMethods.Exists(m => m.HasSameSignature(this, distinguishRefKinds: false) ||
			                                      (!string.Equals(m.ContainingType, ContainingType, StringComparison.Ordinal) &&
			                                       m.HasSameSurface(this))))
			{
				ExplicitImplementation = ContainingType;
			}

			alreadyDefinedMethods.Add(this);
		}
	}

	public static IEqualityComparer<Method> EqualityComparer { get; } = new MethodEqualityComparer();

	public static IEqualityComparer<Method> ContainingTypeIndependentEqualityComparer { get; } =
		new ContainingTypeIndependentMethodEqualityComparer();

	public EquatableArray<GenericParameter>? GenericParameters { get; }

	public bool UseOverride { get; }
	public bool IsOverridableFromMock { get; }
	public bool IsAbstract { get; init; }
	public bool IsStatic { get; }
	public bool IsInitOnly { get; }
	public bool IsRefReturn { get; }
	public bool IsRefReadonlyReturn { get; }
	public bool IsDelegateInvoke { get; }

	/// <summary>
	///     Delegates have no ref-struct setup pipeline: a delegate mock projects its single <c>Invoke</c>
	///     onto <c>VoidMethodSetup&lt;T&gt;</c> / <c>ReturnMethodSetup&lt;T&gt;</c>, neither of which carries
	///     the <c>allows ref struct</c> anti-constraint that the interface and class pipelines get from
	///     <c>RefStructVoidMethodSetup&lt;T&gt;</c>. Such delegates get a <c>NotSupportedException</c> stub
	///     and no setup/verify surface; <c>Span&lt;T&gt;</c>/<c>ReadOnlySpan&lt;T&gt;</c> parameters are
	///     exempt because they flow through their wrappers.
	/// </summary>
	/// <remarks>
	///     Deliberately the <c>MethodParameter</c> overload of <c>NeedsRefStructPipeline</c>, so
	///     <c>ref readonly</c> Span/ReadOnlySpan is caught too: that ref kind has no wrapper-based emit
	///     branch, so <c>AppendMethodSetupDefinition</c> would hand it the .NET 9-gated
	///     <c>IRefStruct*Setup</c> surface while the delegate's <c>Invoke</c> body dispatches through
	///     <c>VoidMethodSetup&lt;SpanWrapper&lt;T&gt;&gt;</c> - a setup the mock could never match.
	/// </remarks>
	public bool IsDelegateWithUnsupportedRefStructParameter
		=> IsDelegateInvoke && Parameters.Any(parameter => parameter.NeedsRefStructPipeline());

	/// <summary>
	///     Whether the method returns a ref struct by reference. A ref struct only lives on the stack, so the mock has no
	///     location that outlives the call to return a reference to (a field fails with CS8345, a type argument with
	///     CS9244). That also holds for <c>Span&lt;T&gt;</c> and <c>ReadOnlySpan&lt;T&gt;</c>, whose wrappers only carry
	///     a value.
	/// </summary>
	public bool ReturnsRefStructByReference => (IsRefReturn || IsRefReadonlyReturn) && ReturnType.IsRefStruct;

	/// <summary>
	///     Whether the return leaves the method without a setup and verify surface, so that its body is a
	///     <c>NotSupportedException</c> stub or a passthrough: a non-span ref struct (see
	///     <c>Helpers.NeedsRefStructPipeline</c>) or any ref struct returned by reference.
	/// </summary>
	public bool HasUnsupportedRefStructReturn => ReturnType.NeedsRefStructPipeline() || ReturnsRefStructByReference;

	public bool IsProtected => Accessibility is Accessibility.Protected or Accessibility.ProtectedOrInternal
		or Accessibility.ProtectedAndInternal;

	public MemberType MemberType => (IsStatic, IsProtected) switch
	{
		(true, _) => MemberType.Static,
		(_, true) => MemberType.Protected,
		(_, _) => MemberType.Public,
	};

	public Accessibility Accessibility { get; }
	public string OverrideAccessibility { get; }
	public Type ReturnType { get; }
	public string Name { get; }
	public string ContainingType { get; init; }

	/// <summary>
	///     The XML documentation <c>cref</c> of the declared member. Unlike <see cref="ContainingType" /> it is not
	///     rewritten by <see cref="Class.RebaseOnto" />, so documentation keeps referring to the interface
	///     member even when the member is addressed through the implementing class member.
	/// </summary>
	public string Cref { get; }

	/// <summary>
	///     The <c>&lt;see&gt;</c> element that references the declared member in generated documentation.
	/// </summary>
	public string XmlDocReference { get; }

	public EquatableArray<MethodParameter> Parameters { get; }
	public string? ExplicitImplementation { get; init; }

	/// <summary>
	///     Whether the method shares the setup and verify members of an overload of the same type, because the mock cannot
	///     give it separate ones (see <see cref="HasSameSurface(Method)" />).
	/// </summary>
	public bool SharesSurfaceOfOverload { get; init; }

	public EquatableArray<Attribute>? Attributes { get; }

	/// <inheritdoc cref="GenericParameter.DynamicallyAccessedMembers" />
	public int? ReturnedDynamicallyAccessedMembers { get; }

	/// <summary>
	///     Whether the <c>where</c> clause of a generic parameter cannot restate all of its constraints, so that only an
	///     explicit implementation, which inherits them, implements the method.
	/// </summary>
	public bool HasConstraintThatCannotBeRestated
		=> GenericParameters?.Any(genericParameter =>
			genericParameter.HasInheritedOnlyConstraint || genericParameter.OmitsConstraint) == true;

	internal string GetUniqueNameString()
	{
		if (GenericParameters != null)
		{
			string name = Name.Substring(0, Name.IndexOf('<'));
			string parameters = string.Join(", ",
				GenericParameters.Select(genericParameter => $"{{typeof({genericParameter.Name})}}"));
			return $"$\"{ContainingType}.{name}<{parameters}>\"";
		}

		return $"\"{ContainingType}.{Name}\"";
	}

	/// <summary>
	///     The expression for the type arguments of a call, or <see langword="null" /> when the method is not generic.
	/// </summary>
	/// <remarks>
	///     The type arguments are cached per closed method, e.g. <c>global::Mockolate.Internals.TypeArguments.Of&lt;T&gt;()</c>,
	///     except for more than four type parameters or a type parameter that allows a ref struct, which cannot be the
	///     type argument of the cache, e.g.
	///     <c>global::System.Array.AsReadOnly(new global::System.Type[] { typeof(T) })</c>.
	/// </remarks>
	internal string? GetTypeArgumentsExpression()
	{
		if (GenericParameters is not { Count: > 0, } genericParameters)
		{
			return null;
		}

		string names = string.Join(", ", genericParameters.Select(genericParameter => genericParameter.Name));
		return genericParameters.Count <= 4 && !genericParameters.Any(genericParameter => genericParameter.AllowsRefStruct)
			? $"global::Mockolate.Internals.TypeArguments.Of<{names}>()"
			: $"global::System.Array.AsReadOnly(new global::System.Type[] {{ {string.Join(", ", genericParameters.Select(genericParameter => $"typeof({genericParameter.Name})"))} }})";
	}

	internal bool UsesTypeParameter(Type type)
		=> GenericParameters is not null && ContainsAnyTypeParameter(type.Fullname, GenericParameters.AsArray());

	private static bool ContainsAnyTypeParameter(string text, GenericParameter[] genericParameters)
	{
		foreach (GenericParameter gp in genericParameters)
		{
			if (ContainsAsToken(text, gp.Name))
			{
				return true;
			}
		}

		return false;
	}

	private static bool ContainsAsToken(string text, string name)
	{
		int idx = 0;
		while ((idx = text.IndexOf(name, idx, StringComparison.Ordinal)) >= 0)
		{
			bool startBoundary = idx == 0 || !IsIdentifierChar(text[idx - 1]);
			bool endBoundary = idx + name.Length == text.Length || !IsIdentifierChar(text[idx + name.Length]);
			if (startBoundary && endBoundary)
			{
				return true;
			}

			idx++;
		}

		return false;
	}

	private static bool IsIdentifierChar(char c) => char.IsLetterOrDigit(c) || c == '_';

	internal string NameWithoutTypeParameters
		=> GenericParameters is null ? Name : Name.Substring(0, Name.IndexOf('<'));

	/// <summary>
	///     C# signatures ignore parameter names, the names of the type parameters and nullable reference annotations, so
	///     two members that differ only there cannot both be implemented implicitly. The same holds for members that
	///     differ only in which of <see langword="ref" />, <see langword="in" /> and <see langword="out" /> a parameter
	///     uses (CS0663), although they are different members: <paramref name="distinguishRefKinds" /> tells them apart.
	/// </summary>
	internal bool HasSameSignature(Method other, bool distinguishRefKinds)
		=> HasSameSignature(other, distinguishRefKinds ? SameRefKind : SamePassingMode);

	/// <summary>
	///     Members that differ only in whether a parameter is passed by value or with <see langword="in" /> or
	///     <c>ref readonly</c> can be declared side by side, but the mock would give them the same setup or verify
	///     members: both take an <c>IParameter&lt;T&gt;</c> for a parameter passed with <see langword="in" />, and the
	///     verify members also for one passed with <c>ref readonly</c>, unless a method gets no verify members because of
	///     a ref struct. Static and protected members get their own setup and verify members.
	/// </summary>
	internal bool HasSameSurface(Method other)
		=> MemberType == other.MemberType &&
		   (HasSameSignature(other, SameSetupParameter) ||
		    (HasVerifyMembers() && other.HasVerifyMembers() && HasSameSignature(other, SameVerifyParameter)));

	private bool HasVerifyMembers()
		=> !HasUnsupportedRefStructReturn && !Parameters.Any(parameter => parameter.NeedsRefStructPipeline());

	private bool HasSameSignature(Method other, Func<RefKind, RefKind, bool> sameRefKind)
		=> string.Equals(NameWithoutTypeParameters, other.NameWithoutTypeParameters, StringComparison.Ordinal) &&
		   (GenericParameters?.Count ?? 0) == (other.GenericParameters?.Count ?? 0) &&
		   HaveSameIdentity(Parameters, GenericParameters, other.Parameters, other.GenericParameters, sameRefKind);

	internal static bool SameRefKind(RefKind x, RefKind y) => x == y;

	internal static bool SamePassingMode(RefKind x, RefKind y) => x == RefKind.None == (y == RefKind.None);

	/// <inheritdoc cref="HasSameSurface(Method)" />
	internal static bool SameSetupParameter(RefKind x, RefKind y) => ToSetupRefKind(x) == ToSetupRefKind(y);

	/// <inheritdoc cref="HasSameSurface(Method)" />
	internal static bool SameVerifyParameter(RefKind x, RefKind y) => ToVerifyRefKind(x) == ToVerifyRefKind(y);

	private static RefKind ToSetupRefKind(RefKind refKind)
		=> refKind switch
		{
			RefKind.In => RefKind.None,
			RefKind.RefReadOnlyParameter => RefKind.Ref,
			_ => refKind,
		};

	private static RefKind ToVerifyRefKind(RefKind refKind)
		=> refKind is RefKind.In or RefKind.RefReadOnlyParameter ? RefKind.None : refKind;

	/// <inheritdoc cref="HasSameSignature(Method, bool)" />
	internal static bool HaveSameIdentity(
		EquatableArray<MethodParameter> x, EquatableArray<GenericParameter>? xGenericParameters,
		EquatableArray<MethodParameter> y, EquatableArray<GenericParameter>? yGenericParameters,
		bool distinguishRefKinds)
		=> HaveSameIdentity(x, xGenericParameters, y, yGenericParameters,
			distinguishRefKinds ? SameRefKind : SamePassingMode);

	private static bool HaveSameIdentity(
		EquatableArray<MethodParameter> x, EquatableArray<GenericParameter>? xGenericParameters,
		EquatableArray<MethodParameter> y, EquatableArray<GenericParameter>? yGenericParameters,
		Func<RefKind, RefKind, bool> sameRefKind)
	{
		if (x.Count != y.Count)
		{
			return false;
		}

		MethodParameter[] xParameters = x.AsArray();
		MethodParameter[] yParameters = y.AsArray();
		for (int i = 0; i < xParameters.Length; i++)
		{
			if (!sameRefKind(xParameters[i].RefKind, yParameters[i].RefKind) ||
			    !string.Equals(GetIdentityName(xParameters[i], xGenericParameters),
				    GetIdentityName(yParameters[i], yGenericParameters), StringComparison.Ordinal))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	///     The identity of the parameter type with the type parameters of the method replaced by their position.
	/// </summary>
	private static string GetIdentityName(MethodParameter parameter, EquatableArray<GenericParameter>? genericParameters)
	{
		string identityName = parameter.Type.IdentityName;
		if (genericParameters is null)
		{
			return identityName;
		}

		GenericParameter[] typeParameters = genericParameters.AsArray();
		for (int position = 0; position < typeParameters.Length; position++)
		{
			identityName = ReplaceTypeParameter(identityName, typeParameters[position].Name, "!" + position.ToString(CultureInfo.InvariantCulture));
		}

		return identityName;
	}

	private static string ReplaceTypeParameter(string typeName, string name, string replacement)
	{
		int index = 0;
		while ((index = typeName.IndexOf(name, index, StringComparison.Ordinal)) >= 0)
		{
			int end = index + name.Length;
			// A type that is named like the type parameter is qualified, at least with global::.
			bool isTypeParameter = (index == 0 || !(IsIdentifierChar(typeName[index - 1]) || typeName[index - 1] is '.' or ':')) &&
			                       (end == typeName.Length || !(IsIdentifierChar(typeName[end]) || typeName[end] == ':'));
			if (isTypeParameter)
			{
				typeName = typeName.Substring(0, index) + replacement + typeName.Substring(end);
				end = index + replacement.Length;
			}

			index = end;
		}

		return typeName;
	}

	public bool IsToString()
		=> string.Equals(Name, "ToString", StringComparison.Ordinal) &&Parameters.Count == 0 && CanOverrideObjectMember(SpecialType.System_String);

	public bool IsGetHashCode()
		=> string.Equals(Name, "GetHashCode", StringComparison.Ordinal) &&Parameters.Count == 0 && CanOverrideObjectMember(SpecialType.System_Int32);

	public bool IsEquals()
		=> string.Equals(Name, "Equals", StringComparison.Ordinal) &&Parameters.Count == 1 && IsObjectParameter(Parameters.Single()) &&
		   CanOverrideObjectMember(SpecialType.System_Boolean);

	public bool IsFinalize()
		=> string.Equals(Name, "Finalize", StringComparison.Ordinal) && Parameters.Count == 0 && ReturnType == Type.Void;

	/// <summary>
	///     Whether the method has the signature of a member the mock inherits from <see cref="object" />, but cannot
	///     override it, so an implicit implementation on an interface mock hides it (CS0108, CS0114).
	/// </summary>
	public bool HidesObjectMember()
		=> Parameters.All(IsObjectParameter) &&
		   (Name, Parameters.Count) is ("Equals", 1 or 2) or ("ReferenceEquals", 2)
			   or ("GetHashCode" or "GetType" or "ToString" or "MemberwiseClone", 0) &&
		   !IsEquals() && !IsGetHashCode() && !IsToString();

	private bool CanOverrideObjectMember(SpecialType returnType)
		=> !IsStatic && !IsRefReturn && !IsRefReadonlyReturn && ReturnType.SpecialType == returnType;

	private static bool IsObjectParameter(MethodParameter parameter)
		=> parameter.RefKind == RefKind.None && string.Equals(parameter.Type.Namespace, "System", StringComparison.Ordinal) &&
		   (string.Equals(parameter.Type.Fullname, "object", StringComparison.Ordinal) || string.Equals(parameter.Type.Fullname, "object?", StringComparison.Ordinal));

	private sealed class MethodEqualityComparer : IEqualityComparer<Method>
	{
		public bool Equals(Method? x, Method? y)
			=> (x is null && y is null) ||
			   (x is not null && y is not null &&
			    x.Name.Equals(y.Name, StringComparison.Ordinal) && x.ContainingType.Equals(y.ContainingType, StringComparison.Ordinal) &&
			    x.Parameters.Count == y.Parameters.Count &&
			    x.Parameters.SequenceEqual(y.Parameters));

		public int GetHashCode(Method obj) => StringComparer.Ordinal.GetHashCode(obj.Name);
	}

	private sealed class ContainingTypeIndependentMethodEqualityComparer : IEqualityComparer<Method>
	{
		public bool Equals(Method? x, Method? y)
			=> x is null ? y is null : y is not null && x.HasSameSignature(y, distinguishRefKinds: true);

		public int GetHashCode(Method obj) => StringComparer.Ordinal.GetHashCode(obj.NameWithoutTypeParameters);
	}
}

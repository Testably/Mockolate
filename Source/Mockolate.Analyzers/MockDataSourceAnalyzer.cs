using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.Analyzers;

/// <summary>
///     An analyzer that reports a parameter of a member with an attribute that implements
///     <c>Mockolate.Internals.IMockDataSource</c> whose type asks for a mock or an instance, but that Mockolate cannot create.
/// </summary>
/// <remarks>
///     Mirrors the rules of the source generator (<c>MockGeneratorHelpers.MockDataSources.cs</c>), which skips such a
///     parameter without a diagnostic.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MockDataSourceAnalyzer : DiagnosticAnalyzer
{
	/// <summary>
	///     A mock test parameter that Mockolate cannot create.
	/// </summary>
	/// <remarks>
	///     Declared here instead of in <see cref="Rules" />, because the release tracking analyzer reports RS2002 for an
	///     unshipped rule declared in another file.
	/// </remarks>
	public static readonly DiagnosticDescriptor UnsupportedParameterRule = new(
		"Mockolate0010",
		new LocalizableResourceString(nameof(Resources.Mockolate0010Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0010MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0010Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <summary>
	///     An <c>[AsDefault]</c> test parameter that is used for a type of another one, that is not assignable to one of
	///     its types, or that is also <c>[NotShared]</c>.
	/// </summary>
	public static readonly DiagnosticDescriptor AsDefaultParameterRule = new(
		"Mockolate0011",
		new LocalizableResourceString(nameof(Resources.Mockolate0011Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0011MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0011Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <summary>
	///     A <c>[Deferred]</c> test parameter that is not a <c>Func&lt;T&gt;</c>, or that is also <c>[AsDefault]</c> or
	///     <c>[NotShared]</c>.
	/// </summary>
	public static readonly DiagnosticDescriptor DeferredParameterRule = new(
		"Mockolate0012",
		new LocalizableResourceString(nameof(Resources.Mockolate0012Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0012MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0012Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <summary>
	///     A <c>[ValueFrom]</c> test parameter whose member is missing, not static, a non-constant field or of another
	///     type, or that is also <c>[Deferred]</c> or gets a given argument.
	/// </summary>
	public static readonly DiagnosticDescriptor ValueFromParameterRule = new(
		"Mockolate0013",
		new LocalizableResourceString(nameof(Resources.Mockolate0013Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0013MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0013Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <summary>
	///     A test parameter with a value provider that does not provide its type, with more than one value provider, or
	///     that is also <c>[Deferred]</c> or gets a given argument.
	/// </summary>
	public static readonly DiagnosticDescriptor ValueProviderParameterRule = new(
		"Mockolate0014",
		new LocalizableResourceString(nameof(Resources.Mockolate0014Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0014MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0014Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <summary>
	///     A <c>[ValueFrom]</c> member or a value provider whose type is a collection that the test parameter could take
	///     both as a whole and element by element, such as an <c>int[]</c> for an <see langword="object" /> parameter.
	/// </summary>
	public static readonly DiagnosticDescriptor AmbiguousValueCollectionRule = new(
		"Mockolate0016",
		new LocalizableResourceString(nameof(Resources.Mockolate0016Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0016MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Error,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0016Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <inheritdoc cref="DiagnosticAnalyzer.SupportedDiagnostics" />
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
	[
		UnsupportedParameterRule,
		AsDefaultParameterRule,
		DeferredParameterRule,
		ValueFromParameterRule,
		ValueProviderParameterRule,
		AmbiguousValueCollectionRule,
	];

	/// <inheritdoc cref="DiagnosticAnalyzer.Initialize(AnalysisContext)" />
	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
		context.EnableConcurrentExecution();

		context.RegisterSymbolAction(AnalyzeSymbol, SymbolKind.Method, SymbolKind.NamedType);
	}

	private static void AnalyzeSymbol(SymbolAnalysisContext context)
	{
		(IEnumerable<IParameterSymbol> parameters, int createdFrom, int valueFromAfter) = GetAnalyzedParameters(context.Symbol);
		foreach (IParameterSymbol parameter in parameters)
		{
			if (parameter.Locations.FirstOrDefault() is { IsInSource: true, } location)
			{
				AnalyzeParameter(context, parameter, location, createdFrom, valueFromAfter);
			}
		}

		if (context.Symbol is IMethodSymbol { PartialDefinitionPart: null, } testMethod &&
		    testMethod.GetAttributes().Any(IsMockDataSourceAttribute))
		{
			ReportAsDefaultParameters(context, testMethod.Parameters);
		}
	}

	private static (IEnumerable<IParameterSymbol> Parameters, int CreatedFrom, int ValueFromAfter) GetAnalyzedParameters(
		ISymbol symbol)
		=> symbol switch
		{
			// A partial method has two symbols with the same attributes; only the definition reports.
			IMethodSymbol { PartialDefinitionPart: not null, } => ([], 0, 0),
			// Mockolate does not create the first parameters, for which every attribute supplies a value, and an
			// attribute that supplies one replaces the value of a [ValueFrom] parameter.
			IMethodSymbol method when method.GetAttributes().Any(IsMockDataSourceAttribute) => (method.Parameters,
				method.GetAttributes().Where(IsMockDataSourceAttribute).Min(GetSuppliedArgumentCount),
				method.GetAttributes().Where(IsMockDataSourceAttribute).Max(GetSuppliedArgumentCount)),
			// A constructor with an attribute of its own, such as [method: …] on a primary constructor, reports itself.
			INamedTypeSymbol type when type.GetAttributes().Any(IsMockDataSourceAttribute) => (type.InstanceConstructors
				.Where(constructor => !constructor.IsImplicitlyDeclared &&
				                      !constructor.GetAttributes().Any(IsMockDataSourceAttribute))
				.SelectMany(constructor => constructor.Parameters),
				0,
				type.GetAttributes().Where(IsMockDataSourceAttribute).Max(GetSuppliedArgumentCount)),
			_ => ([], 0, 0),
		};

	private static void AnalyzeParameter(SymbolAnalysisContext context, IParameterSymbol parameter, Location location,
		int createdFrom, int valueFromAfter)
	{
		// Mockolate does not create a parameter with a value provider or [ValueFrom], so neither Mockolate0010 nor
		// Mockolate0012 applies.
		if (HasValueSource(parameter, location, valueFromAfter, context.Compilation, out Diagnostic? valueSourceDiagnostic))
		{
			if (valueSourceDiagnostic is not null)
			{
				context.ReportDiagnostic(valueSourceDiagnostic);
			}

			return;
		}

		if (parameter.Ordinal < createdFrom)
		{
			return;
		}

		bool isDeferred = HasMarker(parameter, "DeferredParameterAttribute");
		ITypeSymbol? deferredType = isDeferred ? GetFuncResultType(parameter.Type) : null;
		// A [Deferred] Func<T> creates its T, so T must be creatable like a parameter of that type.
		ITypeSymbol createdType = deferredType ?? parameter.Type;
		if (GetReason(createdType.WithNullableAnnotation(NullableAnnotation.NotAnnotated), context.Compilation)
		    is { } reason)
		{
			context.ReportDiagnostic(Diagnostic.Create(UnsupportedParameterRule, location,
				parameter.Name, createdType.ToDisplayString(), reason));
		}

		if (isDeferred && GetDeferredReason(parameter, deferredType) is { } deferredReason)
		{
			context.ReportDiagnostic(Diagnostic.Create(DeferredParameterRule, location, parameter.Name,
				deferredReason));
		}
	}

	/// <summary>
	///     Whether the value of the <paramref name="parameter" /> comes from a value provider or a <c>[ValueFrom]</c>
	///     member, with the <paramref name="diagnostic" /> when that source is invalid.
	/// </summary>
	private static bool HasValueSource(IParameterSymbol parameter, Location location, int valueFromAfter,
		Compilation compilation, out Diagnostic? diagnostic)
	{
		diagnostic = null;
		INamedTypeSymbol[] providers = GetValueProviders(parameter);
		if (providers.Length > 0)
		{
			if (GetValueProviderReason(parameter, providers, parameter.Ordinal < valueFromAfter, compilation) is
			    { } providerReason)
			{
				diagnostic = Diagnostic.Create(ValueProviderParameterRule, location, parameter.Name, providerReason);
			}
			// The runtime counts the values of a typed provider of a nullable collection struct, such as an ImmutableArray<int>?, like the collection.
			else if (GetProvidedTypes(providers[0], compilation, out _)?.FirstOrDefault(type =>
				         IsAmbiguousCollection(
					         type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, } nullable
						         ? nullable.TypeArguments[0]
						         : type, parameter.Type, compilation)) is { } providedType)
			{
				diagnostic = Diagnostic.Create(AmbiguousValueCollectionRule, location, parameter.Name,
					providedType.ToDisplayString());
			}

			return true;
		}

		if (GetValueFromAttribute(parameter) is not { } valueFrom)
		{
			return false;
		}

		ITypeSymbol? memberType = null;
		if ((parameter.Ordinal < valueFromAfter
			    ? Resources.Mockolate0013GivenArgumentReason
			    : GetValueFromReason(parameter, valueFrom, compilation, out memberType)) is { } valueFromReason)
		{
			diagnostic = Diagnostic.Create(ValueFromParameterRule, location, parameter.Name, valueFromReason);
		}
		else if (memberType is not null && IsAmbiguousCollection(memberType, parameter.Type, compilation))
		{
			diagnostic = Diagnostic.Create(AmbiguousValueCollectionRule, location, parameter.Name,
				memberType.ToDisplayString());
		}

		return true;
	}

	/// <summary>
	///     Whether a value of the <paramref name="type" /> is a collection that the <paramref name="parameterType" /> could
	///     take both as a whole and element by element. The runtime gives such a parameter the whole collection, which
	///     Mockolate may change, e.g. by inferring the type argument of a generic test method from the elements.
	/// </summary>
	/// <remarks>
	///     A <see langword="string" /> is always taken as a whole. A parameter that contains a type parameter of the test
	///     class is not reported, because the runtime decides with the constructed class. An open generic type such as
	///     <c>List&lt;&gt;</c> has elements of any type. A collection of its own type is always taken as a whole, see
	///     <see cref="IsCollectionOfItself" />.
	/// </remarks>
	private static bool IsAmbiguousCollection(ITypeSymbol type, ITypeSymbol parameterType, Compilation compilation)
	{
		if (type is INamedTypeSymbol { IsUnboundGenericType: true, } unbound)
		{
			type = unbound.OriginalDefinition;
		}

		return type.SpecialType != SpecialType.System_String &&
		       !ContainsTypeParameter(parameterType, TypeParameterKind.Type) &&
		       !IsCollectionOfItself(type, compilation) &&
		       (GetElementTypes(type) ?? [compilation.ObjectType,]) is { Length: > 0, } elementTypes &&
		       MayTake(parameterType, type, compilation) &&
		       elementTypes.Any(elementType => MayTake(parameterType, elementType, compilation));
	}

	/// <summary>
	///     Whether the <paramref name="type" /> is declared as a collection of itself or of one of its base types or
	///     interfaces, such as a tree node that enumerates its child nodes, or a <c>JsonArray</c>, which is a
	///     <c>JsonNode</c> and a collection of <c>JsonNode</c>.
	/// </summary>
	/// <remarks>
	///     Such a collection is itself a value of that element type, so there is no other reading to choose: the runtime
	///     gives a parameter that can take the collection the whole value (<c>AutoMockRow.IsCollection</c> and
	///     <c>ParameterValueCounter.GetElements</c>). Here the declaration decides, so that a <c>List&lt;object&gt;</c> or
	///     an <c>object[][]</c>, which only fit their elements through a type argument or the array covariance, stay
	///     ambiguous. So do a collection of <see langword="object" />, which every type is, and a collection of a
	///     collection interface that it only implements because it is a collection, such as a class that derives from
	///     <c>List&lt;IEnumerable&gt;</c>: an interface only counts when it is no collection or a collection of itself. A generic type counts by its definition, so that a collection of another
	///     constructed type of itself, such as an <c>I&lt;out T&gt; : IEnumerable&lt;I&lt;object&gt;&gt;</c>, stays ambiguous;
	///     following it would also never end.
	/// </remarks>
	private static bool IsCollectionOfItself(ITypeSymbol type, Compilation compilation)
		=> type.OriginalDefinition is INamedTypeSymbol definition &&
		   GetElementTypes(definition) is { } elementTypes &&
		   elementTypes.Any(elementType => elementType.SpecialType != SpecialType.System_Object &&
		                                   elementType.TypeKind != TypeKind.Dynamic &&
		                                   IsAssignable(definition, elementType, compilation) &&
		                                   (SymbolEqualityComparer.Default.Equals(elementType, definition) ||
		                                    GetBaseTypes(definition).Contains(elementType, SymbolEqualityComparer.Default) ||
		                                    GetElementTypes(elementType) is { Length: 0, } ||
		                                    (!SymbolEqualityComparer.Default.Equals(elementType.OriginalDefinition,
			                                     definition) &&
		                                     IsCollectionOfItself(elementType, compilation))));

	/// <summary>
	///     Whether the <paramref name="parameterType" /> may take a value of the <paramref name="type" /> for some type
	///     arguments of the type parameters of the test method it contains. A <paramref name="type" /> that is a type
	///     parameter, such as the element type of an open generic type, may be any type.
	/// </summary>
	private static bool MayTake(ITypeSymbol parameterType, ITypeSymbol type, Compilation compilation)
		=> parameterType switch
		{
			ITypeParameterSymbol { TypeParameterKind: TypeParameterKind.Method, } typeParameter
				=> SatisfiesConstraints(typeParameter, type, compilation),
			_ when type is ITypeParameterSymbol => true,
			_ when !ConstructorRules.ContainsTypeParameter(parameterType) => IsAssignable(type, parameterType, compilation),
			INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, } nullable
				when type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T
				=> MayTake(nullable.TypeArguments[0], type, compilation),
			IArrayTypeSymbol parameterArray => type is IArrayTypeSymbol array && array.Rank == parameterArray.Rank &&
			                                   MayTake(parameterArray.ElementType, array.ElementType, compilation),
			INamedTypeSymbol named => new[] { type, }.Concat(GetBaseTypes(type)).Concat(type.AllInterfaces)
				.OfType<INamedTypeSymbol>()
				.Any(candidate => SymbolEqualityComparer.Default.Equals(candidate.OriginalDefinition,
					                  named.OriginalDefinition) &&
				                  candidate.TypeArguments.Zip(named.TypeArguments,
						                  (typeArgument, parameterTypeArgument)
							                  => MayTake(parameterTypeArgument, typeArgument, compilation))
					                  .All(mayTake => mayTake)),
			_ => false,
		};

	/// <summary>
	///     Whether the <paramref name="type" /> may be the type argument of the <paramref name="typeParameter" />. Constraint
	///     types that contain type parameters are not checked.
	/// </summary>
	private static bool SatisfiesConstraints(ITypeParameterSymbol typeParameter, ITypeSymbol type,
		Compilation compilation)
		=> type is ITypeParameterSymbol ||
		   ((!typeParameter.HasValueTypeConstraint || type.IsValueType) &&
		    (!typeParameter.HasUnmanagedTypeConstraint || type.IsUnmanagedType) &&
		    (!typeParameter.HasReferenceTypeConstraint || type.IsReferenceType) &&
		    (!typeParameter.HasConstructorConstraint || type.IsValueType ||
		     (type is INamedTypeSymbol { IsAbstract: false, } named && named.InstanceConstructors.Any(constructor =>
			     constructor is { Parameters.Length: 0, DeclaredAccessibility: Accessibility.Public, }))) &&
		    typeParameter.ConstraintTypes.All(constraintType =>
			    ConstructorRules.ContainsTypeParameter(constraintType) ||
			    IsAssignable(type, constraintType, compilation)));

	private static bool ContainsTypeParameter(ITypeSymbol type, TypeParameterKind kind)
		=> type switch
		{
			ITypeParameterSymbol typeParameter => typeParameter.TypeParameterKind == kind,
			IArrayTypeSymbol array => ContainsTypeParameter(array.ElementType, kind),
			INamedTypeSymbol named => named.TypeArguments.Any(typeArgument => ContainsTypeParameter(typeArgument, kind)) ||
			                          (named.ContainingType is { } containingType &&
			                           ContainsTypeParameter(containingType, kind)),
			_ => false,
		};

	internal static INamedTypeSymbol[] GetValueProviders(IParameterSymbol parameter)
		=> parameter.GetAttributes()
			.Select(attribute => attribute.AttributeClass)
			.OfType<INamedTypeSymbol>()
			.Where(attributeClass => attributeClass.AllInterfaces.Any(@interface =>
				string.Equals(@interface.Name, "IParameterValueProvider", StringComparison.Ordinal) &&
				AnalyzerHelpers.IsMockolateNamespace(@interface.ContainingNamespace)))
			.ToArray();

	private static string? GetValueProviderReason(IParameterSymbol parameter, INamedTypeSymbol[] providers,
		bool hasGivenArgument, Compilation compilation)
	{
		if (providers.Length > 1 || GetValueFromAttribute(parameter) is not null)
		{
			return Resources.Mockolate0014MultipleReason;
		}

		if (hasGivenArgument)
		{
			return Resources.Mockolate0014GivenArgumentReason;
		}

		if (HasMarker(parameter, "DeferredParameterAttribute"))
		{
			return Resources.Mockolate0014DeferredReason;
		}

		ITypeSymbol[]? providedTypes = GetProvidedTypes(providers[0], compilation, out bool isTypedValue);
		return providedTypes is null || ConstructorRules.ContainsTypeParameter(parameter.Type) ||
		       providedTypes.Any(type => isTypedValue
			       ? MayProvideTypedValue(type, parameter.Type, compilation)
			       : IsProvided(type, parameter.Type, compilation))
			? null
			: string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0014NotProvidedReason,
				providers[0].ToDisplayString(),
				string.Join(", ", providedTypes.Select(type => $"'{type.ToDisplayString()}'")));
	}

	/// <summary>
	///     The types of the <c>[ProvidesValuesFor]</c> attribute of the <paramref name="provider" /> that are assignable to
	///     the <c>T</c> of an <c>IParameterValueProvider&lt;T&gt;</c> it implements, or else these <c>T</c>, with
	///     <paramref name="isTypedValue" />, or <see langword="null" /> when it has neither, so that any type is allowed.
	/// </summary>
	/// <remarks>
	///     Every value of a typed provider is a <c>T</c>, so the declared types can only narrow it; the runtime ignores
	///     the others the same way.
	/// </remarks>
	private static ITypeSymbol[]? GetProvidedTypes(INamedTypeSymbol provider, Compilation compilation,
		out bool isTypedValue)
	{
		isTypedValue = false;
		ITypeSymbol[] valueTypes = provider.AllInterfaces
			.Where(@interface => @interface is { Name: "IParameterValueProvider", Arity: 1, } &&
			                     AnalyzerHelpers.IsMockolateNamespace(@interface.ContainingNamespace))
			.Select(@interface => @interface.TypeArguments[0])
			.ToArray();
		ITypeSymbol[]? declared = GetDeclaredProvidedTypes(provider);
		if (valueTypes.Length == 0)
		{
			return declared;
		}

		ITypeSymbol[] narrowed = declared?
			.Where(type => valueTypes.Any(valueType => Narrows(type, valueType, compilation)))
			.ToArray() ?? [];
		if (narrowed.Length > 0)
		{
			return narrowed;
		}

		isTypedValue = true;
		return valueTypes;
	}

	/// <summary>
	///     Whether every value of the declared <paramref name="type" /> is a <paramref name="valueType" />. An open generic
	///     type such as <c>List&lt;&gt;</c> only narrows <see langword="object" /> and a non-generic base class or interface
	///     of it, because it would lose the type arguments of a constructed <paramref name="valueType" />.
	/// </summary>
	private static bool Narrows(ITypeSymbol type, ITypeSymbol valueType, Compilation compilation)
	{
		if (type is not INamedTypeSymbol { IsUnboundGenericType: true, } unbound)
		{
			return IsAssignable(type, valueType, compilation);
		}

		if (valueType.SpecialType == SpecialType.System_Object)
		{
			return true;
		}

		INamedTypeSymbol definition = unbound.OriginalDefinition;
		return valueType is INamedTypeSymbol { IsGenericType: false, } &&
		       GetBaseTypes(definition).Concat(definition.AllInterfaces)
			       .Any(candidate => SymbolEqualityComparer.Default.Equals(candidate, valueType));
	}

	/// <summary>
	///     Whether a typed provider of <paramref name="valueType" /> may provide a value or a collection of values of the
	///     <paramref name="parameterType" />: the type is provided, or it is wider than the parameter type or than an
	///     element type, e.g. <see langword="object" /> for an <see langword="int" /> parameter.
	/// </summary>
	private static bool MayProvideTypedValue(ITypeSymbol valueType, ITypeSymbol parameterType, Compilation compilation)
		=> IsProvided(valueType, parameterType, compilation) ||
		   IsAssignable(parameterType, valueType, compilation) ||
		   HasFittingElements(valueType, elementType => IsAssignable(parameterType, elementType, compilation));

	/// <summary>
	///     The types of the <c>[ProvidesValuesFor]</c> attribute of the <paramref name="provider" /> or its nearest base
	///     class, or <see langword="null" /> when it has none, names no type or does not bind.
	/// </summary>
	private static ITypeSymbol[]? GetDeclaredProvidedTypes(INamedTypeSymbol provider)
	{
		for (INamedTypeSymbol? type = provider; type is not null; type = type.BaseType)
		{
			if (type.GetAttributes().FirstOrDefault(attribute =>
				    attribute.AttributeClass is { Name: "ProvidesValuesForAttribute", } attributeClass &&
				    AnalyzerHelpers.IsMockolateNamespace(attributeClass.ContainingNamespace)) is { } providesValuesFor)
			{
				ITypeSymbol[] types = providesValuesFor.ConstructorArguments
					.Where(argument => argument.Kind == TypedConstantKind.Array && !argument.IsNull)
					.SelectMany(argument => argument.Values)
					.Select(value => value.Value)
					.OfType<ITypeSymbol>()
					.ToArray();
				return types.Length > 0 ? types : null;
			}
		}

		return null;
	}

	/// <summary>
	///     Whether a value of the <paramref name="provided" /> type can be assigned to the <paramref name="parameterType" />.
	///     An open generic type, such as <c>List&lt;&gt;</c>, provides any of its constructed types, so it matches its own
	///     definition, the definitions of its base types and interfaces, <see langword="object" /> and
	///     <see langword="dynamic" />, also inside a <see cref="System.Nullable{T}" />.
	/// </summary>
	private static bool IsProvided(ITypeSymbol provided, ITypeSymbol parameterType, Compilation compilation)
	{
		if (provided is not INamedTypeSymbol { IsUnboundGenericType: true, } unbound)
		{
			return IsAssignable(provided, parameterType, compilation) ||
			       HasAssignableElements(provided, parameterType, compilation);
		}

		if (parameterType is INamedTypeSymbol
		    {
			    OriginalDefinition.SpecialType: SpecialType.System_Nullable_T,
		    } nullable)
		{
			parameterType = nullable.TypeArguments[0];
		}

		INamedTypeSymbol definition = unbound.OriginalDefinition;
		return parameterType.SpecialType == SpecialType.System_Object || parameterType.TypeKind == TypeKind.Dynamic ||
		       new ITypeSymbol[] { definition, }.Concat(GetBaseTypes(definition)).Concat(definition.AllInterfaces)
			       .Any(type => SymbolEqualityComparer.Default.Equals(type.OriginalDefinition,
				       parameterType.OriginalDefinition));
	}

	private static AttributeData? GetValueFromAttribute(IParameterSymbol parameter)
		=> parameter.GetAttributes().FirstOrDefault(attribute => IsMarker(attribute, "ValueFromParameterAttribute"));

	/// <summary>
	///     Mirrors <c>AutoMockRow.FindValueMember</c>, which looks up a constant, static property or parameterless static
	///     method of the type that declares the parameter, including the non-private ones of its base types, with the
	///     <paramref name="memberType" /> of the member it finds.
	/// </summary>
	private static string? GetValueFromReason(IParameterSymbol parameter, AttributeData attribute,
		Compilation compilation, out ITypeSymbol? memberType)
	{
		memberType = null;
		if (HasMarker(parameter, "DeferredParameterAttribute"))
		{
			return Resources.Mockolate0013DeferredReason;
		}

		INamedTypeSymbol testClass = parameter.ContainingSymbol.ContainingType;
		string memberName = attribute.ConstructorArguments.FirstOrDefault().Value as string ?? "";
		ISymbol[] members = new ITypeSymbol[] { testClass, }.Concat(GetBaseTypes(testClass))
			.SelectMany(type => type.GetMembers(memberName)
				.Where(member => SymbolEqualityComparer.Default.Equals(type, testClass) ||
				                 (GetValueAccessor(member) ?? member).DeclaredAccessibility != Accessibility.Private))
			.ToArray();
		ISymbol? valueMember = members.FirstOrDefault(member
			=> member is IFieldSymbol || GetValueAccessor(member) is not null);
		if (valueMember is null or IFieldSymbol { IsConst: false, })
		{
			return string.Format(CultureInfo.InvariantCulture,
				valueMember is null
					? Resources.Mockolate0013NotFoundReason
					: Resources.Mockolate0013FieldReason,
				memberName, testClass.ToDisplayString());
		}

		if (!valueMember.IsStatic)
		{
			return string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0013NotStaticReason, memberName);
		}

		memberType = valueMember switch
		{
			IFieldSymbol field => field.Type,
			IPropertySymbol property => property.Type,
			_ => ((IMethodSymbol)valueMember).ReturnType,
		};
		// The runtime gives a parameter of a type parameter of the test method the whole value.
		return ContainsTypeParameter(parameter.Type, TypeParameterKind.Type) ||
		       MayTake(parameter.Type, memberType, compilation) ||
		       (!ConstructorRules.ContainsTypeParameter(parameter.Type) &&
		        HasAssignableElements(memberType, parameter.Type, compilation))
			? null
			: string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0013NotAssignableReason, memberName,
				memberType.ToDisplayString(), parameter.Type.ToDisplayString());
	}

	/// <summary>
	///     Mirrors <c>AutoMockRow.GetValueFrom</c>, which runs a test case for each element of a collection of the
	///     <paramref name="memberType" />: whether an element type of an array or an
	///     <see cref="System.Collections.Generic.IEnumerable{T}" /> of it is assignable to the
	///     <paramref name="parameterType" />. A collection without an element type, such as an <c>ArrayList</c>, is only
	///     checked at runtime.
	/// </summary>
	private static bool HasAssignableElements(ITypeSymbol memberType, ITypeSymbol parameterType,
		Compilation compilation)
		=> HasFittingElements(memberType, elementType => IsAssignable(elementType, parameterType, compilation));

	/// <summary>
	///     Whether the <paramref name="type" /> is a collection with an element type that <paramref name="fits" />, or a
	///     collection without an element type, such as an <c>ArrayList</c>, which is only checked at runtime.
	/// </summary>
	private static bool HasFittingElements(ITypeSymbol type, Func<ITypeSymbol, bool> fits)
		=> GetElementTypes(type) is not { } elementTypes || elementTypes.Any(fits);

	/// <summary>
	///     The element types of the array or of each <see cref="System.Collections.Generic.IEnumerable{T}" /> that the
	///     <paramref name="type" /> is or implements, none when it is no collection, or <see langword="null" /> for a
	///     collection without an element type, such as an <c>ArrayList</c>.
	/// </summary>
	private static ITypeSymbol[]? GetElementTypes(ITypeSymbol type)
	{
		if (type is IArrayTypeSymbol array)
		{
			return [array.ElementType,];
		}

		ITypeSymbol[] elementTypes = new[] { type, }.Concat(type.AllInterfaces)
			.OfType<INamedTypeSymbol>()
			.Where(candidate =>
				candidate.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)
			.Select(candidate => candidate.TypeArguments[0])
			.ToArray();
		if (elementTypes.Length > 0)
		{
			return elementTypes;
		}

		return new[] { type, }.Concat(type.AllInterfaces)
			.Any(candidate => candidate.SpecialType == SpecialType.System_Collections_IEnumerable)
			? null
			: [];
	}

	/// <summary>
	///     The method that reads a value from the <paramref name="member" />: the getter of a property or a parameterless
	///     method, or <see langword="null" /> for any other member.
	/// </summary>
	private static IMethodSymbol? GetValueAccessor(ISymbol member)
		=> member switch
		{
			IPropertySymbol { IsIndexer: false, GetMethod: { } getter, } => getter,
			IMethodSymbol { MethodKind: MethodKind.Ordinary, Parameters.Length: 0, Arity: 0, } method => method,
			_ => null,
		};

	private static void ReportAsDefaultParameters(SymbolAnalysisContext context,
		ImmutableArray<IParameterSymbol> parameters)
	{
		List<(IParameterSymbol Parameter, ITypeSymbol[] Types)> asDefaultParameters = [];
		foreach (IParameterSymbol parameter in parameters.Where(parameter =>
			         HasMarker(parameter, "AsDefaultParameterAttribute")))
		{
			ITypeSymbol?[] otherTypes = GetAsDefaultTypes(parameter);
			ITypeSymbol[] types = [parameter.Type, ..otherTypes.OfType<ITypeSymbol>(),];
			string? reason = GetAsDefaultReason(parameter, otherTypes, types, asDefaultParameters, context.Compilation);
			asDefaultParameters.Add((parameter, types));
			if (reason is not null && parameter.Locations.FirstOrDefault() is { IsInSource: true, } location)
			{
				context.ReportDiagnostic(Diagnostic.Create(AsDefaultParameterRule, location, parameter.Name, reason));
			}
		}
	}

	private static string? GetAsDefaultReason(IParameterSymbol parameter, ITypeSymbol?[] otherTypes,
		ITypeSymbol[] types, List<(IParameterSymbol Parameter, ITypeSymbol[] Types)> asDefaultParameters,
		Compilation compilation)
	{
		if (HasMarker(parameter, "NotSharedParameterAttribute"))
		{
			return Resources.Mockolate0011NotSharedReason;
		}

		foreach (ITypeSymbol? otherType in otherTypes)
		{
			if (otherType is null || !IsAssignable(parameter.Type, otherType, compilation))
			{
				return string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0011NotAssignableReason,
					otherType?.ToDisplayString() ?? "null");
			}
		}

		foreach ((IParameterSymbol other, ITypeSymbol[] otherParameterTypes) in asDefaultParameters)
		{
			if (types.FirstOrDefault(type => otherParameterTypes.Contains(type, SymbolEqualityComparer.Default)) is
			    { } sharedType)
			{
				return string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0011SameTypeReason,
					other.Name, sharedType.WithNullableAnnotation(NullableAnnotation.NotAnnotated).ToDisplayString());
			}
		}

		return null;
	}

	/// <summary>
	///     The types of the generic <c>[AsDefault&lt;T1, …&gt;]</c> attributes and the <see langword="typeof" /> arguments
	///     of the non-generic ones, with <see langword="null" /> for a <see langword="null" /> argument.
	/// </summary>
	private static ITypeSymbol?[] GetAsDefaultTypes(IParameterSymbol parameter)
		=> parameter.GetAttributes()
			.Where(attribute => IsMarker(attribute, "AsDefaultParameterAttribute"))
			.SelectMany(attribute => attribute.AttributeClass!.IsGenericType
				? attribute.AttributeClass.TypeArguments.Cast<ITypeSymbol?>()
				: attribute.ConstructorArguments
					.Where(argument => argument.Kind == TypedConstantKind.Array && !argument.IsNull)
					.SelectMany(argument => argument.Values)
					.Select(value => value.Value as ITypeSymbol))
			.ToArray();

	/// <summary>
	///     Mirrors <c>Type.IsAssignableFrom</c>, which the test parameters are checked with at runtime: it knows no
	///     lifted conversion like <see langword="int" /> to <c>long?</c>, and a <c>Nullable&lt;T&gt;</c> implements no interfaces.
	/// </summary>
	private static bool IsAssignable(ITypeSymbol source, ITypeSymbol destination, Compilation compilation)
	{
		Conversion conversion = compilation.ClassifyConversion(source, destination);
		if (conversion.IsIdentity || (conversion.IsImplicit && conversion.IsReference))
		{
			return true;
		}

		if (!conversion.IsImplicit)
		{
			return false;
		}

		if (conversion.IsNullable)
		{
			return destination is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, } nullable &&
			       SymbolEqualityComparer.Default.Equals(nullable.TypeArguments[0], source);
		}

		return conversion.IsBoxing &&
		       (source.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T ||
		        destination.SpecialType is SpecialType.System_Object or SpecialType.System_ValueType);
	}

	private static string? GetDeferredReason(IParameterSymbol parameter, ITypeSymbol? deferredType)
	{
		if (deferredType is null)
		{
			return Resources.Mockolate0012NotAFuncReason;
		}

		if (HasMarker(parameter, "AsDefaultParameterAttribute"))
		{
			return Resources.Mockolate0012AsDefaultReason;
		}

		return HasMarker(parameter, "NotSharedParameterAttribute") ? Resources.Mockolate0012NotSharedReason : null;
	}

	/// <summary>
	///     Mirror of <c>GetDeferredType</c> of the source generator: the <c>T</c> of a <c>System.Func&lt;T&gt;</c>.
	/// </summary>
	private static ITypeSymbol? GetFuncResultType(ITypeSymbol type)
		=> type is INamedTypeSymbol
		{
			Name: "Func", Arity: 1, ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
		} func
			? func.TypeArguments[0]
			: null;

	internal static bool HasMarker(IParameterSymbol parameter, string markerName)
		=> parameter.GetAttributes().Any(attribute => IsMarker(attribute, markerName));

	private static bool IsMarker(AttributeData attribute, string markerName)
		=> attribute.AttributeClass?.BaseType is { ContainingNamespace: { Name: "Integrations", } ns, } marker &&
		   AnalyzerHelpers.IsMockolateNamespace(ns.ContainingNamespace) && string.Equals(marker.Name, markerName, StringComparison.Ordinal);

	/// <summary>
	///     Why Mockolate cannot create a value of the <paramref name="type" />, or <see langword="null" /> when it can or
	///     when the type does not ask for a mock or an instance.
	/// </summary>
	/// <remarks>
	///     Framework types are often the arguments that the test framework passes, so they are never reported.
	/// </remarks>
	private static string? GetReason(ITypeSymbol type, Compilation compilation)
	{
		if (type is ITypeParameterSymbol)
		{
			return Resources.Mockolate0010TypeParameterReason;
		}

		if (type is IArrayTypeSymbol array)
		{
			return GetArrayReason(array, compilation);
		}

		if (type is not INamedTypeSymbol
		    {
			    TypeKind: TypeKind.Interface or TypeKind.Delegate or TypeKind.Class, IsStatic: false,
		    } namedType ||
		    ConstructorRules.IsFrameworkNamespace(namedType.ContainingNamespace))
		{
			return null;
		}

		if (!MockabilityAnalyzer.IsTypeAccessibleFrom(namedType, compilation.Assembly))
		{
			return Resources.Mockolate0010InaccessibleReason;
		}

		if (ConstructorRules.ContainsTypeParameter(namedType))
		{
			return Resources.Mockolate0010ContainsTypeParameterReason;
		}

		if (UsesFileLocalType(namedType))
		{
			return Resources.Mockolate0010FileLocalReason;
		}

		if (ConstructorRules.IsNestedInGenericType(namedType))
		{
			return Resources.Mockolate0010NestedInGenericTypeReason;
		}

		if (ConstructorRules.HasUsageDiagnostic(namedType))
		{
			return Resources.Mockolate0010ObsoleteReason;
		}

		if (namedType.TypeArguments.Any(UsesUnusableTypeArgument))
		{
			return Resources.Mockolate0010TypeArgumentReason;
		}

		if (namedType.TypeKind != TypeKind.Class || namedType.IsAbstract)
		{
			return GetMockReason(namedType, compilation);
		}

		if (namedType.IsGenericType)
		{
			return Resources.Mockolate0010GenericClassReason;
		}

		return HasSingleLongestConstructor(namedType, compilation)
			? null
			: Resources.Mockolate0010ConstructorReason;
	}

	private static string? GetMockReason(INamedTypeSymbol type, Compilation compilation)
	{
		if (!MockabilityAnalyzer.IsMockable(type, compilation.Assembly, out string? reason))
		{
			return string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0010NotMockableReason, reason);
		}

		if (type.TypeKind == TypeKind.Interface && HasStaticAbstractMembers(type))
		{
			return Resources.Mockolate0010StaticAbstractReason;
		}

		if (ConstructorRules.HasMemberNamedCreateMock(type, compilation.Assembly))
		{
			return Resources.Mockolate0010CreateMockMemberReason;
		}

		if (GetUnsupportedMember(type, compilation.Assembly) is { } member)
		{
			return string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0010MemberReason,
				member.ToDisplayString());
		}

		return type.TypeKind == TypeKind.Class && !HasCallableMockConstructor(type, compilation)
			? Resources.Mockolate0010ParameterlessConstructorReason
			: null;
	}

	private static string? GetArrayReason(IArrayTypeSymbol array, Compilation compilation)
	{
		if (ConstructorRules.ContainsTypeParameter(array))
		{
			return Resources.Mockolate0010ContainsTypeParameterReason;
		}

		if (!MockabilityAnalyzer.IsTypeAccessibleFrom(array, compilation.Assembly))
		{
			return Resources.Mockolate0010InaccessibleReason;
		}

		if (UsesFileLocalType(array))
		{
			return Resources.Mockolate0010FileLocalReason;
		}

		return UsesUnusableTypeArgument(array.ElementType) ? Resources.Mockolate0010TypeArgumentReason : null;
	}

	private static bool UsesFileLocalType(ITypeSymbol type)
		=> type switch
		{
			IArrayTypeSymbol array => UsesFileLocalType(array.ElementType),
			INamedTypeSymbol named => ConstructorRules.IsFileLocal(named) || named.TypeArguments.Any(UsesFileLocalType),
			_ => false,
		};

	private static bool UsesUnusableTypeArgument(ITypeSymbol type)
		=> ConstructorRules.UsesUnusableType(type) || UsesTypeNestedInGenericType(type);

	private static bool UsesTypeNestedInGenericType(ITypeSymbol type)
		=> type switch
		{
			IArrayTypeSymbol array => UsesTypeNestedInGenericType(array.ElementType),
			INamedTypeSymbol named => ConstructorRules.IsNestedInGenericType(named) ||
			                          named.TypeArguments.Any(UsesTypeNestedInGenericType),
			_ => false,
		};

	/// <summary>
	///     Mirror of <c>HasCompilableMockMembers</c> of the source generator: a member that the mock of
	///     <paramref name="type" /> cannot implement without an error or a warning.
	/// </summary>
	private static ISymbol? GetUnsupportedMember(INamedTypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		// A delegate mock only implements Invoke, not the virtual members of MulticastDelegate.
		if (type.DelegateInvokeMethod is { } invoke)
		{
			return invoke.ReturnsByRef || invoke.ReturnsByRefReadonly || IsUnsupportedMember(invoke, isClass: true) ? invoke : null;
		}

		bool isClass = type.TypeKind != TypeKind.Interface;
		HashSet<ISymbol> overridden = GetOverriddenMembers(type);
		IEnumerable<ITypeSymbol> types = [type, ..type.AllInterfaces, ..GetBaseTypes(type),];
		return types.SelectMany(declaring => declaring.GetMembers())
			.FirstOrDefault(member => !overridden.Contains(member) &&
			                          IsImplementedByMock(member, type, isClass, sourceAssembly) &&
			                          IsUnsupportedMember(member, isClass));
	}

	private static IEnumerable<ITypeSymbol> GetBaseTypes(ITypeSymbol type)
	{
		for (ITypeSymbol? baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
		{
			yield return baseType;
		}
	}

	/// <summary>
	///     The base members with an override in the hierarchy: the mock implements the override, or nothing when it is
	///     sealed.
	/// </summary>
	private static HashSet<ISymbol> GetOverriddenMembers(ITypeSymbol type)
	{
		HashSet<ISymbol> overridden = new(SymbolEqualityComparer.Default);
		foreach (ISymbol member in new[] { type, }.Concat(GetBaseTypes(type)).SelectMany(current => current.GetMembers()))
		{
			ISymbol? baseMember = member switch
			{
				IMethodSymbol method => method.OverriddenMethod,
				IPropertySymbol property => property.OverriddenProperty,
				IEventSymbol @event => @event.OverriddenEvent,
				_ => null,
			};
			if (baseMember is not null)
			{
				overridden.Add(baseMember);
			}
		}

		return overridden;
	}

	private static bool IsImplementedByMock(ISymbol member, INamedTypeSymbol type, bool isClass,
		IAssemblySymbol sourceAssembly)
		=> member is { IsStatic: false, IsSealed: false, } &&
		   (member.IsAbstract || member.IsVirtual || member.IsOverride) &&
		   !(isClass && member.ContainingType.TypeKind == TypeKind.Interface &&
		     type.FindImplementationForInterfaceMember(member) is not null) &&
		   MockabilityAnalyzer.IsAccessibleFrom(member, sourceAssembly) &&
		   GetSignatureTypes(member).All(signatureType =>
			   MockabilityAnalyzer.IsTypeAccessibleFrom(signatureType, sourceAssembly));

	private static bool IsUnsupportedMember(ISymbol member, bool isClass)
		=> (!isClass && member is { IsAbstract: true, } && member.DeclaredAccessibility != Accessibility.Public) ||
		   ConstructorRules.HasUsageDiagnostic(member) ||
		   member switch
		   {
			   IPropertySymbol property => (property.Type.IsRefLikeType &&
			                                (property.ReturnsByRef || property.ReturnsByRefReadonly)) ||
			                               property.Parameters.Any(IsRefReadOnlyRefStruct),
			   IMethodSymbol method => method.TypeParameters.Any(typeParameter => typeParameter.AllowsRefLikeType) ||
			                           method.Parameters.Any(IsRefReadOnlyRefStruct) ||
			                           method is { RefKind: not RefKind.None, ReturnType.IsRefLikeType: true, },
			   _ => false,
		   } ||
		   MockabilityAnalyzer.FindPointerType(member) is not null ||
		   GetSignatureTypes(member).Any(ConstructorRules.UsesUnusableType);

	private static bool IsRefReadOnlyRefStruct(IParameterSymbol parameter)
		=> parameter is { RefKind: RefKind.RefReadOnlyParameter, Type.IsRefLikeType: true, };

	private static IEnumerable<ITypeSymbol> GetSignatureTypes(ISymbol member)
		=> member switch
		{
			IMethodSymbol method =>
			[
				method.ReturnType,
				..method.Parameters.Select(parameter => parameter.Type),
				..method.TypeParameters.SelectMany(typeParameter => typeParameter.ConstraintTypes),
			],
			IPropertySymbol property => [property.Type, ..property.Parameters.Select(parameter => parameter.Type),],
			IEventSymbol @event => [@event.Type,],
			_ => [],
		};

	/// <summary>
	///     Mirror of <c>MockClass.ConstructorWithoutArguments</c> of the source generator.
	/// </summary>
	private static bool HasCallableMockConstructor(INamedTypeSymbol type, Compilation compilation)
	{
		IMethodSymbol[] constructors = type.Constructors
			.Where(constructor =>
				constructor.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected
					or Accessibility.ProtectedOrInternal &&
				constructor.Parameters.All(parameter =>
					MockabilityAnalyzer.IsTypeAccessibleFrom(parameter.Type, compilation.Assembly)))
			.ToArray();
		return MockConstructorSelector.FindConstructorWithoutArguments(constructors, compilation) is { } selected
			? !ConstructorRules.HasUsageDiagnostic(constructors[selected])
			: HasConstructorWithDependencies(type, compilation.Assembly);
	}

	/// <summary>
	///     Mirror of <c>GetDependencyConstructor</c> of the source generator: the single constructor with the most
	///     parameters that <c>CreateMock()</c> fills, which must not be obsolete.
	/// </summary>
	private static bool HasConstructorWithDependencies(INamedTypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		IMethodSymbol[] candidates = type.InstanceConstructors
			.Where(constructor => constructor.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected
				                      or Accessibility.ProtectedOrInternal &&
			                      constructor.Parameters.Length > 0 &&
			                      !ConstructorRules.HasUsageDiagnostic(constructor) &&
			                      constructor.Parameters.All(parameter =>
				                      MockabilityAnalyzer.IsTypeAccessibleFrom(parameter.Type, sourceAssembly) &&
				                      parameter.RefKind is RefKind.None or RefKind.In &&
				                      !parameter.Type.IsRefLikeType &&
				                      parameter.Type is not (IPointerTypeSymbol or IFunctionPointerTypeSymbol)))
			.OrderByDescending(constructor => constructor.Parameters.Length)
			.ToArray();
		return candidates.Length > 0 &&
		       (candidates.Length == 1 || candidates[0].Parameters.Length != candidates[1].Parameters.Length);
	}

	private static bool HasStaticAbstractMembers(INamedTypeSymbol type)
		=> type.GetMembers().Concat(type.AllInterfaces.SelectMany(@interface => @interface.GetMembers()))
			.Any(member => member is { IsStatic: true, IsAbstract: true, });

	/// <summary>
	///     Mirror of <c>GetSutConstructor</c> of the source generator.
	/// </summary>
	private static bool HasSingleLongestConstructor(INamedTypeSymbol type, Compilation compilation)
	{
		IMethodSymbol[] constructors = ConstructorRules.GetUsableConstructors(type, compilation);
		return constructors.Length == 1 ||
		       (constructors.Length > 1 && constructors[0].Parameters.Length != constructors[1].Parameters.Length);
	}

	/// <summary>
	///     The number of values that the <paramref name="attribute" /> supplies for the first parameters: the elements of
	///     the <see langword="params" /> array of an attribute like <c>AutoMockArguments</c>, where a single
	///     <see langword="null" /> is one value. Another attribute supplies none.
	/// </summary>
	private static int GetSuppliedArgumentCount(AttributeData attribute)
	{
		if (attribute.AttributeConstructor is not { Parameters.Length: 1, } constructor ||
		    attribute.ConstructorArguments.Length != 1 ||
		    constructor.Parameters[0] is not
		    {
			    IsParams: true, Type: IArrayTypeSymbol { ElementType.SpecialType: SpecialType.System_Object, },
		    } ||
		    attribute.ConstructorArguments[0] is not { Kind: TypedConstantKind.Array, } arguments)
		{
			return 0;
		}

		if (arguments.IsNull)
		{
			return 1;
		}

		return arguments.Values.Length;
	}

	internal static bool IsMockDataSourceAttribute(AttributeData attribute)
		=> attribute.AttributeClass is { } attributeClass &&
		   attributeClass.AllInterfaces.Any(@interface
			   => @interface is { Name: "IMockDataSource", ContainingNamespace: { Name: "Internals", } ns, } &&
			      AnalyzerHelpers.IsMockolateNamespace(ns.ContainingNamespace));
}

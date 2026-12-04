using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Entities;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators;

internal static partial class MockGeneratorHelpers
{
	/// <summary>
	///     The constructors of the class <paramref name="type" /> that a mock can call (see
	///     <see cref="MockConstructorSelector.IsCallableFromMock" />).
	/// </summary>
	/// <remarks>
	///     Parameter types are named verbatim in <c>MockExtensionsForXXX</c>, which does not derive from the mocked type:
	///     a type reachable only through inheritance would cause CS0122 there and CS0051 on the generated
	///     <see langword="public" /> constructor.
	///     A pointer type can only be named in an unsafe context (see <see cref="Helpers.HasPointerInSignature" />).
	/// </remarks>
	internal static IMethodSymbol[] GetMockConstructors(INamedTypeSymbol type, IAssemblySymbol sourceAssembly)
		=> type.InstanceConstructors
			.Where(constructor => MockConstructorSelector.IsCallableFromMock(constructor, sourceAssembly) &&
			                      constructor.Parameters.All(parameter =>
				                      Helpers.IsAccessibleFrom(parameter.Type, sourceAssembly) &&
				                      !Helpers.UsesPointerType(parameter.Type)))
			.ToArray();

	/// <summary>
	///     Selects the constructor of the class mock that <c>CreateMock()</c> calls without arguments or fills with
	///     dependencies (see <see cref="MockConstructorSelector.SelectMockConstructor" />).
	/// </summary>
	internal static (int? WithoutArguments, int? WithDependencies) SelectMockConstructor(IMethodSymbol[] constructors,
		Compilation compilation)
		=> MockConstructorSelector.SelectMockConstructor(constructors, compilation, CanFillDependencies,
			HasUsageDiagnostic);

	/// <summary>
	///     Whether <c>CreateMock()</c> can fill the parameters of the <paramref name="constructor" /> with dependencies.
	/// </summary>
	/// <remarks>
	///     A parameter of a ref struct type cannot be filled from the object array of constructor parameters, which the
	///     mock also stores. A <see langword="ref" />, <see langword="out" /> or <see langword="ref readonly" />
	///     parameter expects a variable of the caller, so its constructor is not filled either.
	/// </remarks>
	private static bool CanFillDependencies(IMethodSymbol constructor)
		=> !HasUsageDiagnostic(constructor) &&
		   constructor.Parameters.All(parameter => parameter.RefKind is RefKind.None or RefKind.In &&
		                                           !parameter.Type.IsRefLikeType &&
		                                           parameter.Type is not (IPointerTypeSymbol or IFunctionPointerTypeSymbol));

	/// <summary>
	///     How <c>CreateMock()</c> fills each parameter of the <paramref name="constructor" />.
	/// </summary>
	internal static ConstructorDependency[] GetConstructorDependencies(IMethodSymbol constructor,
		Compilation compilation)
		=> constructor.Parameters
			.Select(parameter =>
			{
				ITypeSymbol type = parameter.Type.WithDynamicAsObject(compilation);
				string? mockType = !parameter.IsParams &&
				                   IsDependencyMockable(type.WithNullableAnnotation(NullableAnnotation.NotAnnotated),
					                   compilation)
					? ToFullName(Normalize(type, compilation))
					: null;
				return new ConstructorDependency(mockType,
					parameter.Type.NullableAnnotation == NullableAnnotation.Annotated ||
					parameter.Type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T);
			})
			.ToArray();

	/// <summary>
	///     The types that <c>CreateMock()</c> mocks for the constructor dependencies of the class <paramref name="type" />.
	/// </summary>
	internal static IEnumerable<ITypeSymbol> GetConstructorDependencyMockTypes(ITypeSymbol type,
		Compilation compilation)
	{
		if (type is not INamedTypeSymbol { TypeKind: TypeKind.Class, } namedType)
		{
			return [];
		}

		IMethodSymbol[] constructors = GetMockConstructors(namedType, compilation.Assembly);
		if (SelectMockConstructor(constructors, compilation).WithDependencies is not { } index)
		{
			return [];
		}

		return constructors[index].Parameters
			.Where(parameter => !parameter.IsParams)
			.Select(parameter => parameter.Type.WithDynamicAsObject(compilation)
				.WithNullableAnnotation(NullableAnnotation.NotAnnotated))
			.Where(parameterType => IsDependencyMockable(parameterType, compilation))
			.ToArray();
	}

	/// <summary>
	///     Creates the mock of a dependency like a mock discovered for auto-mocking: in one spelling without nullable
	///     annotations and with a nullable-oblivious receiver, so that every spelling of the type uses it without a
	///     warning.
	/// </summary>
	private static IEnumerable<MockClass> CreateDependencyMockClasses(ITypeSymbol type, Compilation compilation)
	{
		if (Normalize(type, compilation) is not INamedTypeSymbol normalized)
		{
			yield break;
		}

		yield return GetOrCreateDiscoveredMockClass(normalized, compilation);
		foreach (INamedTypeSymbol adapterReturnType in GetAdapterMockedReturnTypes(normalized).OfType<INamedTypeSymbol>())
		{
			yield return GetOrCreateDiscoveredMockClass(adapterReturnType, compilation);
		}
	}

	private static MockClass GetOrCreateDiscoveredMockClass(INamedTypeSymbol type, Compilation compilation)
		=> EntityCache.Current is { } cache
			? cache.GetOrAddDiscoveredMock(type, discovered => CreateDiscoveredMockClass(discovered, compilation))
			: CreateDiscoveredMockClass(type, compilation);

	private static string ToFullName(ITypeSymbol type)
		=> type.ToQualifiedDisplayString(Helpers.TypeDisplayFormat);

	/// <summary>
	///     Whether the generated code can call a constructor of <paramref name="type" />.
	/// </summary>
	private static bool IsConstructibleSut(INamedTypeSymbol type, Compilation compilation)
		=> type is { TypeKind: TypeKind.Class, IsAbstract: false, IsStatic: false, IsGenericType: false, } &&
		   !ContainsTypeParameter(type) &&
		   !UsesTypeNestedInGenericType(type) &&
		   !IsFileLocal(type) &&
		   !HasUsageDiagnostic(type) &&
		   Helpers.IsAccessibleFrom(type, compilation.Assembly);

	/// <summary>
	///     A file-local type is not visible to the generated file.
	/// </summary>
	private static bool IsFileLocal(INamedTypeSymbol type)
	{
		for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
		{
			if (current.IsFileLocal)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	///     Only interfaces that the generator can mock without the checks of the <c>MockabilityAnalyzer</c> are mocked,
	///     because no <c>CreateMock</c> call in the user code names them. Framework interfaces such as
	///     <c>IEnumerable&lt;T&gt;</c> would be mocks that return <see langword="null" />, so only the interfaces with a
	///     <see cref="MockAdapter" />, e.g. <c>ILogger</c>, <c>ILogger&lt;T&gt;</c> or <c>IMemoryCache</c>, for which
	///     Mockolate has dedicated mocks, and the interfaces of the
	///     <see cref="AutoMockingOptions.BuiltInIncludedNamespaces" />, e.g. <c>IFileSystem</c>, are mocked from the
	///     framework namespaces.
	/// </summary>
	private static bool IsDependencyMockable(ITypeSymbol type, Compilation compilation)
		=> type is INamedTypeSymbol namedType &&
		   (!IsFrameworkNamespace(namedType.ContainingNamespace) || IsAdaptedInterface(namedType) ||
		    AutoMockingOptions.IsBuiltIn(namedType.ContainingNamespace.ToDisplayString())) &&
		   CanBeMockedImplicitly(namedType, compilation.Assembly);

	private static bool IsAdaptedInterface(INamedTypeSymbol type)
		=> MockAdapter.All.Any(adapter => string.Equals(type.Name, adapter.TargetMetadataName, StringComparison.Ordinal) &&
		                                  string.Equals(type.ContainingNamespace.ToDisplayString(), adapter.TargetNamespace, StringComparison.Ordinal));

	/// <summary>
	///     The constructor that the generated code calls with <see langword="new" />: among those it can call without
	///     warnings, the only one marked with <c>[ActivatorUtilitiesConstructor]</c>, or else the one with the most
	///     parameters, or <see langword="null" /> when several share that count (see
	///     <see cref="MockConstructorSelector.FindDependencyConstructor" />).
	/// </summary>
	/// <remarks>
	///     A constructor that leaves <see langword="required" /> members unset cannot be called (CS9035), and parameters of
	///     a ref struct type can neither be stored nor be optional.
	/// </remarks>
	private static IMethodSymbol? GetSutConstructor(INamedTypeSymbol type, Compilation compilation)
	{
		bool hasRequiredMembers = HasRequiredMembers(type);
		IMethodSymbol[] candidates = type.InstanceConstructors
			.Where(constructor => !constructor.IsVararg &&
			                      !HasUsageDiagnostic(constructor) &&
			                      (!hasRequiredMembers || HasSetsRequiredMembers(constructor)) &&
			                      MockConstructorSelector.IsCallableFromCreation(constructor, compilation) &&
			                      constructor.Parameters.All(parameter =>
				                      parameter.RefKind is RefKind.None or RefKind.In &&
				                      !parameter.Type.IsRefLikeType &&
				                      !UsesUnusableType(parameter.Type) &&
				                      Helpers.IsAccessibleFrom(parameter.Type, compilation.Assembly)))
			.ToArray();
		return MockConstructorSelector.FindDependencyConstructor(candidates, _ => true) is { } index
			? candidates[index]
			: null;
	}

	private static bool HasRequiredMembers(INamedTypeSymbol type)
	{
		for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
		{
			if (current.GetMembers().Any(member => member is IPropertySymbol { IsRequired: true, } or
				    IFieldSymbol { IsRequired: true, }))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasSetsRequiredMembers(IMethodSymbol constructor)
		=> constructor.GetAttributes().Any(attribute => attribute.AttributeClass is
		{
			Name: "SetsRequiredMembersAttribute",
			ContainingNamespace:
			{
				Name: "CodeAnalysis",
				ContainingNamespace:
				{
					Name: "Diagnostics", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
				},
			},
		});
}

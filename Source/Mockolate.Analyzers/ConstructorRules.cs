using System.Linq;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.Analyzers;

/// <summary>
///     Mirrors of the rules by which the source generator decides which classes it can create with their constructor.
/// </summary>
internal static class ConstructorRules
{
	/// <summary>
	///     Why the generator emits no <c>CreateMock(out ...)</c> for the <paramref name="type" />, or
	///     <see langword="null" /> when it does.
	/// </summary>
	internal static string? GetSealedClassReason(INamedTypeSymbol type, Compilation compilation)
		=> GetShapeReason(type) ?? GetUsabilityReason(type, compilation) ?? GetConstructorReason(type, compilation);

	private static string? GetShapeReason(INamedTypeSymbol type)
	{
		if (type.TypeKind != TypeKind.Class || !(type.IsSealed || type.IsRecord))
		{
			return "CreateMock(out ...) is only for sealed classes and records; use CreateMock() and Mock.ConstructorArgument<T>()";
		}

		if (type.IsStatic || type.IsAbstract)
		{
			return "type is static or abstract";
		}

		if (type.IsGenericType || ContainsTypeParameter(type) || IsNestedInGenericType(type))
		{
			return "type is generic or nested in a generic type";
		}

		return null;
	}

	private static string? GetUsabilityReason(INamedTypeSymbol type, Compilation compilation)
	{
		if (IsFileLocal(type) || !IsAccessible(type, compilation.Assembly))
		{
			return "type is not accessible from the generated code";
		}

		if (HasUsageDiagnostic(type))
		{
			return "type is obsolete or experimental";
		}

		if (IsFrameworkNamespace(type.ContainingNamespace))
		{
			return "type is declared in the System, Microsoft or Windows namespace";
		}

		if (HasMemberNamedCreateMock(type, compilation.Assembly))
		{
			return "type has a member named CreateMock, which would hide the generated extension";
		}

		return null;
	}

	private static string? GetConstructorReason(INamedTypeSymbol type, Compilation compilation)
		=> GetCreationConstructor(type, compilation) is null
			? "type has no single accessible constructor with the most parameters or marked with [ActivatorUtilitiesConstructor] that Mockolate can call"
			: null;

	/// <summary>
	///     Mirror of <c>GetSutConstructor</c> in the generator: the constructor that the generated code calls with
	///     <see langword="new" />, or <see langword="null" /> when there is none.
	/// </summary>
	internal static IMethodSymbol? GetCreationConstructor(INamedTypeSymbol type, Compilation compilation)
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
				                      IsAccessible(parameter.Type, compilation.Assembly)))
			.ToArray();
		return MockConstructorSelector.FindDependencyConstructor(candidates, _ => true) is { } index
			? candidates[index]
			: null;
	}

	/// <summary>
	///     Mirror of <c>HasMemberNamedCreateMock</c> in the generator: the generator skips a type with a member named
	///     <c>CreateMock</c>, also of one of its interfaces, and a type whose base class has a member of that name that may
	///     hide the generated extension: a non-private static method, or an event, field or property that can be invoked.
	/// </summary>
	internal static bool HasMemberNamedCreateMock(INamedTypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		if (!type.GetMembers("CreateMock").IsEmpty ||
		    type.AllInterfaces.Any(@interface => !@interface.GetMembers("CreateMock").IsEmpty))
		{
			return true;
		}

		for (INamedTypeSymbol? current = type.BaseType; current is not null; current = current.BaseType)
		{
			if (current.GetMembers("CreateMock").Any(member => MayHideCreateMock(member, sourceAssembly)))
			{
				return true;
			}
		}

		return false;
	}

	private static bool MayHideCreateMock(ISymbol member, IAssemblySymbol sourceAssembly)
		=> IsVisibleTo(member, sourceAssembly) &&
		   member switch
		   {
			   IMethodSymbol method => method.IsStatic,
			   IEventSymbol => true,
			   IFieldSymbol field => IsInvocable(field.Type),
			   IPropertySymbol property => IsInvocable(property.Type),
			   _ => false,
		   };

	private static bool IsInvocable(ITypeSymbol type)
		=> type.TypeKind is TypeKind.Delegate or TypeKind.Dynamic or TypeKind.FunctionPointer;

	// An internal member of another assembly without InternalsVisibleTo cannot hide anything; a protected one can, from a
	// derived class that calls CreateMock.
	private static bool IsVisibleTo(ISymbol member, IAssemblySymbol sourceAssembly)
		=> member.DeclaredAccessibility switch
		{
			Accessibility.Private => false,
			Accessibility.Internal or Accessibility.ProtectedAndInternal => member.ContainingAssembly.GivesAccessTo(sourceAssembly),
			_ => true,
		};

	internal static bool IsFrameworkNamespace(INamespaceSymbol? namespaceSymbol)
	{
		while (namespaceSymbol is { ContainingNamespace.IsGlobalNamespace: false, })
		{
			namespaceSymbol = namespaceSymbol.ContainingNamespace;
		}

		return namespaceSymbol?.Name is "System" or "Microsoft" or "Windows";
	}

	internal static bool IsFileLocal(INamedTypeSymbol type)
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

	internal static bool IsNestedInGenericType(INamedTypeSymbol type)
	{
		for (INamedTypeSymbol? current = type.ContainingType; current is not null; current = current.ContainingType)
		{
			if (current.IsGenericType)
			{
				return true;
			}
		}

		return false;
	}

	internal static bool ContainsTypeParameter(ITypeSymbol type)
		=> type switch
		{
			ITypeParameterSymbol => true,
			IArrayTypeSymbol array => ContainsTypeParameter(array.ElementType),
			IPointerTypeSymbol pointer => ContainsTypeParameter(pointer.PointedAtType),
			INamedTypeSymbol named => named.TypeArguments.Any(ContainsTypeParameter) ||
			                          (named.ContainingType is { } containingType && ContainsTypeParameter(containingType)),
			_ => false,
		};

	internal static bool HasUsageDiagnostic(ISymbol symbol)
		=> symbol.GetAttributes().Any(attribute => attribute.AttributeClass is
		   {
			   Name: "ObsoleteAttribute",
			   ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
		   } or
		   {
			   Name: "ExperimentalAttribute",
			   ContainingNamespace:
			   {
				   Name: "CodeAnalysis",
				   ContainingNamespace:
				   {
					   Name: "Diagnostics", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
				   },
			   },
		   } or
		   {
			   Name: "RequiresPreviewFeaturesAttribute",
			   ContainingNamespace:
			   {
				   Name: "Versioning",
				   ContainingNamespace:
				   {
					   Name: "Runtime", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
				   },
			   },
		   }) ||
		   (symbol.ContainingType is { } containingType && HasUsageDiagnostic(containingType));

	internal static bool UsesUnusableType(ITypeSymbol type)
		=> type switch
		{
			IPointerTypeSymbol or IFunctionPointerTypeSymbol => true,
			IArrayTypeSymbol array => UsesUnusableType(array.ElementType),
			INamedTypeSymbol named => HasUsageDiagnostic(named) ||
			                          (named.IsRefLikeType && !IsSpan(named)) ||
			                          (named.TypeKind == TypeKind.Interface && HasStaticAbstractMembers(named)) ||
			                          named.TypeArguments.Any(UsesUnusableType),
			_ => false,
		};

	private static bool IsSpan(INamedTypeSymbol type)
		=> type is
		{
			Name: "Span" or "ReadOnlySpan", Arity: 1,
			ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
		};

	private static bool HasStaticAbstractMembers(INamedTypeSymbol type)
		=> type.GetMembers().Concat(type.AllInterfaces.SelectMany(i => i.GetMembers()))
			.Any(member => member is { IsStatic: true, IsAbstract: true, });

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

	/// <summary>
	///     Mirror of <c>Helpers.IsAccessibleFrom</c> in the generator.
	/// </summary>
	private static bool IsAccessible(ITypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		switch (type)
		{
			case IArrayTypeSymbol array:
				return IsAccessible(array.ElementType, sourceAssembly);
			case IPointerTypeSymbol pointer:
				return IsAccessible(pointer.PointedAtType, sourceAssembly);
			case INamedTypeSymbol named:
				for (INamedTypeSymbol? t = named; t is not null; t = t.ContainingType)
				{
					if (!IsDeclarationAccessible(t) ||
					    !t.TypeArguments.All(argument => IsAccessible(argument, sourceAssembly)))
					{
						return false;
					}
				}

				return true;
			default:
				return true;
		}

		bool IsDeclarationAccessible(INamedTypeSymbol candidate)
			=> candidate.DeclaredAccessibility switch
			{
				Accessibility.Public => true,
				Accessibility.Internal or Accessibility.ProtectedOrInternal =>
					SymbolEqualityComparer.Default.Equals(candidate.ContainingAssembly, sourceAssembly) ||
					candidate.ContainingAssembly?.GivesAccessTo(sourceAssembly) == true,
				_ => false,
			};
	}
}

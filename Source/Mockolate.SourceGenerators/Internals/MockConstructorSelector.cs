using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     Selects the constructor that a class mock calls without arguments or fills with dependencies, and the
///     constructor that <c>CreateMock(out ...)</c> calls.
/// </summary>
/// <remarks>
///     Linked into the analyzers, so that their diagnostics judge the constructors that the generator selects.
/// </remarks>
internal static class MockConstructorSelector
{
	/// <summary>
	///     Whether a class mock, which derives from the type of the <paramref name="constructor" /> in the
	///     <paramref name="sourceAssembly" />, can call it: a <see langword="public" />, <see langword="protected" /> or
	///     <see langword="protected internal" /> constructor, and an <see langword="internal" /> or
	///     <see langword="private protected" /> one when the <paramref name="sourceAssembly" /> declares the type or
	///     has access to its internals through <c>[InternalsVisibleTo]</c>.
	/// </summary>
	internal static bool IsCallableFromMock(IMethodSymbol constructor, IAssemblySymbol sourceAssembly)
		=> !constructor.IsStatic &&
		   constructor.DeclaredAccessibility switch
		   {
			   Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal => true,
			   Accessibility.Internal or Accessibility.ProtectedAndInternal =>
				   SymbolEqualityComparer.Default.Equals(constructor.ContainingAssembly, sourceAssembly) ||
				   constructor.ContainingAssembly?.GivesAccessTo(sourceAssembly) == true,
			   _ => false,
		   };

	/// <summary>
	///     Whether the code of the <paramref name="compilation" />, which does not derive from the type, can call the
	///     <paramref name="constructor" /> with <see langword="new" />: a <see langword="public" /> constructor, and an
	///     <see langword="internal" /> or <see langword="protected internal" /> one when the compilation declares the
	///     type or has access to its internals through <c>[InternalsVisibleTo]</c>.
	/// </summary>
	internal static bool IsCallableFromCreation(IMethodSymbol constructor, Compilation compilation)
		=> !constructor.IsStatic && compilation.IsSymbolAccessibleWithin(constructor, compilation.Assembly);

	/// <summary>
	///     Whether the <paramref name="constructor" /> is marked with
	///     <c>Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructorAttribute</c>, which is matched by
	///     name, so that the package needs no reference.
	/// </summary>
	internal static bool IsActivatorUtilitiesConstructor(IMethodSymbol constructor)
		=> constructor.GetAttributes().Any(attribute => attribute.AttributeClass is
		{
			Name: "ActivatorUtilitiesConstructorAttribute",
			ContainingNamespace:
			{
				Name: "DependencyInjection",
				ContainingNamespace:
				{
					Name: "Extensions",
					ContainingNamespace: { Name: "Microsoft", ContainingNamespace.IsGlobalNamespace: true, },
				},
			},
		});

	/// <summary>
	///     Selects the constructor of a class mock that <c>CreateMock()</c> calls: the only one marked with
	///     <c>[ActivatorUtilitiesConstructor]</c> (see <see cref="IsActivatorUtilitiesConstructor" />), else the one
	///     that <c>new T()</c> calls (see <see cref="FindConstructorWithoutArguments" />), or else the one with the most
	///     parameters (see <see cref="FindDependencyConstructor" />).
	/// </summary>
	/// <remarks>
	///     Like <c>ActivatorUtilities</c>, the marked constructor wins even over a parameterless one. It is filled with
	///     dependencies when <paramref name="canFill" /> holds for it, and otherwise called without arguments when
	///     that is possible and it is not obsolete. A marked constructor that is neither, one that
	///     <c>ActivatorUtilities</c> would not see (see <see cref="CanBeMarked" />), and the attribute on several
	///     such constructors are ignored.
	/// </remarks>
	/// <param name="constructors">The constructors that the mock can call (see <see cref="IsCallableFromMock" />).</param>
	/// <param name="compilation">The compilation that creates the mock.</param>
	/// <param name="canFill">Whether <c>CreateMock()</c> can fill the parameters of a constructor.</param>
	/// <param name="hasUsageDiagnostic">Whether a call of a constructor reports a warning, e.g. because it is obsolete.</param>
	internal static (int? WithoutArguments, int? WithDependencies) SelectMockConstructor(
		IMethodSymbol[] constructors, Compilation compilation, Func<IMethodSymbol, bool> canFill,
		Func<IMethodSymbol, bool> hasUsageDiagnostic)
	{
		if (FindMarkedConstructor(constructors, constructor => CanFillWithParameters(constructor) ||
		                                                       (IsCallableWithoutArguments(constructor) &&
		                                                        !hasUsageDiagnostic(constructor))) is { } marked)
		{
			return CanFillWithParameters(constructors[marked]) ? (null, marked) : (marked, null);
		}

		if (FindConstructorWithoutArguments(constructors, compilation) is { } withoutArguments)
		{
			return (withoutArguments, null);
		}

		return (null, FindDependencyConstructor(constructors, CanFillWithParameters));

		bool CanFillWithParameters(IMethodSymbol constructor)
			=> constructor.Parameters.Length > 0 && canFill(constructor);
	}

	/// <summary>
	///     Whether <c>[ActivatorUtilitiesConstructor]</c> counts on the <paramref name="constructor" />: like
	///     <c>ActivatorUtilities</c>, only on a <see langword="public" /> constructor, and on an abstract class, which
	///     <c>ActivatorUtilities</c> cannot create, also on a <see langword="protected" /> or
	///     <see langword="protected internal" /> one.
	/// </summary>
	private static bool CanBeMarked(IMethodSymbol constructor)
		=> constructor.DeclaredAccessibility == Accessibility.Public ||
		   (constructor.ContainingType is { IsAbstract: true, } &&
		    constructor.DeclaredAccessibility is Accessibility.Protected or Accessibility.ProtectedOrInternal);

	/// <summary>
	///     The index of the only constructor among the <paramref name="constructors" /> for which
	///     <paramref name="isUsable" /> holds that is marked with <c>[ActivatorUtilitiesConstructor]</c> where the
	///     attribute counts (see <see cref="CanBeMarked" />), or
	///     <see langword="null" /> when none or several are.
	/// </summary>
	private static int? FindMarkedConstructor(IReadOnlyList<IMethodSymbol> constructors,
		Func<IMethodSymbol, bool> isUsable)
	{
		int? marked = null;
		for (int index = 0; index < constructors.Count; index++)
		{
			IMethodSymbol constructor = constructors[index];
			if (!CanBeMarked(constructor) || !IsActivatorUtilitiesConstructor(constructor) || !isUsable(constructor))
			{
				continue;
			}

			if (marked is not null)
			{
				return null;
			}

			marked = index;
		}

		return marked;
	}

	/// <summary>
	///     The index of the constructor that is filled with dependencies, among the <paramref name="constructors" />
	///     for which <paramref name="canFill" /> holds: the only one marked with <c>[ActivatorUtilitiesConstructor]</c>
	///     (see <see cref="IsActivatorUtilitiesConstructor" />), or else the one with the most parameters, or
	///     <see langword="null" /> when several share that count.
	/// </summary>
	/// <remarks>
	///     Like <c>ActivatorUtilities</c>, the marked constructor wins regardless of its number of parameters. When
	///     several fillable constructors are marked, the attribute is ignored, and it only counts where
	///     <c>ActivatorUtilities</c> sees it (see <see cref="CanBeMarked" />).
	/// </remarks>
	internal static int? FindDependencyConstructor(IReadOnlyList<IMethodSymbol> constructors,
		Func<IMethodSymbol, bool> canFill)
	{
		if (FindMarkedConstructor(constructors, canFill) is { } marked)
		{
			return marked;
		}

		int? longest = null;
		int count = -1;
		bool isTied = false;
		for (int index = 0; index < constructors.Count; index++)
		{
			IMethodSymbol constructor = constructors[index];
			if (!canFill(constructor))
			{
				continue;
			}

			if (constructor.Parameters.Length > count)
			{
				longest = index;
				count = constructor.Parameters.Length;
				isTied = false;
			}
			else if (constructor.Parameters.Length == count)
			{
				isTied = true;
			}
		}

		return isTied ? null : longest;
	}

	/// <summary>
	///     Resolves <c>new T()</c> like the C# compiler: the first declared constructor that can be called without
	///     arguments and that no other such constructor is better than. Where C# reports an ambiguity, this is the
	///     first declared of the ambiguous constructors.
	/// </summary>
	internal static int? FindConstructorWithoutArguments(IMethodSymbol[] constructors, Compilation compilation)
	{
		IMethodSymbol[] candidates = constructors.Where(IsCallableWithoutArguments).ToArray();
		for (int i = 0; i < constructors.Length; i++)
		{
			IMethodSymbol current = constructors[i];
			if (IsCallableWithoutArguments(current) &&
			    !candidates.Any(candidate => IsBetterWithoutArguments(candidate, current, compilation)))
			{
				return i;
			}
		}

		return null;
	}

	private static bool IsCallableWithoutArguments(IMethodSymbol constructor)
		=> constructor.Parameters.All(p => p.HasExplicitDefaultValue || p.IsParams);

	/// <remarks>
	///     The better function member rules for a call without arguments: a constructor applicable in its normal form
	///     beats one with a <see langword="params" /> parameter, which is only applicable in its expanded form. Then one
	///     that needs no default values beats one that does. Two expanded forms with the same number of parameters
	///     are decided by the better collection conversion from the empty collection to their
	///     <see langword="params" /> types.
	/// </remarks>
	private static bool IsBetterWithoutArguments(IMethodSymbol constructor, IMethodSymbol other, Compilation compilation)
	{
		bool isExpanded = constructor.Parameters.Any(p => p.IsParams);
		bool otherIsExpanded = other.Parameters.Any(p => p.IsParams);
		if (isExpanded != otherIsExpanded)
		{
			return otherIsExpanded;
		}

		bool needsDefaults = constructor.Parameters.Any(p => p.HasExplicitDefaultValue);
		bool otherNeedsDefaults = other.Parameters.Any(p => p.HasExplicitDefaultValue);
		if (needsDefaults != otherNeedsDefaults)
		{
			return otherNeedsDefaults;
		}

		if (!isExpanded || constructor.Parameters.Length != other.Parameters.Length)
		{
			return false;
		}

		ITypeSymbol paramsType = constructor.Parameters[constructor.Parameters.Length - 1].Type;
		ITypeSymbol otherParamsType = other.Parameters[other.Parameters.Length - 1].Type;
		return IsBetterCollectionConversion(paramsType, otherParamsType, compilation) &&
		       !IsBetterCollectionConversion(otherParamsType, paramsType, compilation);
	}

	/// <remarks>
	///     A <c>ReadOnlySpan&lt;E&gt;</c> beats a <c>Span&lt;E&gt;</c>, a span beats an array or array interface of the
	///     identical element type, and of two other types the one that implicitly converts to the other wins.
	/// </remarks>
	private static bool IsBetterCollectionConversion(ITypeSymbol type, ITypeSymbol other, Compilation compilation)
	{
		INamedTypeSymbol? span = compilation.GetTypeByMetadataName("System.Span`1");
		INamedTypeSymbol? readOnlySpan = compilation.GetTypeByMetadataName("System.ReadOnlySpan`1");
		ITypeSymbol? readOnlySpanElement = GetElementType(type, readOnlySpan);
		ITypeSymbol? element = readOnlySpanElement ?? GetElementType(type, span);
		if (element is null)
		{
			return GetElementType(other, span) is null && GetElementType(other, readOnlySpan) is null &&
			       compilation.ClassifyCommonConversion(type, other).IsImplicit;
		}

		ITypeSymbol? otherElement = GetArrayOrArrayInterfaceElementType(other) ??
		                            (readOnlySpanElement is not null ? GetElementType(other, span) : null);
		return otherElement is not null && compilation.ClassifyCommonConversion(element, otherElement).IsIdentity;

		static ITypeSymbol? GetElementType(ITypeSymbol type, INamedTypeSymbol? genericType)
			=> genericType is not null && type is INamedTypeSymbol named &&
			   SymbolEqualityComparer.Default.Equals(named.OriginalDefinition, genericType)
				? named.TypeArguments[0]
				: null;

		static ITypeSymbol? GetArrayOrArrayInterfaceElementType(ITypeSymbol type)
			=> type switch
			{
				IArrayTypeSymbol { Rank: 1, } array => array.ElementType,
				INamedTypeSymbol
				{
					OriginalDefinition.SpecialType: SpecialType.System_Collections_Generic_IEnumerable_T
					or SpecialType.System_Collections_Generic_IReadOnlyCollection_T
					or SpecialType.System_Collections_Generic_IReadOnlyList_T
					or SpecialType.System_Collections_Generic_ICollection_T
					or SpecialType.System_Collections_Generic_IList_T,
				} named => named.TypeArguments[0],
				_ => null,
			};
	}
}

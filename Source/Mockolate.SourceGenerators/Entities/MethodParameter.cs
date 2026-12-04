using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Entities;

internal readonly record struct MethodParameter
{
	public MethodParameter(IParameterSymbol parameterSymbol)
	{
		Type = Type.From(parameterSymbol.Type);
		Name = Helpers.EscapeIfKeyword(parameterSymbol.Name);
		RefKind = parameterSymbol.RefKind;
		// The compiler recognizes the attribute by its name, also an internal polyfill (e.g. of PolySharp) of the
		// assembly that declares the member.
		IsUnscopedRef = RefKind != RefKind.None && EntityCache.Current?.CanNameUnscopedRefAttribute != false &&
		                parameterSymbol.GetAttributes().Any(attribute => attribute.AttributeClass is
		{
			Name: "UnscopedRefAttribute",
			ContainingNamespace:
			{
				Name: "CodeAnalysis",
				ContainingNamespace:
				{
					Name: "Diagnostics", ContainingNamespace: { Name: "System", ContainingNamespace.IsGlobalNamespace: true, },
				},
			},
		});
		IsNullableAnnotated = parameterSymbol.NullableAnnotation == NullableAnnotation.Annotated &&
		                      !parameterSymbol.Type.IsValueType;
		IsParams = parameterSymbol.IsParams;
		// `out` parameters and `params` spans are scoped implicitly, so the modifier would only repeat the default.
		IsScoped = parameterSymbol.ScopedKind != ScopedKind.None && RefKind != RefKind.Out && !IsParams;
		HasExplicitDefaultValue = parameterSymbol.HasExplicitDefaultValue;
		if (HasExplicitDefaultValue)
		{
			string? explicitDefaultValue = SymbolDisplay.FormatPrimitive(parameterSymbol.ExplicitDefaultValue, quoteStrings: true, useHexadecimalNumbers: false);
			ITypeSymbol effectiveType = GetEffectiveType(parameterSymbol.Type);
			if (string.Equals(explicitDefaultValue, "null", StringComparison.Ordinal)
			    && parameterSymbol.Type is ({ IsValueType: true, } or ITypeParameterSymbol { IsReferenceType: false, })
				    and not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, })
			{
				ExplicitDefaultValue = "default";
			}
			else if (effectiveType.TypeKind == TypeKind.Enum && explicitDefaultValue is not (null or "null"))
			{
				string enumTypeName = effectiveType.ToQualifiedDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
				ExplicitDefaultValue = explicitDefaultValue[0] == '-'
					? "(" + enumTypeName + ")(" + explicitDefaultValue + ")"
					: "(" + enumTypeName + ")" + explicitDefaultValue;
			}
			else if (GetNonFiniteLiteral(parameterSymbol.ExplicitDefaultValue) is { } nonFiniteLiteral)
			{
				ExplicitDefaultValue = nonFiniteLiteral;
			}
			else
			{
				ExplicitDefaultValue = AppendLiteralSuffix(explicitDefaultValue, effectiveType);
			}
		}
	}

	public string? ExplicitDefaultValue { get; }
	public bool HasExplicitDefaultValue { get; }
	public bool IsParams { get; }

	/// <summary>
	///     Whether the parameter is declared <see langword="scoped" />, which an implementation or override must repeat.
	/// </summary>
	public bool IsScoped { get; }

	public bool IsNullableAnnotated { get; }
	public Type Type { get; }
	public string Name { get; }
	public RefKind RefKind { get; private init; }

	/// <summary>
	///     Whether the indexer key is declared <c>ref readonly</c>. <see cref="AsIndexerKey" /> sets up and verifies such
	///     a key like an <see langword="in" /> key, while the declaration of the indexer repeats the modifier.
	/// </summary>
	public bool IsRefReadOnlyIndexerKey { get; private init; }

	/// <summary>
	///     Whether the parameter is passed by reference and marked with <c>[UnscopedRef]</c>, which a declaration
	///     matching the original signature repeats when the generated code can name the attribute (see
	///     <see cref="EntityCache.CanNameUnscopedRefAttribute" />).
	/// </summary>
	public bool IsUnscopedRef { get; }

	/// <summary>
	///     The parameter as an indexer key: the indexer setups have no slot for a by-reference matcher, so a
	///     <c>ref readonly</c> key outside the ref-struct pipeline is set up and verified like an <see langword="in" /> key.
	/// </summary>
	internal MethodParameter AsIndexerKey()
		=> RefKind == RefKind.RefReadOnlyParameter && !Type.IsRefStruct
			? this with { RefKind = RefKind.In, IsRefReadOnlyIndexerKey = true, }
			: this;

	internal static MethodParameter From(IParameterSymbol symbol)
	{
		EntityCache? cache = EntityCache.Current;
		if (cache is null)
		{
			return new MethodParameter(symbol);
		}

		return cache.GetOrAddParameter(symbol, static s => new MethodParameter(s));
	}

	/// <summary>
	///     SymbolDisplay.FormatPrimitive strips the 'm'/'f' type suffix from the literal, which would
	///     produce invalid C# (e.g. "decimal x = 19.95" is a narrowing conversion from double). Re-add
	///     the suffix based on the effective parameter type so the generated code compiles.
	/// </summary>
	private static string? AppendLiteralSuffix(string? value, ITypeSymbol effectiveType)
	{
		if (value is null or "null")
		{
			return value;
		}

		return effectiveType.SpecialType switch
		{
			SpecialType.System_Decimal => value + "m",
			SpecialType.System_Single => value + "f",
			_ => value,
		};
	}

	/// <summary>
	///     SymbolDisplay.FormatPrimitive spells NaN and the infinities as names that do not compile (CS0103).
	/// </summary>
	private static string? GetNonFiniteLiteral(object? value)
		=> value switch
		{
			double d when double.IsNaN(d) => "global::System.Double.NaN",
			double d when double.IsPositiveInfinity(d) => "global::System.Double.PositiveInfinity",
			double d when double.IsNegativeInfinity(d) => "global::System.Double.NegativeInfinity",
			float f when float.IsNaN(f) => "global::System.Single.NaN",
			float f when float.IsPositiveInfinity(f) => "global::System.Single.PositiveInfinity",
			float f when float.IsNegativeInfinity(f) => "global::System.Single.NegativeInfinity",
			_ => null,
		};

	private static ITypeSymbol GetEffectiveType(ITypeSymbol type)
		=> type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, } named
			? named.TypeArguments[0]
			: type;
}

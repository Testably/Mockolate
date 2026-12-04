using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mockolate.SourceGenerators.Entities;

internal sealed record AttributeParameter
{
	/// <remarks>
	///     A value for a parameter of type <see langword="object" /> is cast to it, because it would otherwise select
	///     an overload of the attribute constructor with the type of the value.
	/// </remarks>
	public AttributeParameter(TypedConstant value, bool isObjectParameter = false)
	{
		if (!isObjectParameter)
		{
			Value = Serialize(value);
		}
		else if (value.IsNull)
		{
			Value = "(object)null";
		}
		else
		{
			Value = $"(object){Serialize(value)}";
		}
	}

	public string Value { get; }

	private static string Serialize(TypedConstant value)
	{
		if (value.IsNull)
		{
			return SerializeNull(value.Type!);
		}

		return value.Kind switch
		{
			TypedConstantKind.Array =>
				$"new {value.Type!.ToQualifiedDisplayString(Helpers.TypeDisplayFormat)}{{{string.Join(", ", value.Values.Select(Serialize))}}}",
			TypedConstantKind.Type => $"typeof({SerializeType((ITypeSymbol)value.Value!)})",
			TypedConstantKind.Enum => SerializeEnum(value),
			_ => SerializePrimitive(value.Value!),
		};
	}

	/// <summary>
	///     The unbound <c>Nullable&lt;&gt;</c> would be displayed as <c>T?</c>, which names no type (CS0246).
	/// </summary>
	private static string SerializeType(ITypeSymbol type)
		=> type is INamedTypeSymbol { IsUnboundGenericType: true, OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, }
			? "global::System.Nullable<>"
			: type.ToQualifiedDisplayString(Helpers.TypeDisplayFormat);

	/// <summary>
	///     An untyped <see langword="null" /> is ambiguous between overloaded attribute constructors (CS0121).
	/// </summary>
	private static string SerializeNull(ITypeSymbol type)
		=> $"({type.ToQualifiedDisplayString(Helpers.TypeDisplayFormat)})null";

	/// <summary>
	///     The cast of a negative value to a named type needs parentheses (CS0075).
	/// </summary>
	private static string SerializeEnum(TypedConstant value)
	{
		string enumTypeName = value.Type!.ToQualifiedDisplayString(Helpers.TypeDisplayFormat);
		string literal = FormatLiteral(value.Value!);
		return literal[0] == '-'
			? $"({enumTypeName})({literal})"
			: $"({enumTypeName}){literal}";
	}

	/// <summary>
	///     Every literal gets the suffix or cast of its type, because a parameter of type <see langword="object" />
	///     would otherwise receive a value of another type, e.g. an <see langword="int" /> for <c>1D</c>.
	/// </summary>
	private static string SerializePrimitive(object value)
		=> value switch
		{
			double.NaN => "double.NaN",
			double.PositiveInfinity => "double.PositiveInfinity",
			double.NegativeInfinity => "double.NegativeInfinity",
			float.NaN => "float.NaN",
			float.PositiveInfinity => "float.PositiveInfinity",
			float.NegativeInfinity => "float.NegativeInfinity",
			double number => $"{FormatDouble(number)}D",
			float number => $"{FormatSingle(number)}F",
			byte => $"(byte){FormatLiteral(value)}",
			sbyte => $"(sbyte){FormatLiteral(value)}",
			short => $"(short){FormatLiteral(value)}",
			ushort => $"(ushort){FormatLiteral(value)}",
			long => $"{FormatLiteral(value)}L",
			ulong => $"{FormatLiteral(value)}uL",
			uint => $"{FormatLiteral(value)}u",
			_ => FormatLiteral(value),
		};

#pragma warning disable S1244 // Floating point numbers should not be tested for equality
	/// <summary>
	///     On .NET Framework, where the compiler of Visual Studio runs, the round-trip format loses the sign of a
	///     negative zero and for some values also the last digits. The precision is therefore raised until the
	///     literal has the value, which gives the same literal on every runtime.
	/// </summary>
	private static string FormatDouble(double value)
	{
		if (value == 0)
		{
			return 1 / value < 0 ? "-0" : "0";
		}

		string literal = value.ToString("G15", CultureInfo.InvariantCulture);
		for (int precision = 16; !HasValue(literal); precision++)
		{
			literal = value.ToString("G" + precision.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
		}

		return literal;

		bool HasValue(string candidate)
			=> double.TryParse(candidate, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) &&
			   parsed == value;
	}

	/// <inheritdoc cref="FormatDouble(double)" />
	private static string FormatSingle(float value)
	{
		if (value == 0)
		{
			return 1 / value < 0 ? "-0" : "0";
		}

		string literal = value.ToString("G7", CultureInfo.InvariantCulture);
		for (int precision = 8; !HasValue(literal); precision++)
		{
			literal = value.ToString("G" + precision.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
		}

		return literal;

		bool HasValue(string candidate)
			=> float.TryParse(candidate, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) &&
			   parsed == value;
	}
#pragma warning restore S1244

	/// <summary>
	///     Escapes strings and characters and formats numbers with the invariant culture.
	/// </summary>
	private static string FormatLiteral(object value)
		=> SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false)!;
}

using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Entities;

internal sealed record Attribute
{
	public Attribute(AttributeData attributeData)
	{
		Name = ToName(attributeData.AttributeClass?.ToQualifiedDisplayString(Helpers.TypeDisplayFormat) ?? "");
		if (attributeData.ConstructorArguments.Length > 0)
		{
			IMethodSymbol? constructor = attributeData.AttributeConstructor;
			Parameters = new EquatableArray<AttributeParameter>(attributeData.ConstructorArguments
				.Select((arg, index) => new AttributeParameter(arg,
					constructor?.Parameters[index].Type.SpecialType == SpecialType.System_Object)).ToArray());
		}

		if (attributeData.NamedArguments.Length > 0)
		{
			NamedArguments = new EquatableArray<(string, AttributeParameter)>(attributeData.NamedArguments
				.Select(arg => (Helpers.EscapeIfKeyword(arg.Key), new AttributeParameter(arg.Value))).ToArray());
		}
	}

	public string Name { get; }

	public EquatableArray<AttributeParameter>? Parameters { get; }

	public EquatableArray<(string Name, AttributeParameter Parameter)>? NamedArguments { get; }

	private static string ToName(string className)
		=> className.EndsWith("Attribute", StringComparison.Ordinal)
			? className.Substring(0, className.Length - "Attribute".Length)
			: className;
}

#if NET8_0_OR_GREATER
using System;
using System.Reflection;

namespace Mockolate.Frameworks.TestHelpers.Domain;

/// <summary>
///     Provides a discount rule through the typed value provider interface, without implementing the untyped method.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class TypedDiscountAttribute(int percentage) : Attribute, IParameterValueProvider<DiscountRule>
{
	public DiscountRule ProvideValue(ParameterInfo parameter) => new()
	{
		ProductCode = parameter.Name!,
		Percentage = percentage,
	};
}

/// <summary>
///     Provides several percentages through the typed value provider interface, one test case for each.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class PercentagesAttribute(params int[] percentages) : Attribute, IParameterValueProvider<int[]>
{
	public int[] ProvideValue(ParameterInfo parameter) => percentages;
}
#endif

#pragma warning disable MockolateExp001 // The value providers are experimental
#if NET8_0_OR_GREATER
using System;

namespace Mockolate.Frameworks.TestHelpers.Domain;

/// <summary>
///     Provides the given values, one test case for each, and counts them without providing them.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class CountedAttribute(params int[] values) : Attribute, IParameterValueProvider
{
	public object? ProvideValue(ParameterValueContext context) => values;

	public int? CountValues(ParameterValueContext context) => values.Length;
}
#endif

#pragma warning disable MockolateExp001 // The value providers are experimental
using System;

namespace Mockolate.Frameworks.TestHelpers.Domain;

/// <summary>
///     Provides the given values, one test case for each, like a user-defined <c>[Values]</c> attribute. It is not named
///     <c>Values</c>, because NUnit has an attribute of that name.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class OneOfAttribute(params object?[] values) : Attribute, IParameterValueProvider
{
	public object? ProvideValue(ParameterValueContext context) => values;
}

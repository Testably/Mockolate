#pragma warning disable MockolateExp001 // The value providers are experimental
using System;

namespace Mockolate.Frameworks.TestHelpers.Domain;

[ProvidesValuesFor(typeof(DiscountRule))]
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class DiscountAttribute(int percentage) : Attribute, IParameterValueProvider
{
	public object? ProvideValue(ParameterValueContext context) => new DiscountRule
	{
		ProductCode = context.Parameter.Name!,
		Percentage = percentage,
	};
}

using System;

namespace Mockolate.Tests.GeneratorCoverage;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class MockDataValueProviderAttribute : Attribute, IParameterValueProvider
{
	public object? ProvideValue(ParameterValueContext context) => null;
}

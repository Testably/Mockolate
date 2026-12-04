#pragma warning disable MockolateExp001 // The value providers are experimental
using System;
using System.Threading;

namespace Mockolate.Frameworks.TestHelpers.Domain;

/// <summary>
///     Provides a new number on each call, one test case for it, like a provider of random values.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class ChangingAttribute : Attribute, IParameterValueProvider
{
	private static int _calls;

	public object? ProvideValue(ParameterValueContext context) => new[] { Interlocked.Increment(ref _calls), };
}

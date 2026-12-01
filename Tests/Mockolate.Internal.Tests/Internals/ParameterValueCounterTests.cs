using System.Reflection;

namespace Mockolate.Internal.Tests.Internals;

public sealed partial class ParameterValueCounterTests
{
	[Test]
	public async Task GetCountedElements_WhenTheValuesWereCounted_ShouldReturnTheElements()
	{
		ParameterValueContext context = new(GetParameter());
		ParameterValueCounter.CountValues(new NumbersAttribute(), context);

		object?[]? elements = ParameterValueCounter.GetCountedElements(context);

		await That(elements).IsEqualTo(new object?[] { 1, 2, 3, });
	}

	[Test]
	public async Task GetCountedElements_WithAnotherContextOfTheParameter_ShouldBeNull()
	{
		ParameterInfo parameter = GetParameter();
		ParameterValueCounter.CountValues(new NumbersAttribute(), new ParameterValueContext(parameter));

		object?[]? elements = ParameterValueCounter.GetCountedElements(new ParameterValueContext(parameter));

		await That(elements).IsNull().Because("the elements belong to the context with which they were counted");
	}
#if NET8_0_OR_GREATER

	[Test]
	public async Task GetCountedElements_WithTypedProviderOfACollection_ShouldReturnTheElements()
	{
		ParameterValueContext context = new(GetParameter());
		IParameterValueProvider provider = new TypedNumbersAttribute();
		provider.CountValues(context);

		object?[]? elements = ParameterValueCounter.GetCountedElements(context);

		await That(elements).IsEqualTo(new object?[] { 4, 5, });
	}

	[Test]
	public async Task GetCountedElements_WhenATypedProviderSkipsCounting_ShouldBeNull()
	{
		ParameterValueContext context = new(GetParameter());
		IParameterValueProvider provider = new TypedSingleAttribute();

		int? count = provider.CountValues(context);
		object?[]? elements = ParameterValueCounter.GetCountedElements(context);

		await That(count).IsNull();
		await That(elements).IsNull().Because("the provider was not called to count");
	}
#endif

	private static ParameterInfo GetParameter()
		=> typeof(ParameterValueCounterTests).GetMethod(nameof(Target), BindingFlags.NonPublic | BindingFlags.Static)!
			.GetParameters()[0];

	private static void Target(int amount)
	{
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	private sealed class NumbersAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => new[] { 1, 2, 3, };
	}
#if NET8_0_OR_GREATER

	[AttributeUsage(AttributeTargets.Parameter)]
	private sealed class TypedNumbersAttribute : Attribute, IParameterValueProvider<int[]>
	{
		public int[] ProvideValue(ParameterValueContext context) => [4, 5,];
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	private sealed class TypedSingleAttribute : Attribute, IParameterValueProvider<int>
	{
		public int ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}
#endif
}

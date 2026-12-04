#pragma warning disable MockolateExp001 // The value providers are experimental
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

	[Test]
	public async Task GetElements_WithCollectionOfItsOwnType_ShouldBeNull()
	{
		Box box = new(new Box(), new Box());

		object?[]? elements = ParameterValueCounter.GetElements(box, GetParameter(nameof(BoxTarget)));

		await That(elements).IsNull().Because("the parameter takes the collection as one value");
	}

	[Test]
	public async Task CountValues_WithCollectionOfItsOwnType_ShouldBeNull()
	{
		ParameterValueContext context = new(GetParameter(nameof(BoxTarget)));

		int? count = ParameterValueCounter.CountValues(new BoxAttribute(), context);

		await That(count).IsNull();
		await That(ParameterValueCounter.GetCountedElements(context)).IsNull();
	}

	[Test]
	public async Task CountValues_WithDeclaredCollectionOfItsOwnType_ShouldNotCallTheProvider()
	{
		ParameterValueContext context = new(GetParameter(nameof(BoxTarget)));

		int? count = ParameterValueCounter.CountValues(new DeclaredBoxAttribute(), context);

		await That(count).IsNull();
	}
#if NET8_0_OR_GREATER

	[Test]
	public async Task CountValues_WithTypedProviderOfACollectionOfItsOwnType_ShouldNotCallTheProvider()
	{
		ParameterValueContext context = new(GetParameter(nameof(BoxTarget)));
		IParameterValueProvider provider = new TypedBoxAttribute();

		int? count = provider.CountValues(context);

		await That(count).IsNull();
	}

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

	private static ParameterInfo GetParameter(string methodName = nameof(Target))
		=> typeof(ParameterValueCounterTests).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static)!
			.GetParameters()[0];

	private static void Target(int amount)
	{
	}

	private static void BoxTarget(Box box)
	{
	}

	/// <summary>
	///     A box that contains boxes, so it is a collection of its own type.
	/// </summary>
	private class Box(params Box[] boxes) : System.Collections.Generic.IEnumerable<Box>
	{
		public System.Collections.Generic.IEnumerator<Box> GetEnumerator()
			=> ((System.Collections.Generic.IEnumerable<Box>)boxes).GetEnumerator();

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
	}

	private sealed class GiftBox(params Box[] boxes) : Box(boxes);

	[AttributeUsage(AttributeTargets.Parameter)]
	private sealed class BoxAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => new GiftBox(new Box(), new Box());
	}

	[ProvidesValuesFor(typeof(GiftBox))]
	[AttributeUsage(AttributeTargets.Parameter)]
	private sealed class DeclaredBoxAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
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
	private sealed class TypedBoxAttribute : Attribute, IParameterValueProvider<GiftBox>
	{
		public GiftBox ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	private sealed class TypedSingleAttribute : Attribute, IParameterValueProvider<int>
	{
		public int ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}
#endif
}

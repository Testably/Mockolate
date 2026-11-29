namespace Mockolate.Tests.Behavior;

public sealed partial class MockBehaviorTests
{
	public sealed class WithDefaultValueForTests
	{
		[Test]
		public async Task WithMultipleTypedFactories_ShouldSupportAll()
		{
			MockBehavior behavior = MockBehavior.Default
				.WithDefaultValueFor(() => new ChocolatePrice(5))
				.WithDefaultValueFor(() => new DiscountedChocolatePrice(6, 7));

			IChocolatePriceList mockWithBehavior
				= IChocolatePriceList.CreateMock(behavior);

			await That(mockWithBehavior.Price.Cents).IsEqualTo(5);
			await That(mockWithBehavior.DiscountedPrice)
				.Whose(x => x.Cents, it => it.IsEqualTo(6)).And
				.Whose(x => x.Discount, it => it.IsEqualTo(7));
		}

		[Test]
		public async Task WithExplicitDefaultValueFactory_ShouldApplyThisFactory()
		{
			DefaultValueFactory defaultValueFactory = new(
				t => typeof(ChocolatePrice).IsAssignableFrom(t),
				(_, _) => new DiscountedChocolatePrice(6, 7));
			MockBehavior behavior = MockBehavior.Default
				.WithDefaultValueFor(defaultValueFactory);

			IChocolatePriceList mockWithBehavior
				= IChocolatePriceList.CreateMock(behavior);

			await That(mockWithBehavior.Price.Cents).IsEqualTo(6);
			await That(mockWithBehavior.DiscountedPrice)
				.Whose(x => x.Cents, it => it.IsEqualTo(6)).And
				.Whose(x => x.Discount, it => it.IsEqualTo(7));
		}

		[Test]
		public async Task WithTypedFactory_ShouldRequireExactTypeMatch()
		{
			MockBehavior behavior1 = MockBehavior.Default
				.WithDefaultValueFor(() => new ChocolatePrice(5));
			MockBehavior behavior2 = MockBehavior.Default
				.WithDefaultValueFor(() => new DiscountedChocolatePrice(6, 7));

			IChocolatePriceList mockWithBehavior1
				= IChocolatePriceList.CreateMock(behavior1);
			IChocolatePriceList mockWithBehavior2
				= IChocolatePriceList.CreateMock(behavior2);

			await That(mockWithBehavior1.DiscountedPrice).IsNull();
			await That(mockWithBehavior1.Price.Cents).IsEqualTo(5);
			await That(mockWithBehavior2.DiscountedPrice)
				.Whose(x => x.Cents, it => it.IsEqualTo(6)).And
				.Whose(x => x.Discount, it => it.IsEqualTo(7));
			await That(mockWithBehavior2.Price).IsNull();
		}

		[Test]
		public async Task WithTypedFactory_ShouldUseDefaultValueFactoryFromBehavior()
		{
			MockBehavior behavior = MockBehavior.Default
				.WithDefaultValueFor(() => new ChocolatePrice(5));

			IChocolatePriceList mockWithDefaultBehavior
				= IChocolatePriceList.CreateMock();
			IChocolatePriceList mockWithCustomBehavior
				= IChocolatePriceList.CreateMock(behavior);

			await That(mockWithDefaultBehavior.Price).IsNull();
			await That(mockWithCustomBehavior.Price.Cents).IsEqualTo(5);
		}

		[Test]
		public async Task MethodWithParameters_WithoutFactory_ShouldReturnDefaultValues()
		{
			IChocolateRecipeBook mock = IChocolateRecipeBook.CreateMock();

			await That(mock.GetAmount("foo", 1)).IsEqualTo(0);
			await That(mock.GetName("foo", 1)).IsEqualTo("");
			await That(mock.GetPrice("foo", 1)).IsNull();
		}

		[Test]
		public async Task MethodWithParameters_WithTypedFactory_ShouldOnlyApplyToTheExactType()
		{
			MockBehavior behavior = MockBehavior.Default
				.WithDefaultValueFor(() => new ChocolatePrice(5))
				.WithDefaultValueFor(() => 42);

			IChocolateRecipeBook mock = IChocolateRecipeBook.CreateMock(behavior);

			await That(mock.GetPrice("foo", 1).Cents).IsEqualTo(5);
			await That(mock.GetAmount("foo", 1)).IsEqualTo(42);
			await That(mock.GetName("foo", 1)).IsEqualTo("");
			await That(mock.IsVegan("foo", 1)).IsFalse();
		}

		[Test]
		public async Task MethodWithParameters_WithExplicitFactory_ShouldForwardTheParametersAndCheckThePredicateOnce()
		{
			int predicateCalls = 0;
			object?[]? receivedParameters = null;
			DefaultValueFactory defaultValueFactory = new(
				t =>
				{
					predicateCalls++;
					return t == typeof(int);
				},
				(_, parameters) =>
				{
					receivedParameters = parameters;
					return 42;
				});
			MockBehavior behavior = MockBehavior.Default.WithDefaultValueFor(defaultValueFactory);
			IChocolateRecipeBook mock = IChocolateRecipeBook.CreateMock(behavior);

			int result = mock.GetAmount("foo", 1);

			await That(result).IsEqualTo(42);
			await That(receivedParameters).IsEqualTo(["foo", 1,]);
			await That(predicateCalls).IsEqualTo(1)
				.Because("a user-defined predicate must not be evaluated more than once per call");
		}

		[Test]
		public async Task MethodWithParameters_WithCustomGenerator_ShouldForwardTheParameters()
		{
			MyDefaultValueGenerator generator = new();
			MockBehavior behavior = MockBehavior.Default.WithDefaultValueGenerator(generator);
			IChocolateRecipeBook mock = IChocolateRecipeBook.CreateMock(behavior);

			bool result = mock.IsVegan("foo", 1);

			await That(result).IsTrue();
			await That(generator.ReceivedParameters).IsEqualTo(["foo", 1,]);
		}

		[Test]
		public async Task MethodWithParameters_WithTypedFactoryAndCustomGenerator_ShouldFallBackToTheGenerator()
		{
			MyDefaultValueGenerator generator = new();
			MockBehavior behavior = MockBehavior.Default
				.WithDefaultValueFor(() => 42)
				.WithDefaultValueGenerator(generator);
			IChocolateRecipeBook mock = IChocolateRecipeBook.CreateMock(behavior);

			await That(mock.GetAmount("foo", 1)).IsEqualTo(42);
			await That(mock.IsVegan("foo", 1)).IsTrue();
		}

		private sealed class MyDefaultValueGenerator : IDefaultValueGenerator
		{
			public object?[]? ReceivedParameters { get; private set; }

			public object? GenerateValue(Type type, params object?[] parameters)
			{
				ReceivedParameters = parameters;
				return type == typeof(bool) ? true : null;
			}
		}

		internal interface IChocolateRecipeBook
		{
			int GetAmount(string type, int batch);
			string GetName(string type, int batch);
			bool IsVegan(string type, int batch);
			ChocolatePrice GetPrice(string type, int batch);
		}

		internal class ChocolatePrice(int cents)
		{
			public int Cents { get; } = cents;
		}

		internal class DiscountedChocolatePrice(int cents, int discount) : ChocolatePrice(cents)
		{
			public int Discount { get; } = discount;
		}

		internal interface IChocolatePriceList
		{
			ChocolatePrice Price { get; }
			DiscountedChocolatePrice DiscountedPrice { get; }
		}
	}
}

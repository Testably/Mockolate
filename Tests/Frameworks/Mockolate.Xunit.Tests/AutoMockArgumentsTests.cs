using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mockolate.Integrations.Xunit;
using Mockolate.Frameworks.TestHelpers.Domain;
using Xunit;
using Xunit.Sdk;

namespace Mockolate.Xunit.Tests;

public sealed partial class AutoMockArgumentsTests
{
	[ModuleInitializer]
	internal static void Configure()
		=> AutoMockArgumentsAttribute.DefaultBehavior =
			() => MockBehavior.Default.WithDefaultValueFor(() => new ConfiguredValue(42));

	[Theory]
	[AutoMockArguments]
	public async Task ShouldPassTheParameterMocksToTheClassUnderTest(OrderService sut,
		IOrderRepository repository, IShippingClient shippingClient)
	{
		Order order = new(42, 10m);
		repository.Mock.Setup.Find(42).Returns(order);

		bool result = sut.Ship(42);

		await That(result).IsTrue();
		await That(shippingClient.Mock.Verify.Ship(order)).Once();
	}

	[Theory]
	[AutoMockArguments]
	public async Task WithClassParameter_ShouldForwardToTheRealImplementationUntilItIsSetUp(DiscountService sut,
		ITaxCalculator taxCalculator)
	{
		taxCalculator.Mock.Setup.GetTax(100m).Returns(20m);

		decimal forwarded = sut.GetTotal(100m);
		sut.Mock.Setup.GetDiscount().Returns(50m);

		await That(forwarded).IsEqualTo(110m);
		await That(sut.GetTotal(100m)).IsEqualTo(70m);
	}

	[Theory]
	[AutoMockArguments]
	public async Task WithSealedClassParameter_ShouldPassARealInstanceWithTheParameterMocks(SealedOrderService sut,
		IOrderRepository repository)
	{
		await That(sut.GetType()).IsEqualTo(typeof(SealedOrderService));
		await That(sut.Repository).IsSameAs(repository);
	}

	[Theory]
	[AutoMockArguments(1)]
	[AutoMockArguments(2)]
	public async Task WithSeveralAttributes_ShouldRunOneTestCaseForEach(int id, OrderService sut,
		IOrderRepository repository)
	{
		sut.Ship(id);

		await That(repository.Mock.Verify.Find(id)).Once();
	}

	[Theory]
	[AutoMockArguments(null)]
	public async Task WithSingleNullArgument_ShouldPassNull(string? name,
		OptionalArgumentsService sut)
	{
		await That(name).IsNull();
		await That(sut.Name).IsNull();
	}

	[Theory]
	[AutoMockArguments]
	public async Task AsDefault_ShouldBeReturnedByMembersWithoutSetup(IWarehouse warehouse,
		[AsDefault] IOrderRepository repository)
		=> await That(warehouse.Repository).IsSameAs(repository);

	[Theory]
	[AutoMockArguments]
	public async Task AsDefault_WhenNotUsedInTheTest_ShouldNotReportItAsUnused(IWarehouse warehouse,
		[AsDefault] IOrderRepository repository)
		=> await That(warehouse.GetRepository()).IsSameAs(warehouse.Repository);

	[Theory]
	[AutoMockArguments]
	public async Task AsDefault_WithType_ShouldBePassedToTheClassUnderTestAndReturnedForTheType(OrderService sut,
		IWarehouse warehouse, [AsDefault(typeof(IOrderRepository))] InMemoryOrderStore store)
	{
		store.Orders.Add(new Order(42, 10m));

		bool result = sut.Ship(42);

		await That(result).IsTrue();
		await That(warehouse.Repository).IsSameAs(store);
	}

	[Theory]
	[AutoMockArguments]
	public async Task WithNotSharedParameter_ShouldNotShareItWithTheClassUnderTest(
		OrderService sut, IOrderRepository repository, [NotShared] IShippingClient shippingClient)
	{
		Order order = new(42, 10m);
		repository.Mock.Setup.Find(42).Returns(order);

		bool result = sut.Ship(42);

		await That(result).IsTrue();
		await That(shippingClient.Mock.Verify.Ship(order)).Never();
	}

	[Theory]
	[AutoMockArguments]
	public async Task Deferred_ShouldCreateTheClassUnderTestWithTheSetupsOfTheTest(
		[Deferred] Func<StockIndicator> createSut, IChocolateStock stock)
	{
		stock.Mock.Setup.Count.Returns(5);

		StockIndicator sut = createSut();

		await That(sut.IsAvailable).IsTrue();
		await That(sut.Stock).IsSameAs(stock);
	}

	[Theory]
	[AutoMockArguments]
	public async Task ValueFrom_ShouldPassTheValueToTheClassUnderTest(PriceCalculator sut,
		[ValueFrom(nameof(TenPercentOff))] DiscountRule rule)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(10m);
	}

	[Theory]
	[AutoMockArguments]
	public async Task ValueFrom_WhenNotUsedInTheTest_ShouldNotReportItAsUnused(PriceCalculator sut,
		[ValueFrom(nameof(TenPercentOff))] DiscountRule rule)
		=> await That(sut.Rule.Percentage).IsEqualTo(10m);

	[Theory]
	[AutoMockArguments]
	public async Task ValueFrom_WithCollections_ShouldRunATestCaseForEachCombination(
		[ValueFrom(nameof(Percentages))] int percentage, [ValueFrom(nameof(Rules))] DiscountRule rule, PriceCalculator sut)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(TestContext.Current.Test?.TestDisplayName).Contains($"percentage: {percentage}");
	}

	[Theory]
	[AutoMockArguments(1, true)]
	[AutoMockArguments(0, false)]
	public async Task ValueFrom_WithCollectionsAndGivenArguments_ShouldRunATestCaseForEachCombinationPerAttribute(
		int amount, bool isGift, [ValueFrom(nameof(Percentages))] int percentage,
		[ValueFrom(nameof(Rules))] DiscountRule rule, PriceCalculator sut, IChocolateStock stock)
	{
		await That(isGift).IsEqualTo(amount == 1);
		await That(sut.Rule).IsSameAs(rule);
		await That(TestContext.Current.Test?.TestDisplayName).Contains($"percentage: {percentage}");
		await That(Stocks.Any(other => ReferenceEquals(other, stock))).IsFalse()
			.Because("each test case creates its own mocks");
		Stocks.Add(stock);
	}

	[Fact]
	public async Task ValueFrom_WithCollectionsAndGivenArguments_ShouldReturnARowForEachCombinationPerAttribute()
	{
		MethodInfo method = typeof(AutoMockArgumentsTests).GetMethod(
			nameof(ValueFrom_WithCollectionsAndGivenArguments_ShouldRunATestCaseForEachCombinationPerAttribute))!;
		await using DisposalTracker disposalTracker = new();
		List<object?[]> rows = [];
		foreach (AutoMockArgumentsAttribute attribute in method.GetCustomAttributes<AutoMockArgumentsAttribute>())
		{
			rows.AddRange((await attribute.GetData(method, disposalTracker)).Select(row => row.GetData()));
		}

		await That(rows.Select(row => ((int)row[0]!, (bool)row[1]!, (int)row[2]!, ((DiscountRule)row[3]!).ProductCode)))
			.IsEqualTo([
				(1, true, 1, "Dark"), (1, true, 1, "Milk"), (1, true, 3, "Dark"), (1, true, 3, "Milk"),
				(0, false, 1, "Dark"), (0, false, 1, "Milk"), (0, false, 3, "Dark"), (0, false, 3, "Milk"),
			]).InAnyOrder().Because("each attribute is crossed only with the collections after its given arguments");
		await That(rows.Select(row => row[5]).Distinct().Count()).IsEqualTo(8);
	}

	private static readonly ConcurrentBag<IChocolateStock> Stocks = new();

	private static int[] Percentages => [1, 3,];

	private static DiscountRule[] Rules =>
	[
		new() { ProductCode = "Dark", Percentage = 10m, },
		new() { ProductCode = "Milk", Percentage = 20m, },
	];

	[Theory]
	[AutoMockArguments]
	public async Task ValueProvider_ShouldPassTheValueToTheClassUnderTest(PriceCalculator sut,
		[Discount(25)] DiscountRule rule)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(25m);
	}

	[Theory]
	[AutoMockArguments]
	public async Task ValueProvider_WhenNotUsedInTheTest_ShouldNotReportItAsUnused(PriceCalculator sut,
		[Discount(25)] DiscountRule rule)
		=> await That(sut.Rule.Percentage).IsEqualTo(25m);

	private static DiscountRule TenPercentOff => new()
	{
		Percentage = 10m,
	};

	[Theory]
	[AutoMockArguments]
	public async Task Deferred_WhenTheConstructorThrows_ShouldThrowWhenCalled(
		[Deferred] Func<StockIndicator> createSut, IChocolateStock stock)
	{
		stock.Mock.Setup.Count.Throws<InvalidOperationException>();

		void Act()
			=> createSut();

		await That(Act).Throws<InvalidOperationException>();
	}

	[Theory]
	[AutoMockArguments]
	public async Task DefaultBehavior_WhenAssignedInModuleInitializer_ShouldApplyToTheArguments(ConfiguredValue value)
		=> await That(value.Id).IsEqualTo(42);

	[Theory]
	[AutoMockArguments("name", 5)]
	public async Task WithSeveralArguments_ShouldNotPassThemToTheClassUnderTest(string name,
		int retries, OptionalArgumentsService sut)
	{
		await That(name).IsEqualTo("name");
		await That(retries).IsEqualTo(5);
		await That(sut.Name).IsNull();
	}

	[Theory]
	[AutoMockArguments]
	public async Task DisplayName_ShouldNotReadTheProperties(IChocolateStock stock)
		=> await That(stock.Mock.VerifyThatAllInteractionsAreVerified()).IsTrue();

	[Theory]
	[AutoMockArguments("Dark\n", 4)]
	public async Task DisplayName_ShouldDescribeTheMocks(string type, int amount, IChocolateStock stock)
	{
		await That(type).IsEqualTo("Dark\n");
		await That(amount).IsEqualTo(4);
		await That(stock.ToString()).IsEqualTo("Mockolate.Frameworks.TestHelpers.Domain.IChocolateStock mock");
		// Runners choose whether the name starts with the class, as the default does, or only with the method, as Rider's does.
		await That(TestContext.Current.Test?.TestDisplayName).EndsWith(
			"DisplayName_ShouldDescribeTheMocks(type: \"Dark\\n\", amount: 4, stock: Mockolate.Frameworks.TestHelpers.Domain.IChocolateStock mock)");
	}

	[Theory]
	[AutoMockArguments(Traits = ["Category", "Chocolate",])]
	public async Task Traits_ShouldApplyToTheTestCase(IChocolateStock stock)
	{
		await That(stock).IsNotNull();
		await That(TestContext.Current.Test?.Traits["Category"]).IsEqualTo(["Chocolate",]);
	}

	[Theory]
	[AutoMockArguments(Explicit = true)]
	public void Explicit_ShouldNotRunByDefault(IChocolateStock stock)
		=> throw new InvalidOperationException($"An explicit test case ran with {stock}.");

	[Theory]
	[AutoMockArguments(Skip = "The attribute skips it.")]
	public void Skip_ShouldSkipTheTestCase(IChocolateStock stock)
		=> throw new InvalidOperationException($"A skipped test case ran with {stock}.");

	[Theory]
	[AutoMockArguments(TestDisplayName = "Ships an order")]
	public async Task TestDisplayName_ShouldReplaceTheNameOfTheMethod(IChocolateStock stock)
	{
		await That(stock).IsNotNull();
		await That(TestContext.Current.Test?.TestDisplayName)
			.IsEqualTo("Ships an order(stock: Mockolate.Frameworks.TestHelpers.Domain.IChocolateStock mock)");
	}

	[Theory]
	[AutoMockArguments(TestDisplayName = "Each percentage")]
	public async Task TestDisplayName_WithCollection_ShouldKeepTheArgumentsOfEachTestCase(
		[ValueFrom(nameof(Percentages))] int percentage)
		=> await That(TestContext.Current.Test?.TestDisplayName).IsEqualTo($"Each percentage(percentage: {percentage})")
			.Because("xUnit describes the arguments after the display name, so the test cases of the elements have unique names");

	[Theory]
	[InlineData(3)]
	[AutoMockArguments(4)]
	public async Task WithInlineData_ShouldRunBoth(int id)
		=> await That(id).IsOneOf(3, 4);

	public readonly struct ConfiguredValue(int id)
	{
		public int Id { get; } = id;
	}
}

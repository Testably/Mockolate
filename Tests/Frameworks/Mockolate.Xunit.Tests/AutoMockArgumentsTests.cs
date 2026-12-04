using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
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
			() => MockBehavior.Default.WithDefaultValueFor(() => new ConfiguredValue(42))
				.WithDefaultValueFor<IChocolateWrapper>(() => new FakeChocolateWrapper());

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

	private static readonly ConcurrentBag<IChocolateStock> Stocks = [];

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
	[AutoMockArguments]
	public async Task DefaultBehavior_WithValueForAnInterface_ShouldPassItInsteadOfAMock(WrappingStation sut,
		IChocolateWrapper wrapper)
	{
		await That(wrapper).Is<FakeChocolateWrapper>();
		await That(sut.Wrapper).IsSameAs(wrapper);
	}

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
	public async Task DisplayName_ShouldOnlyShowTheGivenArguments(string type, int amount, IChocolateStock stock)
	{
		await That(type).IsEqualTo("Dark\n");
		await That(amount).IsEqualTo(4);
		await That(stock.ToString()).IsEqualTo("Mockolate.Frameworks.TestHelpers.Domain.IChocolateStock mock");
		// Runners choose whether the name starts with the class, as the default does, or only with the method, as Rider's does.
		await That(TestContext.Current.Test?.TestDisplayName).EndsWith(
			"DisplayName_ShouldOnlyShowTheGivenArguments [type: \"Dark\\n\", amount: 4]");
	}

	[Theory]
	[AutoMockArguments]
	public async Task DisplayName_WithoutGivenArguments_ShouldBeTheNameOfTheTest(StockReport sut, IChocolateStock stock)
	{
		await That(sut).IsNotNull();
		await That(stock).IsNotNull();
		await That(TestContext.Current.Test?.TestDisplayName)
			.EndsWith("DisplayName_WithoutGivenArguments_ShouldBeTheNameOfTheTest");
	}

	[Theory]
	[AutoMockArguments(1.5, Flavor.Dark, null)]
	public async Task DisplayName_WithGivenArgumentsAndCollections_ShouldShowThemWithTheInvariantCulture(double price,
		Flavor flavor, string? note, [ValueFrom(nameof(Percentages))] int percentage,
		[ValueFrom(nameof(Rules))] DiscountRule rule, PriceCalculator sut)
	{
		await That(price).IsEqualTo(1.5);
		await That(note).IsNull();
		await That(sut.Rule).IsSameAs(rule);
		int ruleIndex = rule.ProductCode == "Dark" ? 0 : 1;
		await That(TestContext.Current.Test?.TestDisplayName).EndsWith(
			$"ShouldShowThemWithTheInvariantCulture [price: 1.5, flavor: {flavor}, note: null, percentage: {percentage}, rule: Rules[{ruleIndex}]]");
	}

	[Fact]
	public async Task GetData_WithAnotherCulture_ShouldLabelTheRowsWithTheInvariantCulture()
	{
		MethodInfo method = typeof(AutoMockArgumentsTests).GetMethod(
			nameof(DisplayName_WithGivenArgumentsAndCollections_ShouldShowThemWithTheInvariantCulture))!;
		AutoMockArgumentsAttribute attribute = method.GetCustomAttribute<AutoMockArgumentsAttribute>()!;
		await using DisposalTracker disposalTracker = new();
		CultureInfo culture = CultureInfo.CurrentCulture;
		IReadOnlyCollection<ITheoryDataRow> rows;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("de-DE");
			rows = await attribute.GetData(method, disposalTracker);
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}

		await That(rows.Select(row => row.Label)).IsEqualTo([
			"price: 1.5, flavor: Dark, note: null, percentage: 1, rule: Rules[0]",
			"price: 1.5, flavor: Dark, note: null, percentage: 1, rule: Rules[1]",
			"price: 1.5, flavor: Dark, note: null, percentage: 3, rule: Rules[0]",
			"price: 1.5, flavor: Dark, note: null, percentage: 3, rule: Rules[1]",
		]).InAnyOrder();
	}

	[Fact]
	public async Task GetData_WithMoreArgumentsThanParameters_ShouldThrowMockException()
	{
		AutoMockArgumentsAttribute attribute = new(1, 2);
		MethodInfo method = typeof(AutoMockArgumentsTests).GetMethod(nameof(WithInlineData_ShouldRunBoth))!;
		await using DisposalTracker disposalTracker = new();

		async Task Act()
			=> await attribute.GetData(method, disposalTracker);

		await That(Act).Throws<Mockolate.Exceptions.MockException>()
			.WithMessage("AutoMockArguments has 2 arguments, but the test method has only 1 parameters.");
	}

	[Theory]
	[AutoMockArguments]
	public async Task DisplayName_WhenAGetterOfTheClassUnderTestCallsAMock_ShouldNotCallIt(StockReport sut,
		IChocolateStock stock)
	{
		await That(stock.Mock.Verify.Count.Got()).Never()
			.Because("the name of the test case does not read the properties of the class under test");
		await That(stock.Mock.VerifyThatAllInteractionsAreVerified()).IsTrue();

		stock.Mock.Setup.Count.Returns(3);

		await That(sut.Available).IsEqualTo(3);
	}

	[Theory]
	[AutoMockArguments]
	public async Task DisplayName_WhenAGetterOfAMockedClassCallsAMock_ShouldNotCallIt(StockMonitor sut,
		IChocolateStock stock)
	{
		await That(stock.Mock.Verify.Count.Got()).Never()
			.Because("the name of the test case does not read the properties of the mocked class");
		await That(sut.Mock.VerifyThatAllInteractionsAreVerified()).IsTrue();

		stock.Mock.Setup.Count.Returns(3);

		await That(sut.Available).IsEqualTo(3);
	}

	[Theory]
	[AutoMockArguments(4, Label = "four")]
	public async Task Label_ShouldReplaceTheArguments(int amount, IChocolateStock stock)
	{
		await That(amount).IsEqualTo(4);
		await That(stock).IsNotNull();
		await That(TestContext.Current.Test?.TestDisplayName).EndsWith("Label_ShouldReplaceTheArguments [four]");
	}

	[Theory]
	[AutoMockArguments(4, Label = "four")]
	public async Task Label_WithCollection_ShouldKeepTheElementOfEachTestCase(int amount,
		[ValueFrom(nameof(Percentages))] int percentage)
	{
		await That(amount).IsEqualTo(4);
		await That(TestContext.Current.Test?.TestDisplayName)
			.EndsWith($"Label_WithCollection_ShouldKeepTheElementOfEachTestCase [four, percentage: {percentage}]")
			.Because("the test cases of the elements need unique names");
	}

	[Theory]
	[AutoMockArguments(4, TestDisplayName = "Buy chocolate", Label = "four")]
	public async Task Label_WithTestDisplayName_ShouldFollowIt(int amount, IChocolateStock stock)
	{
		await That(amount).IsEqualTo(4);
		await That(stock).IsNotNull();
		await That(TestContext.Current.Test?.TestDisplayName).IsEqualTo("Buy chocolate [four]");
	}

	[Theory]
	[AutoMockArguments(4, Label = "")]
	public async Task Label_WhenEmpty_ShouldOnlyHideTheGivenArguments(int amount,
		[ValueFrom(nameof(Percentages))] int percentage)
	{
		await That(amount).IsEqualTo(4);
		await That(TestContext.Current.Test?.TestDisplayName)
			.EndsWith($"Label_WhenEmpty_ShouldOnlyHideTheGivenArguments [percentage: {percentage}]");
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
			.IsEqualTo("Ships an order");
	}

	[Theory]
	[AutoMockArguments(TestDisplayName = "Each percentage")]
	public async Task TestDisplayName_WithCollection_ShouldKeepTheArgumentsOfEachTestCase(
		[ValueFrom(nameof(Percentages))] int percentage)
		=> await That(TestContext.Current.Test?.TestDisplayName).IsEqualTo($"Each percentage [percentage: {percentage}]")
			.Because("xUnit shows the label after the display name, so the test cases of the elements have unique names");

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

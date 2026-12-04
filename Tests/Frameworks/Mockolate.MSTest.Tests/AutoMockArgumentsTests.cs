using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mockolate.Exceptions;
using Mockolate.Frameworks.TestHelpers.Domain;
using Mockolate.Integrations.MSTest;

[assembly: TestDataSourceOptions(TestDataSourceUnfoldingStrategy.Fold)]

namespace Mockolate.MSTest.Tests;

[TestClass]
public sealed partial class AutoMockArgumentsTests
{
	private static int _retries;
	private static int _reads;
	private static IOrderRepository? _firstRepository;
	private static readonly ConcurrentBag<IChocolateStock> Stocks = [];

	public TestContext TestContext { get; set; } = null!;

	[TestMethod]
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

	[TestMethod]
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

	[TestMethod]
	[AutoMockArguments]
	public async Task WithSealedClassParameter_ShouldPassARealInstanceWithTheParameterMocks(SealedOrderService sut,
		IOrderRepository repository)
	{
		await That(sut.GetType()).IsEqualTo(typeof(SealedOrderService));
		await That(sut.Repository).IsSameAs(repository);
	}

	[TestMethod]
	[AutoMockArguments(1)]
	[AutoMockArguments(2)]
	public async Task WithSeveralAttributes_ShouldRunOneTestCaseForEach(int id, OrderService sut,
		IOrderRepository repository)
	{
		sut.Ship(id);

		await That(repository.Mock.Verify.Find(id)).Once();
	}

	[TestMethod]
	[AutoMockArguments("name", 5)]
	public async Task WithSeveralArguments_ShouldNotPassThemToTheClassUnderTest(string name,
		int retries, OptionalArgumentsService sut)
	{
		await That(name).IsEqualTo("name");
		await That(retries).IsEqualTo(5);
		await That(sut.Name).IsNull();
	}

	[TestMethod]
	[AutoMockArguments(null)]
	public async Task WithSingleNullArgument_ShouldPassNull(string? name,
		OptionalArgumentsService sut)
	{
		await That(name).IsNull();
		await That(sut.Name).IsNull();
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task AsDefault_ShouldBeReturnedByMembersWithoutSetup(IWarehouse warehouse,
		[AsDefault] IOrderRepository repository)
		=> await That(warehouse.Repository).IsSameAs(repository);

	[TestMethod]
	[AutoMockArguments]
	public async Task AsDefault_WithType_ShouldBePassedToTheClassUnderTestAndReturnedForTheType(OrderService sut,
		IWarehouse warehouse, [AsDefault(typeof(IOrderRepository))] InMemoryOrderStore store)
	{
		store.Orders.Add(new Order(42, 10m));

		bool result = sut.Ship(42);

		await That(result).IsTrue();
		await That(warehouse.Repository).IsSameAs(store);
	}

	[TestMethod]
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

	[TestMethod]
	[AutoMockArguments]
	public async Task Deferred_ShouldCreateTheClassUnderTestWithTheSetupsOfTheTest(
		[Deferred] Func<StockIndicator> createSut, IChocolateStock stock)
	{
		stock.Mock.Setup.Count.Returns(5);

		StockIndicator sut = createSut();

		await That(sut.IsAvailable).IsTrue();
		await That(sut.Stock).IsSameAs(stock);
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task ValueFrom_ShouldPassTheValueToTheClassUnderTest(PriceCalculator sut,
		[ValueFrom(nameof(TenPercentOff))] DiscountRule rule)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(10m);
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task ValueProvider_ShouldPassTheValueToTheClassUnderTest(PriceCalculator sut,
		[Discount(25)] DiscountRule rule)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(25m);
	}

	private static DiscountRule TenPercentOff => new()
	{
		Percentage = 10m,
	};

	[TestMethod]
	[AutoMockArguments]
	public async Task Deferred_WhenTheConstructorThrows_ShouldThrowWhenCalled(
		[Deferred] Func<StockIndicator> createSut, IChocolateStock stock)
	{
		stock.Mock.Setup.Count.Throws<InvalidOperationException>();

		void Act()
			=> createSut();

		await That(Act).Throws<InvalidOperationException>();
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task DefaultBehavior_WhenAssignedInModuleInitializer_ShouldApplyToTheArguments(ConfiguredValue value)
		=> await That(value.Id).IsEqualTo(42);

	[TestMethod]
	[AutoMockArguments]
	public async Task DefaultBehavior_WithValueForAnInterface_ShouldPassItInsteadOfAMock(WrappingStation sut,
		IChocolateWrapper wrapper)
	{
		await That(wrapper).Is<FakeChocolateWrapper>();
		await That(sut.Wrapper).IsSameAs(wrapper);
	}

	[TestMethod]
	[AutoMockArguments("Hello {0}", 4L)]
	public async Task DisplayName_ShouldContainTheGivenArguments(string text, long amount, IOrderRepository repository)
		=> await That(TestContext.TestDisplayName)
			.IsEqualTo("DisplayName_ShouldContainTheGivenArguments(\"Hello {0}\", 4)");

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WithoutArguments_ShouldBeTheMethodName(IOrderRepository repository)
		=> await That(TestContext.TestDisplayName).IsEqualTo(nameof(DisplayName_WithoutArguments_ShouldBeTheMethodName));

	[TestMethod(DisplayName = "Custom name")]
	[AutoMockArguments(4)]
	public async Task DisplayName_WithCustomNameOnTheTestMethod_ShouldKeepIt(int amount, IOrderRepository repository)
		=> await That(TestContext.TestDisplayName).IsEqualTo("Custom name(4)");

	[TestMethod]
	public async Task GetData_WithMoreArgumentsThanParameters_ShouldThrowMockException()
	{
		AutoMockArgumentsAttribute attribute = new(1, 2);
		MethodInfo method = typeof(DataTargets).GetMethod(nameof(DataTargets.OneParameter))!;

		List<object?[]> Act() => attribute.GetData(method).ToList();

		await That(Act).Throws<MockException>()
			.WithMessage("AutoMockArguments has 2 arguments, but the test method has only 1 parameters.");
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task ValueFrom_WithCollections_ShouldRunANamedTestCaseForEachCombination(
		[ValueFrom(nameof(Percentages))] int percentage, [ValueFrom(nameof(Rules))] DiscountRule rule, PriceCalculator sut)
	{
		int index = rule.ProductCode == "Dark" ? 0 : 1;

		await That(sut.Rule).IsSameAs(rule);
		await That(TestContext.TestDisplayName).IsEqualTo(
			$"{nameof(ValueFrom_WithCollections_ShouldRunANamedTestCaseForEachCombination)}(percentage: {percentage}, rule: Rules[{index}])");
	}

	[TestMethod]
	[AutoMockArguments("a\"b\\\n", '\'', true, 1.5, Flavor.Milk, new[] { 1, 2, }, null)]
	public async Task DisplayName_ShouldFormatTheGivenArgumentsLikeDataRow(string text, char letter, bool flag,
		double ratio, Flavor flavor, int[] numbers, string? name)
		=> await That(TestContext.TestDisplayName).IsEqualTo(
			"DisplayName_ShouldFormatTheGivenArgumentsLikeDataRow(\"a\\\"b\\\\\\n\", '\\'', True, 1.5, Milk, [1,2], null)");

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WithElementsOfSimpleTypes_ShouldFormatThemLikeDataRow(
		[OneOf("Dark \"70%\"")] string text, [OneOf('c')] char letter, [OneOf(true)] bool flag, [OneOf(4L)] long amount,
		[OneOf(2.5)] double ratio, [ValueFrom(nameof(Prices))] decimal price, [OneOf(Flavor.Milk)] Flavor flavor)
		=> await That(TestContext.TestDisplayName).IsEqualTo(
			"DisplayName_WithElementsOfSimpleTypes_ShouldFormatThemLikeDataRow(text: \"Dark \\\"70%\\\"\", letter: 'c', flag: True, amount: 4, ratio: 2.5, price: 1.5, flavor: Milk)");

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WithNullElement_ShouldShowNull([OneOf(null, "Milk")] string? flavor)
		=> await That(TestContext.TestDisplayName).IsEqualTo(
			$"{nameof(DisplayName_WithNullElement_ShouldShowNull)}(flavor: {(flavor is null ? "null" : "\"Milk\"")})");

	[TestMethod]
	public async Task GetDisplayName_ShouldFormatEachGivenArgumentLikeDataRow()
	{
		MethodInfo method = typeof(DataTargets).GetMethod(nameof(DataTargets.OneValue))!;
		object?[] values =
		[
			"a\"b\\'", new string(new[] { (char)7, (char)11, (char)0x2028, (char)0xD800, 'x', (char)0xD83D, (char)0xDE00, (char)0xDC00, }),
			'\'', '"', '\\', (char)0xD800, true, Flavor.Milk, 4L, 1.5m, 2.5, new[] { 1, 2, }, null,
		];
		CultureInfo culture = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		List<string?> names;
		List<string?> expected;
		try
		{
			names = values.Select(value => new AutoMockArgumentsAttribute(value).GetDisplayName(method, null)).ToList();
			expected = values.Select(value => new DataRowAttribute(value).GetDisplayName(method, [value,])?
				.Replace($"{nameof(DataTargets.OneValue)} (", $"{nameof(DataTargets.OneValue)}(")).ToList();
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}

		await That(names).IsEqualTo(expected);
	}

	[TestMethod]
	public async Task GetDisplayName_WithEqualElements_ShouldNameThemByIndex()
	{
		AutoMockArgumentsAttribute attribute = new();
		MethodInfo method = typeof(DataTargets).GetMethod(nameof(DataTargets.WithEqualElements))!;

		List<string?> names = attribute.GetData(method).Select(row => attribute.GetDisplayName(method, row)).ToList();

		await That(names).IsEqualTo([
				"WithEqualElements(retries: OneOf[0])", "WithEqualElements(retries: OneOf[1])", "WithEqualElements(retries: 3)",
			])
			.Because("two test cases with the same name could not be told apart");
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WithElementsOfAClass_ShouldNameThemByIndexWithoutCallingToString(
		[ValueFrom(nameof(Bars))] ChocolateBar bar)
	{
		await That(TestContext.TestDisplayName).IsEqualTo(
			$"{nameof(DisplayName_WithElementsOfAClass_ShouldNameThemByIndexWithoutCallingToString)}(bar: Bars[{(bar.Flavor == "Dark" ? 0 : 1)}])");
		await That(ChocolateBar.ToStringCalls).IsEqualTo(0)
			.Because("the ToString of a class can be user code with side effects");
	}

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WithMockElements_ShouldNameThemByIndex([ValueFrom(nameof(Repositories))] IOrderRepository repository)
		=> await That(TestContext.TestDisplayName).StartsWith(
			$"{nameof(DisplayName_WithMockElements_ShouldNameThemByIndex)}(repository: Repositories[");

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WhenTheElementsChange_ShouldNameThemByIndex([ValueFrom(nameof(ChangingNumbers))] int number)
		=> await That(TestContext.TestDisplayName).IsEqualTo(
				$"{nameof(DisplayName_WhenTheElementsChange_ShouldNameThemByIndex)}(number: ChangingNumbers[0])")
			.Because("the name must be the same each time the test cases are created");

	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WhenTheProvidedElementsChange_ShouldNameThemByIndex([Changing] int number)
		=> await That(TestContext.TestDisplayName).IsEqualTo(
				$"{nameof(DisplayName_WhenTheProvidedElementsChange_ShouldNameThemByIndex)}(number: Changing[0])")
			.Because("the name must be the same each time the test cases are created");

#if NET8_0_OR_GREATER
	[TestMethod]
	[AutoMockArguments]
	public async Task DisplayName_WhenTheProviderCountsWithoutProvidingTheValues_ShouldNameThemByIndex([Counted(1, 2)] int number)
		=> await That(TestContext.TestDisplayName).IsEqualTo(
				$"{nameof(DisplayName_WhenTheProviderCountsWithoutProvidingTheValues_ShouldNameThemByIndex)}(number: Counted[{number - 1}])")
			.Because("the provider is not called to name the test cases");
#endif

	private static decimal[] Prices => [1.5m,];

	private static ChocolateBar[] Bars => [new("Dark"), new("Milk"),];

	private static IOrderRepository[] Repositories => [IOrderRepository.CreateMock(), IOrderRepository.CreateMock(),];

	private static int[] ChangingNumbers => [Interlocked.Increment(ref _reads),];

	[TestMethod]
	public async Task ValueFrom_WithCollections_ShouldReturnARowForEachCombination()
	{
		MethodInfo method = typeof(AutoMockArgumentsTests).GetMethod(
			nameof(ValueFrom_WithCollections_ShouldRunANamedTestCaseForEachCombination))!;

		List<object?[]> rows = new AutoMockArgumentsAttribute().GetData(method).ToList();

		await That(rows.Select(row => ((int)row[0]!, ((DiscountRule)row[1]!).ProductCode))).IsEqualTo([
			(1, "Dark"), (1, "Milk"), (3, "Dark"), (3, "Milk"),
		]);
	}

	[TestMethod]
	[AutoMockArguments(1, true)]
	[AutoMockArguments(0, false)]
	public async Task ValueFrom_WithCollectionsAndGivenArguments_ShouldRunATestCaseForEachCombinationPerAttribute(
		int amount, bool isGift, [ValueFrom(nameof(Percentages))] int percentage,
		[ValueFrom(nameof(Rules))] DiscountRule rule, PriceCalculator sut, IChocolateStock stock)
	{
		int index = rule.ProductCode == "Dark" ? 0 : 1;

		await That(isGift).IsEqualTo(amount == 1);
		await That(sut.Rule).IsSameAs(rule);
		await That(TestContext.TestDisplayName).IsEqualTo(
			$"{nameof(ValueFrom_WithCollectionsAndGivenArguments_ShouldRunATestCaseForEachCombinationPerAttribute)}({amount}, {isGift}, percentage: {percentage}, rule: Rules[{index}])");
		await That(Stocks.Any(other => ReferenceEquals(other, stock))).IsFalse()
			.Because("each test case creates its own mocks");
		Stocks.Add(stock);
	}

	[TestMethod]
	public async Task ValueFrom_WithCollectionsAndGivenArguments_ShouldReturnARowForEachCombinationPerAttribute()
	{
		MethodInfo method = typeof(AutoMockArgumentsTests).GetMethod(
			nameof(ValueFrom_WithCollectionsAndGivenArguments_ShouldRunATestCaseForEachCombinationPerAttribute))!;

		List<object?[]> rows = method.GetCustomAttributes<AutoMockArgumentsAttribute>()
			.SelectMany(attribute => attribute.GetData(method)).ToList();

		await That(rows.Select(row => ((int)row[0]!, (bool)row[1]!, (int)row[2]!, ((DiscountRule)row[3]!).ProductCode)))
			.IsEqualTo([
				(1, true, 1, "Dark"), (1, true, 1, "Milk"), (1, true, 3, "Dark"), (1, true, 3, "Milk"),
				(0, false, 1, "Dark"), (0, false, 1, "Milk"), (0, false, 3, "Dark"), (0, false, 3, "Milk"),
			]).InAnyOrder().Because("each attribute is crossed only with the collections after its given arguments");
		await That(rows.Select(row => row[5]).Distinct().Count()).IsEqualTo(8);
	}

	private static int[] Percentages => [1, 3,];

	private static DiscountRule[] Rules =>
	[
		new() { ProductCode = "Dark", Percentage = 10m, },
		new() { ProductCode = "Milk", Percentage = 20m, },
	];

	// The test project folds its data sources, like the documentation recommends, so every attempt gets new mocks.
	[TestMethod]
	[Retry(2)]
	[AutoMockArguments]
	public async Task WithRetry_ShouldGetNewMocksForEveryAttempt(IOrderRepository repository)
	{
		if (Interlocked.Increment(ref _retries) == 1)
		{
			_firstRepository = repository;
			Assert.Fail("The first attempt fails.");
		}

		await That(repository).IsNotSameAs(_firstRepository);
	}

	public readonly struct ConfiguredValue(int id)
	{
		public int Id { get; } = id;
	}
}

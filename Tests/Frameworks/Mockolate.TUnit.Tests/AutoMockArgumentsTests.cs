using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using Mockolate.Integrations.TUnit;
using Mockolate.Frameworks.TestHelpers.Domain;

namespace Mockolate.TUnit.Tests;

public sealed partial class AutoMockArgumentsTests
{
	[Test]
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

	[Test]
	[AutoMockArguments]
	public async Task WhenTheClassUnderTestComesLast_ShouldPassTheParameterMocks(
		IOrderRepository repository, OrderService sut)
	{
		bool result = sut.Ship(7);

		await That(result).IsFalse();
		await That(repository.Mock.Verify.Find(7)).Once();
	}

	[Test]
	[AutoMockArguments]
	public async Task WithMockedTypeOnly_ShouldCreateAMock(ITaxCalculator taxCalculator)
	{
		taxCalculator.Mock.Setup.GetTax(100m).Returns(20m);

		decimal result = taxCalculator.GetTax(100m);

		await That(result).IsEqualTo(20m);
	}

	[Test]
	[AutoMockArguments]
	public async Task WithOptionalAndNullableParameters_ShouldUseTheirDefaults(
		OptionalArgumentsService sut, IOrderRepository repository)
	{
		await That(sut.Repository).IsSameAs(repository);
		await That(sut.Name).IsNull();
		await That(sut.Retries).IsEqualTo(3);
		await That(sut.Tags).IsEmpty();
	}

	[Test]
	[AutoMockArguments("EUR")]
	public async Task WithArgument_ShouldPassItOnlyToTheFirstParameter(
		string currency, PricingService sut, ITaxCalculator taxCalculator)
	{
		taxCalculator.Mock.Setup.GetTax(100m).Returns(20m);

		string result = sut.GetPrice(new Order(1, 100m));

		await That(currency).IsEqualTo("EUR");
		await That(result).IsEqualTo("120 ");
	}

	[Test]
	[AutoMockArguments(1)]
	[AutoMockArguments(2)]
	public async Task WithSeveralAttributes_ShouldRunOneTestCaseForEach(int id, OrderService sut,
		IOrderRepository repository)
	{
		sut.Ship(id);

		await That(repository.Mock.Verify.Find(id)).Once();
	}

	[Test]
	[AutoMockArguments("name", 5)]
	public async Task WithSeveralArguments_ShouldNotPassThemToTheClassUnderTest(string name,
		int retries, OptionalArgumentsService sut)
	{
		await That(name).IsEqualTo("name");
		await That(retries).IsEqualTo(5);
		await That(sut.Name).IsNull();
		await That(sut.Retries).IsEqualTo(3);
	}

	[Test]
	[AutoMockArguments("name")]
	public async Task WithNotSharedArgument_ShouldPassIt([NotShared] string name)
		=> await That(name).IsEqualTo("name");

	[Test]
	[AutoMockArguments]
	public async Task WithValueParameterOfAnotherName_ShouldNotPassItToTheClassUnderTest(int count, string text,
		OptionalArgumentsService sut)
	{
		await That(count).IsEqualTo(0);
		await That(sut.Retries).IsEqualTo(3);
		await That(sut.Name).IsNull();
	}

	[Test]
	[AutoMockArguments]
	public async Task WithValueParameterNamedLikeTheConstructorParameter_ShouldPassItToTheClassUnderTest(int retries,
		OptionalArgumentsService sut)
		=> await That(sut.Retries).IsEqualTo(retries);

	[Test]
	[AutoMockArguments]
	public async Task WithCancellationTokenParameter_ShouldPassTheTokenOfTUnit(IOrderRepository repository, CancellationToken token)
	{
		await That(repository).IsNotNull();
		await That(token.CanBeCanceled).IsTrue();
	}

	[Test]
	[AutoMockArguments]
	public async Task WithClassesOfTheSameSelfReferencingType_ShouldPassOneToTheOther(
		ChocolateNode first, ChocolateNode second)
	{
		await That(first.Parent).IsSameAs(second);
		await That(second.Parent).IsNull();
	}

	[Test]
	[AutoMockArguments(null)]
	public async Task WithSingleNullArgument_ShouldPassNull(string? name,
		OptionalArgumentsService sut)
	{
		await That(name).IsNull();
		await That(sut.Name).IsNull();
	}

	[Test]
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

	[Test]
	[AutoMockArguments]
	public async Task WithOptionsDelegates_ShouldUseTheDefaultOptions(ChocolateFactory sut)
		=> await That(sut.Options.Flavor).IsEqualTo("Dark");

	[Test]
	[AutoMockArguments]
	public async Task WithSeveralParametersOfTheType_ShouldMatchThemByName(TransferService sut,
		IAccount target, IAccount source)
	{
		sut.Transfer(10m);

		await That(source.Mock.Verify.Withdraw(10m)).Once();
		await That(target.Mock.Verify.Deposit(10m)).Once();
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_ShouldBeReturnedByMembersWithoutSetup(IWarehouse warehouse,
		[AsDefault] IOrderRepository repository)
	{
		bool found = warehouse.TryGetRepository(out IOrderRepository outRepository);

		await That(warehouse.Repository).IsSameAs(repository);
		await That(warehouse["Dark"]).IsSameAs(repository);
		await That(warehouse.GetRepository()).IsSameAs(repository);
		await That(await warehouse.GetRepositoryAsync()).IsSameAs(repository);
		await That(warehouse.GetStock().Repository).IsSameAs(repository);
		await That(found).IsFalse();
		await That(outRepository).IsSameAs(repository);
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WithSetupOrWrittenValue_ShouldNotBeReturned(IWarehouse warehouse,
		[AsDefault] IOrderRepository repository, [NotShared] IOrderRepository other)
	{
		warehouse.Mock.Setup.GetRepository().Returns(other);
		warehouse["Dark"] = other;

		await That(warehouse.GetRepository()).IsSameAs(other);
		await That(warehouse["Dark"]).IsSameAs(other);
		await That(warehouse["Milk"]).IsSameAs(repository);
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_ShouldStillBePassedToTheClassUnderTest(OrderService sut,
		[AsDefault] IOrderRepository repository)
	{
		sut.Ship(5);

		await That(repository.Mock.Verify.Find(5)).Once();
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WithType_ShouldBePassedToTheClassUnderTestAndReturnedForTheType(OrderService sut,
		IWarehouse warehouse, [AsDefault(typeof(IOrderRepository))] InMemoryOrderStore store,
		IShippingClient shippingClient)
	{
		Order order = new(42, 10m);
		store.Orders.Add(order);

		bool result = sut.Ship(42);

		await That(result).IsTrue();
		await That(shippingClient.Mock.Verify.Ship(order)).Once();
		await That(warehouse.Repository).IsSameAs(store);
		await That(await warehouse.GetRepositoryAsync()).IsSameAs(store);
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WithSeveralTypes_ShouldBePassedForEachOfThem(OrderService sut,
		[AsDefault(typeof(IOrderRepository), typeof(IShippingClient))] InMemoryOrderStore store)
	{
		Order order = new(42, 10m);
		store.Orders.Add(order);

		sut.Ship(42);

		await That(store.Shipped).IsEqualTo([order,]);
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WithTypeOfAnotherParameter_ShouldMatchThemByName(OrderService sut,
		IOrderRepository repository, [AsDefault(typeof(IOrderRepository))] InMemoryOrderStore store)
	{
		sut.Ship(42);

		await That(repository.Mock.Verify.Find(42)).Once();
	}
#if NET8_0_OR_GREATER

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WithGenericType_ShouldBePassedToTheClassUnderTestAndReturnedForTheType(
		OrderService sut, IWarehouse warehouse, [AsDefault<IOrderRepository>] InMemoryOrderStore store)
	{
		store.Orders.Add(new Order(42, 10m));

		bool result = sut.Ship(42);

		await That(result).IsTrue();
		await That(warehouse.Repository).IsSameAs(store);
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WithSeveralGenericTypes_ShouldBePassedForEachOfThem(OrderService sut,
		[AsDefault<IOrderRepository, IShippingClient>] InMemoryOrderStore store)
	{
		Order order = new(42, 10m);
		store.Orders.Add(order);

		sut.Ship(42);

		await That(store.Shipped).IsEqualTo([order,]);
	}
#endif

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_ShouldNotBeTheValueOfAnotherTestParameterOfItsType(
		[AsDefault(typeof(IOrderRepository))] InMemoryOrderStore store, IOrderRepository repository,
		[AsDefault(typeof(IServiceProvider))] FakeServiceProvider provider, IServiceProvider otherProvider)
	{
		await That(repository).IsNotSameAs(store);
		await That(otherProvider).IsNotSameAs(provider);
	}

	[Test]
	[AutoMockArguments]
	public async Task WithoutAsDefault_ShouldNotReturnTheParameter(IWarehouse warehouse, IOrderRepository repository)
		=> await That(warehouse.Repository).IsNotSameAs(repository);

	[Test]
	[AutoMockArguments(42)]
	public async Task AsDefault_WithGivenValue_ShouldBeReturnedForItsType([AsDefault] int count, IChocolateStock stock)
		=> await That(stock.Count).IsEqualTo(42);

	[Test]
	[AutoMockArguments("1.5")]
	public async Task AsDefault_WithGivenString_ShouldBeConvertedToItsType([AsDefault] decimal tax,
		ITaxCalculator calculator)
	{
		await That(tax).IsEqualTo(1.5m);
		await That(calculator.GetTax(100m)).IsEqualTo(1.5m);
	}

	[Test]
	[AutoMockArguments]
	public async Task AsDefault_WhenCreatedFromTheDefaultValues_ShouldNotAskForItself([AsDefault] int count,
		IChocolateStock stock)
	{
		await That(count).IsEqualTo(0);
		await That(stock.Count).IsEqualTo(0);
	}

	[Test]
	[AutoMockArguments]
	public async Task Deferred_ShouldCreateTheClassUnderTestWithTheSetupsOfTheTest(
		[Deferred] Func<StockIndicator> createSut, IChocolateStock stock)
	{
		stock.Mock.Setup.Count.Returns(5);

		StockIndicator sut = createSut();

		await That(sut.IsAvailable).IsTrue();
		await That(sut.Stock).IsSameAs(stock);
	}

	[Test]
	[AutoMockArguments]
	public async Task Deferred_WhenTheConstructorThrows_ShouldThrowWhenCalled(
		[Deferred] Func<StockIndicator> createSut, IChocolateStock stock)
	{
		stock.Mock.Setup.Count.Throws<InvalidOperationException>();

		void Act()
			=> createSut();

		await That(Act).Throws<InvalidOperationException>();
	}

	[Test]
	[AutoMockArguments]
	public async Task Deferred_ShouldCreateANewInstanceOnEachCall([Deferred] Func<StockIndicator> createSut,
		IChocolateStock stock)
	{
		StockIndicator first = createSut();
		StockIndicator second = createSut();

		await That(first).IsNotSameAs(second);
		await That(second.Stock).IsSameAs(stock);
	}

	[Test]
	[AutoMockArguments(3)]
	public async Task Deferred_WithInterface_ShouldCreateANewMockWithTheBehaviorOnEachCall([AsDefault] int count,
		[Deferred] Func<IChocolateStock> createStock)
	{
		IChocolateStock first = createStock();
		IChocolateStock second = createStock();

		await That(first).IsNotSameAs(second);
		await That(first.Count).IsEqualTo(3);
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_ShouldPassTheValueOfThePropertyToTheClassUnderTest(PriceCalculator sut,
		ITaxCalculator taxCalculator, [ValueFrom(nameof(TenPercentOff))] DiscountRule rule)
	{
		taxCalculator.Mock.Setup.GetTax(It.IsAny<decimal>()).Returns(1m);

		decimal price = sut.GetPrice(20m);

		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(10m);
		await That(price).IsEqualTo(19m);
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithConstant_ShouldPassItsValue([ValueFrom(nameof(DefaultProductCode))] string productCode)
		=> await That(productCode).IsEqualTo("Dark");

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithMethod_ShouldPassItsResultBeforeTheClassUnderTestIsCreated(StockIndicator sut,
		[ValueFrom(nameof(CreateStockOfFive))] IChocolateStock stock)
	{
		await That(sut.Stock).IsSameAs(stock);
		await That(sut.IsAvailable).IsTrue().Because("the constructor already sees the setup of the member");
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithNotShared_ShouldNotPassItToTheClassUnderTest(PriceCalculator sut,
		[NotShared] [ValueFrom(nameof(TenPercentOff))] DiscountRule rule)
	{
		await That(sut.Rule).IsNotSameAs(rule);
		await That(sut.Rule.Percentage).IsEqualTo(0m).Because("the class under test gets a created rule");
		await That(rule.Percentage).IsEqualTo(10m);
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithAsDefault_ShouldBeReturnedByMembersWithoutSetup(IWarehouse warehouse,
		[AsDefault] [ValueFrom(nameof(CreateRepository))] IOrderRepository repository)
	{
		await That(warehouse.Repository).IsSameAs(repository);
		await That(repository.Mock.Verify.Find(1)).Once()
			.Because("the repository is the instance that the member created");
	}

	[Test]
	[AutoMockArguments(5)]
	public async Task ValueFrom_WithGivenArguments_ShouldFillTheParameterAfterThem(int amount, PriceCalculator sut,
		[ValueFrom(nameof(TenPercentOff))] DiscountRule rule)
	{
		await That(amount).IsEqualTo(5);
		await That(sut.Rule).IsSameAs(rule);
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithCollections_ShouldRunOneTestCaseForEachCombination(
		[ValueFrom(nameof(Percentages))] int percentage, [ValueFrom(nameof(Rules))] DiscountRule rule,
		PriceCalculator sut, IChocolateStock stock)
	{
		ValueFromCases.Add((percentage, rule.ProductCode, stock));

		await That(sut.Rule).IsSameAs(rule);
	}

	[Test]
	[DependsOn(nameof(ValueFrom_WithCollections_ShouldRunOneTestCaseForEachCombination))]
	public async Task ValueFrom_WithCollections_ShouldCreateNewMocksForEachTestCase()
	{
		await That(ValueFromCases.Select(testCase => (testCase.Percentage, testCase.ProductCode))).IsEqualTo([
			(1, "Dark"), (1, "Milk"), (3, "Dark"), (3, "Milk"), (5, "Dark"), (5, "Milk"),
		]).InAnyOrder();
		await That(ValueFromCases.Select(testCase => testCase.Stock).Distinct().Count()).IsEqualTo(6);
	}

	[Test]
	[AutoMockArguments(1, true)]
	[AutoMockArguments(0, false)]
	public async Task ValueFrom_WithCollectionsAndGivenArguments_ShouldRunOneTestCaseForEachCombinationPerAttribute(
		int amount, bool isGift, [ValueFrom(nameof(Percentages))] int percentage,
		[ValueFrom(nameof(Rules))] DiscountRule rule, PriceCalculator sut, IChocolateStock stock)
	{
		GivenArgumentsCases.Add((amount, isGift, percentage, rule.ProductCode, stock));

		await That(sut.Rule).IsSameAs(rule);
	}

	[Test]
	[DependsOn(nameof(ValueFrom_WithCollectionsAndGivenArguments_ShouldRunOneTestCaseForEachCombinationPerAttribute))]
	public async Task ValueFrom_WithCollectionsAndGivenArguments_ShouldCreateNewMocksForEachTestCase()
	{
		await That(GivenArgumentsCases.Select(testCase
			=> (testCase.Amount, testCase.IsGift, testCase.Percentage, testCase.ProductCode))).IsEqualTo([
			(1, true, 1, "Dark"), (1, true, 1, "Milk"), (1, true, 3, "Dark"),
			(1, true, 3, "Milk"), (1, true, 5, "Dark"), (1, true, 5, "Milk"),
			(0, false, 1, "Dark"), (0, false, 1, "Milk"), (0, false, 3, "Dark"),
			(0, false, 3, "Milk"), (0, false, 5, "Dark"), (0, false, 5, "Milk"),
		]).InAnyOrder().Because("each attribute is crossed only with the collections after its given arguments");
		await That(GivenArgumentsCases.Select(testCase => testCase.Stock).Distinct().Count()).IsEqualTo(12);
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithCollectionsOfTheirOwnType_ShouldPassTheCollections(
		[ValueFrom(nameof(Boxes))] ChocolateBox box, [ValueFrom(nameof(Pralines))] Praline praline)
	{
		await That(box.Count()).IsEqualTo(2);
		await That(((PralineBox)praline).Count()).IsEqualTo(3);
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueProvider_WithCollection_ShouldRunOneTestCaseForEachElement([OneOf(2, 4)] int retries,
		OptionalArgumentsService sut, IOrderRepository repository)
	{
		ProviderCases.Add((retries, repository));

		await That(sut.Retries).IsEqualTo(retries).Because("the element is shared by name");
	}

	[Test]
	[DependsOn(nameof(ValueProvider_WithCollection_ShouldRunOneTestCaseForEachElement))]
	public async Task ValueProvider_WithCollection_ShouldCreateNewMocksForEachTestCase()
	{
		await That(ProviderCases.Select(testCase => testCase.Retries)).IsEqualTo([2, 4,]).InAnyOrder();
		await That(ProviderCases.Select(testCase => testCase.Repository).Distinct().Count()).IsEqualTo(2);
	}

#if NET8_0_OR_GREATER
	[Test]
	[AutoMockArguments]
	public async Task TypedValueProvider_ShouldPassItsValueToTheClassUnderTest(PriceCalculator sut,
		[TypedDiscount(25)] DiscountRule rule)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(25m);
	}

	[Test]
	[AutoMockArguments]
	public async Task TypedValueProvider_WithCollection_ShouldRunOneTestCaseForEachElement(
		[Percentages(10, 20)] int percentage)
	{
		TypedProviderCases.Add(percentage);

		await That(percentage).IsEqualTo(10).Or.IsEqualTo(20);
	}

	[Test]
	[DependsOn(nameof(TypedValueProvider_WithCollection_ShouldRunOneTestCaseForEachElement))]
	public async Task TypedValueProvider_WithCollection_ShouldRunEveryElement()
		=> await That(TypedProviderCases).IsEqualTo([10, 20,]).InAnyOrder();

	private static readonly ConcurrentBag<int> TypedProviderCases = [];
#endif

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithCollection_ShouldShareTheElementByName([ValueFrom(nameof(Retries))] int retries,
		OptionalArgumentsService sut)
		=> await That(sut.Retries).IsEqualTo(retries);

	[Test]
	[AutoMockArguments]
	public async Task ValueFrom_WithCollectionThatTheParameterTakes_ShouldPassTheCollection(
		[ValueFrom(nameof(Codes))] string[] codes)
		=> await That(codes).IsEqualTo(["Dark", "Milk",]);

	[Test]
	[AutoMockArguments]
	public async Task ValueProvider_ShouldPassItsValueToTheClassUnderTest(PriceCalculator sut,
		[Discount(25)] DiscountRule rule)
	{
		await That(sut.Rule).IsSameAs(rule);
		await That(rule.Percentage).IsEqualTo(25m);
		await That(rule.ProductCode).IsEqualTo("rule").Because("the provider gets the parameter");
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueProvider_WithNotShared_ShouldNotPassItToTheClassUnderTest(PriceCalculator sut,
		[NotShared] [Discount(25)] DiscountRule rule)
	{
		await That(sut.Rule).IsNotSameAs(rule);
		await That(sut.Rule.Percentage).IsEqualTo(0m).Because("the class under test gets a created rule");
	}

	[Test]
	[AutoMockArguments]
	public async Task ValueProvider_WithAsDefault_ShouldBeReturnedByMembersWithoutSetup(IWarehouse warehouse,
		[AsDefault] [OrderRepository] IOrderRepository repository)
	{
		await That(warehouse.Repository).IsSameAs(repository);
	}

	[Test]
	[AutoMockArguments(5)]
	public async Task ValueProvider_WithGivenArguments_ShouldFillTheParameterAfterThem(int amount,
		PriceCalculator sut, [Discount(25)] DiscountRule rule)
	{
		await That(amount).IsEqualTo(5);
		await That(sut.Rule).IsSameAs(rule);
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class OrderRepositoryAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => IOrderRepository.CreateMock();
	}

	private static readonly ConcurrentBag<(int Percentage, string ProductCode, IChocolateStock Stock)> ValueFromCases = new();

	private static readonly ConcurrentBag<(int Amount, bool IsGift, int Percentage, string ProductCode, IChocolateStock Stock)>
		GivenArgumentsCases = new();

	private static readonly ConcurrentBag<(int Retries, IOrderRepository Repository)> ProviderCases = new();

	private static DiscountRule[] Rules =>
	[
		new() { ProductCode = "Dark", Percentage = 10m, },
		new() { ProductCode = "Milk", Percentage = 20m, },
	];

	private static GiftBox Boxes => new(new ChocolateBox(), new ChocolateBox());

	private static PralineBox Pralines => new(new Praline(), new Praline(), new Praline());

	private static string[] Codes => ["Dark", "Milk",];

	private static int[] Percentages => [1, 3, 5,];

	private static int[] Retries => [2, 4,];

	private const string DefaultProductCode = "Dark";

	private static DiscountRule TenPercentOff => new()
	{
		ProductCode = "Dark",
		Percentage = 10m,
	};

	private static IChocolateStock CreateStockOfFive()
	{
		IChocolateStock stock = IChocolateStock.CreateMock();
		stock.Mock.Setup.Count.Returns(5);
		return stock;
	}

	private static IOrderRepository CreateRepository()
	{
		IOrderRepository repository = IOrderRepository.CreateMock();
		repository.Find(1);
		return repository;
	}

	[Test]
	[AutoMockArguments]
	public async Task WithNotSharedParameterOfTheType_ShouldIgnoreItWhenMatching(
		TransferService sut, IAccount source, IAccount target, [NotShared] IAccount other)
	{
		sut.Transfer(10m);

		await That(source.Mock.Verify.Withdraw(10m)).Once();
		await That(target.Mock.Verify.Deposit(10m)).Once();
		await That(other.Mock.Verify.Withdraw(10m)).Never();
	}

	public sealed class FakeServiceProvider : IServiceProvider
	{
		public object? GetService(Type serviceType)
			=> null;
	}
}

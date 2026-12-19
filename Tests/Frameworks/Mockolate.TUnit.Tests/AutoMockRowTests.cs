using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Mockolate.Exceptions;
using Mockolate.Integrations;
using Mockolate.Integrations.TUnit;
using Mockolate.Frameworks.TestHelpers.Domain;

namespace Mockolate.TUnit.Tests;

public sealed partial class AutoMockRowTests
{
	[Test]
	public async Task Create_WithSeveralParametersOfTheTypeAndNoMatchingName_ShouldThrow()
	{
		AutoMockRow row = CreateRow(nameof(Ambiguous));

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("The constructor parameter 'source' of type 'Mockolate.Frameworks.TestHelpers.Domain.IAccount' matches the test parameters 'first', 'second'; name one of them 'source' or mark the others [NotShared].");
	}

	[Test]
	public async Task Create_WithNameDifferingInCase_ShouldMatchTheParameter()
	{
		AutoMockRow row = CreateRow(nameof(DifferentCase));

		object?[] values = row.Create();
		((TransferService)values[0]!).Transfer(10m);

		await That(((IAccount)values[1]!).Mock.Verify.Withdraw(10m)).Once();
		await That(((IAccount)values[2]!).Mock.Verify.Deposit(10m)).Once();
	}

	[Test]
	public async Task Create_WithMoreArgumentsThanParameters_ShouldThrow()
	{
		void Act()
			=> CreateRow(nameof(DifferentCase), 1, 2, 3, 4);

		await That(Act).Throws<MockException>()
			.WithMessage("AutoMockArguments has 4 arguments, but the test method has only 3 parameters.");
	}

	[Test]
	public async Task Create_WithParameterThatCannotBeCreated_ShouldThrow()
	{
		AutoMockRow row = CreateRow(nameof(Uncreatable));

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("Mockolate cannot create the parameter 'service' of type 'Mockolate.TUnit.Tests.AutoMockRowTests+IUncreatableService'. Pass it as an argument, or register a default value for its type through AutoMockArgumentsAttribute.DefaultBehavior.");
	}

	[Test]
	public async Task Create_WithParameterThatCannotBeCreatedAndAsDefaultParameterOfItsType_ShouldNameIt()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultUncreatable)),
			GetNames(nameof(AsDefaultUncreatable)), _ => false, _ => false,
			index => index == 0 ? [typeof(IUncreatableService),] : null, _ => null, [new UncreatableService(),],
			null);

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("Mockolate cannot create the parameter 'service' of type 'Mockolate.TUnit.Tests.AutoMockRowTests+IUncreatableService'. Pass it as an argument, or register a default value for its type through AutoMockArgumentsAttribute.DefaultBehavior. The [AsDefault] parameter 'fake' is only used for mocks and constructor parameters, not for other test parameters.");
	}

	[Test]
	public async Task Create_WithDeferredParameterThatIsNoFunc_ShouldThrow()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(Uncreatable)),
			GetNames(nameof(Uncreatable)), _ => false, _ => true, _ => null, _ => null, [], null);

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("Mockolate cannot create the [Deferred] parameter 'service' of type 'Mockolate.TUnit.Tests.AutoMockRowTests+IUncreatableService'. Only a Func<T> of a type that Mockolate can create can be deferred.");
	}

	[Test]
	public async Task Create_ShouldOnlyAskForTheNotSharedMarkerOfParametersOfAMatchingType()
	{
		List<int> asked = [];
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(DifferentCase)),
			GetNames(nameof(DifferentCase)), index =>
			{
				asked.Add(index);
				return false;
			}, _ => false, _ => null, _ => null, [], null);

		row.Create();

		await That(asked).IsEqualTo([1, 2,]);
	}

	[Test]
	public async Task Create_WithAsDefaultParameter_ShouldTakePrecedenceOverTheBehavior()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultCount)),
			GetNames(nameof(AsDefaultCount)), _ => false, _ => false, index => index == 0 ? Type.EmptyTypes : null, _ => null, [42,],
			MockBehavior.Default.WithDefaultValueFor(() => 7));

		object?[] values = row.Create();

		await That(((IChocolateStock)values[1]!).Count).IsEqualTo(42);
	}

	[Test]
	public async Task Create_WithAsDefaultParameterFromTheDefaultValues_ShouldCreateItFromTheBehavior()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultCount)),
			GetNames(nameof(AsDefaultCount)), _ => false, _ => false, index => index == 0 ? Type.EmptyTypes : null, _ => null, [],
			MockBehavior.Default.WithDefaultValueFor(() => 7));

		object?[] values = row.Create();

		await That(values[0]).IsEqualTo(7);
		await That(((IChocolateStock)values[1]!).Count).IsEqualTo(7);
	}

	[Test]
	public async Task Create_WithDefaultValueForAMockableParameter_ShouldUseItAndShareItWithTheClassUnderTest()
	{
		int calls = 0;
		InMemoryOrderStore store = new();
		store.Orders.Add(new Order(42, 10m));
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(OrderServiceAndMocks)),
			GetNames(nameof(OrderServiceAndMocks)), _ => false, _ => false, _ => null, _ => null, [],
			MockBehavior.Default.WithDefaultValueFor<IOrderRepository>(() =>
			{
				calls++;
				return store;
			}));

		object?[] values = row.Create();
		bool result = ((OrderService)values[0]!).Ship(42);

		await That(values[1]).IsSameAs(store);
		await That(values[2]).Satisfies(x => x is IMock);
		await That(result).IsTrue();
		await That(calls).IsEqualTo(1);
	}

	[Test]
	public async Task Create_WithDefaultValueForAMockableParameterReturningNull_ShouldShareAMockWithTheClassUnderTest()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(OrderServiceAndMocks)),
			GetNames(nameof(OrderServiceAndMocks)), _ => false, _ => false, _ => null, _ => null, [],
			MockBehavior.Default.WithDefaultValueFor<IOrderRepository>(() => null!));

		object?[] values = row.Create();
		((OrderService)values[0]!).Ship(42);

		await That(((IOrderRepository)values[1]!).Mock.Verify.Find(42)).Once();
	}

	[Test]
	public async Task Create_WithDefaultValueGeneratorReturningNullForUnhandledTypes_ShouldCreateMocksForThem()
	{
		InMemoryOrderStore store = new();
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(OrderServiceAndMocks)),
			GetNames(nameof(OrderServiceAndMocks)), _ => false, _ => false, _ => null, _ => null, [],
			MockBehavior.Default.WithDefaultValueGenerator(new ShippingClientGenerator(store)));

		object?[] values = row.Create();
		Order order = new(42, 10m);
		((IOrderRepository)values[1]!).Mock.Setup.Find(42).Returns(order);
		((OrderService)values[0]!).Ship(42);

		await That(values[2]).IsSameAs(store);
		await That(store.Shipped).IsEqualTo([order,]);
	}

	[Test]
	public async Task Create_WithDefaultValueForANotSharedParameter_ShouldCallTheFactoryForItAndTheClassUnderTest()
	{
		List<InMemoryOrderStore> stores = [];
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(OrderServiceAndMocks)),
			GetNames(nameof(OrderServiceAndMocks)), index => index == 1, _ => false, _ => null, _ => null, [],
			MockBehavior.Default.WithDefaultValueFor<IOrderRepository>(() =>
			{
				InMemoryOrderStore store = new();
				stores.Add(store);
				return store;
			}));

		object?[] values = row.Create();

		await That(stores).HasCount(2);
		await That(values[1]).IsSameAs(stores[0]).Or.IsSameAs(stores[1]);
	}

	[Test]
	public async Task Create_WithDefaultValueForADeferredParameter_ShouldReturnItFromEachCall()
	{
		List<IChocolateStock> stocks = [];
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(DeferredStock)),
			GetNames(nameof(DeferredStock)), _ => false, _ => true, _ => null, _ => null, [],
			MockBehavior.Default.WithDefaultValueFor(() =>
			{
				IChocolateStock stock = IChocolateStock.CreateMock();
				stocks.Add(stock);
				return stock;
			}));

		Func<IChocolateStock> createStock = (Func<IChocolateStock>)row.Create()[0]!;
		IChocolateStock first = createStock();
		IChocolateStock second = createStock();

		await That(stocks).HasCount(2);
		await That(first).IsSameAs(stocks[0]);
		await That(second).IsSameAs(stocks[1]);
	}

	[Test]
	public async Task Create_WithAsDefaultParameter_ShouldNotBeTheValueOfAnotherTestParameter()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultStoreAndRepository)),
			GetNames(nameof(AsDefaultStoreAndRepository)), _ => false, _ => false,
			index => index == 0 ? [typeof(IOrderRepository),] : null, _ => null, [], null);

		object?[] values = row.Create();

		await That(values[1]).IsNotSameAs(values[0]).And.Satisfies(x => x is IMock);
		await That(((IWarehouse)values[2]!).Repository).IsSameAs(values[0]);
	}

	[Test]
	public async Task Create_WithAsDefaultParameterAndDefaultValueForItsType_ShouldUseTheDefaultValueForIt()
	{
		InMemoryOrderStore store = new();
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultRepository)),
			GetNames(nameof(AsDefaultRepository)), _ => false, _ => false,
			index => index == 0 ? Type.EmptyTypes : null, _ => null, [],
			MockBehavior.Default.WithDefaultValueFor<IOrderRepository>(() => store));

		object?[] values = row.Create();

		await That(values[0]).IsSameAs(store);
		await That(((IWarehouse)values[1]!).Repository).IsSameAs(store);
	}

	[Test]
	public async Task Create_WithAsDefaultTypeThatIsNotAssignable_ShouldThrow()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultCount)),
			GetNames(nameof(AsDefaultCount)), _ => false, _ => false, index => index == 0 ? [typeof(string),] : null, _ => null, [], null);

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("The [AsDefault] parameter 'count' of type 'System.Int32' is not assignable to 'System.String'.");
	}

	[Test]
	public async Task Create_WithNullAsDefaultType_ShouldThrow()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultCount)),
			GetNames(nameof(AsDefaultCount)), _ => false, _ => false, index => index == 0 ? [null!,] : null, _ => null, [], null);

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("The [AsDefault] parameter 'count' of type 'System.Int32' is not assignable to 'null'.");
	}

	[Test]
	public async Task Create_WithAsDefaultParameterAndGivenString_ShouldConvertItWithTheInvariantCulture()
	{
		CultureInfo previous = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
		try
		{
			AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultTax)),
				GetNames(nameof(AsDefaultTax)), _ => false, _ => false, index => index == 0 ? Type.EmptyTypes : null, _ => null,
				["1.5",], null);

			object?[] values = row.Create();

			await That(values[0]).IsEqualTo(1.5m)
				.Because("de-DE would read the '.' as a group separator and give 15");
			await That(((ITaxCalculator)values[1]!).GetTax(100m)).IsEqualTo(1.5m);
		}
		finally
		{
			CultureInfo.CurrentCulture = previous;
		}
	}

	[Test]
	public async Task Create_WithAsDefaultParameterAndGivenArgumentThatCannotBeConverted_ShouldThrow()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultCount)),
			GetNames(nameof(AsDefaultCount)), _ => false, _ => false, index => index == 0 ? Type.EmptyTypes : null, _ => null, ["x",],
			null);

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("The given argument 'x' of type 'System.String' cannot be converted to the [AsDefault] parameter 'count' of type 'System.Int32'. Pass a value of its type, for example with [ValueFrom].");
	}

	[Test]
	public async Task Create_WithAsDefaultValueTypeParameterAndGivenNull_ShouldThrow()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(AsDefaultCount)),
			GetNames(nameof(AsDefaultCount)), _ => false, _ => false, index => index == 0 ? Type.EmptyTypes : null, _ => null, [null,],
			null);

		void Act()
			=> row.Create();

		await That(Act).Throws<MockException>()
			.WithMessage("The given argument null cannot be converted to the [AsDefault] parameter 'count' of type 'System.Int32'. Pass a value of its type, for example with [ValueFrom].");
	}

	[Test]
	public async Task Create_WithValueFrom_ShouldUseTheValueInsteadOfCreatingIt()
	{
		IUncreatableService service = new UncreatableService();
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(Uncreatable)),
			GetNames(nameof(Uncreatable)), _ => false, _ => false, _ => null, _ => () => service, [], null);

		object?[] values = row.Create();

		await That(values[0]).IsSameAs(service);
	}

	[Test]
	public async Task Create_WithValueFrom_ShouldReadItOnce()
	{
		int calls = 0;
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(StockIndicatorAndStock)),
			GetNames(nameof(StockIndicatorAndStock)), _ => false, _ => false, _ => null,
			index => index == 1
				? () =>
				{
					calls++;
					return IChocolateStock.CreateMock();
				}
				: null, [], null);

		object?[] values = row.Create();

		await That(((StockIndicator)values[0]!).Stock).IsSameAs(values[1]);
		await That(calls).IsEqualTo(1);
	}

	[Test]
	public async Task Create_WithValueFromAndGivenArgument_ShouldUseTheArgumentWithoutReadingTheMember()
	{
		AutoMockRow row = new(typeof(AutoMockRowTests).Assembly, GetTypes(nameof(FromMethod)),
			GetNames(nameof(FromMethod)), _ => false, _ => false, _ => null,
			_ => () => throw new InvalidOperationException("The member must not be read."), [5,], null);

		object?[] values = row.Create();

		await That(values[0]).IsEqualTo(5);
	}

	[Test]
	public async Task GetValueFrom_WithoutAttribute_ShouldReturnNull()
	{
		Func<object?>? valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(Uncreatable))[0], 0, 0);

		await That(valueFrom is null).IsTrue();
	}

	[Test]
	public async Task GetValueFrom_WithProperty_ShouldReadItOnEachCall()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProperty))[0], 0, 0)!;

		object? first = valueFrom();
		object? second = valueFrom();

		await That(first).IsExactly<UncreatableService>();
		await That(second).IsNotSameAs(first);
	}

	[Test]
	public async Task GetValueFrom_WithMethod_ShouldCallIt()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromMethod))[0], 0, 0)!;

		await That(valueFrom()).IsEqualTo(42);
	}

	[Test]
	public async Task GetValueFrom_WithMemberOfBaseClass_ShouldReadIt()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromBase))!.GetParameters()[0];

		Func<object?> valueFrom = AutoMockRow.GetValueFrom(parameter, 0, 0)!;

		await That(valueFrom()).IsEqualTo("base");
	}

	[Test]
	public async Task GetValueFrom_WithPropertyThatHidesOneOfTheBaseClass_ShouldReadTheHidingProperty()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromHiding))!.GetParameters()[0];

		Func<object?> valueFrom = AutoMockRow.GetValueFrom(parameter, 0, 0)!;

		await That(valueFrom()).IsEqualTo("derived");
	}

	[Test]
	public async Task GetValueFrom_WithGenericMethodOfTheTestClass_ShouldCallTheMethodOfTheBaseClass()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromGeneric))!.GetParameters()[0];

		Func<object?> valueFrom = AutoMockRow.GetValueFrom(parameter, 0, 0)!;

		await That(valueFrom()).IsEqualTo("base");
	}

	[Test]
	public async Task GetValueFrom_WithInstanceMemberThatHidesAStaticOneOfTheBaseClass_ShouldThrow()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromShadowed))!.GetParameters()[0];

		void Act()
			=> AutoMockRow.GetValueFrom(parameter, 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method 'Shadowed' in 'Mockolate.TUnit.Tests.AutoMockRowTests+DerivedTestClass'.")
			.Because("like C# name lookup, the instance member hides the static one of the base class");
	}

	[Test]
	public async Task GetValueFrom_WithClosedGenericTestClass_ShouldReadTheMember()
	{
		ParameterInfo parameter = typeof(GenericTestClass<int>).GetMethod(nameof(GenericTestClass<int>.FromMember))!.GetParameters()[0];

		Func<object?> valueFrom = AutoMockRow.GetValueFrom(parameter, 0, 0)!;

		await That(valueFrom()).IsEqualTo("Int32");
	}

	[Test]
	public async Task GetValueFrom_WithOpenGenericTestClass_ShouldThrow()
	{
		ParameterInfo parameter = typeof(GenericTestClass<>).GetMethod(nameof(GenericTestClass<int>.FromMember))!.GetParameters()[0];

		void Act()
			=> AutoMockRow.GetValueFrom(parameter, 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The [ValueFrom] parameter 'value' cannot read 'Value', because the test framework does not provide the type arguments of the generic test class 'Mockolate.TUnit.Tests.AutoMockRowTests+GenericTestClass`1[T]'.");
	}

	[Test]
	public async Task GetValueFrom_WithPrivateMemberOfBaseClass_ShouldThrow()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromPrivateBase))!.GetParameters()[0];

		void Act()
			=> AutoMockRow.GetValueFrom(parameter, 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method 'PrivateBaseValue' in 'Mockolate.TUnit.Tests.AutoMockRowTests+DerivedTestClass'.");
	}

	[Test]
	public async Task GetValueFrom_WithMissingMember_ShouldThrow()
	{
		void Act()
			=> AutoMockRow.GetValueFrom(GetParameters(nameof(FromMissingMember))[0], 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method 'Missing' in 'Mockolate.TUnit.Tests.AutoMockRowTests'.");
	}

	[Test]
	public async Task GetValueFrom_WithInstanceProperty_ShouldThrow()
	{
		void Act()
			=> AutoMockRow.GetValueFrom(GetParameters(nameof(FromInstanceProperty))[0], 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method 'InstanceValue' in 'Mockolate.TUnit.Tests.AutoMockRowTests'.");
	}

	[Test]
	[Arguments(nameof(FromStaticReadonlyField), "ReadonlyNumber")]
	[Arguments(nameof(FromStaticReadonlyDecimalField), "ReadonlyPrice")]
	[Arguments(nameof(FromInstanceField), "_instanceNumber")]
	public async Task GetValueFrom_WithFieldThatIsNotConstant_ShouldThrow(string methodName, string memberName)
	{
		void Act()
			=> AutoMockRow.GetValueFrom(GetParameters(methodName)[0], 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage($"The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method '{memberName}' in 'Mockolate.TUnit.Tests.AutoMockRowTests'.")
			.Because("a field that is not constant would share one instance with all test cases");
	}

	[Test]
	[Arguments(nameof(DerivedTestClass.FromHiddenConstant), "HiddenConstant")]
	[Arguments(nameof(DerivedTestClass.FromFieldHiddenValue), "FieldHiddenValue")]
	public async Task GetValueFrom_WithFieldThatHidesAMemberOfTheBaseClass_ShouldThrow(string methodName,
		string memberName)
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(methodName)!.GetParameters()[0];

		void Act()
			=> AutoMockRow.GetValueFrom(parameter, 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage($"The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method '{memberName}' in 'Mockolate.TUnit.Tests.AutoMockRowTests+DerivedTestClass'.")
			.Because("like C# name lookup, the field hides the member of the base class");
	}

	[Test]
	public async Task GetValueFrom_WithEventThatHasTheNameOfAPropertyOfTheBaseClass_ShouldReadTheProperty()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromEventHiddenValue))!.GetParameters()[0];

		Func<object?> valueFrom = AutoMockRow.GetValueFrom(parameter, 0, 0)!;

		await That(valueFrom()).IsEqualTo("base")
			.Because("the compiler-generated backing field of the event is no member that C# name lookup finds, like the analyzer");
	}

	[Test]
	public async Task GetValueFrom_WithConstant_ShouldReadIt()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromConstant))[0], 0, 0)!;

		await That(valueFrom()).IsEqualTo(7);
	}

	[Test]
	public async Task GetValueFrom_WithDecimalConstant_ShouldReadIt()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromDecimalConstant))[0], 0, 0)!;

		await That(valueFrom()).IsEqualTo(1.5m)
			.Because("the compiler emits a decimal constant as a static readonly field with a DecimalConstantAttribute");
	}

	[Test]
	public async Task GetValueFrom_WithEnumConstant_ShouldReadTheEnumValue()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromEnumConstant))[0], 0, 0)!;

		await That(valueFrom()).IsEqualTo(StringComparison.Ordinal)
			.Because("the parameter only accepts the enum type, not its underlying value");
	}

	[Test]
	public async Task GetValueFrom_WithNullConstant_ShouldReturnNull()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromNullConstant))[0], 0, 0)!;

		await That(valueFrom()).IsNull();
	}

	[Test]
	public async Task GetValueFrom_WithConstantOfBaseClass_ShouldReadIt()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromBaseConstant))!.GetParameters()[0];

		Func<object?> valueFrom = AutoMockRow.GetValueFrom(parameter, 0, 0)!;

		await That(valueFrom()).IsEqualTo("base constant");
	}

	[Test]
	public async Task GetValueFrom_WithPrivateConstantOfBaseClass_ShouldThrow()
	{
		ParameterInfo parameter = typeof(DerivedTestClass).GetMethod(nameof(DerivedTestClass.FromPrivateBaseConstant))!.GetParameters()[0];

		void Act()
			=> AutoMockRow.GetValueFrom(parameter, 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The [ValueFrom] parameter 'value' needs a constant, static property or parameterless static method 'PrivateBaseConstant' in 'Mockolate.TUnit.Tests.AutoMockRowTests+DerivedTestClass'.");
	}

	[Test]
	public async Task GetValueFrom_WhenTheMemberThrows_ShouldThrowItsException()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromThrowingMember))[0], 0, 0)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<InvalidOperationException>().WithMessage("member failed")
			.Because("the exception of the member is not wrapped in a TargetInvocationException");
	}

	[Test]
	public async Task GetValueFrom_WithValueOfAnotherType_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromOtherType))[0], 0, 0)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The member 'Text' of 'Mockolate.TUnit.Tests.AutoMockRowTests' returned a 'System.String', which is not assignable to the [ValueFrom] parameter 'value' of type 'System.Int32'.");
	}

	[Test]
	public async Task GetValueFrom_WithNull_ShouldReturnNull()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromNull))[0], 0, 0)!;

		await That(valueFrom()).IsNull();
	}

	[Test]
	public async Task GetValueFrom_WithValueProvider_ShouldCallItWithTheParameter()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProvider))[0], 0, 0)!;

		await That(valueFrom()).IsEqualTo("fileName");
	}

	[Test]
	public async Task GetValueFrom_WithValueProviderOfAnotherType_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProviderOfOtherType))[0], 0, 0)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The value provider 'Mockolate.TUnit.Tests.AutoMockRowTests+NumberAttribute' returned a 'System.Int32', which is not assignable to the parameter 'text' of type 'System.String'.");
	}

	[Test]
	[Arguments(nameof(FromTwoProviders))]
	[Arguments(nameof(FromProviderAndValueFrom))]
	public async Task GetValueFrom_WithMoreThanOneValueProvider_ShouldThrow(string methodName)
	{
		void Act()
			=> AutoMockRow.GetValueFrom(GetParameters(methodName)[0], 0, 0);

		await That(Act).Throws<MockException>()
			.WithMessage("The parameter 'value' has more than one value provider or [ValueFrom].");
	}

	[Test]
	public async Task GetValueFrom_WithValueProviderReturningNullForAValueType_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromNullProvider))[0], 0, 0)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The value provider 'Mockolate.TUnit.Tests.AutoMockRowTests+NullAttribute' returned null, which is not assignable to the parameter 'count' of type 'System.Int32'.");
	}

	[Test]
	[Arguments(nameof(FromNullProviderForNullable))]
	[Arguments(nameof(FromNullProviderForReference))]
	public async Task GetValueFrom_WithValueProviderReturningNullForANullableParameter_ShouldReturnNull(
		string methodName)
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(methodName)[0], 0, 0)!;

		await That(valueFrom()).IsNull();
	}

	[Test]
	public async Task GetCases_WithoutValueFrom_ShouldReturnOneCase()
	{
		int[][] cases = AutoMockRow.GetCases(GetParameters(nameof(StockIndicatorAndStock)), 0, out _);

		await That(Format(cases)).IsEqualTo(["0,0",]);
	}

	[Test]
	public async Task GetCases_WithValuesAndCollection_ShouldReturnEveryCombination()
	{
		int[][] cases = AutoMockRow.GetCases(GetParameters(nameof(FromValuesAndCollection)), 0, out _);

		await That(Format(cases)).IsEqualTo(["0,0,0", "0,1,0", "0,2,0", "1,0,0", "1,1,0", "1,2,0",]);
	}

	[Test]
	public async Task GetCases_WithGivenArgument_ShouldNotCombineTheValuesOfItsParameter()
	{
		int[][] cases = AutoMockRow.GetCases(GetParameters(nameof(FromValuesAndCollection)), 1, out _);

		await That(Format(cases)).IsEqualTo(["0,0,0", "0,1,0", "0,2,0",]);
	}

	[Test]
	[Arguments(nameof(FromMissingMember))]
	[Arguments(nameof(FromThrowingCollection))]
	[Arguments(nameof(FromEmptyCollection))]
	public async Task GetCases_WithValueFromThatCannotBeUsed_ShouldReturnOneCaseThatReportsIt(string methodName)
	{
		int[][] cases = AutoMockRow.GetCases(GetParameters(methodName), 0, out _);

		await That(Format(cases)).IsEqualTo(["0",]);
	}

	[Test]
	public async Task GetCases_WithCollectionThatTheParameterTakes_ShouldReturnOneCase()
	{
		int[][] cases = AutoMockRow.GetCases(GetParameters(nameof(FromWholeCollection)), 0, out _);

		await That(Format(cases)).IsEqualTo(["0",]);
	}

	[Test]
	[Arguments(0, 7)]
	[Arguments(2, 9)]
	public async Task GetValueFrom_WithCollection_ShouldReturnTheElementAtThePosition(int position, int expected)
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromValuesAndCollection))[1], position, 3)!;

		await That(valueFrom()).IsEqualTo(expected);
	}

	[Test]
	public async Task GetValueFrom_WithCollection_ShouldReadItOnEachCall()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromNewServices))[0], 1, 2)!;

		object? first = valueFrom();
		object? second = valueFrom();

		await That(first).IsNotSameAs(second);
	}

	[Test]
	public async Task GetValueFrom_WithCollectionThatTheParameterTakes_ShouldReturnTheCollection()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromWholeCollection))[0], 0, 0)!;

		await That((int[])valueFrom()!).IsEqualTo([7, 8, 9,]);
	}

	[Test]
	[Arguments(nameof(FromCollectionOfItsOwnType))]
	[Arguments(nameof(FromDerivedCollectionOfItsOwnType))]
	[Arguments(nameof(FromCollectionOfItsBaseType))]
	[Arguments(nameof(FromCollectionOfItsOwnTypeForObject))]
	[Arguments(nameof(FromCollectionOfItsOwnTypeDeclaredAsEnumerable))]
	public async Task GetCases_WithCollectionOfItsOwnType_ShouldReturnOneCase(string methodName)
	{
		int[][] cases = AutoMockRow.GetCases(GetParameters(methodName), 0, out int[] counts);

		await That(Format(cases)).IsEqualTo(["0",]);
		await That(counts).IsEqualTo([0,]).Because("the parameter takes the collection as one value");
	}

	[Test]
	[Arguments(nameof(FromCollectionOfItsOwnType), typeof(ChocolateBox))]
	[Arguments(nameof(FromDerivedCollectionOfItsOwnType), typeof(GiftBox))]
	[Arguments(nameof(FromCollectionOfItsBaseType), typeof(PralineBox))]
	[Arguments(nameof(FromCollectionOfItsOwnTypeForObject), typeof(ChocolateBox))]
	[Arguments(nameof(FromCollectionOfItsOwnTypeDeclaredAsEnumerable), typeof(GiftBox))]
	[Arguments(nameof(FromProviderOfACollectionOfItsOwnType), typeof(GiftBox))]
	public async Task GetValueFrom_WithCollectionOfItsOwnType_ShouldReturnTheCollection(string methodName, Type expected)
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(methodName)[0], 0, 0)!;

		object? value = valueFrom();

		await That(value?.GetType()).IsEqualTo(expected);
		await That(((System.Collections.IEnumerable)value!).Cast<object?>().Count()).IsEqualTo(2)
			.Because("it is the collection and not one of its elements, which are empty");
	}

	[Test]
	public async Task GetCases_ShouldCountTheElementsOfEachCollection()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromValuesAndCollection)), 0, out int[] counts);

		await That(counts).IsEqualTo([2, 3, 0,]);
	}

	[Test]
	[Arguments(nameof(FromMissingMember), 0)]
	[Arguments(nameof(FromThrowingCollection), -1)]
	[Arguments(nameof(FromEmptyCollection), -1)]
	[Arguments(nameof(FromNullCollection), -1)]
	[Arguments(nameof(FromDeclaredWiderCollection), 0)]
	[Arguments(nameof(FromGenericParameter), 0)]
	public async Task GetCases_WithValueFromThatCannotBeCounted_ShouldNotCountTheElements(string methodName,
		int expected)
	{
		AutoMockRow.GetCases(GetParameters(methodName), 0, out int[] counts);

		await That(counts).IsEqualTo([expected,]);
	}

	[Test]
	[Arguments(nameof(FromProviderCollection), 3)]
	[Arguments(nameof(FromParameterNameLetters), 3)]
	[Arguments(nameof(FromProviderCollectionThatTheParameterTakes), 0)]
	[Arguments(nameof(FromThrowingProvider), -1)]
	[Arguments(nameof(FromDeclaredSingleProvider), 0)]
	[Arguments(nameof(FromDeclaredCollectionProvider), 2)]
	[Arguments(nameof(FromDeclaredOpenGenericProvider), 0)]
	[Arguments(nameof(FromDeclaredOpenGenericProviderForObject), 0)]
	[Arguments(nameof(FromGenericProviderParameter), 0)]
	[Arguments(nameof(FromProviderOfACollectionOfItsOwnType), 0)]
	[Arguments(nameof(FromDeclaredProviderOfACollectionOfItsOwnType), 0)]
	public async Task GetCases_WithValueProvider_ShouldCountTheElementsOfTheCollectionItReturns(string methodName,
		int expected)
	{
		AutoMockRow.GetCases(GetParameters(methodName), 0, out int[] counts);

		await That(counts).IsEqualTo([expected,]);
	}

#if NET8_0_OR_GREATER
	[Test]
	[Arguments(nameof(FromCountingProvider), 3)]
	[Arguments(nameof(FromProviderCountingNone), -1)]
	[Arguments(nameof(FromProviderCountingSingle), 0)]
	[Arguments(nameof(FromTypedSingleProvider), 0)]
	[Arguments(nameof(FromTypedObjectProvider), -1)]
	[Arguments(nameof(FromTypedCollectionProvider), 2)]
	[Arguments(nameof(FromProviderCountingNegative), -1)]
	[Arguments(nameof(FromProviderWithThrowingCount), -1)]
	[Arguments(nameof(FromTypedProviderWithOwnCount), 5)]
	[Arguments(nameof(FromTypedNullProvider), -1)]
	[Arguments(nameof(FromNullProviderForNullable), -1)]
	[Arguments(nameof(FromTypedNullableStructCollectionProvider), 2)]
	[Arguments(nameof(FromTypedProviderWithDeclaredElementType), 2)]
	[Arguments(nameof(FromTypedObjectProviderNarrowedToInt), 0)]
	[Arguments(nameof(FromTypedEnumerableProviderWithOpenGenericDeclaration), 2)]
	[Arguments(nameof(FromTypedProviderOfACollectionOfItsOwnType), 0)]
	public async Task GetCases_WithCountValues_ShouldUseItsCount(string methodName, int expected)
	{
		AutoMockRow.GetCases(GetParameters(methodName), 0, out int[] counts);

		await That(counts).IsEqualTo([expected,]);
	}

	[Test]
	public async Task GetValueFrom_WithCountValues_ShouldCheckTheProvidedValuesAgainstItsCount()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromCountingProvider))[0], 1, 3)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The value provider 'Mockolate.TUnit.Tests.AutoMockRowTests+CountingAttribute' returned 2 values for the parameter 'value', but 3 when the test cases were created.");
	}

	[Test]
	public async Task GetValueFrom_WhenCountValuesReturnedOneForASingleValue_ShouldReturnTheValue()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromSingleValueCountedAsOne))[0], 0, 1)!;

		await That(valueFrom()).IsEqualTo(7);
	}

	[Test]
	public async Task GetValueFrom_WhenCountValuesReturnedNullButTheProviderReturnsACollection_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromCountingProvider))[0], 0, 0)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The value provider 'Mockolate.TUnit.Tests.AutoMockRowTests+CountingAttribute' returned a 'System.Int32[]', which is not assignable to the parameter 'value' of type 'System.Int32'.");
	}
#endif

	[Test]
	public async Task GetValueFrom_WithValueProviderCollection_ShouldReturnTheElementAtThePosition()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProviderCollection))[0], 2, 3)!;

		await That(valueFrom()).IsEqualTo(5);
	}

	[Test]
	public async Task GetValueFrom_WithValueProviderCollectionThatTheParameterTakes_ShouldReturnTheCollection()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProviderCollectionThatTheParameterTakes))[0], 0, 0)!;

		await That((object?[])valueFrom()!).IsEqualTo([1, 3,]);
	}

	[Test]
	public async Task GetValueFrom_WithValueProviderElementOfAnotherType_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProviderCollectionOfOtherType))[0], 1, 2)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The element at index 1 of the value provider 'Mockolate.Frameworks.TestHelpers.Domain.OneOfAttribute' is a 'System.String', which is not assignable to the parameter 'value' of type 'System.Int32'.");
	}

	[Test]
	public async Task GetValueFrom_WhenTheCollectionHasMoreElementsThanWhenTheCasesWereCreated_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromValuesAndCollection))[1], 0, 2)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The member 'Numbers' of 'Mockolate.TUnit.Tests.AutoMockRowTests' returned 3 values for the [ValueFrom] parameter 'value', but 2 when the test cases were created.");
	}

	[Test]
	[Arguments(0)]
	[Arguments(-1)]
	public async Task GetValueFrom_WithCollectionOfAWiderDeclaredTypeThatTheParameterTakes_ShouldReturnTheCollection(
		int count)
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromDeclaredWiderCollection))[0], 0, count)!;

		await That((int[])valueFrom()!).IsEqualTo([1, 2,]);
	}

	[Test]
	public async Task GetValueFrom_WhenTheCollectionCouldNotBeCountedAndHasOneElement_ShouldReturnIt()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromSingleElementCollection))[0], 0, -1)!;

		await That(valueFrom()).IsEqualTo(42);
	}

	[Test]
	public async Task GetValueFrom_WhenTheCollectionWasCountedButASingleValueIsReturned_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromProviderCollectionThatTheParameterTakes))[0], 0, 2)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The value provider 'Mockolate.Frameworks.TestHelpers.Domain.OneOfAttribute' returned a 'System.Object[]' for the parameter 'value', but a collection of 2 values when the test cases were created.");
	}

	[Test]
	public async Task GetValueFrom_WithNullableParameterOfTheElementType_ShouldReturnTheElement()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromNullableElements))[0], 1, 3)!;

		await That(valueFrom()).IsEqualTo(8);
	}

	[Test]
	public async Task GetValueFrom_WithNullElementForAValueType_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromCollectionWithNull))[0], 1, 2)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The element at index 1 of the member 'WithNull' of 'Mockolate.TUnit.Tests.AutoMockRowTests' is null, which is not assignable to the [ValueFrom] parameter 'value' of type 'System.Int32'.");
	}

	[Test]
	public async Task GetValueFrom_WithElementOfAnotherType_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromMixedCollection))[0], 1, 2)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The element at index 1 of the member 'Mixed' of 'Mockolate.TUnit.Tests.AutoMockRowTests' is a 'System.String', which is not assignable to the [ValueFrom] parameter 'value' of type 'System.Int32'.");
	}

	[Test]
	public async Task GetValueFrom_WithEmptyCollection_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromEmptyCollection))[0], 0, -1)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The member 'NoNumbers' of 'Mockolate.TUnit.Tests.AutoMockRowTests' returned no values for the [ValueFrom] parameter 'value'.");
	}

	[Test]
	public async Task GetValueFrom_WhenTheCollectionCouldNotBeCountedAndHasSeveralElements_ShouldThrow()
	{
		Func<object?> valueFrom = AutoMockRow.GetValueFrom(GetParameters(nameof(FromValuesAndCollection))[1], 0, -1)!;

		void Act()
			=> valueFrom();

		await That(Act).Throws<MockException>()
			.WithMessage("The member 'Numbers' of 'Mockolate.TUnit.Tests.AutoMockRowTests' returned 3 values for the [ValueFrom] parameter 'value', but none when the test cases were created.");
	}

	[Test]
	public async Task GetCases_ShouldReturnTheElementsOfEachCollection()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromValuesAndCollection)), 0, out _, out object?[]?[] elements);

		await That(elements[0]).IsEqualTo(new object?[] { 1, 3, });
		await That(elements[1]).IsEqualTo(new object?[] { 7, 8, 9, });
		await That(elements[2]).IsNull().Because("the parameter is created and has no collection");
	}

	[Test]
	public async Task GetCases_WithElementsThatAreNotSimpleValues_ShouldHideThemFromTheNames()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromComparables)), 0, out _, out object?[]?[] elements);
		string?[]?[] values = AutoMockRow.FormatValues(elements, FormatValue);

		await That(values[0]).IsEqualTo(["1", null,])
			.Because("formatting a class could run user code before the test starts");
	}

	[Test]
	public async Task GetCases_WithoutSimpleElements_ShouldNotReadTheCollectionAgain()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromVersionsWithThrowingSecondRead)), 0, out int[] counts, out object?[]?[] elements);

		await That(counts).IsEqualTo([2,]);
		await That(elements[0]).HasCount(2).Because("a second read would have thrown and discarded the elements");
	}

	[Test]
	public async Task GetCases_WhenTheSecondReadReturnsOtherValues_ShouldNotShowTheChangedElements()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromSecondReadChanged)), 0, out int[] counts, out object?[]?[] elements);
		string?[]?[] values = AutoMockRow.FormatValues(elements, FormatValue);

		await That(counts).IsEqualTo([3,]);
		await That(values[0]).IsEqualTo(["1", null, "3",])
			.Because("the name of the test case would differ between discovery and execution");
	}

	[Test]
	[Arguments(nameof(FromSecondReadThrowing))]
	[Arguments(nameof(FromSecondReadNull))]
	[Arguments(nameof(FromSecondReadShorter))]
	public async Task GetCases_WhenTheSecondReadDoesNotReturnAsManyElements_ShouldReturnNoElements(string methodName)
	{
		AutoMockRow.GetCases(GetParameters(methodName), 0, out int[] counts, out object?[]?[] elements);

		await That(counts).IsEqualTo([2,]).Because("the test cases are counted from the first read");
		await That(elements[0]).IsNull().Because("no element can be shown as stable");
	}
#if NET8_0_OR_GREATER

	[Test]
	public async Task GetCases_WithCountValuesThatDelegatesToTheDefault_ShouldReturnTheCountedElements()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromDelegatingCount)), 0, out int[] counts, out object?[]?[] elements);

		await That(counts).IsEqualTo([2,]);
		await That(elements[0]).IsEqualTo(new object?[] { 4, 6, });
	}

	[Test]
	public async Task GetCases_WithCountValuesThatCountsOtherThanTheElements_ShouldReturnNoElements()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromMiscounting)), 0, out int[] counts, out object?[]?[] elements);

		await That(counts).IsEqualTo([3,]);
		await That(elements[0]).IsNull().Because("a test case without an element would get the value of another index");
	}

	[Test]
	public async Task GetCases_WithCountValuesThatDoesNotProvideTheValues_ShouldReturnNoElements()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromCountingProvider)), 0, out int[] counts, out object?[]?[] elements);

		await That(counts).IsEqualTo([3,]);
		await That(elements[0]).IsNull();
	}
#endif

	[Test]
	public async Task FormatValues_WhenElementsShareAFormattedValue_ShouldShowNeitherOfThem()
	{
		string?[]?[] values = AutoMockRow.FormatValues([[1, "1", 2,],], FormatValue);

		await That(values[0]).IsEqualTo([null, null, "2",])
			.Because("the names of the test cases must be unique");
	}

	[Test]
	public async Task FormatValues_WithoutElementsOfAParameter_ShouldReturnNoValuesForIt()
	{
		string?[]?[] values = AutoMockRow.FormatValues([null, [7,],], FormatValue);

		await That(values[0]).IsNull();
		await That(values[1]).IsEqualTo(["7",]);
	}

	[Test]
	public async Task FormatValues_WithAnUnstableElement_ShouldNotFormatIt()
	{
		AutoMockRow.GetCases(GetParameters(nameof(FromSecondReadChanged)), 0, out _, out object?[]?[] elements);
		List<object?> formatted = [];

		AutoMockRow.FormatValues(elements, value =>
		{
			formatted.Add(value);
			return FormatValue(value);
		});

		await That(formatted).IsEqualTo([1, 3,]);
	}

	[Test]
	public async Task GetDisplayName_WithArgumentsDisplayName_ShouldShowItInPlaceOfTheArguments()
	{
		string name = AutoMockRow.GetDisplayName("Test", "custom", [3,], GetParameters(nameof(FromValuesAndCollection)),
			[0, 1, 0,], [0, 3, 0,], [null, ["7", "8", "9",], null,], value => $"<{value}>");

		await That(name).IsEqualTo("Test(custom, value: 8)");
	}

	[Test]
	public async Task GetDisplayName_WithValues_ShouldShowTheValueOfTheElement()
	{
		string name = AutoMockRow.GetDisplayName("Test", null, [3,], GetParameters(nameof(FromValuesAndCollection)),
			[0, 1, 0,], [0, 3, 0,], [null, ["7", "8", "9",], null,], value => $"<{value}>");

		await That(name).IsEqualTo("Test(<3>, value: 8)");
	}

	[Test]
	public async Task GetDisplayName_WithoutValueOfTheElement_ShouldShowItsIndex()
	{
		string name = AutoMockRow.GetDisplayName("Test", null, [3,], GetParameters(nameof(FromValuesAndCollection)),
			[0, 1, 0,], [0, 3, 0,], [null, ["7", null, "9",], null,], value => $"<{value}>");

		await That(name).IsEqualTo("Test(<3>, value: Numbers[1])");
	}

	[Test]
	public async Task GetDisplayName_WithoutValuesOfAValueProvider_ShouldShowTheIndexAfterTheNameOfTheAttribute()
	{
		string name = AutoMockRow.GetDisplayName("Test", null, [], GetParameters(nameof(FromProviderCollection)),
			[2,], [3,]);

		await That(name).IsEqualTo("Test(value: OneOf[2])");
	}

	private static string FormatValue(object? value)
		=> value?.ToString() ?? "null";

	private static string[] Format(int[][] cases)
		=> Array.ConvertAll(cases, positions => string.Join(",", positions));

	private static AutoMockRow CreateRow(string methodName, params object?[] arguments)
		=> new(typeof(AutoMockRowTests).Assembly, GetTypes(methodName), GetNames(methodName), _ => false, _ => false, _ => null,
			_ => null, arguments, null);

	private static ParameterInfo[] GetParameters(string methodName)
		=> typeof(AutoMockRowTests).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static)!.GetParameters();

	private static Type[] GetTypes(string methodName)
		=> Array.ConvertAll(GetParameters(methodName), parameter => parameter.ParameterType);

	private static string[] GetNames(string methodName)
		=> Array.ConvertAll(GetParameters(methodName), parameter => parameter.Name!);

	private static void Ambiguous(TransferService sut, IAccount first, IAccount second)
	{
	}

	private static void DifferentCase(TransferService sut, IAccount Source, IAccount TARGET)
	{
	}

	private static void Uncreatable(IUncreatableService service)
	{
	}

	private static void AsDefaultUncreatable(UncreatableService fake, IUncreatableService service)
	{
	}

	private static void AsDefaultCount(int count, IChocolateStock stock)
	{
	}

	private static void AsDefaultTax(decimal tax, ITaxCalculator calculator)
	{
	}

	private static void StockIndicatorAndStock(StockIndicator sut, IChocolateStock stock)
	{
	}

	private static void OrderServiceAndMocks(OrderService sut, IOrderRepository repository,
		IShippingClient shippingClient)
	{
	}

	private static void DeferredStock(Func<IChocolateStock> createStock)
	{
	}

	private static void AsDefaultStoreAndRepository(InMemoryOrderStore store, IOrderRepository repository,
		IWarehouse warehouse)
	{
	}

	private static void AsDefaultRepository(IOrderRepository repository, IWarehouse warehouse)
	{
	}

	/// <summary>
	///     Handles only <see cref="IShippingClient" /> and returns <see langword="null" /> for the other types, like a
	///     generator backed by a library like AutoFixture should.
	/// </summary>
	private sealed class ShippingClientGenerator(IShippingClient shippingClient) : IDefaultValueGenerator
	{
		public object? GenerateValue(Type type, params object?[] parameters)
			=> type == typeof(IShippingClient) ? shippingClient : null;
	}

	private static void FromProperty([ValueFrom(nameof(NewService))] IUncreatableService service)
	{
	}

	private static void FromProvider([ParameterName] string fileName)
	{
	}

	private static void FromProviderOfOtherType([Number] string text)
	{
	}

	private static void FromNullProvider([Null] int count)
	{
	}

	private static void FromNullProviderForNullable([Null] int? count)
	{
	}

	private static void FromNullProviderForReference([Null] string? text)
	{
	}

	private static void FromTwoProviders([ParameterName] [Number] object value)
	{
	}

	private static void FromProviderAndValueFrom([ParameterName] [ValueFrom(nameof(Text))] object value)
	{
	}

	private static void FromMethod([ValueFrom(nameof(GetNumber))] int value)
	{
	}

	private static void FromMissingMember([ValueFrom("Missing")] int value)
	{
	}

	private static void FromInstanceProperty([ValueFrom(nameof(InstanceValue))] int value)
	{
	}

	private static void FromThrowingMember([ValueFrom(nameof(Throwing))] int value)
	{
	}

	private static void FromOtherType([ValueFrom(nameof(Text))] int value)
	{
	}

	private static void FromNull([ValueFrom(nameof(NullService))] IUncreatableService? service)
	{
	}

	private static void FromStaticReadonlyField([ValueFrom(nameof(ReadonlyNumber))] int value)
	{
	}

	private static void FromStaticReadonlyDecimalField([ValueFrom(nameof(ReadonlyPrice))] decimal value)
	{
	}

	private static void FromInstanceField([ValueFrom(nameof(_instanceNumber))] int value)
	{
	}

	private static void FromConstant([ValueFrom(nameof(Seven))] int value)
	{
	}

	private static void FromDecimalConstant([ValueFrom(nameof(Price))] decimal value)
	{
	}

	private static void FromEnumConstant([ValueFrom(nameof(Comparison))] StringComparison value)
	{
	}

	private static void FromNullConstant([ValueFrom(nameof(NoText))] string? value)
	{
	}

	private static void FromValuesAndCollection([ValueFrom(nameof(Percentages))] int percentage,
		[ValueFrom(nameof(Numbers))] int value, IChocolateStock stock)
	{
	}

	private static void FromCollectionWithNull([ValueFrom(nameof(WithNull))] int value)
	{
	}

	private static void FromDeclaredWiderCollection([ValueFrom(nameof(DeclaredWider))] int[] value)
	{
	}

	private static void FromGenericParameter<T>([ValueFrom(nameof(Numbers))] T value)
	{
	}

	private static void FromNullableElements([ValueFrom(nameof(Numbers))] int? value)
	{
	}

	private static void FromProviderCollection([OneOf(1, 3, 5)] int value)
	{
	}

	private static void FromParameterNameLetters([ParameterNameLetters] char abc)
	{
	}

	private static void FromProviderCollectionThatTheParameterTakes([OneOf(1, 3)] object value)
	{
	}

	private static void FromProviderCollectionOfOtherType([OneOf(1, "text")] int value)
	{
	}

	private static void FromThrowingProvider([Throwing] int value)
	{
	}

	private static void FromDeclaredSingleProvider([DeclaredSingle] int value)
	{
	}

	private static void FromSingleElementCollection([ValueFrom(nameof(SingleNumber))] int value)
	{
	}

	private static void FromDeclaredCollectionProvider([DeclaredNumbers] int value)
	{
	}

	private static void FromDeclaredOpenGenericProvider([DeclaredLists] List<int> value)
	{
	}

	private static void FromDeclaredOpenGenericProviderForObject([DeclaredLists] object value)
	{
	}

	private static void FromGenericProviderParameter<T>([Throwing] T value)
	{
	}

	private static void FromNullCollection([ValueFrom(nameof(NullNumbers))] int? value)
	{
	}

	private static void FromComparables([ValueFrom(nameof(Comparables))] IComparable value)
	{
	}

	private static void FromSecondReadChanged([SecondRead(new[] { 1, 2, 3, }, new[] { 1, 5, 3, })] int value)
	{
	}

	private static void FromSecondReadNull([SecondRead(new[] { 1, 2, }, null)] int value)
	{
	}

	private static void FromSecondReadShorter([SecondRead(new[] { 1, 2, }, new[] { 1, })] int value)
	{
	}

	private static void FromSecondReadThrowing([ThrowingSecondRead] int value)
	{
	}

	private static void FromVersionsWithThrowingSecondRead([ThrowingSecondReadOfVersions] Version value)
	{
	}

	private static IComparable[] Comparables => [1, new Version(2, 0),];

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class ThrowingSecondReadOfVersionsAttribute : Attribute, IParameterValueProvider
	{
		private int _reads;

		public object? ProvideValue(ParameterValueContext context)
			=> ++_reads == 1 ? new[] { new Version(1, 0), new Version(2, 0), } : throw new InvalidOperationException("second read failed");
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class SecondReadAttribute(int[] first, int[]? second) : Attribute, IParameterValueProvider
	{
		private int _reads;

		public object? ProvideValue(ParameterValueContext context) => ++_reads == 1 ? first : second;
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class ThrowingSecondReadAttribute : Attribute, IParameterValueProvider
	{
		private int _reads;

		public object? ProvideValue(ParameterValueContext context)
			=> ++_reads == 1 ? new[] { 1, 2, } : throw new InvalidOperationException("second read failed");
	}

	private static int[]? NullNumbers => null;

	private static int[] SingleNumber => [42,];

	private static IEnumerable<int> DeclaredWider => new[] { 1, 2, };
#if NET8_0_OR_GREATER

	private static void FromCountingProvider([Counting(3)] int value)
	{
	}

	private static void FromProviderCountingNone([Counting(0)] int value)
	{
	}

	private static void FromProviderCountingSingle([Counting(null)] int value)
	{
	}

	private static void FromTypedSingleProvider([TypedSingle] int value)
	{
	}

	private static void FromTypedObjectProvider([TypedObject] int value)
	{
	}

	private static void FromTypedCollectionProvider([TypedCollection] int value)
	{
	}

	private static void FromProviderCountingNegative([Counting(-2)] int value)
	{
	}

	private static void FromProviderWithThrowingCount([ThrowingCount] int value)
	{
	}

	private static void FromTypedProviderWithOwnCount([TypedCounting] int value)
	{
	}

	private static void FromTypedNullProvider([TypedNull] int value)
	{
	}

	private static void FromTypedNullableStructCollectionProvider([TypedNullableStructCollection] int value)
	{
	}

	private static void FromTypedProviderWithDeclaredElementType([DeclaredElementType] int value)
	{
	}

	private static void FromTypedObjectProviderNarrowedToInt([NarrowedToInt] int value)
	{
	}

	private static void FromSingleValueCountedAsOne([SingleValueCountedAsOne] int value)
	{
	}

	private static void FromTypedEnumerableProviderWithOpenGenericDeclaration([NumbersAsLists] int value)
	{
	}

	private static void FromDelegatingCount([DelegatingCount(0)] int value)
	{
	}

	private static void FromMiscounting([DelegatingCount(1)] int value)
	{
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DelegatingCountAttribute(int extra) : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => new[] { 4, 6, };

		public int? CountValues(ParameterValueContext context)
			=> Mockolate.Internals.ParameterValueCounter.CountValues(this, context) + extra;
	}

	/// <summary>
	///     Declares <c>List&lt;&gt;</c>, which would lose the <see langword="int" /> of <c>IEnumerable&lt;int&gt;</c>, so
	///     Mockolate ignores it and counts the elements.
	/// </summary>
	[ProvidesValuesFor(typeof(List<>))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class NumbersAsListsAttribute : Attribute, IParameterValueProvider<IEnumerable<int>>
	{
		public IEnumerable<int> ProvideValue(ParameterValueContext context) => new List<int> { 1, 2, };
	}

	/// <summary>
	///     Declares the element type, which does not narrow <c>int[]</c>, so Mockolate ignores it and counts the elements.
	/// </summary>
	[ProvidesValuesFor(typeof(int))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DeclaredElementTypeAttribute : Attribute, IParameterValueProvider<int[]>
	{
		public int[] ProvideValue(ParameterValueContext context) => [10, 20,];
	}

	/// <summary>
	///     Narrows <see langword="object" /> to <see langword="int" />, so Mockolate does not call it to count.
	/// </summary>
	[ProvidesValuesFor(typeof(int))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class NarrowedToIntAttribute : Attribute, IParameterValueProvider<object>
	{
		public object ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class SingleValueCountedAsOneAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => 7;

		public int? CountValues(ParameterValueContext context) => 1;
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class ThrowingCountAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => 1;

		public int? CountValues(ParameterValueContext context) => throw new InvalidOperationException("count failed");
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedCountingAttribute : Attribute, IParameterValueProvider<int[]>
	{
		public int[] ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");

		public int? CountValues(ParameterValueContext context) => 5;
	}

	/// <summary>
	///     Returns <see langword="null" />, e.g. before a one-time setup, so the values cannot be counted yet.
	/// </summary>
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedNullAttribute : Attribute, IParameterValueProvider<int[]?>
	{
		public int[]? ProvideValue(ParameterValueContext context) => null;
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedNullableStructCollectionAttribute : Attribute, IParameterValueProvider<System.Collections.Immutable.ImmutableArray<int>?>
	{
		public System.Collections.Immutable.ImmutableArray<int>? ProvideValue(ParameterValueContext context)
			=> System.Collections.Immutable.ImmutableArray.Create(1, 2);
	}

	/// <summary>
	///     Counts without creating the values; <see cref="ProvideValue" /> returns two values.
	/// </summary>
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class CountingAttribute(object? count) : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => new[] { 1, 2, };

		public int? CountValues(ParameterValueContext context) => (int?)count;
	}

	/// <summary>
	///     Provides an <see langword="int" />, which cannot be a collection, so Mockolate does not call it to count.
	/// </summary>
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedSingleAttribute : Attribute, IParameterValueProvider<int>
	{
		public int ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}

	/// <summary>
	///     Provides an <see langword="object" />, which may be a collection, so Mockolate calls it to count.
	/// </summary>
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedObjectAttribute : Attribute, IParameterValueProvider<object>
	{
		public object ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("called to count");
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedCollectionAttribute : Attribute, IParameterValueProvider<int[]>
	{
		public int[] ProvideValue(ParameterValueContext context) => [1, 2,];
	}

	/// <summary>
	///     Provides a collection of its own type, which the parameter takes, so Mockolate does not call it to count.
	/// </summary>
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class TypedBoxAttribute : Attribute, IParameterValueProvider<GiftBox>
	{
		public GiftBox ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}
#endif

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class BoxAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => new GiftBox(new ChocolateBox(), new ChocolateBox());
	}

	/// <summary>
	///     Declares that it provides a collection of its own type, which the parameter takes, so Mockolate does not call it
	///     to count the test cases.
	/// </summary>
	[ProvidesValuesFor(typeof(GiftBox))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DeclaredBoxAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class ThrowingAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("provider failed");
	}

	/// <summary>
	///     Declares that it provides one <see langword="int" />, so Mockolate does not call it to count the test cases.
	/// </summary>
	[ProvidesValuesFor(typeof(int))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DeclaredSingleAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}

	[ProvidesValuesFor(typeof(int[]))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DeclaredNumbersAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => new[] { 1, 2, };
	}

	/// <summary>
	///     Declares that it provides lists, which a <c>List&lt;int&gt;</c> parameter takes, so Mockolate does not call it to
	///     count the test cases.
	/// </summary>
	[ProvidesValuesFor(typeof(List<>))]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class DeclaredListsAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => throw new InvalidOperationException("must not be called");
	}

	private static void FromWholeCollection([ValueFrom(nameof(Numbers))] int[] value)
	{
	}

	private static void FromCollectionOfItsOwnType([ValueFrom(nameof(Boxes))] ChocolateBox box)
	{
	}

	private static void FromDerivedCollectionOfItsOwnType([ValueFrom(nameof(GiftBoxes))] ChocolateBox box)
	{
	}

	private static void FromCollectionOfItsBaseType([ValueFrom(nameof(Pralines))] Praline praline)
	{
	}

	private static void FromCollectionOfItsOwnTypeForObject([ValueFrom(nameof(Boxes))] object box)
	{
	}

	private static void FromCollectionOfItsOwnTypeDeclaredAsEnumerable([ValueFrom(nameof(EnumerableBoxes))] ChocolateBox box)
	{
	}

	private static void FromProviderOfACollectionOfItsOwnType([Box] ChocolateBox box)
	{
	}

	private static void FromDeclaredProviderOfACollectionOfItsOwnType([DeclaredBox] ChocolateBox box)
	{
	}

#if NET8_0_OR_GREATER
	private static void FromTypedProviderOfACollectionOfItsOwnType([TypedBox] ChocolateBox box)
	{
	}
#endif

	private static void FromNewServices([ValueFrom(nameof(NewServices))] IUncreatableService service)
	{
	}

	private static void FromMixedCollection([ValueFrom(nameof(Mixed))] int value)
	{
	}

	private static void FromEmptyCollection([ValueFrom(nameof(NoNumbers))] int value)
	{
	}

	private static void FromThrowingCollection([ValueFrom(nameof(ThrowingNumbers))] int value)
	{
	}

	private static int[] Percentages => [1, 3,];

	private static int[] Numbers => [7, 8, 9,];

	private static ChocolateBox Boxes => new(new ChocolateBox(), new ChocolateBox());

	private static GiftBox GiftBoxes => new(new ChocolateBox(), new ChocolateBox());

	private static PralineBox Pralines => new(new Praline(), null);

	private static IEnumerable<ChocolateBox> EnumerableBoxes => GiftBoxes;

	private static object?[] WithNull => [1, null,];

	private static int[] NoNumbers => [];

	private static int[] ThrowingNumbers => throw new InvalidOperationException("member failed");

	private static object[] Mixed => [1, "text",];

	private static IUncreatableService[] NewServices => [new UncreatableService(), new UncreatableService(),];

#pragma warning disable CS0414 // The field is assigned but its value is never used
	private static readonly int ReadonlyNumber = 1;

	private static readonly decimal ReadonlyPrice = 1.5m;

	private readonly int _instanceNumber = 1;
#pragma warning restore CS0414

	private const int Seven = 7;

	private const decimal Price = 1.5m;

	private const StringComparison Comparison = StringComparison.Ordinal;

	private const string? NoText = null;

	private static IUncreatableService NewService => new UncreatableService();

	private static IUncreatableService? NullService => null;

	private static int GetNumber() => 42;

	private static object Text => "text";

	private static int Throwing => throw new InvalidOperationException("member failed");

#pragma warning disable CA1822 // Mark members as static
	private int InstanceValue => 1;
#pragma warning restore CA1822

	public interface IUncreatableService;

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class ParameterNameAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => context.Parameter.Name;
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class ParameterNameLettersAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => context.Parameter.Name!.ToCharArray();
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class NumberAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => 42;
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class NullAttribute : Attribute, IParameterValueProvider
	{
		public object? ProvideValue(ParameterValueContext context) => null;
	}

	private sealed class UncreatableService : IUncreatableService;

	public class BaseTestClass
	{
		protected static string BaseValue => "base";

		protected static object Hidden => "base";

		protected static string Generic() => "base";

		private static string PrivateBaseValue => "base";

		protected static string Shadowed => "base";

		protected const string BaseConstant = "base constant";

		private const string PrivateBaseConstant = "base";

		protected const string HiddenConstant = "base";

		protected static string FieldHiddenValue => "base";

		protected static string EventHiddenValue => "base";
	}

	public sealed class DerivedTestClass : BaseTestClass
	{
		private static new string Hidden => "derived";

#pragma warning disable CA1822 // Mark members as static
		private new string Shadowed => "derived";
#pragma warning restore CA1822

		public static void FromShadowed([ValueFrom(nameof(Shadowed))] string value)
		{
		}

		public static void FromBase([ValueFrom(nameof(BaseValue))] string value)
		{
		}

		public static void FromHiding([ValueFrom(nameof(Hidden))] string value)
		{
		}

		public static void FromGeneric([ValueFrom(nameof(Generic))] string value)
		{
		}

		public static void FromPrivateBase([ValueFrom("PrivateBaseValue")] string value)
		{
		}

		public static void FromBaseConstant([ValueFrom(nameof(BaseConstant))] string value)
		{
		}

		public static void FromPrivateBaseConstant([ValueFrom("PrivateBaseConstant")] string value)
		{
		}

		public static void FromHiddenConstant([ValueFrom(nameof(HiddenConstant))] string value)
		{
		}

		public static void FromFieldHiddenValue([ValueFrom(nameof(FieldHiddenValue))] string value)
		{
		}

		public static void FromEventHiddenValue([ValueFrom(nameof(EventHiddenValue))] string value)
		{
		}

#pragma warning disable CS0414 // The field is assigned but its value is never used
		private static new readonly string HiddenConstant = "derived";

		private static new readonly string FieldHiddenValue = "derived";
#pragma warning restore CS0414

#pragma warning disable CS0067 // The event is never used
		private static new event Action? EventHiddenValue;
#pragma warning restore CS0067

		private static string Generic<T>() => typeof(T).Name;
	}

	public sealed class GenericTestClass<T>
	{
		public static void FromMember([ValueFrom(nameof(Value))] string value)
		{
		}

		private static string Value => typeof(T).Name;
	}
}

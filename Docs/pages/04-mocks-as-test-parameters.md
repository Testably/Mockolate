---
description: Declare the class under test and its mocks as parameters of your test method, and let the AutoMockArguments attribute create them for each test case.
---

# Mocks as test parameters

Instead of creating the class under test and its mocks at the start of every test, declare them as parameters of the test method and add `[AutoMockArguments]`. Mockolate creates the parameters, and the class under test receives the same mocks that your test receives, so you can set them up and verify them directly:

```csharp
public class VendingMachine(IChocolateDispenser dispenser)
{
    public string Buy(string type, int amount)
        => dispenser.Dispense(type, amount) ? "Enjoy!" : "Sold out";
}

public class VendingMachineTests
{
    [Test]
    [AutoMockArguments]
    public async Task Buy_WhenChocolateIsAvailable_ShouldDispenseIt(VendingMachine sut, IChocolateDispenser dispenser)
    {
        dispenser.Mock.Setup.Dispense("Dark", It.IsAny<int>()).Returns(true);

        string result = sut.Buy("Dark", 4);

        await That(result).IsEqualTo("Enjoy!");
        await That(dispenser.Mock.Verify.Dispense("Dark", 4)).Once();
    }
}
```

The attribute replaces the arrange code of [creating the class under test with mocks](03-create-mocks.md#create-the-class-under-test-with-mocks). Every test case gets new instances, which Mockolate creates before the test runs.

## Set up your test framework

Mockolate generates the attribute for the test framework that your project references, so there is no other package to install. Import the namespace of your framework and use the attribute like the framework's own data attribute:

| Test framework                                                                     | Versions        | Namespace                       | Put it              | Works like       |
|------------------------------------------------------------------------------------|-----------------|---------------------------------|---------------------|------------------|
| [TUnit](https://tunit.dev/)                                                        | 1.0.27 or later | `Mockolate.Integrations.TUnit`  | on a `[Test]`       | `[Arguments]`    |
| [xUnit](https://xunit.net/)                                                        | v2 and v3       | `Mockolate.Integrations.Xunit`  | on a `[Theory]`     | `[InlineData]`   |
| [NUnit](https://nunit.org/)                                                        | 3.7 or later    | `Mockolate.Integrations.NUnit`  | instead of `[Test]` | `[TestCase]`     |
| [MSTest](https://learn.microsoft.com/dotnet/core/testing/unit-testing-mstest-intro) | 3.7 or later    | `Mockolate.Integrations.MSTest` | on a `[TestMethod]` | `[DataRow]`      |

The examples on this page use TUnit. With NUnit, the attribute takes the place of `[Test]`:

```csharp
using Mockolate.Integrations.NUnit;

public class VendingMachineTests
{
    [AutoMockArguments]
    public async Task Buy_WhenChocolateIsAvailable_ShouldDispenseIt(VendingMachine sut, IChocolateDispenser dispenser)
    {
        dispenser.Mock.Setup.Dispense("Dark", It.IsAny<int>()).Returns(true);

        await That(sut.Buy("Dark", 4)).IsEqualTo("Enjoy!");
    }
}
```

:::warning[MSTest 4]

Add `[assembly: TestDataSourceOptions(TestDataSourceUnfoldingStrategy.Fold)]` to the test project, or set `[TestMethod(UnfoldingStrategy = TestDataSourceUnfoldingStrategy.Fold)]` on a test method. Then MSTest creates the arguments when the test runs, and `[Retry]` gets new mocks for every attempt. Otherwise, depending on the version of MSTest and the test runner, MSTest may create them already when it discovers the tests, run the test with a copy of values that are not mocks, or reuse the mocks of a failed attempt. MSTest 3 always creates the arguments when the test runs.

:::

The [framework notes](#framework-notes) list the other differences between the frameworks.

## What each parameter gets

- An interface, delegate or abstract class gets a **mock**, unless the [behavior](#choose-the-mock-behavior) has a [default value](#use-a-registered-default-value) for its type.
- A class gets a **mock that calls the real class**. It behaves like the real class, and you can still set up its virtual members, e.g. `sut.Mock.Setup.GetPrice().Returns(1m)` for a virtual `GetPrice` method.
- A sealed class or a record gets a **real instance**.
- Any other type, such as `string` or `int`, gets a [default value](03-create-mocks.md#default-values).

Each parameter is created once per test case. The [Mockolate0010](10-analyzers.md#mockolate0010) analyzer reports a parameter that Mockolate cannot create, such as `IChocolateRepository<TFlavor>` in a generic test class.

### Use a registered default value

As for the [dependencies of a class under test](03-create-mocks.md#create-the-class-under-test-with-mocks), a value from the default values of the [behavior](#choose-the-mock-behavior) takes precedence over the mock of an interface, delegate or abstract class: a factory registered with `WithDefaultValueFor` or a value of the default value generator. A factory that returns `null` counts as no value, so the parameter gets a mock. For example, with the `FakeChocolateDispenser` from [Use a fake for an interface](#use-a-fake-for-an-interface):

```csharp
internal static class MockolateConfiguration
{
    [ModuleInitializer]
    internal static void Configure()
        => AutoMockArgumentsAttribute.DefaultBehavior = () => MockBehavior.Default
            .WithDefaultValueFor<IChocolateDispenser>(() => new FakeChocolateDispenser());
}

[Test]
[AutoMockArguments]
public async Task Buy_ShouldUseTheRegisteredFake(VendingMachine sut, IChocolateDispenser dispenser)
{
    sut.Buy("Dark", 4);

    await That(((FakeChocolateDispenser)dispenser).Dispensed).IsEqualTo(["Dark"]);
}
```

- The parameter is then not a mock, so `dispenser.Mock` throws a `MockException`. A class under test receives the same instance, as with a mock, and `sut.Mock.ConstructorArgument<IChocolateDispenser>()` returns it.
- The factory is called once for each such test parameter, and once for each constructor parameter of its type that no test parameter fills, e.g. because the test parameter is [`[NotShared]`](#keep-a-mock-out-of-the-class-under-test). Return a new instance from it to give each of them its own one.
- A [`[Deferred]`](#create-the-class-under-test-in-the-test) parameter calls the factory each time the test calls the delegate.
- A class under test that is not abstract is still created, also when the behavior has a default value for its type.

To use a fake in some tests only, declare it as a parameter and [name the interface](#use-a-fake-for-an-interface) in `[AsDefault<T>]`.

## How the class under test receives the parameters

A class receives the other parameters of the test method as its constructor arguments, in any order. A constructor parameter without a matching test parameter gets a new mock or a default value, which you can reach with `sut.Mock.ConstructorArgument<IChocolateDispenser>()`. As with [`CreateMock()`](03-create-mocks.md#create-the-class-under-test-with-mocks), a value from the default values of the [behavior](#choose-the-mock-behavior), e.g. one registered with `WithDefaultValueFor`, takes precedence over the new mock and over a class that Mockolate would create.

Test parameters match constructor parameters by exactly their type, not by a base type or an interface, and one test parameter fills every constructor parameter of its type. When the test method has several parameters of the same type, a constructor parameter gets the one with its name:

```csharp
public class ChocolateShop(IChocolateDispenser dark, IChocolateDispenser white)
{
    public bool Buy(string type, int amount)
        => (type == "White" ? white : dark).Dispense(type, amount);
}

[Test]
[AutoMockArguments]
public async Task Buy_WhiteChocolate_ShouldUseTheWhiteDispenser(ChocolateShop sut,
    IChocolateDispenser dark, IChocolateDispenser white)
{
    sut.Buy("White", 2);

    await That(white.Mock.Verify.Dispense("White", 2)).Once();
    await That(dark.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())).Never();
}
```

A test parameter of a value type or `string` is only passed to a constructor parameter with its name.

## Pass values

The attribute takes values for the first parameters of the test method. Each attribute is one test case:

```csharp
[Test]
[AutoMockArguments("Dark", 4)]
[AutoMockArguments("White", 2)]
public async Task Buy_ShouldDispenseTheRequestedChocolate(string type, int amount,
    VendingMachine sut, IChocolateDispenser dispenser)
{
    sut.Buy(type, amount);

    await That(dispenser.Mock.Verify.Dispense(type, amount)).Once();
}
```

The values are only passed to the test method. A class under test does not receive them as constructor arguments, even when the names match.

## Take a value from a member

The values of the attribute must be constants, so an object such as a configuration with `required` or `init` properties cannot be passed. Mark the parameter with `[ValueFrom]` and name a static property or method of the test class that returns it:

```csharp
public sealed class Discount
{
    public required string Type { get; init; }
    public required decimal Percentage { get; init; }
}

public interface IChocolatePrices
{
    decimal GetPrice(string type);
}

public class ChocolateCashier(Discount discount, IChocolatePrices prices)
{
    public decimal GetPrice(string type)
        => type == discount.Type ? prices.GetPrice(type) * (100 - discount.Percentage) / 100 : prices.GetPrice(type);
}

[Test]
[AutoMockArguments]
public async Task GetPrice_ShouldApplyTheDiscount(ChocolateCashier sut, IChocolatePrices prices,
    [ValueFrom(nameof(TenPercentOffDark))] Discount discount)
{
    prices.Mock.Setup.GetPrice(discount.Type).Returns(20m);

    await That(sut.GetPrice(discount.Type)).IsEqualTo(18m);
}

private static Discount TenPercentOffDark => new() { Type = "Dark", Percentage = 10m };
```

- The member is a constant, a static property or a static method without parameters of the test class or one of its base classes. Mockolate reads it once per test case, so a property or method that creates the value gives each test case its own instance. Any other field is not supported, because it would share one instance with all test cases.
- The class under test receives the value like a parameter that Mockolate creates. Combine it with [`[NotShared]`](#keep-a-mock-out-of-the-class-under-test) to keep it from the class under test, or with [`[AsDefault]`](#return-the-same-instance-from-every-mock) to let the mocks return it.
- The values of the attribute still fill the first parameters, so a `[ValueFrom]` parameter comes after them.

The [Mockolate0013](10-analyzers.md#mockolate0013) analyzer reports a member that does not exist, is not static, is a field that is not constant or has a type that is not assignable to the parameter, unless it is a collection of elements that are, as described below.

### Run a test case for each element

When the member returns a collection that the parameter cannot take, such as an array of `Discount` for a `Discount` parameter, each element is one test case. Several such parameters run every combination, and each test case gets its own mocks:

```csharp
[Test]
[AutoMockArguments]
public async Task GetPrice_ShouldApplyEachDiscount(ChocolateCashier sut, IChocolatePrices prices,
    [ValueFrom(nameof(Discounts))] Discount discount, [ValueFrom(nameof(Prices))] decimal price)
{
    prices.Mock.Setup.GetPrice(discount.Type).Returns(price);

    await That(sut.GetPrice(discount.Type)).IsEqualTo(price * (100 - discount.Percentage) / 100);
}

private static Discount[] Discounts =>
[
    new() { Type = "Dark", Percentage = 10m },
    new() { Type = "Milk", Percentage = 25m },
];

private static decimal[] Prices => [20m, 4.5m];
```

- With NUnit, MSTest and xUnit v3 3.0 or later, the name of each test case shows the value of an element when it is `null`, a string, a primitive number such as an `int` or a `double`, a `decimal`, a `char`, a `bool` or an enum, and the index of the element otherwise, e.g. `GetPrice_ShouldApplyEachDiscount(discount: Discounts[1], price: 20m)` with NUnit. To show them, Mockolate reads the collection a second time when it creates the test cases, and shows the index of an element whose value changed, e.g. a random number. A test runner can discover the tests in another process than it runs them, so values that only stay the same within a process, such as random numbers from a static field, change the names and must be avoided. An element that is shown like another element of the collection, e.g. `1` and `1L` with MSTest, is shown by its index too, so that each name is unique. TUnit and earlier versions of xUnit describe the values themselves.
- Mockolate reads the member when the test cases are created to count its elements, and again in each test case, so that a property that creates the elements gives each test case new instances. The member must return a finite collection with the same number of elements each time, or the test cases fail. A member that throws or returns `null` or no elements when the test cases are created, e.g. because a one-time setup fills it, runs one test case, which fails unless the member then returns a single value or a single element.
- MSTest and xUnit create the values of all test cases together, so an element that the parameter cannot take fails all of them; NUnit and TUnit only fail its test case.
- A parameter that can take the collection itself, such as an `int[]` or `IEnumerable<int>` parameter for an `int[]` member, gets the whole collection in one test case.
- A parameter that could take both the collection and its elements, such as an `object` parameter or a parameter of a type parameter of a generic test method for an `int[]` member, is reported by [Mockolate0016](10-analyzers.md#mockolate0016). Declare it as the collection type or as the element type.
- A collection that is declared as a collection of its own type or of one of its base types or interfaces is itself one value of its element type, so a parameter that can take it always gets the whole collection in one test case, and Mockolate0016 does not report it. Examples are a `ChocolateBox` that implements `IEnumerable<ChocolateBox>`, a `JToken` of Newtonsoft.Json and a `JsonArray`, which is a `JsonNode` and a collection of `JsonNode`. To run a test case for each of its elements, return them in another collection, e.g. a `JsonNode[]` for a `JsonNode` parameter. The returned instance counts, not the declared type of the member: a member declared as `IEnumerable<JsonNode>` that returns a `JsonArray` still fills the parameter with the whole `JsonArray`.
- A `string` is a collection of `char`, so a `char` parameter runs a test case for each character of a `string` member. A parameter that can take the `string` itself, such as `object`, always gets the whole `string`.
- A member of an element type that is not assignable to the parameter is reported by [Mockolate0013](10-analyzers.md#mockolate0013).

## Provide a value with an attribute

To reuse how a value is made across test classes, write an attribute that implements `IParameterValueProvider` and put it on the parameter. Mockolate calls `ProvideValue` with a `ParameterValueContext`, whose `Parameter` lets the attribute use the type or name of the parameter:

```csharp
[ProvidesValuesFor(typeof(Discount))]
public sealed class DiscountedAttribute(string type, int percentage) : Attribute, IParameterValueProvider
{
    public object? ProvideValue(ParameterValueContext context) => new Discount { Type = type, Percentage = percentage };
}

[Test]
[AutoMockArguments]
public async Task GetPrice_ShouldApplyTheDiscount(ChocolateCashier sut, IChocolatePrices prices,
    [Discounted("Dark", 10)] Discount discount)
{
    prices.Mock.Setup.GetPrice(discount.Type).Returns(20m);

    await That(sut.GetPrice(discount.Type)).IsEqualTo(18m);
}
```

- Mockolate calls the attribute once per test case, and also when it creates the test cases (see [below](#provide-several-values)). The class under test receives the value like a `[ValueFrom]` value, so [`[NotShared]`](#keep-a-mock-out-of-the-class-under-test) and [`[AsDefault]`](#return-the-same-instance-from-every-mock) work the same way.
- `[ProvidesValuesFor]` declares the types of the values. It is optional, but without it the analyzer cannot check the parameter type. An attribute that serves several types lists them all, e.g. `[ProvidesValuesFor(typeof(int), typeof(long))]`, and an open generic type such as `typeof(List<>)` stands for all of its constructed types.
- A parameter has at most one value provider or `[ValueFrom]`, and the values of `[AutoMockArguments]` still fill the first parameters.
- To test the attribute on its own, call it with `new ParameterValueContext(parameter)` for the `ParameterInfo` of a test parameter.

On .NET 8 or later, implement `IParameterValueProvider<T>` instead, so that `ProvideValue` returns the type of the value. The analyzer then knows the type without `[ProvidesValuesFor]`, which can still narrow it:

```csharp
public sealed class DiscountedAttribute(string type, int percentage) : Attribute, IParameterValueProvider<Discount>
{
    public Discount ProvideValue(ParameterValueContext context) => new() { Type = type, Percentage = percentage };
}
```

The interface implements the untyped `ProvideValue` itself, so the attribute can still derive from any attribute class. With two `T`, C# cannot choose between their implementations of the untyped members, so the attribute must implement them itself, and an untyped `ProvideValue` that it inherits from a base class replaces the typed one. It does not exist for .NET Framework and .NET Standard, where an attribute implements `IParameterValueProvider`.

### Provide several values

When the attribute returns a collection that the parameter cannot take, each element is one test case, like for [`[ValueFrom]`](#run-a-test-case-for-each-element). So an attribute for inline values takes a few lines:

```csharp
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class OneOfAttribute(params object?[] values) : Attribute, IParameterValueProvider
{
    public object? ProvideValue(ParameterValueContext context) => values;
}

[Test]
[AutoMockArguments]
public async Task Buy_ShouldDispenseEachType(VendingMachine sut, IChocolateDispenser dispenser,
    [OneOf("Dark", "Milk", "White")] string type)
{
    sut.Buy(type, 1);

    await That(dispenser.Mock.Verify.Dispense(type, 1)).Once();
}
```

- Mockolate also calls the attribute when it creates the test cases, to count the elements, and with NUnit and MSTest a second time when an element is a simple value, to [name the test cases](#run-a-test-case-for-each-element) with it. It skips this call when `[ProvidesValuesFor]` declares no collection type that the parameter cannot take; an open generic type such as `typeof(List<>)` only counts as taken by `object` and by a parameter of a constructed type of it or of one of its base classes. So declare the types of an attribute that never returns a collection, e.g. one that creates a resource.
- On .NET 8 or later, Mockolate asks `CountValues` instead, which calls the attribute by default. Implement it to count without creating the values, e.g. `public int? CountValues(ParameterValueContext context) => values.Length;`; the names of NUnit and MSTest test cases then show the index of each element instead of its value. Return `null` for a single value, and `0` when the values cannot be counted yet, like a collection that is `null` before a one-time setup. An `IParameterValueProvider<T>` whose `T` cannot be such a collection, e.g. an `int` or a sealed class that is no collection, is not called to count. A provider library must target .NET 8 or later for its `CountValues` to be used.
- The attribute must return the same number of elements each time. If it throws or returns `null` or no elements when the test cases are created, it runs one test case, which fails unless the attribute then returns a single value or a single element.
- Pick a name that does not clash with an attribute of your test framework, e.g. NUnit's `[Values]`.
- The rules for [`[ValueFrom]` collections](#run-a-test-case-for-each-element) apply, e.g. for test names and for parameters that can take the collection itself.

The [Mockolate0014](10-analyzers.md#mockolate0014) analyzer reports a parameter whose type cannot hold any of the declared types or of the elements of a declared collection type, a parameter with more than one value provider, and a value provider on a `[Deferred]` parameter or on a parameter that gets a value of `[AutoMockArguments]`. [Mockolate0016](10-analyzers.md#mockolate0016) reports a parameter that could take a declared collection type both as a whole and element by element, such as an `object` parameter for `IParameterValueProvider<int[]>`.

## Keep a mock out of the class under test

Mark a parameter with `[NotShared]` to get a mock that the class under test does not receive:

```csharp
[Test]
[AutoMockArguments]
public async Task Buy_ShouldNotUseAnotherDispenser(VendingMachine sut, [NotShared] IChocolateDispenser other)
{
    sut.Buy("Dark", 4);

    await That(other.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())).Never();
}
```

## Return the same instance from every mock

Without a setup, a member of a mock that returns an interface returns its own [auto-mock](03-create-mocks.md#auto-mocking), and a member like `Task<IChocolateDispenser> GetDispenserAsync()` returns a task with one. This is not the mock that your test sets up and verifies, and with [skipped auto-mocking](03-create-mocks.md#auto-mocking) the member returns `null` instead.

Mark a parameter with `[AsDefault]` to make it the [default value](03-create-mocks.md#default-values) of its type for all mocks of the test case. Their properties, methods and indexers without a setup return it, also wrapped in a `Task<T>` or `ValueTask<T>`, and so do their `out` parameters:

```csharp
public interface IVendingMachine
{
    IChocolateDispenser Dispenser { get; }
}

[Test]
[AutoMockArguments]
public async Task Dispenser_ShouldBeTheMockOfTheTest(IVendingMachine machine, [AsDefault] IChocolateDispenser dispenser)
{
    await That(machine.Dispenser).IsSameAs(dispenser);
}
```

- A setup, a value written to a property or indexer, and [`ThrowingWhenNotSetup()`](03-create-mocks.md#customizing-mock-behavior) still take precedence.
- The parameter wins over the default values of the [behavior](#choose-the-mock-behavior) for its type. Only the parameter itself is still created from them, e.g. it receives a value registered with `WithDefaultValueFor` instead of a mock.
- Other test parameters of its type get their own instance. A parameter of a type that Mockolate cannot create, e.g. an `HttpClient` without a registered default value, then fails, so declare only the `[AsDefault]` parameter.
- It only replaces the default value of its exact type, e.g. not of an interface that `IChocolateDispenser` implements, unless you [name the interface](#use-a-fake-for-an-interface).
- Every member of the type returns the same instance, also a method that creates a new one in the real implementation or an indexer for every key. Set up such a member when it needs other instances.
- The parameter is still passed to the constructor of a class under test.
- A given value of another type is converted to the type of the parameter with the invariant culture, e.g. the string `"1.5"` to a `decimal`, so that the test and the mocks get the same value. A value that cannot be converted fails the test case.

## Use a fake for an interface

To use a hand-written fake or another test double for an interface that it implements, name the interface in `[AsDefault<T>]`:

```csharp
public sealed class FakeChocolateDispenser : IChocolateDispenser
{
    public List<string> Dispensed { get; } = [];

    public bool Dispense(string type, int amount)
    {
        Dispensed.Add(type);
        return true;
    }
}

[Test]
[AutoMockArguments]
public async Task Buy_ShouldUseTheFake(VendingMachine sut,
    [AsDefault<IChocolateDispenser>] FakeChocolateDispenser dispenser)
{
    sut.Buy("Dark", 4);

    await That(dispenser.Dispensed).IsEqualTo(["Dark"]);
}
```

The parameter is then used for its own type and for each named type: constructor parameters of these types receive it, and it is the [default value](#return-the-same-instance-from-every-mock) of these types for all mocks of the test case. Name up to four types, e.g. `[AsDefault<IChocolateDispenser, IDisposable>]`, or pass any number of types as arguments: `[AsDefault(typeof(IChocolateDispenser))]`.

:::info[.NET 7 or later]

The generic `[AsDefault<T>]` needs .NET 7 or later, because .NET Framework cannot read generic attributes. On .NET Framework, pass the types as arguments.

:::

When another test parameter has a named type, a constructor parameter of that type gets the one with its name, like with [several test parameters of a type](#how-the-class-under-test-receives-the-parameters). The [Mockolate0011](10-analyzers.md#mockolate0011) analyzer reports a parameter that is not assignable to a named type, and two `[AsDefault]` parameters for the same type.

## Create the class under test in the test

Mockolate creates the parameters before the test runs, so a constructor that reads from its dependencies only sees mocks without setups. Mark a `Func<T>` parameter with `[Deferred]` to create the class under test after your setups instead:

```csharp
public interface IChocolateStock
{
    int Count(string type);
}

public class ChocolateDisplay
{
    public ChocolateDisplay(IChocolateStock stock)
    {
        IsSoldOut = stock.Count("Dark") == 0;
    }

    public bool IsSoldOut { get; }
}

[Test]
[AutoMockArguments]
public async Task IsSoldOut_WhenDarkChocolateIsInStock_ShouldBeFalse([Deferred] Func<ChocolateDisplay> createSut,
    IChocolateStock stock)
{
    stock.Mock.Setup.Count("Dark").Returns(5);

    ChocolateDisplay sut = createSut();

    await That(sut.IsSoldOut).IsFalse();
}
```

Each call creates a new instance, exactly like a parameter of type `T`: a class under test receives the other test parameters as its constructor arguments, and the `[AsDefault]` parameters and the [behavior](#choose-the-mock-behavior) apply. An exception of the constructor reaches the test, so you can assert it with `await That(() => createSut()).Throws<InvalidOperationException>()`. `T` can be any type that a parameter can have, e.g. `[Deferred] Func<IChocolateStock>` creates a new mock on each call.

The test framework does not dispose what the delegate creates, so dispose it in the test, e.g. with `using ChocolateDisplay sut = createSut();`.

The delegate is not passed to the constructor of a class under test. Without `[Deferred]`, a `Func<T>` parameter gets a [default value](03-create-mocks.md#default-values) like other framework types. The [Mockolate0012](10-analyzers.md#mockolate0012) analyzer reports a `[Deferred]` parameter that is not a `Func<T>`, or that is also `[AsDefault]` or `[NotShared]`.

## Choose the mock behavior

Assign `AutoMockArgumentsAttribute.DefaultBehavior` to choose the [behavior](03-create-mocks.md#customizing-mock-behavior) of the mocks and the default values for all test cases of the project. Assign it in a module initializer, so that it is set before the first test case is created. For example, to fill the other types with a [default value generator](03-create-mocks.md#default-values) backed by a library like AutoFixture:

```csharp
using System.Runtime.CompilerServices;

internal static class MockolateConfiguration
{
    [ModuleInitializer]
    internal static void Configure()
        => AutoMockArgumentsAttribute.DefaultBehavior =
            () => MockBehavior.Default.WithDefaultValueGenerator(new AutoFixtureGenerator());
}
```

Here `AutoFixtureGenerator` stands for your own implementation of `IDefaultValueGenerator`. Let it return `null` for interfaces and other types that it does not handle, so that Mockolate creates mocks for them, also for the test parameters and the dependencies of a class under test. A value that it returns for an interface, delegate or abstract class [replaces the mock](#use-a-registered-default-value) of a test parameter.

## Framework notes

The attribute takes the settings of the data attribute that it replaces, with the same names and meaning, as listed for each framework below, e.g. to skip a test case or give it a name with TUnit:

```csharp
[Test]
[AutoMockArguments("Dark", 4, DisplayName = "Buy dark chocolate")]
[AutoMockArguments("Ruby", 1, Skip = "Ruby chocolate is not sold yet")]
public async Task Buy_ShouldDispenseTheRequestedChocolate(string type, int amount,
    VendingMachine sut, IChocolateDispenser dispenser)
{
    sut.Buy(type, amount);

    await That(dispenser.Mock.Verify.Dispense(type, amount)).Once();
}
```

A setting applies to all test cases of the attribute. When it [runs a test case for each element](#run-a-test-case-for-each-element), a name that you give with `TestName` (NUnit), `DisplayName` (TUnit and MSTest) or `ArgumentsDisplayName` (MSTest) ends with each element, shown like in the [name of a test case](#nunit) with NUnit and MSTest and as its index with TUnit, e.g. `Each discount(discount: Discounts[1])`, so that each test case keeps a unique name. With xUnit, the [arguments](#xunit) follow a `TestDisplayName`.

### TUnit

- `[Repeat]` and `[Retry]` give each run new mocks. The details at the end of this page list the limitations of a retry.
- Like `[Arguments]`, the attribute takes `Skip`, `DisplayName` and `Categories`. In `DisplayName`, `$type` stands for the argument of the parameter `type` and `$arg1` for the first argument.

### xUnit

- The attribute takes the settings of xUnit's data attributes in the version that the project references: with v3 e.g. `Skip`, `Explicit`, `Timeout`, `Traits`, `TestDisplayName` and, from v3 3.0, `Label`, with v2.2 or later `Skip`. A project that references both v2 and v3 gets the attribute for v3.
- A theory with mocks shows up as one test in the test explorer, with a result for each test case. xUnit v2 may already create the arguments when it discovers the tests, and then does not read a [`[ValueFrom]`](#take-a-value-from-a-member) member again for each test case.
- With xUnit v3 3.0 or later, the name of a test case is the name of the test, followed in brackets by the given values and the value or index of each [element of a collection](#run-a-test-case-for-each-element), each after the name of its parameter and formatted with the invariant culture, e.g. `Buy_ShouldDispenseEachType [type: "Dark"]`. It never shows a value that Mockolate creates, such as a mock or a class under test, nor the single value of a [`[ValueFrom]`](#take-a-value-from-a-member) member or value provider, so a test case without given values and elements is named like the test. A `TestDisplayName` on the attribute replaces the name of the test, and a `Label` replaces the given values in the brackets, e.g. `Buy_ShouldDispenseEachType [chocolate, type: "Dark"]`; an empty `Label` only hides them. Mockolate recognizes the version only through the NuGet package of xUnit, so with another kind of reference, e.g. to the assembly, the names are those of the earlier versions.
- xUnit v2 and xUnit v3 before 3.0 describe every argument in the name of a test case themselves, before the test starts, and Mockolate cannot replace that name. For an argument whose type does not override `ToString`, such as a class under test or a mock of a class, xUnit reads all public properties. A getter of the class under test therefore runs before the test, and when it calls a mock, e.g. `public int Available => stock.Count;`, the call counts as an interaction of that mock: `await That(stock.Mock.Verify.Count.Got()).Never()` and `VerifyThatAllInteractionsAreVerified()` fail. To describe a mock of a collection interface, such as `ISet<T>`, xUnit may also enumerate the mock. To avoid these calls, update to xUnit v3 3.0 or later, or call `stock.Mock.ClearAllInteractions()` at the start of the test. A sealed class under test that is no collection can also override `ToString`, which xUnit then uses instead.
- xUnit disposes the arguments after the test, so a mock of a disposable interface gets a call to `Dispose`, which counts as an interaction of the mock. On a strict mock, set up `Dispose`, or xUnit reports a cleanup error.

### NUnit

- Mockolate creates the arguments after the `[SetUp]` methods, and `[Repeat]` and `[Retry]` give each run new mocks. With NUnit 4, a last `CancellationToken` parameter gets the token of `[CancelAfter]`.
- Like `[TestCase]`, the attribute takes `TestName`, `Category`, `Description`, `Author`, `TestOf`, `Ignore` or `IgnoreReason`, `Until`, `Explicit`, `Reason` and `ExpectedResult`. `TestName` can contain NUnit's patterns, such as `{m}` for the name of the method and `{a}` for the given values. Unlike with `[TestCase]`, the value of `ExpectedResult` is not converted to the return type of the method before NUnit compares it, e.g. from a `string` to a `DateTime`.
- Like `[TestCase]` does, NUnit converts the given values to the types of their parameters, e.g. the string `"1.5"` to a `decimal` with the invariant culture. A value that it cannot convert makes the test case not runnable. An [`[AsDefault]`](#return-the-same-instance-from-every-mock) parameter also gets the converted value.
- `IncludePlatform`, `ExcludePlatform` and `TypeArgs` of `[TestCase]` are not supported. Put `[Platform]` on the test method instead.
- The name of a test case shows the given values and the value or index of each [element of a collection](#run-a-test-case-for-each-element), each formatted like an argument of `[TestCase]`, e.g. `Buy_ShouldDispenseEachType(type: "Dark")`. It never shows a value that Mockolate creates, such as a mock.
- A generic test method works when the given values determine its type arguments.
- [`[ValueFrom]`](#take-a-value-from-a-member) is not NUnit's `[ValueSource]`, but it also [runs a test case for each element](#run-a-test-case-for-each-element) of a collection that the parameter cannot take.
- With NUnit 4.5 or later, the `BeforeTestHook` and `AfterTestHook` of an execution hook on the test fixture or the assembly do not run for these tests. Put the hook attribute on the test method instead, but not between two hook attributes: place `[AutoMockArguments]` before or after all of them.

### MSTest

- With MSTest 4, set the unfolding strategy described in [Set up your test framework](#set-up-your-test-framework).
- Like `[DataRow]`, the attribute takes `DisplayName`, `ArgumentsDisplayName` and, from MSTest 3.8, `IgnoreMessage`. `ArgumentsDisplayName` replaces the given values in the name also with versions before MSTest 4.5, whose `[DataRow]` does not have it yet. With MSTest 3, the test cases of an attribute with `IgnoreMessage` show up as one skipped test named after the method, because MSTest 3 skips the attribute before it reads the test cases.
- The name of a test case shows the given values and the value or index of each [element of a collection](#run-a-test-case-for-each-element), each formatted like an argument of `[DataRow]` in MSTest 4 but with the invariant culture, e.g. `Buy_ShouldDispenseEachType(type: "Dark")`. It never shows a value that Mockolate creates, such as a mock.
- Mockolate recognizes MSTest 3 only through its NuGet package, because earlier versions use the same assembly name.

<details>
<summary>Details and limitations</summary>

- Set `<MockolateDisableTestFrameworkIntegration>true</MockolateDisableTestFrameworkIntegration>` in the project file to skip the attribute.
- A constructor parameter of a delegate or abstract class type only gets a mock from a test parameter of that type.
- With TUnit, a [`[ValueFrom]`](#take-a-value-from-a-member) parameter does not work in a generic test class, because TUnit does not pass the type arguments of the class to the attribute.
- With TUnit, the arguments of a test case are created only once for all attempts of a `[Retry]`, so Mockolate replaces the values that it created when a further attempt starts. TUnit does not prepare these new values like those of the first attempt: it does not initialize them (`IAsyncInitializer`) before the attempt runs, may not dispose them, and injects no properties into them. A `[Before(Test)]` hook or an event receiver that runs before the attribute still sees the values of the previous attempt in the `TestContext`.
- When two classes under test depend on each other, only the first of the two test parameters receives the other one; the second gets a new instance or its default value.
- The given values must have the types of the parameters, e.g. `4` for an `int` and `4L` for a `long`. `[AutoMockArguments(null)]` passes `null` to the first parameter. A single array, e.g. `[AutoMockArguments(new object[] { "Dark", 4 })]` or `[AutoMockArguments(new[] { "Dark", "White" })]`, passes its elements as the values; to pass the array itself, wrap it, e.g. `[AutoMockArguments(new object[] { new[] { "Dark", "White" } })]`.
- On .NET Framework and .NET Standard, the attribute needs a `ModuleInitializerAttribute`. When the build reports it as missing or declared twice, see [Troubleshooting](13-troubleshooting.md#the-build-fails-because-of-moduleinitializerattribute).

</details>

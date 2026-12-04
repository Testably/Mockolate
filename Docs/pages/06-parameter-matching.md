---
description: Match method, indexer and delegate parameters in setups and verifications with the It and Match classes.
---

# Parameter matching

Setups and verifications take one argument per parameter of the mocked member. Each argument decides which calls the
setup applies to, or which calls the verification counts. You can pass:

- a **value**, which matches by equality (the same as `It.Is(value)`), or
- a **matcher** from the `It` class, such as `It.IsAny<int>()`.

```csharp
dispenser.Mock.Setup.Dispense("Dark", It.IsAny<int>()).Returns(true);
dispenser.Mock.Verify.Dispense(It.IsOneOf("Dark", "Milk"), It.IsInRange(1, 5)).AtLeastOnce();
```

The same matchers work everywhere: in method and indexer setups, in verifications, and for
[delegates](09-special-types/01-delegates.md).

<details>
<summary>Example types used on this page</summary>

Besides [`IChocolateDispenser`](/Mockolate/core-concepts/#mocks-and-the-system-under-test), this page uses:

```csharp
public interface IChocolateKitchen
{
    int Process(string recipe);
    bool ValidateEmail(string email);
    bool TryParse(string input, out int amount);
    bool Increment(ref int value);
    bool Fill(IEnumerable<int> amounts);
    bool Pack(IList<string> types);
    bool Decorate(string recipe, params string[] toppings);
    bool SetTemperature(double celsius);
    bool Scan(Span<byte> data);
}

IChocolateKitchen kitchen = IChocolateKitchen.CreateMock();
```

</details>

## Basic matchers

| Matcher                              | Matches                                                                                      |
|--------------------------------------|----------------------------------------------------------------------------------------------|
| `It.IsAny<T>()`                      | any value of type `T`                                                                        |
| `It.Is<T>(value)`                    | a value equal to `value`                                                                     |
| `It.IsNot<T>(value)`                 | any value not equal to `value`                                                               |
| `It.IsOneOf<T>(params values)`       | any of the given values                                                                      |
| `It.IsNotOneOf<T>(params values)`    | any value that is not one of the given values                                                |
| `It.IsNull<T>()`                     | `null`                                                                                       |
| `It.IsNotNull<T>()`                  | any value except `null`                                                                      |
| `It.IsTrue()` / `It.IsFalse()`       | `true` / `false`                                                                             |
| `It.IsInRange(min, max)`             | a value between `min` and `max` (inclusive); append `.Exclusive()` to exclude both bounds    |
| `It.Satisfies<T>(predicate)`         | any value for which the predicate returns `true`                                             |

```csharp
dispenser.Mock.Setup.Dispense(It.Satisfies<string>(type => type.StartsWith("D")), It.IsInRange(1, 10).Exclusive())
    .Returns(true);
```

:::note[Mixing values and matchers]

For members with up to 4 parameters, you can freely mix values and matchers in any position. For members with more
parameters, Mockolate limits the combinations to avoid an explosion of generated overloads: either pass values for all
parameters, or use matchers for all of them (wrap a value in `It.Is(value)`).

With [union parameters](#union-parameters-c-15), values and matchers mix freely for any number of parameters. Direct predicates are only offered for members with up to 4 parameters; above that, use `It.Satisfies`.

:::

### Custom equality

Use `.Using(IEqualityComparer<T>)` on `It.Is()`, `It.IsOneOf()`, `It.Contains()` or `It.SequenceEquals()` to provide
a custom equality comparison:

```csharp
kitchen.Mock.Setup.Process(It.Is("hello").Using(StringComparer.OrdinalIgnoreCase))
    .Returns(42);

int result = kitchen.Process("HELLO");

await That(result).IsEqualTo(42);
```

### Tolerance

Use `.Within(tolerance)` on `It.Is()` to accept values that differ from the expected value by at most the given
tolerance. It is available for `double`, `float` and `decimal` (numeric tolerance) as well as `DateTime`,
`DateTimeOffset` and `TimeSpan` (`TimeSpan` tolerance), and for their nullable counterparts:

```csharp
// Accept a tempering temperature that differs from 31.5 degrees by at most 0.1
kitchen.Mock.Setup.SetTemperature(It.Is(31.5).Within(0.1))
    .Returns(true);

bool result = kitchen.SetTemperature(31.45);

await That(result).IsTrue();
```

<details>
<summary>Tolerance semantics</summary>

- The bound is inclusive, but for `double` and `float` it is subject to the usual binary representation error, so
  values that lie exactly on the bound may or may not match.
- The tolerance must not be negative (or `NaN`); otherwise an `ArgumentOutOfRangeException` is thrown.
- `NaN` and the infinities keep matching themselves, just like without a tolerance.
- For nullable parameters, `null` only matches `null`; a tolerance never bridges the gap between `null` and a value.
- `.Within(tolerance)` cannot be combined with `.Using(IEqualityComparer<T>)`, because a custom comparer would
  replace the tolerance.

</details>

### Derived types

Matchers are covariant in their type argument: when a method declares a parameter of a base type, a matcher for a
derived type only matches calls whose argument is an instance of that derived type (or a further-derived type):

```csharp
public abstract class Chocolate { }
public class DarkChocolate : Chocolate { }
public class MilkChocolate : Chocolate { }

public interface IChocolateBox
{
    bool Add(Chocolate chocolate);
}

IChocolateBox box = IChocolateBox.CreateMock();
box.Mock.Setup.Add(It.IsAny<DarkChocolate>()).Returns(true);

bool dark = box.Add(new DarkChocolate());
bool milk = box.Add(new MilkChocolate());

await That(dark).IsTrue();
await That(milk).IsFalse().Because("no setup matches a MilkChocolate");

// Verifications are covariant too: only dark-chocolate additions are counted.
box.Mock.Verify.Add(It.IsAny<DarkChocolate>()).Once();
```

### Generic methods

On a generic method, the type argument follows from the matcher, so `Setup.Store(It.IsAny<int>())` sets up `Store<int>`, just like `Setup.Store<int>(It.IsAny<int>())`:

```csharp
public interface IChocolateArchive
{
    bool Store<T>(T item);
}

IChocolateArchive archive = IChocolateArchive.CreateMock();
archive.Mock.Setup.Store(It.IsAny<int>()).Returns(true);

bool stored = archive.Store(42);

await That(stored).IsTrue();
await That(archive.Mock.Verify.Store(It.IsAny<int>())).Once();
```

The same holds for a `params` array of a type parameter: for `bool StoreAll<T>(params T[] items)`, `Setup.StoreAll(It.IsAny<int>(), It.IsAny<int>())` sets up `StoreAll<int>` for two items. This needs a method without overloads or optional parameters and the `OverloadResolutionPriorityAttribute` (it ships with .NET 9); otherwise pass the type argument (`Setup.StoreAll<int>(It.IsAny<int>(), It.IsAny<int>())`).

<details>
<summary>Null and default literals for a type parameter</summary>

A `null` or `default` literal has no type, so it needs the type argument (`Setup.Store<string>(null)`), and it stands for that argument. For such a `params` array, a lone `null` stands for a `null` array (`Setup.StoreAll<string>(null)`). As for an `object` parameter, `.AnyParameters()` is not available after a matcher or a `null` or `default` literal for a type parameter; use `Match.AnyParameters()` to match any arguments.

A matcher for a nullable type with a non-nullable type argument, such as `Setup.Store<object>(It.IsAny<object?>())`, reports the nullable warning CS8620, as it does for an `object` parameter. Use `It.IsAny<object>()` or the type argument `object?` instead.

</details>

#### Any type argument

A setup or verification on `Setup` or `Verify` applies to one type argument. To match every type argument, use `SetupGeneric` and `VerifyGeneric`. They offer each generic method without its type parameters: a parameter whose type depends on a type parameter takes a matcher of any type, or `null` for a `null` argument, independent of the other parameters, e.g. `SetupGeneric.Pair(It.IsAny<int>(), null)`. The other parameters take a matcher of their type. Both take matchers only, so match a value with `It.Is(...)`. Generic constraints do not apply.

The type of the matcher selects the type arguments of the calls it matches, and the matcher then checks the value. A matcher of `object`, such as `It.IsAny<object>()` or `It.Satisfies<object>(...)`, matches every type argument:

```csharp
public interface IChocolateSerializer
{
    T Deserialize<T>(string json);
    void Write<T>(T value);
}

IChocolateSerializer serializer = IChocolateSerializer.CreateMock();
serializer.Mock.SetupGeneric.Deserialize(It.Is("{")).Throws<FormatException>();

void Act() => serializer.Deserialize<DarkChocolate>("{");
serializer.Write("dark");
serializer.Write<object>("milk");
serializer.Write(42);

await That(Act).Throws<FormatException>();
await That(serializer.Mock.VerifyGeneric.Write(It.IsAny<string>())).Once();
await That(serializer.Mock.VerifyGeneric.Write(It.IsAny<int>())).Once();
await That(serializer.Mock.VerifyGeneric.Write(It.Satisfies<object>(value => value is string))).Twice();
await That(serializer.Mock.VerifyGeneric.Write(Match.AnyParameters())).Exactly(3);
```

In detail, a matcher of the type `M` matches a call when the type that the parameter has in the call converts to `M`:

- For a parameter `T value`, `It.IsAny<string>()` matches `Write<string>(...)`, but neither `Write<object>("milk")` nor `Write<int>(42)`, and so does a negative matcher such as `It.IsNot("dark")`. A matcher of a base type or an interface matches the type arguments that derive from it or implement it: `It.IsAny<Exception>()` matches `Write<ArgumentException>(...)` as well.
- Nullable value types convert as in C#: `It.IsAny<int?>()` matches `Write<int>(...)`, but `It.IsAny<int>()` does not match `Write<int?>(...)`. `It.IsAny<IComparable>()` matches both, as an `int?` is boxed to an `int`.
- `null` matches a `null` argument of every type argument, `It.IsNull<string>()` only one of the type argument `string`.
- When the type of the parameter only partly depends on a type parameter, such as `IRequest<T>`, `IEnumerable<T>` or `T?` of a value type `T`, the matcher may also have a type that implements or derives from the type of the parameter, or the underlying type of a nullable value type; the type arguments then follow from that type, as in type inference. For `Send<TResponse>(IRequest<TResponse> request)`, `It.IsAny<Ping>()` with `Ping : IRequest<int>` matches the calls of `Send<int>` with a `Ping`; for `Store<T>(IEnumerable<T> items)`, `It.IsAny<List<string>>()` matches the calls of `Store<string>` with a `List<string>`, and, as `IEnumerable<out T>` is covariant, also those of `Store<object>`; for `Store<T>(T? item) where T : struct`, `It.IsAny<int>()` matches the calls of `Store<int>` that pass a value.
- A matcher that implements `IParameter<T>` for several types, such as `It.Contains(...)` or `It.SequenceEquals(...)`, and a matcher given as a non-generic `IParameter` that is not one of the matchers of `It`, only checks the value, like a matcher of `object`.
- When overloads share a setup, the rule of the called overload applies: in `Overloaded<T>(object value)` next to `Overloaded<T>(T value)`, only the value of the parameter is checked, as it does not depend on a type argument. This also holds for a call `Overloaded<object>(...)` of `Overloaded<T>(T value)` from generic code, which is recorded like a call of `Overloaded<T>(object value)`; with several such parameters, as in `P<T>(T a, object b)` next to `P<T>(object a, T b)`, both are then only checked by value.
- `Match.AnyParameters()` and other `IParameters` match every type argument.

As the type argument decides, a call with a base type or an interface as type argument, e.g. `Publish<IEvent>(orderPlaced)`, is not matched by `It.IsAny<OrderPlaced>()`. Check the value instead: `SetupGeneric.Publish(It.Satisfies<object>(value => value is OrderPlaced))`.

Each recorded call keeps its type arguments: the `GetTypeArguments()` extension of `IMethodInteraction` (in `Mockolate.Interactions`) returns them, e.g. `[typeof(int)]` for `serializer.Write(42)`, and an empty list for a method that is not generic. It leaves out the type arguments of a generic interface or class that declares the method. To inspect the calls that a verification matched, pass a predicate to `IVerificationResult.Verify` (in `Mockolate.Verify`). Like any verification, it marks the matched calls as verified, which counts for a later check that all interactions are verified.

```csharp
IVerificationResult writes = serializer.Mock.VerifyGeneric.Write(Match.AnyParameters());
bool onlyValueTypes = writes.Verify(calls => calls.OfType<IMethodInteraction>()
    .All(call => call.GetTypeArguments()[0].IsValueType));
```

A setup for any type argument is an `IGenericMethodSetup<…>` and returns no value: use it to throw or to run a callback, and set up the specific type argument to return a value. When a setup for a specific type argument and a setup for any type argument both match a call, the setup for the specific type argument wins, whichever was defined first. Among several setups for any type argument, the most recently defined one wins. This applies within one scope: while a scenario is active, a matching setup of the scenario, of either kind, still wins over the default setups. Its callbacks receive the values of these parameters as `object`.

`SetupProtectedGeneric` and `VerifyProtectedGeneric` do the same for the protected generic methods of a class mock. `InScenario(...)` offers `SetupGeneric` for a scenario, and a monitor from `Monitor()` offers `VerifyGeneric` for the monitored calls.

Overloads that share a signature without their type parameters, such as `Send<TResponse>(IRequest<TResponse> request)` and `Send<TRequest>(TRequest request)`, are offered once, and the setup or verification matches the calls of all of them. The generic entry points leave out static methods, methods with `ref`, `out`, `in`, `params` or ref struct parameters (such as `Span<T>`), and overloads that share a signature but differ in the number of their type parameters, in the names of their parameters or in the interface that declares them.

## String matching

`It.Matches(pattern)` matches strings with the wildcards `*` (any number of characters) and `?` (a single character).
Matching is case-insensitive by default:

```csharp
kitchen.Mock.Setup.Process(It.Matches("foo*")).Returns(1);   // starts with "foo"
kitchen.Mock.Setup.Process(It.Matches("*foo")).Returns(2);   // ends with "foo"
kitchen.Mock.Setup.Process(It.Matches("*foo*")).Returns(3);  // contains "foo"
```

Append `.CaseSensitive()` to require an exact case match, or `.AsRegex()` to treat the pattern as a regular
expression:

```csharp
kitchen.Mock.Setup.Process(It.Matches("Foo*").CaseSensitive())
    .Returns(1);

kitchen.Mock.Setup.ValidateEmail(It.Matches(@"^\w+@\w+\.\w+$").AsRegex())
    .Returns(true);

// Case-sensitive regex
kitchen.Mock.Setup.Process(It.Matches("^[A-Z]+$").AsRegex().CaseSensitive())
    .Returns(1);
```

To match a literal `*` or `?`, use a regular expression and escape the text:
`It.Matches(Regex.Escape("a*b") + "$").AsRegex()` matches strings that end with `a*b`.

## Collection matching

| Matcher                                 | Matches                                                          |
|-----------------------------------------|------------------------------------------------------------------|
| `It.Contains<T>(item)`                  | a collection that contains `item`                                |
| `It.SequenceEquals<T>(params values)`   | a collection whose elements equal `values` in the same order     |

Both matchers support parameters declared as `IEnumerable<T>`, `ICollection<T>`, `IList<T>`,
`IReadOnlyCollection<T>`, `IReadOnlyList<T>`, `T[]`, `List<T>`, `Queue<T>` or `Stack<T>`.
`It.Contains<T>` additionally supports `ISet<T>` and `HashSet<T>`; `It.SequenceEquals<T>` does not, because their
enumeration order is not guaranteed.

```csharp
kitchen.Mock.Setup.Fill(It.Contains(5))
    .Returns(true);
kitchen.Mock.Setup.Pack(It.SequenceEquals("Dark", "Milk", "White"))
    .Returns(true);
kitchen.Mock.Setup.Pack(It.Contains("DARK").Using(StringComparer.OrdinalIgnoreCase))
    .Returns(true);

bool filled = kitchen.Fill([1, 2, 5]);
bool packed = kitchen.Pack(["Dark", "Milk", "White"]);

await That(filled).IsTrue();
await That(packed).IsTrue();
```

## Optional parameters

Optional parameters of methods, delegates and indexers stay optional in setups and verifications. A left-out argument stands for the declared default value:

```csharp
public interface IChocolateShelf
{
    bool Restock(string type, int amount = 10);
    int this[string type, int row = 1] { get; set; }
}

IChocolateShelf shelf = IChocolateShelf.CreateMock();
shelf.Mock.Setup.Restock("Dark").Returns(true);
shelf.Mock.Setup["Dark"].Returns(5);

bool restocked = shelf.Restock("Dark");
int stock = shelf["Dark"];

await That(restocked).IsTrue();
await That(stock).IsEqualTo(5);
await That(shelf.Mock.Verify["Dark"].Got()).Once();
await That(shelf.Mock.Verify["Dark", 2].Got()).Never();
```

An explicit `null` for an optional parameter or indexer key means the same as leaving it out: it stands for the declared default value, whether it is a `null` literal, a `null` matcher or a `null` value from a variable. `Restock(It.IsAny<string>(), null)` matches an `amount` of `10`, as `Restock(It.IsAny<string>())` does. Wherever the call compiles, this does not depend on the number of optional parameters, on overloads of the method, on the target framework or on [union mode](#union-parameters-c-15). To match a `null` argument of a nullable optional parameter, use `It.IsNull<T>()`:

```csharp
public interface IChocolateLabel
{
    bool Print(string type, string? flavor = "Dark");
}

IChocolateLabel label = IChocolateLabel.CreateMock();
label.Mock.Setup.Print(It.IsAny<string>()).Returns(true);                       // flavor "Dark"
label.Mock.Setup.Print(It.IsAny<string>(), It.IsNull<string>()).Returns(false); // flavor null
```

Without `OverloadResolutionPriorityAttribute`, which ships with .NET 9, for example on .NET 8 or .NET Framework, a `null` literal for an optional parameter of a nullable type is often ambiguous between the value and matcher overloads (CS0121), for example `Print(It.IsAny<string>(), null)` or `Print("Dark", null)`, and so is a lone `null` for a method whose only parameter is optional. Leave out the argument, pass the declared default value or a matcher such as `It.IsNull<string>()`, or cast the `null`, for example `(string?)null`, which also stands for the declared default value.

<details>
<summary>Left-out parameters and keys</summary>

- When the declared default value is `null`, an explicit `null` matches `null`, as a left-out argument does.
- A `default` literal for a matcher of an optional parameter also stands for the declared default value. For a method, next to values only, such as `Restock("Dark", default)`, it binds to the value overload and matches `default(T)` of the parameter type instead, except in union mode. For an indexer key it always binds the matcher, so `Setup["Dark", default]` matches the declared default value, as `Setup["Dark"]` does. The [Mockolate0017](10-analyzers.md#mockolate0017) analyzer flags a `default` literal that stands for a declared default value other than `default(T)`; pass the value instead.
- For a parameter of a non-nullable value type that is not optional, such as `int`, a `null` literal cannot be a `null` argument and matches `default(T)`, for example `0`. The [Mockolate0017](10-analyzers.md#mockolate0017) analyzer flags it.
- When another indexer of the same type has fewer keys, setups and verifications of the indexer need every key. `Setup["Dark"]` then always means the indexer with one key, as `shelf["Dark"]` does.

</details>

## Params parameters

A `params` parameter takes either one value or one matcher per element, so a setup or verification matches calls with exactly these elements in the same order. Next to element matchers, pass matchers for the other parameters as well, for example `It.Is("Cake")` instead of `"Cake"`. To match the whole array instead, pass a matcher for the array type, such as `It.Satisfies<string[]>(…)`. A lone `null` matches a `null` array, as it passes one to the method; to match a single `null` element, cast it, for example `(string?)null`. Methods and [delegates](09-special-types/01-delegates.md) with a `params` parameter work the same way.

```csharp
kitchen.Mock.Setup.Decorate(It.Is("Cake"), It.IsAny<string>(), It.Is("Sprinkles"))
    .Returns(true);
kitchen.Mock.Setup.Decorate("Tart", It.Satisfies<string[]>(toppings => toppings.Length > 2))
    .Returns(true);

await That(kitchen.Decorate("Cake", "Cream", "Sprinkles")).IsTrue();
await That(kitchen.Decorate("Cake", "Sprinkles")).IsFalse();
await That(kitchen.Decorate("Tart", "Cream", "Nuts", "Sprinkles")).IsTrue();
```

## Ref and out parameters

| Matcher                              | In a setup                                                                       |
|--------------------------------------|----------------------------------------------------------------------------------|
| `It.IsOut<T>(setter)`                | matches any `out` parameter and assigns the value returned by `setter`           |
| `It.IsAnyOut<T>()`                   | matches any `out` parameter and assigns `default(T)`                             |
| `It.IsRef<T>(setter)`                | matches any `ref` parameter and replaces its value with `setter(value)`          |
| `It.IsRef<T>(predicate, setter)`     | matches `ref` parameters that satisfy the predicate and replaces their value     |
| `It.IsRef<T>(predicate)`             | matches `ref` parameters that satisfy the predicate, without changing the value  |
| `It.IsAnyRef<T>()`                   | matches any `ref` parameter, without changing the value                          |

```csharp
kitchen.Mock.Setup.TryParse(It.IsAny<string>(), It.IsOut(() => 42))
    .Returns(true);

bool success = kitchen.TryParse("abc", out int amount);

await That(success).IsTrue();
await That(amount).IsEqualTo(42);

kitchen.Mock.Setup.Increment(It.IsRef<int>(v => v + 1))
    .Returns(true);

int value = 5;
kitchen.Increment(ref value);

await That(value).IsEqualTo(6);
```

In verifications, use `It.IsOut<T>()` and `It.IsRef<T>()` without arguments to match any `out` or `ref` parameter:

```csharp
kitchen.Mock.Verify.TryParse("abc", It.IsOut<int>()).Once();
```

Unlike `ref readonly` method parameters, indexer keys declared `in` or `ref readonly` take a value or a matcher like `It.Is<T>(value)`, as keys passed by value do. Keys of a custom ref struct type use the [ref struct matchers](#ref-struct-parameters-net-9).

## Span parameters (.NET 8+)

:::info[.NET 8 or later]

The span matchers are available on .NET 8 or later.

:::

| Matcher                                | Matches                                                       |
|----------------------------------------|---------------------------------------------------------------|
| `It.IsSpan<T>(predicate)`              | `Span<T>` parameters that satisfy the predicate               |
| `It.IsAnySpan<T>()`                    | any `Span<T>` parameter                                       |
| `It.IsReadOnlySpan<T>(predicate)`      | `ReadOnlySpan<T>` parameters that satisfy the predicate       |
| `It.IsAnyReadOnlySpan<T>()`            | any `ReadOnlySpan<T>` parameter                               |

Spans cannot be stored, so Mockolate copies the span into an array and passes that array to the predicate:

```csharp
kitchen.Mock.Setup.Scan(It.IsSpan<byte>(data => data.Length > 0))
    .Returns(true);

Span<byte> buffer = new byte[] { 1, 2, 3 };
bool result = kitchen.Scan(buffer);

await That(result).IsTrue();
```

## Ref struct parameters (.NET 9+)

:::info[.NET 9 and C# 13 or later]

Custom `ref struct` parameters need a target framework of .NET 9 or later and C# 13 or later.

:::

You can also mock members that take custom `ref struct` parameters (e.g. `Utf8JsonReader` or your own `ref struct Packet`), by value and as `out`, `ref` and `ref readonly`:

| Matcher                                         | Matches                                                                               |
|-------------------------------------------------|---------------------------------------------------------------------------------------|
| `It.IsAnyRefStruct<T>()`                        | any ref struct value of type `T`                                                      |
| `It.IsRefStruct<T>(predicate)`                  | ref struct values that satisfy the predicate, evaluated at the time of the call       |
| `It.IsRefStructBy<T, TKey>(projection)`         | for indexers keyed by a ref struct: projects the key to a value that can be stored    |

```csharp
public readonly ref struct Packet(int id, ReadOnlySpan<byte> payload)
{
    public int Id { get; } = id;
    public ReadOnlySpan<byte> Payload { get; } = payload;
}

public interface IPacketSink
{
    void Consume(Packet packet);
    int TryParse(Packet packet);
    string this[Packet key] { get; set; }
}

IPacketSink sink = IPacketSink.CreateMock();

// Match on the live ref struct, including its span contents
sink.Mock.Setup.Consume(It.IsRefStruct<Packet>(p => p.Payload.Length > 0 && p.Payload[0] == 0xFF))
    .Throws<InvalidOperationException>();

// Return a value from a method with a ref struct parameter
sink.Mock.Setup.TryParse(It.IsAnyRefStruct<Packet>()).Returns(42);

// Indexer keyed by a ref struct: Returns for the getter, OnSet to observe writes
sink.Mock.Setup[It.IsAnyRefStruct<Packet>()]
    .Returns("got")
    .OnSet(value => Console.WriteLine($"written: {value}"));

// Correlate writes and reads by projecting the key to a storable value
sink.Mock.Setup[It.IsRefStructBy<Packet, int>(p => p.Id)].Returns("fallback");
sink[new Packet(1, [])] = "written";
string a = sink[new Packet(1, [])];
string b = sink[new Packet(2, [])];

await That(a).IsEqualTo("written").Because("the key is matched by Id");
await That(b).IsEqualTo("fallback").Because("nothing was written under Id 2");
```

:::warning[Limitations]

C# does not allow ref struct values in generic delegates, so members with ref struct parameters offer a narrower API:

- **Setup**: only `Returns`, `Throws`, `OnSet(…)` (for indexer setters) and `SkippingBaseClass` are available. `.Do(…)`
  and the advanced callback features (`InParallel`, `When`, `For`, `Only`, `TransitionTo`) are not.
- **Verify**: verifications count the calls, but cannot match on the ref struct value, because the value is not kept
  after the call. Use a matcher in the setup to filter at call time.
- **Indexer storage**: values written through an indexer keyed by a ref struct are not read back by the getter, unless
  every ref struct key uses `It.IsRefStructBy<T, TKey>(projection)`.

:::

<details>
<summary>Type parameters that allow ref structs</summary>

A parameter whose type is a type parameter with `allows ref struct` can receive a ref struct, so the method gets the same narrower API for every type argument:

```csharp
public interface IPacketWriter
{
    void Write<T>(T value) where T : allows ref struct;
}

IPacketWriter writer = IPacketWriter.CreateMock();

writer.Mock.Setup.Write(It.IsRefStruct<Packet>(p => p.Id == 0)).Throws<InvalidOperationException>();
writer.Mock.Setup.Write(It.Is(-1)).Throws<ArgumentOutOfRangeException>();
```

A setup applies to the calls with its type argument. A method that returns such a type parameter (`T Create<T>() where T : allows ref struct`) has no setup, like a method that returns a custom ref struct.

</details>

Members that Mockolate cannot support (for example methods that *return* a custom ref struct, or targets older than
.NET 9) are reported by the [Mockolate0003](10-analyzers.md#mockolate0003) analyzer.

## Union parameters (C# 15)

When the consuming project compiles with C# 15, Mockolate generates the setup and verify overloads with union-typed parameters: every value-capable parameter becomes a `ParameterArg<T>?` that accepts an `It` matcher or a direct value, and a `Func<T, bool>` overload accepts a predicate. The number of overloads stays the same as before, but predicates no longer need `It.Satisfies`:

```csharp
dispenser.Mock.Setup.Dispense(type => type.StartsWith("D"), It.IsAny<int>()).Returns(true);

dispenser.Mock.Verify.Dispense("Dark", amount => amount > 10).Once();
```

Union mode is enabled automatically when the project compiles with C# 15 or later. To keep the classic overloads, set `<MockolateDisableUnionParameters>true</MockolateDisableUnionParameters>` in the project file.

<details>
<summary>Union parameter semantics</summary>

- `null` and `default` stand for `default(T)` of the parameter type. For an optional parameter, they stand for its declared default value, as leaving out the argument does.
- The overloads leave out trailing optional parameters instead of declaring defaults for them, so a setup or verification cannot skip an optional parameter by name: for `Restock(string type, int amount = 10, string? flavor = "Dark")`, `Setup.Restock(It.IsAny<string>(), flavor: It.IsNull<string>())` does not compile (CS1501). Pass the arguments before it instead, for example `null` for the declared default value: `Setup.Restock(It.IsAny<string>(), null, It.IsNull<string>())`.
- A union-typed parameter does not pass its type on to the argument: a collection expression, a target-typed `new(…)` or a value that relies on a user-defined implicit conversion needs an explicit type, for example `new TimeSpan(0, 0, 5)` or `(ReadOnlyMemory<byte>)bytes`. Alternatively, name the type in a matcher, as in `It.Is<TimeSpan>(new(0, 0, 5))`. A [code fix](10-analyzers.md#explicit-types-for-union-parameters) adds the explicit type.
- A parameter whose type is a delegate offers the raw delegate instead of a predicate, so a lambda is still matched as a value.
- For an `object` parameter, a lambda literal is a predicate, while a delegate stored in a variable is a value.
- Within a union-typed member, `ref`, `out` and `ref readonly` parameters as well as `Span<T>` and `ReadOnlySpan<T>` parameters keep their matcher slot (no predicate for that parameter); `in` parameters behave like by-value ones.
- Overloaded method names (including a generic sibling; a same-named member in another scope, whether public, protected or static, does not count), generic methods, `params` methods, members with custom ref struct parameters, and indexers that share their key count with another same-scope indexer keep the classic matcher/value overloads. Use `It.Satisfies` for predicates there.

</details>

The generated `ParameterArg<T>` type relies on `UnionAttribute`, `OverloadResolutionPriorityAttribute` and `CallerArgumentExpressionAttribute`. Mockolate declares whichever of them the compilation lacks (neither the referenced frameworks nor the project itself provide it). Another generator such as PolySharp can provide them without Mockolate noticing; set `<MockolateUnionAttributePolyfills>false</MockolateUnionAttributePolyfills>` to declare that `OverloadResolutionPriorityAttribute` and `CallerArgumentExpressionAttribute` come from elsewhere (`UnionAttribute` keeps following the compilation), or list the attribute names the project provides, separated by `;`. The setting also covers the `ModuleInitializerAttribute` of [mocks as test parameters](04-mocks-as-test-parameters.md).

## Matching all parameters at once

For methods without overloads, the `Match` class lets you match all parameters together:

| Matcher                                         | Matches                                                         |
|-------------------------------------------------|-----------------------------------------------------------------|
| `Match.AnyParameters()`                         | any combination of parameters                                   |
| `Match.Parameters(Func<object?[], bool>)`       | parameter combinations for which the predicate returns `true`   |

```csharp
dispenser.Mock.Setup.Dispense(Match.Parameters(args =>
        args[0] is string type && type.StartsWith("D") &&
        args[1] is int amount && amount > 0))
    .Returns(true);

dispenser.Mock.Verify.Dispense(Match.AnyParameters()).Twice();
```

## Access parameter values

### Callbacks

Use `.Do(…)` on a matcher to run a callback with the value of that parameter whenever the setup matches:

```csharp
int lastAmount = 0;
dispenser.Mock.Setup.Dispense("Dark", It.IsAny<int>().Do(amount => lastAmount = amount));

dispenser.Dispense("Dark", 42);

await That(lastAmount).IsEqualTo(42);
```

### Monitor

Use `.Monitor(out monitor)` on a matcher to collect all values passed for that parameter and inspect them afterwards:

```csharp
dispenser.Mock.Setup.Dispense("Dark", It.IsAny<int>().Monitor(out IParameterMonitor<int> monitor));

dispenser.Dispense("Dark", 5);
dispenser.Dispense("Dark", 7);

await That(monitor.Values).IsEqualTo([5, 7]);
```

`IParameterMonitor<T>` lives in the `Mockolate.Parameters` namespace.

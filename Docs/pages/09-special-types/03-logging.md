---
description: Mock ILogger and ILoggerFactory with Mockolate and set up and verify the log calls by level, message, message template, exception, event id, category and scope, and the scopes themselves.
---

# Logging

Mockolate supports mocking `ILogger`, `ILogger<T>` and `ILoggerFactory` from `Microsoft.Extensions.Logging` without any configuration. The logging setups and verifications match every state type, so they work with the `LogInformation(…)` extension methods, whose state type you cannot name in a test.

```csharp
ILogger<ChocolateShop> logger = ILogger<ChocolateShop>.CreateMock();
ChocolateShop sut = new ChocolateShop(logger);

sut.Order("Dark", 0);

await That(logger.Mock.Verify.LogWarning().WithMessage("There is no Dark chocolate to order")).Once();
```

Unlike other members without a setup, `IsEnabled` returns `true`, so logging code that checks `IsEnabled` first (like the code generated for `[LoggerMessage]`) still reaches `Log`, and `BeginScope` returns a scope that the mock tracks until it is disposed, see [scopes](#scopes). `IsEnabled` and `BeginScope` also answer without a setup on mocks created with `ThrowingWhenNotSetup()`, where a `Log` call without a matching setup still throws. As the logging code makes these calls itself, `VerifyThatAllInteractionsAreVerified()` ignores the calls of `IsEnabled` and `BeginScope`, and on a logger factory the calls of `CreateLogger`.

<details>
<summary>Example types used on this page</summary>

```csharp
public class ChocolateShop(ILogger<ChocolateShop> logger)
{
    public void Order(string type, int amount)
    {
        if (amount <= 0)
        {
            logger.LogWarning("There is no {Type} chocolate to order", type);
            return;
        }

        logger.LogInformation("Ordered {Amount} {Type} chocolates", amount, type);
    }
}
```

</details>

## Setup and verification

Setups and verifications share the same members. `Log()` covers every level, `Log(LogLevel)` and `LogTrace()`, `LogDebug()`, `LogInformation()`, `LogWarning()`, `LogError()` and `LogCritical()` one level. Narrow them down with:

| Member                                          | Matches the calls                                                         |
|-------------------------------------------------|---------------------------------------------------------------------------|
| `OrHigher()`                                    | on the level or a higher one, including `None`.                           |
| `WithMessage("…")`                              | whose formatted message is exactly the text.                              |
| `WithMessage(It.Matches("*Dark*"))`             | whose formatted message matches the [matcher](../06-parameter-matching.md). |
| `WithMessage(It.MatchesTemplate("…"))`          | with the message template, and optionally properties.                     |
| `WithException<TException>()`                   | with an exception of the type or a derived type.                          |
| `WithException(It.Is<Exception?>(…))`           | whose exception matches the matcher.                                      |
| `WithEventId(3)` or `WithEventId(It.Is<EventId>(…))` | with the event id; `WithEventId(3)` compares only the `Id`, not the name. |
| `WithCategory("…")` or `WithCategory<T>()`      | of a logger with the category, see [logger factories](#logger-factories). |

The callbacks of a setup receive the level, the event id, the formatted message and the exception:

```csharp
List<string> warnings = [];
logger.Mock.Setup.LogWarning()
    .Do((level, eventId, message, exception) => warnings.Add(message));

logger.Mock.Setup.LogError().WithMessage(It.Matches("*Dark*"))
    .Throws<InvalidOperationException>();
```

When several setups match, the most recently defined one wins, as for any other member.

A verification counts the matching calls:

```csharp
await That(logger.Mock.Verify.LogInformation().WithMessage("Ordered 3 Dark chocolates")).Once();
await That(logger.Mock.Verify.Log(LogLevel.Warning).OrHigher()).Never();
await That(logger.Mock.Verify.LogError().WithException<TimeoutException>()).AtLeastOnce();
```

### Message templates

`It.MatchesTemplate(…)` matches the message template of the call instead of the formatted message, and `WithProperty(…)` checks a property of the template with a value or a matcher. Properties that you do not check can have any value:

```csharp
await That(logger.Mock.Verify.LogInformation()
    .WithMessage(It.MatchesTemplate("Ordered {Amount} {Type} chocolates")
        .WithProperty("Type", "Dark")
        .WithProperty("Amount", It.Satisfies<int>(amount => amount > 0)))).Once();
```

This works for the `LogInformation(…)` extension methods, `LoggerMessage.Define` and `[LoggerMessage]`, which all pass the template and the properties as state.

### When the message is formatted

The mock formats each `Log` call when it is made: the mock itself calls the formatter once and copies the properties of the state, such as the message template and its values. The logging setups and verifications on this page use this copy, so changing the arguments or the state after the call does not change what they see, and the formatter never runs later or on another thread. Only the key/value pairs are copied: a property value that is a mutable object is still the same object. A state that is only an `IEnumerable<KeyValuePair<string, object?>>` is enumerated once for the copy, before a wrapped logger receives it.

- The mock records and formats every `Log` call, whatever `IsEnabled` answers, and does not call `IsEnabled` itself.
- When the formatter throws, the mock itself does not throw. It records the call with a message that names the exception, such as `<formatter threw FormatException: Input string was not in a correct format.>`, and setups and callbacks still see the call. When the state cannot be enumerated, the call has no properties.
- A wrapped logger or the base implementation of a mocked class receives the original state and formatter, and may call the formatter again. When it lets the exception of the formatter escape, `Log` throws that exception, as the real logger would; the call is recorded all the same.
- The setups and verifications of a specific state type, `Setup.Log<TState>(…)` and `Verify.Log<TState>(…)`, match the state object itself, as for any other method, so they see changes made after the call.

## Scopes

`BeginScope()` sets up and verifies the calls of `BeginScope` of every state type, so it also works for `BeginScope("Order {OrderId}", 42)` and `LoggerMessage.DefineScope`, whose state type you cannot name in a test. Setups and verifications share the same members:

| Member                                          | Matches the scopes                                                        |
|-------------------------------------------------|---------------------------------------------------------------------------|
| `WithMessage("…")`                              | whose formatted state is exactly the text.                                |
| `WithMessage(It.Matches("Order*"))`             | whose formatted state matches the [matcher](../06-parameter-matching.md). |
| `WithMessage(It.MatchesTemplate("…"))`          | with the message template, and optionally properties.                     |
| `WithProperty(name, value)`                     | whose state has the property with the value or matching the matcher.      |
| `WithCategory("…")` or `WithCategory<T>()`      | of a logger with the category.                                            |

A state has properties when it is a collection of `KeyValuePair<string, object?>`, as the logging providers expect: the state of a message template, or a `Dictionary<string, object?>`. As for `Log`, `BeginScope` formats the state with `ToString()` and copies its properties once, when it is called, so a scope keeps the message and the properties it began with, also for the log calls inside it. When `ToString()` throws, the scope gets a message that names the exception, such as `<ToString() threw FormatException: …>`; a wrapped logger or the base implementation that formats the state itself can still throw.

```csharp
using (logger.BeginScope("Order {OrderId}", 42))
using (logger.BeginScope(new Dictionary<string, object?> { ["Tenant"] = "acme" }))
{
    sut.Order("Dark", 0);
}

await That(logger.Mock.Verify.BeginScope()
    .WithMessage(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 42))).Once();
await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "acme")).Once();
```

The callbacks of a scope setup receive the formatted state, and `Returns(…)` and `Throws(…)` change what `BeginScope` does:

```csharp
List<string> scopes = [];
logger.Mock.Setup.BeginScope().Do(message => scopes.Add(message));

logger.Mock.Setup.BeginScope().WithProperty("Tenant", "blocked")
    .Throws<InvalidOperationException>();
```

### Log calls inside a scope

The logging setups and verifications match the log calls by the scopes that were active when they were written:

| Member                                           | Matches the calls                                                                        |
|--------------------------------------------------|------------------------------------------------------------------------------------------|
| `WithScope("…")` or `WithScope(It.Matches("…"))` | inside a scope whose formatted state is the text or matches the matcher.                 |
| `WithScope(It.MatchesTemplate("…"))`             | inside a scope with the message template, and optionally properties.                     |
| `WithScopeProperty(name, value)`                 | where the innermost active scope with the property has the value or matches the matcher. |

```csharp
await That(logger.Mock.Verify.LogWarning()
    .WithMessage("There is no Dark chocolate to order")
    .WithScopeProperty("Tenant", "acme")
    .WithScopeProperty("OrderId", It.Satisfies<int>(id => id > 0))).Once();
```

Scopes nest and flow with `async` calls, and disposing a scope restores the enclosing one. When the mock wraps a logger or calls the base implementation of a mocked class, `BeginScope` returns a tracked scope that also disposes the scope of the wrapped logger or of the base implementation, and a setup that replaces the scope with `Returns(…)` or `Throws(…)` disposes it right away. The loggers of a [logger factory](#logger-factories) share their scopes, as in a real `LoggerFactory`, so a scope opened on one category applies to the log calls of every category.

:::note[Scopes the mock does not track]

When a setup returns a value with `Returns(…)`, `BeginScope` returns that value, and the mock does not track the scope, because it cannot see when the scope ends. A mocked class whose `BeginScope` is non-virtual or sealed, or is implemented explicitly, does not track scopes either: the analyzer reports its `BeginScope()` setups and verifications with [Mockolate0005](../10-analyzers.md#mockolate0005), and they throw a `MockException`.

:::

## Classes that implement `ILogger`

The mock of a class that implements `ILogger` supports the same setups and verifications when the class implements `Log` with a virtual or abstract method. A virtual `Log`, `IsEnabled` or `BeginScope` calls the base implementation as for any other member, unless the behavior or the setup skips the base class; an abstract `IsEnabled` returns `true`:

```csharp
public class ConsoleLogger : ILogger
{
    public virtual void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter) => Console.WriteLine(formatter(state, exception));

    // IsEnabled and BeginScope
}

ConsoleLogger logger = ConsoleLogger.CreateMock();
logger.LogWarning("There is no Dark chocolate to order");

await That(logger.Mock.Verify.LogWarning().WithMessage("There is no Dark chocolate to order")).Once();
```

When `Log` is non-virtual or sealed, or is implemented explicitly, the mock cannot intercept the calls, and the analyzer reports [Mockolate0005](../10-analyzers.md#mockolate0005). The same applies to the logging verifications on the mock of a class that implements `ILoggerFactory`: they are only supported on mocks of `ILoggerFactory` and interfaces that derive from it.

## Logger factories

A mocked `ILoggerFactory` returns one logger mock per category from `CreateLogger`, unless `CreateLogger` has a setup. This also applies to mocks created with `ThrowingWhenNotSetup()` or with `WithDefaultValueFor<ILogger>(…)`, which unlike for [other members](../03-create-mocks.md#default-values) does not change what `CreateLogger` returns. The loggers use the behavior of the factory, and the factory verifies the log calls of all of them:

```csharp
ILoggerFactory loggerFactory = ILoggerFactory.CreateMock();
ChocolateShop sut = new ChocolateShop(loggerFactory.CreateLogger<ChocolateShop>());

sut.Order("Dark", 0);

await That(loggerFactory.Mock.Verify.LogWarning().WithCategory<ChocolateShop>()).Once();
```

`loggerFactory.Mock.Verify.BeginScope()` verifies the [scopes](#scopes) of all loggers of the factory in the same way. Each logger of the factory has its category name, which `WithCategory(…)` matches; an `ILogger<T>` mock has the category of `T`. A log call that you verify on the factory also counts as verified on its logger for `VerifyThatAllInteractionsAreVerified()`, and the other way round. `ClearAllInteractions()` on the factory also clears the calls of its loggers, but `ClearAllInteractions()` on a logger keeps its calls on the factory.

To set up or verify a single logger, also before the code under test creates it, use `GetLogger<TCategoryName>()` or `GetLogger(categoryName)`. `GetLogger<TCategoryName>()` returns an `ILogger<TCategoryName>` that shares the setups and calls of the logger of the category, so you can also pass it to code that expects an `ILogger<TCategoryName>`:

```csharp
ILogger<ChocolateShop> logger = loggerFactory.Mock.GetLogger<ChocolateShop>();
logger.Mock.Setup.LogWarning()
    .Throws<InvalidOperationException>();
```

:::warning[Get the logger mock through `Mock`]

Only `loggerFactory.Mock.GetLogger(…)` returns the logger mock itself. `loggerFactory.CreateLogger<TCategoryName>()` is an extension method from `Microsoft.Extensions.Logging` that returns a new `Logger<TCategoryName>`, which only forwards to the logger mock, so its `Mock` property throws a `MockException`. A factory mock that wraps a real factory with `Wrapping(…)` returns the loggers of the real factory instead of logger mocks.

:::

<details>
<summary>Setups of a specific state type</summary>

The generic `Setup.Log<TState>(…)` and `Verify.Log<TState>(…)` remain available and only match calls with the given state type. The logging setups and verifications above match the calls of every state type. In the same way, `Setup.BeginScope<TState>(…)` only matches the scopes with the given state type and `SetupGeneric.BeginScope(…)` the scopes of every state type; when several of these setups and `BeginScope()` setups match, the most recently defined one wins.

</details>

## Supported versions

The generated logging code calls the members of `ILogger` and implements `ILoggerFactory`, so the logger mocks need their shape in `Microsoft.Extensions.Logging.Abstractions`: `ILogger` declares `Log<TState>(LogLevel, EventId, TState, Exception?, Func<TState, Exception?, string>)`, `IsEnabled(LogLevel)` and `BeginScope<TState>(TState)`, `ILogger<TCategoryName>` adds no members, `ILoggerFactory` has exactly the members `CreateLogger(string)`, `AddProvider(ILoggerProvider)` and `Dispose()`, and the package declares `Logger<T>` with a constructor that takes an `ILoggerFactory` and `Microsoft.Extensions.Logging.Abstractions.NullLogger`. Version 1.0 is therefore not supported, as it declares `NullLogger` in another namespace. Only these members are intercepted: another overload with the same name is mocked like any other member. When the referenced version has another shape, the logger and logger factory mocks are mocked like any other interface, as with `MockolateDisableLoggingSupport` below, and [Mockolate0018](../10-analyzers.md#mockolate0018) reports their `CreateMock()` and `Implementing<T>()` calls. Mocks that Mockolate creates without such a call, e.g. constructor dependencies, auto-mocked return values or `[AutoMockArguments]` parameters, lose the logging behavior silently.

## Turning off the logger mocks

To mock `ILogger`, `ILogger<TCategoryName>` and `ILoggerFactory` like any other interface, set the `MockolateDisableLoggingSupport` build property:

```xml
<PropertyGroup>
    <MockolateDisableLoggingSupport>true</MockolateDisableLoggingSupport>
</PropertyGroup>
```

The logging setups and verifications above are then not available, and these mocks answer like the mocks of any other interface unless they are set up: `IsEnabled` returns `false`, `BeginScope` returns `null`, and `CreateLogger` of a factory mock returns `null`, or a logger mock when `Microsoft.Extensions.Logging` is listed in `MockolateAutoMockingIncludedNamespaces`. Set up and verify the generic `Log<TState>(…)` method instead. Constructor dependencies of these types still get a mock.

---
description: What changed in Mockolate v4, and how to upgrade from Mockolate 3.x and from 4.2 to 4.3.
sidebar_label: From Mockolate 3.x
---

# What's new in v4

Mockolate v4 supports .NET 11 and C# 15: with C# 15, the setup and verify methods take a value, a matcher or a predicate in the same parameter, so predicates no longer need `It.Satisfies`. This page covers what you need to know to upgrade. The complete list of changes, pull request by pull request, is in the [GitHub releases](https://github.com/Testably/Mockolate/releases).

If you upgrade to 4.3 or later, also read [upgrade from 4.2 to 4.3](#upgrade-from-42-to-43); it applies to upgrades from 3.x as well.

To upgrade:

1. Update Mockolate to 4.x and fix the new [Mockolate0001](#mockolate0001-reports-more-verifications) warnings.
2. If your test project compiles with C# 15, e.g. because it targets `net11.0`, fix the compile errors with the [code fix](#arguments-that-need-an-explicit-type) and review the [changes the compiler does not catch](#changes-the-compiler-does-not-catch).
3. Run your tests.

A test project below C# 15 keeps the setup and verify methods of v3, so only the first step applies to it.

:::tip[Keep the v3 methods]
Set `<MockolateDisableUnionParameters>true</MockolateDisableUnionParameters>` in the project file to keep the setup and verify methods of v3 with C# 15, e.g. to retarget to .NET 11 first and switch to the new methods later.
:::

## Changes the compiler does not catch

These changes compile unchanged with C# 15, but an existing test may now check something different than before:

- **`null` for an optional value type parameter.** In Mockolate 4.0 to 4.2, `null` and `default` for a non-nullable value type parameter with a declared default value matched `default(T)`, not the declared default. Since 4.3, they stand for the declared default value, as a left-out argument does; see [optional parameters and `null`](#optional-parameters-and-null).
- **Delegate parameters.** For a parameter whose type is a delegate, a lambda is matched as a value, not as a predicate. For an `object` parameter, a lambda literal is a predicate, while a delegate stored in a variable is a value.

See [union parameter semantics](../06-parameter-matching.md#union-parameters-c-15).

## Mockolate0001 reports more verifications

[Mockolate0001](../10-analyzers.md#mockolate0001) now also reports an unused verification with only values, such as `Verify.Dispense("Dark", 1)`, and one without parameters, such as `Verify.Restock()`. Such a statement asserts nothing, so a build that treats warnings as errors fails where it was silently passing before. The included code fix adds the `.AtLeastOnce()` count assertion.

## Union parameters (C# 15)

When the test project compiles with C# 15, every value-capable parameter of a setup or verify method takes a value or an `It` matcher, and an overload takes a predicate:

```diff
- dispenser.Mock.Setup.Dispense(It.Satisfies<string>(type => type.StartsWith("D")), It.IsAny<int>()).Returns(true);
+ dispenser.Mock.Setup.Dispense(type => type.StartsWith("D"), It.IsAny<int>()).Returns(true);
```

`It.Satisfies` keeps working. Overloaded methods, generic methods, `params` methods, members with custom ref struct parameters and some indexers keep the methods of v3; see [union parameters](../06-parameter-matching.md#union-parameters-c-15) for the complete list.

### Arguments that need an explicit type

A union-typed parameter does not pass its type on to the argument, so a collection expression, a target-typed `new(…)` or a value that relies on a user-defined implicit conversion no longer compiles (CS1503, CS1729 or CS9174). The [included code fix](../10-analyzers.md#explicit-types-for-union-parameters) adds the type:

```diff
- timer.Mock.Setup.Wait(new(0, 0, 5));
+ timer.Mock.Setup.Wait(new TimeSpan(0, 0, 5));
```

You can also name the type in a matcher, e.g. `It.Is<TimeSpan>(new(0, 0, 5))`.

### Attributes

The generated `ParameterArg<T>` type relies on `UnionAttribute`, `OverloadResolutionPriorityAttribute` and `CallerArgumentExpressionAttribute`, and Mockolate declares those the compilation lacks. If another generator such as PolySharp declares them too, set `<MockolateUnionAttributePolyfills>false</MockolateUnionAttributePolyfills>`. See [union parameters](../06-parameter-matching.md#union-parameters-c-15).

## MockBehavior

- **`with { DefaultValue = … }`:** `DefaultValue` can no longer be set with a `with` expression, because that silently dropped the factories registered with `WithDefaultValueFor`. Use `.WithDefaultValueGenerator(…)` instead; it keeps the factories in any order. The other flags still support `with { … }`.
- **`MockBehaviorExtensions`:** `SkippingBaseClass`, `ThrowingWhenNotSetup`, `SkippingInteractionRecording` and `WithDefaultValueFor<T>` are now instance methods of `MockBehavior` and the static class is removed. Calls like `MockBehavior.Default.SkippingBaseClass()` compile unchanged; only calls through the class name, e.g. `MockBehaviorExtensions.SkippingBaseClass(behavior)`, need to change.

## Removed APIs

- **`IMockBehaviorInitializer`:** the empty marker interface in the `Mockolate.Behavior` namespace was never used by Mockolate and is removed. Remove any implementation of it; it had no effect.
- **`toString` parameter of `It.IsNull<T>()` and `It.IsNotNull<T>()`:** the optional parameter only replaced the matcher's description in failure messages and is removed. Remove the argument; failure messages show `It.IsNull<T>()` or `It.IsNotNull<T>()`.
- **Infrastructure for generated code:** `MockRegistry`, `FastMockInteractions`, the `Fast*Buffer` types, `Callbacks<T>` and the other types that only generated code calls moved to the `Mockolate.Internals` namespace, and members that generated code does not need are no longer public. `It.IsValue` is removed. These types have no compatibility guarantee; use `sut.Mock` instead. If you access `IMock.MockRegistry`, add `using Mockolate.Internals;`.

## New in v4

These additions need no change in your code.

- **.NET 11:** Mockolate targets `net11.0`.
- **Predicates as arguments:** with C# 15, setup and verify methods take a predicate directly, see [union parameters](#union-parameters-c-15).
- **Extern aliases:** types from a reference with an extern alias can be mocked.

## Upgrade from 4.2 to 4.3

Most tests compile unchanged with Mockolate 4.3, but some defaults changed, a few rarely used APIs changed or were removed, and the generated mocks must be recompiled. To upgrade:

1. Update Mockolate to 4.3 in every project and [recompile the assemblies with mocks](#recompile-assemblies-with-mocks).
2. Fix the new [analyzer warnings](#analyzer-warnings) and the [API changes](#api-changes), if your code uses one of them.
3. Run your tests and check the failures against the [behavior changes](#behavior-changes).

### Recompile assemblies with mocks

The generated mocks call types in `Mockolate.Internals`, which have no compatibility guarantee, and 4.3 renamed some of them, e.g. `FastMockInteractions` to `MockInteractions`. A mock compiled against 4.2 therefore fails at runtime with 4.3. If a shared library or test helper assembly contains generated mocks, recompile it against 4.3, and use the same Mockolate version in all projects.

### Behavior changes

These changes compile unchanged, but an existing test may now behave differently:

- **Auto-mocking is on by default.** Without a setup, a member that returns an interface outside the `System`, `Microsoft` and `Windows` namespaces (except `System.IO.Abstractions`) returns a mock of it instead of `null`, also inside a `Task<T>`, a `ValueTask<T>` or a tuple. Mockolate also generates mocks for the returned interfaces, which can add much code for large SDKs. Turn it off per mock with `MockBehavior.Default.SkippingAutoMocking()` or per project with `<MockolateDisableAutoMocking>true</MockolateDisableAutoMocking>`, or exclude namespaces with `MockolateAutoMockingExcludedNamespaces`. See [auto-mocking](../03-create-mocks.md#auto-mocking).
- **More default values.** Without a setup, a `Func<T, T>` returns its argument, an `Action<T>` does nothing, an `IAsyncEnumerable<T>` is empty and a `Tuple<…>` holds default values, where 4.2 returned `null`. An indexer returns the same default value as a property of its type, e.g. an empty collection or a completed task, instead of `null`. A `WithDefaultValueFor` factory that matches a value tuple type now provides the whole tuple. See [default values](../03-create-mocks.md#default-values).
- **Overrides of abstract members.** When the mocked class overrides an abstract member of its base class, the class mock now calls the override like any other virtual member, unless a setup or `SkippingBaseClass()` says otherwise. 4.2 returned the default value.
- **`Equals` of a mock.** Without a setup, `Equals(object)` returns `true` for the mock itself, so mocks work as keys of dictionaries and sets. Strict mocks still throw.
- **`Initialize<T>`.** Repeated `Initialize<T>` calls for the same mocked type combine: the setups run in call order, before the setups passed to `CreateMock`, so for the same member the later setup wins. 4.2 applied only one of them. `Implementing<T>()` now also applies the `Initialize<T>` setups of the behavior to the added interface. See [initialize mocks of a type](../03-create-mocks.md#initialize-mocks-of-a-type).
- **`UseConstructorParametersFor<T>`.** When you call it more than once for the same type, the latest call wins. 4.2 could pick an older one.
- **`[ActivatorUtilitiesConstructor]`.** `CreateMock()` on a class with a parameterless constructor and a constructor marked with this attribute now fills the marked constructor with mocks, like `ActivatorUtilities` does, and throws a `MockException` when a parameter gets no value. 4.2 called the parameterless constructor. See [create the class under test with mocks](../03-create-mocks.md#create-the-class-under-test-with-mocks).
- **Logger mocks.** Mocks of `ILogger`, `ILogger<T>` and `ILoggerFactory` return `true` from `IsEnabled` and a scope from `BeginScope` without a setup, also with `ThrowingWhenNotSetup()`, so the code under test now reaches `Log`. A logger factory mock returns a logger mock from `CreateLogger`. `VerifyThatAllInteractionsAreVerified()` ignores these calls. To get the 4.2 behavior, set `<MockolateDisableLoggingSupport>true</MockolateDisableLoggingSupport>`. See [logging](../09-special-types/03-logging.md).
- **Memory cache mocks.** A mock of `IMemoryCache` behaves like a cache: `Set(…)` and `GetOrCreate(…)` store an entry, and `Get(…)` and `TryGetValue(…)` read it. A strict mock only throws on a read without a setup and without a stored entry. To get the 4.2 behavior, set `<MockolateDisableMemoryCacheSupport>true</MockolateDisableMemoryCacheSupport>`. See [memory cache](../09-special-types/04-memory-cache.md).
- **`params` delegates.** A matcher for an element of a `params object[]` array of a delegate now matches element by element, as for methods; in 4.2 it was compared as a value and matched nothing.
- **Failure messages.** Failure messages and the `ToString()` of recorded interactions quote strings and format values with the invariant culture, e.g. `Charge("Alice", 4.5)`, where 4.2 printed `Charge(Alice, 4,5)` under a culture with a decimal comma. They also list the values of a `params` array instead of its type, and show generic methods as `Accept<string>("a")`. Update tests that compare such a text.

#### Optional parameters and `null`

An explicit `null` or `default` for an optional parameter or indexer key now always means its declared default value, as a left-out argument does, in setups and verifications, with and without union parameters, and on every target framework. Use `It.IsNull<T>()` to match a `null` argument:

```csharp
public interface IChocolateShelf
{
    bool Restock(string type, int amount = 10, string? flavor = "Dark");
}

shelf.Mock.Setup.Restock(It.IsAny<string>(), null).Returns(true); // amount 10, flavor "Dark"
await That(shelf.Mock.Verify.Restock("Dark", 10, It.IsNull<string>())).Once(); // flavor null
```

In 4.2, these matched something else:

- With union parameters (C# 15), `null` or `default` for an optional parameter matched `default(T)`.
- `null` for an optional indexer key matched `default(T)`.
- A nullable variable that is `null`, passed for an optional parameter to a setup or verification with only values, matched `null`.
- A lone `null` for a method whose first parameter is optional, e.g. `Setup.Restock(null)` for `bool Restock(int amount = 10)`, matched every call or `default(T)`. Use `Match.AnyParameters()` to match every call.

Without union parameters, a `null` for a parameter of a non-nullable value type that is not optional, next to matchers, matched nothing in setups and indexer verifications. It now matches the default value of the type, e.g. `0`, and [Mockolate0017](../10-analyzers.md#mockolate0017) reports it.

See [optional parameters](../06-parameter-matching.md#optional-parameters).

### Analyzer warnings

These warnings can report existing code and fail a build that treats warnings as errors:

- [Mockolate0003](../10-analyzers.md#mockolate0003) now also reports unsupported ref struct members of interfaces added with `Implementing<T>()`, and methods that return a type parameter that allows ref structs.
- [Mockolate0006](../10-analyzers.md#mockolate0006) (new): a lone `null` or `default` that matches any parameters instead of a `null` argument. The included code fix replaces it with `Match.AnyParameters()`.
- [Mockolate0007](../10-analyzers.md#mockolate0007) (new): a matcher that is compared as a value, e.g. `It.IsAny<int>()` for an `object` parameter.
- [Mockolate0017](../10-analyzers.md#mockolate0017) (new): a `null` literal for a parameter of a non-nullable value type that is not optional, which matches the default value of the type, and a `default` literal for an optional value type parameter whose declared default value differs from `default(T)`.

The other new rules, Mockolate0005 and Mockolate0010 to Mockolate0016, only report the use of features that are new in 4.3.

### API changes

These changes only affect code that uses the changed members or spellings:

- **`HttpClient` verifications.** `GetAsync`, `PostAsync`, `PutAsync`, `PatchAsync` and `DeleteAsync` on `httpClient.Mock.Verify` return a `VerificationResult<TVerify>` of the verify facade instead of a `VerificationResult<HttpClient>`, so that `Then` can chain further verifications. Calls compile unchanged, but code that names the result type has to change, and assemblies that call these methods have to be [recompiled](#recompile-assemblies-with-mocks):

  ```diff
  - VerificationResult<HttpClient> result = httpClient.Mock.Verify.GetAsync(It.Matches("*chocolate*"));
  + VerificationResult<Mock.IMockVerifyForHttpClient> result = httpClient.Mock.Verify.GetAsync(It.Matches("*chocolate*"));
  ```

- **`.AnyParameters()` on generic methods.** After a `null`, a `default` or a matcher for a parameter typed with a type parameter or for a `params T[]` array, e.g. `Setup.Sum<object>(1, null).AnyParameters()`, `.AnyParameters()` no longer compiles. Pass `Match.AnyParameters()` as the argument instead. A lone `default` before such an array, e.g. `Setup.Sum<object>(default)`, now stands for that argument instead of any parameters.
- **`null` for a `params` array of a delegate.** A `null` literal for the array next to a matcher or another `null`, e.g. `Setup(It.IsAny<int>(), null)` on `delegate int Logger(int level, params object[] args)`, no longer compiles (CS0121). Use `It.IsNull<object[]>()` instead.
- **`IndexerSetup.GetResult`.** The overload `GetResult<TResult>(IndexerAccess, MockBehavior)` is removed. A class that derives from `IndexerSetup` has to implement the new abstract overload with a `Func<MockBehavior, TResult>` default value generator instead, and callers pass such a generator.
- **`IMethodMatch`.** The interface was no longer used and is removed. Remove its implementations.
- **`ConcurrentQueue<T>.Clear()`.** The `netstandard2.0` build of Mockolate, which .NET Framework projects use, added this extension method to `System.Collections.Concurrent`. It is removed; empty the queue with a `TryDequeue` loop instead.

### Build properties

4.3 adds `MockolateDisableAutoMocking`, `MockolateDisableLoggingSupport`, `MockolateDisableMemoryCacheSupport` and `MockolateDisableTestFrameworkIntegration`, which skips the generated `[AutoMockArguments]` attribute, next to `MockolateDisableUnionParameters`. Each turns a feature off with `true`. If you used a 4.3 pre-release, rename `MockolateSkipAutoMocking` to `MockolateDisableAutoMocking` and replace `<MockolateTestFrameworkIntegration>false</MockolateTestFrameworkIntegration>` with `<MockolateDisableTestFrameworkIntegration>true</MockolateDisableTestFrameworkIntegration>`; the old names have no effect, and the build warns about them.

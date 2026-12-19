# Project Structure

## Layout

| Folder | Content |
|---|---|
| `Source/` | The shipped projects |
| `Tests/` | Test projects and the AOT smoke test app |
| `Benchmarks/` | BenchmarkDotNet comparison with other mocking libraries |
| `Pipeline/` | Fallout build (`Build.csproj`) and the benchmark report generator |
| `Docs/pages/` | User docs published to https://docs.testably.org/Mockolate/ |
| `Docs/agents/` | Guides for contributors and agents: design goals, conventions, workflows and this page |
| `.github/` | CI workflows, Dependabot and Mergify configuration |

## Source Projects

Only the `Mockolate` package is published. It carries the generator, analyzers and code fixers in `analyzers/dotnet/cs`.

### `Source/Mockolate`

The runtime library (`netstandard2.0`, `net8.0`, `net10.0`, `net11.0`).

| Location | Responsibility |
|---|---|
| `MockBehavior.cs` | Loose or strict behavior, default values, base class handling, constructor parameters |
| `Setup/` | Method, property, indexer and event setups, callbacks, ref struct setups |
| `Interactions/` | Recorded interactions |
| `Verify/` | Verification results and count sources |
| `It*.cs`, `Match*.cs`, `Parameters/` | Parameter matchers (`It.IsAny<T>()`, `It.Is(...)`, `It.Matches(...)`, ...) |
| `Monitor/` | `MockMonitor` for interactions within a scope |
| `Web/` | `HttpClient` support: setups, verifications and `It` extensions for requests and content |
| `Exceptions/` | `MockException`, `MockNotSetupException`, `MockVerificationException`, `MockVerificationTimeoutException` |
| `Internals/` | Infrastructure that generated code calls (`MockRegistry`, the per-mock store that generated mocks delegate every member access to; `MockInteractions` and the `*Records` types, the allocation-sensitive recording path; `Callbacks<T>`, `Matchers`, ...), helpers and polyfills for older frameworks |

### `Source/Mockolate.ArityGenerator`

An `IIncrementalGenerator` (`TemplateGenerator.cs`, `netstandard2.0`) that only `Source/Mockolate` uses at build time; it is not packaged.

- It emits the types and members of the library that exist once per number of parameters, for one to four parameters, from one template each in `Templates/`. `Arity.cs` provides the per-arity names and lists, `Template.cs` the file header, usings and namespace.
- Partial classes keep their attributes and docs in the hand-written part (`SetupExtensions`, `ReturnsThrowsAsyncExtensions`, `MockRegistry`, `TypeArguments`).
- Build `Source/Mockolate` with `-p:EmitCompilerGeneratedFiles=true` to inspect the output under `obj/<configuration>/<framework>/generated`.

### `Source/Mockolate.SourceGenerators`

An `IIncrementalGenerator` (`MockGenerator.cs`, `netstandard2.0`).

- It always emits `Mock.g.cs`, which declares `CreateMock` in a C# 14 extension block.
- It finds `CreateMock()` invocations in the global `Mockolate` namespace (`MockGeneratorHelpers.cs`), including chained `.Implementing<T>()` calls, and emits one `Mock.<Name>.g.cs` per mocked type or type combination.
- Shared files depend on what the mocks need: `MethodSetups.g.cs`, `IndexerSetups.g.cs`, `ActionFunc.g.cs`, `ReturnsThrowsAsyncExtensions.g.cs`, `RefStructMethodSetups.g.cs`, `MockBehaviorExtensions.g.cs`, `Mock.AsExtensions.g.cs`.
- `Entities/` holds the equatable model extracted from symbols (`Class`, `Method`, `Property`, `Event`, `EquatableArray`, ...); `Internals/EntityCache.cs` deduplicates it per compilation.
- `Sources/` turns the model into C# with `StringBuilder`.
- Output depends on the consumer's compilation, for example whether `OverloadResolutionPriorityAttribute` exists.
- Union mode (`SourceTemplates.MockClass.Unions.cs`): with C# 15 (unless `MockolateDisableUnionParameters` is `true`) the setup and verify overloads take `ParameterArg<T>?` or `Func<T, bool>` per parameter instead of the classic matcher and value set; below that the output is unchanged.

### `Source/Mockolate.Analyzers` and `Source/Mockolate.Analyzers.CodeFixers`

`netstandard2.0`, compiled against `MinimumRoslynVersion`.

| Rule | Analyzer | Meaning |
|---|---|---|
| `Mockolate0001` | `UseVerificationAnalyzer` | A verification result must be used (code fix: `UseVerificationCodeFixProvider`) |
| `Mockolate0002` | `MockabilityAnalyzer` | The type passed to `CreateMock()` or `Implementing<T>()` must be mockable |
| `Mockolate0003` | `MockabilityAnalyzer` | A ref struct is used in a shape without setup surface, or the compilation lacks .NET 9 or C# 13 (descriptor declared in the analyzer instead of `Rules.cs` to avoid RS2002) |
| `Mockolate1001`, `Mockolate1002` | `UnusedParameterSuppressor` | Suppresses IDE0060 and xUnit1026 for an unused `[AsDefault]` parameter, or a `[ValueFrom]` or value provider parameter without `[NotShared]`, of a test with a mock data source attribute |

## How the Pieces Connect

```
User code:     IFoo sut = IFoo.CreateMock();
               sut.Mock.Setup.Bar(It.IsAny<int>()).Returns(42);
               sut.Bar(1);
               sut.Mock.Verify.Bar(It.IsAny<int>()).Once();

Compile time:  generator  -> Mock.IFoo.g.cs implements IFoo and routes every member to MockRegistry
               analyzers  -> IFoo is mockable, the verification result is used

Run time:      member call -> recorded in MockRegistry, answered by the matching setup or the behavior
               Verify      -> counts the matching recorded interactions
```

Besides `Setup` and `Verify`, `sut.Mock` offers `Raise` (events), `As<T>()` (other implemented interfaces), `InScenario` and `TransitionTo` (scenarios), `Monitor()`, `VerifySetup` and `ClearAllInteractions()`.

## Test Projects

| Project | Purpose |
|---|---|
| `Tests/Mockolate.Tests` | Tests through generated mocks, in folders by user-facing concept (see [Conventions](conventions.md#where-a-test-belongs)). `GeneratorCoverage/` holds the types that exercise generator special cases |
| `Tests/Mockolate.Internal.Tests` | Tests of `internal` types and members (`InternalsVisibleTo`) and of the `Mockolate.Internals` namespace, in folders that mirror `Source/Mockolate`; it sets `MockolateDisableAutoMocking`, because its auto-mock factory tests expect `MockBehavior.Default` without auto-mocks |
| `Tests/Mockolate.SourceGenerators.Tests` | Generator tests on in-memory compilations: emitted code, special cases, classic and union mode, auto-mocking, equality tests of the pipeline models and the output snapshots in `Snapshot/` |
| `Tests/Mockolate.TestHelpers` | Common domain types (`IChocolateDispenser`, ...) that the test projects share; it holds no tests and does not reference the generator, so each test project generates its own mocks |
| `Tests/Mockolate.Analyzers.Tests` | Analyzer and code fix tests with `Microsoft.CodeAnalysis.Testing` verifiers in `Verifiers/` |
| `Tests/Mockolate.Api.Tests` | Public API snapshots per target framework |
| `Tests/Mockolate.ExampleTests` | Realistic usage examples (file system, Azure SDK clients) |
| `Tests/Frameworks` | Tests of the generated `[AutoMockArguments]` attribute, one project per test framework (`Mockolate.TUnit.Tests`, `Mockolate.Xunit.Tests`, `Mockolate.Xunit2.Tests`, `Mockolate.NUnit.Tests`, `Mockolate.MSTest.Tests`), which share the types under test in `Mockolate.Frameworks.TestHelpers`. Their `Directory.Build.props` adds the shared references and usings to the shared test props; a project that runs on another test framework than TUnit sets `UseTUnit` to false and only references the packages of its own test framework |
| `Tests/Build.Tests` | Tests for `Pipeline/BenchmarkReport.cs`, which it compiles in |
| `Tests/Aot/Mockolate.AotCompatibility.TestApp` | Native AOT publish smoke test |

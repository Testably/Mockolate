using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace Mockolate.SourceGenerators.Tests.Modes;

public sealed class DisabledAdapterTests
{
	private const string LoggingAndCacheMocks = """
	                                            #pragma warning disable CS9113
	                                            using Microsoft.Extensions.Caching.Memory;
	                                            using Microsoft.Extensions.Logging;
	                                            using Mockolate;

	                                            namespace MyCode
	                                            {
	                                                public class Svc(IMemoryCache cache, ILogger<Svc> logger);

	                                                public class Program
	                                                {
	                                                    public static void Main(string[] args)
	                                                    {
	                                                        _ = ILogger.CreateMock();
	                                                        _ = ILogger<Program>.CreateMock();
	                                                        _ = ILoggerFactory.CreateMock();
	                                                        _ = IMemoryCache.CreateMock();
	                                                        _ = Svc.CreateMock();
	                                                    }
	                                                }
	                                            }
	                                            """;

	[Test]
	public async Task WithoutProperties_ShouldGenerateTheDedicatedMocks()
	{
		GeneratorResult result = Run(new Dictionary<string, string>());

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Logging.g.cs").And.ContainsKey("Caching.g.cs");
		await That(result.Sources["Mock.ILogger.g.cs"]).Contains("global::Mockolate.MockolateLogging");
		await That(result.Sources["Mock.IMemoryCache.g.cs"]).Contains("global::Mockolate.MockolateCaching");
	}

	[Test]
	public async Task WithDisabledLoggingSupport_ShouldMockLoggersLikeAnyOtherInterface()
	{
		GeneratorResult result = Run(new Dictionary<string, string>
		{
			["build_property.MockolateDisableLoggingSupport"] = "true",
		});

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Logging.g.cs").And
			.ContainsKey("Mock.ILogger.g.cs").And
			.ContainsKey("Mock.ILoggerFactory.g.cs").And
			.ContainsKey("Caching.g.cs");
		await That(result.Sources["Mock.ILogger.g.cs"]).DoesNotContain("MockolateLogging");
		await That(result.Sources["Mock.ILoggerFactory.g.cs"]).DoesNotContain("MockolateLogging");
		await That(result.Sources["Mock.IMemoryCache.g.cs"]).Contains("global::Mockolate.MockolateCaching");
	}

	[Test]
	public async Task WithDisabledMemoryCacheSupport_ShouldMockTheCacheLikeAnyOtherInterface()
	{
		GeneratorResult result = Run(new Dictionary<string, string>
		{
			["build_property.MockolateDisableMemoryCacheSupport"] = "true",
		});

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Caching.g.cs").And
			.ContainsKey("Mock.IMemoryCache.g.cs").And
			.ContainsKey("Logging.g.cs");
		await That(result.Sources["Mock.IMemoryCache.g.cs"]).DoesNotContain("MockolateCaching");
		await That(result.Sources["Mock.ILogger.g.cs"]).Contains("global::Mockolate.MockolateLogging");
	}

	[Test]
	public async Task WithBothDisabled_ShouldStillFillTheConstructorDependencies()
	{
		GeneratorResult result = Run(new Dictionary<string, string>
		{
			["build_property.MockolateDisableLoggingSupport"] = "true",
			["build_property.MockolateDisableMemoryCacheSupport"] = "true",
		});

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Logging.g.cs").And.DoesNotContainKey("Caching.g.cs");
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("global::Microsoft.Extensions.Caching.Memory.IMemoryCache d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::Microsoft.Extensions.Caching.Memory.IMemoryCache.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task WithMSBuildProperties_ShouldReachTheGenerator()
	{
		Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
			<PropertyGroup>
				<MockolateDisableLoggingSupport>true</MockolateDisableLoggingSupport>
				<MockolateDisableMemoryCacheSupport>true</MockolateDisableMemoryCacheSupport>
			</PropertyGroup>
			""");

		GeneratorResult result = Run(options);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Logging.g.cs").And.DoesNotContainKey("Caching.g.cs")
			.Because("the package must make both properties visible to the compiler");
	}

	[Test]
	[Arguments("", true)]
	[Arguments("false", true)]
	[Arguments(" True ", false)]
	public async Task WithDisabledLoggingSupportValue_ShouldOnlyDisableForTrue(string value, bool expectLogging)
	{
		GeneratorResult result = Run(new Dictionary<string, string>
		{
			["build_property.MockolateDisableLoggingSupport"] = value,
			["build_property.MockolateDisableMemoryCacheSupport"] = value,
		});

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources.ContainsKey("Logging.g.cs")).IsEqualTo(expectLogging);
		await That(result.Sources.ContainsKey("Caching.g.cs")).IsEqualTo(expectLogging);
	}

	[Test]
	[Arguments(false, false)]
	[Arguments(true, false)]
	[Arguments(false, true)]
	[Arguments(true, true)]
	public async Task WithClassMocksAndAdditionalImplementations_ShouldCompile(bool loggingDisabled,
		bool cacheDisabled)
	{
		GeneratorResult result = Generator.Run([
			"""
			#nullable enable
			#pragma warning disable CS9113
			using System;
			using Microsoft.Extensions.Caching.Memory;
			using Microsoft.Extensions.Logging;
			using Mockolate;

			namespace MyCode
			{
			    public abstract class MyLogger : ILogger
			    {
			        public abstract IDisposable? BeginScope<TState>(TState state) where TState : notnull;
			        public abstract bool IsEnabled(LogLevel logLevel);
			        public abstract void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter);
			    }

			    public abstract class MyCache : IMemoryCache
			    {
			        public abstract ICacheEntry CreateEntry(object key);
			        public abstract void Dispose();
			        public abstract void Remove(object key);
			        public abstract bool TryGetValue(object key, out object? value);
			    }

			    public interface IHidingLogger : ILogger
			    {
			        new bool IsEnabled(LogLevel logLevel);
			    }

			    public interface IHidingCache : IMemoryCache
			    {
			        new void Remove(object key);
			    }

			    public interface IFoo
			    {
			        void Bar();
			    }

			    public class Svc(IMemoryCache cache, ILogger<Svc> logger, ILoggerFactory factory, ILogger plain);

			    public class Program
			    {
			        public static void Main(string[] args)
			        {
			            _ = MyLogger.CreateMock();
			            _ = MyCache.CreateMock();
			            _ = IHidingLogger.CreateMock();
			            _ = IHidingCache.CreateMock();
			            _ = IFoo.CreateMock().Implementing<ILogger>().Implementing<IMemoryCache>();
			            _ = IMemoryCache.CreateMock().Implementing<ILoggerFactory>();
			            _ = MyCache.CreateMock().Implementing<ILogger>();
			            _ = Svc.CreateMock();
			        }
			    }
			}
			""",
		], [], LanguageVersion.CSharp14, new Dictionary<string, string>
		{
			["build_property.MockolateDisableLoggingSupport"] = loggingDisabled ? "true" : "false",
			["build_property.MockolateDisableMemoryCacheSupport"] = cacheDisabled ? "true" : "false",
		}, typeof(IMemoryCache), typeof(IChangeToken), typeof(ILoggerFactory));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources.ContainsKey("Logging.g.cs")).IsEqualTo(!loggingDisabled);
		await That(result.Sources.ContainsKey("Caching.g.cs")).IsEqualTo(!cacheDisabled);
		await That(result.Sources.Where(source => source.Key.StartsWith("Mock.", StringComparison.Ordinal))
				.Any(source => source.Value.Contains("global::Mockolate.MockolateLogging", StringComparison.Ordinal)))
			.IsEqualTo(!loggingDisabled);
		await That(result.Sources.Where(source => source.Key.StartsWith("Mock.", StringComparison.Ordinal))
				.Any(source => source.Value.Contains("global::Mockolate.MockolateCaching", StringComparison.Ordinal)))
			.IsEqualTo(!cacheDisabled);
	}

	[Test]
	public async Task WhenTheBuildPropertyChanges_ShouldGenerateTheMocksAgain()
	{
		CSharpParseOptions parseOptions = new(LanguageVersion.CSharp14);
		CSharpCompilation compilation = CSharpCompilation.Create("TestAssembly",
			[CSharpSyntaxTree.ParseText(LoggingAndCacheMocks, parseOptions),],
			Generator.GetReferences([typeof(IMemoryCache), typeof(IChangeToken), typeof(ILoggerFactory),]),
			new CSharpCompilationOptions(OutputKind.ConsoleApplication));
		Dictionary<string, string> enabled = new();
		Dictionary<string, string> disabled = new()
		{
			["build_property.MockolateDisableLoggingSupport"] = "true",
		};
		GeneratorDriver driver = CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], [],
			parseOptions, new TestAnalyzerConfigOptionsProvider(enabled),
			new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

		driver = driver.RunGenerators(compilation);
		Dictionary<string, string> first = GetSources(driver);
		driver = driver.WithUpdatedAnalyzerConfigOptions(new TestAnalyzerConfigOptionsProvider(disabled))
			.RunGenerators(compilation);
		Dictionary<string, string> withoutLogging = GetSources(driver);
		driver = driver.WithUpdatedAnalyzerConfigOptions(new TestAnalyzerConfigOptionsProvider(enabled))
			.RunGenerators(compilation);
		Dictionary<string, string> again = GetSources(driver);
		driver = driver.RunGenerators(compilation);
		ImmutableArray<IncrementalStepRunReason> reasons = [
			..driver.GetRunResult().Results.Single().TrackedOutputSteps
				.SelectMany(step => step.Value)
				.SelectMany(run => run.Outputs)
				.Select(output => output.Reason),
		];

		await That(withoutLogging).DoesNotContainKey("Logging.g.cs");
		await That(withoutLogging["Mock.ILogger.g.cs"]).DoesNotContain("MockolateLogging");
		await That(again.Keys).IsEqualTo(first.Keys).InAnyOrder();
		await That(again.Keys.Where(key => !string.Equals(again[key], first[key], StringComparison.Ordinal)))
			.IsEmpty();
		await That(reasons).IsNotEmpty().And
			.All().Satisfy(reason => reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged);

		static Dictionary<string, string> GetSources(GeneratorDriver driver)
			=> driver.GetRunResult().Results
				.SelectMany(result => result.GeneratedSources)
				.ToDictionary(source => source.HintName, source => source.SourceText.ToString());
	}

	[Test]
	[Arguments(false, false, "True, False")]
	[Arguments(true, false, "False, False")]
	[Arguments(false, true, "True, True")]
	[Arguments(true, true, "False, True")]
	public async Task Mocks_ShouldOnlyBehaveLikeLoggersAndCachesWithTheirSupport(bool loggingDisabled,
		bool cacheDisabled, string expected)
	{
		Assembly assembly = Generator.CompileAndLoad("""
		                                             using Microsoft.Extensions.Caching.Memory;
		                                             using Microsoft.Extensions.Logging;
		                                             using Mockolate;

		                                             namespace MyCode;

		                                             public static class Scenarios
		                                             {
		                                                 public static string Run()
		                                                 {
		                                                     ILogger logger = ILogger.CreateMock();
		                                                     IMemoryCache cache = IMemoryCache.CreateMock();
		                                                     return $"{logger.IsEnabled(LogLevel.Information)}, {cache.CreateEntry("key") is null}";
		                                                 }
		                                             }
		                                             """, LanguageVersion.CSharp14,
			new Dictionary<string, string>
			{
				["build_property.MockolateDisableLoggingSupport"] = loggingDisabled ? "true" : "false",
				["build_property.MockolateDisableMemoryCacheSupport"] = cacheDisabled ? "true" : "false",
			},
			typeof(IMemoryCache), typeof(IChangeToken), typeof(ILogger));

		string result = (string)assembly.GetType("MyCode.Scenarios")!.GetMethod("Run")!.Invoke(null, null)!;

		await That(result).IsEqualTo(expected);
	}

	private static GeneratorResult Run(IReadOnlyDictionary<string, string> globalOptions)
		=> Generator.Run([LoggingAndCacheMocks,], [], LanguageVersion.CSharp14, globalOptions,
			typeof(IMemoryCache), typeof(IChangeToken), typeof(ILoggerFactory));
}

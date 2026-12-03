using System.Collections.Generic;
using System.Reflection;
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
			.Contains("global::Microsoft.Extensions.Caching.Memory.IMemoryCache d1 = global::Microsoft.Extensions.Caching.Memory.IMemoryCache.CreateMock(mockRegistry.Behavior);");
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
	[Arguments(false, "True, False")]
	[Arguments(true, "False, True")]
	public async Task Mocks_ShouldOnlyBehaveLikeLoggersAndCachesWithTheirSupport(bool disabled, string expected)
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
				["build_property.MockolateDisableLoggingSupport"] = disabled ? "true" : "false",
				["build_property.MockolateDisableMemoryCacheSupport"] = disabled ? "true" : "false",
			},
			typeof(IMemoryCache), typeof(IChangeToken), typeof(ILogger));

		string result = (string)assembly.GetType("MyCode.Scenarios")!.GetMethod("Run")!.Invoke(null, null)!;

		await That(result).IsEqualTo(expected);
	}

	private static GeneratorResult Run(IReadOnlyDictionary<string, string> globalOptions)
		=> Generator.Run([LoggingAndCacheMocks,], [], LanguageVersion.CSharp14, globalOptions,
			typeof(IMemoryCache), typeof(IChangeToken), typeof(ILoggerFactory));
}

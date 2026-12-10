using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Text;
using Mockolate.Analyzers;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Tests.Modes;

/// <summary>
///     The dedicated mocks of <c>IMemoryCache</c>, <c>ILogger</c> and <c>ILoggerFactory</c> only apply when the referenced
///     package has the shape that their generated code relies on, and only bind the members with the expected
///     signatures. The packages are stubs of other versions in an assembly with the name of the package.
/// </summary>
public sealed class AdapterShapeTests
{
	private const string CacheProgram = """
	                                    #pragma warning disable CS9113
	                                    using Microsoft.Extensions.Caching.Memory;
	                                    using Mockolate;

	                                    namespace MyCode
	                                    {
	                                        public interface IFoo
	                                        {
	                                            void Bar();
	                                        }

	                                        public class Svc(IMemoryCache cache);

	                                        public class Program
	                                        {
	                                            public static void Main(string[] args)
	                                            {
	                                                _ = IMemoryCache.CreateMock();
	                                                _ = IFoo.CreateMock().Implementing<IMemoryCache>();
	                                                _ = Svc.CreateMock();
	                                            }
	                                        }
	                                    }
	                                    """;

	[Test]
	public async Task MemoryCache_WithTheExpectedShape_ShouldGenerateTheCacheMock()
	{
		Output output = await Run(CachingPackage(), CacheProgram);

		await That(output.Diagnostics).IsEmpty();
		await That(output.AnalyzerDiagnostics).IsEmpty();
		await That(output.Sources).ContainsKey("Caching.g.cs");
		await That(output.Sources["Mock.IMemoryCache.g.cs"]).Contains("global::Mockolate.MockolateCaching.Remove(");
	}

	[Test]
	public async Task MemoryCache_WithoutSizeOfAnOlderVersion_ShouldMockTheCacheLikeAnyOtherInterface()
	{
		Output output = await Run(CachingPackage(withSize: false), CacheProgram);

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).DoesNotContainKey("Caching.g.cs").And.ContainsKey("Mock.IMemoryCache.g.cs");
		await That(output.Sources.Values).All().Satisfy(source => !source.Contains("MockolateCaching"));
		await That(output.AnalyzerDiagnostics).IsEqualTo([
			"Mockolate0018 (Info) at 18:30: The dedicated mock of 'IMemoryCache' is skipped, because the referenced 'Microsoft.Extensions.Caching.Abstractions 1.1.2.0' has an unexpected shape, so it is mocked like any other type",
			"Mockolate0018 (Info) at 19:35: The dedicated mock of 'IMemoryCache' is skipped, because the referenced 'Microsoft.Extensions.Caching.Abstractions 1.1.2.0' has an unexpected shape, so it is mocked like any other type",
		]);
	}

	[Test]
	[Arguments("bool IsExpired { get; }")]
	[Arguments("void Expire();")]
	[Arguments("event System.EventHandler Expired;")]
	public async Task MemoryCache_WithAnAdditionalCacheEntryMember_ShouldMockTheCacheLikeAnyOtherInterface(
		string member)
	{
		Output output = await Run(CachingPackage(cacheEntryMembers: member), CacheProgram);

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).DoesNotContainKey("Caching.g.cs");
		await That(output.Sources.Values).All().Satisfy(source => !source.Contains("MockolateCaching"));
		await That(output.AnalyzerDiagnostics).HasCount(2).And
			.All().Satisfy(diagnostic => diagnostic.StartsWith("Mockolate0018 (Info)", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("object Key { get; set; }")]
	[Arguments("int Size { get; set; }")]
	public async Task MemoryCache_WithAChangedCacheEntryMember_ShouldMockTheCacheLikeAnyOtherInterface(string member)
	{
		Output output = await Run(CachingPackage(cacheEntryMembers: member, withSize: false, withKey: false, withOptionsSize: true), CacheProgram);

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).DoesNotContainKey("Caching.g.cs");
		await That(output.AnalyzerDiagnostics).HasCount(2);
	}

	[Test]
	[Arguments("void Remove(string key);", "void Remove(object key);")]
	[Arguments("bool TryGetValue(string key, out object value);", "bool TryGetValue(object key, out object value);")]
	[Arguments("ICacheEntry CreateEntry(string key);", "ICacheEntry CreateEntry(object key);")]
	public async Task MemoryCache_WithAChangedSignature_ShouldMockTheCacheLikeAnyOtherInterface(string member,
		string replacedMember)
	{
		Output output = await Run(CachingPackage(memoryCacheMembers: member, replacedMember: replacedMember),
			CacheProgram);

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).DoesNotContainKey("Caching.g.cs");
		await That(output.Sources.Values).All().Satisfy(source => !source.Contains("MockolateCaching"));
		await That(output.AnalyzerDiagnostics).HasCount(2);
	}

	[Test]
	public async Task MemoryCache_WithAdditionalOverloads_ShouldOnlyBindTheMembersWithTheExpectedSignatures()
	{
		Output output = await Run(CachingPackage(memoryCacheMembers: """
		                                                             void Remove(string key);
		                                                             bool TryGetValue(string key, out object value);
		                                                             ICacheEntry CreateEntry(string key);
		                                                             """), CacheProgram);

		await That(output.Diagnostics).IsEmpty();
		await That(output.AnalyzerDiagnostics).IsEmpty();
		await That(output.Sources).ContainsKey("Caching.g.cs");
		string mock = output.Sources["Mock.IMemoryCache.g.cs"];
		await That(Count(mock, "global::Mockolate.MockolateCaching.Remove(this.MockRegistry, key)")).IsEqualTo(1);
		await That(Count(mock, "global::Mockolate.MockolateCaching.CreateEntry(this.MockRegistry, key)")).IsEqualTo(1);
		await That(Count(mock, "global::Mockolate.MockolateCaching.TryGetValue(this.MockRegistry, methodSetup is not null, key, out value)"))
			.IsEqualTo(2).Because("only TryGetValue(object, out object) calls the hook, with and without a wrapped cache");
		await That(mock).Contains("\"TryGetValue\" => global::Mockolate.Mock.IMemoryCache.MemberId_TryGetValue")
			.Because("the cache setups find the member id of the bound overload");
	}

	[Test]
	public async Task MemoryCache_ClassWithAdditionalOverloads_ShouldOnlyBindTheMembersWithTheExpectedSignatures()
	{
		Output output = await Run(CachingPackage(memoryCacheMembers: """
		                                                             void Remove(string key);
		                                                             bool TryGetValue(string key, out object value);
		                                                             """), """
		                                                                   using Microsoft.Extensions.Caching.Memory;
		                                                                   using Mockolate;

		                                                                   namespace MyCode
		                                                                   {
		                                                                       public abstract class MyCache : IMemoryCache
		                                                                       {
		                                                                           public abstract ICacheEntry CreateEntry(object key);
		                                                                           public abstract void Dispose();
		                                                                           public abstract void Remove(object key);
		                                                                           public abstract void Remove(string key);
		                                                                           public abstract bool TryGetValue(object key, out object value);
		                                                                           public abstract bool TryGetValue(string key, out object value);
		                                                                       }

		                                                                       public class Program
		                                                                       {
		                                                                           public static void Main(string[] args)
		                                                                           {
		                                                                               _ = MyCache.CreateMock();
		                                                                           }
		                                                                       }
		                                                                   }
		                                                                   """);

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).ContainsKey("Caching.g.cs");
		string mock = output.Sources["Mock.MyCache.g.cs"];
		await That(Count(mock, "global::Mockolate.MockolateCaching.Remove(this.MockRegistry, key)")).IsEqualTo(1);
		await That(Count(mock, "global::Mockolate.MockolateCaching.TryGetValue(")).IsEqualTo(2);
	}

	[Test]
	public async Task MemoryCache_WithDisabledSupport_ShouldNotReportTheShape()
	{
		Output output = await Run(CachingPackage(withSize: false), CacheProgram,
			new Dictionary<string, string>
			{
				["build_property.MockolateDisableMemoryCacheSupport"] = "true",
			});

		await That(output.Diagnostics).IsEmpty();
		await That(output.AnalyzerDiagnostics).IsEmpty();
	}

	[Test]
	public async Task Logging_WithTheExpectedShape_ShouldGenerateTheLoggingMocks()
	{
		Output output = await Run(LoggingPackage(), LoggingProgram, assemblyName: "Microsoft.Extensions.Logging.Abstractions");

		await That(output.Diagnostics).IsEmpty();
		await That(output.AnalyzerDiagnostics).IsEmpty();
		await That(output.Sources).ContainsKey("Logging.g.cs");
		await That(output.Sources["Mock.ILogger.g.cs"]).Contains("global::Mockolate.MockolateLogging.DispatchLog");
	}

	[Test]
	public async Task LoggingFacadeMembers_ShouldBeTheMembersOfTheGeneratedLoggingExtensions()
	{
		Output output = await Run(LoggingPackage(), LoggingProgram, assemblyName: "Microsoft.Extensions.Logging.Abstractions");

		await That(GetFacadeMembers(output.Sources["Logging.g.cs"], "MockolateLogging", "MockolateLoggerFactoryLogging"))
			.IsEqualTo(AdapterShapes.LoggingFacadeMembers).InAnyOrder()
			.Because("the logging analyzer only binds invocations of these names");
	}

	[Test]
	public async Task MemoryCacheFacadeMembers_ShouldBeTheMembersOfTheGeneratedCachingExtensions()
	{
		Output output = await Run(CachingPackage(), CacheProgram);

		await That(GetFacadeMembers(output.Sources["Caching.g.cs"], "MockolateCaching"))
			.IsEqualTo(AdapterShapes.MemoryCacheFacadeMembers).InAnyOrder()
			.Because("the memory cache analyzer only binds invocations of these names");
	}

	[Test]
	[Arguments("void AddProvider(ILoggerProvider provider, string name);", "")]
	[Arguments("", "void Log(LogLevel logLevel, string message);")]
	public async Task Logging_WithAnUnexpectedShape_ShouldMockLoggersLikeAnyOtherInterface(string factoryMember,
		string loggerMember)
	{
		Output output = await Run(LoggingPackage(factoryMember, loggerMember), LoggingProgram,
			assemblyName: "Microsoft.Extensions.Logging.Abstractions");

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).DoesNotContainKey("Logging.g.cs");
		await That(output.Sources.Values).All().Satisfy(source => !source.Contains("MockolateLogging"));
		await That(output.AnalyzerDiagnostics).HasCount(2).And
			.All().Satisfy(diagnostic => diagnostic.StartsWith("Mockolate0018 (Info)", StringComparison.Ordinal));
	}

	[Test]
	public async Task Logging_WithAnAdditionalLogOverload_ShouldOnlyInterceptTheExpectedSignature()
	{
		Output output = await Run(LoggingPackage(loggerMember: "void Log(LogLevel logLevel, string message);",
				replaceLog: false), LoggingProgram,
			assemblyName: "Microsoft.Extensions.Logging.Abstractions");

		await That(output.Diagnostics).IsEmpty();
		await That(output.AnalyzerDiagnostics).IsEmpty();
		await That(output.Sources).ContainsKey("Logging.g.cs");
		await That(Count(output.Sources["Mock.ILogger.g.cs"], "global::Mockolate.MockolateLogging.DispatchLog(")).IsEqualTo(1);
	}

	[Test]
	[Arguments("string Category { get; }", true)]
	[Arguments("", false)]
	public async Task Logging_WithAnUnexpectedGenericLoggerOrLoggerClass_ShouldMockLoggersLikeAnyOtherInterface(
		string genericLoggerMember, bool withLoggerConstructor)
	{
		Output output = await Run(LoggingPackage(genericLoggerMember: genericLoggerMember,
				withLoggerConstructor: withLoggerConstructor), LoggingProgram,
			assemblyName: "Microsoft.Extensions.Logging.Abstractions");

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources).DoesNotContainKey("Logging.g.cs");
		await That(output.AnalyzerDiagnostics).HasCount(2);
	}

	[Test]
	[Arguments("", true)]
	[Arguments("void AddProvider(ILoggerProvider provider, string name);", false)]
	public async Task Logging_ClassMocks_ShouldBeReportedExactlyWhenTheyWouldBeAdapted(string factoryMember,
		bool expectedShape)
	{
		Output output = await Run(LoggingPackage(factoryMember), """
		                                                         using System;
		                                                         using Microsoft.Extensions.Logging;
		                                                         using Mockolate;

		                                                         namespace MyCode
		                                                         {
		                                                             public class VirtualLogger : ILogger
		                                                             {
		                                                                 public virtual void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) { }
		                                                                 public virtual bool IsEnabled(LogLevel logLevel) => false;
		                                                                 public virtual IDisposable BeginScope<TState>(TState state) => null;
		                                                             }

		                                                             public abstract class NonVirtualLogger : ILogger
		                                                             {
		                                                                 public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) { }
		                                                                 public bool IsEnabled(LogLevel logLevel) => false;
		                                                                 public IDisposable BeginScope<TState>(TState state) => null;
		                                                             }

		                                                             public class Program
		                                                             {
		                                                                 public static void Main(string[] args)
		                                                                 {
		                                                                     _ = VirtualLogger.CreateMock();
		                                                                     _ = NonVirtualLogger.CreateMock();
		                                                                 }
		                                                             }
		                                                         }
		                                                         """, assemblyName: "Microsoft.Extensions.Logging.Abstractions");

		await That(output.Diagnostics).IsEmpty();
		await That(output.Sources["Mock.NonVirtualLogger.g.cs"]).DoesNotContain("MockolateLogging");
		if (expectedShape)
		{
			await That(output.Sources["Mock.VirtualLogger.g.cs"]).Contains("global::Mockolate.MockolateLogging.DispatchLog");
			await That(output.AnalyzerDiagnostics).IsEmpty();
		}
		else
		{
			await That(output.Sources["Mock.VirtualLogger.g.cs"]).DoesNotContain("MockolateLogging");
			await That(output.AnalyzerDiagnostics).HasSingle().Which
				.StartsWith("Mockolate0018 (Info) at 25:31: The dedicated mock of 'ILogger' is skipped");
		}
	}

	private static string[] GetFacadeMembers(string source, params string[] classNames)
		=> CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes()
			.OfType<ClassDeclarationSyntax>()
			.Where(declaration => classNames.Contains(declaration.Identifier.ValueText))
			.SelectMany(declaration => declaration.Members.OfType<ExtensionBlockDeclarationSyntax>())
			.SelectMany(extension => extension.Members.OfType<MethodDeclarationSyntax>())
			.Where(method => !method.Modifiers.Any(SyntaxKind.StaticKeyword))
			.Select(method => method.Identifier.ValueText)
			.Distinct()
			.ToArray();

	private const string LoggingProgram = """
	                                      using Microsoft.Extensions.Logging;
	                                      using Mockolate;

	                                      namespace MyCode
	                                      {
	                                          public class Program
	                                          {
	                                              public static void Main(string[] args)
	                                              {
	                                                  _ = ILogger.CreateMock();
	                                                  _ = ILoggerFactory.CreateMock();
	                                              }
	                                          }
	                                      }
	                                      """;

	private static int Count(string source, string value)
		=> Regex.Count(source, Regex.Escape(value));

	private static string CachingPackage(string cacheEntryMembers = "", bool withSize = true, bool withKey = true,
		string memoryCacheMembers = "", string? replacedMember = null, bool? withOptionsSize = null)
	{
		string memoryCache = """
		                     bool TryGetValue(object key, out object value);
		                     ICacheEntry CreateEntry(object key);
		                     void Remove(object key);
		                     """;
		if (replacedMember is not null)
		{
			memoryCache = memoryCache.Replace(replacedMember, "");
		}

		return $$"""
		         [assembly: System.Reflection.AssemblyVersion("{{(withSize ? "2.0.0.0" : "1.1.2.0")}}")]

		         namespace Microsoft.Extensions.Primitives
		         {
		             public interface IChangeToken
		             {
		                 bool HasChanged { get; }
		             }
		         }

		         namespace Microsoft.Extensions.Caching.Memory
		         {
		             using System;
		             using System.Collections.Generic;
		             using Microsoft.Extensions.Primitives;

		             public enum CacheItemPriority { Low, Normal, High, NeverRemove, }

		             public class PostEvictionCallbackRegistration
		             {
		                 public object State { get; set; }
		             }

		             public interface ICacheEntry : IDisposable
		             {
		                 {{(withKey ? "object Key { get; }" : "")}}
		                 object Value { get; set; }
		                 DateTimeOffset? AbsoluteExpiration { get; set; }
		                 TimeSpan? AbsoluteExpirationRelativeToNow { get; set; }
		                 TimeSpan? SlidingExpiration { get; set; }
		                 IList<IChangeToken> ExpirationTokens { get; }
		                 IList<PostEvictionCallbackRegistration> PostEvictionCallbacks { get; }
		                 CacheItemPriority Priority { get; set; }
		                 {{(withSize ? "long? Size { get; set; }" : "")}}
		                 {{cacheEntryMembers}}
		             }

		             public class MemoryCacheEntryOptions
		             {
		                 public DateTimeOffset? AbsoluteExpiration { get; set; }
		                 public TimeSpan? AbsoluteExpirationRelativeToNow { get; set; }
		                 public TimeSpan? SlidingExpiration { get; set; }
		                 public IList<IChangeToken> ExpirationTokens { get; } = new List<IChangeToken>();
		                 public IList<PostEvictionCallbackRegistration> PostEvictionCallbacks { get; } = new List<PostEvictionCallbackRegistration>();
		                 public CacheItemPriority Priority { get; set; } = CacheItemPriority.Normal;
		                 {{(withOptionsSize ?? withSize ? "public long? Size { get; set; }" : "")}}
		             }

		             public interface IMemoryCache : IDisposable
		             {
		                 {{memoryCache}}
		                 {{memoryCacheMembers}}
		             }
		         }
		         """;
	}

	private static string LoggingPackage(string factoryMember = "", string loggerMember = "", bool replaceLog = true,
		string genericLoggerMember = "", bool withLoggerConstructor = true)
	{
		string log = replaceLog && loggerMember.Length > 0
			? ""
			: "void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter);";
		return $$"""
		         [assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

		         namespace Microsoft.Extensions.Logging
		         {
		             using System;

		             public enum LogLevel { Trace, Debug, Information, Warning, Error, Critical, None, }

		             public readonly struct EventId
		             {
		                 public EventId(int id, string name = null) { Id = id; Name = name; }
		                 public int Id { get; }
		                 public string Name { get; }
		                 public static implicit operator EventId(int i) => new EventId(i);
		                 public override string ToString() => Name ?? Id.ToString();
		             }

		             public interface ILogger
		             {
		                 {{log}}
		                 {{loggerMember}}
		                 bool IsEnabled(LogLevel logLevel);
		                 IDisposable BeginScope<TState>(TState state);
		             }

		             public interface ILogger<out TCategoryName> : ILogger
		             {
		                 {{genericLoggerMember}}
		             }

		             public interface ILoggerProvider : IDisposable
		             {
		                 ILogger CreateLogger(string categoryName);
		             }

		             public interface ILoggerFactory : IDisposable
		             {
		                 ILogger CreateLogger(string categoryName);
		                 void AddProvider(ILoggerProvider provider);
		                 {{factoryMember}}
		             }

		             public class Logger<T> : ILogger<T>
		             {
		                 private readonly ILogger _logger;
		                 public Logger(ILoggerFactory factory{{(withLoggerConstructor ? "" : ", string categoryName")}}) { _logger = factory.CreateLogger(typeof(T).FullName); }
		                 {{(genericLoggerMember.Length > 0 ? "public string Category => null;" : "")}}
		                 {{(log.Length > 0 ? "void ILogger.Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) => _logger.Log(logLevel, eventId, state, exception, formatter);" : "")}}
		                 {{(loggerMember.Length > 0 ? "void ILogger.Log(LogLevel logLevel, string message) { }" : "")}}
		                 bool ILogger.IsEnabled(LogLevel logLevel) => _logger.IsEnabled(logLevel);
		                 IDisposable ILogger.BeginScope<TState>(TState state) => _logger.BeginScope(state);
		             }
		         }

		         namespace Microsoft.Extensions.Logging.Abstractions
		         {
		             using System;

		             public class NullLogger : ILogger
		             {
		                 public static NullLogger Instance { get; } = new NullLogger();
		                 {{(log.Length > 0 ? "public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) { }" : "")}}
		                 {{(loggerMember.Length > 0 ? "public void Log(LogLevel logLevel, string message) { }" : "")}}
		                 public bool IsEnabled(LogLevel logLevel) => false;
		                 public IDisposable BeginScope<TState>(TState state) => null;
		             }
		         }
		         """;
	}

	private static async Task<Output> Run(string package, string program,
		IReadOnlyDictionary<string, string>? globalOptions = null,
		string assemblyName = "Microsoft.Extensions.Caching.Abstractions")
	{
		// The packages of the test run are left out, so that only the stubs declare their types.
		MetadataReference[] references =
		[
			..Generator.GetReferences([]).Where(reference => !Path.GetFileName(reference.FilePath!)
				.StartsWith("Microsoft.Extensions.", StringComparison.Ordinal)),
		];
		CSharpParseOptions parseOptions = new(LanguageVersion.CSharp14);
		CSharpCompilation packageCompilation = CSharpCompilation.Create(assemblyName,
			[CSharpSyntaxTree.ParseText(package, parseOptions),], references,
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
		using MemoryStream stream = new();
		EmitResult emitResult = packageCompilation.Emit(stream);
		await That(emitResult.Success).IsTrue().Because(string.Join(Environment.NewLine, emitResult.Diagnostics));
		stream.Position = 0;
		MetadataReference library = MetadataReference.CreateFromStream(stream);
		CSharpCompilation compilation = CSharpCompilation.Create("TestAssembly",
			[CSharpSyntaxTree.ParseText(program, parseOptions),],
			[..references, library,],
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
		TestAnalyzerConfigOptionsProvider options = new(globalOptions ?? new Dictionary<string, string>());
		GeneratorDriver driver = CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], [],
				parseOptions, options)
			.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation,
				out ImmutableArray<Diagnostic> generatorDiagnostics);
		ImmutableArray<Diagnostic> analyzerDiagnostics = await outputCompilation
			.WithAnalyzers([new AdapterShapeAnalyzer(),], new AnalyzerOptions([], options))
			.GetAnalyzerDiagnosticsAsync();
		return new Output(
			driver.GetRunResult().Results.SelectMany(result => result.GeneratedSources)
				.ToDictionary(source => source.HintName, source => source.SourceText.ToString()),
			[
				..outputCompilation.GetDiagnostics().Concat(generatorDiagnostics)
					.Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning && diagnostic.Id != "CS8019")
					.Select(diagnostic => diagnostic.ToString()),
			],
			[
				..analyzerDiagnostics.Select(diagnostic =>
				{
					LinePosition start = diagnostic.Location.GetLineSpan().StartLinePosition;
					return $"{diagnostic.Id} ({diagnostic.Severity}) at {start.Line + 1}:{start.Character + 1}: {diagnostic.GetMessage(CultureInfo.InvariantCulture)}";
				}),
			]);
	}

	private sealed record Output(Dictionary<string, string> Sources, string[] Diagnostics, string[] AnalyzerDiagnostics);
}

using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mockolate.SourceGenerators.Tests.AutoMocking;

/// <summary>
///     Compiles the generated <c>AutoMockArguments</c> attributes against the oldest version of each test framework that
///     <c>Mockolate.targets</c> generates them for, which the test projects do not use, against later versions whose API
///     differs, and against the version that the test projects use.
/// </summary>
public sealed partial class TestFrameworkCompatibilityTests
{
	private const string TUnitSource = """
	                                   using Mockolate.Integrations.TUnit;

	                                   namespace Compatibility
	                                   {
	                                   	public class Tests
	                                   	{
	                                   		[global::TUnit.Core.Test]
	                                   		[AutoMockArguments("Dark", Skip = "Compiled only", DisplayName = "Buy $type", Categories = new[] { "Compatibility", })]
	                                   		public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }
	                                   	}
	                                   }
	                                   """;

	[Test]
	[Arguments("1.0.27")]
	[Arguments("1.27.0")]
	public async Task TUnit_WithSupportedVersions_ShouldCompile(string version)
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_TUNIT",],
			[Path.Combine("tunit.core", version, "lib", "netstandard2.0", "TUnit.Core.dll"),],
			TUnitSource);

		await That(diagnostics).IsEmpty()
			.Because("TUnit 1.0.27 is the oldest supported version, and TUnit 1.27.0 to 1.35.2 have no ObjectBag at all");
	}

	[Test]
	public async Task TUnit_WithCurrentVersion_ShouldCompile()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_TUNIT",],
			[typeof(TestAttribute).Assembly.Location,],
			TUnitSource);

		await That(diagnostics).IsEmpty()
			.Because("the attribute must compile without warnings against the TUnit that consumers update to");
	}

	[Test]
	public async Task TUnit_WithVersionBeforeTheOldestSupported_ShouldLackTheApi()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_TUNIT",],
			[Path.Combine("tunit.core", "1.0.0", "lib", "netstandard2.0", "TUnit.Core.dll"),],
			TUnitSource);

		await That(diagnostics).Contains(diagnostic => diagnostic.Contains("TestBuilderContext") && diagnostic.Contains("StateBag"))
			.Because("Mockolate.targets only generates the attribute from TUnit 1.0.27, the first version with this API");
	}

	[Test]
	public async Task XunitV3_WithOldestSupportedVersion_ShouldCompile()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_XUNIT3",],
			[
				Path.Combine("xunit.v3.extensibility.core", "1.0.0", "lib", "netstandard2.0", "xunit.v3.core.dll"),
				Path.Combine("xunit.v3.common", "1.0.0", "lib", "netstandard2.0", "xunit.v3.common.dll"),
			],
			"""
			using Mockolate.Integrations.Xunit;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Xunit.Theory]
					[AutoMockArguments("Dark", Skip = "Compiled only", TestDisplayName = "Buy dark")]
					public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }
				}
			}
			""");

		await That(diagnostics).IsEmpty();
	}

	[Test]
	public async Task XunitV3_Label_WithOldestVersionThatSupportsIt_ShouldCompile()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_XUNIT3", "MOCKOLATE_XUNIT3_LABEL",],
			[
				Path.Combine("xunit.v3.extensibility.core", "3.0.0", "lib", "netstandard2.0", "xunit.v3.core.dll"),
				Path.Combine("xunit.v3.common", "3.0.0", "lib", "netstandard2.0", "xunit.v3.common.dll"),
			],
			"""
			using Mockolate.Integrations.Xunit;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Xunit.Theory]
					[AutoMockArguments("Dark", Skip = "Compiled only", TestDisplayName = "Buy dark", Label = "dark")]
					public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }
				}
			}
			""");

		await That(diagnostics).IsEmpty();
	}

	[Test]
	public async Task XunitV3_Label_WithVersionBeforeTheOldestThatSupportsIt_ShouldLackTheApi()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_XUNIT3", "MOCKOLATE_XUNIT3_LABEL",],
			[
				Path.Combine("xunit.v3.extensibility.core", "2.0.3", "lib", "netstandard2.0", "xunit.v3.core.dll"),
				Path.Combine("xunit.v3.common", "2.0.3", "lib", "netstandard2.0", "xunit.v3.common.dll"),
			],
			"""
			using Mockolate.Integrations.Xunit;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Xunit.Theory]
					[AutoMockArguments("Dark")]
					public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }
				}
			}
			""");

		await That(diagnostics).Contains(diagnostic => diagnostic.Contains("Label"))
			.Because("Mockolate.targets only labels the test cases from xUnit v3 3.0.0, the first version with this API");
	}

	[Test]
	public async Task XunitV2_WithOldestSupportedVersion_ShouldCompile()
	{
		const string portable = "portable-net45+win+wpa81+wp80+monotouch+monoandroid+Xamarin.iOS";
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_XUNIT2",],
			[
				Path.Combine("xunit.extensibility.core", "2.0.0", "lib", portable, "xunit.core.dll"),
				Path.Combine("xunit.abstractions", "2.0.0", "lib", portable, "xunit.abstractions.dll"),
			],
			"""
			using Mockolate.Integrations.Xunit;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Xunit.Theory]
					[AutoMockArguments("Dark")]
					public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }
				}
			}
			""");

		await That(diagnostics).IsEmpty();
	}

	[Test]
	[Arguments("3.7.0", "netstandard1.6")]
	[Arguments("4.0.0", "net6.0")]
	public async Task NUnit_WithOldestSupportedVersions_ShouldCompile(string version, string framework)
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_NUNIT",],
			[Path.Combine("nunit", version, "lib", framework, "nunit.framework.dll"),],
			"""
			using Mockolate.Integrations.NUnit;

			namespace Compatibility
			{
				public class Tests
				{
					[AutoMockArguments("Dark", TestName = "{m}({a})", Category = "A,B", Ignore = "Compiled only", Until = "2000-01-01",
						Explicit = true, Reason = "Compiled only", Description = "Buys", Author = "Mockolate", TestOf = typeof(IChocolateDispenser))]
					public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }

					[AutoMockArguments("Dark", ExpectedResult = true, IgnoreReason = "Compiled only")]
					public bool Dispense(string type, IChocolateDispenser dispenser) => true;
				}
			}
			""");

		await That(diagnostics).IsEmpty();
	}

	[Test]
	[Arguments("3.7.0", "Microsoft.VisualStudio.TestPlatform.TestFramework.dll", true)]
	[Arguments("4.0.0", "MSTest.TestFramework.dll", false)]
	public async Task MSTest_WithOldestSupportedVersions_ShouldCompile(string version, string assembly, bool isMSTest3)
	{
		string[] diagnostics = Compile(
			isMSTest3
				? ["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_MSTEST", "MOCKOLATE_MSTEST3",]
				: ["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_MSTEST",],
			[Path.Combine("mstest.testframework", version, "lib", "netstandard2.0", assembly),],
			"""
			using Mockolate.Integrations.MSTest;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod]
					[AutoMockArguments("Dark", DisplayName = "Buy dark", ArgumentsDisplayName = "dark")]
					public void Buy(string type, IChocolateDispenser dispenser, [NotShared] IChocolateDispenser other) { }
				}
			}
			""");

		await That(diagnostics).IsEmpty();
	}

	[Test]
	[Arguments("3.8.0", "Microsoft.VisualStudio.TestPlatform.TestFramework.dll", true)]
	[Arguments("4.0.0", "MSTest.TestFramework.dll", false)]
	public async Task MSTest_IgnoreMessage_WithOldestVersionsThatSupportIt_ShouldCompile(string version, string assembly,
		bool isMSTest3)
	{
		string[] diagnostics = Compile(
			isMSTest3
				? ["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_MSTEST", "MOCKOLATE_MSTEST3", "MOCKOLATE_MSTEST_IGNORE",]
				: ["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_MSTEST",],
			[Path.Combine("mstest.testframework", version, "lib", "netstandard2.0", assembly),],
			"""
			using Mockolate.Integrations.MSTest;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod]
					[AutoMockArguments("Dark", IgnoreMessage = "Compiled only")]
					public void Buy(string type, IChocolateDispenser dispenser) { }
				}
			}
			""");

		await That(diagnostics).IsEmpty();
	}

	[Test]
	public async Task MSTest_IgnoreMessage_WithMSTest37_ShouldNotExist()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_MSTEST", "MOCKOLATE_MSTEST3",],
			[
				Path.Combine("mstest.testframework", "3.7.0", "lib", "netstandard2.0",
					"Microsoft.VisualStudio.TestPlatform.TestFramework.dll"),
			],
			"""
			using Mockolate.Integrations.MSTest;

			namespace Compatibility
			{
				public class Tests
				{
					[global::Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod]
					[AutoMockArguments("Dark", IgnoreMessage = "Compiled only")]
					public void Buy(string type, IChocolateDispenser dispenser) { }
				}
			}
			""");

		await That(diagnostics).Contains(diagnostic => diagnostic.Contains("IgnoreMessage"))
			.Because("MSTest 3.7 cannot ignore a single data row, so the attribute must not offer a setting that it would ignore");
	}

	[Test]
	public async Task MSTest_WithVersionBeforeTheOldestSupported_ShouldLackTheApi()
	{
		string[] diagnostics = Compile(["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_MSTEST", "MOCKOLATE_MSTEST3",],
			[
				Path.Combine("mstest.testframework", "3.6.0", "lib", "netstandard2.0",
					"Microsoft.VisualStudio.TestPlatform.TestFramework.dll"),
			],
			"""
			namespace Compatibility
			{
				public class Tests
				{
				}
			}
			""");

		await That(diagnostics).Contains(diagnostic => diagnostic.Contains("ITestDataSourceUnfoldingCapability"))
			.Because("Mockolate.targets only defines MOCKOLATE_MSTEST3 from MSTest 3.7, the first version with this API");
	}

	/// <summary>
	///     Runs the generator on the <paramref name="source" /> with the <paramref name="constants" /> that
	///     <c>Mockolate.targets</c> defines, and returns the errors and warnings of the compilation.
	/// </summary>
	private static string[] Compile(string[] constants, string[] packageFiles, string source)
		=> CompileDiagnostics(constants, packageFiles, source)
			.Select(diagnostic => diagnostic.ToString())
			.ToArray();

	/// <summary>
	///     Like <see cref="Compile" />, but returns the diagnostics themselves.
	/// </summary>
	internal static Diagnostic[] CompileDiagnostics(string[] constants, string[] packageFiles, string source)
	{
		string packageRoot = typeof(TestFrameworkCompatibilityTests).Assembly
			.GetCustomAttributes<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == "NuGetPackageRoot").Value!;
		CSharpParseOptions parseOptions = new CSharpParseOptions(LanguageVersion.CSharp14)
			.WithPreprocessorSymbols(constants);
		CSharpCompilation compilation = CSharpCompilation.Create("Compatibility",
			[
				CSharpSyntaxTree.ParseText(source, parseOptions),
				CSharpSyntaxTree.ParseText("""
				                           namespace Compatibility
				                           {
				                           	public interface IChocolateDispenser
				                           	{
				                           		bool Dispense(string type);
				                           	}
				                           }
				                           """, parseOptions),
			],
			[
				..GetRuntimeReferences(),
				MetadataReference.CreateFromFile(typeof(MockBehavior).Assembly.Location),
				..packageFiles.Select(file => MetadataReference.CreateFromFile(Path.Combine(packageRoot, file))),
			],
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
				nullableContextOptions: NullableContextOptions.Enable));
		CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], [], parseOptions)
			.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation,
				out ImmutableArray<Diagnostic> generatorDiagnostics);
		return outputCompilation.GetDiagnostics()
			.Concat(generatorDiagnostics)
			.Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning)
			.ToArray();
	}

	/// <summary>
	///     The assemblies of the runtime, without the test frameworks that this test project itself runs on, which are not
	///     in the runtime directory.
	/// </summary>
	private static IEnumerable<MetadataReference> GetRuntimeReferences()
		=> Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll")
			.Where(file => Path.GetFileName(file) is { } name &&
			               (name.StartsWith("System.", StringComparison.Ordinal) ||
			                name is "netstandard.dll" or "mscorlib.dll" or "Microsoft.CSharp.dll"))
			.Where(file => !file.EndsWith(".Native.dll", StringComparison.OrdinalIgnoreCase))
			.Select(file => MetadataReference.CreateFromFile(file));
}

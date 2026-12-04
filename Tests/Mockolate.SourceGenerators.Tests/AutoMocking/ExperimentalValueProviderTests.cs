using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Tests.TestHelpers;

namespace Mockolate.SourceGenerators.Tests.AutoMocking;

/// <summary>
///     The value providers are experimental (<c>MockolateExp001</c>): the compiler reports them in user code, but not in the
///     generated code, which uses them in the <c>AutoMockArguments</c> attributes of every test project and in mocks of
///     types whose members use them.
/// </summary>
public sealed class ExperimentalValueProviderTests
{
	private static readonly string[] TUnitConstants = ["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_TUNIT",];

	[Test]
	public async Task GeneratedCode_WithoutValueProviders_ShouldNotReportTheExperimentalDiagnostic()
	{
		Diagnostic[] diagnostics = TestFrameworkCompatibilityTests.CompileDiagnostics(TUnitConstants,
			[typeof(TestAttribute).Assembly.Location,],
			"""
			using Mockolate.Integrations.TUnit;

			namespace Compatibility
			{
				public class Tests
				{
					[global::TUnit.Core.Test]
					[AutoMockArguments]
					public void Buy(IChocolateDispenser dispenser) { }
				}
			}
			""");

		await That(diagnostics.Select(diagnostic => diagnostic.ToString())).IsEmpty();
	}

	[Test]
	public async Task UserValueProvider_ShouldReportTheExperimentalDiagnosticOnlyInUserCode()
	{
		Diagnostic[] diagnostics = TestFrameworkCompatibilityTests.CompileDiagnostics(TUnitConstants,
			[typeof(TestAttribute).Assembly.Location,],
			"""
			using Mockolate;
			using Mockolate.Integrations.TUnit;

			namespace Compatibility
			{
				[ProvidesValuesFor(typeof(int))]
				public sealed class OneAttribute : System.Attribute, IParameterValueProvider<int>
				{
					public int ProvideValue(ParameterValueContext context) => 1;
				}

				public class Tests
				{
					[global::TUnit.Core.Test]
					[AutoMockArguments]
					public void Buy(IChocolateDispenser dispenser, [One] int amount) { }
				}
			}
			""");

		await That(diagnostics).All().Satisfy(diagnostic
			=> diagnostic.Id == "MockolateExp001" && diagnostic.Location.SourceTree?.FilePath == "");
		await That(diagnostics.Select(diagnostic => diagnostic.GetMessage()))
			.HasCount(3).And
			.Contains(message => message.StartsWith("'Mockolate.ProvidesValuesForAttribute'")).And
			.Contains(message => message.StartsWith("'Mockolate.IParameterValueProvider<int>'")).And
			.Contains(message => message.StartsWith("'Mockolate.ParameterValueContext'"));
	}

	[Test]
	public async Task UserValueProvider_WhenSuppressed_ShouldCompile()
	{
		Diagnostic[] diagnostics = TestFrameworkCompatibilityTests.CompileDiagnostics(TUnitConstants,
			[typeof(TestAttribute).Assembly.Location,],
			"""
			#pragma warning disable MockolateExp001
			using Mockolate;
			using Mockolate.Integrations.TUnit;

			namespace Compatibility
			{
				public sealed class OneAttribute : System.Attribute, IParameterValueProvider
				{
					public object? ProvideValue(ParameterValueContext context) => 1;
				}

				public class Tests
				{
					[global::TUnit.Core.Test]
					[AutoMockArguments]
					public void Buy(IChocolateDispenser dispenser, [One] int amount) { }
				}
			}
			""");

		await That(diagnostics.Select(diagnostic => diagnostic.ToString())).IsEmpty();
	}

	[Test]
	public async Task UserValueProvider_WithNUnit_ShouldReportTheExperimentalDiagnosticOnlyInUserCode()
	{
		Diagnostic[] diagnostics = TestFrameworkCompatibilityTests.CompileDiagnostics(
			["MOCKOLATE_TEST_FRAMEWORK", "MOCKOLATE_NUNIT",],
			[Path.Combine("nunit", "4.0.0", "lib", "net6.0", "nunit.framework.dll"),],
			"""
			using Mockolate;
			using Mockolate.Integrations.NUnit;

			namespace Compatibility
			{
				public sealed class OneAttribute : System.Attribute, IParameterValueProvider
				{
					public object? ProvideValue(ParameterValueContext context) => 1;
				}

				public class Tests
				{
					[AutoMockArguments]
					public void Buy(IChocolateDispenser dispenser, [One] int amount) { }
				}
			}
			""");

		await That(diagnostics).All().Satisfy(diagnostic
			=> diagnostic.Id == "MockolateExp001" && diagnostic.Location.SourceTree?.FilePath == "");
		await That(diagnostics).HasCount(2);
	}

	[Test]
	public async Task MockOfTheValueProvider_ShouldNotReportTheExperimentalDiagnosticInGeneratedCode()
	{
		GeneratorResult result = Generator.Run("""
		                                       #pragma warning disable MockolateExp001
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                       	public class Program
		                                       	{
		                                       		public static void Main(string[] args)
		                                       		{
		                                       			_ = IParameterValueProvider.CreateMock();
		                                       			_ = IParameterValueProvider<int>.CreateMock();
		                                       		}
		                                       	}
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources.Keys).Contains(name => name.Contains("IParameterValueProvider"));
	}

	[Test]
	public async Task MockOfATypeThatUsesTheExperimentalTypes_ShouldNotReportTheExperimentalDiagnosticInGeneratedCode()
	{
		GeneratorResult result = Generator.Run("""
		                                       #pragma warning disable MockolateExp001
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                       	public interface IProviderFactory
		                                       	{
		                                       		IParameterValueProvider Create(ParameterValueContext context);
		                                       		ParameterValueContext Context { get; set; }
		                                       		IParameterValueProvider<int> this[ParameterValueContext context] { get; }
		                                       		event System.Action<ParameterValueContext> Created;
		                                       	}

		                                       	public class Program
		                                       	{
		                                       		public static void Main(string[] args)
		                                       		{
		                                       			_ = IProviderFactory.CreateMock();
		                                       		}
		                                       	}
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
	}
}

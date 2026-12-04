using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mockolate.Api.Tests;

/// <summary>
///     Compiles consumer code against the build of each target framework, so that the experimental APIs are reported
///     also where the framework has no <c>ExperimentalAttribute</c> and Mockolate declares an internal one.
/// </summary>
public sealed class ExperimentalApiTests
{
	private const string ValueProviderSource = """
	                                           using System;
	                                           using Mockolate;

	                                           [ProvidesValuesFor(typeof(int))]
	                                           public sealed class OneAttribute : Attribute, IParameterValueProvider
	                                           {
	                                           	public object? ProvideValue(ParameterValueContext context) => 1;
	                                           }
	                                           """;

	[Test]
	[MethodDataSource(nameof(Frameworks))]
	public async Task ValueProviders_ShouldBeReportedAsExperimental(string framework)
	{
		Diagnostic[] diagnostics = CompileExperimentalDiagnostics(framework, ValueProviderSource);

		await That(diagnostics.Select(diagnostic => diagnostic.GetMessage()))
			.HasCount(3).And
			.Contains(message => message.StartsWith("'Mockolate.ProvidesValuesForAttribute'", StringComparison.Ordinal)).And
			.Contains(message => message.StartsWith("'Mockolate.IParameterValueProvider'", StringComparison.Ordinal)).And
			.Contains(message => message.StartsWith("'Mockolate.ParameterValueContext'", StringComparison.Ordinal));
		await That(diagnostics).All().Satisfy(diagnostic
			=> diagnostic.Severity == DiagnosticSeverity.Error &&
			   diagnostic.Descriptor.HelpLinkUri == "https://docs.testably.org/Mockolate/analyzers#mockolateexp001");
	}

	[Test]
	[MethodDataSource(nameof(Frameworks))]
	public async Task ValueProviders_WhenSuppressed_ShouldNotBeReported(string framework)
	{
		Diagnostic[] diagnostics = CompileExperimentalDiagnostics(framework,
			"#pragma warning disable MockolateExp001" + Environment.NewLine + ValueProviderSource);

		await That(diagnostics).IsEmpty();
	}

	[Test]
	public async Task TypedValueProvider_ShouldBeReportedAsExperimental()
	{
		Diagnostic[] diagnostics = CompileExperimentalDiagnostics("net8.0", """
		                                                                    using System;
		                                                                    using Mockolate;

		                                                                    public sealed class OneAttribute : Attribute, IParameterValueProvider<int>
		                                                                    {
		                                                                    	public int ProvideValue(ParameterValueContext context) => 1;
		                                                                    }
		                                                                    """);

		await That(diagnostics.Select(diagnostic => diagnostic.GetMessage()))
			.Contains(message => message.StartsWith("'Mockolate.IParameterValueProvider<int>'", StringComparison.Ordinal));
	}

	[Test]
	[MethodDataSource(nameof(Frameworks))]
	public async Task ParameterValueCounter_ShouldBeReportedAsExperimental(string framework)
	{
		Diagnostic[] diagnostics = CompileExperimentalDiagnostics(framework, """
		                                                                     public static class Consumer
		                                                                     {
		                                                                     	public static System.Type Type => typeof(Mockolate.Internals.ParameterValueCounter);
		                                                                     }
		                                                                     """);

		await That(diagnostics.Select(diagnostic => diagnostic.GetMessage()))
			.HasSingle().Which.StartsWith("'Mockolate.Internals.ParameterValueCounter'");
	}

	public static IEnumerable<string> Frameworks()
		=> Helper.GetTargetFrameworks();

	private static Diagnostic[] CompileExperimentalDiagnostics(string framework, string source)
	{
		CSharpCompilation compilation = CSharpCompilation.Create("Consumer",
			[CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest)),],
			[
				..Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll")
					.Where(file => Path.GetFileName(file) is { } name &&
					               (name.StartsWith("System.", StringComparison.Ordinal) ||
					                name is "netstandard.dll" or "mscorlib.dll"))
					.Select(file => MetadataReference.CreateFromFile(file)),
				MetadataReference.CreateFromFile(Helper.GetAssemblyFile(framework, "Mockolate").FullName),
			],
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
				nullableContextOptions: NullableContextOptions.Enable));
		return compilation.GetDiagnostics()
			.Where(diagnostic => diagnostic.Id == "MockolateExp001")
			.ToArray();
	}
}

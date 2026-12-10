using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Emit;

namespace Mockolate.SourceGenerators.Tests.TestHelpers;

public static class Generator
{
	private static readonly string[] NoWarn =
	[
		"CS8019" /* Unnecessary using directive. */,
	];

	public static GeneratorResult Run([StringSyntax("c#-test")] string source, params Type[] assemblyTypes)
		=> Run(source, DocumentationMode.Parse, assemblyTypes);

	public static GeneratorResult Run([StringSyntax("c#-test")] string source,
		DocumentationMode documentationMode, params Type[] assemblyTypes)
		=> Run([source,], documentationMode, [], assemblyTypes);

	public static GeneratorResult Run(string[] sources, DocumentationMode documentationMode,
		string[] preprocessorSymbols, params Type[] assemblyTypes)
		=> RunCore(sources, documentationMode, preprocessorSymbols, [], assemblyTypes);

	/// <summary>
	///     Runs the generator on a compilation that allows unsafe code (<c>AllowUnsafeBlocks</c>).
	/// </summary>
	public static GeneratorResult RunUnsafe([StringSyntax("c#-test")] string source)
		=> RunCore([source,], DocumentationMode.Parse, [], [], [], allowUnsafe: true);

	public static GeneratorResult RunWithReferences([StringSyntax("c#-test")] string source,
		MetadataReference[] externalReferences, params Type[] assemblyTypes)
		=> RunCore([source,], DocumentationMode.Parse, [], externalReferences, assemblyTypes);

	public static GeneratorResult RunWithReferences([StringSyntax("c#-test")] string source,
		MetadataReference[] externalReferences, IReadOnlyDictionary<string, string>? globalOptions,
		params Type[] assemblyTypes)
		=> RunCore([source,], DocumentationMode.Parse, [], externalReferences, assemblyTypes,
			globalOptions: globalOptions);

	/// <summary>
	///     Runs the generator on a compilation that targets <c>netstandard2.0</c> (see <see cref="NetStandardReferences" />)
	///     instead of the framework of the test run.
	/// </summary>
	public static GeneratorResult RunOnNetStandard([StringSyntax("c#-test")] string source,
		params MetadataReference[] externalReferences)
		=> RunCore([source,], DocumentationMode.Parse, [], externalReferences, [],
			frameworkReferences: NetStandardReferences.All);

	public static GeneratorResult Run([StringSyntax("c#-test")] string source, LanguageVersion languageVersion,
		IReadOnlyDictionary<string, string>? globalOptions)
		=> RunCore([source,], DocumentationMode.Parse, [], [], [], languageVersion, globalOptions);

	public static GeneratorResult Run(string[] sources, string[] preprocessorSymbols, LanguageVersion languageVersion,
		IReadOnlyDictionary<string, string>? globalOptions, params Type[] assemblyTypes)
		=> RunCore(sources, DocumentationMode.Parse, preprocessorSymbols, [], assemblyTypes, languageVersion,
			globalOptions);

	public static GeneratorResult Run(string[] sources, string[] preprocessorSymbols, LanguageVersion languageVersion,
		DocumentationMode documentationMode, params Type[] assemblyTypes)
		=> RunCore(sources, documentationMode, preprocessorSymbols, [], assemblyTypes, languageVersion);

	public static GeneratorResult Run(string[] sources, string[] preprocessorSymbols, LanguageVersion languageVersion,
		DocumentationMode documentationMode, IReadOnlyDictionary<string, string>? globalOptions,
		params Type[] assemblyTypes)
		=> RunCore(sources, documentationMode, preprocessorSymbols, [], assemblyTypes, languageVersion, globalOptions);

	private static GeneratorResult RunCore(string[] sources, DocumentationMode documentationMode,
		string[] preprocessorSymbols, MetadataReference[] externalReferences, Type[] assemblyTypes,
		LanguageVersion languageVersion = LanguageVersion.CSharp14,
		IReadOnlyDictionary<string, string>? globalOptions = null, bool allowUnsafe = false,
		MetadataReference[]? frameworkReferences = null)
	{
		MockGenerator generator = new();
		CSharpParseOptions parseOptions = new CSharpParseOptions(languageVersion, documentationMode)
			.WithPreprocessorSymbols(preprocessorSymbols);
		SyntaxTree[] syntaxTrees = sources
			.Select(s => CSharpSyntaxTree.ParseText(s, parseOptions))
			.ToArray();

		CSharpCompilation compilation = CSharpCompilation.Create(
			"TestAssembly",
			syntaxTrees,
			[..frameworkReferences ?? [..GetReferences(assemblyTypes),], ..externalReferences,],
			new CSharpCompilationOptions(OutputKind.ConsoleApplication, allowUnsafe: allowUnsafe));

		GeneratorDriver driver = CSharpGeneratorDriver.Create(
			[generator.AsSourceGenerator(),],
			[],
			parseOptions,
			globalOptions is null ? null : new TestAnalyzerConfigOptionsProvider(globalOptions));
		driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation,
			out ImmutableArray<Diagnostic> diagnostics);

		ImmutableArray<Diagnostic> compilationDiagnostics = outputCompilation.GetDiagnostics();
		GeneratorDriverRunResult runResult = driver.GetRunResult();
		Dictionary<string, string> generatedSources = runResult.Results
			.SelectMany(runResult => runResult.GeneratedSources)
			.ToDictionary(source => source.HintName, source => source.SourceText.ToString());
		string[] diagnosticMessages =
		[
			..compilationDiagnostics.Where(x => !NoWarn.Contains(x.Id)).Select(ToDiagnosticString),
			..diagnostics.Where(x => !NoWarn.Contains(x.Id)).Select(ToDiagnosticString),
		];
		return new GeneratorResult(generatedSources, diagnosticMessages);
	}

	public static Assembly CompileAndLoad([StringSyntax("c#-test")] string source, LanguageVersion languageVersion,
		params Type[] assemblyTypes)
		=> CompileAndLoad(source, languageVersion, null, assemblyTypes);

	public static Assembly CompileAndLoad([StringSyntax("c#-test")] string source, LanguageVersion languageVersion,
		IReadOnlyDictionary<string, string>? globalOptions, params Type[] assemblyTypes)
	{
		CSharpParseOptions parseOptions = new(languageVersion);
		CSharpCompilation compilation = CSharpCompilation.Create(
			$"TestAssembly{Guid.NewGuid():N}",
			[CSharpSyntaxTree.ParseText(source, parseOptions),],
			GetReferences(assemblyTypes),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
				nullableContextOptions: NullableContextOptions.Enable));
		CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], [], parseOptions,
				globalOptions is null ? null : new TestAnalyzerConfigOptionsProvider(globalOptions))
			.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);

		using MemoryStream stream = new();
		EmitResult emitResult = outputCompilation.Emit(stream);
		if (!emitResult.Success)
		{
			throw new InvalidOperationException(string.Join(Environment.NewLine, emitResult.Diagnostics
				.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
				.Select(diagnostic => diagnostic.ToString())));
		}

		return Assembly.Load(stream.ToArray());
	}

	/// <summary>
	///     Compiles the <paramref name="source" /> with the generator into an in-memory library named
	///     <paramref name="assemblyName" /> and returns a reference to it.
	/// </summary>
	public static MetadataReference CompileWithGenerator([StringSyntax("c#-test")] string source,
		string assemblyName = "ExternalAssembly")
	{
		CSharpParseOptions parseOptions = new(LanguageVersion.CSharp14);
		CSharpCompilation compilation = CSharpCompilation.Create(
			assemblyName,
			[CSharpSyntaxTree.ParseText(source, parseOptions),],
			GetReferences([]),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
				nullableContextOptions: NullableContextOptions.Enable));
		CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], [], parseOptions)
			.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);

		using MemoryStream stream = new();
		EmitResult emitResult = outputCompilation.Emit(stream);
		if (!emitResult.Success)
		{
			throw new InvalidOperationException(string.Join(Environment.NewLine, emitResult.Diagnostics
				.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
				.Select(diagnostic => diagnostic.ToString())));
		}

		stream.Position = 0;
		return MetadataReference.CreateFromStream(stream);
	}

	/// <summary>
	///     Runs the generator and then <paramref name="analyzer" /> on the compilation with the generated sources, as
	///     in a build, and returns the compiler and analyzer diagnostics as <c>Id: message</c>.
	/// </summary>
	public static async Task<string[]> RunWithAnalyzer([StringSyntax("c#-test")] string source,
		DiagnosticAnalyzer analyzer, LanguageVersion languageVersion = LanguageVersion.CSharp14)
	{
		CSharpParseOptions parseOptions = new(languageVersion);
		CSharpCompilation compilation = CSharpCompilation.Create(
			"TestAssembly",
			[CSharpSyntaxTree.ParseText(source, parseOptions),],
			GetReferences([]),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
				nullableContextOptions: NullableContextOptions.Enable));
		CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], [], parseOptions)
			.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);
		ImmutableArray<Diagnostic> diagnostics = await outputCompilation
			.WithAnalyzers([analyzer,])
			.GetAllDiagnosticsAsync();
		return diagnostics
			.Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning && !NoWarn.Contains(diagnostic.Id))
			.Select(diagnostic => $"{diagnostic.Id}: {diagnostic.GetMessage(CultureInfo.InvariantCulture)}")
			.ToArray();
	}

	private static string ToDiagnosticString(Diagnostic d)
	{
		string result = d.ToString();
		if (result.StartsWith("Mockolate.SourceGenerators\\Mockolate.SourceGenerators.MockGenerator\\"))
		{
			result = result["Mockolate.SourceGenerators\\Mockolate.SourceGenerators.MockGenerator\\".Length..];
		}

		return result;
	}

	internal static List<PortableExecutableReference> GetReferences(Type[] types) =>
		AppDomain.CurrentDomain.GetAssemblies()
			.Where(x => !x.IsDynamic && !string.IsNullOrWhiteSpace(x.Location))
			.Select(x => x.Location)
			.Concat([
				typeof(MockBehavior).Assembly.Location,
				..types.Select(t => t.Assembly.Location),
			])
			.Distinct()
			.Select(loc => MetadataReference.CreateFromFile(loc))
			.ToList();
}

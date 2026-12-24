using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Mockolate.ArityGenerator;

namespace Mockolate.SourceGenerators.Tests.Emission;

public sealed class TemplateGeneratorTests
{
	[Test]
	public async Task ShouldGenerateValidSyntax()
	{
		ImmutableArray<SyntaxTree> trees = Run();

		await That(trees).IsNotEmpty();
		await That(trees.SelectMany(tree => tree.GetDiagnostics()).Select(diagnostic => diagnostic.ToString()))
			.IsEmpty();
	}

	[Test]
	[Arguments("MethodInvocation", 0, 1)]
	[Arguments("MethodRecords", 0, 1)]
	[Arguments("IndexerGetterRecords", 0, 1)]
	[Arguments("IndexerSetterRecords", 1, 1)]
	[Arguments("VoidMethodSetup", 0, 1)]
	[Arguments("ReturnMethodSetup", 1, 1)]
	[Arguments("IndexerSetup", 1, 1)]
	[Arguments("RefStructVoidMethodSetup", 0, 2)]
	[Arguments("RefStructReturnMethodSetup", 1, 2)]
	public async Task ShouldDeclareTypeForEveryArityUpToFour(string name, int otherTypeParameters, int minimumArity)
	{
		int[] arities = Run()
			.SelectMany(tree => tree.GetRoot().DescendantNodes())
			.OfType<ClassDeclarationSyntax>()
			.Where(type => type.Identifier.Text == name)
			.Select(type => type.TypeParameterList!.Parameters.Count - otherTypeParameters)
			.ToArray();

		await That(arities).IsEqualTo(Enumerable.Range(minimumArity, 5 - minimumArity)).InAnyOrder();
	}

	private static ImmutableArray<SyntaxTree> Run()
		=> CSharpGeneratorDriver
			.Create([new TemplateGenerator().AsSourceGenerator(),],
				parseOptions: new CSharpParseOptions(LanguageVersion.Latest, preprocessorSymbols: ["NET9_0_OR_GREATER",]))
			.RunGenerators(CSharpCompilation.Create("Mockolate"))
			.GetRunResult()
			.GeneratedTrees;
}

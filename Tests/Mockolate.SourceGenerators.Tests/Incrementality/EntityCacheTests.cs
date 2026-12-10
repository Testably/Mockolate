using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Mockolate.SourceGenerators.Entities;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Tests.Incrementality;

public sealed class EntityCacheTests
{
	[Test]
	public async Task GetOrAddCreatedMocks_WhenATypeIsMockedAtSeveralCallSites_ShouldModelItOnce()
	{
		MockClass[][] mocks = ExtractMocks("""
		                                   using Mockolate;

		                                   namespace MyCode
		                                   {
		                                       public interface IFoo
		                                       {
		                                           void Bar();
		                                       }

		                                       public interface IOther
		                                       {
		                                           void Baz();
		                                       }

		                                       public class Tests
		                                       {
		                                           public void First() => _ = IFoo.CreateMock();
		                                           public void Second() => _ = IFoo.CreateMock();
		                                           public void Third() => _ = IOther.CreateMock();
		                                       }
		                                   }
		                                   """);

		await That(mocks).HasCount(3);
		await That(mocks[1].Single()).IsSameAs(mocks[0].Single())
			.Because("both calls mock IFoo in the same compilation");
		await That(mocks[2].Single()).IsNotSameAs(mocks[0].Single());
	}

	private static MockClass[][] ExtractMocks(string source)
	{
		CSharpParseOptions parseOptions = new(LanguageVersion.CSharp14);
		CSharpCompilation compilation = CSharpCompilation.Create($"Cache{Guid.NewGuid():N}",
			[CSharpSyntaxTree.ParseText(source, parseOptions, "Tests.cs"),],
			Generator.GetReferences([]),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
		CSharpGeneratorDriver.Create([new MockGenerator().AsSourceGenerator(),], parseOptions: parseOptions)
			.RunGeneratorsAndUpdateCompilation(compilation, out Compilation output, out _);

		SyntaxTree tree = output.SyntaxTrees.Single(syntaxTree => syntaxTree.FilePath == "Tests.cs");
		SemanticModel semanticModel = output.GetSemanticModel(tree);
		using EntityCache.Scope scope = EntityCache.EnterScope(EntityCache.GetOrCreate(output));
		return tree.GetRoot().DescendantNodes()
			.Where(node => node.IsCreateMethodInvocation())
			.Select(node => node.ExtractMockOrMockFactoryCreateSyntaxOrDefault(semanticModel, CancellationToken.None)
				.ToArray())
			.ToArray();
	}
}

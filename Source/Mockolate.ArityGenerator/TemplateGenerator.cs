using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Mockolate.ArityGenerator.Templates;

namespace Mockolate.ArityGenerator;

/// <summary>
///     Generates the types and members of the <c>Mockolate</c> library that exist once per number of parameters, from one
///     template each.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class TemplateGenerator : IIncrementalGenerator
{
	/// <inheritdoc />
	public void Initialize(IncrementalGeneratorInitializationContext context)
		=> context.RegisterPostInitializationOutput(static output =>
		{
			Add(output, "ReturnMethodSetup", ReturnMethodSetupTemplate.Render());
			Add(output, "VoidMethodSetup", VoidMethodSetupTemplate.Render());
			Add(output, "IndexerSetup", IndexerSetupTemplate.Render());
			Add(output, "MethodSetupInterfaces", MethodSetupInterfacesTemplate.Render());
			Add(output, "IndexerSetupInterfaces", IndexerSetupInterfacesTemplate.Render());
			Add(output, "GenericMethodSetup", GenericMethodSetupTemplate.Render());
			Add(output, "MockRegistry.Verify", MockRegistryVerifyTemplate.Render());
			Add(output, "SetupExtensions", SetupExtensionsTemplate.Render());
			Add(output, "ReturnsThrowsAsyncExtensions", ReturnsThrowsAsyncExtensionsTemplate.Render());
			Add(output, "MethodCountSources", MethodCountSourcesTemplate.Render());
			Add(output, "VerificationIndexerResult", VerificationIndexerResultTemplate.Render());
			Add(output, "MockRegistry.Indexers", MockRegistryIndexersTemplate.Render());
			Add(output, "IndexerRecords", IndexerRecordsTemplate.Render());
			Add(output, "MethodRecords", MethodRecordsTemplate.Render());
			Add(output, "MethodInvocation", MethodInvocationTemplate.Render());
			Add(output, "IndexerGetterAccess", IndexerAccessTemplate.RenderGetter());
			Add(output, "IndexerSetterAccess", IndexerAccessTemplate.RenderSetter());
			Add(output, "GenericMethodSetupInterfaces", GenericMethodSetupInterfacesTemplate.Render());
			Add(output, "TypeArguments", TypeArgumentsTemplate.Render());
			Add(output, "RefStructVoidMethodSetup", RefStructVoidMethodSetupTemplate.Render());
			Add(output, "RefStructReturnMethodSetup", RefStructReturnMethodSetupTemplate.Render());
			Add(output, "RefStructIndexerGetterSetup", RefStructIndexerGetterSetupTemplate.Render());
			Add(output, "RefStructIndexerSetterSetup", RefStructIndexerSetterSetupTemplate.Render());
			Add(output, "RefStructIndexerSetup", RefStructIndexerSetupTemplate.Render());
		});

	private static void Add(IncrementalGeneratorPostInitializationContext output, string name, string source)
		=> output.AddSource($"{name}.g.cs", SourceText.From(source, Encoding.UTF8));
}

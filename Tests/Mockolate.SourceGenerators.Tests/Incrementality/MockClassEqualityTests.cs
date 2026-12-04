using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Mockolate.SourceGenerators.Entities;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Tests.Incrementality;

public sealed partial class MockClassEqualityTests
{
	[Test]
	public async Task ReferenceEqualMockClasses_ShouldBeEqual()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(Source, "IBase");

		MockClass a = new([symbols[0],], compilation);

		await That(a.Equals(a)).IsTrue();
		await That(a.Equals(null)).IsFalse();
	}

	[Test]
	public async Task DiscoveredAndExplicitMockClassOfTheSameType_ShouldNotBeEqual()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(Source, "IBase");

		MockClass explicitMock = new([symbols[0],], compilation);
		MockClass discovered = new([symbols[0],], compilation, isDiscovered: true);

		await That(explicitMock.Equals(discovered)).IsFalse()
			.Because("the incremental cache must notice when a mock is no longer only discovered for auto-mocking");
		await That(explicitMock.IdentityKey).IsEqualTo(discovered.IdentityKey);
	}

	[Test]
	public async Task TwoDiscoveredMockClassesOfTheSameType_ShouldBeEqual()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(Source, "IBase");

		MockClass a = new([symbols[0],], compilation, isDiscovered: true);
		MockClass b = new([symbols[0],], compilation, isDiscovered: true);

		await That(a.Equals(b)).IsTrue();
		await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
	}

	[Test]
	public async Task TwoMockClassesWithDifferentConstructors_ShouldNotBeEqual()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(Source,
			"BaseWithCtor", "BaseWithIntCtor");

		MockClass a = new([symbols[0],], compilation);
		MockClass b = new([symbols[1],], compilation);

		await That(a.Equals(b)).IsFalse();
	}

	[Test]
	public async Task TwoMockClassesWithConstructorsThatDifferInUnscopedRef_ShouldNotBeEqual()
	{
		(Compilation scopedCompilation, INamedTypeSymbol[] scoped) = ParseSymbols(
			"public class RefBase { public RefBase(out int value) { value = 1; } }", "RefBase");
		(Compilation unscopedCompilation, INamedTypeSymbol[] unscoped) = ParseSymbols(
			"public class RefBase { public RefBase([System.Diagnostics.CodeAnalysis.UnscopedRef] out int value) { value = 1; } }", "RefBase");

		MockClass a = new([scoped[0],], scopedCompilation);
		MockClass b = new([unscoped[0],], unscopedCompilation);

		await That(a.Equals(b)).IsFalse()
			.Because("the mock constructor repeats the attribute");
	}

	[Test]
	public async Task TwoMockClassesOfTheSameType_WhenOnlyOneCompilationCanNameTheUnscopedRefAttribute_ShouldNotBeEqual()
	{
		const string polyfill =
			"namespace System.Diagnostics.CodeAnalysis { internal sealed class UnscopedRefAttribute : Attribute { } }";
		MetadataReference library = ExternalAssembly.Compile(
			polyfill + "public interface IRef { ref int Get([System.Diagnostics.CodeAnalysis.UnscopedRef] ref int value); }",
			"PolyfillLibrary", onNetStandard: true);
		CSharpCompilation withoutAttribute = CSharpCompilation.Create("Consumer", [],
			[..NetStandardReferences.All, library,],
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
		CSharpCompilation withPolyfill = withoutAttribute.AddSyntaxTrees(CSharpSyntaxTree.ParseText(polyfill));

		MockClass a = CreateInScope(withoutAttribute, "IRef");
		MockClass b = CreateInScope(withPolyfill, "IRef");

		await That(a.Equals(b)).IsFalse()
			.Because("the mock repeats the attribute only when it can name it");
	}

	private static MockClass CreateInScope(Compilation compilation, string typeName)
	{
		using EntityCache.Scope scope = EntityCache.EnterScope(EntityCache.GetOrCreate(compilation));
		return new MockClass([compilation.GetTypeByMetadataName(typeName)!,], compilation);
	}

	[Test]
	public async Task TwoMockClassesWithMethodsThatDifferInScoped_ShouldNotBeEqual()
	{
		(Compilation unscopedCompilation, INamedTypeSymbol[] unscoped) = ParseSymbols(
			"public interface IRef { ref int Get(ref int value); }", "IRef");
		(Compilation scopedCompilation, INamedTypeSymbol[] scoped) = ParseSymbols(
			"public interface IRef { ref int Get(scoped ref int value); }", "IRef");

		MockClass a = new([unscoped[0],], unscopedCompilation);
		MockClass b = new([scoped[0],], scopedCompilation);

		await That(a.Equals(b)).IsFalse()
			.Because("the mock repeats the scoped modifier");
	}

	[Test]
	public async Task TwoMockClassesWithMethodsThatDifferInUnscopedRef_ShouldNotBeEqual()
	{
		(Compilation scopedCompilation, INamedTypeSymbol[] scoped) = ParseSymbols(
			"public interface IRef { ref int Get(ref int value); }", "IRef");
		(Compilation unscopedCompilation, INamedTypeSymbol[] unscoped) = ParseSymbols(
			"public interface IRef { ref int Get([System.Diagnostics.CodeAnalysis.UnscopedRef] ref int value); }", "IRef");

		MockClass a = new([scoped[0],], scopedCompilation);
		MockClass b = new([unscoped[0],], unscopedCompilation);

		await That(a.Equals(b)).IsFalse()
			.Because("the mock repeats the attribute");
	}

	[Test]
	public async Task TwoMockClassesWithIndexersThatDifferInTheRefKindOfTheirKey_ShouldNotBeEqual()
	{
		(Compilation inCompilation, INamedTypeSymbol[] inKey) = ParseSymbols(
			"public interface IKeyed { int this[in int key] { get; } }", "IKeyed");
		(Compilation refReadOnlyCompilation, INamedTypeSymbol[] refReadOnlyKey) = ParseSymbols(
			"public interface IKeyed { int this[ref readonly int key] { get; } }", "IKeyed");

		MockClass a = new([inKey[0],], inCompilation);
		MockClass b = new([refReadOnlyKey[0],], refReadOnlyCompilation);

		await That(a.Equals(b)).IsFalse()
			.Because("both keys are set up alike, but the mock repeats the declared modifier");
	}

	[Test]
	public async Task MethodThatSharesTheSurfaceOfAnOverload_ShouldNotEqualTheSameMethodWithoutIt()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(
			"public interface IRun { void Run(int value); void Run(in int value); }", "IRun");

		MockClass mock = new([symbols[0],], compilation);
		Method overload = mock.Methods.AsArray()[1];

		await That(overload.SharesSurfaceOfOverload).IsTrue();
		await That(overload.Equals(overload with { SharesSurfaceOfOverload = false, })).IsFalse()
			.Because("the mock records the calls of such a method for its overload");
	}

	[Test]
	public async Task TwoMockClassesWithDifferentConstructorsWithoutArguments_ShouldNotBeEqual()
	{
		(Compilation unrelatedCompilation, INamedTypeSymbol[] unrelated) = ParseSymbols(
			"public class A { } public class B { }" + ParamsConstructorsSource, "ParamsBase");
		(Compilation derivedCompilation, INamedTypeSymbol[] derived) = ParseSymbols(
			"public class A : B { } public class B { }" + ParamsConstructorsSource, "ParamsBase");

		MockClass a = new([unrelated[0],], unrelatedCompilation);
		MockClass b = new([derived[0],], derivedCompilation);

		await That(a.ConstructorWithoutArguments).IsEqualTo(0)
			.Because("C# reports new ParamsBase() as ambiguous, so the first declared constructor is used");
		await That(b.ConstructorWithoutArguments).IsEqualTo(1)
			.Because("the implicit conversion from A[] to B[] makes the params A[] constructor better");
		await That(a.Equals(b)).IsFalse();
	}

	[Test]
	public async Task TwoMockClassesWithSameRootAndSameAdditionals_ShouldBeEqual()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(Source,
			"IBase", "IExtraA");

		MockClass a = new([symbols[0], symbols[1],], compilation);
		MockClass b = new([symbols[0], symbols[1],], compilation);

		await That(a.Equals(b)).IsTrue();
		await That(a.GetHashCode()).IsEqualTo(b.GetHashCode());
	}

	[Test]
	public async Task TwoMockClassesWithSameRootButDifferentAdditionals_ShouldNotBeEqual()
	{
		(Compilation compilation, INamedTypeSymbol[] symbols) = ParseSymbols(Source,
			"IBase", "IExtraA", "IExtraB");

		MockClass a = new([symbols[0], symbols[1],], compilation);
		MockClass b = new([symbols[0], symbols[2],], compilation);

		await That(a.Equals(b)).IsFalse();
		await That(a.Equals((object?)b)).IsFalse();
	}

	[Test]
	public async Task TwoMockClassesOfTheSameType_WhenABaseClassGetsANonOverridableMember_ShouldNotBeEqual()
	{
		(Compilation compilationA, INamedTypeSymbol[] symbolsA) = ParseSymbols(
			"public class MyBase { } public class MyClass : MyBase { }", "MyClass");
		(Compilation compilationB, INamedTypeSymbol[] symbolsB) = ParseSymbols(
			"public class MyBase { public int Mock; } public class MyClass : MyBase { }", "MyClass");

		MockClass a = new([symbolsA[0],], compilationA);
		MockClass b = new([symbolsB[0],], compilationB);

		await That(a.Equals(b)).IsFalse()
			.Because("the names of the generated members depend on the members that the mock cannot override");
	}

	[Test]
	public async Task TwoMockClassesOfTheSameType_WhenNonOverridableMembersAreReordered_ShouldBeEqual()
	{
		(Compilation compilationA, INamedTypeSymbol[] symbolsA) = ParseSymbols(
			"public class MyClass { public void First() { } public void Second() { } }", "MyClass");
		(Compilation compilationB, INamedTypeSymbol[] symbolsB) = ParseSymbols(
			"public class MyClass { public void Second() { } public void First() { } }", "MyClass");

		MockClass a = new([symbolsA[0],], compilationA);
		MockClass b = new([symbolsB[0],], compilationB);

		await That(a.Equals(b)).IsTrue()
			.Because("the order of members that the mock does not override does not change the generated code");
	}

	[Test]
	public async Task TwoMockClassesOfTheSameType_WhenANonOverridableMemberBecomesInaccessible_ShouldNotBeEqual()
	{
		(Compilation compilationA, INamedTypeSymbol[] symbolsA) = ParseSymbols(
			"public class MyBase { public int Mock; } public class MyClass : MyBase { }", "MyClass");
		(Compilation compilationB, INamedTypeSymbol[] symbolsB) = ParseSymbols(
			"public class MyBase { protected int Mock; } public class MyClass : MyBase { }", "MyClass");

		MockClass a = new([symbolsA[0],], compilationA);
		MockClass b = new([symbolsB[0],], compilationB);

		await That(a.Equals(b)).IsFalse()
			.Because("the name of the mock accessor depends on the members that the test can access");
	}

	private const string Source = """
	                              public interface IBase { }
	                              public interface IExtraA { }
	                              public interface IExtraB { }
	                              public class BaseWithCtor
	                              {
	                                  public BaseWithCtor() { }
	                              }
	                              public class BaseWithIntCtor
	                              {
	                                  public BaseWithIntCtor(int v) { }
	                              }
	                              """;

	private const string ParamsConstructorsSource = """
	                                                public abstract class ParamsBase
	                                                {
	                                                    protected ParamsBase(params B[] values) { }
	                                                    protected ParamsBase(params A[] values) { }
	                                                }
	                                                """;

	private static (Compilation Compilation, INamedTypeSymbol[] Symbols) ParseSymbols(string source,
		params string[] names)
	{
		SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
		CSharpCompilation compilation = CSharpCompilation.Create(
			"TestAssembly",
			[tree,],
			[MetadataReference.CreateFromFile(typeof(object).Assembly.Location),],
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
		SemanticModel model = compilation.GetSemanticModel(tree);
		INamedTypeSymbol[] symbols = names.Select(name =>
		{
			BaseTypeDeclarationSyntax declaration = tree.GetRoot().DescendantNodes()
				.OfType<BaseTypeDeclarationSyntax>()
				.First(t => t.Identifier.Text == name);
			return model.GetDeclaredSymbol(declaration)!;
		}).ToArray();
		return (compilation, symbols);
	}
}

using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Mockolate.SourceGenerators.Entities;

namespace Mockolate.SourceGenerators.Tests.Incrementality;

public sealed partial class MethodEqualityComparerTests
{
	[Test]
	public async Task WhenBothMethodsAreNull_ShouldReturnTrue()
	{
		IEqualityComparer<Method> comparer = Method.ContainingTypeIndependentEqualityComparer;

		bool result = comparer.Equals(null, null);

		await That(result).IsTrue();
	}

	[Test]
	public async Task WhenLeftMethodIsNull_ShouldReturnFalse()
	{
		IEqualityComparer<Method> comparer = Method.ContainingTypeIndependentEqualityComparer;
		Method right = CreateMethod("public class C { public void Foo() {} }", "Foo");

		bool result = comparer.Equals(null, right);

		await That(result).IsFalse();
	}

	[Test]
	public async Task WhenMethodsHaveDifferentNames_ShouldReturnFalse()
	{
		IEqualityComparer<Method> comparer = Method.ContainingTypeIndependentEqualityComparer;
		Method left = CreateMethod("public class C { public void Foo() {} }", "Foo");
		Method right = CreateMethod("public class C { public void Bar() {} }", "Bar");

		bool result = comparer.Equals(left, right);

		await That(result).IsFalse();
	}

	[Test]
	public async Task WhenMethodsHaveDifferentParameterCount_ShouldReturnFalse()
	{
		IEqualityComparer<Method> comparer = Method.ContainingTypeIndependentEqualityComparer;
		Method left = CreateMethod("public class C { public void Foo() {} }", "Foo");
		Method right = CreateMethod("public class C { public void Foo(int x) {} }", "Foo");

		bool result = comparer.Equals(left, right);

		await That(result).IsFalse();
	}

	[Test]
	[Arguments("public void Foo<T>(T x) {}", "public void Foo<U>(U y) {}", true)]
	[Arguments("public T Foo<T>() => default!;", "public U Foo<U>() => default!;", true)]
	[Arguments("public void Foo<T1, T2>(System.Collections.Generic.Dictionary<T1, T2[]> x) {}", "public void Foo<TKey, TValue>(System.Collections.Generic.Dictionary<TKey, TValue[]> x) {}", true)]
	[Arguments("public void Foo<T1, T2>(T1 x) {}", "public void Foo<T1, T2>(T2 x) {}", false)]
	[Arguments("public void Foo<T>(T x) {}", "public void Foo<T, U>(T x) {}", false)]
	[Arguments("public void Foo<T>(T x) {}", "public void Foo(int x) {}", false)]
	[Arguments("public void Foo<T>(T x) {}", "public void Foo<U>(T x) {}", false)]
	[Arguments("public void Foo(string x) {}", "public void Foo(string? y) {}", true)]
	[Arguments("public void Foo(ref int x) {}", "public void Foo(in int x) {}", false)]
	public async Task WhenMethodsHaveTheSameName_ShouldCompareTypeParametersByPosition(string leftMethod, string rightMethod, bool expected)
	{
		IEqualityComparer<Method> comparer = Method.ContainingTypeIndependentEqualityComparer;
		Method left = CreateMethod($"public class T {{ }} public class C {{ {leftMethod} }}", "Foo");
		Method right = CreateMethod($"public class T {{ }} public class C {{ {rightMethod} }}", "Foo");

		bool result = comparer.Equals(left, right);

		await That(result).IsEqualTo(expected);
		await That(comparer.GetHashCode(left)).IsEqualTo(comparer.GetHashCode(right))
			.Because("the hash code must not depend on the names of the type parameters");
	}

	[Test]
	public async Task WhenRightMethodIsNull_ShouldReturnFalse()
	{
		IEqualityComparer<Method> comparer = Method.ContainingTypeIndependentEqualityComparer;
		Method left = CreateMethod("public class C { public void Foo() {} }", "Foo");

		bool result = comparer.Equals(left, null);

		await That(result).IsFalse();
	}

	private static Method CreateMethod(string source, string methodName)
	{
		SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
		CSharpCompilation compilation = CSharpCompilation.Create(
			"TestAssembly",
			[tree,],
			[MetadataReference.CreateFromFile(typeof(object).Assembly.Location),],
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
		SemanticModel model = compilation.GetSemanticModel(tree);
		MethodDeclarationSyntax declaration = tree.GetRoot().DescendantNodes()
			.OfType<MethodDeclarationSyntax>()
			.First(m => m.Identifier.Text == methodName);
		IMethodSymbol symbol = model.GetDeclaredSymbol(declaration)!;
		return new Method(symbol, null);
	}
}

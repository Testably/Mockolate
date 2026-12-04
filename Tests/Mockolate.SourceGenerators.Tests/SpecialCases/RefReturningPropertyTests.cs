namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class RefReturningPropertyTests
{
	[Test]
	[Arguments("ref int Value { get; }", "int", "Value")]
	[Arguments("ref readonly string Value { get; }", "string", "Value")]
	[Arguments("ref List<T> Value { get; }", "global::System.Collections.Generic.List<int>", "Value")]
	[Arguments("ref T Value { get; }", "int", "Value")]
	[Arguments("ref int this[int index] { get; }", "int", "this__")]
	[Arguments("ref readonly string this[string key, int index] { get; }", "string", "this__")]
	[Arguments("ref T this[T key, int a, int b, int c, int d] { get; }", "int", "this__")]
	public async Task WithInterface_ShouldReturnAReferenceToTheStorageOfTheMock(string member, string storedType,
		string storageSuffix)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using System.Collections.Generic;
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = IFoo<int>.CreateMock();
		                                             }
		                                         }

		                                         public interface IFoo<T>
		                                         {
		                                             {{member}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo_int.g.cs").WhoseValue
			.Contains($"private {storedType} _refReturnStorage_global__MyCode_IFoo_int__{storageSuffix};").And
			.Contains($"return ref this._refReturnStorage_global__MyCode_IFoo_int__{storageSuffix};");
	}

	[Test]
	[Arguments("public abstract ref int Value { get; }")]
	[Arguments("public abstract ref readonly string Value { get; }")]
	[Arguments("public virtual ref int Value => throw new System.NotSupportedException();")]
	[Arguments("protected abstract ref int Value { get; }")]
	[Arguments("protected internal virtual ref readonly string Value => throw new System.NotSupportedException();")]
	[Arguments("public abstract ref int this[int index] { get; }")]
	[Arguments("public virtual ref readonly string this[string key] => throw new System.NotSupportedException();")]
	[Arguments("protected virtual ref int this[long index] => throw new System.NotSupportedException();")]
	public async Task WithClass_ShouldReturnAReferenceToTheStorageOfTheMock(string member)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = Foo.CreateMock();
		                                             }
		                                         }

		                                         public abstract class Foo
		                                         {
		                                             {{member}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("return ref this._refReturnStorage_global__MyCode_Foo_");
	}

	[Test]
	public async Task WithStaticAbstractProperty_ShouldStoreTheValuePerThread()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IFoo.CreateMock();
		                                           }
		                                       }

		                                       public interface IFoo
		                                       {
		                                           static abstract ref int Value { get; }
		                                           static abstract ref readonly string Name { get; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("""
			          		[global::System.ThreadStatic]
			          		private static int _refReturnStorage_global__MyCode_IFoo_Value;
			          """).IgnoringNewlineStyle().And
			.Contains("return ref global::Mockolate.Mock.IFoo._refReturnStorage_global__MyCode_IFoo_Value;").And
			.Contains("return ref global::Mockolate.Mock.IFoo._refReturnStorage_global__MyCode_IFoo_Name;");
	}

	[Test]
	public async Task WithClashingNames_ShouldUseUniqueStorageNames()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IFoo.CreateMock();
		                                           }
		                                       }

		                                       public interface IFoo
		                                       {
		                                           ref int this[int index] { get; }
		                                           ref string this[string key] { get; }
		                                           ref int Value { get; }
		                                           int _refReturnStorage_global__MyCode_IFoo_Value { get; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("private int _refReturnStorage_global__MyCode_IFoo_this__;").And
			.Contains("private string _refReturnStorage_global__MyCode_IFoo_this___2;").And
			.Contains("private int _refReturnStorage_global__MyCode_IFoo_Value_2;");
	}

	[Test]
	public async Task WithAdditionalInterface_ShouldStoreTheValuePerInterface()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IFoo.CreateMock().Implementing<IBar>();
		                                           }
		                                       }

		                                       public interface IFoo
		                                       {
		                                           ref int Value { get; }
		                                       }

		                                       public interface IBar
		                                       {
		                                           ref int Value { get; }
		                                           ref readonly string this[int index] { get; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo__IBar.g.cs").WhoseValue
			.Contains("ref int global::MyCode.IBar.Value").And
			.Contains("return ref this._refReturnStorage_global__MyCode_IBar_Value;").And
			.Contains("return ref this._refReturnStorage_global__MyCode_IBar_this__;");
	}

	[Test]
	[Arguments("ref Span<int> Value { get; }", "properties returning a ref struct by reference are not supported. Property 'global::MyCode.IFoo.Value'")]
	[Arguments("ref readonly ReadOnlySpan<char> Value { get; }", "properties returning a ref struct by reference are not supported. Property 'global::MyCode.IFoo.Value'")]
	[Arguments("ref Span<int> this[int index] { get; }", "indexers returning a ref struct by reference are not supported. Indexer 'global::MyCode.IFoo.this[]'")]
	[Arguments("ref MyRefStruct Value { get; }", "properties of a non-span ref struct type are not supported. Property 'global::MyCode.IFoo.Value'")]
	[Arguments("ref readonly MyRefStruct this[int index] { get; }", "indexers returning a non-span ref struct are not supported. Indexer 'global::MyCode.IFoo.this[]'")]
	public async Task WithRefStruct_ShouldThrowWithoutStorageOrSetup(string member, string reason)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using System;
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = IFoo.CreateMock();
		                                             }
		                                         }

		                                         public ref struct MyRefStruct { }

		                                         public interface IFoo
		                                         {
		                                             {{member}}
		                                             int Count { get; }
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"throw new global::System.NotSupportedException(\"Mockolate: {reason}.\");").And
			.DoesNotContain("_refReturnStorage_").And
			.Contains("global::Mockolate.Setup.IPropertyGetterOnlySetup<int> Count").And
			.DoesNotContain("SpanWrapper").Because("the member gets no setup").And
			.DoesNotContain("MyRefStruct>").Because("the member gets no setup");
	}

	[Test]
	[Arguments("public virtual ref Span<int> Value => throw new System.NotSupportedException();")]
	[Arguments("public virtual ref MyRefStruct Value => throw new System.NotSupportedException();")]
	public async Task WithRefStruct_WhenVirtual_ShouldThrowInsteadOfForwardingToTheBaseClass(string member)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using System;
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = Foo.CreateMock();
		                                             }
		                                         }

		                                         public ref struct MyRefStruct { }

		                                         public abstract class Foo
		                                         {
		                                             {{member}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("throw new global::System.NotSupportedException(\"Mockolate: properties").And
			.DoesNotContain("base.Value");
	}
}

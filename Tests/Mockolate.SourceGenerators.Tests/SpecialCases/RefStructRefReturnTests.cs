using System.Linq;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class RefStructRefReturnTests
{
	private const string Reason = "Mockolate: methods returning a ref struct by reference are not supported.";

	[Test]
	[Arguments("ref Span<int> Get();")]
	[Arguments("ref readonly Span<int> Get();")]
	[Arguments("ref ReadOnlySpan<int> Get();")]
	[Arguments("ref readonly ReadOnlySpan<char> Get();")]
	[Arguments("ref Span<int> Get(int index, string name);")]
	[Arguments("ref Span<int> Get(ref Span<int> first, ref Span<int> second);")]
	[Arguments("ref Span<int> Get(Span<int> span);")]
	[Arguments("ref Span<int> Get(MyRefStruct value);")]
	[Arguments("ref Span<T> Get<T>();")]
	[Arguments("ref readonly ReadOnlySpan<T> Get<T>(int index);")]
	[Arguments("ref Span<T> Get<T>(T value) where T : struct;")]
	[Arguments("ref Span<KeyValuePair<TKey, TValue>> Get<TKey, TValue>() where TKey : notnull;")]
	public async Task WithInterface_ShouldThrowWithoutStorageOrSetup(string method)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using System;
		                                         using System.Collections.Generic;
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
		                                             {{method}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"throw new global::System.NotSupportedException(\"{Reason} Method 'global::MyCode.IFoo.Get").And
			.DoesNotContain("_refReturnStorage_").And
			.DoesNotContain("RefReturnStorage_Get").And
			.DoesNotContain("ReturnMethodSetup");
	}

	[Test]
	[Arguments("public abstract ref Span<int> Get();")]
	[Arguments("public abstract ref readonly ReadOnlySpan<T> Get<T>();")]
	[Arguments("public virtual ref Span<int> Get(ref Span<int> span) => ref span;")]
	[Arguments("public virtual ref Span<T> Get<T>(ref Span<T> span) => ref span;")]
	[Arguments("protected abstract ref Span<int> Get();")]
	[Arguments("protected internal virtual ref readonly Span<int> Get(ref Span<int> span) => ref span;")]
	public async Task WithClass_ShouldThrowWithoutStorageOrSetup(string method)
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

		                                         public abstract class Foo
		                                         {
		                                             {{method}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains($"throw new global::System.NotSupportedException(\"{Reason} Method 'global::MyCode.Foo.Get").And
			.DoesNotContain("_refReturnStorage_").And
			.DoesNotContain("RefReturnStorage_Get").And
			.DoesNotContain("ReturnMethodSetup").And
			.DoesNotContain("base.Get");
	}

	[Test]
	[Arguments("public delegate ref Span<int> Foo();", "Foo")]
	[Arguments("public delegate ref readonly ReadOnlySpan<int> Foo(int index);", "Foo")]
	[Arguments("public delegate ref Span<T> Foo<T>();", "Foo<int>")]
	public async Task WithDelegate_ShouldThrowWithoutStorageOrSetup(string @delegate, string mockedType)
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
		                                                 _ = {{mockedType}}.CreateMock();
		                                             }
		                                         }

		                                         {{@delegate}}
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey($"Mock.{mockedType.Replace('<', '_').Replace(">", "")}.g.cs").WhoseValue
			.Contains($"throw new global::System.NotSupportedException(\"{Reason} Method '").And
			.DoesNotContain("_refReturnStorage").And
			.DoesNotContain("ReturnMethodSetup");
	}

	[Test]
	public async Task WithOtherMembers_ShouldKeepTheirSetupAndStorage()
	{
		GeneratorResult result = Generator.Run("""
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

		                                       public interface IFoo
		                                       {
		                                           ref Span<int> GetSpan();
		                                           ref int GetValue();
		                                           ref T GetGeneric<T>();
		                                           Span<int> GetSpanByValue();
		                                           int GetCount();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"{Reason} Method 'global::MyCode.IFoo.GetSpan'").And
			.Contains("private int _refReturnStorage_global__MyCode_IFoo_GetValue;").And
			.Contains("private static class RefReturnStorage_GetGeneric_T_<TValue>").And
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<global::Mockolate.Setup.SpanWrapper<int>> GetSpanByValue()").And
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()");
		await That(result.Sources["Mock.IFoo.g.cs"].Split('\n').Where(line => line.Contains("GetSpan(")))
			.HasCount(2).Because("only the method with its documentation is emitted, without setup or verify");
	}

	[Test]
	public async Task WithNonSpanRefStruct_ShouldKeepTheReasonOfTheNonSpanRefStruct()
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

		                                       public ref struct MyRefStruct { }

		                                       public interface IFoo
		                                       {
		                                           ref MyRefStruct Get();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("Mockolate: methods returning a non-span ref struct are not supported. Method 'global::MyCode.IFoo.Get'.");
	}
}

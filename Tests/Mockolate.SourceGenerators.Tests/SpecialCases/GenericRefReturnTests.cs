using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class GenericRefReturnTests
{
	[Test]
	[Arguments("ref T Get<T>();", "T")]
	[Arguments("ref readonly T Get<T>();", "T")]
	[Arguments("ref List<T> Get<T>();", "global::System.Collections.Generic.List<T>")]
	[Arguments("ref T[] Get<T>();", "T[]")]
	[Arguments("ref T? Get<T>();", "T?")]
	[Arguments("ref T? Get<T>() where T : struct;", "T?")]
	[Arguments("ref T? Get<T>() where T : class;", "T?")]
	[Arguments("ref T Get<T>() where T : struct;", "T")]
	[Arguments("ref T Get<T>() where T : class;", "T")]
	[Arguments("ref T Get<T>() where T : unmanaged;", "T")]
	[Arguments("ref T Get<T>() where T : notnull;", "T")]
	[Arguments("ref T Get<T>() where T : new();", "T")]
	[Arguments("ref T Get<T>() where T : System.Exception;", "T")]
	[Arguments("ref T Get<T>() where T : System.IComparable<T>;", "T")]
	[Arguments("ref TValue Get<TKey, TValue>(TKey key) where TKey : notnull;", "TValue")]
	public async Task WithInterface_ShouldStoreTheValuePerMockAndReturnType(string method, string storedType)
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
		                                                 _ = IFoo.CreateMock();
		                                             }
		                                         }

		                                         public interface IFoo
		                                         {
		                                             {{method}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("global::System.Runtime.CompilerServices.ConditionalWeakTable<object, global::System.Runtime.CompilerServices.StrongBox<TValue>>").And
			.Contains($"<{storedType}>.Set(this, ").And
			.DoesNotContain("_refReturnStorage_");
	}

	[Test]
	[Arguments("public abstract ref T Get<T>();")]
	[Arguments("public abstract ref readonly T Get<T>();")]
	[Arguments("public virtual ref T Get<T>() => throw new System.NotSupportedException();")]
	[Arguments("protected abstract ref T Get<T>() where T : struct;")]
	[Arguments("protected internal abstract ref List<T> Get<T>() where T : class;")]
	public async Task WithClass_ShouldStoreTheValuePerMockAndReturnType(string method)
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
			.Contains("private static class RefReturnStorage_Get_T_<TValue>").And
			.Contains(".Set(this, ").And
			.DoesNotContain("_refReturnStorage_");
	}

	[Test]
	public async Task WithOverloads_ShouldDeclareOneStoragePerMethod()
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
		                                           ref T Get<T>();
		                                           ref T Get<T>(int index);
		                                           ref T Get<T>(string key);
		                                           ref TOther Get<T, TOther>(T key);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("private static class RefReturnStorage_Get_T_<TValue>").And
			.Contains("private static class RefReturnStorage_Get_T__2<TValue>").And
			.Contains("private static class RefReturnStorage_Get_T__3<TValue>").And
			.Contains("private static class RefReturnStorage_Get_T__TOther_<TValue>");
	}

	[Test]
	public async Task WithGenericType_ShouldKeepTheFieldForTheTypeParameterOfTheType()
	{
		GeneratorResult result = Generator.Run("""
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
		                                           ref T Get();
		                                           ref TOther GetOther<TOther>();
		                                           ref KeyValuePair<T, TOther> GetPair<TOther>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo_int.g.cs").WhoseValue
			.Contains("private int _refReturnStorage_global__MyCode_IFoo_int__Get;").And
			.Contains("RefReturnStorage_GetOther_TOther_<TOther>.Set(this, ").And
			.Contains("RefReturnStorage_GetPair_TOther_<global::System.Collections.Generic.KeyValuePair<int, TOther>>.Set(this, ");
	}

	[Test]
	public async Task WithMembersNamedLikeTheStorage_ShouldRenameTheStorage()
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
		                                           ref T Get<T>();
		                                           int RefReturnStorage_Get_T_ { get; }
		                                           int TValue { get; }
		                                           int Value { get; }
		                                           int Boxes { get; }
		                                           void Set(object mock, int value);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("return ref RefReturnStorage_Get_T__1<T>.Set(this, ");
	}

	[Test]
	public async Task WithGenericMethodNamedLikeTheStorage_ShouldRenameTheStorage()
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
		                                           ref T Get<T>();
		                                           void RefReturnStorage_Get_T_<TValue>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("return ref RefReturnStorage_Get_T__1<T>.Set(this, ");
	}

	[Test]
	public async Task WithOverloads_WhenMembersAreNamedLikeTheStorage_ShouldNotRenameItToTheStorageOfAnotherOverload()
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
		                                           ref T Get<T>();
		                                           ref T Get<T>(int index);
		                                           int RefReturnStorage_Get_T_ { get; }
		                                           int RefReturnStorage_Get_T__1 { get; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("private static class RefReturnStorage_Get_T__3<TValue>").And
			.Contains("private static class RefReturnStorage_Get_T__2<TValue>");
	}

	[Test]
	public async Task WithAdditionalInterface_WhenTheClassHasMembersNamedLikeTheStorage_ShouldRenameTheStorage()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = Foo.CreateMock().Implementing<IBar>();
		                                           }
		                                       }

		                                       public abstract class Foo
		                                       {
		                                           public virtual int RefReturnStorage_Get_T_ { get; set; }
		                                           public int RefReturnStorage_Peek_T_;
		                                       }

		                                       public interface IBar
		                                       {
		                                           ref T Get<T>();
		                                           ref readonly T Peek<T>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo__IBar.g.cs").WhoseValue
			.Contains("return ref RefReturnStorage_Get_T__1<T>.Set(this, ").And
			.Contains("return ref RefReturnStorage_Peek_T__1<T>.Set(this, ");
	}

	[Test]
	public async Task WithRefStructParameter_ShouldReturnAReferenceToTheStorage()
	{
		GeneratorResult result = Generator.Run([
			"""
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

			public readonly ref struct Packet;

			public interface IFoo
			{
			    ref T Get<T>(Packet packet);
			    ref readonly T Peek<T>(Packet packet);
			}
			""",
		], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("return ref RefReturnStorage_Get_T_<T>.Set(this, setup.Invoke(packet, () => default!));").And
			.Contains("return ref RefReturnStorage_Peek_T_<T>.Set(this, setup.Invoke(packet, () => default!));");
	}

	[Test]
	[Arguments("IFoo", "public interface IFoo", "ref int Get(Packet packet);", "ref readonly string Peek(Packet packet);")]
	[Arguments("Foo", "public abstract class Foo", "public abstract ref int Get(Packet packet);", "protected abstract ref readonly string Peek(Packet packet);")]
	public async Task WithRefStructParameter_WhenTheMethodIsNotGeneric_ShouldReturnAReferenceToTheField(
		string name, string declaration, string get, string peek)
	{
		GeneratorResult result = Generator.Run([
			$$"""
			  #nullable enable
			  using Mockolate;

			  namespace MyCode;

			  public class Program
			  {
			      public static void Main(string[] args)
			      {
			          _ = {{name}}.CreateMock();
			      }
			  }

			  public readonly ref struct Packet;

			  {{declaration}}
			  {
			      {{get}}
			      {{peek}}
			  }
			  """,
		], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey($"Mock.{name}.g.cs").WhoseValue
			.Contains($"this._refReturnStorage_global__MyCode_{name}_Get = setup.Invoke(packet, () => default!);").And
			.Contains($"return ref this._refReturnStorage_global__MyCode_{name}_Get;").And
			.Contains($"return ref this._refReturnStorage_global__MyCode_{name}_Peek;");
	}

	[Test]
	public async Task WithStaticAbstractMethod_ShouldStoreTheValuePerThread()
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
		                                           static abstract ref T Get<T>();
		                                           static abstract ref readonly T Peek<T>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("[global::System.ThreadStatic]").And
			.Contains("return ref RefReturnStorage_Get_T_<T>.Set(").And
			.Contains("return ref RefReturnStorage_Peek_T_<T>.Set(").And
			.DoesNotContain(".Set(this, ").And
			.DoesNotContain("ConditionalWeakTable");
	}

	[Test]
	public async Task WithAdditionalInterface_ShouldStoreTheValuesOfBothInterfaces()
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
		                                           ref T Get<T>();
		                                       }

		                                       public interface IBar
		                                       {
		                                           ref T Get<T>();
		                                           ref readonly T Peek<T>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo__IBar.g.cs").WhoseValue
			.Contains("private static class RefReturnStorage_Get_T_<TValue>").And
			.Contains("private static class RefReturnStorage_Get_T__2<TValue>").And
			.Contains("private static class RefReturnStorage_Peek_T_<TValue>");
	}

	[Test]
	public async Task WithAdditionalInterface_WhenTheClassAlreadyImplementsIt_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = Foo.CreateMock().Implementing<IBar>();
		                                           }
		                                       }

		                                       public abstract class Foo : IBar
		                                       {
		                                           public abstract ref T Get<T>();
		                                           ref readonly T IBar.Peek<T>() => throw new System.NotSupportedException();
		                                       }

		                                       public interface IBar
		                                       {
		                                           ref T Get<T>();
		                                           ref readonly T Peek<T>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task WithAutoMocking_WhenTheInterfaceIsOnlyReachableThroughAReturnType_ShouldCompile()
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
		                                           IBar Bar { get; }
		                                       }

		                                       public interface IBar
		                                       {
		                                           ref T Get<T>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBar.g.cs");
	}
}

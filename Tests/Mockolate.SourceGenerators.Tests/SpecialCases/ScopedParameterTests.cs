using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class ScopedParameterTests
{
	[Test]
	[Arguments("ref int Get(scoped Packet packet);", "ref int Get(scoped global::MyCode.Packet packet)")]
	[Arguments("Span<int> Get(scoped Span<int> span);", "Span<int> Get(scoped global::System.Span<int> span)")]
	[Arguments("Span<int> Get(scoped ReadOnlySpan<int> span, Span<int> other);",
		"Span<int> Get(scoped global::System.ReadOnlySpan<int> span, global::System.Span<int> other)")]
	[Arguments("ref int Get(scoped ref int value);", "ref int Get(scoped ref int value)")]
	[Arguments("ref readonly int Get(scoped in int value);", "ref readonly int Get(scoped in int value)")]
	[Arguments("ref readonly int Get(scoped ref readonly int value);", "ref readonly int Get(scoped ref readonly int value)")]
	[Arguments("Span<int> Get(scoped ref Span<int> span);", "Span<int> Get(scoped ref global::System.Span<int> span)")]
	[Arguments("void Run(scoped Packet packet);", "void Run(scoped global::MyCode.Packet packet)")]
	[Arguments("void Run(scoped ref int value);", "void Run(scoped ref int value)")]
	[Arguments("Packet Get<T>(scoped Packet packet, T value);", "Packet Get<T>(scoped global::MyCode.Packet packet, T value)")]
	public async Task WithInterfaceMethod_ShouldRepeatTheScopedModifier(string method, string expected)
	{
		GeneratorResult result = Run($$"""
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

		                                         public ref struct Packet { public int Id; }

		                                         public interface IFoo
		                                         {
		                                             {{method}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(expected);
	}

	[Test]
	[Arguments("public abstract Span<int> Get(scoped Span<int> span);", "override global::System.Span<int> Get(scoped global::System.Span<int> span)")]
	[Arguments("public virtual Span<int> Get(scoped Span<int> span) => default;", "override global::System.Span<int> Get(scoped global::System.Span<int> span)")]
	[Arguments("public virtual ref int Get(scoped ref int value, ref int other) => ref other;", "override ref int Get(scoped ref int value, ref int other)")]
	[Arguments("protected virtual Span<int> Get(scoped Span<int> span) => default;", "override global::System.Span<int> Get(scoped global::System.Span<int> span)")]
	public async Task WithClassMethod_ShouldRepeatTheScopedModifier(string method, string expected)
	{
		GeneratorResult result = Run($$"""
		                                         #nullable enable
		                                         using System;
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = MyBase.CreateMock();
		                                             }
		                                         }

		                                         public abstract class MyBase
		                                         {
		                                             {{method}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains(expected);
	}

	[Test]
	public async Task WithIndexer_ShouldRepeatTheScopedModifier()
	{
		GeneratorResult result = Run("""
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
		                                           Span<int> this[scoped ReadOnlySpan<char> key] { get; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("this[scoped global::System.ReadOnlySpan<char> key]");
	}

	[Test]
	public async Task WithDelegate_ShouldRepeatTheScopedModifier()
	{
		GeneratorResult result = Run("""
		                                       #nullable enable
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = Selector.CreateMock();
		                                           }
		                                       }

		                                       public delegate Span<int> Selector(scoped Span<int> span, scoped ref int value);
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Selector.g.cs").WhoseValue
			.Contains("scoped global::System.Span<int> span, scoped ref int value");
	}

	[Test]
	public async Task WithConstructor_ShouldRepeatTheScopedModifier()
	{
		GeneratorResult result = Run("""
		                                       #nullable enable
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = MyBase.CreateMock([1,]);
		                                           }
		                                       }

		                                       public abstract class MyBase
		                                       {
		                                           protected MyBase(scoped ref int value) { }
		                                           public abstract Span<int> Get(scoped Span<int> span);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains("scoped ref int value");
	}

	[Test]
	public async Task WithSiblingInterfaces_ShouldRepeatTheScopedModifierInTheExplicitImplementation()
	{
		GeneratorResult result = Run("""
		                                       #nullable enable
		                                       using System;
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
		                                           Span<int> Get(scoped Span<int> span);
		                                       }

		                                       public interface IBar
		                                       {
		                                           Span<int> Get(scoped Span<int> span);
		                                           ref int Get(scoped ref int value);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo__IBar.g.cs").WhoseValue
			.Contains("Get(scoped global::System.Span<int> span)").And
			.Contains("Get(scoped ref int value)");
	}

	[Test]
	public async Task WithAutoMockedReturnType_ShouldCompile()
	{
		GeneratorResult result = Run("""
		                                       #nullable enable
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IFactory.CreateMock();
		                                           }
		                                       }

		                                       public interface IFactory
		                                       {
		                                           IParser Create();
		                                       }

		                                       public interface IParser
		                                       {
		                                           ReadOnlySpan<char> Trim(scoped ReadOnlySpan<char> text, ReadOnlySpan<char> fallback);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IParser.g.cs");
	}

	[Test]
	[Arguments("void Produce(out Span<int> span);", "void Produce(out global::System.Span<int> span)")]
	[Arguments("ref int Get([UnscopedRef] out int value);",
		"ref int Get([global::System.Diagnostics.CodeAnalysis.UnscopedRef] out int value)")]
	[Arguments("ref int Get([UnscopedRef] ref int value);",
		"ref int Get([global::System.Diagnostics.CodeAnalysis.UnscopedRef] ref int value)")]
	public async Task WithImplicitlyScopedOrUnscopedParameter_ShouldNotAddTheScopedModifier(string method, string expected)
	{
		GeneratorResult result = Run($$"""
		                                         #nullable enable
		                                         using System;
		                                         using System.Diagnostics.CodeAnalysis;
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
			.Contains(expected).And
			.DoesNotContain("scoped out").And
			.DoesNotContain("scoped ref").And
			.DoesNotContain("scoped global");
	}

	// The generated code mocks ref struct parameters with the 'allows ref struct' anti-constraint of .NET 9.
	private static GeneratorResult Run(string source)
		=> Generator.Run([source,], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);
}

using System;
using Mockolate.SourceGenerators.Tests.TestHelpers;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class ByReferenceConstructorParameterTests
{
	[Test]
	[Arguments("ref int count", "ref int count", "ref count")]
	[Arguments("out int count", "out int count", "out count")]
	[Arguments("ref readonly int count", "in int count", "in count")]
	[Arguments("in int count", "in int count", "in count")]
	public async Task ShouldPassTheArgumentWithItsModifierToTheBaseConstructor(string parameter, string declared,
		string argument)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public class Svc
		                                             {
		                                                 public Svc(IDep dep, {{parameter}}) { {{(parameter.StartsWith("out") ? "count = 1;" : "")}} }
		                                                 public virtual void Run() { }
		                                             }

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args)
		                                                 {
		                                                     _ = Svc.CreateMock([IDep.CreateMock(), 1,]);
		                                                 }
		                                             }
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains($"public Svc(global::Mockolate.Internals.MockRegistry mockRegistry, global::MyCode.IDep dep, {declared})").And
			.Contains($": base(dep, {argument})").And
			.Contains($"public Svc(global::Mockolate.MockBehavior behavior, global::MyCode.IDep dep, {declared})").And
			.Contains($": this(MockolateCreateRegistryFromBehavior(behavior), dep, {argument})").And
			.Contains($"return new global::Mockolate.Mock.Svc(mockRegistry, c1p1, {argument.Replace("count", "c1p2")});");
	}

	[Test]
	public async Task WithAdditionalInterface_ShouldPassTheArgumentsWithTheirModifiers()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IOther { int Get(); }
		                                           public abstract class Svc
		                                           {
		                                               protected Svc(ref int count, out string text, ref readonly long ticks, in byte small) { text = ""; }
		                                               public abstract void Run();
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock([1, null, 2L, (byte)3,]).Implementing<IOther>();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc__IOther.g.cs"])
			.Contains("ref int count, out string text, in long ticks, in byte small)").And
			.Contains(": base(ref count, out text, in ticks, in small)").And
			.Contains("value = new global::Mockolate.Mock.Svc__IOther(mock.MockRegistry, ref c1p1, out c1p2, in c1p3, in c1p4);");
	}

	[Test]
	public async Task WithDefaultValues_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       #pragma warning disable CS9200
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IOther { int Get(); }
		                                           public abstract class Svc
		                                           {
		                                               protected Svc(in int count = 1, ref readonly int other = 2) { }
		                                               public abstract void Run();
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                                   _ = Svc.CreateMock().Implementing<IOther>();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("return new global::Mockolate.Mock.Svc(mockRegistry, in c1p1, in c1p2);");
	}

	[Test]
	public async Task WithOverloadsThatOnlyDifferInTheModifier_ShouldMatchTheOneByValueFirst()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IOther { int Get(); }
		                                           public class Svc
		                                           {
		                                               public Svc(in int count = 1) { }
		                                               public Svc(int count) { }
		                                               public Svc(ref string text) { }
		                                               public Svc(string? text) { }
		                                               public Svc(long ticks) { }
		                                               public Svc(ref readonly long ticks) { }
		                                               public Svc(byte small) { }
		                                               public Svc(out byte small) { small = 0; }
		                                               public virtual void Run() { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock([1,]);
		                                                   _ = Svc.CreateMock([1,]).Implementing<IOther>();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		foreach (string source in new[] { result.Sources["Mock.Svc.g.cs"], result.Sources["Mock.Svc__IOther.g.cs"], })
		{
			await That(source.IndexOf("out int c2p1", StringComparison.Ordinal))
				.IsGreaterThan(-1).And
				.IsLessThan(source.IndexOf("out int c1p1", StringComparison.Ordinal))
				.Because("C# prefers the constructor that takes the argument by value");
			await That(source.IndexOf("out string? c4p1", StringComparison.Ordinal))
				.IsGreaterThan(-1).And
				.IsLessThan(source.IndexOf("out string c3p1", StringComparison.Ordinal));
			await That(source.IndexOf("out string c3p1", StringComparison.Ordinal))
				.IsLessThan(source.IndexOf("out long c5p1", StringComparison.Ordinal))
				.Because("the other constructors keep the declared order");
		}
	}

	[Test]
	public async Task WithRefStructParameters_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using System;
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public class Svc
		                                           {
		                                               public Svc(ref int count, ref Span<int> values, in ReadOnlySpan<char> text, out Span<byte> bytes) { bytes = default; }
		                                               public Svc(in int count, ref Span<int> values) { }
		                                               public Svc(ref readonly int count, scoped ref Span<int> values, int other) { }
		                                               public Svc() { }
		                                               public virtual void Run() { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task WithUnscopedRefParameter_ShouldRepeatTheAttribute()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using System.Diagnostics.CodeAnalysis;
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public ref struct Holder { public ref int Value; }
		                                           public class Svc
		                                           {
		                                               public Svc([UnscopedRef] ref Holder first, ref Holder second) { }
		                                               public Svc() { }
		                                               public virtual void Run() { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("[global::System.Diagnostics.CodeAnalysis.UnscopedRef] ref global::MyCode.Holder first, ref global::MyCode.Holder second)");
	}

	[Test]
	public async Task WithUnscopedRefParameter_WithoutRefStructParameter_ShouldNotRepeatTheAttribute()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public class Svc
		                                           {
		                                               public Svc([System.Diagnostics.CodeAnalysis.UnscopedRef] in int count, [System.Diagnostics.CodeAnalysis.UnscopedRef] out int other) { other = 0; }
		                                               public virtual void Run() { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock([1, 2,]);
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"]).DoesNotContain("UnscopedRef")
			.Because("without a ref struct parameter, nothing can capture the reference");
	}

	[Test]
	public async Task WithParameterNamesOfTheGeneratedCode_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IOther { int Get(); }
		                                           public class Svc
		                                           {
		                                               public Svc(ref int @event, out int mockRegistry, in int behavior, ref readonly int c1p1, ref int d1) { mockRegistry = 0; }
		                                               public virtual void Run() { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock([1, 2, 3, 4, 5,]);
		                                                   _ = Svc.CreateMock([1, 2, 3, 4, 5,]).Implementing<IOther>();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task WithNullableAndGenericTypes_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using System.Collections.Generic;
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public class Svc<T>
		                                           {
		                                               public Svc(ref T value, out string? text, out List<T?> values, ref int? number, ref readonly string name)
		                                               {
		                                                   text = null;
		                                                   values = new List<T?>();
		                                               }
		                                               public virtual void Run() { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc<int>.CreateMock([1, null, null, null, "",]);
		                                                   _ = Svc<string>.CreateMock(["", null, null, null, "",]);
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
	}
}

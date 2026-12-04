using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class IndexerKeyRefKindTests
{
	[Test]
	[Arguments("int this[in int key] { get; }", "this[in int key]")]
	[Arguments("int this[in int key] { get; set; }", "this[in int key]")]
	[Arguments("int this[ref readonly int key] { get; }", "this[ref readonly int key]")]
	[Arguments("int this[scoped in int key] { get; }", "this[scoped in int key]")]
	[Arguments("int this[int index, ref readonly string key] { set; }", "this[int index, ref readonly string key]")]
	[Arguments("int this[ref readonly Packet key] { get; }", "this[ref readonly global::MyCode.Packet key]")]
	[Arguments("int this[scoped ref readonly Packet key] { get; set; }",
		"this[scoped ref readonly global::MyCode.Packet key]")]
	public async Task WithInterface_ShouldRepeatTheModifiers(string indexer, string expected)
	{
		GeneratorResult result = Generator.Run([$$"""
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
		                                              {{indexer}}
		                                          }
		                                          """,], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(expected);
	}

	[Test]
	[Arguments("public virtual int this[in int key] => key;", "override int this[in int key]")]
	[Arguments("public virtual int this[ref readonly int key] { get => key; set { } }",
		"override int this[ref readonly int key]")]
	[Arguments("public abstract int this[in int key, ref readonly long other] { get; }",
		"override int this[in int key, ref readonly long other]")]
	public async Task WithClass_ShouldRepeatTheModifiers(string indexer, string expected)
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
		                                                 _ = MyBase.CreateMock();
		                                             }
		                                         }

		                                         public abstract class MyBase
		                                         {
		                                             {{indexer}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains(expected);
	}

	[Test]
	public async Task WithRefReadOnlyKey_ShouldSetUpAndVerifyTheKeyLikeAnInKey()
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
		                                           int this[ref readonly int key] { get; set; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("[global::Mockolate.Parameters.IParameter<int>? ").And
			.Contains("this[int key]").And
			.Contains("wraps[in key]").And
			.DoesNotContain("IRefParameter");
	}
}

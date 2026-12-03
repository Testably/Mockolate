namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class MembersNamedLikeIndexerTests
{
	[Test]
	[Arguments("int Item { get; }", "string this[int index] { get; }", "public int Item", "string global::MyCode.IBar.this[int index]")]
	[Arguments("string this[int index] { get; }", "int Item { get; set; }", "public string this[int index]", "int global::MyCode.IBar.Item")]
	[Arguments("string this[int index] { get; }", "int Item();", "public string this[int index]", "int global::MyCode.IBar.Item()")]
	[Arguments("int Item<T>(T value);", "string this[int index] { get; }", "public int Item<T>(T value)", "string global::MyCode.IBar.this[int index]")]
	[Arguments("string this[int index] { get; }", "event System.Action Item;", "public string this[int index]", "global::MyCode.IBar.Item")]
	[Arguments("event System.Action Item;", "string this[int index] { get; }", "public event global::System.Action", "string global::MyCode.IBar.this[int index]")]
	public async Task WithSiblingInterfaces_ShouldImplementTheSecondMemberExplicitly(
		string firstMember, string secondMember, string expectedImplicit, string expectedExplicit)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = IBoth.CreateMock();
		                                             }
		                                         }

		                                         public interface IFoo
		                                         {
		                                             {{firstMember}}
		                                         }

		                                         public interface IBar
		                                         {
		                                             {{secondMember}}
		                                         }

		                                         public interface IBoth : IFoo, IBar
		                                         {
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains(expectedImplicit).And
			.Contains(expectedExplicit).And
			.Contains("IMockForIBar")
			.Because("the explicitly implemented member is set up and verified through Mock.As<IBar>()");
	}

	[Test]
	public async Task WithInterface_WhenAPropertyIsNamedLikeTheInheritedIndexer_ShouldImplementTheIndexerExplicitly()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = IBar.CreateMock();
		                                           }
		                                       }

		                                       public interface IFoo
		                                       {
		                                           string this[int index] { get; }
		                                       }

		                                       public interface IBar : IFoo
		                                       {
		                                           int Item { get; }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBar.g.cs").WhoseValue
			.Contains("public int Item").And
			.Contains("string global::MyCode.IFoo.this[int index]").And
			.Contains("IMockForIFoo");
	}

	[Test]
	[Arguments("public interface IFoo { [IndexerName(\"Entry\")] int this[int index] { get; } }", "public interface IBar { int this[string key] { get; } }", "public interface Both : IFoo, IBar { }")]
	[Arguments("public interface IFoo { int Item { get; } }", "public interface IBar { [IndexerName(\"Entry\")] string this[int index] { get; } }", "public interface Both : IFoo, IBar { }")]
	[Arguments("public interface IFoo { [IndexerName(\"Entry\")] string this[int index] { get; } }", "public interface IBar { int Entry { get; } }", "public interface Both : IFoo, IBar { }")]
	[Arguments("public class Foo { [IndexerName(\"Entry\")] public virtual int this[int index] => 0; }", "public class Bar : Foo { }", "public class Both : Bar { public virtual int Entry => 0; }")]
	public async Task WithIndexerName_ShouldDeclareTheIndexerUnderItsDefaultName(
		string firstType, string secondType, string mockedType)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using System.Runtime.CompilerServices;
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = Both.CreateMock();
		                                             }
		                                         }

		                                         {{firstType}}

		                                         {{secondType}}

		                                         {{mockedType}}
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Both.g.cs").WhoseValue
			.DoesNotContain("IndexerName")
			.Because("the mock declares every indexer under the default name");
	}

	[Test]
	public async Task WithClass_ShouldOnlyOverrideTheMemberOfTheMostDerivedClass()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               _ = Bar.CreateMock();
		                                           }
		                                       }

		                                       public class Foo
		                                       {
		                                           public virtual int Item => 0;
		                                       }

		                                       public class Bar : Foo
		                                       {
		                                           public virtual string this[int index] => "";
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.Contains("public override string this[int index]").And
			.DoesNotContain("int Item")
			.Because("a class cannot override a property named Item next to an indexer");
	}
}

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class IndexerOverloadTests
{
	[Test]
	[Arguments("public virtual int this[int index] => 0;", "public virtual string this[string key] => key;", "override string this[string key]")]
	[Arguments("public abstract int this[int index] { get; set; }", "public abstract string this[string key] { get; set; }", "override string this[string key]")]
	[Arguments("public virtual int this[int index] => 0;", "public virtual int this[int first, int second] => 0;", "override int this[int first, int second]")]
	[Arguments("protected virtual int this[int index] => 0;", "public virtual string this[string key] => key;", "override string this[string key]")]
	public async Task WithClass_WhenTheBaseClassDeclaresAnotherIndexer_ShouldOverrideBothIndexers(
		string baseIndexer, string derivedIndexer, string expectedDerived)
	{
		GeneratorResult result = Generator.Run($$"""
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

		                                         public abstract class Foo
		                                         {
		                                             {{baseIndexer}}
		                                         }

		                                         public abstract class Bar : Foo
		                                         {
		                                             {{derivedIndexer}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.Contains("override int this[int index]").And
			.Contains(expectedDerived).And
			.DoesNotContain("int global::MyCode.Foo.this[")
			.Because("a class member cannot be implemented explicitly");
	}

	[Test]
	[Arguments("public new virtual int this[int position] => 1;", true)]
	[Arguments("public new int this[int position] => 1;", false)]
	[Arguments("public sealed override int this[int position] => 1;", false)]
	public async Task WithClass_WhenTheHidingIndexerRenamesTheParameter_ShouldNotOverrideTheHiddenIndexer(
		string hidingIndexer, bool expectHidingOverride)
	{
		GeneratorResult result = Generator.Run($$"""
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
		                                             public virtual int this[int index] => 0;
		                                         }

		                                         public class Bar : Foo
		                                         {
		                                             {{hidingIndexer}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.DoesNotContain("this[int index]");
		await That(result.Sources["Mock.Bar.g.cs"].Contains("public override int this[int position]"))
			.IsEqualTo(expectHidingOverride);
	}

	[Test]
	public async Task WithInterface_WhenTheIndexersHaveDifferentParameters_ShouldSetUpAndVerifyBothIndexers()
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
		                                               IBoth sut = IBoth.CreateMock();
		                                               sut.Mock.Setup[It.IsAny<int>()].Returns(1);
		                                               sut.Mock.Setup[It.IsAny<string>()].Returns(2);
		                                               _ = sut.Mock.Verify[It.IsAny<int>()].Got();
		                                               _ = sut.Mock.Verify[It.IsAny<string>()].Got();
		                                           }
		                                       }

		                                       public interface IBoth : IReadOnlyList<int>, IReadOnlyDictionary<string, int>
		                                       {
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains("public int this[int index]").And
			.Contains("public int this[string key]");
	}

	[Test]
	public async Task WithInterface_WhenTheIndexersHaveTheSameParameters_ShouldImplementTheSecondIndexerExplicitly()
	{
		GeneratorResult result = Generator.Run("""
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
		                                           int this[string? key] { get; }
		                                       }

		                                       public interface IBar
		                                       {
		                                           string this[string name] { get; }
		                                       }

		                                       public interface IBoth : IFoo, IBar
		                                       {
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains("public int this[string? key]").And
			.Contains("string global::MyCode.IBar.this[string name]").And
			.Contains("IMockForIBar");
	}
}

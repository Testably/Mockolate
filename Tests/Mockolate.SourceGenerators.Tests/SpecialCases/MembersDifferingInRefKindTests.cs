namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class MembersDifferingInRefKindTests
{
	[Test]
	[Arguments("in", "ref")]
	[Arguments("ref", "in")]
	[Arguments("out", "ref")]
	[Arguments("ref", "out")]
	[Arguments("in", "out")]
	[Arguments("ref readonly", "ref")]
	public async Task WithSiblingInterfaces_ShouldImplementTheSecondMethodExplicitly(string firstRefKind, string secondRefKind)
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
		                                             void Run({{firstRefKind}} int value);
		                                         }

		                                         public interface IBar
		                                         {
		                                             void Run({{secondRefKind}} int value);
		                                         }

		                                         public interface IBoth : IFoo, IBar
		                                         {
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains($"public void Run({firstRefKind} int value)").And
			.Contains($"void global::MyCode.IBar.Run({secondRefKind} int value)").And
			.Contains("IMockForIBar");
	}

	[Test]
	public async Task WithSiblingInterfaces_WhenOnlyOneParameterIsPassedByReference_ShouldImplementBothMethodsImplicitly()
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
		                                           void Run(int value);
		                                       }

		                                       public interface IBar
		                                       {
		                                           void Run(ref int value);
		                                       }

		                                       public interface IBoth : IFoo, IBar
		                                       {
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains("public void Run(int value)").And
			.Contains("public void Run(ref int value)");
	}

	[Test]
	public async Task WithInterface_WhenTheInheritedMethodDiffersInRefKind_ShouldImplementItExplicitly()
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
		                                           void Run(in int value);
		                                       }

		                                       public interface IBar : IFoo
		                                       {
		                                           void Run(ref int value);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBar.g.cs").WhoseValue
			.Contains("public void Run(ref int value)").And
			.Contains("void global::MyCode.IFoo.Run(in int value)").And
			.Contains("IMockForIFoo");
	}

	[Test]
	[Arguments("public virtual void Run(ref int value) { }", "public override void Run(ref int value)", "void Run(in int value)")]
	[Arguments("public void Run(ref int value) { }", "public override void Run(in int value)", "void Run(ref int value)")]
	public async Task WithClass_ShouldOverrideOnlyOneOfTheMethods(
		string derivedMethod, string expectedOverride, string unexpectedOverride)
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
		                                             public virtual void Run(in int value) { }
		                                         }

		                                         public class Bar : Foo
		                                         {
		                                             {{derivedMethod}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.Contains(expectedOverride).And
			.DoesNotContain(unexpectedOverride)
			.Because("a class cannot override two methods that differ only in ref and in");
	}
}

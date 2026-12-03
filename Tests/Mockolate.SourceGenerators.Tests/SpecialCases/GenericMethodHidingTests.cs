namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class GenericMethodHidingTests
{
	[Test]
	[Arguments("void Run<T>(T value);", "new void Run<TOther>(TOther value);", "public void Run<TOther>(TOther value)", "void global::MyCode.IFoo.Run<T>(T value)")]
	[Arguments("T Run<T>();", "new TOther Run<TOther>();", "public TOther Run<TOther>()", "T global::MyCode.IFoo.Run<T>()")]
	[Arguments("void Run<T1, T2>(List<T1> first, T2[] second);", "new void Run<TA, TB>(List<TA> first, TB[] second);", "public void Run<TA, TB>(", "void global::MyCode.IFoo.Run<T1, T2>(")]
	public async Task WithInterface_WhenTypeParametersAreRenamed_ShouldImplementTheHiddenMethodExplicitly(
		string hiddenMethod, string hidingMethod, string expectedHiding, string expectedHidden)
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
		                                                 _ = IBar.CreateMock();
		                                             }
		                                         }

		                                         public interface IFoo
		                                         {
		                                             {{hiddenMethod}}
		                                         }

		                                         public interface IBar : IFoo
		                                         {
		                                             {{hidingMethod}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBar.g.cs").WhoseValue
			.Contains(expectedHiding).And
			.Contains(expectedHidden);
	}

	[Test]
	public async Task WithSiblingInterfaces_WhenTypeParametersAreNamedDifferently_ShouldImplementTheSecondMethodExplicitly()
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
		                                           T Get<T>();
		                                       }

		                                       public interface IBar
		                                       {
		                                           TResult Get<TResult>();
		                                       }

		                                       public interface IBoth : IFoo, IBar
		                                       {
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains("public T Get<T>()").And
			.Contains("TResult global::MyCode.IBar.Get<TResult>()").And
			.Contains("IMockForIBar");
	}

	[Test]
	[Arguments("void Run<T1, T2>(T1 value);", "void Run<TA, TB>(TB value);")]
	[Arguments("void Run<T>(T value);", "void Run<T>(T[] value);")]
	[Arguments("void Run<T>(T value);", "void Run<T, T2>(T value);")]
	[Arguments("void Run<TOther>(T value);", "void Run<T>(T value);")]
	public async Task WithSiblingInterfaces_WhenSignaturesDiffer_ShouldImplementBothMethodsImplicitly(
		string firstMethod, string secondMethod)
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

		                                         public class T
		                                         {
		                                         }

		                                         public interface IFoo
		                                         {
		                                             {{firstMethod}}
		                                         }

		                                         public interface IBar
		                                         {
		                                             {{secondMethod}}
		                                         }

		                                         public interface IBoth : IFoo, IBar
		                                         {
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.DoesNotContain("void global::MyCode.IFoo.Run<").And
			.DoesNotContain("void global::MyCode.IBar.Run<")
			.Because("the methods are overloads, so neither is implemented explicitly");
	}

	[Test]
	[Arguments("public new virtual void Run<TOther>(TOther value) { }", true)]
	[Arguments("public new void Run<TOther>(TOther value) { }", false)]
	[Arguments("public sealed override void Run<TOther>(TOther value) { }", false)]
	public async Task WithClass_WhenTypeParametersAreRenamed_ShouldNotOverrideTheHiddenMethod(
		string hidingMethod, bool expectHidingOverride)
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
		                                             public virtual void Run<T>(T value) { }
		                                         }

		                                         public class Bar : Foo
		                                         {
		                                             {{hidingMethod}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.DoesNotContain("void Run<T>(T value)");
		await That(result.Sources["Mock.Bar.g.cs"].Contains("public override void Run<TOther>(TOther value)"))
			.IsEqualTo(expectHidingOverride);
	}
}

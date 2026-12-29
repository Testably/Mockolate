namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed class DynamicallyAccessedMembersTests
{
	private const string PublicMethods =
		"global::System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers((global::System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes)(8))]";

	private const string Suppression =
		"[global::System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage(\"Trimming\", \"IL2073\",";

	[Test]
	[Arguments("void Use<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T, U>();",
		$"public void Use<[{PublicMethods} T, U>()")]
	[Arguments("void Use([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type);",
		$"public void Use([{PublicMethods} global::System.Type type)")]
	[Arguments("int this[[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type] { get; }",
		$"public int this[[{PublicMethods} global::System.Type type]")]
	public async Task WithAnnotatedParameter_ShouldRepeatTheAttribute(string member, string expected)
	{
		GeneratorResult result = Generator.Run(GetSource(member));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(expected).And
			.DoesNotContain(Suppression);
	}

	[Test]
	[Arguments("Type Get();", false)]
	[Arguments("ref Type Get();", true)]
	public async Task WithAnnotatedReturnValue_ShouldRepeatTheAttributeAndSuppressTheWarnings(string method, bool returnsByReference)
	{
		GeneratorResult result = Generator.Run(GetSource(
			$"[return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] {method}"));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"[return: {PublicMethods}").And
			.Contains(Suppression).And
			.Contains("\"IL2068\"").Once().And
			.Contains("\"IL2078\"").Exactly(returnsByReference ? 1 : 0);
	}

	[Test]
	public async Task WithAnnotatedProperty_ShouldSuppressTheWarningOnTheGetter()
	{
		GeneratorResult result = Generator.Run(GetSource(
			"[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type Value { get; set; }"));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(Suppression).Once();
	}

	[Test]
	public async Task WithDifferentAnnotationsOfTheSameMember_ShouldKeepTheAnnotationOfEachDeclaration()
	{
		GeneratorResult result = Generator.Run(GetSource(
			"new void Use<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>();",
			"IBar",
			"public interface IBar { void Use<T>(); }"));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"public void Use<[{PublicMethods} T>()").And
			.Contains("void global::MyCode.IBar.Use<T>()");
	}

	[Test]
	public async Task WithClassMethod_ShouldRepeatTheAttributes()
	{
		GeneratorResult result = Generator.Run("""
		                                       using System;
		                                       using System.Diagnostics.CodeAnalysis;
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
		                                           public abstract void Use<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
			.Contains($"public override void Use<[{PublicMethods} T>()");
	}

	[Test]
	public async Task WithoutTheSuppressionAttribute_ShouldOmitTheAttribute()
	{
		GeneratorResult result = Generator.RunOnNetStandard(GetSource(
			"void Use<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>();",
			additionalCode: """
			                }

			                namespace System.Diagnostics.CodeAnalysis
			                {
			                    internal enum DynamicallyAccessedMemberTypes { PublicMethods = 8, }

			                    internal sealed class DynamicallyAccessedMembersAttribute : Attribute
			                    {
			                        public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes) { }
			                    }
			                """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("public void Use<T>()");
	}

	private static string GetSource(string member, string? baseInterface = null, string additionalCode = "")
		=> $$"""
		     using System;
		     using System.Diagnostics.CodeAnalysis;
		     using Mockolate;

		     namespace MyCode
		     {
		         public class Program
		         {
		             public static void Main(string[] args)
		             {
		                 _ = IFoo.CreateMock();
		             }
		         }

		         public interface IFoo{{(baseInterface is null ? "" : " : " + baseInterface)}}
		         {
		             {{member}}
		         }

		         {{additionalCode}}
		     }
		     """;
}

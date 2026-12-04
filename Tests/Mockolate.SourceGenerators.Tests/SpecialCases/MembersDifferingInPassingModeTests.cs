using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed class MembersDifferingInPassingModeTests
{
	[Test]
	[Arguments("in")]
	[Arguments("ref readonly")]
	public async Task WithSiblingInterfaces_ShouldImplementTheSecondMethodExplicitly(string refKind)
	{
		GeneratorResult result = Run("IBoth", $$"""
		                                        public interface IFoo
		                                        {
		                                            void Read(int value);
		                                        }

		                                        public interface IBar
		                                        {
		                                            void Read({{refKind}} int value);
		                                        }

		                                        public interface IBoth : IFoo, IBar
		                                        {
		                                        }
		                                        """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBoth.g.cs").WhoseValue
			.Contains("public void Read(int value)").And
			.Contains($"void global::MyCode.IBar.Read({refKind} int value)").And
			.Contains("IMockForIBar");
	}

	[Test]
	public async Task WithInterface_WhenTheInheritedMethodTakesTheParameterByValue_ShouldImplementItExplicitly()
	{
		GeneratorResult result = Run("IBar", """
		                                     public interface IFoo
		                                     {
		                                         void Read(int value);
		                                     }

		                                     public interface IBar : IFoo
		                                     {
		                                         void Read(in int value);
		                                     }
		                                     """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IBar.g.cs").WhoseValue
			.Contains("public void Read(in int value)").And
			.Contains("void global::MyCode.IFoo.Read(int value)").And
			.Contains("IMockForIFoo");
	}

	[Test]
	[Arguments("int value", "in int value")]
	[Arguments("in int value", "int value")]
	[Arguments("int value", "ref readonly int value")]
	[Arguments("ref readonly int value", "int value")]
	public async Task WithOverloadsOfOneInterface_ShouldShareTheMemberId(string firstParameter, string secondParameter)
	{
		GeneratorResult result = Run("IFoo", $$"""
		                                       public interface IFoo
		                                       {
		                                           void Read({{firstParameter}});
		                                           void Read({{secondParameter}});
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"public void Read({firstParameter})").And
			.Contains($"public void Read({secondParameter})").And
			.DoesNotContain("MemberId_Read_2")
			.Because("the overloads cannot get separate setup and verify members, so they share those of the first one");
	}

	[Test]
	[Arguments("public class Foo { public virtual void Read(int value) { } public virtual void Read(in int value) { } }")]
	[Arguments("public abstract class Foo { public abstract void Read(int value); public abstract void Read(in int value); }")]
	public async Task WithOverloadsOfOneClass_ShouldOverrideBothMethodsAndShareTheMemberId(string declarations)
	{
		GeneratorResult result = Run("Foo", declarations);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("public override void Read(int value)").And
			.Contains("public override void Read(in int value)").And
			.DoesNotContain("MemberId_Read_2");
	}

	[Test]
	[Arguments("in")]
	[Arguments("ref readonly")]
	public async Task WithClass_WhenTheBaseClassTakesTheParameterByValue_ShouldOnlyOverrideTheMethodOfTheDerivedClass(
		string refKind)
	{
		GeneratorResult result = Run("Bar", $$"""
		                                       public class Foo
		                                       {
		                                           public virtual void Read(int value) { }
		                                       }

		                                       public class Bar : Foo
		                                       {
		                                           public virtual void Read({{refKind}} int value) { }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.Contains($"public override void Read({refKind} int value)").And
			.DoesNotContain("public override void Read(int value)")
			.Because("the mock could only call the method of the derived class as base method");
	}

	[Test]
	[Arguments("public new void Read(int value) { }")]
	[Arguments("public sealed override void Read(int value) { }")]
	public async Task WithClass_WhenADerivedClassHidesTheFirstOverload_ShouldKeepTheSetupOfTheOtherOverload(
		string derivedMethod)
	{
		GeneratorResult result = Run("Bar", $$"""
		                                       public class Foo
		                                       {
		                                           public virtual void Read(int value) { }
		                                           public virtual void Read(in int value) { }
		                                       }

		                                       public class Bar : Foo
		                                       {
		                                           {{derivedMethod}}
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Bar.g.cs").WhoseValue
			.Contains("public override void Read(in int value)").And
			.Contains("IMockSetupForBar.Read(global::Mockolate.Parameters.IParameter<int>? value)");
	}

	[Test]
	[Arguments("IFoo", "public interface IFoo { static abstract string Read(int value); string Read(in int value); }")]
	[Arguments("Foo", "public class Foo { protected virtual string Read(int value) => \"\"; public virtual string Read(in int value) => \"\"; }")]
	public async Task WhenOneOverloadIsStaticOrProtected_ShouldKeepSeparateMemberIds(string mockedType,
		string declarations)
	{
		GeneratorResult result = Run(mockedType, declarations);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey($"Mock.{mockedType}.g.cs").WhoseValue
			.Contains("MemberId_Read_2")
			.Because("static and protected members get their own setup and verify members");
	}

	[Test]
	[Arguments("global::System.Span<int>")]
	[Arguments("Packet")]
	public async Task WhenTheRefReadOnlyParameterIsARefStruct_ShouldKeepSeparateMemberIds(string type)
	{
		GeneratorResult result = Run("IFoo", ["NET9_0_OR_GREATER",], $$"""
		                                       public ref struct Packet { }

		                                       public interface IFoo
		                                       {
		                                           void Read({{type}} value);
		                                           void Read(ref readonly {{type}} value);
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("MemberId_Read_2")
			.Because("the setup takes another matcher for a ref struct passed with ref readonly, and neither gets verify members");
	}

	[Test]
	public async Task WithGenericRefReturns_ShouldGiveEachOverloadItsOwnStorage()
	{
		GeneratorResult result = Run("IFoo", """
		                                     public interface IFoo
		                                     {
		                                         ref T Get<T>(T value);
		                                         ref T Get<T>(in T value);
		                                     }
		                                     """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("RefReturnStorage_Get_T_<").And
			.Contains("RefReturnStorage_Get_T__1<");
	}

	private static GeneratorResult Run(string mockedType, string declarations)
		=> Run(mockedType, [], declarations);

	private static GeneratorResult Run(string mockedType, string[] preprocessorSymbols, string declarations)
		=> Generator.Run([$$"""
		                   #nullable enable
		                   using Mockolate;

		                   namespace MyCode;

		                   public class Program
		                   {
		                       public static void Main(string[] args)
		                       {
		                           _ = {{mockedType}}.CreateMock();
		                       }
		                   }

		                   {{declarations}}
		                   """,], DocumentationMode.Parse, preprocessorSymbols);
}

using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed class AllowsRefStructTypeParameterTests
{
	private const string ReturnReason =
		"Mockolate: methods returning a type parameter that allows ref structs are not supported.";

	[Test]
	[Arguments("void Set<T>(T value) where T : allows ref struct;")]
	[Arguments("int Get<T>(T value) where T : allows ref struct;")]
	[Arguments("ref int Get<T>(T value) where T : allows ref struct;")]
	[Arguments("System.Threading.Tasks.Task<int> Get<T>(T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(T? value) where T : allows ref struct;")]
	[Arguments("void Set<T>(scoped T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(out T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(ref T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(in T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(ref readonly T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(T value) where T : IDisposable, allows ref struct;")]
	[Arguments("void Set<T, U>(T value, U other, int index) where T : allows ref struct where U : allows ref struct;")]
	[Arguments("U Set<T, U>(T value, U other, Span<int> span) where T : allows ref struct;")]
	[Arguments("void Set<T>(T value, int b, int c, int d, int e) where T : allows ref struct;")]
	[Arguments("void Set<T>(T value, int index = 3) where T : allows ref struct;")]
	[Arguments("void Set<T>(T value, params int[] indices) where T : allows ref struct;")]
	[Arguments("void Set<T>(T value) where T : allows ref struct { }")]
	[Arguments("static abstract void Set<T>(T value) where T : allows ref struct;")]
	[Arguments("void Set<T>(T value) where T : allows ref struct; void Set(int value); void Set<T>(T value, T other);")]
	public async Task WithInterface_WhenUsedAsParameter_ShouldUseTheRefStructSetup(string method)
	{
		GeneratorResult result = Run($$"""
		                               public interface IFoo
		                               {
		                                   {{method}}
		                               }
		                               """, "IFoo");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("global::Mockolate.Interactions.RefStructMethodInvocation(").And
			.Contains("global::Mockolate.Setup.RefStruct").And
			.DoesNotContain("NotSupportedException(\"");
	}

	[Test]
	[Arguments("public abstract void Set<T>(T value) where T : allows ref struct;")]
	[Arguments("public virtual void Set<T>(T value) where T : allows ref struct { }")]
	[Arguments("public virtual int Set<T>(T value, string? name) where T : allows ref struct => 1;")]
	[Arguments("protected abstract int Set<T>(T value) where T : allows ref struct;")]
	[Arguments("protected internal virtual void Set<T>(T? value) where T : allows ref struct { }")]
	public async Task WithClass_WhenUsedAsParameter_ShouldUseTheRefStructSetup(string method)
	{
		GeneratorResult result = Run($$"""
		                               public abstract class Foo
		                               {
		                                   {{method}}
		                               }
		                               """, "Foo");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("global::Mockolate.Interactions.RefStructMethodInvocation(").And
			.Contains("global::Mockolate.Setup.RefStruct").And
			.DoesNotContain("NotSupportedException(\"");
	}

	[Test]
	[Arguments("IDisposable")]
	[Arguments("System.IO.Stream")]
	[Arguments("string")]
	[Arguments("int")]
	public async Task WhenConstrainedToTypeArgumentOfBaseInterface_ShouldUseTheRefStructSetup(string typeArgument)
	{
		GeneratorResult result = Run($$"""
		                               public interface IBase<T>
		                               {
		                                   void Set<U>(T value, U other) where U : T, allows ref struct;
		                               }

		                               public interface IFoo : IBase<{{typeArgument}}>
		                               {
		                               }
		                               """, "IFoo");

		await That(result.Diagnostics).IsEmpty()
			.Because("the type parameter still allows ref structs for the compiler when it is constrained to a class");
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("global::Mockolate.Interactions.RefStructMethodInvocation(").And
			.DoesNotContain("NotSupportedException(\"");
	}

	[Test]
	public async Task WhenUsedAsParameter_ShouldDeclareTheConstraintsOnTheSetup()
	{
		GeneratorResult result = Run("""
		                             public interface IFoo
		                             {
		                                 int Get<T, U>(T value, U other)
		                                     where T : IDisposable, allows ref struct
		                                     where U : struct;
		                             }
		                             """, "IFoo");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("""
			          		global::Mockolate.Setup.IRefStructReturnMethodSetup<int, T, U> Get<T, U>(global::Mockolate.Parameters.IParameter<T>? value, global::Mockolate.Parameters.IParameter<U>? other)
			          			where T : global::System.IDisposable, allows ref struct
			          			where U : struct;
			          """).IgnoringNewlineStyle().And
			.DoesNotContain("VerificationResult<IMockVerifyForIFoo> IMockVerifyForIFoo.Get")
			.Because("the ref struct pipeline keeps no value to verify against");
	}

	[Test]
	[Arguments("T Get<T>() where T : allows ref struct;")]
	[Arguments("T Get<T>(int index) where T : allows ref struct;")]
	[Arguments("T Get<T>(T value) where T : allows ref struct;")]
	[Arguments("T? Get<T>(T? value, int index) where T : allows ref struct;")]
	[Arguments("ref T Get<T>(int index) where T : allows ref struct;")]
	[Arguments("ref readonly T Get<T>() where T : allows ref struct;")]
	public async Task WithInterface_WhenReturned_ShouldThrowWithoutSetupOrVerify(string method)
	{
		GeneratorResult result = Run($$"""
		                               public interface IFoo
		                               {
		                                   {{method}}
		                                   int GetCount();
		                               }
		                               """, "IFoo");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"throw new global::System.NotSupportedException(\"{ReturnReason} Method 'global::MyCode.IFoo.Get<T>'.\");").And
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("RefReturnStorage").And
			.DoesNotContain("IMockSetupForIFoo.Get<T>").And
			.DoesNotContain("IMockVerifyForIFoo.Get<T>");
	}

	[Test]
	[Arguments("public abstract T Get<T>() where T : allows ref struct;", false)]
	[Arguments("protected abstract T Get<T>(T value) where T : allows ref struct;", false)]
	[Arguments("public virtual T Get<T>(T value) where T : allows ref struct => value;", true)]
	[Arguments("protected virtual T Get<T>() where T : allows ref struct => default!;", true)]
	public async Task WithClass_WhenReturned_ShouldThrowOrForwardToTheBaseClass(string method, bool forwards)
	{
		GeneratorResult result = Run($$"""
		                               public abstract class Foo
		                               {
		                                   {{method}}
		                               }
		                               """, "Foo");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.DoesNotContain("IMockSetupForFoo.Get<T>").And
			.DoesNotContain("IMockVerifyForFoo.Get<T>").And
			.DoesNotContain("IMockProtectedSetupForFoo.Get<T>").And
			.DoesNotContain("IMockProtectedVerifyForFoo.Get<T>");
		await That(result.Sources["Mock.Foo.g.cs"].Contains("base.Get<T>(")).IsEqualTo(forwards);
		await That(result.Sources["Mock.Foo.g.cs"].Contains(ReturnReason)).IsEqualTo(!forwards);
	}

	[Test]
	[Arguments("void Set<T>(Action<T> value) where T : allows ref struct;", "VoidMethodSetup<global::System.Action<T>>")]
	[Arguments("Func<T> Set<T>(int index) where T : allows ref struct;", "ReturnMethodSetup<global::System.Func<T>, int>")]
	[Arguments("IEnumerable<T> Set<T>(IEnumerable<T> value) where T : allows ref struct;", "ReturnMethodSetup<global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.Generic.IEnumerable<T>>")]
	[Arguments("void Set<T>(int index) where T : allows ref struct;", "VoidMethodSetup<int>")]
	public async Task WhenOnlyUsedAsTypeArgument_ShouldUseTheRegularSetup(string method, string setup)
	{
		GeneratorResult result = Run($$"""
		                               public interface IFoo
		                               {
		                                   {{method}}
		                               }
		                               """, "IFoo");

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains($"global::Mockolate.Setup.{setup}").And
			.Contains("IMockVerifyForIFoo.Set<T>(").And
			.DoesNotContain("NotSupportedException");
	}

	private static GeneratorResult Run(string declaration, string mockedType)
		=> Generator.Run(
		[
			$$"""
			  #nullable enable
			  using System;
			  using System.Collections.Generic;
			  using Mockolate;

			  namespace MyCode;

			  public class Program
			  {
			      public static void Main(string[] args)
			      {
			          _ = {{mockedType}}.CreateMock();
			      }
			  }

			  {{declaration}}
			  """,
		], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);
}

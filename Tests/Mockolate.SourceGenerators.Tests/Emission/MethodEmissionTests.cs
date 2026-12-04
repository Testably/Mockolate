namespace Mockolate.SourceGenerators.Tests.Emission;

public sealed partial class MethodEmissionTests
{
	[Test]
	public async Task WithParameterNamedBaseResultInAClass_ShouldGenerateUniqueLocalVariableName()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = MyService.CreateMock();
			         }
			     }

			     public class MyService
			     {
			         public virtual int ProcessData(int baseResult) => baseResult;
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.MyService.g.cs");
		await That(result.Sources["Mock.MyService.g.cs"])
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.MyService.MemberId_ProcessData, \"global::MyCode.MyService.ProcessData\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("wrappedResult = base.ProcessData(baseResult);")
			.IgnoringNewlineStyle().And
			.Contains("methodSetup?.TriggerCallbacks(baseResult);")
			.IgnoringNewlineStyle().And
			.Contains(
				"return methodSetup?.TryGetReturnValue(baseResult, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, baseResult) });")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithParameterNamedWrapsInAClass_ShouldRenameWrapsCastVariable()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = MyService.CreateMock();
			         }
			     }

			     public class MyService
			     {
			         public virtual int Run(string wraps) => 0;
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.MyService.g.cs");
		await That(result.Sources["Mock.MyService.g.cs"])
			.DoesNotContain("global::MyCode.MyService wraps)")
			.IgnoringNewlineStyle()
			.Because(
				"the pattern-match cast must not bind a local named `wraps` while the user's parameter already occupies that name")
			.And
			.Contains("global::MyCode.MyService wraps1)")
			.IgnoringNewlineStyle().And
			.Contains("wraps1.Run(wraps);")
			.IgnoringNewlineStyle()
			.Because("the forwarding call must use the deduped name, not the parameter");
	}

	[Test]
	public async Task ExplicitInterfaceImplementation_WithUnconstrainedGeneric_ShouldHaveDefaultConstraint()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System.Threading.Tasks;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock().Implementing<IMyOtherService>();
			         }
			     }

			     public interface IMyService
			     {
			         void MyMethod();
			     }

			     public interface IMyOtherService
			     {
			         Task<T?> DoSomethingAsync<T>();
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService__IMyOtherService.g.cs");
		await That(result.Sources["Mock.IMyService__IMyOtherService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyOtherService.DoSomethingAsync{T}()" />
			          		global::System.Threading.Tasks.Task<T?> global::MyCode.IMyOtherService.DoSomethingAsync<T>()
			          			where T : default
			          		{
			          """).IgnoringNewlineStyle();
	}

	[Test]
	[Arguments("class, T")]
	[Arguments("struct")]
	[Arguments("class")]
	[Arguments("class, notnull")]
	[Arguments("notnull")]
	[Arguments("unmanaged")]
	[Arguments("class?")]
	[Arguments("global::MyCode.IMyInterface")]
	[Arguments("new()")]
	[Arguments("global::MyCode.IMyInterface?")]
	[Arguments("allows ref struct")]
	[Arguments("class, allows ref struct")]
	[Arguments("global::MyCode.IMyInterface, new()")]
	public async Task Generic_ShouldApplyAllConstraints(string constraint)
	{
		GeneratorResult result = Generator
			.Run($$"""
			       using System;
			       using Mockolate;

			       namespace MyCode;
			       public class Program
			       {
			           public static void Main(string[] args)
			           {
			       		_ = IMyService.CreateMock();
			           }
			       }

			       public interface IMyService
			       {
			           bool MyMethod1<T, U>(int index)
			               where T : notnull, new()
			               where U : {{constraint}};
			           void MyMethod2(int index, bool isReadOnly);
			       }

			       public interface IMyInterface
			       {
			       }

			       public class MyClass<out T>
			       {
			       	T Value { get; set; }
			       }
			       """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains($$"""
			            		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod1{T, U}(int)" />
			            		public bool MyMethod1<T, U>(int index)
			            			where T : notnull, new()
			            			where U : {{constraint}}
			            """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task GenericOverloads_WithTheSameNumberOfTypeParameters_ShouldGetNoParametersOverload()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System.Threading;
			     using System.Threading.Tasks;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = ISender.CreateMock();
			         }
			     }

			     public interface IRequest<out TResponse> { }

			     public interface ISender
			     {
			         Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
			         Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : class;
			     }
			     """);

		await That(result.Diagnostics).IsEmpty()
			.Because("an IParameters overload per method would differ only in the names of their type parameters");
		await That(result.Sources["Mock.ISender.g.cs"])
			.DoesNotContain("Send<TResponse>(global::Mockolate.Parameters.IParameters").And
			.DoesNotContain("Send<TRequest>(global::Mockolate.Parameters.IParameters").And
			.Contains("Send<TResponse>(global::Mockolate.Parameters.IParameter<global::MyCode.IRequest<TResponse>>")
			.Because("the overloads keep their other setups");
	}

	[Test]
	public async Task SetupGeneric_ShouldCheckTheTypesOfTheParametersThatDependOnATypeArgument()
	{
		GeneratorResult result = Generator
			.Run("""
			     #nullable enable
			     using System.Collections.Generic;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void Write<T>(T value, int count);
			         void Maybe<T>(T? value);
			         void Struct<T>(T? value) where T : struct;
			         void Many<T>(IEnumerable<T> values);
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(T), global::Mockolate.Internals.ParameterTypeDependency.TypeParameter) && g_methodSetup.Matches((object?)value, count)").And
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(T), global::Mockolate.Internals.ParameterTypeDependency.TypeParameter) && g_methodSetup.Matches((object?)value)").And
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(T?), global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent) && g_methodSetup.Matches((object?)value)").And
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(global::System.Collections.Generic.IEnumerable<T>), global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent) && g_methodSetup.Matches((object?)values)").And
			.Contains("global::Mockolate.Internals.TypeArgumentParameterMatch.Create(value, global::Mockolate.Internals.ParameterTypeDependency.TypeParameter), global::Mockolate.CovariantParameterAdapter<int>.Wrap(").And
			.Contains("global::Mockolate.Internals.TypeArgumentParameterMatch.Create<TValue>(value, global::Mockolate.Internals.ParameterTypeDependency.TypeParameter)").And
			.Contains("global::Mockolate.Internals.TypeArgumentParameterMatch.Create(values, global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent)").And
			.Contains("global::Mockolate.Internals.TypeArgumentParameterMatch.Create<TValues>(values, global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent)").And
			.Contains("\"global::MyCode.IMyService.Struct<>\", null, global::Mockolate.Internals.TypeArgumentParameterMatch.Create(value, global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent)")
			.Because("T? of a value type T is a Nullable<T>, which only partly depends on the type argument").And
			.Contains("\"global::MyCode.IMyService.Maybe<>\", null, global::Mockolate.Internals.TypeArgumentParameterMatch.Create(value, global::Mockolate.Internals.ParameterTypeDependency.TypeParameter)")
			.Because("T? of an unconstrained T is the type argument itself");
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsWhoseParametersDependDifferently_ShouldRecognizeTheOverloadOfARecordedCall()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IRequest<T>;
			     public interface IMyService
			     {
			         void Send<TResponse>(IRequest<TResponse> request);
			         void Send<TRequest>(TRequest request);
			         void Overloaded<T>(T value);
			         void Overloaded<T>(object value);
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("global::Mockolate.Internals.TypeArgumentParameterMatch.Create(request, global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent, static invocation => global::Mockolate.Internals.GenericMethodInvocations.IsTypeArgument(invocation, 0, 0) ? global::Mockolate.Internals.ParameterTypeDependency.TypeParameter : global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent)").And
			.Contains("global::Mockolate.Internals.TypeArgumentParameterMatch.Create(value, global::Mockolate.Internals.ParameterTypeDependency.TypeParameter, static invocation => invocation.GetParameterTypeAt(0) == typeof(object) ? global::Mockolate.Internals.ParameterTypeDependency.Independent : global::Mockolate.Internals.ParameterTypeDependency.TypeParameter)")
			.Because("a call that both overloads could have made is one of the overload whose parameter does not depend on a type argument");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(T), typeof(T) == typeof(object) ? global::Mockolate.Internals.ParameterTypeDependency.Independent : global::Mockolate.Internals.ParameterTypeDependency.TypeParameter)")
			.Because("a call of Overloaded<object>(T value) is recorded like one of Overloaded<T>(object value)").And
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(TRequest), global::Mockolate.Internals.ParameterTypeDependency.TypeParameter)").And
			.Contains("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(g_methodSetup, 0, typeof(global::MyCode.IRequest<TResponse>), typeof(global::MyCode.IRequest<TResponse>) == typeof(TResponse) ? global::Mockolate.Internals.ParameterTypeDependency.TypeParameter : global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent)");

	}

	[Test]
	public async Task SetupGeneric_ShouldOfferOverloadsThatShareTheSignatureOnlyWhenTheyShareTheParameterNames()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void Shared<T>(T value);
			         void Shared<T>(object value);
			         void Renamed<T>(T value);
			         void Renamed<T>(object other);
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("IGenericMethodSetup<object?> Shared(global::Mockolate.Parameters.IParameter? value);")
			.Exactly(1).And
			.DoesNotContain(" Renamed(global::")
			.Because("a named parameter match could not tell which name applies");
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatDifferOnlyInNestedNullableAnnotations_ShouldOfferThemOnce()
	{
		GeneratorResult result = Generator
			.Run("""
			     #nullable enable
			     using System.Collections.Generic;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void Annotated<T>(T value, List<string?> names);
			         void Annotated<T>(T[] value, List<string> names);
			         void Nested<T>(T value, List<int?> numbers);
			         void Nested<T>(T[] value, List<int> numbers);
			     }
			     """);

		await That(result.Diagnostics).IsEmpty()
			.Because("nullable annotations of reference types do not tell signatures apart");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("IGenericMethodSetup<object?, global::System.Collections.Generic.List<string?>> Annotated(global::Mockolate.Parameters.IParameter? value")
			.Exactly(1).And
			.Contains("IGenericMethodSetup<object?, global::System.Collections.Generic.List<int?>> Nested(global::Mockolate.Parameters.IParameter? value")
			.Exactly(1).And
			.Contains("IGenericMethodSetup<object?, global::System.Collections.Generic.List<int>> Nested(global::Mockolate.Parameters.IParameter? value")
			.Exactly(1)
			.Because("a nullable value type is another type");
	}

	[Test]
	public async Task Generic_WithoutConstraints_ShouldNotHaveWhereClause()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         bool MyMethod1<T, U>(int index);
			         void MyMethod2(int index, bool isReadOnly);
			     }

			     public interface IMyInterface
			     {
			     }

			     public class MyClass<out T>
			     {
			     	T Value { get; set; }
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod1{T, U}(int)" />
			          		public bool MyMethod1<T, U>(int index)
			          		{
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task Generic_WithAllowsRefStruct_ShouldEmitANotSupportedExceptionAndCompile()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			              _ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         T G8<T>() where T : allows ref struct;
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains(
				"throw new global::System.NotSupportedException(\"Mockolate: methods returning a type parameter that allows ref structs are not supported. Method 'global::MyCode.IMyService.G8<T>'.\");");
	}

	[Test]
	public async Task WithParameterNamedMethodExecution_ShouldGenerateUniqueLocalVariableName()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void TriggerCallbacks(object?[] parameters);
			         int ProcessData(int methodExecution);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.IMyService.MemberId_ProcessData, \"global::MyCode.IMyService.ProcessData\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("methodSetup?.TriggerCallbacks(methodExecution);")
			.IgnoringNewlineStyle().And
			.Contains(
				"return methodSetup?.TryGetReturnValue(methodExecution, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, methodExecution) });")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithParameterNamedOutParam1_ShouldRenameNumberedCastVariable()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void Compute(out int outParam1, out int outParam2);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("IOutParameter<int> outParam_11")
			.IgnoringNewlineStyle()
			.Because(
				"the numbered cast variable must not reuse the parameter name (the base is renamed so `outParam1`/`outParam2` parameters and `outParam_1` cast don't collide)")
			.And
			.Contains("IOutParameter<int> outParam_12")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithParameterNamedResult_ShouldGenerateUniqueLocalVariableName()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         int ProcessResult(int result);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.IMyService.MemberId_ProcessResult, \"global::MyCode.IMyService.ProcessResult\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("methodSetup?.TriggerCallbacks(result);")
			.IgnoringNewlineStyle().And
			.Contains(
				"return methodSetup?.TryGetReturnValue(result, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, result) });")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithParameterNamedReturnValue_ShouldRenameReturnValueOutVar()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         int Compute(int returnValue);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.DoesNotContain("out var returnValue)")
			.IgnoringNewlineStyle().And
			.Contains("out var returnValue1) == true ? returnValue1 :")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithEnumDefaultValue_ShouldGenerateCastExpression()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IService.CreateMock();
			         }
			     }

			     public enum Status { Active = 0, Inactive = 1 }

			     public interface IService
			     {
			         void Process(Status status = Status.Inactive);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IService.g.cs");
		await That(result.Sources["Mock.IService.g.cs"])
			.Contains("(global::MyCode.Status)1")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithStructDefaultValue_ShouldGenerateDefaultKeyword()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IService.CreateMock();
			         }
			     }

			     public interface IService
			     {
			         void Process(DateTime time = default);
			     }
			     """, typeof(DateTime));

		await That(result.Sources).ContainsKey("Mock.IService.g.cs");
		await That(result.Sources["Mock.IService.g.cs"])
			.Contains("DateTime time = default")
			.IgnoringNewlineStyle();
	}

	[Test]
	public async Task WithMultipleImplementations_ShouldOnlyHaveOneExplicitImplementation()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock().Implementing<IMyServiceBase1>().Implementing<IMyServiceBase2>();
			         }
			     }

			     public interface IMyService : IMyServiceBase1
			     {
			         new string Value();
			         string Value(string p1);
			     }

			     public interface IMyServiceBase1 : IMyServiceBase2
			     {
			         new int Value();
			         int Value(int p1);
			     }

			     public interface IMyServiceBase2
			     {
			         long Value();
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService__IMyServiceBase1__IMyServiceBase2.g.cs");
		await That(result.Sources["Mock.IMyService__IMyServiceBase1__IMyServiceBase2.g.cs"])
			.Contains("public string Value()").Once().And
			.Contains("public string Value(string p1)").Once().And
			.Contains("int global::MyCode.IMyServiceBase1.Value()").Once().And
			.Contains("public int Value(int p1)").Once().And
			.Contains("long global::MyCode.IMyServiceBase2.Value()").Once();
	}

	[Test]
	public async Task
		StaticAbstract_WithCollidingSignature_ShouldEmitStaticKeywordOnExplicitImplementation()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IDerived.CreateMock();
			         }
			     }

			     public interface IBase
			     {
			         static abstract int Compute();
			     }

			     public interface IDerived : IBase
			     {
			         new static abstract int Compute();
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IDerived.g.cs");
		await That(result.Sources["Mock.IDerived.g.cs"])
			.Contains("static int global::MyCode.IBase.Compute(")
			.Because(
				"a colliding static abstract method on a base interface must be emitted as an explicit static implementation, with the static keyword preserved");
	}

	[Test]
	public async Task WithParameterNamedI_ShouldNotCollideWithVerifyLambdaVariable()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void Do(int i, string s);
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task WithParametersNamedLikeSetupVariables_ShouldCompile()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void Run(int setup, int methodSetup, int s_methodSetup);
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task RefReturn_ShouldCompile()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         ref int GetByRef();
			         ref readonly int GetByRefReadonly();
			     }
			     """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task ShouldImplementAllMethodsFromInterfaces()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         bool MyMethod1(int index);
			         void MyMethod2(int index, bool isReadOnly);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod1(int)" />
			          		public bool MyMethod1(int index)
			          		{
			          """).IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<bool, int>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod1, \"global::MyCode.IMyService.MyMethod1\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			bool wrappedResult = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod1, "global::MyCode.IMyService.MyMethod1", index);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wrappedResult = wraps.MyMethod1(index);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(index);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod1(int)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(index, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<bool>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(bool)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!, index) });
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod2(int, bool)" />
			          		public void MyMethod2(int index, bool isReadOnly)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.VoidMethodSetup<int, bool>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod2, \"global::MyCode.IMyService.MyMethod2\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int, bool>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod2, "global::MyCode.IMyService.MyMethod2", index, isReadOnly);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wraps.MyMethod2(index, isReadOnly);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(index, isReadOnly);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod2(int, bool)' was invoked without prior setup.");
			          			}
			          		}
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldImplementImplicitlyInheritedMethods()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService : IMyServiceBase1
			     {
			         int MyDirectMethod(int value);
			     }

			     public interface IMyServiceBase1 : IMyServiceBase2
			     {
			         int MyBaseMethod1(int value);
			     }

			     public interface IMyServiceBase2 : IMyServiceBase3
			     {
			         int MyBaseMethod2(int value);
			     }

			     public interface IMyServiceBase3
			     {
			         int MyBaseMethod3(int value);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyDirectMethod(int)" />
			          		public int MyDirectMethod(int value)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.IMyService.MemberId_MyDirectMethod, \"global::MyCode.IMyService.MyDirectMethod\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			int wrappedResult = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyDirectMethod, "global::MyCode.IMyService.MyDirectMethod", value);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wrappedResult = wraps.MyDirectMethod(value);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(value);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyDirectMethod(int)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(value, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, value) });
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyServiceBase1.MyBaseMethod1(int)" />
			          		public int MyBaseMethod1(int value)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.IMyService.MemberId_MyBaseMethod1, \"global::MyCode.IMyServiceBase1.MyBaseMethod1\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			int wrappedResult = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyBaseMethod1, "global::MyCode.IMyServiceBase1.MyBaseMethod1", value);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyServiceBase1 wraps)
			          				{
			          					wrappedResult = wraps.MyBaseMethod1(value);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(value);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyServiceBase1.MyBaseMethod1(int)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(value, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, value) });
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyServiceBase2.MyBaseMethod2(int)" />
			          		public int MyBaseMethod2(int value)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.IMyService.MemberId_MyBaseMethod2, \"global::MyCode.IMyServiceBase2.MyBaseMethod2\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			int wrappedResult = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyBaseMethod2, "global::MyCode.IMyServiceBase2.MyBaseMethod2", value);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyServiceBase2 wraps)
			          				{
			          					wrappedResult = wraps.MyBaseMethod2(value);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(value);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyServiceBase2.MyBaseMethod2(int)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(value, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, value) });
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyServiceBase3.MyBaseMethod3(int)" />
			          		public int MyBaseMethod3(int value)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int, int>>(global::Mockolate.Mock.IMyService.MemberId_MyBaseMethod3, \"global::MyCode.IMyServiceBase3.MyBaseMethod3\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			int wrappedResult = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyBaseMethod3, "global::MyCode.IMyServiceBase3.MyBaseMethod3", value);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyServiceBase3 wraps)
			          				{
			          					wrappedResult = wraps.MyBaseMethod3(value);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(value);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyServiceBase3.MyBaseMethod3(int)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(value, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<int>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(int)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(int)!, value) });
			          		}
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldImplementVirtualMethodsOfClassesAndAllExplicitlyFromAdditionalInterfaces()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = MyService.CreateMock().Implementing<IMyOtherService>();
			     		_ = MyProtectedService.CreateMock();
			         }
			     }

			     public class MyService
			     {
			         public virtual void MyMethod1(int index, ref int value1, out bool flag)
			         {
			             flag = true;
			         }
			         protected virtual bool MyMethod2(int index, bool isReadOnly, ref int value1, out bool flag)
			         {
			             flag = true;
			         }
			         public void MyNonVirtualMethod();
			     }

			     public class MyProtectedService
			     {
			         protected virtual bool MyMethod(int index, bool isReadOnly, ref int value1, out bool flag)
			         {
			             flag = true;
			         }
			     }

			     public interface IMyOtherService
			     {
			         int SomeOtherMethod();
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.MyService__IMyOtherService.g.cs");
		await That(result.Sources["Mock.MyService__IMyOtherService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.MyService.MyMethod1(int, ref int, out bool)" />
			          		public override void MyMethod1(int index, ref int value1, out bool flag)
			          		{
			          			var ref_value1 = value1;
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.VoidMethodSetup<int, int, bool>>(global::Mockolate.Mock.MyService__IMyOtherService.MemberId_MyMethod1, \"global::MyCode.MyService.MyMethod1\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			flag = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int, int, bool>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.MyService__IMyOtherService.MemberId_MyMethod1, "global::MyCode.MyService.MyMethod1", index, value1, flag);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.MyService wraps)
			          				{
			          					wraps.MyMethod1(index, ref value1, out flag);
			          					hasWrappedResult = true;
			          				}
			          				if (!(methodSetup?.SkipBaseClass(this.MockRegistry.Behavior) ?? this.MockRegistry.Behavior.SkipBaseClass) && !hasWrappedResult)
			          				{
			          					base.MyMethod1(index, ref value1, out flag);
			          					hasWrappedResult = true;
			          				}
			          				if (!hasWrappedResult || methodSetup is global::Mockolate.Setup.VoidMethodSetup<int, int, bool>.WithParameterCollection)
			          				{
			          					if (methodSetup is global::Mockolate.Setup.VoidMethodSetup<int, int, bool>.WithParameterCollection wpc)
			          					{
			          						if (wpc.Parameter2 is global::Mockolate.Parameters.IRefParameter<int> refParam2)
			          						{
			          							value1 = refParam2.GetValue(value1);
			          						}
			          						if (wpc.Parameter3 is global::Mockolate.Parameters.IOutParameter<bool> outParam3 && outParam3.TryGetValue(out bool outTemp3))
			          						{
			          							flag = outTemp3;
			          						}
			          						else if (!hasWrappedResult)
			          						{
			          							flag = this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!);
			          						}
			          					}
			          					else
			          					{
			          						flag = this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!);
			          					}
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(index, value1, flag);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.MyService.MyMethod1(int, int, bool)' was invoked without prior setup.");
			          			}
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.MyService.MyMethod2(int, bool, ref int, out bool)" />
			          		protected override bool MyMethod2(int index, bool isReadOnly, ref int value1, out bool flag)
			          		{
			          			var ref_value1 = value1;
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<bool, int, bool, int, bool>>(global::Mockolate.Mock.MyService__IMyOtherService.MemberId_MyMethod2, \"global::MyCode.MyService.MyMethod2\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			bool wrappedResult = default!;
			          			flag = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int, bool, int, bool>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.MyService__IMyOtherService.MemberId_MyMethod2, "global::MyCode.MyService.MyMethod2", index, isReadOnly, value1, flag);
			          			}
			          			try
			          			{
			          				if (!(methodSetup?.SkipBaseClass(this.MockRegistry.Behavior) ?? this.MockRegistry.Behavior.SkipBaseClass))
			          				{
			          					wrappedResult = base.MyMethod2(index, isReadOnly, ref value1, out flag);
			          					hasWrappedResult = true;
			          				}
			          				if (!hasWrappedResult || methodSetup is global::Mockolate.Setup.ReturnMethodSetup<bool, int, bool, int, bool>.WithParameterCollection)
			          				{
			          					if (methodSetup is global::Mockolate.Setup.ReturnMethodSetup<bool, int, bool, int, bool>.WithParameterCollection wpc)
			          					{
			          						if (wpc.Parameter3 is global::Mockolate.Parameters.IRefParameter<int> refParam3)
			          						{
			          							value1 = refParam3.GetValue(value1);
			          						}
			          						if (wpc.Parameter4 is global::Mockolate.Parameters.IOutParameter<bool> outParam4 && outParam4.TryGetValue(out bool outTemp4))
			          						{
			          							flag = outTemp4;
			          						}
			          						else if (!hasWrappedResult)
			          						{
			          							flag = this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!);
			          						}
			          					}
			          					else
			          					{
			          						flag = this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!);
			          					}
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(index, isReadOnly, value1, flag);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.MyService.MyMethod2(int, bool, int, bool)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(index, isReadOnly, value1, flag, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<bool>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(bool)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!, index, isReadOnly, value1, flag) });
			          		}
			          """).IgnoringNewlineStyle().And
			.DoesNotContain("MyNonVirtualMethod").Because("The method is not virtual!").And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyOtherService.SomeOtherMethod()" />
			          		int global::MyCode.IMyOtherService.SomeOtherMethod()
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<int>>(global::Mockolate.Mock.MyService__IMyOtherService.MemberId_SomeOtherMethod, \"global::MyCode.IMyOtherService.SomeOtherMethod\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			int wrappedResult = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.MyService__IMyOtherService.MemberId_SomeOtherMethod, "global::MyCode.IMyOtherService.SomeOtherMethod");
			          			}
			          			try
			          			{
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks();
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyOtherService.SomeOtherMethod()' was invoked without prior setup.");
			          			}
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldSupportOptionalParameters()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void MyMethod1(int a, int b = 1, bool? c = null, string d = "default");
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          public void MyMethod1(int a, int b = 1, bool? c = null, string d = "default")
			          """);
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		global::Mockolate.Setup.IVoidMethodSetupWithCallback<int, int, bool?, string> global::Mockolate.Mock.IMockSetupForIMyService.MyMethod1(global::Mockolate.Parameters.IParameter<int>? a, global::Mockolate.Parameters.IParameter<int>? b, global::Mockolate.Parameters.IParameter<bool?>? c, global::Mockolate.Parameters.IParameter<string>? d)
			          		{
			          			var methodSetup = new global::Mockolate.Setup.VoidMethodSetup<int, int, bool?, string>.WithParameterCollection(this.MockRegistry, "global::MyCode.IMyService.MyMethod1", global::Mockolate.CovariantParameterAdapter<int>.Wrap(a ?? global::Mockolate.Internals.Matchers.IsNull<int>()), global::Mockolate.CovariantParameterAdapter<int>.Wrap(b ?? global::Mockolate.It.Is<int>(1)), global::Mockolate.CovariantParameterAdapter<bool?>.Wrap(c ?? global::Mockolate.It.Is<bool?>(null)), global::Mockolate.CovariantParameterAdapter<string>.Wrap(d ?? global::Mockolate.It.Is<string>("default")));
			          			this.MockRegistry.SetupMethod(global::Mockolate.Mock.IMyService.MemberId_MyMethod1, methodSetup);
			          			return methodSetup;
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		global::Mockolate.Verify.VerificationResult<IMockVerifyForIMyService> IMockVerifyForIMyService.MyMethod1(global::Mockolate.Parameters.IParameter<int>? a, global::Mockolate.Parameters.IParameter<int>? b, global::Mockolate.Parameters.IParameter<bool?>? c, global::Mockolate.Parameters.IParameter<string>? d)
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldSupportParamsParameters()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void MyMethod1(int a, params int[] b);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          public void MyMethod1(int a, params int[] b)
			          """);
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		global::Mockolate.Setup.IVoidMethodSetupWithCallback<int, int[]> global::Mockolate.Mock.IMockSetupForIMyService.MyMethod1(global::Mockolate.Parameters.IParameter<int>? a, global::Mockolate.Parameters.IParameter<int[]>? b)
			          		{
			          			var methodSetup = new global::Mockolate.Setup.VoidMethodSetup<int, int[]>.WithParameterCollection(this.MockRegistry, "global::MyCode.IMyService.MyMethod1", global::Mockolate.CovariantParameterAdapter<int>.Wrap(a ?? global::Mockolate.Internals.Matchers.IsNull<int>()), global::Mockolate.CovariantParameterAdapter<int[]>.Wrap(b ?? global::Mockolate.Internals.Matchers.IsNull<int[]>()));
			          			this.MockRegistry.SetupMethod(global::Mockolate.Mock.IMyService.MemberId_MyMethod1, methodSetup);
			          			return methodSetup;
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		global::Mockolate.Verify.VerificationResult<IMockVerifyForIMyService> IMockVerifyForIMyService.MyMethod1(global::Mockolate.Parameters.IParameter<int>? a, global::Mockolate.Parameters.IParameter<int[]>? b)
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldSupportRefInAndOutParameters()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void MyMethod1(ref int index);
			         bool MyMethod2(int index, out bool isReadOnly);
			         void MyMethod3(in MyReadonlyStruct p1);
			         void MyMethod4(ref readonly MyReadonlyStruct p1);
			     }

			     public readonly struct MyReadonlyStruct
			     {
			         public int Value { get; init; }
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod1(ref int)" />
			          		public void MyMethod1(ref int index)
			          		{
			          			var ref_index = index;
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.VoidMethodSetup<int>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod1, \"global::MyCode.IMyService.MyMethod1\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod1, "global::MyCode.IMyService.MyMethod1", index);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wraps.MyMethod1(ref index);
			          					hasWrappedResult = true;
			          				}
			          				if (!hasWrappedResult || methodSetup is global::Mockolate.Setup.VoidMethodSetup<int>.WithParameterCollection)
			          				{
			          					if (methodSetup is global::Mockolate.Setup.VoidMethodSetup<int>.WithParameterCollection wpc)
			          					{
			          						if (wpc.Parameter1 is global::Mockolate.Parameters.IRefParameter<int> refParam1)
			          						{
			          							index = refParam1.GetValue(index);
			          						}
			          					}
			          					else
			          					{
			          					}
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(index);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod1(int)' was invoked without prior setup.");
			          			}
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod2(int, out bool)" />
			          		public bool MyMethod2(int index, out bool isReadOnly)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.ReturnMethodSetup<bool, int, bool>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod2, \"global::MyCode.IMyService.MyMethod2\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			bool wrappedResult = default!;
			          			isReadOnly = default!;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<int, bool>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod2, "global::MyCode.IMyService.MyMethod2", index, isReadOnly);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wrappedResult = wraps.MyMethod2(index, out isReadOnly);
			          					hasWrappedResult = true;
			          				}
			          				if (!hasWrappedResult || methodSetup is global::Mockolate.Setup.ReturnMethodSetup<bool, int, bool>.WithParameterCollection)
			          				{
			          					if (methodSetup is global::Mockolate.Setup.ReturnMethodSetup<bool, int, bool>.WithParameterCollection wpc)
			          					{
			          						if (wpc.Parameter2 is global::Mockolate.Parameters.IOutParameter<bool> outParam2 && outParam2.TryGetValue(out bool outTemp2))
			          						{
			          							isReadOnly = outTemp2;
			          						}
			          						else if (!hasWrappedResult)
			          						{
			          							isReadOnly = this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!);
			          						}
			          					}
			          					else
			          					{
			          						isReadOnly = this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!);
			          					}
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(index, isReadOnly);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod2(int, bool)' was invoked without prior setup.");
			          			}
			          			if (methodSetup?.HasReturnCallbacks != true && hasWrappedResult)
			          			{
			          				return wrappedResult;
			          			}
			          			return methodSetup?.TryGetReturnValue(index, isReadOnly, out var returnValue) == true ? returnValue : (this.MockRegistry.Behavior.DefaultValue.Probe<bool>() switch { global::Mockolate.Internals.DefaultValueSource.None => default(bool)!, global::Mockolate.Internals.DefaultValueSource.WithoutArguments => this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!), _ => this.MockRegistry.Behavior.DefaultValue.Generate(default(bool)!, index, isReadOnly) });
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod3(in global::MyCode.MyReadonlyStruct)" />
			          		public void MyMethod3(in global::MyCode.MyReadonlyStruct p1)
			          		{
			          			var ref_p1 = p1;
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.VoidMethodSetup<global::MyCode.MyReadonlyStruct>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod3, \"global::MyCode.IMyService.MyMethod3\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<global::MyCode.MyReadonlyStruct>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod3, "global::MyCode.IMyService.MyMethod3", p1);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wraps.MyMethod3(in p1);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(p1);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod3(MyReadonlyStruct)' was invoked without prior setup.");
			          			}
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.IMyService.MyMethod4(ref readonly global::MyCode.MyReadonlyStruct)" />
			          		public void MyMethod4(ref readonly global::MyCode.MyReadonlyStruct p1)
			          		{
			          			var ref_p1 = p1;
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.VoidMethodSetup<global::MyCode.MyReadonlyStruct>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod4, \"global::MyCode.IMyService.MyMethod4\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<global::MyCode.MyReadonlyStruct>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod4, "global::MyCode.IMyService.MyMethod4", p1);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wraps.MyMethod4(in p1);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(p1);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod4(MyReadonlyStruct)' was invoked without prior setup.");
			          			}
			          		}
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldSupportSpanParameters()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void MyMethod1(Span<char> buffer);
			         bool MyMethod2(ReadOnlySpan<int> values);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		global::Mockolate.Setup.IVoidMethodSetupWithCallback<global::Mockolate.Setup.SpanWrapper<char>> global::Mockolate.Mock.IMockSetupForIMyService.MyMethod1(global::Mockolate.Parameters.ISpanParameter<char> buffer)
			          		{
			          			var methodSetup = new global::Mockolate.Setup.VoidMethodSetup<global::Mockolate.Setup.SpanWrapper<char>>.WithParameterCollection(this.MockRegistry, "global::MyCode.IMyService.MyMethod1", global::Mockolate.CovariantParameterAdapter<global::Mockolate.Setup.SpanWrapper<char>>.Wrap(buffer));
			          			this.MockRegistry.SetupMethod(global::Mockolate.Mock.IMyService.MemberId_MyMethod1, methodSetup);
			          			return methodSetup;
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		global::Mockolate.Setup.IReturnMethodSetupWithCallback<bool, global::Mockolate.Setup.ReadOnlySpanWrapper<int>> global::Mockolate.Mock.IMockSetupForIMyService.MyMethod2(global::Mockolate.Parameters.IReadOnlySpanParameter<int> values)
			          		{
			          			var methodSetup = new global::Mockolate.Setup.ReturnMethodSetup<bool, global::Mockolate.Setup.ReadOnlySpanWrapper<int>>.WithParameterCollection(this.MockRegistry, "global::MyCode.IMyService.MyMethod2", global::Mockolate.CovariantParameterAdapter<global::Mockolate.Setup.ReadOnlySpanWrapper<int>>.Wrap(values));
			          			this.MockRegistry.SetupMethod(global::Mockolate.Mock.IMyService.MemberId_MyMethod2, methodSetup);
			          			return methodSetup;
			          		}
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		global::Mockolate.Verify.VerificationResult<IMockVerifyForIMyService> IMockVerifyForIMyService.MyMethod1(global::Mockolate.Parameters.IVerifySpanParameter<char> buffer)
			          """).IgnoringNewlineStyle().And
			.Contains("""
			          		global::Mockolate.Verify.VerificationResult<IMockVerifyForIMyService> IMockVerifyForIMyService.MyMethod2(global::Mockolate.Parameters.IVerifyReadOnlySpanParameter<int> values)
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task ShouldSupportSpecialTypes()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IMyService.CreateMock();
			         }
			     }

			     public interface IMyService
			     {
			         void MyMethod(object v1, bool v2, string v3, char v4, byte v5, sbyte v6, short v7, ushort v8, int v9, uint v10, long v11, ulong v12, float v13, double v14, decimal v15);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
		await That(result.Sources["Mock.IMyService.g.cs"])
			.Contains("""
			          		public void MyMethod(object v1, bool v2, string v3, char v4, byte v5, sbyte v6, short v7, ushort v8, int v9, uint v10, long v11, ulong v12, float v13, double v14, decimal v15)
			          		{
			          """)
			.IgnoringNewlineStyle().And
			.Contains(
				"if (methodSetup is null && this.MockRegistry.GetFallbackMethodSetups<global::Mockolate.Setup.VoidMethodSetup<object, bool, string, char, byte, sbyte, short, ushort, int, uint, long, ulong, float, double, decimal>>(global::Mockolate.Mock.IMyService.MemberId_MyMethod, \"global::MyCode.IMyService.MyMethod\") is { } fallback_methodSetup)")
			.IgnoringNewlineStyle().And
			.Contains("""
			          			bool hasWrappedResult = false;
			          			if (this.MockRegistry.Behavior.SkipInteractionRecording == false)
			          			{
			          				global::Mockolate.Internals.MethodRecords<object, bool, string, char, byte, sbyte, short, ushort, int, uint, long, ulong, float, double, decimal>.Append((global::Mockolate.Internals.MockInteractions)this.MockRegistry.Interactions, global::Mockolate.Mock.IMyService.MemberId_MyMethod, "global::MyCode.IMyService.MyMethod", v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
			          			}
			          			try
			          			{
			          				if (this.MockRegistry.Wraps is global::MyCode.IMyService wraps)
			          				{
			          					wraps.MyMethod(v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
			          					hasWrappedResult = true;
			          				}
			          			}
			          			finally
			          			{
			          				methodSetup?.TriggerCallbacks(v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15);
			          			}
			          			if (methodSetup is null && !hasWrappedResult && this.MockRegistry.Behavior.ThrowWhenNotSetup)
			          			{
			          				throw new global::Mockolate.Exceptions.MockNotSetupException("The method 'global::MyCode.IMyService.MyMethod(object, bool, string, char, byte, sbyte, short, ushort, int, uint, long, ulong, float, double, decimal)' was invoked without prior setup.");
			          			}
			          		}
			          """).IgnoringNewlineStyle();
	}

	[Test]
	public async Task StaticAbstract_WithParameter_ShouldRecordTheArgument()
	{
		GeneratorResult result = Generator
			.Run("""
			     using Mockolate;

			     namespace MyCode;

			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = IStaticOps.CreateMock();
			         }
			     }

			     public interface IStaticOps
			     {
			         static abstract int DoIt(int value);
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.IStaticOps.g.cs");
		await That(result.Sources["Mock.IStaticOps.g.cs"])
			.Contains("global::Mockolate.Internals.MethodRecords<int>").And
			.Contains(".Append((global::Mockolate.Internals.MockInteractions)global::Mockolate.Mock.IStaticOps.MockRegistryProvider.Value.Interactions, ")
			.Because(
				"static methods record their calls in the interactions of the AsyncLocal-backed registry")
			.And
			.Contains("\"global::MyCode.IStaticOps.DoIt\", value);")
			.Because("the static-method fast-buffer branch must include the call argument when arity > 0");
	}

	[Test]
	public async Task Override_WithConstrainedGeneric_ShouldNotRepeatConstraints()
	{
		GeneratorResult result = Generator
			.Run("""
			     using System;
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = MyService.CreateMock();
			         }
			     }

			     public interface IMyInterface
			     {
			     }

			     public class MyService
			     {
			         public virtual bool MyMethod<T>(T entity)
			             where T : IMyInterface
			         {
			             return true;
			         }
			     }
			     """);

		await That(result.Sources).ContainsKey("Mock.MyService.g.cs");
		await That(result.Sources["Mock.MyService.g.cs"])
			.Contains("""
			          		/// <inheritdoc cref="global::MyCode.MyService.MyMethod{T}(T)" />
			          		public override bool MyMethod<T>(T entity)
			          			where T : default
			          		{
			          """).IgnoringNewlineStyle()
			.Because("CS0460: constraints on override methods are inherited from the base method, only `class`, `struct` or `default` may be stated");
	}

	[Test]
	public async Task Override_WithUnconstrainedGeneric_ShouldHaveDefaultConstraint()
	{
		GeneratorResult result = Generator
			.Run("""
			     #nullable enable
			     using Mockolate;

			     namespace MyCode;
			     public class Program
			     {
			         public static void Main(string[] args)
			         {
			     		_ = MyService.CreateMock();
			         }
			     }

			     public abstract class MyServiceBase
			     {
			         public abstract T? MyMethod<T>(T? entity);
			         public abstract void MyConstrainedMethod<T>(T entity)
			             where T : class;
			     }

			     public abstract class MyService : MyServiceBase
			     {
			         public override T? MyMethod<T>(T? entity)
			             where T : default
			             => entity;
			         public override void MyConstrainedMethod<T>(T entity)
			         {
			         }
			     }
			     """);

		await That(result.Diagnostics).IsEmpty()
			.Because("'where T : default' is only valid for a type parameter that is neither constrained to a reference type nor to a value type (CS8822)");
		await That(result.Sources).ContainsKey("Mock.MyService.g.cs");
		await That(result.Sources["Mock.MyService.g.cs"])
			.Contains("""
			          		public override T? MyMethod<T>(T? entity)
			          			where T : default
			          		{
			          """).IgnoringNewlineStyle()
			.Because("without the default constraint T? means Nullable<T> in an override").And
			.Contains("""
			          		public override void MyConstrainedMethod<T>(T entity)
			          			where T : class
			          		{
			          """).IgnoringNewlineStyle()
			.Because("a type parameter that is constrained to a reference type must state `class` instead of `default`");
	}
}

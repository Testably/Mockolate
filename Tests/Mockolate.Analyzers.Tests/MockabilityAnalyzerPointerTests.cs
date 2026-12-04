using System.Threading.Tasks;
using Verifier = Mockolate.Analyzers.Tests.Verifiers.CSharpAnalyzerVerifier<Mockolate.Analyzers.MockabilityAnalyzer>;

namespace Mockolate.Analyzers.Tests;

/// <summary>
///     Coverage for <c>Mockolate0002</c> on types that must implement a member whose signature names a pointer type.
/// </summary>
public sealed partial class MockabilityAnalyzerPointerTests
{
	[Test]
	[Arguments("int* MyMember();", "MyNamespace.MyType.MyMember()", "int*")]
	[Arguments("void* MyMember();", "MyNamespace.MyType.MyMember()", "void*")]
	[Arguments("delegate*<int, void> MyMember();", "MyNamespace.MyType.MyMember()", "delegate*<int, void>")]
	[Arguments("ref int* MyMember();", "MyNamespace.MyType.MyMember()", "int*")]
	[Arguments("System.Collections.Generic.List<int*[]> MyMember();", "MyNamespace.MyType.MyMember()",
		"System.Collections.Generic.List<int*[]>")]
	[Arguments("void MyMember(int value, int* pointer);", "MyNamespace.MyType.MyMember(int, int*)", "int*")]
	[Arguments("void MyMember(out int* pointer);", "MyNamespace.MyType.MyMember(out int*)", "int*")]
	[Arguments("void MyMember(int*[] pointers);", "MyNamespace.MyType.MyMember(int*[])", "int*[]")]
	[Arguments("void MyMember<T>(T value) where T : System.Collections.Generic.IEnumerable<int*[]>;",
		"MyNamespace.MyType.MyMember<T>(T)", "System.Collections.Generic.IEnumerable<int*[]>")]
	[Arguments("int* MyMember { get; set; }", "MyNamespace.MyType.MyMember", "int*")]
	[Arguments("int* this[int index] { get; }", "MyNamespace.MyType.this[int]", "int*")]
	[Arguments("int this[int* index] { get; }", "MyNamespace.MyType.this[int*]", "int*")]
	[Arguments("event PointerHandler MyMember;", "MyNamespace.MyType.MyMember", "int*")]
	[Arguments("event System.Action<int*[]> MyMember;", "MyNamespace.MyType.MyMember", "System.Action<int*[]>")]
	public async Task WhenInterfaceMemberUsesAPointerType_ShouldBeFlagged(string member, string reportedMember,
		string reportedType) => await Verifier
		.VerifyAnalyzerAsync(
			Source($$"""
			         public unsafe interface MyType
			         {
			         	{{member}}
			         }
			         """),
			Verifier.Diagnostic(Rules.MockabilityRule)
				.WithLocation(0)
				.WithArguments("MyNamespace.MyType",
					$"the member '{reportedMember}' must be implemented, but its signature uses the type '{reportedType}', and pointer types are not supported")
		);

	[Test]
	[Arguments("public abstract int* MyMember();", "MyNamespace.MyType.MyMember()")]
	[Arguments("protected abstract void MyMember(int* pointer);", "MyNamespace.MyType.MyMember(int*)")]
	[Arguments("public abstract int* MyMember { get; }", "MyNamespace.MyType.MyMember")]
	[Arguments("public abstract event PointerHandler MyMember;", "MyNamespace.MyType.MyMember")]
	public async Task WhenAbstractClassMemberUsesAPointerType_ShouldBeFlagged(string member, string reportedMember)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public abstract unsafe class MyType
				         {
				         	{{member}}
				         }
				         """),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments("MyNamespace.MyType",
						$"the member '{reportedMember}' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
			);

	[Test]
	public async Task WhenAbstractMemberWithAPointerTypeIsInherited_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			Source("""
			       public abstract unsafe class MyBaseType
			       {
			       	public abstract int* MyMember();
			       }

			       public abstract class MyType : MyBaseType
			       {
			       }
			       """),
			Verifier.Diagnostic(Rules.MockabilityRule)
				.WithLocation(0)
				.WithArguments("MyNamespace.MyType",
					"the member 'MyNamespace.MyBaseType.MyMember()' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
		);

	[Test]
	public async Task WhenAbstractMemberWithAPointerTypeIsAlreadyOverridden_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			Source("""
			       public abstract unsafe class MyBaseType
			       {
			       	public abstract int* MyMember();
			       	public abstract int* MyProperty { get; }
			       }

			       public abstract unsafe class MyType : MyBaseType
			       {
			       	public override int* MyMember() => null;
			       	public override int* MyProperty => null;
			       }
			       """));

	[Test]
	public async Task WhenOnlyOneAccessorOfAnAbstractPropertyWithAPointerTypeIsOverridden_ShouldBeFlagged()
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source("""
				       public abstract unsafe class MyBaseType
				       {
				       	public abstract int* MyProperty { get; set; }
				       }

				       public abstract unsafe class MyType : MyBaseType
				       {
				       	public override int* MyProperty { get => null; }
				       }
				       """),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments("MyNamespace.MyType",
						"the member 'MyNamespace.MyBaseType.MyProperty' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
			);

	[Test]
	[Arguments("")]
	[Arguments("MyBaseType, ")]
	public async Task WhenInterfaceMemberWithAPointerTypeIsImplementedByAnInheritedInterface_ShouldNotBeFlagged(
		string otherInterfaces)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public unsafe interface MyBaseType
				         {
				         	int* MyMember();
				         	int* MyProperty { get; set; }
				         	event PointerHandler MyEvent;
				         }

				         public unsafe interface MyImplementingType : MyBaseType
				         {
				         	int* MyBaseType.MyMember() => null;
				         	int* MyBaseType.MyProperty { get => null; set { } }
				         	event PointerHandler MyBaseType.MyEvent { add { } remove { } }
				         }

				         public interface MyType : {{otherInterfaces}}MyImplementingType
				         {
				         }
				         """));

	[Test]
	[Arguments("abstract int* MyBaseType.MyMember();", "MyNamespace.MyBaseType.MyMember()")]
	[Arguments("abstract int* MyBaseType.MyProperty { get; }", "MyNamespace.MyBaseType.MyProperty")]
	[Arguments("abstract event PointerHandler MyBaseType.MyEvent;", "MyNamespace.MyBaseType.MyEvent")]
	public async Task WhenInterfaceMemberWithAPointerTypeIsDeclaredAbstractAgainByAnInheritedInterface_ShouldBeFlagged(
		string member, string reportedMember)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public unsafe interface MyBaseType
				         {
				         	int* MyMember() => null;
				         	int* MyProperty => null;
				         	event PointerHandler MyEvent { add { } remove { } }
				         }

				         public unsafe interface MyAbstractType : MyBaseType
				         {
				         	{{member}}
				         }

				         public interface MyType : MyAbstractType
				         {
				         }
				         """),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments("MyNamespace.MyType",
						$"the member '{reportedMember}' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
			);

	[Test]
	[Arguments("int* MyMember();", "int* MyBaseType.MyMember() => null;", "MyNamespace.MyBaseType.MyMember()")]
	[Arguments("int* MyMember() => null;", "int* MyBaseType.MyMember() => null;", "MyNamespace.MyBaseType.MyMember()")]
	[Arguments("int* MyProperty { get; }", "int* MyBaseType.MyProperty => null;", "MyNamespace.MyBaseType.MyProperty")]
	[Arguments("event PointerHandler MyEvent;", "event PointerHandler MyBaseType.MyEvent { add { } remove { } }",
		"MyNamespace.MyBaseType.MyEvent")]
	public async Task WhenInterfaceMemberWithAPointerTypeHasTwoMostSpecificImplementations_ShouldBeFlagged(
		string baseMember, string implementation, string reportedMember)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public unsafe interface MyBaseType
				         {
				         	{{baseMember}}
				         }

				         public unsafe interface MyFirstType : MyBaseType
				         {
				         	{{implementation}}
				         }

				         public unsafe interface MySecondType : MyBaseType
				         {
				         	{{implementation}}
				         }

				         public interface MyType : MyFirstType, MySecondType
				         {
				         }
				         """),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments("MyNamespace.MyType",
						$"the member '{reportedMember}' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
			);

	[Test]
	[Arguments("public interface MyType<T> { }", "MyType<int*[]>")]
	[Arguments("public class MyType<T> { }", "MyType<System.Collections.Generic.List<int*[]>>")]
	[Arguments("public delegate void MyType<T>();", "MyType<int*[]>")]
	[Arguments("public class MyOuterType<T> { public interface MyType { } }", "MyOuterType<int*[]>.MyType")]
	public async Task WhenTypeHasAPointerTypeAsTypeArgument_ShouldBeFlagged(string declaration, string mockedType)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source(declaration, mockedType),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments($"MyNamespace.{mockedType}",
						"it has a pointer type as a type argument, and pointer types are not supported")
			);

	[Test]
	public async Task WhenInterfaceInheritsAnInterfaceWithAPointerTypeAsTypeArgument_ShouldBeFlagged()
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source("""
				       public interface MyBaseType<T>
				       {
				       }

				       public unsafe interface MyType : MyBaseType<int*[]>
				       {
				       }
				       """),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments("MyNamespace.MyType",
						"it inherits the interface 'MyNamespace.MyBaseType<int*[]>', which has a pointer type as a type argument, and pointer types are not supported")
			);

	[Test]
	public async Task WhenClassInheritsAClassWithAPointerTypeAsTypeArgument_ShouldNotBeFlagged()
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source("""
				       public interface MyInterface<T>
				       {
				       }

				       public class MyBaseType<T>
				       {
				       	public virtual T MyMember() => default!;
				       }

				       public unsafe class MyType : MyBaseType<int*[]>, MyInterface<int*[]>
				       {
				       }
				       """));

	[Test]
	[Arguments("public virtual int* MyMember() => null;")]
	[Arguments("public virtual void MyMember(int* pointer) { }")]
	[Arguments("public virtual int* MyMember { get; set; }")]
	[Arguments("public virtual int this[int* index] => 0;")]
	[Arguments("public virtual event PointerHandler MyMember { add { } remove { } }")]
	[Arguments("public int* MyMember() => null;")]
	public async Task WhenClassMemberWithAPointerTypeIsNotAbstract_ShouldNotBeFlagged(string member) => await Verifier
		.VerifyAnalyzerAsync(
			Source($$"""
			         public unsafe class MyType
			         {
			         	{{member}}
			         }
			         """));

	[Test]
	[Arguments("public virtual int* MyMember() => null;")]
	[Arguments("int* MyInterface.MyMember() => null;")]
	public async Task WhenClassImplementsAnInterfaceMemberWithAPointerType_ShouldNotBeFlagged(string implementation)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public unsafe interface MyInterface
				         {
				         	int* MyMember();
				         }

				         public unsafe class MyType : MyInterface
				         {
				         	{{implementation}}
				         }
				         """));

	[Test]
	[Arguments("int* MyMember() => null;")]
	[Arguments("void MyMember(int* pointer) { }")]
	[Arguments("int* MyMember => null;")]
	public async Task WhenInterfaceMemberWithAPointerTypeHasADefaultImplementation_ShouldNotBeFlagged(string member)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public unsafe interface MyType
				         {
				         	{{member}}
				         }
				         """));

	[Test]
	[Arguments("PointerHandler MyMember();")]
	[Arguments("void MyMember(PointerHandler handler);")]
	[Arguments("PointerHandler MyMember { get; set; }")]
	public async Task WhenMemberUsesADelegateWithAPointerType_ShouldNotBeFlagged(string member) => await Verifier
		.VerifyAnalyzerAsync(
			Source($$"""
			         public interface MyType
			         {
			         	{{member}}
			         }
			         """));

	[Test]
	[Arguments("public unsafe delegate int* MyType();", "int*")]
	[Arguments("public unsafe delegate void MyType(int value, int* pointer);", "int*")]
	[Arguments("public unsafe delegate void MyType(delegate*<void> callback);", "delegate*<void>")]
	public async Task WhenDelegateUsesAPointerType_ShouldBeFlagged(string @delegate, string reportedType)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source(@delegate),
				Verifier.Diagnostic(Rules.MockabilityRule)
					.WithLocation(0)
					.WithArguments("MyNamespace.MyType",
						$"its signature uses the type '{reportedType}', and pointer types are not supported")
			);

	[Test]
	public async Task WhenEveryConstructorUsesAPointerType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			Source("""
			       public abstract unsafe class MyType
			       {
			       	public MyType(int* pointer) { }
			       	protected MyType(int*[] pointers, int count) { }
			       	private MyType() { }
			       }
			       """),
			Verifier.Diagnostic(Rules.MockabilityRule)
				.WithLocation(0)
				.WithArguments("MyNamespace.MyType",
					"every constructor that the mock could call has a parameter of a pointer type, and pointer types are not supported")
		);

	[Test]
	[Arguments("public MyType(int* pointer) { } public MyType(int value) { }")]
	[Arguments("public MyType(int* pointer) { } protected MyType() { }")]
	[Arguments("")]
	public async Task WhenAConstructorWithoutPointerTypesExists_ShouldNotBeFlagged(string constructors)
		=> await Verifier
			.VerifyAnalyzerAsync(
				Source($$"""
				         public abstract unsafe class MyType
				         {
				         	{{constructors}}
				         }
				         """));

	[Test]
	public async Task WhenAdditionalInterfaceMemberUsesAPointerType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			"""
			namespace Mockolate
			{
				internal static partial class MockExtensionsForIMyInterface
				{
					extension(MyNamespace.IMyInterface mock)
					{
						public static MyNamespace.IMyInterface CreateMock() => default!;
						public MyNamespace.IMyInterface Implementing<TInterface>() => default!;
					}
				}
			}

			namespace MyNamespace
			{
				public interface IMyInterface
				{
				}

				public unsafe interface MyType
				{
					int* MyMember();
				}

				public class MyClass
				{
					public void MyTest()
					{
						_ = IMyInterface.CreateMock().Implementing<{|#0:MyType|}>();
					}
				}
			}
			""",
			Verifier.Diagnostic(Rules.MockabilityRule)
				.WithLocation(0)
				.WithArguments("MyNamespace.MyType",
					"the member 'MyNamespace.MyType.MyMember()' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
		);

	[Test]
	public async Task WhenOnlyTheCombinationRequiresAMemberThatUsesAPointerType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			"""
			namespace Mockolate
			{
				internal static partial class MockExtensionsForIMyLeft
				{
					extension(MyNamespace.IMyLeft mock)
					{
						public static MyNamespace.IMyLeft CreateMock() => default!;
						public MyNamespace.IMyLeft Implementing<TInterface>() => default!;
					}
				}
			}

			namespace MyNamespace
			{
				using Mockolate;

				public unsafe interface IMyBase
				{
					int* MyMember() => null;
				}

				public unsafe interface IMyLeft : IMyBase
				{
					int* IMyBase.MyMember() => null;
				}

				public unsafe interface IMyRight : IMyBase
				{
					int* IMyBase.MyMember() => null;
				}

				public class MyClass
				{
					public void MyTest()
					{
						_ = IMyLeft.CreateMock().Implementing<{|#0:IMyRight|}>();
					}
				}
			}
			""",
			Verifier.Diagnostic(Rules.MockabilityRule)
				.WithLocation(0)
				.WithArguments("MyNamespace.IMyRight",
					"together with the other mocked types, the member 'MyNamespace.IMyBase.MyMember()' must be implemented, but its signature uses the type 'int*', and pointer types are not supported")
		);

	private static string Source(string declarations, string mockedType = "MyType")
		=> $$"""
		     namespace Mockolate
		     {
		     	internal static unsafe partial class MockExtensionsForMyType
		     	{
		     		extension(MyNamespace.{{mockedType}} mock)
		     		{
		     			public static MyNamespace.{{mockedType}} CreateMock() => default!;
		     		}
		     	}
		     }

		     namespace MyNamespace
		     {
		     	public unsafe delegate void PointerHandler(int* pointer);

		     	{{declarations}}

		     	public unsafe class MyClass
		     	{
		     		public void MyTest()
		     		{
		     			_ = {|#0:{{mockedType}}|}.CreateMock();
		     		}
		     	}
		     }
		     """;
}

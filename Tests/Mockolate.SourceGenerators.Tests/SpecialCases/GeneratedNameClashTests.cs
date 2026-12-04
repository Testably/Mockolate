using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class GeneratedNameClashTests
{
	[Test]
	public async Task AutoMocking_WhenTheTypeIsOnlyReachableThroughAReturnType_ShouldCompile()
	{
		GeneratorResult result = Generate("IRoot", """
		                                           public interface IRoot
		                                           {
		                                               Child GetChild();
		                                               IClashes Clashes { get; }
		                                           }

		                                           public interface IHasChild
		                                           {
		                                               void Child();
		                                           }

		                                           public interface Child : IHasChild { }

		                                           public interface IClashes
		                                           {
		                                               int MemberCount { get; }
		                                               int Foo(int value);
		                                               int Foo(string value);
		                                               int Foo_2();
		                                               ref int Get(int key);
		                                               ref int Get(string key);
		                                               T Mock<T>();
		                                           }
		                                           """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Child_1.g.cs");
		await That(result.Sources).ContainsKey("Mock.IClashes.g.cs");
	}

	[Test]
	[Arguments("public int MemberCount;")]
	[Arguments("public int CreateInteractions;")]
	[Arguments("public int MockRegistry => 0;")]
	[Arguments("public static int MockRegistryProvider => 0;")]
	[Arguments("public int MockolateMockRegistryProvider() => 0; public int MockRegistry;")]
	[Arguments("public class MockolateCreateRegistryFromBehavior { }")]
	[Arguments("public int MockolateConstructorArguments;")]
	[Arguments("protected int MemberId_Run;")]
	[Arguments("protected int MemberId_Value_Get;")]
	[Arguments("protected int PropertyAccess_Value_Get;")]
	[Arguments("public void MemberCount() { }")]
	[Arguments("public void MockRegistry() { }")]
	[Arguments("public MyBase() { } public MyBase(int MockolateCreateRegistryFromBehavior) { }")]
	[Arguments("public sealed override string ToString() => string.Empty; public int MockRegistryProvider() => 0;")]
	public async Task Class_WithInheritedMemberNamedLikeAGeneratedMember_ShouldCompile(string member)
	{
		GeneratorResult result = Generate("MyClass", $$"""
		                                               public class MyBase
		                                               {
		                                                   {{member}}
		                                               }

		                                               public class MyClass : MyBase
		                                               {
		                                                   public MyClass(int value) { }
		                                                   public virtual int Value { get; set; }
		                                                   public virtual void Run() { }
		                                               }
		                                               """);

		await That(result.Diagnostics).IsEmpty()
			.Because("the mock class must neither hide the inherited member (CS0108) nor be hidden by it");
	}

	[Test]
	[Arguments("int MemberCount { get; }")]
	[Arguments("int CreateInteractions { get; }")]
	[Arguments("int MockRegistry { get; }")]
	[Arguments("int MockRegistry { get; } int MockolateMockRegistry { get; }")]
	[Arguments("static abstract int MockRegistryProvider { get; }")]
	[Arguments("static abstract int MockRegistryProvider { get; } static abstract int MockolateMockRegistryProvider { get; }")]
	[Arguments("int MockolateCreateRegistryFromBehavior { get; }")]
	[Arguments("int MemberId_Run { get; }")]
	[Arguments("int MemberId_Value_Get { get; }")]
	[Arguments("int MemberId_Value_Set { get; }")]
	[Arguments("int PropertyAccess_Value_Get { get; }")]
	[Arguments("event System.Action MemberId_Changed_Subscribe; event System.Action Changed;")]
	[Arguments("int MemberId_Indexer_int_Get { get; } int this[int key] { get; }")]
	[Arguments("T Get<T>(); T Get<T>(int value); int Get_T__2();")]
	[Arguments("event System.Action Changed; int _mockolateEvent_global__MyCode_IMyBase_Changed { get; }")]
	[Arguments("static abstract event System.Action Changed; static abstract int _mockolateEvent_global__MyCode_IMyBase_Changed { get; }")]
	[Arguments("static abstract int Get(int MockRegistryProvider);")]
	[Arguments("static abstract int Item { get; } static abstract int Get(int MockRegistryProvider, int MockolateMockRegistryProvider);")]
	[Arguments("static abstract ref int GetRef(int _refReturnStorage_global__MyCode_IMyBase_GetRef);")]
	[Arguments("public delegate void Handler(int _mockolateEvent_global__MyCode_IMyBase_Changed); static abstract event Handler Changed;")]
	[Arguments("int Wrapping { get; } int Implementing { get; }")]
	public async Task Interface_WithMemberNamedLikeAGeneratedMember_ShouldCompile(string member)
	{
		GeneratorResult result = Generate("IMyInterface", $$"""
		                                                    public interface IMyBase
		                                                    {
		                                                        {{member}}
		                                                    }

		                                                    public interface IMyInterface : IMyBase
		                                                    {
		                                                        int Value { get; set; }
		                                                        void Run();
		                                                    }
		                                                    """);

		await That(result.Diagnostics).IsEmpty()
			.Because("the mock class would declare two members with the same name (CS0102)");
	}

	[Test]
	public async Task MemberIds_WithMethodNamedLikeTheIdOfAnOverload_ShouldStayUnique()
	{
		GeneratorResult result = Generate("IMyInterface", """
		                                                  public interface IMyInterface
		                                                  {
		                                                      int Foo(int value);
		                                                      int Foo(string value);
		                                                      int Foo_2();
		                                                      int Foo_2_2();
		                                                  }
		                                                  """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyInterface.g.cs").WhoseValue
			.Contains("internal const int MemberId_Foo = 0;").And
			.Contains("internal const int MemberId_Foo_2 = 1;").And
			.Contains("internal const int MemberId_Foo_2_2 = 2;").And
			.Contains("internal const int MemberId_Foo_2_2_2 = 3;");
	}

	[Test]
	[Arguments("public interface IMyInterface { T Mock<T>(); }")]
	[Arguments("public interface IMyInterface { void Mock<T1, T2>(T1 first, T2 second); }")]
	[Arguments("public class MyBase { public int Mock => 0; } public class IMyInterface : MyBase { }")]
	[Arguments("public class MyBase { public int Mock; } public class IMyInterface : MyBase { }")]
	[Arguments("public class MyBase { public static void Mock() { } } public class IMyInterface : MyBase { }")]
	[Arguments("public class MyBase { public class Mock { } } public class IMyInterface : MyBase { }")]
	[Arguments("public interface IMyBase { event System.Action Mock; } public interface IMyInterface : IMyBase { }")]
	public async Task MockAccessor_WithMemberNamedMock_ShouldBeNamedMockolate_Mock(string types)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 IMyInterface sut = IMyInterface.CreateMock();
		                                                 _ = sut.Mockolate_Mock.Setup;
		                                             }
		                                         }

		                                         {{types}}
		                                         """);

		await That(result.Diagnostics).IsEmpty()
			.Because("an accessor named Mock would be hidden by the member of the mocked type");
	}

	[Test]
	[Arguments("public class MyClass { private int Mock() => 0; public virtual void Run() => Mock(); }")]
	[Arguments("public class MyBase { private int Mock => 0; public int Get() => Mock; } public class MyClass : MyBase { }")]
	[Arguments("public class MyBase { protected int Mock => 0; } public class MyClass : MyBase { }")]
	[Arguments("public class MyBase { protected class Mock { } } public class MyClass : MyBase { }")]
	[Arguments("public class MyClass { private protected void Mock() { } public virtual void Run() { } }")]
	public async Task MockAccessor_WithInaccessibleMemberNamedMock_ShouldStayMock(string types)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 MyClass sut = MyClass.CreateMock();
		                                                 _ = sut.Mock.Setup;
		                                             }
		                                         }

		                                         {{types}}
		                                         """);

		await That(result.Diagnostics).IsEmpty()
			.Because("a member that the test cannot access does not hide the accessor");
	}

	[Test]
	[Arguments("MemberCount")]
	[Arguments("CreateInteractions")]
	[Arguments("MockRegistry")]
	[Arguments("MockolateCreateRegistryFromBehavior")]
	[Arguments("MockolateConstructorArguments")]
	[Arguments("MemberId_Run")]
	[Arguments("PropertyAccess_Value_Get")]
	[Arguments("MockRegistryProvider")]
	[Arguments("Mock")]
	public async Task MockClass_WhenTheTypeIsNamedLikeAGeneratedMember_ShouldGetASuffix(string name)
	{
		GeneratorResult result = Generate(name, $$"""
		                                          public class {{name}}
		                                          {
		                                              public {{name}}(int value) { }
		                                              public virtual int Value { get; set; }
		                                              public virtual void Run() { }
		                                          }
		                                          """);

		await That(result.Diagnostics).IsEmpty()
			.Because("a class cannot have a member of its name (CS0542)");
		await That(result.Sources).ContainsKey($"Mock.{name}_1.g.cs");
	}

	[Test]
	[Arguments("public interface MockRegistryProvider { void Run(); }", "MockRegistryProvider")]
	[Arguments("public interface MockolateMemberCount { void Run(); }", "MockolateMemberCount")]
	[Arguments("public interface MemberId_Other { void Run(); }", "MemberId_Other")]
	[Arguments("public delegate void CreateInteractions();", "CreateInteractions")]
	[Arguments("public delegate void ToString();", "ToString")]
	public async Task MockClass_WhenItsMockDoesNotDeclareAMemberOfTheTypeName_ShouldKeepItsName(string types, string name)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                                 => _ = global::MyCode.{{name}}.CreateMock();
		                                         }

		                                         {{types}}
		                                         """);

		await That(result.Sources).ContainsKey($"Mock.{name}.g.cs")
			.Because("the names of the generated types only change when they would not compile");
	}

	[Test]
	public async Task MockClass_WhenTheSuffixedNameEqualsAMemberId_ShouldGetAnotherSuffix()
	{
		GeneratorResult result = Generate("MemberId_Run", """
		                                                  public interface MemberId_Run
		                                                  {
		                                                      void Run();
		                                                      void Run_1();
		                                                  }
		                                                  """);

		await That(result.Diagnostics).IsEmpty()
			.Because("a class cannot have a member of its name (CS0542)");
		await That(result.Sources).ContainsKey("Mock.MemberId_Run_2.g.cs");
	}

	[Test]
	public async Task MockAccessor_WhenTheTypeIsNamedMock_ShouldBeNamedMockolate_Mock()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               global::MyCode.Mock sut = global::MyCode.Mock.CreateMock();
		                                               _ = sut.Mockolate_Mock.Setup;
		                                           }
		                                       }

		                                       public interface Mock
		                                       {
		                                           void Run();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty()
			.Because("an extension member cannot have the name of the type it extends (CS9326)");
	}

	[Test]
	[Arguments("Invoke")]
	[Arguments("Object")]
	public async Task MockClass_WhenADelegateIsNamedLikeAMemberOfItsMock_ShouldGetASuffix(string name)
	{
		GeneratorResult result = Generate(name, $"public delegate int {name}(int value);");

		await That(result.Diagnostics).IsEmpty()
			.Because("a class cannot have a member of its name (CS0542)");
		await That(result.Sources).ContainsKey($"Mock.{name}_1.g.cs");
	}

	[Test]
	[Arguments("public class Node { public Node? Parent { get; set; } } public class Parent : Node { public virtual void Run() { } }")]
	[Arguments("public class Node { public int Parent; } public class Parent : Node { public virtual void Run() { } }")]
	public async Task MockClass_WhenTheInheritedMemberWithItsNameIsNotOverridable_ShouldKeepItsName(string types)
	{
		GeneratorResult result = Generate("Parent", types);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Parent.g.cs").WhoseValue
			.Contains("internal class Parent :");
	}

	[Test]
	[Arguments("public interface IHasChild { void Child(); } public interface Child : IHasChild { }", "Child")]
	[Arguments("public interface IHasChild { int Child { get; } } public interface Child : IHasChild { }", "Child")]
	[Arguments("public interface IHasChild { T Child<T>(); } public interface Child : IHasChild { }", "Child")]
	[Arguments("public class Node { public virtual Node? Parent { get; set; } } public class Parent : Node { }", "Parent")]
	[Arguments("public class Node { public virtual void Parent() { } } public class Parent : Node { }", "Parent")]
	public async Task MockClass_WhenTheTypeInheritsAMemberWithItsName_ShouldGetASuffix(string types, string name)
	{
		GeneratorResult result = Generate(name, types);

		await That(result.Diagnostics).IsEmpty()
			.Because("a class cannot have a member of its name (CS0542)");
		await That(result.Sources).ContainsKey($"Mock.{name}_1.g.cs").WhoseValue
			.Contains($"internal class {name}_1 :");
	}

	[Test]
	public async Task MockClass_WithCombination_WhenTheCombinedNameIsTaken_ShouldGetASuffix()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                               => _ = MyClass.CreateMock().Implementing<IMyInterface>();
		                                       }

		                                       public class MyClass
		                                       {
		                                           public virtual int MyClass__IMyInterface => 0;
		                                       }

		                                       public interface IMyInterface
		                                       {
		                                           void Run();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyClass__IMyInterface_1.g.cs");
	}

	[Test]
	[Arguments("public class MyClass { public virtual void Run() { } }", "int MemberCount { get; } int MockRegistry { get; } int Foo(int value); int Foo(string value); int Foo_2(); ref int Get(int key); ref int Get(string key);")]
	[Arguments("public interface MyClass { static abstract int MockRegistryProvider { get; } static abstract ref int Get(); int MemberCount { get; } }", "void Run();")]
	[Arguments("public class MyClass { public MyClass(int MockRegistryProvider, int MockolateCreateRegistryFromBehavior) { } public virtual void Run() { } }", "static virtual int Get() => 0;")]
	public async Task MockClass_WithCombination_WhenMembersAreNamedLikeGeneratedMembers_ShouldCompile(
		string mockedType, string interfaceMembers)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                                 => _ = MyClass.CreateMock().Implementing<IMyInterface>();
		                                         }

		                                         {{mockedType}}

		                                         public interface IMyInterface
		                                         {
		                                             {{interfaceMembers}}
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.MyClass__IMyInterface.g.cs");
	}

	[Test]
	public async Task MockRegistry_WithMemberNamedField_ShouldCompile()
	{
		GeneratorResult result = Generate("MyClass", """
		                                             public class MyClass
		                                             {
		                                                 protected object? field;
		                                                 public MyClass(int value) { }
		                                                 public virtual object? Run() => field;
		                                             }
		                                             """);

		await That(result.Diagnostics).IsEmpty()
			.Because("the field keyword in the mock class would be ambiguous (CS9258)");
	}

	[Test]
	[Arguments("public virtual int Protected => 0;", "SetupProtected")]
	[Arguments("public int Protected;", "SetupProtected")]
	[Arguments("public int Protected => 0;", "Protected")]
	[Arguments("public virtual int Protected => 0; public virtual int SetupProtected => 0;", "Protected_1")]
	public async Task ProtectedSetup_WithMemberNamedProtected_ShouldDifferFromTheSetupMembers(string member, string expectedName)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         using Mockolate;

		                                         namespace MyCode;

		                                         public class Program
		                                         {
		                                             public static void Main(string[] args)
		                                             {
		                                                 _ = MyClass.CreateMock(setup => setup.{{expectedName}}.Run().Returns(1));
		                                                 _ = MyClass.CreateMock().Implementing<IMyInterface>();
		                                             }
		                                         }

		                                         public class MyClass
		                                         {
		                                             {{member}}
		                                             protected virtual int Run() => 0;
		                                         }

		                                         public interface IMyInterface
		                                         {
		                                             void Run();
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty()
			.Because("the mock must implement the property under the name that the setup interface declares");
	}

	[Test]
	public async Task RefReturnStorage_WithOverloads_ShouldGetOneFieldPerOverload()
	{
		GeneratorResult result = Generate("IMyInterface", """
		                                                  public interface IMyInterface
		                                                  {
		                                                      ref int Get(int key);
		                                                      ref int Get(string key);
		                                                      ref readonly int Get();
		                                                  }
		                                                  """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyInterface.g.cs").WhoseValue
			.Contains("private int _refReturnStorage_global__MyCode_IMyInterface_Get;").And
			.Contains("private int _refReturnStorage_global__MyCode_IMyInterface_Get_2;").And
			.Contains("private int _refReturnStorage_global__MyCode_IMyInterface_Get_3;");
	}

	[Test]
	public async Task RefReturnStorage_WithStaticMethod_ShouldBeStatic()
	{
		GeneratorResult result = Generate("IMyInterface", """
		                                                  public interface IMyInterface
		                                                  {
		                                                      static abstract ref int Get();
		                                                      static abstract ref readonly int Get(int key);
		                                                  }
		                                                  """);

		await That(result.Diagnostics).IsEmpty()
			.Because("a static method cannot access the storage through this (CS0026)");
		await That(result.Sources).ContainsKey("Mock.IMyInterface.g.cs").WhoseValue
			.Contains("[global::System.ThreadStatic]").And
			.Contains("private static int _refReturnStorage_global__MyCode_IMyInterface_Get;").And
			.Contains("return ref global::Mockolate.Mock.IMyInterface._refReturnStorage_global__MyCode_IMyInterface_Get;");
	}

	[Test]
	public async Task RefReturnStorage_WithStaticMethodAndRefStructParameter_ShouldBeStatic()
	{
		GeneratorResult result = Generator.Run([
			"""
			#nullable enable
			using Mockolate;

			namespace MyCode;

			public class Program
			{
			    public static void Main(string[] args)
			        => _ = IMyInterface.CreateMock();
			}

			public readonly ref struct Packet;

			public interface IMyInterface
			{
			    static abstract ref int Get(Packet packet);
			}
			""",
		], DocumentationMode.Parse, ["NET9_0_OR_GREATER",]);

		await That(result.Diagnostics).IsEmpty()
			.Because("a static method cannot access the storage through this (CS0026)");
		await That(result.Sources).ContainsKey("Mock.IMyInterface.g.cs").WhoseValue
			.DoesNotContain("this._refReturnStorage");
	}

	private static GeneratorResult Generate(string mockedType, string types)
		=> Generator.Run($$"""
		                   #nullable enable
		                   using Mockolate;

		                   namespace MyCode;

		                   public class Program
		                   {
		                       public static void Main(string[] args)
		                           => _ = {{mockedType}}.CreateMock();
		                   }

		                   {{types}}
		                   """);
}

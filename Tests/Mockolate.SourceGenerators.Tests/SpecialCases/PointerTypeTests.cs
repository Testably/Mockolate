using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class PointerTypeTests
{
	[Test]
	[Arguments("int* Get();")]
	[Arguments("void* Get();")]
	[Arguments("delegate*<int, void> Get();")]
	[Arguments("ref int* Get();")]
	[Arguments("int*[] Get();")]
	[Arguments("List<int*[]> Get();")]
	[Arguments("Func<int*[]> Get();")]
	[Arguments("void Set(int* value);")]
	[Arguments("void Set(delegate*<int, void> value);")]
	[Arguments("void Set(out int* value);")]
	[Arguments("void Set(ref int* value);")]
	[Arguments("void Set(int*[] value);")]
	[Arguments("void Set<T>(T value) where T : IEnumerable<int*[]>;")]
	[Arguments("int* Value { get; set; }")]
	[Arguments("int* this[int index] { get; set; }")]
	[Arguments("int this[int* index] { get; }")]
	[Arguments("event PointerHandler Changed;")]
	[Arguments("event Action<int*[]> Changed;")]
	public async Task WithInterface_WhenARequiredMemberUsesAPointerType_ShouldNotGenerateAMock(string member)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("IFoo", $$"""
		                                                              public unsafe interface IFoo
		                                                              {
		                                                                  {{member}}
		                                                                  int GetCount();
		                                                              }
		                                                              """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.IFoo.g.cs");
	}

	[Test]
	[Arguments("int* MyMember() => null;")]
	[Arguments("void MyMember(int* value) { }")]
	[Arguments("int* MyMember => null;")]
	[Arguments("int this[int* index] => 0;")]
	public async Task WithInterface_WhenAMemberWithADefaultImplementationUsesAPointerType_ShouldKeepTheDefaultImplementation(
		string member)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("IFoo", $$"""
		                                                              public unsafe interface IFoo
		                                                              {
		                                                                  {{member}}
		                                                                  int GetCount();
		                                                              }
		                                                              """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("*").And
			.DoesNotContain("MyMember").And
			.DoesNotContain("this[");
	}

	[Test]
	[Arguments("public virtual int* MyMember() => null;")]
	[Arguments("public virtual delegate*<int, void> MyMember() => null;")]
	[Arguments("public virtual List<int*[]> MyMember() => new();")]
	[Arguments("public virtual void MyMember(int* value) { }")]
	[Arguments("protected virtual void MyMember(out int* value) { value = null; }")]
	[Arguments("public virtual int* MyMember { get; set; }")]
	[Arguments("public virtual int this[int* index] => 0;")]
	[Arguments("public virtual event PointerHandler? MyMember { add { } remove { } }")]
	public async Task WithClass_WhenAVirtualMemberUsesAPointerType_ShouldNotOverrideIt(string member)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", $$"""
		                                                             public unsafe class Foo
		                                                             {
		                                                                 {{member}}
		                                                                 public virtual int GetCount() => 1;
		                                                             }
		                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("*").And
			.DoesNotContain("MyMember").And
			.DoesNotContain("this[");
	}

	[Test]
	[Arguments("public abstract int* Get();")]
	[Arguments("protected abstract void Set(int* value);")]
	[Arguments("public abstract int* Value { get; }")]
	[Arguments("public abstract int this[int* index] { get; }")]
	[Arguments("public abstract event PointerHandler Changed;")]
	public async Task WithClass_WhenAnAbstractMemberUsesAPointerType_ShouldNotGenerateAMock(string member)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", $$"""
		                                                             public abstract unsafe class Foo
		                                                             {
		                                                                 {{member}}
		                                                                 public virtual int GetCount() => 1;
		                                                             }
		                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.Foo.g.cs");
	}

	[Test]
	public async Task WithClass_WhenTheAbstractMemberIsAlreadyOverridden_ShouldGenerateAMockWithoutIt()
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", """
		                                                           public abstract unsafe class FooBase
		                                                           {
		                                                               public abstract int* Get();
		                                                               public abstract int GetCount();
		                                                           }

		                                                           public abstract unsafe class Foo : FooBase
		                                                           {
		                                                               public override int* Get() => null;
		                                                           }
		                                                           """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("Get()");
	}

	[Test]
	[Arguments("public virtual int* MyMember() => null;")]
	[Arguments("int* IBar.MyMember() => null;")]
	public async Task WithClass_WhenItImplementsAnInterfaceMemberThatUsesAPointerType_ShouldGenerateAMockWithoutIt(
		string implementation)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", $$"""
		                                                             public unsafe interface IBar
		                                                             {
		                                                                 int* MyMember();
		                                                                 int GetCount();
		                                                             }

		                                                             public unsafe class Foo : IBar
		                                                             {
		                                                                 {{implementation}}
		                                                                 public virtual int GetCount() => 1;
		                                                             }
		                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("*").And
			.DoesNotContain("MyMember");
	}

	[Test]
	public async Task WithClass_WhenAConstructorUsesAPointerType_ShouldOnlyOfferTheOtherConstructors()
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", """
		                                                           public unsafe class Foo
		                                                           {
		                                                               public Foo(int* pointer) { }
		                                                               public Foo(int*[] pointers, int count) { }
		                                                               public Foo(string name) { }
		                                                               public virtual int GetCount() => 1;
		                                                           }
		                                                           """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("string name").And
			.DoesNotContain("pointer");
	}

	[Test]
	public async Task WithClass_WhenEveryConstructorUsesAPointerType_ShouldNotGenerateAMock()
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", """
		                                                           public unsafe class Foo
		                                                           {
		                                                               public Foo(int* pointer) { }
		                                                               protected Foo(delegate*<void> callback) { }
		                                                               public virtual int GetCount() => 1;
		                                                           }
		                                                           """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.Foo.g.cs");
	}

	[Test]
	[Arguments("public unsafe delegate int* Foo();")]
	[Arguments("public unsafe delegate void Foo(int* value);")]
	[Arguments("public unsafe delegate void Foo(delegate*<int, void> value);")]
	[Arguments("public unsafe delegate List<int*[]> Foo();")]
	public async Task WithDelegate_ShouldNotGenerateAMock(string @delegate)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", @delegate));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.Foo.g.cs");
	}

	[Test]
	public async Task WithMembersOfADelegateTypeThatUsesAPointerType_ShouldMockThem()
	{
		GeneratorResult result = Generator.RunUnsafe(Source("IFoo", """
		                                                            public interface IFoo
		                                                            {
		                                                                PointerHandler Get();
		                                                                void Set(PointerHandler handler);
		                                                                PointerHandler Handler { get; set; }
		                                                            }
		                                                            """));

		await That(result.Diagnostics).IsEmpty()
			.Because("naming the delegate type does not name the pointer type of its signature");
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<global::MyCode.PointerHandler> Get()");
	}

	[Test]
	public async Task WithAdditionalInterface_WhenARequiredMemberUsesAPointerType_ShouldNotGenerateAMock()
	{
		GeneratorResult result = Generator.RunUnsafe("""
		                                             #nullable enable
		                                             using Mockolate;

		                                             namespace MyCode;

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args)
		                                                 {
		                                                     _ = IFoo.CreateMock().Implementing<IBar>();
		                                                 }
		                                             }

		                                             public interface IFoo
		                                             {
		                                                 int GetCount();
		                                             }

		                                             public unsafe interface IBar
		                                             {
		                                                 int* Get();
		                                             }
		                                             """);

		await That(result.Diagnostics).All().Satisfy(diagnostic => !diagnostic.Contains(".g.cs"))
			.Because("without a mock that implements the interface, only the call to Implementing fails");
		await That(result.Sources.Keys).None().Satisfy(key => key.Contains("IBar"));
	}

	[Test]
	public async Task WithTypesOfAReferencedAssembly_WhenTheCompilationDoesNotAllowUnsafeCode_ShouldCompile()
	{
		MetadataReference external = ExternalAssembly.Compile("""
		                                                      using System.Collections.Generic;

		                                                      namespace Ext;

		                                                      public unsafe delegate void PointerHandler(int* value);

		                                                      public unsafe interface IFoo
		                                                      {
		                                                          int* Get() => null;
		                                                          int GetCount();
		                                                      }

		                                                      public abstract unsafe class Foo
		                                                      {
		                                                          protected Foo(int* pointer) { }
		                                                          protected Foo() { }
		                                                          public virtual int* Get() => null;
		                                                          public virtual void Set(delegate*<int, void> value) { }
		                                                          public virtual List<int*[]> Values { get; set; } = new();
		                                                          public virtual int this[int* index] => 0;
		                                                          public virtual event PointerHandler? Changed { add { } remove { } }
		                                                          public abstract int GetCount();
		                                                      }

		                                                      public unsafe interface IPointerOnly
		                                                      {
		                                                          int* Get();
		                                                      }
		                                                      """, allowUnsafe: true);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args)
		                                                         {
		                                                             _ = Ext.IFoo.CreateMock();
		                                                             _ = Ext.Foo.CreateMock();
		                                                             _ = Ext.IPointerOnly.CreateMock();
		                                                         }
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources)
			.ContainsKey("Mock.IFoo.g.cs").And
			.ContainsKey("Mock.Foo.g.cs").And
			.DoesNotContainKey("Mock.IPointerOnly.g.cs");
	}

	[Test]
	[Arguments("IB", "")]
	[Arguments("IC", "public interface IC : IA, IB { }")]
	public async Task WithInterface_WhenAnInheritedInterfaceImplementsTheMembersThatUseAPointerType_ShouldGenerateAMockWithoutThem(
		string mockedType, string declaration)
	{
		GeneratorResult result = Generator.RunUnsafe(Source(mockedType, $$"""
		                                                                  public unsafe interface IA
		                                                                  {
		                                                                      int* MyMember();
		                                                                      int* MyProperty { get; set; }
		                                                                      int* this[int index] { get; }
		                                                                      event PointerHandler MyEvent;
		                                                                      int GetCount();
		                                                                  }

		                                                                  public unsafe interface IB : IA
		                                                                  {
		                                                                      int* IA.MyMember() => null;
		                                                                      int* IA.MyProperty { get => null; set { } }
		                                                                      int* IA.this[int index] => null;
		                                                                      event PointerHandler IA.MyEvent { add { } remove { } }
		                                                                  }

		                                                                  {{declaration}}
		                                                                  """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey($"Mock.{mockedType}.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("*").And
			.DoesNotContain("MyMember").And
			.DoesNotContain("MyProperty").And
			.DoesNotContain("MyEvent").And
			.DoesNotContain("this[");
	}

	[Test]
	[Arguments("abstract int* IA.MyMember();")]
	[Arguments("abstract int* IA.MyProperty { get; }")]
	[Arguments("abstract event PointerHandler IA.MyEvent;")]
	public async Task WithInterface_WhenAnInheritedInterfaceDeclaresAMemberThatUsesAPointerTypeAbstractAgain_ShouldNotGenerateAMock(
		string member)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("IC", $$"""
		                                                            public unsafe interface IA
		                                                            {
		                                                                int* MyMember() => null;
		                                                                int* MyProperty => null;
		                                                                event PointerHandler MyEvent { add { } remove { } }
		                                                                int GetCount();
		                                                            }

		                                                            public unsafe interface IB : IA
		                                                            {
		                                                                {{member}}
		                                                            }

		                                                            public interface IC : IB { }
		                                                            """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.IC.g.cs");
	}

	[Test]
	[Arguments("int* MyMember();", "int* IA.MyMember() => null;")]
	[Arguments("int* MyMember() => null;", "int* IA.MyMember() => null;")]
	[Arguments("int* MyProperty { get; }", "int* IA.MyProperty => null;")]
	[Arguments("event PointerHandler MyEvent;", "event PointerHandler IA.MyEvent { add { } remove { } }")]
	public async Task WithInterface_WhenTwoInheritedInterfacesImplementAMemberThatUsesAPointerType_ShouldNotGenerateAMock(
		string member, string implementation)
	{
		GeneratorResult result = Generator.RunUnsafe(Source("ID", $$"""
		                                                            public unsafe interface IA
		                                                            {
		                                                                {{member}}
		                                                                int GetCount();
		                                                            }

		                                                            public unsafe interface IB : IA
		                                                            {
		                                                                {{implementation}}
		                                                            }

		                                                            public unsafe interface IC : IA
		                                                            {
		                                                                {{implementation}}
		                                                            }

		                                                            public interface ID : IB, IC { }
		                                                            """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.ID.g.cs");
	}

	[Test]
	public async Task WithAdditionalInterface_WhenOnlyTheCombinationRequiresAMemberThatUsesAPointerType_ShouldNotGenerateAMock()
	{
		GeneratorResult result = Generator.RunUnsafe("""
		                                             using Mockolate;

		                                             namespace MyCode;

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args)
		                                                 {
		                                                     _ = IB.CreateMock().Implementing<IC>();
		                                                 }
		                                             }

		                                             public unsafe interface IA
		                                             {
		                                                 int* MyMember() => null;
		                                                 int GetCount();
		                                             }

		                                             public unsafe interface IB : IA
		                                             {
		                                                 int* IA.MyMember() => null;
		                                             }

		                                             public unsafe interface IC : IA
		                                             {
		                                                 int* IA.MyMember() => null;
		                                             }
		                                             """);

		await That(result.Diagnostics).All().Satisfy(diagnostic => !diagnostic.Contains(".g.cs"))
			.Because("without a mock that implements the combination, only the call to Implementing fails");
		await That(result.Sources.Keys).None().Satisfy(key => key.Contains("IC"));
	}

	[Test]
	public async Task WithClass_WhenOnlyOneAccessorOfAnAbstractPropertyThatUsesAPointerTypeIsOverridden_ShouldNotGenerateAMock()
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", """
		                                                           public abstract unsafe class FooBase
		                                                           {
		                                                               public abstract int* Value { get; set; }
		                                                           }

		                                                           public abstract unsafe class Foo : FooBase
		                                                           {
		                                                               public override int* Value { get => null; }
		                                                           }
		                                                           """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.Foo.g.cs");
	}

	[Test]
	[Arguments("IFoo<int*[]>.CreateMock()", "public interface IFoo<T> { int GetCount(); }")]
	[Arguments("Foo<List<int*[]>>.CreateMock()", "public class Foo<T> { public virtual int GetCount() => 1; }")]
	[Arguments("Foo<int*[]>.CreateMock()", "public delegate int Foo<T>();")]
	[Arguments("Outer<int*[]>.IFoo.CreateMock()",
		"public class Outer<T> { public interface IFoo { int GetCount(); } }")]
	[Arguments("IFoo.CreateMock()",
		"public interface IBase<T> { int GetCount(); } public unsafe interface IFoo : IBase<int*[]> { }")]
	[Arguments("IBar.CreateMock().Implementing<IFoo<int*[]>>()",
		"public interface IBar { int GetCount(); } public interface IFoo<T> { int GetOther(); }")]
	public async Task WhenAMockedTypeHasAPointerTypeAsTypeArgument_ShouldNotGenerateAMock(string mock,
		string declarations)
	{
		GeneratorResult result = Generator.RunUnsafe($$"""
		                                               #nullable enable
		                                               using System.Collections.Generic;
		                                               using Mockolate;

		                                               namespace MyCode;

		                                               public unsafe class Program
		                                               {
		                                                   public static void Main(string[] args)
		                                                   {
		                                                       _ = {{mock}};
		                                                   }
		                                               }

		                                               {{declarations}}
		                                               """);

		await That(result.Diagnostics).All().Satisfy(diagnostic => !diagnostic.Contains(".g.cs"))
			.Because("the mock would have to name the pointer type, which needs an unsafe context");
		await That(result.Sources.Keys).None().Satisfy(key => key.Contains("Foo"));
	}

	[Test]
	public async Task WithClass_WhenTheBaseClassHasAPointerTypeAsTypeArgument_ShouldGenerateAMockWithoutTheMembersThatUseIt()
	{
		GeneratorResult result = Generator.RunUnsafe(Source("Foo", """
		                                                           public class FooBase<T>
		                                                           {
		                                                               public virtual T MyMember() => default!;
		                                                               public virtual int GetCount() => 1;
		                                                           }

		                                                           public unsafe class Foo : FooBase<int*[]>
		                                                           {
		                                                           }
		                                                           """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.Foo.g.cs").WhoseValue
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> GetCount()").And
			.DoesNotContain("MyMember");
	}

	private static string Source(string mockedType, string declarations)
		=> $$"""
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

		     public unsafe delegate void PointerHandler(int* value);

		     {{declarations}}
		     """;
}

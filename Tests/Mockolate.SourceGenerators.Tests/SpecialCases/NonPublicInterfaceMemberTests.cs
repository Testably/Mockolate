using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class NonPublicInterfaceMemberTests
{
	[Test]
	[Arguments("protected int MyMember();", "int global::MyCode.IFoo.MyMember()")]
	[Arguments("protected internal int MyMember();", "int global::MyCode.IFoo.MyMember()")]
	[Arguments("private protected int MyMember();", "int global::MyCode.IFoo.MyMember()")]
	[Arguments("internal int MyMember();", "int global::MyCode.IFoo.MyMember()")]
	[Arguments("protected void MyMember(int value);", "void global::MyCode.IFoo.MyMember(int value)")]
	[Arguments("protected int MyMember { get; set; }", "int global::MyCode.IFoo.MyMember")]
	[Arguments("int MyMember { get; protected set; }", "int global::MyCode.IFoo.MyMember")]
	[Arguments("int MyMember { get; internal set; }", "int global::MyCode.IFoo.MyMember")]
	[Arguments("protected int this[int index] { get; set; }", "int global::MyCode.IFoo.this[int index]")]
	[Arguments("protected event System.EventHandler MyMember;", "event global::System.EventHandler global::MyCode.IFoo.MyMember")]
	[Arguments("protected static abstract int MyMember();", "static int global::MyCode.IFoo.MyMember()")]
	[Arguments("protected static abstract int MyMember { get; set; }", "static int global::MyCode.IFoo.MyMember")]
	public async Task WhenAbstractMemberIsNotPublic_ShouldImplementItExplicitly(string member,
		string expectedDeclaration)
	{
		GeneratorResult result = Generator.Run(CreateMockOf("IFoo", $$"""
		                                                             public interface IFoo
		                                                             {
		                                                                 {{member}}
		                                                                 int GetCount();
		                                                             }
		                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains(expectedDeclaration);
	}

	[Test]
	public async Task WhenAbstractMemberIsProtected_ShouldBeSetUpThroughSetupProtected()
	{
		GeneratorResult result = Generator.Run(CreateMockOf("IFoo", """
		                                                            public interface IFoo
		                                                            {
		                                                                protected int MyMember(int value);
		                                                                internal int Count { get; }
		                                                            }
		                                                            """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("IMockProtectedSetupForIFoo SetupProtected").And
			.Contains("IMockProtectedVerifyForIFoo VerifyProtected");
	}

	[Test]
	[Arguments("protected int MyMember() => 1;")]
	[Arguments("protected internal int MyMember() => 1;")]
	[Arguments("private protected int MyMember() => 1;")]
	[Arguments("internal int MyMember() => 1;")]
	[Arguments("private int MyMember() => 1;")]
	[Arguments("protected int MyMember { get => 1; set { } }")]
	[Arguments("protected event System.EventHandler MyMember { add { } remove { } }")]
	[Arguments("protected static virtual int MyMember() => 1;")]
	public async Task WhenMemberWithDefaultImplementationIsNotPublic_ShouldKeepTheDefaultImplementation(string member)
	{
		GeneratorResult result = Generator.Run(CreateMockOf("IFoo", $$"""
		                                                             public interface IFoo
		                                                             {
		                                                                 {{member}}
		                                                                 int GetCount();
		                                                             }
		                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("int GetCount()").And
			.DoesNotContain("MyMember").And
			.DoesNotContain("IMockProtectedSetupForIFoo");
	}

	[Test]
	public async Task WhenBaseInterfaceWithProtectedMembersIsHidden_ShouldImplementItsProtectedSurface()
	{
		GeneratorResult result = Generator.Run("""
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args)
		                                           {
		                                               IFoo sut = IFoo.CreateMock();
		                                               sut.Mock.As<IBase>().SetupProtected.MyMember().Returns(1);
		                                               sut.Mock.As<IBase>().SetupProtectedGeneric.MyGeneric();
		                                               sut.Mock.As<IBase>().RaiseProtected.MyEvent(null, System.EventArgs.Empty);
		                                               _ = sut.Mock.As<IBase>().VerifyProtected.MyMember();
		                                           }
		                                       }

		                                       public interface IBase
		                                       {
		                                           protected int MyMember();
		                                           protected T MyGeneric<T>();
		                                           protected event System.EventHandler MyEvent;
		                                           int GetCount();
		                                       }

		                                       public interface IFoo : IBase
		                                       {
		                                           new int GetCount();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("IMockProtectedSetupForIBase IMockForIBase.SetupProtected");
	}

	[Test]
	public async Task WhenAdditionalInterfaceHasAProtectedAbstractMember_ShouldImplementItExplicitly()
	{
		GeneratorResult result = Generator.Run("""
		                                       using Mockolate;

		                                       namespace MyCode;

		                                       public class Program
		                                       {
		                                           public static void Main(string[] args) => _ = IFoo.CreateMock().Implementing<IBar>();
		                                       }

		                                       public interface IFoo
		                                       {
		                                           int GetCount();
		                                       }

		                                       public interface IBar
		                                       {
		                                           protected int MyMember();
		                                           int Total { get; protected set; }
		                                           sealed int InvokeMyMember() => MyMember();
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo__IBar.g.cs").WhoseValue
			.Contains("int global::MyCode.IBar.MyMember()").And
			.DoesNotContain("InvokeMyMember");
	}

	[Test]
	[Arguments("protected int MyMember();")]
	[Arguments("protected internal int MyMember();")]
	[Arguments("int Value { get; protected set; }")]
	[Arguments("protected event System.EventHandler MyMember;")]
	[Arguments("protected int this[int index] { get; }")]
	public async Task WithReferencedAssembly_WhenAbstractMemberIsProtected_ShouldImplementItExplicitly(string member)
	{
		MetadataReference external = CompileExternalInterface(member, internalsVisibleTo: false);

		GeneratorResult result = Generator.RunWithReferences(CreateMockOfExternalInterface, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("global::Ext.IFoo.");
	}

	[Test]
	[Arguments("internal int MyMember();")]
	[Arguments("private protected int MyMember();")]
	[Arguments("int MyMember { get; internal set; }")]
	[Arguments("int MyMember { internal get; set; }")]
	[Arguments("internal event System.EventHandler MyMember;")]
	[Arguments("internal int this[int index] { get; }")]
	public async Task WithReferencedAssembly_WhenAbstractMemberIsNotAccessible_ShouldNotGenerateAMock(string member)
	{
		MetadataReference external = CompileExternalInterface(member, internalsVisibleTo: false);

		GeneratorResult result = Generator.RunWithReferences(CreateMockOfExternalInterface, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.IFoo.g.cs");
	}

	[Test]
	[Arguments("internal int MyMember();")]
	[Arguments("private protected int MyMember();")]
	public async Task WithReferencedAssemblyGrantingInternalsVisibleTo_ShouldImplementTheMemberExplicitly(string member)
	{
		MetadataReference external = CompileExternalInterface(member, internalsVisibleTo: true);

		GeneratorResult result = Generator.RunWithReferences(CreateMockOfExternalInterface, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.Contains("int global::Ext.IFoo.MyMember()");
	}

	[Test]
	[Arguments("internal int MyMember() => 1;")]
	[Arguments("private protected int MyMember() => 1;")]
	[Arguments("private int MyMember() => 1;")]
	public async Task WithReferencedAssembly_WhenMemberWithDefaultImplementationIsNotAccessible_ShouldKeepTheDefaultImplementation(
		string member)
	{
		MetadataReference external = CompileExternalInterface(member, internalsVisibleTo: false);

		GeneratorResult result = Generator.RunWithReferences(CreateMockOfExternalInterface, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
			.DoesNotContain("MyMember");
	}

	[Test]
	[Arguments("protected int MyMember();", true)]
	[Arguments("internal int MyMember();", false)]
	public async Task WithReferencedAssembly_WhenReturnedFromAMockedMember_ShouldOnlyAutoMockImplementableInterfaces(
		string member, bool expectAutoMock)
	{
		MetadataReference external = CompileExternalInterface(member, internalsVisibleTo: false);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args) => _ = IRoot.CreateMock();
		                                                     }

		                                                     public interface IRoot
		                                                     {
		                                                         Ext.IFoo GetFoo();
		                                                     }
		                                                     """, [external,], new Dictionary<string, string>());

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources.ContainsKey("Mock.IFoo.g.cs")).IsEqualTo(expectAutoMock);
	}

	private const string CreateMockOfExternalInterface = """
	                                                     using Mockolate;

	                                                     namespace MyCode;

	                                                     public class Program
	                                                     {
	                                                         public static void Main(string[] args) => _ = Ext.IFoo.CreateMock();
	                                                     }
	                                                     """;

	private static string CreateMockOf(string name, string types)
		=> $$"""
		     using Mockolate;

		     namespace MyCode;

		     public class Program
		     {
		         public static void Main(string[] args) => _ = {{name}}.CreateMock();
		     }

		     {{types}}
		     """;

	private static MetadataReference CompileExternalInterface(string member, bool internalsVisibleTo)
		=> ExternalAssembly.Compile($$"""
		                              {{(internalsVisibleTo ? "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"TestAssembly\")]" : "")}}
		                              namespace Ext;

		                              public interface IFoo
		                              {
		                                  {{member}}
		                                  int GetCount();
		                              }
		                              """);
}

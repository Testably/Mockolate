using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class ReabstractedInterfaceMemberTests
{
	[Test]
	[Arguments("int Get() => 1;", "abstract int IBase.Get();")]
	[Arguments("int Get(int value) => value;", "abstract int IBase.Get(int value);")]
	[Arguments("void Do() { }", "abstract void IBase.Do();")]
	[Arguments("int Value => 1;", "abstract int IBase.Value { get; }")]
	[Arguments("int Value { get => 1; set { } }", "abstract int IBase.Value { get; set; }")]
	[Arguments("int this[int index] => index;", "abstract int IBase.this[int index] { get; }")]
	[Arguments("event EventHandler Changed { add { } remove { } }", "abstract event EventHandler IBase.Changed;")]
	public async Task WithPublicMember_ShouldImplementIt(string baseMember, string reabstraction)
	{
		GeneratorResult result = Generator.Run(Source("IDerived.CreateMock()", $$"""
		                                                                         public interface IBase
		                                                                         {
		                                                                             {{baseMember}}
		                                                                         }

		                                                                         public interface IDerived : IBase
		                                                                         {
		                                                                             {{reabstraction}}
		                                                                         }
		                                                                         """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IDerived.g.cs");
	}

	[Test]
	public async Task WithPublicMember_ShouldOfferSetupAndVerify()
	{
		GeneratorResult result = Generator.Run(Source("IDerived.CreateMock()", """
		                                                                        public interface IBase
		                                                                        {
		                                                                            int Get() => 1;
		                                                                        }

		                                                                        public interface IDerived : IBase
		                                                                        {
		                                                                            abstract int IBase.Get();
		                                                                        }
		                                                                        """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IDerived.g.cs").WhoseValue
			.Contains("public int Get()").And
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> Get()").And
			.Contains("IgnoreParameters Get()");
	}

	[Test]
	[Arguments("protected int Get() => 1;", "abstract int IBase.Get();", "int global::MyCode.IBase.Get()")]
	[Arguments("internal int Get() => 1;", "abstract int IBase.Get();", "int global::MyCode.IBase.Get()")]
	[Arguments("private protected int Get() => 1;", "abstract int IBase.Get();", "int global::MyCode.IBase.Get()")]
	[Arguments("protected int Value => 1;", "abstract int IBase.Value { get; }", "int global::MyCode.IBase.Value")]
	[Arguments("protected int Value { get => 1; set { } }", "abstract int IBase.Value { get; set; }",
		"int global::MyCode.IBase.Value")]
	[Arguments("int Value { get => 1; protected set { } }", "abstract int IBase.Value { get; set; }",
		"int global::MyCode.IBase.Value")]
	[Arguments("protected int this[int index] => index;", "abstract int IBase.this[int index] { get; }",
		"int global::MyCode.IBase.this[int index]")]
	[Arguments("int this[int index] { get => index; internal set { } }",
		"abstract int IBase.this[int index] { get; set; }", "int global::MyCode.IBase.this[int index]")]
	[Arguments("protected event EventHandler Changed { add { } remove { } }",
		"abstract event EventHandler IBase.Changed;", "event global::System.EventHandler global::MyCode.IBase.Changed")]
	public async Task WithNonPublicMember_ShouldImplementItExplicitly(string baseMember, string reabstraction,
		string expectedDeclaration)
	{
		GeneratorResult result = Generator.Run(Source("IDerived.CreateMock()", $$"""
		                                                                         public interface IBase
		                                                                         {
		                                                                             {{baseMember}}
		                                                                         }

		                                                                         public interface IDerived : IBase
		                                                                         {
		                                                                             {{reabstraction}}
		                                                                         }
		                                                                         """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IDerived.g.cs").WhoseValue
			.Contains(expectedDeclaration);
	}

	[Test]
	[Arguments("IDerived.CreateMock()", "public interface IDerived : IBase<int>",
		"abstract int IBase<int>.Get(); abstract int IBase<int>.Value { get; } abstract int IBase<int>.GetProtected();",
		"Mock.IDerived.g.cs")]
	[Arguments("IDerived<string>.CreateMock()", "public interface IDerived<T> : IBase<T>",
		"abstract T IBase<T>.Get(); abstract T IBase<T>.Value { get; } abstract T IBase<T>.GetProtected();",
		"Mock.IDerived_string.g.cs")]
	public async Task WithGenericInterface_ShouldImplementIt(string mock, string derivedDeclaration,
		string reabstractions, string expectedFile)
	{
		GeneratorResult result = Generator.Run(Source(mock, $$"""
		                                                       public interface IBase<T>
		                                                       {
		                                                           T Get() => default!;
		                                                           T Value => default!;
		                                                           protected T GetProtected() => default!;
		                                                       }

		                                                       {{derivedDeclaration}}
		                                                       {
		                                                           {{reabstractions}}
		                                                       }
		                                                       """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey(expectedFile);
	}

	[Test]
	[Arguments("int Get() => 1;")]
	[Arguments("protected int Get() => 1;")]
	public async Task WithMockOfAMoreDerivedInterface_ShouldImplementIt(string baseMember)
	{
		GeneratorResult result = Generator.Run(Source("IMostDerived.CreateMock()", $$"""
		                                                                             public interface IBase
		                                                                             {
		                                                                                 {{baseMember}}
		                                                                             }

		                                                                             public interface IDerived : IBase
		                                                                             {
		                                                                                 abstract int IBase.Get();
		                                                                             }

		                                                                             public interface IMostDerived : IDerived { }
		                                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMostDerived.g.cs");
	}

	[Test]
	[Arguments("int Get() => 1;")]
	[Arguments("protected int Get() => 1;")]
	public async Task WhenAMoreDerivedInterfaceImplementsItAgain_ShouldKeepThatImplementation(string baseMember)
	{
		GeneratorResult result = Generator.Run(Source("IMostDerived.CreateMock()", $$"""
		                                                                             public interface IBase
		                                                                             {
		                                                                                 {{baseMember}}
		                                                                             }

		                                                                             public interface IDerived : IBase
		                                                                             {
		                                                                                 abstract int IBase.Get();
		                                                                             }

		                                                                             public interface IMostDerived : IDerived
		                                                                             {
		                                                                                 int IBase.Get() => 2;
		                                                                             }
		                                                                             """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMostDerived.g.cs").WhoseValue
			.DoesNotContain("int global::MyCode.IBase.Get()");
	}

	[Test]
	[Arguments("Foo.CreateMock().Implementing<IDerived>()")]
	[Arguments("IOther.CreateMock().Implementing<IDerived>()")]
	public async Task WithAdditionalInterface_ShouldImplementIt(string mock)
	{
		GeneratorResult result = Generator.Run(Source(mock, """
		                                                    public interface IBase
		                                                    {
		                                                        int Get() => 1;
		                                                        int Value => 1;
		                                                        event EventHandler Changed { add { } remove { } }
		                                                        protected int GetProtected() => 1;
		                                                    }

		                                                    public interface IDerived : IBase
		                                                    {
		                                                        abstract int IBase.Get();
		                                                        abstract int IBase.Value { get; }
		                                                        abstract event EventHandler IBase.Changed;
		                                                        abstract int IBase.GetProtected();
		                                                    }

		                                                    public interface IOther
		                                                    {
		                                                        int GetCount();
		                                                    }

		                                                    public class Foo
		                                                    {
		                                                        public virtual int GetCount() => 0;
		                                                    }
		                                                    """));

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	[Arguments("IBase.CreateMock().Implementing<IDerived>()", "Mock.IBase__IDerived.g.cs")]
	[Arguments("IOther.CreateMock().Implementing<IDerived>()", "Mock.IOther__IDerived.g.cs")]
	[Arguments("IDerived.CreateMock().Implementing<IMostDerived>()", "Mock.IDerived__IMostDerived.g.cs")]
	[Arguments("IDerived.CreateMock().Implementing<IOther>()", "Mock.IDerived__IOther.g.cs")]
	[Arguments("Foo.CreateMock().Implementing<IDerived>()", "Mock.Foo__IDerived.g.cs")]
	public async Task WithAdditionalInterface_WhenTheMemberIsNotPublic_ShouldImplementIt(
		string mock, string expectedFile)
	{
		GeneratorResult result = Generator.Run(Source(mock, NonPublicMemberDeclarations));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey(expectedFile);
	}

	[Test]
	[Arguments("public int Get() => 1;", false)]
	[Arguments("protected int Get() => 1;", false)]
	[Arguments("protected internal int Get() => 1;", false)]
	[Arguments("internal int Get() => 1;", true)]
	public async Task WithInterfacesOfAReferencedAssembly_WhenTheMemberIsAccessible_ShouldImplementIt(
		string baseMember, bool internalsVisibleToTestAssembly)
	{
		MetadataReference external = ExternalAssembly.Compile(ExternalSource(baseMember, internalsVisibleToTestAssembly));

		GeneratorResult result = Generator.RunWithReferences(ExternalMockSource, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IDerived.g.cs");
	}

	[Test]
	[Arguments("internal int Get() => 1;")]
	[Arguments("private protected int Get() => 1;")]
	public async Task WithInterfacesOfAReferencedAssembly_WhenTheMemberIsNotAccessible_ShouldNotGenerateAMock(
		string baseMember)
	{
		MetadataReference external = ExternalAssembly.Compile(ExternalSource(baseMember, false));

		GeneratorResult result = Generator.RunWithReferences(ExternalMockSource, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.IDerived.g.cs");
	}

	private const string NonPublicMemberDeclarations = """
	                                                   public interface IBase
	                                                   {
	                                                       protected int Get() => 1;
	                                                       int GetCount();
	                                                   }

	                                                   public interface IDerived : IBase
	                                                   {
	                                                       abstract int IBase.Get();
	                                                   }

	                                                   public interface IMostDerived : IDerived { }

	                                                   public interface IOther : IBase { }

	                                                   public class Foo : IBase
	                                                   {
	                                                       public virtual int GetCount() => 0;
	                                                   }
	                                                   """;

	private const string ExternalMockSource = """
	                                          using Mockolate;

	                                          namespace MyCode;

	                                          public class Program
	                                          {
	                                              public static void Main(string[] args)
	                                              {
	                                                  _ = External.IDerived.CreateMock();
	                                              }
	                                          }
	                                          """;

	private static string ExternalSource(string baseMember, bool internalsVisibleToTestAssembly)
		=> $$"""
		     {{(internalsVisibleToTestAssembly ? """[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestAssembly")]""" : "")}}
		     namespace External;

		     public interface IBase
		     {
		         {{baseMember}}
		         int GetCount();
		     }

		     public interface IDerived : IBase
		     {
		         abstract int IBase.Get();
		     }
		     """;

	private static string Source(string mock, string declarations)
		=> $$"""
		     #nullable enable
		     using System;
		     using Mockolate;

		     namespace MyCode;

		     public class Program
		     {
		         public static void Main(string[] args)
		         {
		             _ = {{mock}};
		         }
		     }

		     {{declarations}}
		     """;
}

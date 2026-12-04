using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class DiamondInterfaceMemberTests
{
	[Test]
	[Arguments("int Get();", "int IBase.Get() => 1;", "int IBase.Get() => 2;")]
	[Arguments("int Get() => 0;", "int IBase.Get() => 1;", "int IBase.Get() => 2;")]
	[Arguments("int Get() => 0;", "abstract int IBase.Get();", "int IBase.Get() => 2;")]
	[Arguments("int Value { get; }", "int IBase.Value => 1;", "int IBase.Value => 2;")]
	[Arguments("int this[int index] { get; }", "int IBase.this[int index] => 1;", "int IBase.this[int index] => 2;")]
	[Arguments("event EventHandler Changed;", "event EventHandler IBase.Changed { add { } remove { } }",
		"event EventHandler IBase.Changed { add { } remove { } }")]
	public async Task WithPublicMember_ShouldImplementIt(string baseMember, string memberOfA, string memberOfB)
	{
		GeneratorResult result = Generator.Run(Source("IC.CreateMock()", Diamond(baseMember, memberOfA, memberOfB)));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IC.g.cs");
	}

	[Test]
	[Arguments("protected int Get() => 0;", "int IBase.Get() => 1;", "int IBase.Get() => 2;",
		"int global::MyCode.IBase.Get()")]
	[Arguments("internal int Get();", "int IBase.Get() => 1;", "int IBase.Get() => 2;",
		"int global::MyCode.IBase.Get()")]
	[Arguments("protected int Value => 0;", "int IBase.Value => 1;", "int IBase.Value => 2;",
		"int global::MyCode.IBase.Value")]
	[Arguments("int Value { get => 0; internal set { } }", "int IBase.Value { get => 1; set { } }",
		"int IBase.Value { get => 2; set { } }", "int global::MyCode.IBase.Value")]
	[Arguments("protected int this[int index] => 0;", "int IBase.this[int index] => 1;",
		"int IBase.this[int index] => 2;", "int global::MyCode.IBase.this[int index]")]
	[Arguments("protected event EventHandler Changed { add { } remove { } }",
		"event EventHandler IBase.Changed { add { } remove { } }",
		"event EventHandler IBase.Changed { add { } remove { } }",
		"event global::System.EventHandler global::MyCode.IBase.Changed")]
	public async Task WithNonPublicMember_ShouldImplementItExplicitly(string baseMember, string memberOfA,
		string memberOfB, string expectedDeclaration)
	{
		GeneratorResult result = Generator.Run(Source("IC.CreateMock()", Diamond(baseMember, memberOfA, memberOfB)));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IC.g.cs").WhoseValue
			.Contains(expectedDeclaration);
	}

	[Test]
	public async Task WithPublicMember_ShouldOfferSetupAndVerify()
	{
		GeneratorResult result = Generator.Run(Source("IC.CreateMock()",
			Diamond("int Get();", "int IBase.Get() => 1;", "int IBase.Get() => 2;")));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IC.g.cs").WhoseValue
			.Contains("public int Get()").And
			.Contains("global::Mockolate.Setup.IReturnMethodSetup<int> Get()").And
			.Contains("IgnoreParameters Get()");
	}

	[Test]
	public async Task WhenTheMockedInterfaceImplementsTheMember_ShouldKeepThatImplementation()
	{
		GeneratorResult result = Generator.Run(Source("IC.CreateMock()", """
		                                                                  public interface IBase
		                                                                  {
		                                                                      protected int Get();
		                                                                  }

		                                                                  public interface IA : IBase
		                                                                  {
		                                                                      int IBase.Get() => 1;
		                                                                  }

		                                                                  public interface IB : IBase
		                                                                  {
		                                                                      int IBase.Get() => 2;
		                                                                  }

		                                                                  public interface IC : IA, IB
		                                                                  {
		                                                                      int IBase.Get() => 3;
		                                                                  }
		                                                                  """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IC.g.cs").WhoseValue
			.DoesNotContain("int global::MyCode.IBase.Get()");
	}

	[Test]
	public async Task WhenOneImplementationIsMoreSpecific_ShouldKeepIt()
	{
		GeneratorResult result = Generator.Run(Source("IC.CreateMock()", """
		                                                                  public interface IBase
		                                                                  {
		                                                                      protected int Get();
		                                                                  }

		                                                                  public interface IA : IBase
		                                                                  {
		                                                                      int IBase.Get() => 1;
		                                                                  }

		                                                                  public interface IB : IA
		                                                                  {
		                                                                      int IBase.Get() => 2;
		                                                                  }

		                                                                  public interface IC : IA, IB { }
		                                                                  """));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IC.g.cs").WhoseValue
			.DoesNotContain("int global::MyCode.IBase.Get()");
	}

	[Test]
	public async Task WithAdditionalInterface_WhenTheMemberIsPublic_ShouldImplementIt()
	{
		GeneratorResult result = Generator.Run(Source("IA.CreateMock().Implementing<IB>()",
			Diamond("int Get();", "int IBase.Get() => 1;", "int IBase.Get() => 2;")));

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	[Arguments("protected int Get();")]
	[Arguments("internal int Get() => 0;")]
	public async Task WithAdditionalInterface_WhenTheMemberIsNotPublic_ShouldNotGenerateAMock(string baseMember)
	{
		GeneratorResult result = Generator.Run(Source("IA.CreateMock().Implementing<IB>()",
			Diamond(baseMember, "int IBase.Get() => 1;", "int IBase.Get() => 2;")));

		await That(result.Diagnostics).All().Satisfy(diagnostic => !diagnostic.Contains(".g.cs"))
			.Because("without a mock that implements the combination, only the call to Implementing fails");
		await That(result.Sources.Keys).None().Satisfy(key => key.Contains("IB"));
	}

	[Test]
	[Arguments("protected int Get();", true)]
	[Arguments("internal int Get();", false)]
	public async Task WithInterfacesOfAReferencedAssembly_ShouldOnlyGenerateAMockWhenTheMemberIsAccessible(
		string baseMember, bool expectMock)
	{
		MetadataReference external = ExternalAssembly.Compile($$"""
		                                                        namespace External;

		                                                        public interface IBase
		                                                        {
		                                                            {{baseMember}}
		                                                            int GetCount();
		                                                        }

		                                                        public interface IA : IBase
		                                                        {
		                                                            int IBase.Get() => 1;
		                                                        }

		                                                        public interface IB : IBase
		                                                        {
		                                                            int IBase.Get() => 2;
		                                                        }

		                                                        public interface IC : IA, IB { }
		                                                        """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args)
		                                                         {
		                                                             _ = External.IC.CreateMock();
		                                                         }
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources.ContainsKey("Mock.IC.g.cs")).IsEqualTo(expectMock);
	}

	private static string Diamond(string baseMember, string memberOfA, string memberOfB)
		=> $$"""
		     public interface IBase
		     {
		         {{baseMember}}
		     }

		     public interface IA : IBase
		     {
		         {{memberOfA}}
		     }

		     public interface IB : IBase
		     {
		         {{memberOfB}}
		     }

		     public interface IC : IA, IB { }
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

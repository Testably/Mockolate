using System.Linq;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class CreateMockReceiverTests
{
	private const string Types = """
	                             namespace MyCode.Types;

	                             public interface IMyService { int Get(int value); }
	                             public interface IOther { void Do(); }
	                             public interface IGeneric<T> { T Get(); }
	                             """;

	[Test]
	[Arguments("MyCode.Types.IMyService.CreateMock()", "Mock.IMyService.g.cs")]
	[Arguments("global::MyCode.Types.IMyService.CreateMock()", "Mock.IMyService.g.cs")]
	[Arguments("Alias.CreateMock()", "Mock.IMyService.g.cs")]
	[Arguments("IGeneric<int>.CreateMock()", "Mock.IGeneric_int.g.cs")]
	[Arguments("IMyService.CreateMock(MockBehavior.Default)", "Mock.IMyService.g.cs")]
	[Arguments("IMyService.CreateMock().Implementing<IOther>()", "Mock.IMyService__IOther.g.cs")]
	public async Task WithReceiverSpelling_ShouldGenerateMock(string call, string expectedFile)
	{
		GeneratorResult result = Run($$"""
		                              using Mockolate;
		                              using MyCode.Types;
		                              using Alias = MyCode.Types.IMyService;

		                              namespace MyCode;

		                              public class Program
		                              {
		                                  public static void Main(string[] args)
		                                  {
		                                      _ = {{call}};
		                                  }
		                              }
		                              """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey(expectedFile);
	}

	[Test]
	[Arguments("System.Func<object> factory = () => IMyService.CreateMock();", "Mock.IMyService.g.cs")]
	[Arguments("System.Func<int, object> factory = x => IMyService.CreateMock().Implementing<IOther>();", "Mock.IMyService__IOther.g.cs")]
	[Arguments("var query = from x in new[] { 1, } select IMyService.CreateMock().Implementing<IOther>();", "Mock.IMyService__IOther.g.cs")]
	[Arguments("object Local() => IMyService.CreateMock().Implementing<IOther>();", "Mock.IMyService__IOther.g.cs")]
	public async Task InsideNestedScope_ShouldGenerateMock(string statement, string expectedFile)
	{
		GeneratorResult result = Run($$"""
		                              using System.Linq;
		                              using Mockolate;
		                              using MyCode.Types;

		                              namespace MyCode;

		                              public class Program
		                              {
		                                  public static void Main(string[] args)
		                                  {
		                                      {{statement}}
		                                  }
		                              }
		                              """);

		await That(result.Sources).ContainsKey(expectedFile)
			.Because("the receiver and the interfaces are looked up before the lambda or query");
	}

	[Test]
	public async Task InFieldInitializer_ShouldGenerateMock()
	{
		GeneratorResult result = Run("""
		                             using Mockolate;
		                             using MyCode.Types;

		                             namespace MyCode;

		                             public class Program
		                             {
		                                 private static readonly IMyService Service = IMyService.CreateMock();

		                                 public static void Main(string[] args) { }
		                             }
		                             """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
	}

	[Test]
	public async Task InTopLevelStatements_ShouldGenerateMock()
	{
		GeneratorResult result = Run("""
		                             using Mockolate;
		                             using MyCode.Types;

		                             _ = IMyService.CreateMock();
		                             """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs");
	}

	[Test]
	public async Task WhenLocalOfTheSameTypeHasTheTypeName_ShouldGenerateMock()
	{
		GeneratorResult result = Run("""
		                             using Mockolate;
		                             using MyCode.Types;

		                             namespace MyCode;

		                             public class Program
		                             {
		                                 public static void Main(string[] args)
		                                 {
		                                     IMyService IMyService = IMyService.CreateMock();
		                                     _ = IMyService.Get(1);
		                                 }
		                             }
		                             """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IMyService.g.cs")
			.Because("in the \"Color Color\" case the static extension binds to the type");
	}

	[Test]
	[Arguments("string IMyService = \"\"; _ = IMyService.CreateMock();")]
	[Arguments("System.Func<string, object> factory = IMyService => IMyService.CreateMock();")]
	[Arguments("System.Func<object> factory = () => { string IMyService = \"\"; return IMyService.CreateMock(); };")]
	public async Task WhenOtherValueShadowsTheTypeName_ShouldNotGenerateMock(string statement)
	{
		GeneratorResult result = Run($$"""
		                              using Mockolate;
		                              using MyCode.Types;

		                              namespace MyCode;

		                              public class Program
		                              {
		                                  public static void Main(string[] args)
		                                  {
		                                      {{statement}}
		                                  }
		                              }
		                              """);

		await That(result.Sources).DoesNotContainKey("Mock.IMyService.g.cs")
			.Because("the receiver is a string value, not the type");
	}

	[Test]
	public async Task WhenTypeDeclaresCreateMock_ShouldNotGenerateMock()
	{
		GeneratorResult result = Run("""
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
		                                 public static MyService CreateMock() => new();
		                             }
		                             """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.MyService.g.cs")
			.Because("the call binds to the static method of the type");
	}

	[Test]
	public async Task WithoutUsingMockolate_ShouldNotGenerateMock()
	{
		GeneratorResult result = Run("""
		                             using MyCode.Types;

		                             namespace MyCode;

		                             public class Program
		                             {
		                                 public static void Main(string[] args)
		                                 {
		                                     _ = IMyService.CreateMock();
		                                 }
		                             }
		                             """);

		await That(result.Sources.Keys.Where(key => key.StartsWith("Mock.I", StringComparison.Ordinal))).IsEmpty()
			.Because("CreateMock of Mockolate is not in scope");
	}

	private static GeneratorResult Run(string source)
		=> Generator.Run([source, Types,], DocumentationMode.Parse, []);
}

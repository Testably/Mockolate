using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Tests.TestHelpers;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class ConstructorDependencyTests
{
	[Test]
	public async Task ClassWithDependencies_ShouldGenerateTheMocksOfTheDependencies()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       #pragma warning disable CS9113
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public class Svc(IDep dep, System.Collections.Generic.IEnumerable<int> values, string? name, string text);

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IDep.g.cs");
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));").And
			.Contains("global::System.Collections.Generic.IEnumerable<int> d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => mockolateBehavior.DefaultValue.Generate(default(global::System.Collections.Generic.IEnumerable<int>)!));").And
			.Contains("string? d3 = default;").And
			.Contains("string d4 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => mockolateBehavior.DefaultValue.Generate(default(string)!));");
	}

	[Test]
	public async Task ClassWithAdaptedFrameworkDependencies_ShouldMockThem()
	{
		GeneratorResult result = Generator.Run("""
		                                       #pragma warning disable CS9113
		                                       using Microsoft.Extensions.Caching.Memory;
		                                       using Microsoft.Extensions.Logging;
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public class Svc(IMemoryCache cache, ILoggerFactory loggerFactory);

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """, typeof(Microsoft.Extensions.Caching.Memory.IMemoryCache),
			typeof(Microsoft.Extensions.Primitives.IChangeToken), typeof(Microsoft.Extensions.Logging.ILoggerFactory));

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Caching.g.cs");
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("global::Microsoft.Extensions.Caching.Memory.IMemoryCache d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::Microsoft.Extensions.Caching.Memory.IMemoryCache.CreateMock(mockolateBehavior));").And
			.Contains("global::Microsoft.Extensions.Logging.ILoggerFactory d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::Microsoft.Extensions.Logging.ILoggerFactory.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task ClassWithBuiltInIncludedNamespaceDependency_ShouldMockIt()
	{
		MetadataReference external = ExternalAssembly.Compile("""
		                                                      namespace System.IO.Abstractions;

		                                                      public interface IFileSystem
		                                                      {
		                                                          bool Exists(string path);
		                                                      }
		                                                      """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     #pragma warning disable CS9113
		                                                     using Mockolate;

		                                                     namespace MyCode
		                                                     {
		                                                         public class Svc(System.IO.Abstractions.IFileSystem fileSystem);

		                                                         public class Program
		                                                         {
		                                                             public static void Main(string[] args)
		                                                             {
		                                                                 _ = Svc.CreateMock();
		                                                             }
		                                                         }
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("Mock.IFileSystem.g.cs");
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("global::System.IO.Abstractions.IFileSystem d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::System.IO.Abstractions.IFileSystem.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task ClassWithParameterlessConstructor_ShouldNotFillTheOtherConstructor()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public class Svc
		                                           {
		                                               public Svc() { }
		                                               public Svc(IDep dep) { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.IDep.g.cs");
		await That(result.Sources["Mock.Svc.g.cs"]).DoesNotContain("IDep.CreateMock(");
	}

	[Test]
	public async Task DefaultValuesOfTheFilledConstructor_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       #pragma warning disable CS9113
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public enum Kind { None, Some, }
		                                           public interface IDep { int Get(); }
		                                           public class Svc(IDep dep, byte small = 1, float nan = float.NaN, decimal factor = 1.5m,
		                                               Kind kind = Kind.Some, string fallback = null!, int? optional = null, params int[] values);

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task ConstructorWithRefParameter_ShouldNotBeFilled()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public class Svc
		                                           {
		                                               public Svc(IDep dep, ref int count, out int result) { result = count; }
		                                               public Svc(IDep dep) { }
		                                           }

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("return new global::Mockolate.Mock.Svc(mockRegistry, d1);");
	}

	[Test]
	[Arguments("IGen<string>", "IGen<string?>")]
	[Arguments("IGen<(int a, int b)>", "IGen<(int x, int y)>")]
	public async Task DependencySpelledDifferentlyThanACreateMockCall_ShouldCompile(string dependency,
		string created)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #nullable enable
		                                         #pragma warning disable CS9113
		                                         using Mockolate;

		                                         namespace MyCode
		                                         {
		                                             public interface IGen<T> { T Get(); }
		                                             public class Svc({{dependency}} dep);

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args)
		                                                 {
		                                                     _ = {{created}}.CreateMock();
		                                                     _ = Svc.CreateMock();
		                                                 }
		                                             }
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
	}

	[Test]
	public async Task DependencyNamedLikeAKeyword_ShouldNotBeMocked()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       #pragma warning disable CS9113
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface @event { int Get(); }
		                                           public class Svc(@event dep);

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock();
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).DoesNotContainKey("Mock.event.g.cs");
	}

	[Test]
	public async Task SealedClassWithClashingParameterNames_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #nullable enable
		                                       #pragma warning disable CS9113
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public sealed class Svc(IDep constructorArguments, IDep mockBehavior, int argument0, int value, string @class,
		                                               (int a, int b) tuple, string? nullable = null, string forgiving = null!);

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = Svc.CreateMock(out ConstructorArguments arguments);
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources).ContainsKey("SealedClasses.g.cs");
	}

	[Test]
	[Arguments("internal", true)]
	[Arguments("public", false)]
	public async Task SealedClassWithBaseClassMemberNamedCreateMockInAReference_ShouldDependOnItsAccessibility(
		string accessibility, bool isGenerated)
	{
		MetadataReference reference = ExternalAssembly.Compile(
			$$"""
			  namespace External
			  {
			      public class Base
			      {
			          {{accessibility}} static int CreateMock() => 0;
			      }
			  }
			  """, "External");

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     #pragma warning disable CS9113
		                                                     using Mockolate;

		                                                     namespace MyCode
		                                                     {
		                                                         public interface IDep { int Get(); }
		                                                         public sealed class Svc(IDep dep) : External.Base;

		                                                         public class Program
		                                                         {
		                                                             public static void Main(string[] args)
		                                                             {
		                                                                 _ = IDep.CreateMock();
		                                                                 _ = Svc.CreateMock(out ConstructorArguments arguments);
		                                                             }
		                                                         }
		                                                     }
		                                                     """, [reference,]);

		bool hasCreation = result.Sources.TryGetValue("SealedClasses.g.cs", out string? sealedClasses) &&
		                   sealedClasses.Contains("extension(global::MyCode.Svc)");
		await That(hasCreation).IsEqualTo(isGenerated)
			.Because("an internal member of another assembly without InternalsVisibleTo does not hide the extension");
		if (isGenerated)
		{
			await That(result.Diagnostics).IsEmpty();
		}
	}

	[Test]
	public async Task SealedClassesWithTheSameParameters_ShouldCompile()
	{
		GeneratorResult result = Generator.Run("""
		                                       #pragma warning disable CS9113
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public sealed class First(IDep dep);
		                                           public sealed class Second(IDep dep);

		                                           public class Program
		                                           {
		                                               public static void Main(string[] args)
		                                               {
		                                                   _ = First.CreateMock(out ConstructorArguments first);
		                                                   _ = Second.CreateMock(out ConstructorArguments second);
		                                               }
		                                           }
		                                       }
		                                       """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["SealedClasses.g.cs"])
			.Contains("class MockolateSealedCreation0").And
			.Contains("class MockolateSealedCreation1");
	}

	[Test]
	[Arguments("public static int CreateMock() => 0;", false)]
	[Arguments("public System.Func<int>? CreateMock;", false)]
	[Arguments("public event System.Action? CreateMock;", false)]
	[Arguments("public static System.Func<int>? CreateMock;", false)]
	[Arguments("public System.Func<int>? CreateMock { get; set; }", false)]
	[Arguments("public dynamic? CreateMock;", false)]
	[Arguments("public static int CreateMock;", true)]
	[Arguments("public int CreateMock() => 0;", true)]
	[Arguments("private static int CreateMock() => 0;", true)]
	public async Task SealedClassWithBaseClassMemberNamedCreateMock_ShouldOnlyBeSkippedWhenTheMemberHidesTheExtension(
		string member, bool isGenerated)
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #pragma warning disable CS0067, CS0169, CS0649, CS9113
		                                         using Mockolate;

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public class Base { {{member}} }
		                                             public class Middle : Base;
		                                             public sealed class Svc(IDep dep) : Middle;

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args)
		                                                 {
		                                                     _ = IDep.CreateMock();
		                                                     _ = Svc.CreateMock(out ConstructorArguments arguments);
		                                                 }
		                                             }
		                                         }
		                                         """);

		bool hasCreation = result.Sources.TryGetValue("SealedClasses.g.cs", out string? sealedClasses) &&
		                   sealedClasses.Contains("extension(global::MyCode.Svc)");
		await That(hasCreation).IsEqualTo(isGenerated);
		if (isGenerated)
		{
			await That(result.Diagnostics).IsEmpty();
		}
	}
}

using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Tests.TestHelpers;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

/// <summary>
///     Class mocks and <c>CreateMock(out ...)</c> select constructors by the same rule: those that the compilation that
///     creates the mock can call, and the one marked with <c>[ActivatorUtilitiesConstructor]</c> before the one with the
///     most parameters.
/// </summary>
public sealed class ConstructorSelectionTests
{
	/// <summary>
	///     Declares the attribute in the test source, so that it is matched by name, without a reference to the package.
	/// </summary>
	private const string ActivatorUtilitiesConstructorAttribute = """
	                                                              namespace Microsoft.Extensions.DependencyInjection
	                                                              {
	                                                                  [System.AttributeUsage(System.AttributeTargets.Constructor)]
	                                                                  public sealed class ActivatorUtilitiesConstructorAttribute : System.Attribute { }
	                                                              }
	                                                              """;

	[Test]
	public async Task ClassMock_WithInternalConstructorInTheSameAssembly_ShouldFillIt()
	{
		GeneratorResult result = Generator.Run("""
		                                       #pragma warning disable CS9113
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public class Svc
		                                           {
		                                               internal Svc(IDep dep) { }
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
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task ClassMock_WithInternalConstructorWithoutArguments_ShouldPreferItLikeNew()
	{
		GeneratorResult result = Generator.Run("""
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public class Svc
		                                           {
		                                               internal Svc() { }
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
		await That(result.Sources["Mock.Svc.g.cs"]).DoesNotContain("IDep.CreateMock(");
	}

	[Test]
	public async Task ClassMock_WithPrivateConstructor_ShouldIgnoreIt()
	{
		GeneratorResult result = Generator.Run("""
		                                       using Mockolate;

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public interface IOther { int Get(); }
		                                           public class Svc
		                                           {
		                                               private Svc(IDep dep, IOther other) { }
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
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));").And
			.DoesNotContain("IOther");
	}

	[Test]
	[Arguments("internal", true)]
	[Arguments("internal", false)]
	[Arguments("private protected", true)]
	[Arguments("private protected", false)]
	public async Task ClassMock_WithNonPublicConstructorInAReference_ShouldFollowInternalsVisibleTo(
		string accessibility, bool grantsInternalsVisibleTo)
	{
		string internalsVisibleTo = grantsInternalsVisibleTo
			? """[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestAssembly")]"""
			: "";
		MetadataReference external = ExternalAssembly.Compile($$"""
		                                                       {{internalsVisibleTo}}
		                                                       namespace Ext;

		                                                       public interface IDep { int Get(); }
		                                                       public interface IOther { int Get(); }
		                                                       public class Svc
		                                                       {
		                                                           {{accessibility}} Svc(IDep dep, IOther other) { }
		                                                           protected Svc(IDep dep) { }
		                                                       }
		                                                       """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args) => _ = Ext.Svc.CreateMock();
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		if (grantsInternalsVisibleTo)
		{
			await That(result.Sources["Mock.Svc.g.cs"])
				.Contains("global::Ext.IOther d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::Ext.IOther.CreateMock(mockolateBehavior));");
		}
		else
		{
			await That(result.Sources["Mock.Svc.g.cs"])
				.Contains("global::Ext.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::Ext.IDep.CreateMock(mockolateBehavior));").And
				.DoesNotContain("IOther");
		}
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task ClassMock_WithOnlyInternalConstructorInAReference_ShouldOnlyBeEmittedWithInternalsVisibleTo(
		bool grantsInternalsVisibleTo)
	{
		string internalsVisibleTo = grantsInternalsVisibleTo
			? """[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestAssembly")]"""
			: "";
		MetadataReference external = ExternalAssembly.Compile($$"""
		                                                       {{internalsVisibleTo}}
		                                                       namespace Ext;

		                                                       public class Svc
		                                                       {
		                                                           internal Svc() { }
		                                                           public virtual int Get() => 0;
		                                                       }
		                                                       """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args) => _ = Ext.Svc.CreateMock();
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		if (grantsInternalsVisibleTo)
		{
			await That(result.Sources).ContainsKey("Mock.Svc.g.cs");
		}
		else
		{
			await That(result.Sources).DoesNotContainKey("Mock.Svc.g.cs");
		}
	}

	[Test]
	public async Task ClassMock_WithActivatorUtilitiesConstructor_ShouldFillIt()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IDep dep) { }
		                                                 public Svc(IDep dep, IOther other) { }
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
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));").And
			.DoesNotContain("IOther.CreateMock(");
	}

	[Test]
	public async Task ClassMock_WithActivatorUtilitiesConstructor_ShouldBreakATie()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 public Svc(IDep dep) { }
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IOther other) { }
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
			.Contains("global::MyCode.IOther d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IOther.CreateMock(mockolateBehavior));").And
			.DoesNotContain("IDep.CreateMock(");
	}

	[Test]
	public async Task ClassMock_WithActivatorUtilitiesConstructorAndConstructorWithoutArguments_ShouldFillTheMarkedOne()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public class Svc
		                                             {
		                                                 public Svc() { }
		                                                 [ActivatorUtilitiesConstructor]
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
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task ClassMock_WithParameterlessActivatorUtilitiesConstructor_ShouldCallIt()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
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
		await That(result.Sources["Mock.Svc.g.cs"]).DoesNotContain("IDep.CreateMock(");
	}

	[Test]
	public async Task ClassMock_WithActivatorUtilitiesConstructorOnlyOneOfThemFillable_ShouldFillIt()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(ref int value) { }
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IDep dep) { }
		                                                 public Svc(IDep dep, IOther other) { }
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
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));").And
			.DoesNotContain("IOther.CreateMock(");
	}

	[Test]
	public async Task ClassMock_WithNonPublicActivatorUtilitiesConstructor_ShouldIgnoreTheAttribute()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #pragma warning disable CS9113
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 internal Svc(IDep dep) { }
		                                                 public Svc(IDep dep, IOther other) { }
		                                             }

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args) => _ = Svc.CreateMock();
		                                             }
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("global::MyCode.IOther d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IOther.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task AbstractClassMock_WithProtectedActivatorUtilitiesConstructor_ShouldFillIt()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #pragma warning disable CS9113
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public abstract class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 protected Svc(IDep dep) { }
		                                                 protected Svc(IDep dep, IOther other) { }
		                                             }

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args) => _ = Svc.CreateMock();
		                                             }
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("global::MyCode.IDep d1 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IDep.CreateMock(mockolateBehavior));").And
			.DoesNotContain("IOther.CreateMock(");
	}

	[Test]
	public async Task ClassMock_WithObsoleteActivatorUtilitiesConstructorWithoutArguments_ShouldIgnoreTheAttribute()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #pragma warning disable CS9113
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 public Svc() { }
		                                                 [System.Obsolete("old")]
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(int value = 1) { }
		                                             }

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args) => _ = Svc.CreateMock();
		                                             }
		                                         }
		                                         """);

		// The explicit-argument path of the mock still calls the obsolete constructor, and warns there (CS0618).
		await That(result.Sources["Mock.Svc.g.cs"])
			.Contains("return new global::Mockolate.Mock.Svc(mockRegistry);").And
			.DoesNotContain("int c2p1 = 1;");
	}

	[Test]
	public async Task SealedClass_WithNonPublicActivatorUtilitiesConstructor_ShouldIgnoreTheAttribute()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #pragma warning disable CS9113
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public sealed class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 internal Svc(IDep dep) { }
		                                                 public Svc(IDep dep, IOther other) { }
		                                             }

		                                             public class Program
		                                             {
		                                                 public static void Main(string[] args) => _ = Svc.CreateMock(out ConstructorArguments arguments);
		                                             }
		                                         }
		                                         """);

		await That(result.Diagnostics).IsEmpty();
		await That(result.Sources["SealedClasses.g.cs"])
			.Contains("return new global::MyCode.Svc(argument0, argument1);");
	}

	[Test]
	public async Task ClassMock_WithSeveralActivatorUtilitiesConstructors_ShouldIgnoreTheAttribute()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IDep dep) { }
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IDep dep, IOther other) { }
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
			.Contains("global::MyCode.IOther d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IOther.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task ClassMock_WithActivatorUtilitiesConstructorThatCannotBeFilled_ShouldIgnoreTheAttribute()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public class Svc
		                                             {
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(ref int value) { }
		                                                 public Svc(IDep dep, IOther other) { }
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
			.Contains("global::MyCode.IOther d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IOther.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task ClassMock_WithAttributeOfTheSameNameInAnotherNamespace_ShouldIgnoreIt()
	{
		GeneratorResult result = Generator.Run("""
		                                       using Mockolate;

		                                       namespace Other
		                                       {
		                                           public sealed class ActivatorUtilitiesConstructorAttribute : System.Attribute { }
		                                       }

		                                       namespace MyCode
		                                       {
		                                           public interface IDep { int Get(); }
		                                           public interface IOther { int Get(); }
		                                           public class Svc
		                                           {
		                                               [Other.ActivatorUtilitiesConstructor]
		                                               public Svc(IDep dep) { }
		                                               public Svc(IDep dep, IOther other) { }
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
			.Contains("global::MyCode.IOther d2 = global::Mockolate.Internals.ConstructorDefaultValue.Get(mockRegistry.Behavior, static mockolateBehavior => global::MyCode.IOther.CreateMock(mockolateBehavior));");
	}

	[Test]
	public async Task SealedClass_WithActivatorUtilitiesConstructor_ShouldCallIt()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         #pragma warning disable CS9113
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public sealed class Svc
		                                             {
		                                                 public Svc() { }
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IDep dep) { }
		                                                 public Svc(IDep dep, IOther other) { }
		                                             }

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
		await That(result.Sources["SealedClasses.g.cs"])
			.Contains("return new global::MyCode.Svc(argument0);").And
			.DoesNotContain("IOther");
	}

	[Test]
	public async Task SealedClass_WithActivatorUtilitiesConstructor_ShouldBreakATie()
	{
		GeneratorResult result = Generator.Run($$"""
		                                         using Microsoft.Extensions.DependencyInjection;
		                                         using Mockolate;

		                                         {{ActivatorUtilitiesConstructorAttribute}}

		                                         namespace MyCode
		                                         {
		                                             public interface IDep { int Get(); }
		                                             public interface IOther { int Get(); }
		                                             public sealed class Svc
		                                             {
		                                                 public Svc(IDep dep) { }
		                                                 [ActivatorUtilitiesConstructor]
		                                                 public Svc(IOther other) { }
		                                             }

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
		await That(result.Sources["SealedClasses.g.cs"])
			.Contains("global::MyCode.IOther argument0 = other ?? global::Mockolate.Internals.ConstructorDefaultValue.Get(mockBehavior, static mockolateBehavior => global::MyCode.IOther.CreateMock(mockolateBehavior));").And
			.DoesNotContain("IDep");
	}

	[Test]
	[Arguments("internal", true, true)]
	[Arguments("internal", false, false)]
	[Arguments("protected internal", true, true)]
	[Arguments("protected internal", false, false)]
	[Arguments("private protected", true, false)]
	[Arguments("private", true, false)]
	public async Task SealedClass_WithNonPublicConstructorInAReference_ShouldFollowInternalsVisibleTo(
		string accessibility, bool grantsInternalsVisibleTo, bool isCalled)
	{
		string internalsVisibleTo = grantsInternalsVisibleTo
			? """[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestAssembly")]"""
			: "";
		string modifier = accessibility.Contains("protected") ? "" : "sealed ";
		MetadataReference external = ExternalAssembly.Compile($$"""
		                                                       {{internalsVisibleTo}}
		                                                       namespace Ext;

		                                                       public interface IDep { int Get(); }
		                                                       public interface IOther { int Get(); }
		                                                       public {{modifier}}record Svc
		                                                       {
		                                                           {{accessibility}} Svc(IDep dep, IOther other) { }
		                                                           public Svc(IDep dep) { }
		                                                       }
		                                                       """);

		GeneratorResult result = Generator.RunWithReferences("""
		                                                     using Mockolate;

		                                                     namespace MyCode;

		                                                     public class Program
		                                                     {
		                                                         public static void Main(string[] args) => _ = Ext.Svc.CreateMock(out ConstructorArguments arguments);
		                                                     }
		                                                     """, [external,]);

		await That(result.Diagnostics).IsEmpty();
		if (isCalled)
		{
			await That(result.Sources["SealedClasses.g.cs"])
				.Contains("return new global::Ext.Svc(argument0, argument1);");
		}
		else
		{
			await That(result.Sources["SealedClasses.g.cs"])
				.Contains("return new global::Ext.Svc(argument0);");
		}
	}
}

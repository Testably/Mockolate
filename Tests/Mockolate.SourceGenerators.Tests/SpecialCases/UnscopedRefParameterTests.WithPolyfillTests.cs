using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

public sealed partial class UnscopedRefParameterTests
{
	public sealed class WithPolyfillTests
	{
		private const string Polyfill = """
		                                namespace System.Diagnostics.CodeAnalysis
		                                {
		                                    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
		                                    internal sealed class UnscopedRefAttribute : Attribute
		                                    {
		                                    }
		                                }

		                                """;

		private const string RefReturns = """
		                                  namespace MyCode
		                                  {
		                                      using System.Diagnostics.CodeAnalysis;

		                                      public interface IFoo
		                                      {
		                                          ref int GetRef([UnscopedRef] ref int value);
		                                          ref int GetOut([UnscopedRef] out int value);
		                                      }
		                                  }

		                                  """;

		private const string Program = """
		                               namespace MyCode
		                               {
		                                   using Mockolate;

		                                   public class Program
		                                   {
		                                       public static void Main(string[] args)
		                                       {
		                                           _ = IFoo.CreateMock();
		                                       }
		                                   }
		                               }
		                               """;

		[Test]
		public async Task WhenTheMockedAssemblyDeclaresAnInternalPolyfill_ShouldRepeatTheAttributeOfTheFramework()
		{
			MetadataReference library = ExternalAssembly.Compile(Polyfill + """
			                                                                namespace MyCode
			                                                                {
			                                                                    using System;
			                                                                    using System.Diagnostics.CodeAnalysis;

			                                                                    public interface IFoo
			                                                                    {
			                                                                        Span<int> GetSpan([UnscopedRef] ref int value);
			                                                                        ref int GetRef([UnscopedRef] ref int value);
			                                                                    }

			                                                                    public abstract class MyBase
			                                                                    {
			                                                                        public virtual Span<int> GetSpan([UnscopedRef] ref int value) => new(ref value);
			                                                                    }
			                                                                }
			                                                                """, "PolyfillLibrary");

			GeneratorResult result = Generator.RunWithReferences("""
			                                                     namespace MyCode
			                                                     {
			                                                         using Mockolate;

			                                                         public class Program
			                                                         {
			                                                             public static void Main(string[] args)
			                                                             {
			                                                                 _ = IFoo.CreateMock();
			                                                                 _ = MyBase.CreateMock();
			                                                             }
			                                                         }
			                                                     }
			                                                     """, [library,]);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
				.Contains($"GetSpan({Attribute}ref int value)").And
				.Contains($"GetRef({Attribute}ref int value)");
			await That(result.Sources).ContainsKey("Mock.MyBase.g.cs").WhoseValue
				.Contains($"GetSpan({Attribute}ref int value)");
		}

		[Test]
		public async Task WithoutTheAttributeInTheFramework_WhenTheConsumerDeclaresAnInternalPolyfill_ShouldRepeatTheAttribute()
		{
			GeneratorResult result = Generator.RunOnNetStandard(Polyfill + RefReturns + Program);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
				.Contains($"GetRef({Attribute}ref int value)").And
				.Contains($"GetOut({Attribute}out int value)");
		}

		[Test]
		public async Task WithoutTheAttributeInTheFramework_WhenAReferencedAssemblyDeclaresAnInternalPolyfill_ShouldLeaveOutTheAttribute()
		{
			MetadataReference library = ExternalAssembly.Compile(Polyfill + RefReturns, "PolyfillLibrary",
				onNetStandard: true);

			GeneratorResult result = Generator.RunOnNetStandard(Program, library);

			await That(result.Diagnostics).IsEmpty()
				.Because("the compiler accepts the implementation without the attribute it cannot name");
			await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
				.Contains("GetRef(ref int value)").And
				.DoesNotContain("UnscopedRef");
		}

		[Test]
		public async Task WithoutTheAttributeInTheFramework_WhenAReferencedAssemblyMakesItsPolyfillVisible_ShouldRepeatTheAttribute()
		{
			MetadataReference library = ExternalAssembly.Compile(
				"[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"TestAssembly\")]" + Polyfill + RefReturns,
				"PolyfillLibrary", onNetStandard: true);

			GeneratorResult result = Generator.RunOnNetStandard(Program, library);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
				.Contains($"GetRef({Attribute}ref int value)");
		}

		[Test]
		public async Task WhenAReferencedAssemblyMakesItsPolyfillVisibleNextToTheFramework_ShouldLeaveOutTheAttribute()
		{
			MetadataReference library = ExternalAssembly.Compile(
				"[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"TestAssembly\")]" + Polyfill + RefReturns,
				"PolyfillLibrary");

			GeneratorResult result = Generator.RunWithReferences(Program, [library,]);

			await That(result.Diagnostics).IsEmpty()
				.Because("the name of the attribute would be ambiguous (CS0433)");
			await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
				.DoesNotContain("UnscopedRef");
		}

		[Test]
		public async Task WithoutTheAttributeInTheFramework_WhenOnlyAnExternAliasReachesThePolyfill_ShouldLeaveOutTheAttribute()
		{
			MetadataReference polyfill = ExternalAssembly.Compile(Polyfill.Replace("internal sealed", "public sealed"),
				"PolyfillLibrary", onNetStandard: true);
			MetadataReference library = ExternalAssembly.Compile(RefReturns, "MockedLibrary", references: [polyfill,],
				onNetStandard: true);

			GeneratorResult result = Generator.RunOnNetStandard(Program, polyfill.WithAliases(["polyfill",]), library);

			await That(result.Diagnostics).IsEmpty()
				.Because("global:: does not reach a type that only an extern alias references");
			await That(result.Sources).ContainsKey("Mock.IFoo.g.cs").WhoseValue
				.DoesNotContain("UnscopedRef");
		}
	}
}

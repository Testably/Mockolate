using System.Threading.Tasks;
using Verifier = Mockolate.Analyzers.Tests.Verifiers.CSharpAnalyzerVerifier<Mockolate.Analyzers.NullForValueTypeAnalyzer>;

namespace Mockolate.Analyzers.Tests;

public sealed class NullForValueTypeAnalyzerTests
{
	private const string DefaultValueHint =
		"the default value of 'int', not a null argument; pass the value or a matcher instead";

	private const string Declarations = """
	                                    #nullable enable
	                                    using Mockolate;
	                                    using Mockolate.Parameters;
	                                    using Mockolate.Setup;

	                                    public interface IFoo
	                                    {
	                                        int Required(int count);
	                                        int Optional(int count = 5);
	                                        int Nullable(int? count);
	                                    }

	                                    namespace Mockolate
	                                    {
	                                        internal static partial class Mock
	                                        {
	                                            public interface IMockSetupForIFoo : IMockSetup<IFoo>
	                                            {
	                                                int Required(IParameter<int>? count);
	                                                int Optional(IParameter<int>? count = null);
	                                                int Nullable(IParameter<int?>? count);
	                                            }
	                                        }
	                                    }

	                                    public static class Other
	                                    {
	                                        public static int Required(IParameter<int>? count) => 0;
	                                    }

	                                    """;

	[Test]
	[Arguments("null")]
	[Arguments("(null)")]
	[Arguments("null!")]
	public async Task NullForNonOptionalValueType_ShouldBeFlagged(string literal) => await Verifier
		.VerifyAnalyzerAsync(
			Declarations + $$"""
			                 public class MyClass
			                 {
			                     public void MyTest(Mock.IMockSetupForIFoo setup)
			                     {
			                         setup.Required({|#0:{{literal}}|});
			                     }
			                 }
			                 """,
			Verifier.Diagnostic(NullForValueTypeAnalyzer.NullForValueTypeRule)
				.WithLocation(0)
				.WithArguments("null", "count", DefaultValueHint)
		);

	[Test]
	public async Task DefaultForOptionalValueType_ShouldBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			Declarations + """
			               public class MyClass
			               {
			                   public void MyTest(Mock.IMockSetupForIFoo setup)
			                   {
			                       setup.Optional({|#0:default|});
			                   }
			               }
			               """,
			Verifier.Diagnostic(NullForValueTypeAnalyzer.NullForValueTypeRule)
				.WithLocation(0)
				.WithArguments("default", "count",
					"its declared default value 5, as a left-out argument does, not the default value of 'int'; pass the value instead")
		);

	[Test]
	public async Task OtherArguments_ShouldNotBeFlagged() => await Verifier
		.VerifyAnalyzerAsync(
			Declarations + """
			               public class MyClass
			               {
			                   public void MyTest(Mock.IMockSetupForIFoo setup)
			                   {
			                       setup.Optional(null);
			                       setup.Optional();
			                       setup.Nullable(null);
			                       setup.Required(It.IsAny<int>());
			                       Other.Required(null);
			                   }
			               }
			               """
		);
}

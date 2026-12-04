using System;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp;
using Mockolate.Analyzers;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

/// <summary>
///     Runs the Mockolate0017 analyzer on the generated <c>Setup</c> and <c>Verify</c> members.
/// </summary>
public sealed class NullForValueTypeAnalyzerTests
{
	private const string Declarations = """
	                                    using Mockolate;
	                                    using Mockolate.Verify;

	                                    namespace MyCode;

	                                    public interface IService
	                                    {
	                                        int Required(int key, int count);
	                                        int Optional(int key, int count = 5);
	                                        int OptionalZero(int key, int count = 0);
	                                        int OptionalNullable(int key, int? count = 5);
	                                        int OptionalReference(int key, string? name = "x");
	                                        int Several(int key, int count = 5, string? name = "x");
	                                        int Generic<T>(T value, int count = 5);
	                                        int this[int key, int row = 5] { get; set; }
	                                        int this[string key, int row] { get; }
	                                        int Property { get; set; }
	                                    }

	                                    public delegate int Callback(int key, int count = 5);

	                                    """;

	[Test]
	[Arguments("sut.Mock.Setup.Required(It.IsAny<int>(), null).Returns(1);", "null", "count")]
	[Arguments("sut.Mock.Setup.Required(1, null).Returns(1);", "null", "count")]
	[Arguments("sut.Mock.Verify.Required(It.IsAny<int>(), null).Never();", "null", "count")]
	[Arguments("sut.Mock.Setup.Required(null, It.IsAny<int>()).Returns(1);", "null", "key")]
	[Arguments("sut.Mock.Setup.Required(It.IsAny<int>(), (null)).Returns(1);", "null", "count")]
	[Arguments("sut.Mock.Setup[\"a\", null].Returns(1);", "null", "row")]
	[Arguments("sut.Mock.Verify[\"a\", null].Got().Never();", "null", "row")]
	[Arguments("sut.Mock.Verify[It.IsAny<int>()].Set(null).Never();", "null", "value")]
	[Arguments("sut.Mock.Verify.Property.Set(null).Never();", "null", "value")]
	public async Task NullForNonOptionalValueType_ShouldBeFlagged(string statement, string literal, string parameter)
	{
		string[] diagnostics = await Run(Source(statement));

		await That(diagnostics).IsEqualTo([
			$"Mockolate0017: '{literal}' for the parameter '{parameter}' matches the default value of 'int', not a null argument; pass the value or a matcher instead",
		]);
	}

	[Test]
	[Arguments("sut.Mock.Setup.Optional(It.IsAny<int>(), default).Returns(1);", "count")]
	[Arguments("sut.Mock.Verify.Optional(It.IsAny<int>(), default).Never();", "count")]
	[Arguments("sut.Mock.Setup.Several(It.IsAny<int>(), default).Returns(1);", "count")]
	[Arguments("sut.Mock.Setup[It.IsAny<int>(), default].Returns(1);", "row")]
	[Arguments("sut.Mock.Setup.Generic<string>(It.IsAny<string>(), default).Returns(1);", "count")]
	public async Task DefaultForOptionalValueTypeWithOtherDeclaredDefault_ShouldBeFlagged(string statement,
		string parameter)
	{
		string[] diagnostics = await Run(Source(statement));

		await That(diagnostics).IsEqualTo([
			$"Mockolate0017: 'default' for the parameter '{parameter}' matches its declared default value 5, as a left-out argument does, not the default value of 'int'; pass the value instead",
		]);
	}

	[Test]
	[Arguments("sut.Mock.Setup.Optional(It.IsAny<int>(), null).Returns(1);")]
	[Arguments("sut.Mock.Setup.Optional(1, null).Returns(1);")]
	[Arguments("sut.Mock.Setup.Optional(1, default).Returns(1);")]
	[Arguments("sut.Mock.Setup.Optional(It.IsAny<int>(), 0).Returns(1);")]
	[Arguments("sut.Mock.Setup.OptionalZero(It.IsAny<int>(), default).Returns(1);")]
	[Arguments("sut.Mock.Setup.OptionalNullable(It.IsAny<int>(), null).Returns(1);")]
	[Arguments("sut.Mock.Setup.OptionalNullable(It.IsAny<int>(), default).Returns(1);")]
	[Arguments("sut.Mock.Setup.OptionalReference(It.IsAny<int>(), null).Returns(1);")]
	[Arguments("sut.Mock.Setup.Several(It.IsAny<int>(), null, null).Returns(1);")]
	[Arguments("sut.Mock.Setup[It.IsAny<int>(), null].Returns(1);")]
	[Arguments("sut.Mock.Setup.Required(It.IsAny<int>(), It.Is(0)).Returns(1);")]
	[Arguments("sut.Mock.Setup.Required(It.IsAny<int>(), default!).Returns(1);")]
	public async Task OtherArguments_ShouldNotBeFlagged(string statement)
	{
		string[] diagnostics = await Run(Source(statement));

		await That(diagnostics).IsEmpty();
	}

	[Test]
	public async Task Delegate_ShouldUseTheParametersOfInvoke()
	{
		string[] diagnostics = await Run(
			Declarations + """
			               public class Test
			               {
			                   public void Run()
			                   {
			                       Callback sut = Callback.CreateMock();
			                       sut.Mock.Setup(It.IsAny<int>(), null).Returns(1);
			                       sut.Mock.Setup(null, It.IsAny<int>()).Returns(1);
			                       sut.Mock.Setup(It.IsAny<int>(), default).Returns(1);
			                   }
			               }
			               """);

		await That(diagnostics).IsEqualTo([
			"Mockolate0017: 'null' for the parameter 'key' matches the default value of 'int', not a null argument; pass the value or a matcher instead",
			"Mockolate0017: 'default' for the parameter 'count' matches its declared default value 5, as a left-out argument does, not the default value of 'int'; pass the value instead",
		]);
	}

#if NET11_0_OR_GREATER
	[Test]
	[Arguments("sut.Mock.Setup.Required(1, null).Returns(1);", "null", "count")]
	[Arguments("sut.Mock.Setup.Optional(1, default).Returns(1);", "default", "count")]
	public async Task InUnionMode_ShouldBeFlagged(string statement, string literal, string parameter)
	{
		string[] diagnostics = await Run(Source(statement), LanguageVersion.CSharp15);

		await That(diagnostics).HasCount(1);
		await That(diagnostics[0]).StartsWith($"Mockolate0017: '{literal}' for the parameter '{parameter}' matches ");
	}

	[Test]
	public async Task InUnionMode_NullForOptional_ShouldNotBeFlagged()
	{
		string[] diagnostics = await Run(Source("sut.Mock.Setup.Optional(1, null).Returns(1);"), LanguageVersion.CSharp15);

		await That(diagnostics).IsEmpty();
	}
#endif

	private static async Task<string[]> Run(string source, LanguageVersion languageVersion = LanguageVersion.CSharp14)
		=> (await Generator.RunWithAnalyzer(source, new NullForValueTypeAnalyzer(), languageVersion))
			.Where(diagnostic => diagnostic.StartsWith("Mockolate0017", StringComparison.Ordinal))
			.ToArray();

	private static string Source(string statement)
		=> Declarations + $$"""
		                    public class Test
		                    {
		                        public void Run()
		                        {
		                            IService sut = IService.CreateMock();
		                            {{statement}}
		                        }
		                    }
		                    """;
}

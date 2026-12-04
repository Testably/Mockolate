using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mockolate.SourceGenerators.Tests.SpecialCases;

/// <summary>
///     An explicit <see langword="null" /> for an optional parameter means the same as leaving the argument out: its
///     declared default value. This does not depend on the number of optional parameters, on overloads, on whether the
///     consumer has <c>OverloadResolutionPriorityAttribute</c> or on union mode.
/// </summary>
public sealed class OptionalNullMeansOmittedTests
{
	private const string Declarations = """
	                                    public interface IOne { int M(int key, int count = 5); }
	                                    public interface IOneRef { int M(int key, string? name = "x"); }
	                                    public interface IOneRefNull { int M(int key, string? name = null); }
	                                    public interface IOneNullable { int M(int key, int? count = 5); }
	                                    public interface IOver { int M(int key, int count = 5); int M(string key); }
	                                    public interface ITwo { int M(int key, int count = 5, string? name = "x"); }
	                                    public interface ISix { int M(int a, int b, int c, int d, int e, int count = 5); }
	                                    public interface IIndexer { int this[int key, int row = 5] { get; } }
	                                    public interface IIndexerRef { int this[int key, string? row = "x"] { get; } }
	                                    public interface IGeneric { int M<T>(T value, int count = 5); }
	                                    public delegate int Callback(int key, int count = 5);
	                                    """;

	/// <summary>
	///     A second public declaration of the attribute makes it ambiguous, so the generator sees a consumer without it,
	///     as on .NET 8 or .NET Framework without a polyfill.
	/// </summary>
	private static readonly MetadataReference AmbiguousOverloadResolutionPriority = CSharpCompilation.Create(
			"AmbiguousOverloadResolutionPriority",
			[
				CSharpSyntaxTree.ParseText("""
				                           namespace System.Runtime.CompilerServices;

				                           public sealed class OverloadResolutionPriorityAttribute(int priority) : Attribute
				                           {
				                               public int Priority { get; } = priority;
				                           }
				                           """),
			],
			Generator.GetReferences([]),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
		.ToMetadataReference();

	private static readonly (string, string)[] IntProbes = [("0", "M(1, 0)"), ("5", "M(1)"), ("7", "M(1, 7)"),];

	private static readonly (string, string)[] NullableProbes =
		[("null", "M(1, null)"), ("0", "M(1, 0)"), ("5", "M(1)"), ("7", "M(1, 7)"),];

	private static readonly (string, string)[] RefProbes = [("null", "M(1, null)"), ("x", "M(1)"), ("y", "M(1, \"y\")"),];

	/// <summary>
	///     Each call with the probe labels it must match: the same as the call that leaves the argument out.
	/// </summary>
	private static readonly (OverloadMatrix.Member Member, string Call, string Expected)[] Cases =
	[
		(Method("IOne", IntProbes), "(It.IsAny<int>(), null)", "5"),
		(Method("IOne", IntProbes), "(1, null)", "5"),
		(Method("IOne", IntProbes), "(It.IsAny<int>())", "5"),
		(Method("IOne", IntProbes), "(1)", "5"),
		(Method("IOneNullable", NullableProbes), "(It.IsAny<int>(), null)", "5"),
		(Method("IOneNullable", NullableProbes), "(It.IsAny<int>(), It.IsNull<int?>())", "null"),
		(Method("IOneNullable", NullableProbes), "(It.IsAny<int>())", "5"),
		(Method("IOneRef", RefProbes), "(It.IsAny<int>(), It.IsNull<string?>())", "null"),
		(Method("IOneRef", RefProbes), "(It.IsAny<int>())", "x"),
		(Method("IOneRef", RefProbes), "(It.IsAny<int>(), (string?)null)", "x"),
		(Method("IOneRef", RefProbes), "(1, (string?)null)", "x"),
		(Method("IOneRefNull", [("null", "M(1)"), ("y", "M(1, \"y\")"),]), "(It.IsAny<int>())", "null"),
		(Method("IOver", IntProbes), "(It.IsAny<int>(), null)", "5"),
		(Method("IOver", IntProbes), "(1, null)", "5"),
		(Method("IOver", IntProbes), "(1)", "5"),
		(Method("ITwo", [("0,x", "M(1, 0)"), ("5,x", "M(1)"), ("5,null", "M(1, 5, null)"),]), "(It.IsAny<int>(), null)",
			"5,x"),
		(Method("ITwo", [("0,x", "M(1, 0)"), ("5,x", "M(1)"), ("5,null", "M(1, 5, null)"),]), "(1, null)", "5,x"),
		(Method("ITwo", [("0,x", "M(1, 0)"), ("5,x", "M(1)"), ("5,null", "M(1, 5, null)"),]),
			"(It.IsAny<int>(), name: null)", "5,x"),
		(Method("ISix", [("0", "M(1, 2, 3, 4, 5, 0)"), ("5", "M(1, 2, 3, 4, 5)"),]),
			"(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), null)", "5"),
		(Indexer("IIndexer", [("0", "sut[1, 0]"), ("5", "sut[1]"), ("7", "sut[1, 7]"),]), "[It.IsAny<int>(), null]", "5"),
		(Indexer("IIndexer", [("0", "sut[1, 0]"), ("5", "sut[1]"), ("7", "sut[1, 7]"),]), "[1, null]", "5"),
		(Indexer("IIndexer", [("0", "sut[1, 0]"), ("5", "sut[1]"), ("7", "sut[1, 7]"),]), "[It.IsAny<int>()]", "5"),
		(Indexer("IIndexer", [("0", "sut[1, 0]"), ("5", "sut[1]"), ("7", "sut[1, 7]"),]), "[1, default]", "5"),
		(Indexer("IIndexerRef", [("null", "sut[1, null]"), ("x", "sut[1]"), ("y", "sut[1, \"y\"]"),]),
			"[It.IsAny<int>()]", "x"),
		(new OverloadMatrix.Member("IGeneric", null, [("0", "sut.M(1, 0)"), ("5", "sut.M(1)"), ("7", "sut.M(1, 7)"),]),
			".M<int>(It.IsAny<int>(), null)", "5"),
		(new OverloadMatrix.Member("Callback", null, [("0", "sut(1, 0)"), ("5", "sut(1)"), ("7", "sut(1, 7)"),]),
			"(It.IsAny<int>(), null)", "5"),
		(new OverloadMatrix.Member("Callback", null, [("0", "sut(1, 0)"), ("5", "sut(1)"), ("7", "sut(1, 7)"),]),
			"(1, null)", "5"),
	];

	[Test]
	public async Task WithOverloadResolutionPriority_ShouldTreatNullAsTheDeclaredDefault()
		=> await AssertCases(LanguageVersion.CSharp14, []);

	[Test]
	public async Task WithoutOverloadResolutionPriority_ShouldTreatNullAsTheDeclaredDefault()
		=> await AssertCases(LanguageVersion.CSharp14, [AmbiguousOverloadResolutionPriority,], skipAmbiguous: true);

	[Test]
	public async Task WithoutOverloadResolutionPriority_CastNullOrIsNull_ShouldNotBeAmbiguous()
	{
		string[] results = OverloadMatrix.Run(Declarations,
		[
			(Method("IOneRef", RefProbes), "(It.IsAny<int>(), (string?)null)"),
			(Method("IOneRef", RefProbes), "(1, (string?)null)"),
			(Method("IOneRef", RefProbes), "(It.IsAny<int>(), It.IsNull<string?>())"),
		], LanguageVersion.CSharp14, [AmbiguousOverloadResolutionPriority,]);

		await That(results.Select(Matches)).IsEqualTo(["x", "x", "null",]);
	}

#if NET11_0_OR_GREATER
	[Test]
	public async Task InUnionMode_ShouldTreatNullAsTheDeclaredDefault()
		=> await AssertCases(LanguageVersion.CSharp15, [], unsupported: ["ITwo(It.IsAny<int>(), name: null)",]);

	[Test]
	public async Task InUnionMode_DefaultLiteral_ShouldMeanTheDeclaredDefault()
	{
		string[] results = OverloadMatrix.Run(Declarations,
			[(Method("IOne", IntProbes), "(1, default)"), (Method("IOne", IntProbes), "(It.IsAny<int>(), default)"),],
			LanguageVersion.CSharp15);

		await That(results.Select(Matches)).IsEqualTo(["5", "5",]);
	}
#endif

	[Test]
	public async Task Classic_DefaultLiteral_ShouldMeanTheDeclaredDefaultOnlyForAMatcher()
	{
		string[] results = OverloadMatrix.Run(Declarations,
			[(Method("IOne", IntProbes), "(1, default)"), (Method("IOne", IntProbes), "(It.IsAny<int>(), default)"),],
			LanguageVersion.CSharp14);

		await That(results.Select(Matches)).IsEqualTo(["0", "5",])
			.Because("`default` binds the value overload (int, int) beside a value, and the matcher slot beside a matcher");
	}

	/// <param name="unsupported">
	///     The calls that do not compile, as union mode cannot skip an optional parameter by name (CS1501): its
	///     overloads leave out trailing parameters instead of declaring <c>= null</c> defaults.
	/// </param>
	private static async Task AssertCases(LanguageVersion languageVersion, MetadataReference[] references,
		bool skipAmbiguous = false, string[]? unsupported = null)
	{
		string[] results = OverloadMatrix.Run(Declarations, Cases.Select(c => (c.Member, c.Call)).ToArray(),
			languageVersion, references);

		string[] actual = Cases.Select((c, i) => $"{c.Member.Type}{c.Call} | {Matches(results[i])}")
			.Where((_, i) => !skipAmbiguous || !results[i].StartsWith("CS0121"))
			.ToArray();
		string[] expected = Cases.Select((c, i) => $"{c.Member.Type}{c.Call} | {(unsupported?.Contains($"{c.Member.Type}{c.Call}") == true ? "CS1501" : c.Expected)}")
			.Where((_, i) => !skipAmbiguous || !results[i].StartsWith("CS0121"))
			.ToArray();
		await That(actual).IsEqualTo(expected);
	}

	/// <summary>
	///     The labels of the probes that a result matches, without the bound overload.
	/// </summary>
	private static string Matches(string result)
	{
		string[] matches = result.Split("; Verify: ")
			.Select(part => part.IndexOf(" matches ", StringComparison.Ordinal) is var index and >= 0
				? part[(index + " matches ".Length)..]
				: part)
			.Distinct()
			.ToArray();
		return matches.Length == 1 ? matches[0] : result;
	}

	private static OverloadMatrix.Member Method(string type, (string Label, string Invocation)[] probes)
		=> new(type, "M", probes.Select(p => (p.Label, "sut." + p.Invocation)).ToArray());

	private static OverloadMatrix.Member Indexer(string type, (string Label, string Invocation)[] probes)
		=> new(type, null, probes, ".Got()");
}

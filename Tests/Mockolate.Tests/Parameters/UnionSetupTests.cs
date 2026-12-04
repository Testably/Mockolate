#if NET11_0_OR_GREATER
using Mockolate.Exceptions;
using Mockolate.Verify;

namespace Mockolate.Tests.Parameters;

// On this target the generator emits the union-typed setup and verify overloads (C# 15): one ParameterArg<T>? or Func<T, bool> slot per parameter.
public sealed partial class UnionSetupTests
{
	[Test]
	public async Task Setup_WithPredicate_ShouldMatchOnlyWhenThePredicateHolds()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Compute(x => x > 0, "a").Returns(1);

		int positive = sut.Compute(5, "a");
		int negative = sut.Compute(-1, "a");

		await That(positive).IsEqualTo(1);
		await That(negative).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithLiteralAndMatcher_ShouldBothBind()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Compute(5, It.IsAny<string>()).Returns(2);

		int matching = sut.Compute(5, "z");
		int other = sut.Compute(6, "z");

		await That(matching).IsEqualTo(2);
		await That(other).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithNull_ShouldMatchTheNullLiteral()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Describe(null).Returns("none");

		string forNull = sut.Describe(null);
		string forValue = sut.Describe("x");

		await That(forNull).IsEqualTo("none");
		await That(forValue).IsNotEqualTo("none");
	}

	[Test]
	public async Task Setup_WithDefault_ShouldMatchTheDefaultValue()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Compute(default, "a").Returns(3);

		int forZero = sut.Compute(0, "a");
		int forOne = sut.Compute(1, "a");

		await That(forZero).IsEqualTo(3);
		await That(forOne).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithDelegateTypedParameter_ShouldTreatLambdasAsValues()
	{
		IUnionService sut = IUnionService.CreateMock();
		Func<int, bool> callback = x => x > 0;
		sut.Mock.Setup.Register(callback);

		sut.Register(callback);

		await That(sut.Mock.Verify.Register(callback)).Once();
		await That(sut.Mock.Verify.Register(x => x > 0)).Never();
		await That(sut.Mock.Verify.Register(It.IsAny<Func<int, bool>>())).Once();
	}

	[Test]
	public async Task Setup_WithFourMixedArguments_ShouldMatchAll()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Sum(1, It.IsAny<int>(), x => x > 2, 4).Returns(10);

		int matching = sut.Sum(1, 2, 3, 4);
		int failingPredicate = sut.Sum(1, 2, 2, 4);
		int failingLiteral = sut.Sum(1, 2, 3, 5);

		await That(matching).IsEqualTo(10);
		await That(failingPredicate).IsEqualTo(0);
		await That(failingLiteral).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithAnyParameters_ShouldIgnoreTheArguments()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Compute(It.Is(1), "a").AnyParameters().Returns(7);

		int result = sut.Compute(9, "zz");

		await That(result).IsEqualTo(7);
	}

	[Test]
	public async Task Setup_WithOmittedOptionalParameter_ShouldUseTheDeclaredDefault()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.WithDefault().Returns(3);

		int forDefault = sut.WithDefault();
		int forOther = sut.WithDefault(6);

		await That(forDefault).IsEqualTo(3);
		await That(forOther).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithDefaultForOptionalParameter_ShouldMatchTheDeclaredDefault()
	{
		IUnionService sut = IUnionService.CreateMock();
#pragma warning disable Mockolate0017 // The test checks what a default literal for an optional parameter matches.
		sut.Mock.Setup.WithDefault(default).Returns(3);
#pragma warning restore Mockolate0017
		sut.Mock.Setup.WithDefault(It.Is(0)).Returns(4);

		int forZero = sut.WithDefault(0);
		int forDeclaredDefault = sut.WithDefault();

		await That(forZero).IsEqualTo(4);
		await That(forDeclaredDefault).IsEqualTo(3)
			.Because("a default literal for an optional parameter stands for the declared default, as an omitted argument does");
	}

	[Test]
	public async Task Setup_WithNullForOptionalNullableParameter_ShouldMatchTheDeclaredDefault()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Greet(null).Returns("declared");
		sut.Mock.Setup.Greet(It.IsNull<string?>()).Returns("null");

		string forNull = sut.Greet(null);
		string forDeclaredDefault = sut.Greet();

		await That(forNull).IsEqualTo("null");
		await That(forDeclaredDefault).IsEqualTo("declared")
			.Because("a null literal for an optional parameter stands for the declared default, as an omitted argument does");
	}

	[Test]
	public async Task Verify_WithOmittedOptionalParameter_ShouldUseTheDeclaredDefault()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.WithDefault();
		sut.WithDefault(5);
		sut.WithDefault(0);

		await That(sut.Mock.Verify.WithDefault()).Twice();
#pragma warning disable Mockolate0017 // The test checks what a default literal for an optional parameter matches.
		await That(sut.Mock.Verify.WithDefault(default)).Twice();
#pragma warning restore Mockolate0017
		await That(sut.Mock.Verify.WithDefault(It.Is(0))).Once();
	}

	[Test]
	public async Task Setup_WithPredicateAndOmittedOptionalParameter_ShouldUseTheDeclaredDefault()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Label(x => x > 0).Returns("omitted");
		sut.Mock.Setup.Label(x => x > 0, "b").Returns("explicit");

		string forDeclaredDefault = sut.Label(1);
		string forExplicit = sut.Label(1, "b");
		string forOther = sut.Label(1, "c");

		await That(forDeclaredDefault).IsEqualTo("omitted");
		await That(forExplicit).IsEqualTo("explicit")
			.Because("a string argument must bind to the parameter, not to the predicate's caller argument expression");
		await That(forOther).IsEmpty();
	}

	[Test]
	public async Task Setup_WithObjectParameter_ShouldTreatMatchersAsMatchers()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Take(It.IsAny<string>()).Returns(true);

		bool forString = sut.Take("x");
		bool forInt = sut.Take(1);

		await That(forString).IsTrue();
		await That(forInt).IsFalse();
	}

	[Test]
	public async Task Verify_WithLiteralMatcherAndPredicate_ShouldCount()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Compute(5, "a");
		sut.Compute(6, "bb");

		await That(sut.Mock.Verify.Compute(5, "a")).Once();
		await That(sut.Mock.Verify.Compute(It.IsAny<int>(), s => s.Length == 2)).Once();
		await That(sut.Mock.Verify.Compute(x => x > 4, It.IsAny<string>())).Twice();
		await That(sut.Mock.Verify.Compute(x => x > 10, It.IsAny<string>())).Never();
	}

	[Test]
	public async Task Verify_WithPredicate_WhenVerificationFails_ShouldShowThePredicateText()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Compute(5, "a");

		void Act()
			=> sut.Mock.Verify.Compute(x => x > 10, "a").Once();

		await That(Act).Throws<MockVerificationException>()
			.WithMessage("*Compute(x => x > 10, \"a\")*").AsWildcard();
	}

	[Test]
	public async Task Setup_WithObjectParameter_ShouldTreatADelegateVariableAsValueAndALambdaAsPredicate()
	{
		IUnionService sut = IUnionService.CreateMock();
		Func<object?, bool> predicate = o => o is int;
		sut.Mock.Setup.Take(predicate).Returns(true);

		bool forInt = sut.Take(1);
		bool forTheDelegateItself = sut.Take(predicate);

		await That(forInt).IsFalse();
		await That(forTheDelegateItself).IsTrue();

		IUnionService other = IUnionService.CreateMock();
		other.Mock.Setup.Take(o => o is int).Returns(true);

		await That(other.Take(1)).IsTrue();
		await That(other.Take("x")).IsFalse();
	}

	[Test]
	public async Task Setup_WithObjectParameter_ShouldTreatAnExplicitlyTypedLambdaAsPredicate()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Take((object? o) => o is int).Returns(true);

		await That(sut.Take(1)).IsTrue();
		await That(sut.Take("x")).IsFalse();
	}

	[Test]
	public async Task Setup_WithTypedCollectionExpression_ShouldBindAsValue()
	{
		IUnionService sut = IUnionService.CreateMock();
		int[] values = [1, 2,];
		sut.Mock.Setup.CountAll((int[])[1, 2,]).Returns(1);
		sut.Mock.Setup.CountAll(values).Returns(2);

		int forOtherInstance = sut.CountAll([1, 2,]);
		int forSameInstance = sut.CountAll(values);

		await That(forOtherInstance).IsEqualTo(0)
			.Because("arrays compare by reference, as with the classic value overloads");
		await That(forSameInstance).IsEqualTo(2);
	}

	[Test]
	public async Task Setup_WithExplicitlyTypedNew_ShouldBindAsValue()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Wait(new TimeSpan(0, 0, 5)).Returns(1);

		int matching = sut.Wait(TimeSpan.FromSeconds(5));
		int other = sut.Wait(TimeSpan.FromSeconds(6));

		await That(matching).IsEqualTo(1);
		await That(other).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithTypedMatcherAroundTargetTypedNew_ShouldMatch()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.Wait(It.Is<TimeSpan>(new(0, 0, 5))).Returns(1);

		int matching = sut.Wait(TimeSpan.FromSeconds(5));
		int other = sut.Wait(TimeSpan.FromSeconds(6));

		await That(matching).IsEqualTo(1);
		await That(other).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithExplicitUserDefinedConversion_ShouldBindAsValue()
	{
		IUnionService sut = IUnionService.CreateMock();
		byte[] bytes = [1, 2,];
		sut.Mock.Setup.Write((ReadOnlyMemory<byte>)bytes).Returns(1);
		sut.Mock.Setup.Lookup((UnionKey)"key").Returns(2);

		int written = sut.Write(bytes);
		int found = sut.Lookup(new UnionKey("key"));
		int notFound = sut.Lookup(new UnionKey("other"));

		await That(written).IsEqualTo(1);
		await That(found).IsEqualTo(2);
		await That(notFound).IsEqualTo(0);
	}

	[Test]
	public async Task Setup_WithOutParameter_ShouldCombineTheOutMatcherWithAPredicate()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup.TryParse(s => s.Length > 0, It.IsOut(() => 42)).Returns(true);

		bool nonEmpty = sut.TryParse("a", out int parsed);
		bool empty = sut.TryParse("", out int _);

		await That(nonEmpty).IsTrue();
		await That(parsed).IsEqualTo(42);
		await That(empty).IsFalse();
		await That(sut.Mock.Verify.TryParse("a", It.IsOut<int>())).Once();
		await That(sut.Mock.Verify.TryParse(s => s.Length == 0, It.IsOut<int>())).Once();
	}

	[Test]
	public async Task Verify_WithAnyParameters_ShouldIgnoreTheArguments()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Compute(1, "a");
		sut.Compute(2, "b");

		await That(sut.Mock.Verify.Compute(x => x > 100, "zzz").AnyParameters()).Exactly(2);
	}

	[Test]
	public async Task Setup_WithScenario_ShouldOnlyApplyInThatScenario()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.InScenario("a").Setup.Compute(x => x > 0, "a").Returns(9);

		int beforeTransition = sut.Compute(5, "a");
		sut.Mock.TransitionTo("a");
		int inScenario = sut.Compute(5, "a");

		await That(beforeTransition).IsEqualTo(0);
		await That(inScenario).IsEqualTo(9);
	}

	[Test]
	public async Task WithOverloadedMethods_ShouldKeepTheClassicBindings()
	{
		IOverloadedService sut = IOverloadedService.CreateMock();
		sut.Mock.Setup.M(null).Returns(1);
		sut.Mock.Setup.N(5).Returns(2);
		sut.Mock.Setup.Foo(5).Returns(3);

		await That(sut.M((string?)null)).IsEqualTo(1);
		await That(sut.N(5)).IsEqualTo(2);
		await That(sut.N(5L)).IsEqualTo(0);
		await That(sut.Foo(5)).IsEqualTo(3);
		await That(sut.Foo<int>(5)).IsEqualTo(0);
	}

	[Test]
	public async Task WithDelegateMock_ShouldOfferPredicates()
	{
		UnionDelegate sut = UnionDelegate.CreateMock();
		sut.Mock.Setup(x => x > 0, "a").Returns(1);

		int positive = sut(5, "a");
		int negative = sut(-1, "a");

		await That(positive).IsEqualTo(1);
		await That(negative).IsEqualTo(0);
		await That(sut.Mock.Verify(x => x != 0, It.IsAny<string>())).Twice();
		await That(sut.Mock.Verify(5, "a")).Once();
	}

	[Test]
	public async Task IndexerSetup_WithPredicateLiteralAndMatcher_ShouldMatch()
	{
		IUnionService sut = IUnionService.CreateMock();
		sut.Mock.Setup[x => x > 0, "a"].Returns("positive");
		sut.Mock.Setup[0, It.IsAny<string>()].Returns("zero");

		await That(sut[5, "a"]).IsEqualTo("positive");
		await That(sut[-1, "a"]).IsNotEqualTo("positive");
		await That(sut[0, "whatever"]).IsEqualTo("zero");
	}

	[Test]
	public async Task IndexerVerify_WithPredicateLiteralAndMatcher_ShouldCount()
	{
		IUnionService sut = IUnionService.CreateMock();
		_ = sut[5, "a"];
		_ = sut[6, "bb"];
		sut[7, "c"] = "v";

		await That(sut.Mock.Verify[x => x > 0, It.IsAny<string>()].Got()).Twice();
		await That(sut.Mock.Verify[5, "a"].Got()).Once();
		await That(sut.Mock.Verify[It.IsAny<int>(), s => s.Length == 2].Got()).Once();
		await That(sut.Mock.Verify[x => x > 10, "a"].Got()).Never();
		await That(sut.Mock.Verify[7, s => s == "c"].Set(It.IsAny<string>())).Once();
	}

	[Test]
	public async Task IndexerVerify_WithPredicate_WhenVerificationFails_ShouldShowThePredicateText()
	{
		IUnionService sut = IUnionService.CreateMock();
		_ = sut[5, "a"];

		void Act()
			=> sut.Mock.Verify[x => x > 10, "a"].Got().Once();

		await That(Act).Throws<MockVerificationException>()
			.WithMessage("*[x => x > 10, \"a\"]*").AsWildcard();
	}

	[Test]
	public async Task Setup_WithMoreThanFourParametersAndADelegate_ShouldKeepTheRawDelegateOverload()
	{
		IUnionService sut = IUnionService.CreateMock();
		Func<int, bool> callback = x => x > 0;
		sut.Mock.Setup.SumAll(1, 2, 3, 4, x => x < 0).Returns(1);
		sut.Mock.Setup.SumAll(1, 2, 3, 4, callback).Returns(9);

		int matching = sut.SumAll(1, 2, 3, 4, callback);
		int differentLambda = sut.SumAll(1, 2, 3, 4, x => x > 100);

		await That(matching).IsEqualTo(9);
		await That(differentLambda).IsEqualTo(0);
		await That(sut.Mock.Verify.SumAll(It.IsAny<int>(), 2, 3, 4, callback)).Once();
	}

	[Test]
	public async Task Setup_WithSystemDelegateParameter_ShouldTreatLambdasAsValues()
	{
		IUnionService sut = IUnionService.CreateMock();
		Action handler = () => { };
		sut.Mock.Setup.Attach(() => { });
		sut.Mock.Setup.Attach(handler);

		sut.Attach(handler);

		await That(sut.Mock.Verify.Attach(handler)).Once();
		await That(sut.Mock.Verify.Attach(It.IsAny<Delegate>())).Once();
	}

	[Test]
	public async Task IndexerSetup_WithNullKey_ShouldMatchTheDeclaredDefault()
	{
		IDefaultKeyIndexer sut = IDefaultKeyIndexer.CreateMock();
		sut.Mock.Setup[1, null].Returns("declared");

		string forZero = sut[1, 0];
		string forDeclaredDefault = sut[1];

		await That(forZero).IsNotEqualTo("declared");
		await That(forDeclaredDefault).IsEqualTo("declared");
		await That(sut.Mock.Verify[1, null].Got()).Once();
		await That(sut.Mock.Verify[1, 7].Got()).Once();
		await That(sut.Mock.Verify[1, It.Is(0)].Got()).Once();
	}

	[Test]
	public async Task WithSameMethodNameInAnotherScope_ShouldStillOfferUnionOverloads()
	{
		ScopedUnionService sut = ScopedUnionService.CreateMock();
		sut.Mock.Setup.Go(x => x > 0).Returns(1);

		int positive = sut.Go(5);
		int negative = sut.Go(-1);

		await That(positive).IsEqualTo(1);
		await That(negative).IsEqualTo(0);
	}

	[Test]
	public async Task WithDelegateMockAndObjectParameter_WhenUsingAnyParameters_ShouldBindTheIParametersOverload()
	{
		ObjectCallback sut = ObjectCallback.CreateMock();
		sut.Mock.Setup(Match.AnyParameters());

		sut("state");

		await That(sut.Mock.Verify(Match.AnyParameters())).Once();
	}

	[Test]
	public async Task WithOverloadedIndexers_ShouldKeepTheClassicBindings()
	{
		IOverloadedIndexerService sut = IOverloadedIndexerService.CreateMock();
		sut.Mock.Setup[5].Returns("int");
		sut.Mock.Setup[5, "a"].Returns("two");

		await That(sut[5]).IsEqualTo("int");
		await That(sut[5L]).IsNotEqualTo("int");
		await That(sut[5, "a"]).IsEqualTo("two");
		await That(sut.Mock.Verify[5].Got()).Once();
	}

	public readonly record struct UnionKey(string Value)
	{
		public static implicit operator UnionKey(string value) => new(value);
	}

	public delegate int UnionDelegate(int x, string y);

	public delegate void ObjectCallback(object? state);

	public interface IOverloadedIndexerService
	{
		string this[int i] { get; }
		string this[long l] { get; }
		string this[int a, string b] { get; }
	}

	public interface IDefaultKeyIndexer
	{
		string this[int key, int offset = 7] { get; }
	}

	public abstract class ScopedUnionService
	{
		public abstract int Go(int v);
		protected abstract int Go(string v);
	}

	public interface IUnionService
	{
		int Compute(int value, string text);
		string Describe(string? s);
		void Register(Func<int, bool> callback);
		int Sum(int a, int b, int c, int d);
		int SumAll(int a, int b, int c, int d, Func<int, bool> callback);
		void Attach(Delegate handler);
		int WithDefault(int i = 5);
		string Greet(string? name = "x");
		string Label(int id, string suffix = "a");
		bool Take(object? o);
		int CountAll(int[] values);
		int Wait(TimeSpan timeout);
		int Write(ReadOnlyMemory<byte> data);
		int Lookup(UnionKey key);
		bool TryParse(string s, out int result);
		string this[int key, string name] { get; set; }
	}

	public interface IOverloadedService
	{
		int M(int v);
		int M(string? v);
		int N(int v);
		int N(long v);
		int Foo(int v);
		int Foo<T>(T v);
	}
}
#endif

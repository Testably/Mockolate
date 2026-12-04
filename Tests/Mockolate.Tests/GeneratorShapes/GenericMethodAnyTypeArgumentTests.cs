using System.Collections.Generic;
using System.Threading;
using Mockolate.Exceptions;
using Mockolate.Setup;
using Mockolate.Tests.GeneratorCoverage;
using Mockolate.Verify;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class GenericMethodAnyTypeArgumentTests
{
	[Test]
	public async Task SetupGeneric_ShouldMatchTheTypeArgumentOfTheMatcher()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<object?> received = [];
		sut.Mock.SetupGeneric.Plain(It.IsAny<string>()).Do(value => received.Add(value));

		sut.Plain("a");
		sut.Plain<object>("b");
		sut.Plain(1);

		await That(received).IsEqualTo(["a",])
			.Because("a matcher of string matches the calls with the type argument string, not those with object");
	}

	[Test]
	public async Task SetupGeneric_WithAnObjectMatcher_ShouldMatchEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<object?> received = [];
		sut.Mock.SetupGeneric.Plain(It.IsAny<object>()).Do(value => received.Add(value));

		sut.Plain("a");
		sut.Plain<object>("b");
		sut.Plain(1);
		sut.Plain<string?>(null);

		await That(received).IsEqualTo(["a", "b", 1, null,]);
		await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<object?>())).Exactly(4);
	}

	[Test]
	public async Task SetupGeneric_ShouldMatchValueTypesWithAnObjectMatcher()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<object?> received = [];
		sut.Mock.SetupGeneric.Plain(It.Satisfies<object>(value => value is int)).Do(value => received.Add(value));

		sut.Plain(1);
		sut.Plain(2L);
		sut.Plain("a");

		await That(received).IsEqualTo([1,]);
	}

	[Test]
	public async Task SetupGeneric_ShouldMatchValueTypesWithATypedMatcher()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<object?> received = [];
		List<int> matched = [];
		sut.Mock.SetupGeneric.Plain(It.IsAny<int>().Do(value => matched.Add(value))).Do(value => received.Add(value));

		sut.Plain(1);
		sut.Plain(2L);
		sut.Plain("a");
		sut.Plain<object>(3);

		await That(received).IsEqualTo([1,])
			.Because("a matcher of int matches the calls with the type argument int, not those with object");
		await That(matched).IsEqualTo([1,]);
		await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifyGeneric.Plain(It.Is(1))).Once();
		await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<long>())).Once();
		await That(sut.Mock.VerifyGeneric.Plain(It.Is<object>(3))).Once();
	}

	[Test]
	public async Task SetupGeneric_WithTypedMatchersOfSeveralParameters_ShouldMatchEachParameter()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.SetupGeneric.Pair(It.IsAny<string>(), It.IsAny<int>()).Do((key, value) => received.Add($"{key}={value}"));
		sut.Mock.SetupGeneric.Struct(It.IsAny<double>()).Throws<InvalidOperationException>();

		sut.Pair("a", 1);
		sut.Pair("b", "x");
		sut.Pair(1, 1);
		void ActDouble() => sut.Struct(2.5);
		sut.Struct(1);

		await That(received).IsEqualTo(["a=1",]);
		await That(ActDouble).Throws<InvalidOperationException>();
		await That(sut.Mock.VerifyGeneric.Pair(It.IsAny<int>(), It.IsAny<int>())).Once();
		await That(sut.Mock.VerifyGeneric.Struct(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task SetupGeneric_WithATypedMatcherOfANullableValueType_ShouldMatchNull()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Plain(It.IsNull<int?>()).Do(() => count++);

		sut.Plain<int?>(null);
		sut.Plain<int?>(1);

		await That(count).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<int?>())).Twice();
	}

	[Test]
	public async Task SetupGeneric_WithTypedMatchersOfParametersWhoseNamesDifferInCase_ShouldMatchEachParameter()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Cased(It.IsAny<int>(), It.Is(2)).Do(() => count++);

		sut.Cased(1, 2);
		sut.Cased(2, 1);

		await That(count).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Cased(It.IsAny<int>(), It.IsAny<int>())).Twice();
	}

	[Test]
	public async Task SetupGeneric_WithTypedMatchers_WhenAParameterIsNamedLikeTheTypeParameter_ShouldMatchEachParameter()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Prefixed(It.IsAny<int>(), It.Is(2)).Do(() => count++);

		sut.Prefixed(1, 2);
		sut.Prefixed("a", 2);

		await That(count).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Prefixed(It.IsAny<string>(), It.IsAny<int>())).Once();
	}

	[Test]
	public async Task SetupGeneric_ShouldKeepTheTypeOfAParameterThatDoesNotDependOnATypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.SetupGeneric.Deserialize(It.Is("invalid")).Throws<InvalidOperationException>();

		void ActInt() => sut.Deserialize<int>("invalid");
		void ActString() => sut.Deserialize<string>("invalid");
		int result = sut.Deserialize<int>("valid");

		await That(ActInt).Throws<InvalidOperationException>();
		await That(ActString).Throws<InvalidOperationException>();
		await That(result).IsEqualTo(0)
			.Because("a setup for any type argument returns no value, so an unmatched call returns the default value");
	}

	[Test]
	public async Task SetupGeneric_WithParametersMatch_ShouldMatchEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.SetupGeneric.Send(Match.AnyParameters()).Throws<TimeoutException>();

		void ActInt() => sut.Send(new IntRequest());
		void ActString() => sut.Send(new StringRequest());

		await That(ActInt).Throws<TimeoutException>();
		await That(ActString).Throws<TimeoutException>();
	}

	[Test]
	public async Task SetupGeneric_ShouldIgnoreConstraints()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Struct(Match.AnyParameters()).Do(() => count++);
		sut.Mock.SetupGeneric.Constrained(It.IsAny<IntRequest>()).Do(() => count++);

		sut.Struct(1);
		sut.Struct(2.5);
		sut.Constrained(new IntRequest());

		await That(count).IsEqualTo(3);
	}

	[Test]
	public async Task SetupGeneric_WhenDefinedLater_ShouldNotWinOverASetupOfASpecificTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.Setup.Plain(It.IsAny<string>()).Do(() => received.Add("specific"));
		sut.Mock.SetupGeneric.Plain(It.IsAny<string>()).Do(() => received.Add("any"));
		sut.Mock.Setup.Plain(It.IsAny<int>()).Do(() => received.Add("latest specific"));

		sut.Plain("a");
		sut.Plain(1);
		sut.Plain(2.5);

		await That(received).IsEqualTo(["specific", "latest specific",])
			.Because("a matching setup of the type argument wins over a setup for any type argument");
	}

	[Test]
	public async Task SetupGeneric_WhenDefinedLater_ShouldKeepTheReturnValueOfASetupOfASpecificTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.Setup.Deserialize<string>(It.IsAny<string>()).Returns("dark");
		sut.Mock.SetupGeneric.Deserialize(It.IsAny<string>()).Do(() => received.Add("any"));

		string result = sut.Deserialize<string>("{}");
		int other = sut.Deserialize<int>("{}");

		await That(result).IsEqualTo("dark");
		await That(other).IsEqualTo(0);
		await That(received).IsEqualTo(["any",])
			.Because("only the call without a setup of its type argument uses the setup for any type argument");
	}

	[Test]
	public async Task SetupGeneric_WhenSeveralMatch_ShouldLetTheLatestWin()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.SetupGeneric.Plain(It.IsAny<string>()).Do(() => received.Add("first"));
		sut.Mock.SetupGeneric.Plain(It.IsAny<string>()).Do(() => received.Add("second"));
		sut.Mock.Setup.Plain(It.IsAny<int>()).Do(() => received.Add("specific"));

		sut.Plain("a");

		await That(received).IsEqualTo(["second",]);
	}

	[Test]
	public async Task SetupGeneric_ShouldCountAsSetupForThrowWhenNotSetup()
	{
		IGenericMethodAnyTypeArgument sut =
			IGenericMethodAnyTypeArgument.CreateMock(MockBehavior.Default.ThrowingWhenNotSetup());
		sut.Mock.SetupGeneric.Plain(It.IsAny<string>());

		void ActMatching() => sut.Plain("a");
		void ActNotMatching() => sut.Plain(1);

		await That(ActMatching).DoesNotThrow();
		await That(ActNotMatching).Throws<MockNotSetupException>();
	}

	[Test]
	public async Task SetupGeneric_WithClass_ShouldKeepCallingTheBaseClassUnlessSkipped()
	{
		GenericMethodAnyTypeArgumentBase sut = GenericMethodAnyTypeArgumentBase.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Virtual(It.IsAny<string>()).Do(() => count++);
		sut.Mock.SetupGeneric.Virtual(It.Satisfies<object>(value => value is int)).SkippingBaseClass().Do(() => count++);

		int[] results = [sut.Virtual("a"), sut.Virtual(1),];

		await That(count).IsEqualTo(2);
		await That(results).IsEqualTo([42, 0,])
			.Because("a setup for any type argument returns no value, so the base result stands unless it is skipped");
	}

	[Test]
	public async Task SetupGeneric_WithLogger_ShouldSetUpTheScopeForEveryStateType()
	{
		Microsoft.Extensions.Logging.ILogger sut = Microsoft.Extensions.Logging.ILogger.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.BeginScope(Match.AnyParameters()).Do(() => count++);

		sut.BeginScope("a");
		sut.BeginScope(1);

		await That(count).IsEqualTo(2);
		await That(sut.Mock.VerifyGeneric.BeginScope(It.IsAny<string>())).Once();
	}

	[Test]
	public async Task SetupGeneric_WhenAnotherScenarioIsActive_ShouldStillApply()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Plain(Match.AnyParameters()).Do(() => count++);
		sut.Mock.TransitionTo("other");

		sut.Plain("a");

		await That(count).IsEqualTo(1)
			.Because("a scenario falls back to the setups of the default scope");
	}

	[Test]
	public async Task SetupGeneric_InTheActiveScenario_ShouldWinOverADefaultSetupOfASpecificTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.Setup.Deserialize<int>(It.IsAny<string>()).Returns(1);
		sut.Mock.InScenario("s").SetupGeneric.Deserialize(It.IsAny<string>()).Throws<TimeoutException>();

		int beforeTransition = sut.Deserialize<int>("x");
		sut.Mock.TransitionTo("s");

		void Act() => sut.Deserialize<int>("x");

		await That(beforeTransition).IsEqualTo(1);
		await That(Act).Throws<TimeoutException>()
			.Because("the setups of the active scenario win over the default setups");
	}

	[Test]
	public async Task SetupGeneric_InTheActiveScenario_ShouldLoseToAScenarioSetupOfASpecificTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.InScenario("s").Setup.Deserialize<int>(It.IsAny<string>()).Returns(2);
		sut.Mock.InScenario("s").SetupGeneric.Deserialize(It.IsAny<string>()).Throws<TimeoutException>();
		sut.Mock.TransitionTo("s");

		int result = sut.Deserialize<int>("x");

		void Act() => sut.Deserialize<string>("x");

		await That(result).IsEqualTo(2);
		await That(Act).Throws<TimeoutException>();
	}

	[Test]
	public async Task SetupGeneric_WhenTheActiveScenarioHasNoMatchingSetup_ShouldPreferADefaultSetupOfASpecificTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.Setup.Deserialize<int>(It.IsAny<string>()).Returns(1);
		sut.Mock.SetupGeneric.Deserialize(It.IsAny<string>()).Throws<TimeoutException>();
		sut.Mock.InScenario("s").Setup.Deserialize<int>(It.Is("other")).Returns(3);
		sut.Mock.TransitionTo("s");

		int result = sut.Deserialize<int>("x");

		await That(result).IsEqualTo(1);
	}

	[Test]
	public async Task SetupGeneric_WhenTheSetupOfTheSpecificTypeArgumentDoesNotMatch_ShouldApply()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.Setup.Deserialize<int>(It.Is("x")).Returns(5);
		sut.Mock.SetupGeneric.Deserialize(It.IsAny<string>()).Do(json => received.Add(json));

		int matched = sut.Deserialize<int>("x");
		int other = sut.Deserialize<int>("y");

		await That(matched).IsEqualTo(5);
		await That(other).IsEqualTo(0);
		await That(received).IsEqualTo(["y",]);
	}

	[Test]
	public async Task SetupGeneric_WithMoreThanFourParameters_ShouldLoseToASetupOfASpecificTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.Setup.Five<string>(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
			It.IsAny<string>()).Returns(7);
		sut.Mock.SetupGeneric.Five(It.IsAny<object>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
			It.IsAny<string>()).Throws<TimeoutException>();

		int result = sut.Five("a", 1, 2, 3, "b");

		void Act() => sut.Five(1, 1, 2, 3, "b");

		await That(result).IsEqualTo(7);
		await That(Act).Throws<TimeoutException>();
	}

	[Test]
	public async Task VerifyGeneric_ShouldCountEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

		sut.Plain("a");
		sut.Plain<object>("b");
		sut.Plain(1);
		sut.Deserialize<int>("x");
		_ = sut.Send(new IntRequest());
		_ = sut.Send(new StringRequest());

		await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<string>())).Once();
		await That(sut.Mock.VerifyGeneric.Plain(It.Satisfies<object>(value => value is string))).Twice();
		await That(sut.Mock.VerifyGeneric.Plain(It.Satisfies<object>(value => value is int))).Once();
		await That(sut.Mock.VerifyGeneric.Plain(Match.AnyParameters())).Exactly(3);
		await That(sut.Mock.VerifyGeneric.Deserialize(It.Is("x"))).Once();
		await That(sut.Mock.VerifyGeneric.Deserialize(It.Is("y"))).Never();
		await That(sut.Mock.VerifyGeneric.Send(Match.AnyParameters())).Twice();
		await That(sut.Mock.VerifyGeneric.Send(It.IsAny<StringRequest>())).Once();
	}

	[Test]
	public async Task VerifyGeneric_ShouldNotCountOtherMethods()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

		sut.Sibling(1);
		sut.Two(1, 2);

		await That(sut.Mock.VerifyGeneric.Sibling(Match.AnyParameters())).Never()
			.Because("the non-generic sibling is another method");
		await That(sut.Mock.VerifyGeneric.Plain(Match.AnyParameters())).Never();
	}

	[Test]
	public async Task VerifyGeneric_WithClosedGenericInterface_ShouldNotCountNonGenericMethods()
	{
		IGenericMethodAnyTypeArgumentOf<int> sut = IGenericMethodAnyTypeArgumentOf<int>.CreateMock();
		IGenericMethodSetup<object?> setup = sut.Mock.SetupGeneric.Plain(Match.AnyParameters());

		sut.Other(1);
		sut.Plain("a");

		await That(sut.Mock.VerifyGeneric.Plain(Match.AnyParameters())).Once()
			.Because("the type arguments of the interface precede those of the method in the recorded name");
		await That(sut.Mock.VerifySetup(setup)).Once();
	}

	[Test]
	public async Task SetupGeneric_WithHiddenBaseMethod_ShouldApplyToTheHiddenMethod()
	{
		IGenericMethodHidingDerived sut = IGenericMethodHidingDerived.CreateMock();
		sut.Mock.As<IGenericMethodHidingBase>().SetupGeneric.Hidden(Match.AnyParameters())
			.Throws<InvalidOperationException>();

		void ActHidden() => ((IGenericMethodHidingBase)sut).Hidden(1);
		string hiding = sut.Hidden(1);

		await That(ActHidden).Throws<InvalidOperationException>();
		await That(hiding).IsEmpty()
			.Because("the hiding method is another method");
	}

	[Test]
	public async Task VerifyGeneric_ShouldMarkTheInteractionsAsVerified()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

		sut.Plain("a");
		sut.Plain(1);
		await That(sut.Mock.VerifyGeneric.Plain(Match.AnyParameters())).Twice();

		await That(sut.Mock.VerifyThatAllInteractionsAreVerified()).IsTrue();
	}

	[Test]
	public async Task VerifySetup_ShouldCountCallsOfEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IGenericMethodSetup<object?> plain = sut.Mock.SetupGeneric.Plain(It.IsAny<string>());
		IGenericMethodSetup<object?> any = sut.Mock.SetupGeneric.Plain(Match.AnyParameters());

		sut.Plain("a");
		sut.Plain<object>("b");
		sut.Plain(1);
		sut.Sibling(1);

		await That(sut.Mock.VerifySetup(plain)).Once();
		await That(sut.Mock.VerifySetup(any)).Exactly(3)
			.Because("the non-generic sibling is another method");
	}

	[Test]
	public async Task VerifyThatAllSetupsAreUsed_ShouldConsiderCallsOfEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.SetupGeneric.Plain(It.IsAny<string>());
		sut.Mock.SetupGeneric.Deserialize(Match.AnyParameters());

		sut.Plain("a");
		bool afterPlain = sut.Mock.VerifyThatAllSetupsAreUsed();
		sut.Deserialize<int>("x");
		bool afterDeserialize = sut.Mock.VerifyThatAllSetupsAreUsed();

		await That(afterPlain).IsFalse();
		await That(afterDeserialize).IsTrue();
	}

	[Test]
	public async Task WithoutParameters_ShouldSetUpAndVerifyEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IVoidMethodSetup setup = sut.Mock.SetupGeneric.Create();
		setup.Throws<InvalidOperationException>();

		void ActInt() => sut.Create<int>();
		void ActList() => sut.Create<List<string>>();

		await That(ActInt).Throws<InvalidOperationException>();
		await That(ActList).Throws<InvalidOperationException>();
		await That(sut.Mock.VerifyGeneric.Create()).Twice();
		await That(sut.Mock.VerifySetup(setup)).Twice();
	}

	[Test]
	public async Task WithTwoTypeParameters_ShouldMatchEveryParameter()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.SetupGeneric.Pair(It.IsAny<string>(), It.Satisfies<object>(value => value is int))
			.Do((key, value) => received.Add($"{key}={value}"));

		sut.Pair("a", 1);
		sut.Pair("b", "x");
		sut.Pair(1, 1);

		await That(received).IsEqualTo(["a=1",]);
		await That(sut.Mock.VerifyGeneric.Pair(Match.AnyParameters())).Exactly(3);
		await That(sut.Mock.VerifyGeneric.Pair(It.IsAny<object>(), It.IsAny<string>())).Once();
	}

	[Test]
	public async Task WithParametersThatDoNotDependOnATypeArgument_ShouldKeepTheirTypes()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.SetupGeneric.Two(It.IsAny<object>(), It.Is(2)).Throws<InvalidOperationException>();
		sut.Mock.SetupGeneric.Three(Match.Parameters(values => values[1] is "b")).Throws<TimeoutException>();

		void ActTwo() => sut.Two("a", 2);
		void ActThree() => sut.Three(1, "b", 3);
		sut.Two("a", 3);
		int result = sut.Three(1, "c", 3);

		await That(ActTwo).Throws<InvalidOperationException>();
		await That(ActThree).Throws<TimeoutException>();
		await That(result).IsEqualTo(0);
		await That(sut.Mock.VerifyGeneric.Two(It.IsAny<string>(), It.Is(3))).Once();
		await That(sut.Mock.VerifyGeneric.Three(It.IsAny<object>(), It.IsAny<string>(), It.IsAny<int>())).Exactly(2)
			.Because("a call that throws is recorded as well");
	}

	[Test]
	public async Task WithFourParameters_ShouldMatchEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Four(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<object>(), It.IsAny<string>())
			.Do(() => count++);

		sut.Four("a", "b", "c", "d");
		sut.Four<object>("a", 1, 2, "d");
		sut.Four(1, 2, 3, 4);

		await That(count).IsEqualTo(1)
			.Because("each matcher of string only matches the calls with the type argument string");
		await That(sut.Mock.VerifyGeneric.Four(It.IsAny<object>(), It.IsAny<object>(), It.IsAny<object>(), It.IsAny<object>()))
			.Exactly(3);
		await That(sut.Mock.VerifyGeneric.Four(Match.AnyParameters())).Exactly(3);
	}

	[Test]
	public async Task SetupGeneric_OnlyOnce_ShouldKeepItsOwnSetupType()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		IGenericMethodSetup<object?> throws = sut.Mock.SetupGeneric.Plain(It.IsAny<string>())
			.Throws<InvalidOperationException>()
			.OnlyOnce();
		IGenericMethodSetup<object?> callbacks = sut.Mock.SetupGeneric.Plain(It.IsAny<int>())
			.Do(() => received.Add("plain"))
			.When(_ => true)
			.OnlyOnce();
		IGenericMethodSetup none = sut.Mock.SetupGeneric.Create()
			.Do(() => received.Add("create"))
			.OnlyOnce();
		IGenericMethodSetup<object?, object?, object?, object?, object?, object?> six = sut.Mock.SetupGeneric.Six(
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
			.Do(() => received.Add("six"))
			.OnlyOnce();
		IGenericMethodSetup<object?, object?, object?, object?, object?, object?> sixThrows = sut.Mock.SetupGeneric.Six(
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>())
			.Throws<InvalidOperationException>()
			.OnlyOnce();

		void Act() => sut.Plain("a");
		void ActSix() => sut.Six("a", "a", "a", "a", "a", "a");
		await That(Act).Throws<InvalidOperationException>();
		await That(Act).DoesNotThrow();
		await That(ActSix).Throws<InvalidOperationException>();
		await That(ActSix).DoesNotThrow();
		sut.Plain(1);
		sut.Plain(2);
		sut.Create<object>();
		sut.Create<object>();
		sut.Six(1, 1, 1, 1, 1, 1);
		sut.Six(1, 1, 1, 1, 1, 1);

		await That(received).IsEqualTo(["plain", "create", "six",]);
		await That(new object[] { throws, callbacks, none, six, sixThrows, }).All().AreNotNull();
	}

	[Test]
	public async Task SetupGeneric_ShouldKeepItsOwnSetupTypeThroughTheBuilders()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		IGenericMethodSetup<object?> callbacks = sut.Mock.SetupGeneric.Plain(It.IsAny<string>())
			.Do(() => received.Add("first"))
			.InParallel()
			.When(_ => true)
			.For(2)
			.Only(2);
		IGenericMethodSetup<object?> throws = callbacks
			.Throws<InvalidOperationException>()
			.When(_ => true)
			.For(1)
			.Only(1);
		IGenericMethodSetup<object?, int, int, int, string> five = sut.Mock.SetupGeneric.Five(
				It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())
			.Do((first, _, _, _, _) => received.Add($"five {first}"))
			.Only(1)
			.DoesNotThrow();
		IGenericMethodSetup none = sut.Mock.SetupGeneric.Create()
			.Do(count => received.Add($"create {count}"))
			.When(_ => true)
			.Only(1);

		void Act() => sut.Plain("a");
		await That(Act).Throws<InvalidOperationException>();
		sut.Plain("b");
		sut.Five("x", 1, 2, 3, "y");
		sut.Create<object>();

		await That(received).IsEqualTo(["first", "first", "five x", "create 0",]);
		await That(throws).IsSameAs(callbacks);
		await That(sut.Mock.VerifySetup(five)).Once();
		await That(sut.Mock.VerifySetup(none)).Once();
	}

	[Test]
	public async Task WithMoreThanFourParameters_ShouldSetUpAndVerifyEveryTypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IGenericMethodSetup<object?, int, int, int, string> five = sut.Mock.SetupGeneric.Five(
			It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.Is("x"));
		five.Throws<InvalidOperationException>();
		sut.Mock.SetupGeneric.Six(Match.AnyParameters()).Throws<TimeoutException>();

		void ActFive() => sut.Five("a", 1, 2, 3, "x");
		void ActSix() => sut.Six(1, 2, 3, 4, 5, 6);
		int result = sut.Five(1, 1, 2, 3, "x");

		await That(ActFive).Throws<InvalidOperationException>();
		await That(ActSix).Throws<TimeoutException>();
		await That(result).IsEqualTo(0);
		await That(sut.Mock.VerifySetup(five)).Once();
		await That(sut.Mock.VerifyGeneric.Five(It.IsAny<object>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
			It.Is("x"))).Twice();
		await That(sut.Mock.VerifyGeneric.Six(It.IsAny<object>(), It.IsAny<object>(), It.IsAny<object>(),
			It.IsAny<object>(), It.IsAny<object>(), It.Satisfies<object>(value => value is 6))).Once();
	}

	[Test]
	public async Task VerifyGeneric_WithSeveralParameters_WhenVerificationFails_ShouldDescribeTheMatchers()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

		void Act()
			=> sut.Mock.VerifyGeneric.Pair(It.IsAny<string>(), It.Is("a")).Once();

		await That(Act).Throws<MockVerificationException>()
			.WithMessage("Expected that mock invoked method Pair<TKey, TValue>(It.IsAny<string>(), \"a\") exactly once, but it never did.");
	}

	[Test]
	public async Task WithParametersNamedLikeGeneratedLocals_ShouldMatchEachParameter()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Collide(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<object>()).Do(() => count++);

		sut.Collide("a", "b", "c");
		sut.Collide(1, 2, 3);

		await That(count).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Collide(It.IsAny<object>(), It.IsAny<object>(), It.IsAny<object>())).Twice();
	}

	[Test]
	public async Task WithOverloadsThatDifferInTheNumberOfTypeParameters_ShouldTellThemApart()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IGenericMethodSetup<object?> one = sut.Mock.SetupGeneric.Arity(It.IsAny<object>());
		IVoidMethodSetupWithCallback<int> two = sut.Mock.SetupGeneric.Arity(It.IsAny<int>());

		sut.Arity<string, string>(5);

		await That(sut.Mock.VerifyGeneric.Arity(It.IsAny<object>())).Never()
			.Because("the call has two type arguments, unlike the overload with one type parameter");
		await That(sut.Mock.VerifyGeneric.Arity(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifySetup(one)).Never();
		await That(sut.Mock.VerifySetup(two)).Once();
	}

	[Test]
	public async Task WithOverloadsThatDifferInANullableValueType_ShouldVerifyEachOverload()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

		sut.Nullable<string>(1);
		sut.Nullable<string>((int?)null);

		await That(sut.Mock.VerifyGeneric.Nullable(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifyGeneric.Nullable(It.Is<int?>(null))).Once();
	}

	[Test]
	public async Task WithASingleParameter_ShouldTakeNullAsTheMatcherOfANullArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Plain(null).Do(() => count++);

		sut.Plain<string?>(null);
		sut.Plain("a");

		await That(count).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Plain(null)).Once();
	}

	[Test]
	public async Task WithSeveralTypeDependentParameters_ShouldTakeMatchersOfDifferentTypesAndNull()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.SetupGeneric.Pair(It.IsAny<int>(), null).Do(() => received.Add("int and null"));
		sut.Mock.SetupGeneric.Pair(It.IsAny<string>(), It.IsAny<long>()).Do(() => received.Add("string and long"));

		sut.Pair<int, string?>(1, null);
		sut.Pair(1, "a");
		sut.Pair("a", 2L);
		sut.Pair("a", 2);

		await That(received).IsEqualTo(["int and null", "string and long",]);
		await That(sut.Mock.VerifyGeneric.Pair(It.IsAny<int>(), null)).Once();
		await That(sut.Mock.VerifyGeneric.Pair(It.IsAny<string>(), It.IsAny<int>())).Once();
		await That(sut.Mock.VerifyGeneric.Pair(null, null)).Never();
	}

	[Test]
	public async Task WithAMatcherOfADerivedType_ShouldBindToTheOverloadWhoseParameterDependsOnATypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.SetupGeneric.Described(It.IsAny<ArgumentException>()).Do(() => received.Add("state"));
		sut.Mock.SetupGeneric.Described(It.IsAny<Exception>()).Do(() => received.Add("error"));

		sut.Described(new ArgumentException("a"));
		sut.Described<int>(new ArgumentException("b"));

		await That(received).IsEqualTo(["state", "error",]);
		await That(sut.Mock.VerifyGeneric.Described(It.IsAny<ArgumentException>())).Once();
		await That(sut.Mock.VerifyGeneric.Described(It.IsAny<Exception>())).Once();
	}

	[Test]
	public async Task WithAMatcherOfAnImplementingType_ShouldBindToTheOverloadWhoseParameterDependsOnATypeArgument()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Listed(It.IsAny<List<int>>()).Do(() => count++);

		sut.Listed(new List<int> { 1, });
		sut.Listed<string>(new List<int> { 1, });

		await That(count).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Listed(It.IsAny<List<int>>())).Once();
	}

	[Test]
	public async Task WithOverloadsThatDifferInANullableValueType_ShouldTellThemApart()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IVoidMethodSetupWithCallback<int?> nullable = sut.Mock.SetupGeneric.Nullable(It.IsAny<int?>());

		sut.Nullable<string>(1);

		await That(sut.Mock.VerifyGeneric.Nullable(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifyGeneric.Nullable(It.IsAny<int?>())).Never()
			.Because("the call is one of the overload with an int");
		await That(sut.Mock.VerifySetup(nullable)).Never();
		await That(sut.Mock.VerifyThatAllSetupsAreUsed()).IsFalse();
	}

	[Test]
	public async Task WithOverloadsOfAsManyTypeParametersAndParameters_ShouldTellThemApart()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IGenericMethodSetup<object?> ofTypeArgument = sut.Mock.SetupGeneric.SameShape(It.IsAny<object>());
		IVoidMethodSetupWithCallback<int> ofInt = sut.Mock.SetupGeneric.SameShape(It.IsAny<int>());

		sut.SameShape<string>(5);

		await That(sut.Mock.VerifyGeneric.SameShape(It.IsAny<object>())).Never()
			.Because("the parameter of the call is an int, not the type argument");
		await That(sut.Mock.VerifyGeneric.SameShape(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifySetup(ofTypeArgument)).Never();
		await That(sut.Mock.VerifySetup(ofInt)).Once();

		sut.SameShape("a");

		await That(sut.Mock.VerifyGeneric.SameShape(It.IsAny<object>())).Once();
		await That(sut.Mock.VerifyGeneric.SameShape(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifySetup(ofTypeArgument)).Once();
	}

	[Test]
	public async Task WithOverloadsOfAsManyTypeParametersAndParameters_WhenTheTypeArgumentIsAnonymous_ShouldCountTheCall()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		IGenericMethodSetup<object?> setup = sut.Mock.SetupGeneric.SameShape(It.IsAny<object>());

		sut.SameShape(new { Value = 1, });

		await That(sut.Mock.VerifyGeneric.SameShape(It.IsAny<object>())).Once()
			.Because("the name of an anonymous type contains a '<'");
		await That(sut.Mock.VerifySetup(setup)).Once();
	}

	[Test]
	public async Task WithOverloadsThatDifferInANullableTypeArgument_ShouldTellThemApart()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

		sut.NullableStruct<long>(5);

		await That(sut.Mock.VerifyGeneric.NullableStruct(It.IsAny<object>())).Never()
			.Because("the parameter of the call is an int, not a nullable type argument");
		await That(sut.Mock.VerifyGeneric.NullableStruct(It.IsAny<int>())).Once();

		sut.NullableStruct<long>(null);
		sut.NullableStruct<int>((int?)5);

		await That(sut.Mock.VerifyGeneric.NullableStruct(It.IsAny<object>())).Twice();
		await That(sut.Mock.VerifyGeneric.NullableStruct(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task WithOverloadWithoutASetupForAnyTypeArgument_ShouldNotCountItsCalls()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Mock.SetupGeneric.WithParams(Match.AnyParameters());

		sut.WithParams(1, 2, 3);

		await That(sut.Mock.VerifyGeneric.WithParams(Match.AnyParameters())).Never()
			.Because("the call is one of the overload with params, which has no setup for any type argument");
		await That(sut.Mock.VerifyGeneric.WithParams(It.IsAny<object>())).Never();
		await That(sut.Mock.VerifyThatAllSetupsAreUsed()).IsFalse();

		sut.WithParams(1);

		await That(sut.Mock.VerifyGeneric.WithParams(Match.AnyParameters())).Once();
		await That(sut.Mock.VerifyGeneric.WithParams(It.IsAny<int>())).Once();
		await That(sut.Mock.VerifyThatAllSetupsAreUsed()).IsTrue();
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatShareItsSignature_WhenNoSetupMatches_ShouldCheckTheMatchersOnce()
	{
		IAnyTypeSender sut = IAnyTypeSender.CreateMock();
		int count = 0;
		sut.Mock.SetupGeneric.Send(It.Satisfies<object>(_ =>
		{
			count++;
			return false;
		}), It.IsAny<CancellationToken>());

		await sut.Send(new IntRequest());

		await That(count).IsEqualTo(1)
			.Because("the setup is registered for each overload, but is the same setup");
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatShareItsSignature_ShouldSetUpAndVerifyThemTogether()
	{
		IAnyTypeSender sut = IAnyTypeSender.CreateMock();
		IGenericMethodSetup<object?, CancellationToken> setup = sut.Mock.SetupGeneric
			.Send(It.IsAny<IntRequest>(), It.IsAny<CancellationToken>());
		setup.Throws<TimeoutException>();

		Task ActResponse() => sut.Send<int>(new IntRequest());
		Task ActRequest() => sut.Send(new IntRequest());
		await sut.Send(new StringRequest());

		await That(ActResponse).Throws<TimeoutException>();
		await That(ActRequest).Throws<TimeoutException>()
			.Because("one setup matches the calls of every overload that shares its signature on the facade");
		await That(sut.Mock.VerifyGeneric.Send(Match.AnyParameters())).Exactly(3);
		await That(sut.Mock.VerifyGeneric.Send(It.IsAny<IntRequest>(), It.IsAny<CancellationToken>())).Twice();
		await That(sut.Mock.VerifySetup(setup)).Twice();
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatShareItsSignature_WhenInAnotherScenario_ShouldStillLetTheLatestSetupWin()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.SetupGeneric.Overloaded(Match.AnyParameters()).Do(() => received.Add("any"));
		sut.Mock.Setup.Overloaded<int>(It.IsAny<object>()).Do(() => received.Add("specific of the second"));
		sut.Mock.Setup.Overloaded<int>(It.IsAny<int>()).Do(() => received.Add("specific of the first"));
		sut.Mock.TransitionTo("other");

		sut.Overloaded<int>((object)"a");
		sut.Overloaded<int>(1);

		await That(received).IsEqualTo(["specific of the second", "specific of the first",])
			.Because("a scenario without setups falls back to the default scope, where the latest matching setup wins");
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatShareItsSignature_ShouldCountAsUsedByACallOfAnyOfThem()
	{
		IAnyTypeSender sut = IAnyTypeSender.CreateMock();
		sut.Mock.SetupGeneric.Send(Match.AnyParameters());

		bool beforeCall = sut.Mock.VerifyThatAllSetupsAreUsed();
		await sut.Send(new StringRequest());
		bool afterCall = sut.Mock.VerifyThatAllSetupsAreUsed();

		await That(beforeCall).IsFalse();
		await That(afterCall).IsTrue();
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatShareItsSignature_WhenDefinedInAScenario_ShouldApplyToAllOfThem()
	{
		IAnyTypeSender sut = IAnyTypeSender.CreateMock();
		sut.Mock.InScenario("special").SetupGeneric.Send(Match.AnyParameters()).Throws<TimeoutException>();
		sut.Mock.TransitionTo("special");

		Task ActResponse() => sut.Send<int>(new IntRequest());
		Task ActRequest() => sut.Send(new IntRequest());

		await That(ActResponse).Throws<TimeoutException>();
		await That(ActRequest).Throws<TimeoutException>();
	}

	[Test]
	public async Task SetupGeneric_WithOverloadsThatShareItsSignature_WhenDefinedLater_ShouldNotWinOverASetupOfEachOverload()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.Setup.Overloaded<int>(It.IsAny<int>()).Do(() => received.Add("specific of the first"));
		sut.Mock.Setup.Overloaded<int>(It.IsAny<object>()).Do(() => received.Add("specific of the second"));
		sut.Mock.SetupGeneric.Overloaded(Match.AnyParameters()).Do(() => received.Add("any"));

		sut.Overloaded<int>(1);
		sut.Overloaded<int>((object)"a");

		await That(received).IsEqualTo(["specific of the first", "specific of the second",])
			.Because("a setup of the type argument wins over a setup for any type argument, for every overload that shares the signature on the facade");
	}

	[Test]
	public async Task Implementing_WithAnotherNameForTheTypeParameter_ShouldApplyTheSetup()
	{
		GenericMethodAnyTypeArgumentImplementor sut = GenericMethodAnyTypeArgumentImplementor.CreateMock()
			.Implementing<IGenericMethodAnyTypeArgumentImplemented>();
		sut.Mock.As<IGenericMethodAnyTypeArgumentImplemented>().SetupGeneric.Generic(Match.AnyParameters())
			.Throws<InvalidOperationException>();

		void Act() => ((IGenericMethodAnyTypeArgumentImplemented)sut).Generic(1);

		await That(Act).Throws<InvalidOperationException>()
			.Because("the name of a setup for any type argument does not depend on the names of the type parameters");
	}

	[Test]
	public async Task SetupProtectedGeneric_ShouldSetUpAndVerifyEveryTypeArgument()
	{
		GenericMethodAnyTypeArgumentBase sut = GenericMethodAnyTypeArgumentBase.CreateMock();
		sut.Mock.SetupProtectedGeneric.Protected(It.IsAny<string>()).Throws<InvalidOperationException>();

		void Act() => sut.CallProtected("a");
		int result = sut.CallProtected(1);

		await That(Act).Throws<InvalidOperationException>();
		await That(result).IsEqualTo(42);
		await That(sut.Mock.VerifyProtectedGeneric.Protected(Match.AnyParameters())).Twice();
		await That(sut.Mock.VerifyProtectedGeneric.Protected(It.IsAny<string>())).Once();
	}

	[Test]
	public async Task SetupGeneric_WhenDefinedInAScenario_ShouldOnlyApplyInThatScenario()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		List<string> received = [];
		sut.Mock.InScenario("special").SetupGeneric.Plain(Match.AnyParameters()).Do(() => received.Add("special"));
		sut.Mock.SetupGeneric.Plain(Match.AnyParameters()).Do(() => received.Add("default"));

		sut.Plain("a");
		sut.Mock.TransitionTo("special");
		sut.Plain(1);

		await That(received).IsEqualTo(["default", "special",]);
	}

	[Test]
	public async Task SetupProtectedGeneric_WithoutPublicGenericMethods_ShouldSetUpAndVerifyEveryTypeArgument()
	{
		GenericMethodAnyTypeArgumentProtectedOnly sut = GenericMethodAnyTypeArgumentProtectedOnly.CreateMock();
		sut.Mock.SetupProtectedGeneric.Protected(It.IsAny<string>()).Throws<InvalidOperationException>();

		void Act() => sut.CallProtected("a");

		await That(Act).Throws<InvalidOperationException>();
		await That(sut.Mock.VerifyProtectedGeneric.Protected(It.IsAny<string>())).Once();
	}

	[Test]
	public async Task SetupProtectedGeneric_WhenDefinedInAScenario_ShouldOnlyApplyInThatScenario()
	{
		GenericMethodAnyTypeArgumentBase sut = GenericMethodAnyTypeArgumentBase.CreateMock();
		sut.Mock.InScenario("special").SetupProtectedGeneric.Protected(Match.AnyParameters())
			.Throws<InvalidOperationException>();

		int result = sut.CallProtected("a");
		sut.Mock.TransitionTo("special");
		void Act() => sut.CallProtected("a");

		await That(result).IsEqualTo(42);
		await That(Act).Throws<InvalidOperationException>();
	}

	[Test]
	public async Task VerifyGeneric_WithMonitor_ShouldOnlyCountTheMonitoredCalls()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		global::Mockolate.Monitor.MockMonitor<global::Mockolate.Mock.IMockVerifyForIGenericMethodAnyTypeArgument> monitor =
			sut.Mock.Monitor();

		sut.Plain("a");
		using (monitor.Run())
		{
			sut.Plain("b");
			sut.Plain(1);
		}

		await That(monitor.VerifyGeneric.Plain(Match.AnyParameters())).Twice();
		await That(monitor.VerifyGeneric.Plain(It.IsAny<string>())).Once();
	}

	[Test]
	public async Task VerifyGeneric_WhenVerificationFails_ShouldDescribeTheMatcher()
	{
		IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
		sut.Plain(1);

		void Act()
			=> sut.Mock.VerifyGeneric.Plain(It.IsAny<string>()).Once();

		await That(Act).Throws<MockVerificationException>()
			.WithMessage("Expected that mock invoked method Plain<T>(It.IsAny<string>()) exactly once, but it never did.");
	}

	private sealed class IntRequest : IAnyTypeRequest<int>;

	private sealed class StringRequest : IAnyTypeRequest<string>;
}

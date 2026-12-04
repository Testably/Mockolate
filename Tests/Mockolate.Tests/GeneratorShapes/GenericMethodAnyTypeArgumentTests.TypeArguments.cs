using System;
using System.Collections.Generic;
using Mockolate.Parameters;
using Mockolate.Setup;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class GenericMethodAnyTypeArgumentTests
{
	public sealed class TypeArgumentTests
	{
		[Test]
		public async Task WithANegativeMatcher_ShouldOnlyMatchTheTypeArgumentOfTheMatcher()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			List<object?> received = [];
			sut.Mock.SetupGeneric.Plain(It.IsNot("a")).Do(value => received.Add(value));

			sut.Plain("a");
			sut.Plain("b");
			sut.Plain<object>("c");
			sut.Plain(1);
			sut.Plain<string?>(null);

			await That(received).IsEqualTo(["b", null,])
				.Because("a negative matcher of string does not match the calls with another type argument");
			await That(sut.Mock.VerifyGeneric.Plain(It.IsNot("a"))).Twice();
			await That(sut.Mock.VerifyGeneric.Plain(It.IsNotNull<string>())).Twice();
		}

		[Test]
		public async Task WithAMatcherOfABaseTypeOrInterface_ShouldMatchTheTypeArgumentsThatConvertToIt()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

			sut.Plain(new ArgumentException("a"));
			sut.Plain<Exception>(new ArgumentException("b"));
			sut.Plain<object>(new ArgumentException("c"));
			sut.Plain(1);
			sut.Plain("a");

			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<Exception>())).Twice();
			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<ArgumentException>())).Once();
			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<IComparable>())).Twice()
				.Because("int and string implement IComparable");
			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<ValueType>())).Once();
			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<object>())).Exactly(5);
		}

		[Test]
		public async Task WithNull_ShouldMatchANullArgumentOfEveryTypeArgument()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			sut.Mock.SetupGeneric.Plain(null).Do(() => count++);

			sut.Plain<string?>(null);
			sut.Plain<object?>(null);
			sut.Plain<int?>(null);
			sut.Plain("a");

			await That(count).IsEqualTo(3);
			await That(sut.Mock.VerifyGeneric.Plain(null)).Exactly(3);
			await That(sut.Mock.VerifyGeneric.Plain(It.IsNull<string>())).Once();
			await That(sut.Mock.VerifyGeneric.Plain(It.IsNull<int?>())).Once();
		}

		[Test]
		public async Task WithAMatcherOfANullableValueType_ShouldMatchTheTypeArgumentsThatConvertToIt()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

			sut.Plain(1);
			sut.Plain<int?>(2);
			sut.Plain<int?>(null);

			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<int>())).Once()
				.Because("int? does not convert to int");
			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<int?>())).Exactly(3)
				.Because("int converts to int?");
		}

		[Test]
		public async Task WithAMatcherOfAReferenceType_ShouldMatchANullableValueTypeThatIsBoxedToIt()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();

			sut.Plain<int?>(1);
			sut.Plain<long?>(2);

			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<IComparable>())).Twice();
			await That(sut.Mock.VerifyGeneric.Plain(It.IsAny<ValueType>())).Twice();
		}

		[Test]
		public async Task WithAParameterOfANullableTypeParameter_ShouldMatchLikeTheTypeParameter()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			List<object?> received = [];
			sut.Mock.SetupGeneric.Maybe(It.IsAny<string>()).Do(value => received.Add(value));

			sut.Maybe("a");
			sut.Maybe<string>(null);
			sut.Maybe<object>("b");
			sut.Maybe(1);

			await That(received).IsEqualTo(["a", null,]);
			await That(sut.Mock.VerifyGeneric.Maybe(It.IsAny<string>())).Twice();
			await That(sut.Mock.VerifyGeneric.Maybe(It.IsAny<int>())).Once();
		}

		[Test]
		public async Task WithANullableValueTypeOfATypeParameter_ShouldMatchAMatcherOfTheTypeArgument()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			List<object?> received = [];
			sut.Mock.SetupGeneric.NullableOnly(It.IsAny<int>()).Do(value => received.Add(value));

			sut.NullableOnly<int>(1);
			sut.NullableOnly<int>(null);
			sut.NullableOnly<long>(2);

			await That(received).IsEqualTo([1,])
				.Because("the parameter is an int?, whose values int matches, but a matcher of int does not match null");
			await That(sut.Mock.VerifyGeneric.NullableOnly(It.IsAny<int?>())).Twice();
			await That(sut.Mock.VerifyGeneric.NullableOnly(It.IsNull<int?>())).Once();
			await That(sut.Mock.VerifyGeneric.NullableOnly(It.IsAny<long>())).Once();
			await That(sut.Mock.VerifyGeneric.NullableOnly(It.IsAny<object>())).Exactly(3);
		}

		[Test]
		public async Task WithANullableValueTypeOfATypeParameterAndAnOverload_ShouldMatchAMatcherOfTheNullableType()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			List<object?> received = [];
			sut.Mock.SetupGeneric.NullableStruct(It.IsAny<int?>()).Do(value => received.Add(value));

			sut.NullableStruct<int>((int?)1);
			sut.NullableStruct<int>((int?)null);
			sut.NullableStruct<long>((long?)2);
			sut.NullableStruct<long>(3);

			await That(received).IsEqualTo([1, null,])
				.Because("a matcher of int binds to the overload with an int parameter");
			await That(sut.Mock.VerifyGeneric.NullableStruct(It.IsAny<long?>())).Once();
			await That(sut.Mock.VerifyGeneric.NullableStruct(It.IsAny<int>())).Once();
		}

		[Test]
		public async Task WithAParameterThatPartlyDependsOnATypeArgument_ShouldMatchAMatcherOfADerivedType()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			sut.Mock.SetupGeneric.Send(It.IsAny<IntRequest>()).Do(() => count++);

			_ = sut.Send(new IntRequest());
			_ = sut.Send(new StringRequest());
			_ = sut.Send<int>(new OtherIntRequest());

			await That(count).IsEqualTo(1)
				.Because("IntRequest implements IAnyTypeRequest<int>, and the value of the other call is no IntRequest");
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<IAnyTypeRequest<int>>())).Twice();
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<StringRequest>())).Once();
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<object>())).Exactly(3);
		}

		[Test]
		public async Task WithAParameterThatPartlyDependsOnATypeArgument_ShouldAlsoMatchAnotherTypeArgumentThroughVariance()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			sut.Mock.SetupGeneric.Enumerated(It.IsAny<List<string>>()).Do(() => count++);

			sut.Enumerated(new List<string> { "a", });
			sut.Enumerated<object>(new List<string> { "b", });
			sut.Enumerated(new[] { "c", });

			await That(count).IsEqualTo(2)
				.Because("List<string> also converts to IEnumerable<object> through variance, and the array is no List<string>");
			await That(sut.Mock.VerifyGeneric.Enumerated(It.IsAny<List<string>>())).Twice();
			await That(sut.Mock.VerifyGeneric.Enumerated(It.IsAny<IEnumerable<string>>())).Exactly(3);
			await That(sut.Mock.VerifyGeneric.Enumerated(It.IsAny<IEnumerable<object>>())).Exactly(3)
				.Because("IEnumerable<string> converts to IEnumerable<object>");
			await That(sut.Mock.VerifyGeneric.Enumerated(It.IsAny<string[]>())).Once();
		}

		[Test]
		public async Task WithAMatcherOfTheNonGenericInterface_ShouldUseTheTypeOfTheMatcher()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			IParameter matcher = It.IsAny<string>();
			sut.Mock.SetupGeneric.Plain(matcher).Do(() => count++);

			sut.Plain("a");
			sut.Plain<object>("b");

			await That(count).IsEqualTo(1);
			await That(sut.Mock.VerifyGeneric.Plain(matcher)).Once();
		}

		[Test]
		public async Task WithSeveralParameters_ShouldMatchTheTypeArgumentOfEachMatcher()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			List<string> received = [];
			sut.Mock.SetupGeneric.Pair(It.IsAny<string>(), It.IsAny<object>()).Do((key, value) => received.Add($"{key}={value}"));

			sut.Pair("a", 1);
			sut.Pair<object, int>("b", 2);
			sut.Pair<string, object>("c", "d");

			await That(received).IsEqualTo(["a=1", "c=d",]);
			await That(sut.Mock.VerifyGeneric.Pair(It.IsAny<object>(), It.IsAny<int>())).Twice();
		}

		[Test]
		public async Task WithMoreThanFourParameters_ShouldMatchTheTypeArgumentOfTheMatcher()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			sut.Mock.SetupGeneric.Six(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<object>(), It.IsAny<object>(),
				It.IsAny<object>(), It.IsAny<object>()).Do(() => count++);
			IVoidMethodSetupWithCallback<object?, object?, object?, object?, object?, object?> setup =
				sut.Mock.SetupGeneric.Six(It.IsAny<int>(), It.IsAny<object>(), It.IsAny<object>(), It.IsAny<object>(),
					It.IsAny<object>(), It.IsAny<object>());

			sut.Six("a", "b", "c", "d", "e", "f");
			sut.Six<object>("a", "b", "c", "d", "e", "f");

			await That(count).IsEqualTo(1);
			await That(sut.Mock.VerifyGeneric.Six(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Once();
			await That(sut.Mock.VerifySetup(setup)).Never();
		}

		[Test]
		public async Task WithOverloadsOfATypeParameterAndAPartlyDependentType_ShouldApplyTheRuleOfTheCalledOverload_TypeParameterFirst()
		{
			IAnyTypeCommandSenderTypeParameterFirst sut = IAnyTypeCommandSenderTypeParameterFirst.CreateMock();
			List<string> received = [];
			sut.Mock.SetupGeneric.Send(It.IsAny<IntRequest>()).Do(() => received.Add("request"));
			sut.Mock.SetupGeneric.Send(It.IsAny<DerivedCommand>()).Do(() => received.Add("command"));

			sut.Send(new IntRequest());
			sut.Send<BaseCommand>(new DerivedCommand());
			sut.Send(new DerivedCommand());

			await That(received).IsEqualTo(["request", "command",])
				.Because("IntRequest fixes the type argument of IAnyTypeRequest<T>, but a DerivedCommand matcher does not match TRequest = BaseCommand");
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<IntRequest>())).Once();
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<DerivedCommand>())).Once();
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<BaseCommand>())).Twice();
		}

		[Test]
		public async Task WithOverloadsOfATypeParameterAndAPartlyDependentType_ShouldApplyTheRuleOfTheCalledOverload_RequestFirst()
		{
			IAnyTypeCommandSenderRequestFirst sut = IAnyTypeCommandSenderRequestFirst.CreateMock();
			List<string> received = [];
			IGenericMethodSetup<object?> request = sut.Mock.SetupGeneric.Send(It.IsAny<IntRequest>()).Do(() => received.Add("request"));
			IGenericMethodSetup<object?> command = sut.Mock.SetupGeneric.Send(It.IsAny<DerivedCommand>()).Do(() => received.Add("command"));

			sut.Send(new IntRequest());
			sut.Send<BaseCommand>(new DerivedCommand());
			sut.Send(new DerivedCommand());

			await That(received).IsEqualTo(["request", "command",])
				.Because("IntRequest fixes the type argument of IAnyTypeRequest<T>, but a DerivedCommand matcher does not match TRequest = BaseCommand");
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<IntRequest>())).Once();
			await That(sut.Mock.VerifyGeneric.Send(It.IsAny<DerivedCommand>())).Once();
			await That(sut.Mock.VerifySetup(request)).Once();
			await That(sut.Mock.VerifySetup(command)).Once();
		}

		[Test]
		public async Task WithOverloadsWhoseParameterDependsOnATypeArgumentInOnlyOne_ShouldOnlyCheckTheValueOfTheOther_TypeParameterFirst()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			IGenericMethodSetup<object?> setup = sut.Mock.SetupGeneric.Overloaded(It.IsAny<string>()).Do(() => count++);

			sut.Overloaded<int>((object)"x");
			sut.Overloaded<object>("y");
			sut.Overloaded("z");
			sut.Overloaded<object>(1);

			await That(count).IsEqualTo(3)
				.Because("the parameter of Overloaded<T>(object), which C# also chooses for Overloaded<object>(…), does not depend on the type argument, so only its value is checked");
			await That(sut.Mock.VerifyGeneric.Overloaded(It.IsAny<string>())).Exactly(3);
			await That(sut.Mock.VerifySetup(setup)).Exactly(3);
			await That(sut.Mock.VerifyGeneric.Overloaded(It.IsAny<int>())).Once();
		}

		[Test]
		public async Task WithOverloadsWhoseParameterDependsOnATypeArgumentInOnlyOne_ShouldOnlyCheckTheValueOfTheOther_IndependentFirst()
		{
			IAnyTypeOverloadedIndependentFirst sut = IAnyTypeOverloadedIndependentFirst.CreateMock();
			int count = 0;
			IGenericMethodSetup<object?> setup = sut.Mock.SetupGeneric.Overloaded(It.IsAny<string>()).Do(() => count++);

			sut.Overloaded<int>((object)"x");
			sut.Overloaded<object>((object)"y");
			sut.Overloaded("z");
			sut.Overloaded<object>(1);

			await That(count).IsEqualTo(3)
				.Because("the parameter of Overloaded<T>(object), which C# also chooses for Overloaded<object>(…), does not depend on the type argument, so only its value is checked");
			await That(sut.Mock.VerifyGeneric.Overloaded(It.IsAny<string>())).Exactly(3);
			await That(sut.Mock.VerifySetup(setup)).Exactly(3);
			await That(sut.Mock.VerifyGeneric.Overloaded(It.IsAny<int>())).Once();
		}

		[Test]
		public async Task WithOverloadsWhoseParameterDependsOnATypeArgumentInOnlyOne_WhenTheOtherIsCalledWithObject_ShouldAgreeWithTheRecordedCall_TypeParameterFirst()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			IGenericMethodSetup<object?> setup = sut.Mock.SetupGeneric.Overloaded(It.IsAny<string>()).Do(() => count++);

			CallOverloaded(sut, (object)"x");
			CallOverloaded(sut, (object)1);

			await That(count).IsEqualTo(1)
				.Because("the recorded call looks like one of Overloaded<T>(object), whose value is checked");
			await That(sut.Mock.VerifyGeneric.Overloaded(It.IsAny<string>())).Once();
			await That(sut.Mock.VerifySetup(setup)).Once();

			static void CallOverloaded<TValue>(IGenericMethodAnyTypeArgument mock, TValue value)
				=> mock.Overloaded<TValue>(value);
		}

		[Test]
		public async Task WithOverloadsWhoseParameterDependsOnATypeArgumentInOnlyOne_WhenTheOtherIsCalledWithObject_ShouldAgreeWithTheRecordedCall_IndependentFirst()
		{
			IAnyTypeOverloadedIndependentFirst sut = IAnyTypeOverloadedIndependentFirst.CreateMock();
			int count = 0;
			IGenericMethodSetup<object?> setup = sut.Mock.SetupGeneric.Overloaded(It.IsAny<string>()).Do(() => count++);

			CallOverloaded(sut, (object)"x");
			CallOverloaded(sut, (object)1);

			await That(count).IsEqualTo(1)
				.Because("the recorded call looks like one of Overloaded<T>(object), whose value is checked");
			await That(sut.Mock.VerifyGeneric.Overloaded(It.IsAny<string>())).Once();
			await That(sut.Mock.VerifySetup(setup)).Once();

			static void CallOverloaded<TValue>(IAnyTypeOverloadedIndependentFirst mock, TValue value)
				=> mock.Overloaded<TValue>(value);
		}

		[Test]
		public async Task WithOverloadsRecognizedByADifferentNumberOfParameters_ShouldApplyTheRuleOfTheCalledOverload_EnumerableFirst()
		{
			IAnyTypeAddEnumerableFirst sut = IAnyTypeAddEnumerableFirst.CreateMock();
			List<string> received = [];
			IGenericMethodSetup<string, object?> strings = sut.Mock.SetupGeneric.Add(It.IsAny<string>(), It.IsAny<string>())
				.Do(() => received.Add("string"));
			IGenericMethodSetup<string, object?> ints = sut.Mock.SetupGeneric.Add(It.IsAny<string>(), It.IsAny<int>())
				.Do(() => received.Add("int"));
			IGenericMethodSetup<string, object?> lists = sut.Mock.SetupGeneric.Add(It.IsAny<string>(), It.IsAny<List<int>>())
				.Do(() => received.Add("list"));

			sut.Add<IComparable>("k", "x");
			sut.Add<int?>("k", 5);
			sut.Add("k", new List<int> { 1, });
			sut.Add<int>("k", new List<int> { 2, });
			sut.Add("k", "y");

			await That(received).IsEqualTo(["list", "list", "string",])
				.Because("the value parameter is a type parameter in Add<T>(string, T), so neither IComparable nor int? match, but only partly depends on it in Add<T>(string, IEnumerable<T>)");
			await That(sut.Mock.VerifySetup(strings)).Once();
			await That(sut.Mock.VerifySetup(ints)).Never();
			await That(sut.Mock.VerifySetup(lists)).Twice();
			await That(sut.Mock.VerifyGeneric.Add(It.IsAny<string>(), It.IsAny<string>())).Once();
			await That(sut.Mock.VerifyGeneric.Add(It.IsAny<string>(), It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithOverloadsRecognizedByADifferentNumberOfParameters_ShouldApplyTheRuleOfTheCalledOverload_TypeParameterFirst()
		{
			IAnyTypeAddTypeParameterFirst sut = IAnyTypeAddTypeParameterFirst.CreateMock();
			List<string> received = [];
			IGenericMethodSetup<string, object?> strings = sut.Mock.SetupGeneric.Add(It.IsAny<string>(), It.IsAny<string>())
				.Do(() => received.Add("string"));
			IGenericMethodSetup<string, object?> ints = sut.Mock.SetupGeneric.Add(It.IsAny<string>(), It.IsAny<int>())
				.Do(() => received.Add("int"));
			IGenericMethodSetup<string, object?> lists = sut.Mock.SetupGeneric.Add(It.IsAny<string>(), It.IsAny<List<int>>())
				.Do(() => received.Add("list"));

			sut.Add<IComparable>("k", "x");
			sut.Add<int?>("k", 5);
			sut.Add("k", new List<int> { 1, });
			sut.Add<int>("k", new List<int> { 2, });
			sut.Add("k", "y");

			await That(received).IsEqualTo(["list", "list", "string",])
				.Because("the value parameter is a type parameter in Add<T>(string, T), so neither IComparable nor int? match, but only partly depends on it in Add<T>(string, IEnumerable<T>)");
			await That(sut.Mock.VerifySetup(strings)).Once();
			await That(sut.Mock.VerifySetup(ints)).Never();
			await That(sut.Mock.VerifySetup(lists)).Twice();
			await That(sut.Mock.VerifyGeneric.Add(It.IsAny<string>(), It.IsAny<string>())).Once();
			await That(sut.Mock.VerifyGeneric.Add(It.IsAny<string>(), It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithAMatcherOfSeveralCollectionTypes_ShouldMatchEveryTypeArgument()
		{
			IGenericMethodAnyTypeArgument sut = IGenericMethodAnyTypeArgument.CreateMock();
			int count = 0;
			sut.Mock.SetupGeneric.Plain(It.Contains(1)).Do(() => count++);

			sut.Plain(new List<int> { 1, });
			sut.Plain<object>(new[] { 1, });
			sut.Plain<IEnumerable<int>>(new[] { 2, });

			await That(count).IsEqualTo(2)
				.Because("It.Contains implements IParameter<T> for several collection types, so it checks the value for any type argument");
		}

		private class BaseCommand : IAnyTypeCommand, IAnyTypeRequest<string>;

		private sealed class DerivedCommand : BaseCommand;

		private sealed class OtherIntRequest : IAnyTypeRequest<int>;
	}
}

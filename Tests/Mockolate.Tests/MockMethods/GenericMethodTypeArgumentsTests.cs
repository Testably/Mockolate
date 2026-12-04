using System.Collections.Generic;
using System.Linq;
using Mockolate.Interactions;
using Mockolate.Verify;
using Mockolate.Tests.GeneratorCoverage;
#if NET9_0_OR_GREATER
using Packet = Mockolate.Tests.TestHelpers.RefStruct.Packet;
#endif

namespace Mockolate.Tests.MockMethods;

public sealed class GenericMethodTypeArgumentsTests
{
	[Test]
	public async Task GetTypeArguments_WithTypeArgument_ShouldReturnTheTypeArgument()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Accept<string>("a");

		MethodInvocation<string> invocation = SingleInteraction<MethodInvocation<string>>(sut);
		await That(invocation.GetTypeArguments()).IsEqualTo([typeof(string),]);
		await That(invocation.Name).IsEqualTo("global::Mockolate.Tests.MockMethods.GenericMethodTypeArgumentsTests.IGenericMethods.Accept<System.String>")
			.Because("the recorded name is unchanged");
	}

	[Test]
	public async Task GetTypeArguments_ShouldBeReadOnlyAndSharedByTheCallsOfTheSameClosedMethod()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Accept<string>("a");
		sut.Accept<string>("b");
		sut.Accept<int>(1);

		IReadOnlyList<Type>[] typeArguments = ((IMock)sut).MockRegistry.Interactions
			.OfType<IMethodInteraction>().Select(invocation => invocation.GetTypeArguments()).ToArray();
		await That(typeArguments[0]).IsSameAs(typeArguments[1])
			.Because("the type arguments are created once per closed method");
		await That(typeArguments[2]).IsEqualTo([typeof(int),]);
		await That(typeArguments[0] is Type[]).IsFalse().Because("the recorded type arguments cannot be changed");
	}

	[Test]
	public async Task GetTypeArguments_WithGenericTypeArgument_ShouldReturnTheClosedGenericType()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Accept<Dictionary<int, List<string>>>([]);

		await That(SingleInteraction<IMethodInteraction>(sut).GetTypeArguments())
			.IsEqualTo([typeof(Dictionary<int, List<string>>),]);
	}

	[Test]
	public async Task GetTypeArguments_WithTwoTypeArguments_ShouldReturnBothInOrder()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Two<string, int>("x", 2);

		await That(SingleInteraction<MethodInvocation<string, int>>(sut).GetTypeArguments())
			.IsEqualTo([typeof(string), typeof(int),]);
	}

	[Test]
	public async Task GetTypeArguments_WithoutParameters_ShouldReturnTheTypeArgument()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.NoArg<int>();

		await That(SingleInteraction<MethodInvocation>(sut).GetTypeArguments()).IsEqualTo([typeof(int),]);
	}

	[Test]
	public async Task GetTypeArguments_WithFiveParameters_ShouldReturnTheTypeArgument()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Five<string>("a", 2, 3, 4, 5);

		await That(SingleInteraction<IMethodInteraction>(sut).GetTypeArguments())
			.IsEqualTo([typeof(string),]).Because("the invocations with more than four parameters are generated");
	}

	[Test]
	public async Task GetTypeArguments_WithFiveTypeParameters_ShouldReturnAllInOrder()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Many<string, int, long, bool, char>();

		IReadOnlyList<Type> typeArguments = SingleInteraction<MethodInvocation>(sut).GetTypeArguments();
		await That(typeArguments).IsEqualTo([typeof(string), typeof(int), typeof(long), typeof(bool), typeof(char),]);
		await That(typeArguments is Type[]).IsFalse().Because("the recorded type arguments cannot be changed");
	}

	[Test]
	public async Task GetTypeArguments_WithFourTypeParameters_ShouldReturnAllInOrder()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();

		sut.Four<string, int, long, bool>();

		await That(SingleInteraction<MethodInvocation>(sut).GetTypeArguments())
			.IsEqualTo([typeof(string), typeof(int), typeof(long), typeof(bool),]);
	}

	[Test]
	public async Task GetTypeArguments_WithGenericInterface_ShouldOnlyReturnTheTypeArgumentsOfTheMethod()
	{
		IGenericMethodsOf<string> sut = IGenericMethodsOf<string>.CreateMock();

		sut.Accept<int>("a", 1);

		await That(SingleInteraction<MethodInvocation<string, int>>(sut).GetTypeArguments())
			.IsEqualTo([typeof(int),]).Because("the type arguments of the interface are not those of the method");
	}

	[Test]
	public async Task GetTypeArguments_WithNonGenericMethod_ShouldBeEmpty()
	{
		IGenericMethodsOf<string> sut = IGenericMethodsOf<string>.CreateMock();

		sut.Plain("a");

		await That(SingleInteraction<MethodInvocation<string>>(sut).GetTypeArguments()).IsEmpty();
	}

	[Test]
	public async Task GetTypeArguments_WithProtectedMethod_ShouldReturnTheTypeArgument()
	{
		GenericMethodAnyTypeArgumentBase sut = GenericMethodAnyTypeArgumentBase.CreateMock();

		sut.CallProtected(1L);

		await That(SingleInteraction<MethodInvocation<long>>(sut).GetTypeArguments()).IsEqualTo([typeof(long),]);
	}

	[Test]
	public async Task GetTypeArguments_WithLoggerScope_ShouldReturnTheStateType()
	{
		Microsoft.Extensions.Logging.ILogger sut = Microsoft.Extensions.Logging.ILogger.CreateMock();

		sut.BeginScope(42);

		await That(SingleInteraction<IMethodInteraction>(sut).GetTypeArguments()).IsEqualTo([typeof(int),]);
	}

	[Test]
	public async Task GetTypeArguments_WithLoggerLog_ShouldReturnTheStateType()
	{
		Microsoft.Extensions.Logging.ILogger sut = Microsoft.Extensions.Logging.ILogger.CreateMock();

		sut.Log(Microsoft.Extensions.Logging.LogLevel.Information, default, 42, null, (state, _) => $"{state}");

		await That(((IMock)sut).MockRegistry.Interactions.OfType<IMethodInteraction>()
				.Single(invocation => invocation.Name.Contains(".Log<")).GetTypeArguments())
			.IsEqualTo([typeof(int),]);
	}

#if NET9_0_OR_GREATER
	[Test]
	public async Task GetTypeArguments_WithRefStructParameter_ShouldReturnTheTypeArgument()
	{
		IGenericRefStructConsumer sut = IGenericRefStructConsumer.CreateMock();

		sut.Consume<int>(new Packet(1, []), 2);

		await That(SingleInteraction<RefStructMethodInvocation>(sut).GetTypeArguments()).IsEqualTo([typeof(int),]);
	}

	[Test]
	public async Task GetTypeArguments_WithTypeParameterThatAllowsARefStruct_ShouldReturnTheTypeArgument()
	{
		IGenericRefStructConsumer sut = IGenericRefStructConsumer.CreateMock();

		sut.Marker<Packet>();

		await That(SingleInteraction<MethodInvocation>(sut).GetTypeArguments()).IsEqualTo([typeof(Packet),]);
	}

	[Test]
	public async Task GetTypeArguments_WithParameterOfATypeParameterThatAllowsARefStruct_ShouldReturnTheTypeArgument()
	{
		IGenericRefStructConsumer sut = IGenericRefStructConsumer.CreateMock();

		sut.Set(new Packet(1, []));

		IReadOnlyList<Type> typeArguments = SingleInteraction<RefStructMethodInvocation>(sut).GetTypeArguments();
		await That(typeArguments).IsEqualTo([typeof(Packet),]);
		await That(typeArguments is Type[]).IsFalse().Because("the recorded type arguments cannot be changed");
	}

	[Test]
	public async Task GetTypeArguments_WithNonGenericRefStructParameter_ShouldBeEmpty()
	{
		IGenericRefStructConsumer sut = IGenericRefStructConsumer.CreateMock();

		sut.ConsumePlain(new Packet(1, []));

		await That(SingleInteraction<RefStructMethodInvocation>(sut).GetTypeArguments()).IsEmpty();
	}
#endif

	[Test]
	public async Task GetTypeArguments_FromAVerificationResult_ShouldReturnTheTypeArgumentsOfTheMatchingCalls()
	{
		IGenericMethods sut = IGenericMethods.CreateMock();
		sut.Accept("a");
		sut.Accept(42);

		IVerificationResult result = sut.Mock.VerifyGeneric.Accept(Match.AnyParameters());
		List<Type> typeArguments = [];
		bool verified = result.Verify(calls =>
		{
			typeArguments.AddRange(calls.OfType<IMethodInteraction>().Select(call => call.GetTypeArguments()[0]));
			return true;
		});

		await That(verified).IsTrue();
		await That(typeArguments).IsEqualTo([typeof(string), typeof(int),]);
	}

	[Test]
	public async Task GetTypeArguments_OfAnotherMethodInteraction_ShouldBeEmpty()
	{
		IMethodInteraction interaction = new CustomMethodInteraction();

		await That(interaction.GetTypeArguments()).IsEmpty();
	}

	private static T SingleInteraction<T>(object sut)
		=> ((IMock)sut).MockRegistry.Interactions.OfType<T>().Single();

	private sealed class CustomMethodInteraction : IMethodInteraction
	{
		public string Name => "M<T>";
	}

	public interface IGenericMethods
	{
		void Accept<T>(T value);
		void Two<T1, T2>(T1 a, T2 b);
		void NoArg<T>();
		int Five<T>(T a, int b, int c, int d, int e);
		void Four<T1, T2, T3, T4>();
		void Many<T1, T2, T3, T4, T5>();
	}

	public interface IGenericMethodsOf<TItem>
	{
		void Accept<T>(TItem item, T value);
		void Plain(TItem item);
	}

#if NET9_0_OR_GREATER
	public interface IGenericRefStructConsumer
	{
		void Consume<T>(Packet packet, T value);
		void ConsumePlain(Packet packet);
		void Marker<T>() where T : allows ref struct;
		void Set<T>(T value) where T : allows ref struct;
	}
#endif
}

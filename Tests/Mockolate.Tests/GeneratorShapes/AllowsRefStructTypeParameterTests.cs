#if NET10_0_OR_GREATER
using System.Linq;
using Mockolate.Exceptions;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

#pragma warning disable Mockolate0003 // Ref-struct usage is not supported on this compilation
public sealed class AllowsRefStructTypeParameterTests
{
	private const string ReturnReason = "*methods returning a type parameter that allows ref structs are not supported*";

	[Test]
	public async Task WithRefStructTypeArgument_ShouldApplyTheMatchingSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Consume(It.IsRefStruct<Packet>(packet => packet.Id == 42)).Throws<InvalidOperationException>();

		void ActMatching() => sut.Consume(new Packet(42));
		void ActOther() => sut.Consume(new Packet(1));

		await That(ActMatching).Throws<InvalidOperationException>();
		await That(ActOther).DoesNotThrow();
	}

	[Test]
	public async Task WithOtherTypeArgument_ShouldApplyTheMatchingSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Measure(It.Is(5), It.IsAny<int>()).Returns(7);
		sut.Mock.Setup.Measure(It.IsAny<string>(), It.Is(2)).Returns(9);

		int matching = sut.Measure(5, 1);
		int otherValue = sut.Measure(6, 1);
		int otherTypeArgument = sut.Measure("5", 2);

		await That(matching).IsEqualTo(7);
		await That(otherValue).IsEqualTo(0);
		await That(otherTypeArgument).IsEqualTo(9);
	}

	[Test]
	public async Task WithSetupOfOtherTypeArgument_ShouldNotApplyTheSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Consume(It.IsAnyRefStruct<Packet>()).Throws<InvalidOperationException>();

		void Act() => sut.Consume(42);

		await That(Act).DoesNotThrow();
	}

	[Test]
	public async Task WithReturnValue_ShouldReturnTheValueOfTheSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Measure(It.IsAnyRefStruct<Packet>(), It.IsAny<int>()).Returns(7);
		sut.Mock.Setup.TryCompare(It.IsAnyRefStruct<Packet>(), It.IsRefStruct<Packet>(packet => packet.Id == 2))
			.Returns(true);
		sut.Mock.Setup.Constrained(It.IsAnyRefStruct<DisposablePacket>()).Returns(3);
		sut.Mock.Setup.Consume5(It.IsAnyRefStruct<Packet>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
			It.Is(5)).Returns(5);

		int measured = sut.Measure(new Packet(1), 2);
		bool compared = sut.TryCompare(new Packet(1), new Packet(2));
		bool notCompared = sut.TryCompare(new Packet(1), new Packet(3));
		int constrained = sut.Constrained(new DisposablePacket());
		int consumed = sut.Consume5(new Packet(1), 2, 3, 4, 5);

		await That(measured).IsEqualTo(7);
		await That(compared).IsTrue();
		await That(notCompared).IsFalse();
		await That(constrained).IsEqualTo(3);
		await That(consumed).IsEqualTo(5);
	}

	[Test]
	public async Task WithByReferenceParameters_ShouldUseTheValueOfTheSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Produce(It.IsOut<Packet>(() => new Packet(7)));
		sut.Mock.Setup.Mutate(It.IsRef<Packet>(packet => new Packet(packet.Id + 1)));

		sut.Produce(out Packet produced);
		Packet mutated = new(41);
		sut.Mutate(ref mutated);
		sut.Produce(out int notSetUp);
		Packet inspected = new(3);
		sut.Inspect(ref inspected);
		int producedId = produced.Id;
		int mutatedId = mutated.Id;

		await That(producedId).IsEqualTo(7);
		await That(mutatedId).IsEqualTo(42);
		await That(notSetUp).IsEqualTo(0);
	}

	[Test]
	public async Task WithByReferenceParameters_WhenTypeArgumentIsNoRefStruct_ShouldUseTheValueOfTheSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Produce(It.IsOut(new RefStructFactory<int>(() => 7)));
		sut.Mock.Setup.Mutate(It.IsRef(new RefStructTransform<int>(value => value + 1)));

		sut.Produce(out int produced);
		int mutated = 41;
		sut.Mutate(ref mutated);

		await That(produced).IsEqualTo(7);
		await That(mutated).IsEqualTo(42);
	}

	[Test]
	public async Task WithScenario_ShouldApplyTheSetupOfTheActiveScenario()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Measure(It.IsAnyRefStruct<Packet>(), It.IsAny<int>()).Returns(1);
		sut.Mock.InScenario("other").Setup.Measure(It.IsAnyRefStruct<Packet>(), It.IsAny<int>()).Returns(2);

		int before = sut.Measure(new Packet(1), 0);
		sut.Mock.TransitionTo("other");
		int inScenario = sut.Measure(new Packet(1), 0);
		int otherTypeArgument = sut.Measure(1, 0);

		await That(before).IsEqualTo(1);
		await That(inScenario).IsEqualTo(2);
		await That(otherTypeArgument).IsEqualTo(0);
	}

	[Test]
	public async Task VerifyThatAllSetupsAreUsed_ShouldOnlyCountCallsWithTheTypeArgumentOfTheSetup()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.Consume(It.IsAnyRefStruct<Packet>()).DoesNotThrow();

		sut.Consume(1);
		bool afterOtherTypeArgument = sut.Mock.VerifyThatAllSetupsAreUsed();
		sut.Consume(new Packet(1));
		bool afterSameTypeArgument = sut.Mock.VerifyThatAllSetupsAreUsed();

		await That(afterOtherTypeArgument).IsFalse();
		await That(afterSameTypeArgument).IsTrue();
	}

	[Test]
	public async Task ShouldRecordTheInteractionWithTheParameterNames()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();

		sut.Consume(new Packet(1));
		sut.ConsumeNullable<string>(null);
		sut.WithParams(new Packet(1), 1, 2);

		RefStructMethodInvocation[] recorded = ((IMock)sut).MockRegistry.Interactions
			.OfType<RefStructMethodInvocation>()
			.ToArray();

		await That(recorded).HasCount(3);
		await That(recorded[0].Name).EndsWith($".Consume<{typeof(Packet)}>");
		await That(recorded[0].ParameterNames).IsEqualTo(["value",]);
		await That(recorded[1].Name).EndsWith($".ConsumeNullable<{typeof(string)}>");
		await That(recorded[2].ParameterNames).IsEqualTo(["value", "indices",]);
	}

	[Test]
	public async Task WhenNotSetUp_ShouldThrowForAThrowingBehavior()
	{
		IAllowsRefStructTypeParameters sut =
			IAllowsRefStructTypeParameters.CreateMock(MockBehavior.Default.ThrowingWhenNotSetup());

		void Act() => sut.Consume(new Packet(1));

		await That(Act).Throws<MockNotSetupException>();
	}

	[Test]
	public async Task WhenOnlyUsedAsTypeArgument_ShouldSetUpAndVerifyTheMethod()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		int callCount = 0;
		sut.Mock.Setup.Invoke(It.IsAny<Action<Packet>>()).Do(() => callCount++);

		sut.Invoke<Packet>(_ => { });
		sut.Invoke<int>(_ => { });

		await That(callCount).IsEqualTo(1);
		await That(sut.Mock.Verify.Invoke(It.IsAny<Action<Packet>>())).Once();
		await That(sut.Mock.Verify.Invoke(It.IsAny<Action<int>>())).Once();
	}

	[Test]
	public async Task WhenOnlyUsedAsTypeArgument_ShouldSetUpAndVerifyTheMethodForAnyTypeArgument()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		int callCount = 0;
		sut.Mock.SetupGeneric.Invoke(It.IsAny<Action<Packet>>()).Do(() => callCount++);

		sut.Invoke<Packet>(_ => { });
		sut.Invoke<int>(_ => { });
		sut.Consume(new Packet(1));

		await That(callCount).IsEqualTo(1);
		await That(sut.Mock.VerifyGeneric.Invoke(Match.AnyParameters())).Twice();
	}

	[Test]
	public async Task WhenReturned_ShouldThrowNotSupported()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();

		void ActCreate() => _ = sut.Create<Packet>();
		void ActEcho() => _ = sut.Echo(1);
		void ActReference() => _ = sut.GetReference<int>();

		await That(ActCreate).Throws<NotSupportedException>().WithMessage(ReturnReason).AsWildcard();
		await That(ActEcho).Throws<NotSupportedException>().WithMessage(ReturnReason).AsWildcard();
		await That(ActReference).Throws<NotSupportedException>().WithMessage(ReturnReason).AsWildcard();
	}

	[Test]
	public async Task ShouldStillSetUpAndVerifyTheOtherMembers()
	{
		IAllowsRefStructTypeParameters sut = IAllowsRefStructTypeParameters.CreateMock();
		sut.Mock.Setup.GetCount().Returns(3);

		int result = sut.GetCount();

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.GetCount()).Once();
	}

	[Test]
	public async Task WithClass_ShouldApplyTheMatchingSetup()
	{
		AllowsRefStructTypeParametersBase sut = AllowsRefStructTypeParametersBase.CreateMock();
		sut.Mock.Setup.Consume(It.IsAnyRefStruct<Packet>()).Throws<InvalidOperationException>();
		sut.Mock.Setup.Measure(It.IsRefStruct<Packet>(packet => packet.Id == 2)).Returns(7);
		sut.Mock.SetupProtected.Count(It.IsAny<int>()).Returns(4);

		void Act() => sut.Consume(new Packet(1));
		int measured = sut.Measure(new Packet(2));
		int counted = sut.CallCount(1);

		await That(Act).Throws<InvalidOperationException>();
		await That(measured).IsEqualTo(7);
		await That(counted).IsEqualTo(4);
	}

	[Test]
	public async Task WithClass_WhenReturned_ShouldForwardAVirtualMethodToTheBaseClass()
	{
		AllowsRefStructTypeParametersBase sut = AllowsRefStructTypeParametersBase.CreateMock();

		int id = sut.Echo(new Packet(3)).Id;

		await That(id).IsEqualTo(3);
	}

	[Test]
	public async Task WithClass_WhenReturned_ShouldThrowNotSupportedForAnAbstractMethod()
	{
		AllowsRefStructTypeParametersBase sut = AllowsRefStructTypeParametersBase.CreateMock();

		void Act() => _ = sut.CallCreate<Packet>();

		await That(Act).Throws<NotSupportedException>().WithMessage(ReturnReason).AsWildcard();
	}
}
#pragma warning restore Mockolate0003
#endif

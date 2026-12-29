using System.IO;
using System.Linq;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed class SiblingMembersWithSameSignatureTests
{
	[Test]
	public async Task Event_ShouldRaiseOnlyTheEventOfTheInterface()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		int firstCount = 0;
		int secondCount = 0;
		((IFirstSibling)sut).Changed += () => firstCount++;
		((ISecondSibling)sut).Changed += (_, _) => secondCount++;

		sut.Mock.As<ISecondSibling>().Raise.Changed(null!, EventArgs.Empty);

		await That(firstCount).IsEqualTo(0);
		await That(secondCount).IsEqualTo(1);
	}

	[Test]
	public async Task GenericMethod_WithDifferentConstraints_ShouldUseTheSetupOfTheInterface()
	{
		using MemoryStream first = new();
		using MemoryStream second = new();
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		sut.Mock.Setup.Open<string>().Returns(first);
		sut.Mock.As<ISecondSibling>().Setup.Open<string>().Returns(second);

		await That(((IFirstSibling)sut).Open<string>()).IsSameAs(first);
		await That(((ISecondSibling)sut).Open<string>()).IsSameAs(second);
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task Indexer_ShouldPreferTheSetupOfTheInterface(bool setUpSecondInterfaceFirst)
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		if (setUpSecondInterfaceFirst)
		{
			sut.Mock.As<ISecondSibling>().Setup[1].Returns(6);
			sut.Mock.Setup[1].Returns(5);
		}
		else
		{
			sut.Mock.Setup[1].Returns(5);
			sut.Mock.As<ISecondSibling>().Setup[1].Returns(6);
		}

		await That(((IFirstSibling)sut)[1]).IsEqualTo(5);
		await That(((ISecondSibling)sut)[1]).IsEqualTo(6);
	}

	[Test]
	public async Task Indexer_WhenOnlySetUpForTheOtherInterface_ShouldUseThatSetup()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		sut.Mock.As<ISecondSibling>().Setup[1].Returns(6);

		await That(((IFirstSibling)sut)[1]).IsEqualTo(6);
	}

	[Test]
	public async Task Indexer_WithDifferentTypes_ShouldUseTheSetupOfTheInterface()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		sut.Mock.Setup["a"].Returns(5);
		sut.Mock.As<ISecondSibling>().Setup["a"].Returns("six");

		await That(((IFirstSibling)sut)["a"]).IsEqualTo(5);
		await That(((ISecondSibling)sut)["a"]).IsEqualTo("six");
	}

	[Test]
	public async Task IndexerVerification_ShouldOnlyCountAccessesThroughTheInterface()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		_ = ((IFirstSibling)sut)[1];
		((IFirstSibling)sut)[1] = 2;

		await That(sut.Mock.As<IFirstSibling>().Verify[1].Got()).Once();
		await That(sut.Mock.As<IFirstSibling>().Verify[1].Set(2)).Once();
		await That(sut.Mock.As<ISecondSibling>().Verify[1].Got()).Never();
		await That(sut.Mock.As<ISecondSibling>().Verify[1].Set(2)).Never();
	}

	[Test]
	public async Task Method_WithConvertibleReturnType_ShouldUseTheSetupOfTheInterfaceAndRecordTheCallOnce()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		sut.Mock.As<ISecondSibling>().Setup.All().Returns(new[] { 1, 2, });

		await That(((ISecondSibling)sut).All().Cast<int>()).IsEqualTo([1, 2,]);
		await That(sut.Mock.As<ISecondSibling>().Verify.All()).Once();
		await That(sut.Mock.Verify.All()).Never();
	}

	[Test]
	public async Task Method_WithDifferentOptionalParameters_ShouldUseTheSetupOfTheInterface()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		sut.Mock.Setup.Take(1, 1).Returns(5);
		sut.Mock.As<ISecondSibling>().Setup.Take(1, 2).Returns(6);

		await That(((IFirstSibling)sut).Take(1)).IsEqualTo(5);
		await That(((ISecondSibling)sut).Take(1)).IsEqualTo(6);
	}

	[Test]
	public async Task Property_WithConvertibleType_ShouldUseTheSetupOfTheInterface()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock();
		sut.Mock.Setup.Name.Returns("first");
		sut.Mock.As<ISecondSibling>().Setup.Name.Returns("second");

		await That(((IFirstSibling)sut).Name).IsEqualTo("first");
		await That(((ISecondSibling)sut).Name).IsEqualTo("second");
	}

	[Test]
	public async Task WithCombinedMock_WhenAdditionalInterfaceHasSiblings_ShouldReachBothInterfaces()
	{
		ISiblingMembersHost sut = ISiblingMembersHost.CreateMock().Implementing<ISiblingMembersWithSameSignature>();
		sut.Mock.As<ISiblingMembersWithSameSignature>().Setup.Name.Returns("first");
		sut.Mock.As<ISiblingMembersWithSameSignature>().As<ISecondSibling>().Setup.Name.Returns("second");
		((ISecondSibling)sut).Mock.Setup[1].Returns(6);
		((IFirstSibling)sut).Mock.Setup[1].Returns(5);

		await That(((IFirstSibling)sut).Name).IsEqualTo("first");
		await That(((ISecondSibling)sut).Name).IsEqualTo("second");
		await That(((IFirstSibling)sut)[1]).IsEqualTo(5);
		await That(((ISecondSibling)sut)[1]).IsEqualTo(6);
		await That(((ISecondSibling)sut).Mock.Verify.Name.Got()).Once();
		await That(((IFirstSibling)sut).Mock.Verify[1].Got()).Once();
	}

	[Test]
	public async Task WithCombinedMock_WhenHiddenInterfaceIsAlsoImplemented_ShouldReachIt()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock().Implementing<ISecondSibling>();
		sut.Mock.Setup.Name.Returns("first");
		((ISecondSibling)sut).Mock.Setup.Name.Returns("second");

		await That(((IFirstSibling)sut).Name).IsEqualTo("first");
		await That(((ISecondSibling)sut).Name).IsEqualTo("second");
	}

	[Test]
	public async Task WithCombinedMock_WhenMockedInterfaceHasSiblings_ShouldReachBothInterfaces()
	{
		ISiblingMembersWithSameSignature sut = ISiblingMembersWithSameSignature.CreateMock().Implementing<ISiblingMembersHost>();
		int raised = 0;
		((ISecondSibling)sut).Changed += (_, _) => raised++;
		sut.Mock.Setup.All().Returns([1,]);
		sut.Mock.As<ISecondSibling>().Setup.All().Returns(new[] { 1, 2, });
		sut.Mock.As<ISecondSibling>().Raise.Changed(null!, EventArgs.Empty);

		await That(((IFirstSibling)sut).All()).IsEqualTo([1,]);
		await That(((ISecondSibling)sut).All().Cast<int>()).IsEqualTo([1, 2,]);
		await That(sut.Mock.As<ISecondSibling>().Verify.All()).Once();
		await That(raised).IsEqualTo(1);
	}

	[Test]
	public async Task WithCombinedMock_WhenTheClassImplementsBothInterfaces_ShouldShareTheOverridableMembers()
	{
		SiblingMembersImplementation sut = SiblingMembersImplementation.CreateMock().Implementing<ISiblingMembersOfOneClass>();
		((ISecondClassSibling)sut).Mock.Setup.Get().Returns(7);
		((IFirstClassSibling)sut).Mock.Setup.Size.Returns(8);

		await That(sut.Get()).IsEqualTo(7);
		await That(((IFirstClassSibling)sut).Get()).IsEqualTo(7);
		await That(((ISecondClassSibling)sut).Get()).IsEqualTo(7);
		await That(((ISecondClassSibling)sut).Size).IsEqualTo(8);
		await That(sut.Mock.Verify.Get()).Exactly(3);
	}

	[Test]
	public async Task WithCombinedMock_WhenTheClassMemberIsNotVirtual_ShouldSetUpEachInterfaceSeparately()
	{
		SiblingMembersImplementation sut = SiblingMembersImplementation.CreateMock().Implementing<ISiblingMembersOfOneClass>();
		((IFirstClassSibling)sut).Mock.Setup.Fixed().Returns(7);
		((ISecondClassSibling)sut).Mock.Setup.Fixed().Returns(8);

		await That(sut.Fixed()).IsEqualTo(1);
		await That(((IFirstClassSibling)sut).Fixed()).IsEqualTo(7);
		await That(((ISecondClassSibling)sut).Fixed()).IsEqualTo(8);
	}
}

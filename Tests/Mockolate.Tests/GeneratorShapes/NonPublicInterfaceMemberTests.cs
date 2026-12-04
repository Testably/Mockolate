#if !NETFRAMEWORK
using Mockolate.TestHelpers;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class NonPublicInterfaceMemberTests
{
	[Test]
	public async Task ProtectedMethod_ShouldSupportSetupAndVerification()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock();
		sut.Mock.SetupProtected.Calculate(It.IsAny<int>()).Returns(v => v * 2);

		int result = sut.InvokeCalculate(21);

		await That(result).IsEqualTo(42);
		await That(sut.Mock.VerifyProtected.Calculate(It.Is(21))).Once();
	}

	[Test]
	public async Task ProtectedMethod_WhenSetUpInTheSetupCallback_ShouldUseTheSetup()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock(setup => setup.Protected.Calculate(It.IsAny<int>()).Returns(5));

		int result = sut.InvokeCalculate(1);

		await That(result).IsEqualTo(5);
	}

	[Test]
	public async Task ProtectedMethod_WithAdditionalInterface_ShouldSupportSetupAndVerification()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock().Implementing<INonPublicMembers>();
		sut.Mock.As<INonPublicMembers>().SetupProtected.Calculate(It.IsAny<int>()).Returns(v => v + 1);

		int result = ((INonPublicMembers)sut).InvokeCalculate(41);

		await That(result).IsEqualTo(42);
		await That(sut.Mock.As<INonPublicMembers>().VerifyProtected.Calculate(It.Is(41))).Once();
	}

	[Test]
	public async Task ProtectedInternalProperty_ShouldSupportSetupAndVerification()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock();
		sut.Mock.SetupProtected.Name.InitializeWith("Dark chocolate");

		string result = sut.InvokeName();

		await That(result).IsEqualTo("Dark chocolate");
		await That(sut.Mock.VerifyProtected.Name.Got()).Once();
	}

	[Test]
	public async Task PrivateProtectedIndexer_ShouldSupportSetupAndVerification()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock();
		sut.Mock.SetupProtected[It.IsAny<int>()].InitializeWith(7);

		int result = sut.InvokeIndexer(3);

		await That(result).IsEqualTo(7);
		await That(sut.Mock.VerifyProtected[It.Is(3)].Got()).Once();
	}

	[Test]
	public async Task ProtectedEvent_ShouldSupportRaisingAndVerification()
	{
		int callCount = 0;
		INonPublicMembers sut = INonPublicMembers.CreateMock();

		sut.Subscribe((_, _) => callCount++);
		sut.Mock.RaiseProtected.Changed(this, EventArgs.Empty);

		await That(callCount).IsEqualTo(1);
		await That(sut.Mock.VerifyProtected.Changed.Subscribed()).Once();
	}

	[Test]
	public async Task InternalProperty_ShouldSupportSetupAndVerification()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock();
		sut.Mock.Setup.Count.InitializeWith(4);

		int result = sut.Count;

		await That(result).IsEqualTo(4);
		await That(sut.Mock.Verify.Count.Got()).Once();
	}

	[Test]
	public async Task PropertyWithProtectedSetter_ShouldSupportSetupAndVerification()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock();
		sut.Mock.Setup.Total.InitializeWith(1);

		sut.SetTotal(5);

		await That(sut.Total).IsEqualTo(5);
		await That(sut.Mock.Verify.Total.Set(It.Is(5))).Once();
	}

	[Test]
	public async Task ProtectedStaticMethod_ShouldBeSetUpThroughSetupStatic()
	{
		INonPublicStaticMembers sut = INonPublicStaticMembers.CreateMock();

		sut.Mock.SetupStatic.Create(It.IsAny<int>()).Returns(3);

		await That(sut.Mock.VerifyStatic.Create(It.IsAny<int>())).Never();
	}

	[Test]
	public async Task MembersWithDefaultImplementation_ShouldKeepTheDefaultImplementation()
	{
		INonPublicMembers sut = INonPublicMembers.CreateMock();

		await That(sut.InvokeFallback()).IsEqualTo(42);
		await That(sut.InvokeHelper()).IsEqualTo(1);
		await That(sut.DefaultCount).IsEqualTo(3);
	}
}
#endif

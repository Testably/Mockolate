#if !NETFRAMEWORK
using System;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class ReabstractedInterfaceMemberTests
{
	[Test]
	public async Task Event_ShouldBeRaisedByMock()
	{
		IReabstractedMembers sut = IReabstractedMembers.CreateMock();
		int callCount = 0;
		((IDefaultImplementedMembers)sut).Changed += (_, _) => callCount++;

		sut.Mock.Raise.Changed(sut, EventArgs.Empty);

		await That(callCount).IsEqualTo(1);
		await That(sut.Mock.Verify.Changed.Subscribed()).Once();
	}

	[Test]
	public async Task Indexer_ShouldUseSetup()
	{
		IReabstractedMembers sut = IReabstractedMembers.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns(42);

		int result = ((IDefaultImplementedMembers)sut)[3];

		await That(result).IsEqualTo(42);
		await That(sut.Mock.Verify[It.Is(3)].Got()).Once();
	}

	[Test]
	public async Task InternalMethod_ShouldNotCallTheDefaultImplementation()
	{
		IReabstractedMembers sut = IReabstractedMembers.CreateMock();

		int result = ((IDefaultImplementedMembers)sut).GetInternalValue();

		await That(result).IsEqualTo(0).Because("the derived interface declares the method abstract again, so there is no default implementation to call");
	}

	[Test]
	public async Task Method_ShouldUseSetup()
	{
		IReabstractedMembers sut = IReabstractedMembers.CreateMock();
		sut.Mock.Setup.GetValue().Returns(42);

		int result = ((IDefaultImplementedMembers)sut).GetValue();

		await That(result).IsEqualTo(42);
		await That(sut.Mock.Verify.GetValue()).Once();
	}

	[Test]
	public async Task Method_WhenNotSetUp_ShouldNotCallTheDefaultImplementation()
	{
		IReabstractedMembers sut = IReabstractedMembers.CreateMock();

		int result = ((IDefaultImplementedMembers)sut).GetValue();

		await That(result).IsEqualTo(0).Because("the derived interface declares the method abstract again, so there is no default implementation to call");
	}

	[Test]
	public async Task Property_ShouldUseSetup()
	{
		IReabstractedMembers sut = IReabstractedMembers.CreateMock();
		sut.Mock.Setup.Name.InitializeWith("initial");

		string result = ((IDefaultImplementedMembers)sut).Name;

		await That(result).IsEqualTo("initial");
		await That(sut.Mock.Verify.Name.Got()).Once();
	}
}
#endif

#if !NETFRAMEWORK
using System;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class DiamondInterfaceMemberTests
{
	[Test]
	public async Task Event_ShouldBeRaisedByMock()
	{
		IDiamondMembers sut = IDiamondMembers.CreateMock();
		int callCount = 0;
		((IDefaultImplementedMembers)sut).Changed += (_, _) => callCount++;

		sut.Mock.Raise.Changed(sut, EventArgs.Empty);

		await That(callCount).IsEqualTo(1);
	}

	[Test]
	public async Task Indexer_ShouldUseSetup()
	{
		IDiamondMembers sut = IDiamondMembers.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns(42);

		int result = ((IDefaultImplementedMembers)sut)[3];

		await That(result).IsEqualTo(42);
	}

	[Test]
	public async Task InternalMethod_ShouldNotCallADefaultImplementation()
	{
		IDiamondMembers sut = IDiamondMembers.CreateMock();

		int result = ((IDefaultImplementedMembers)sut).GetInternalValue();

		await That(result).IsEqualTo(0).Because("neither of the two inherited default implementations is the most specific one");
	}

	[Test]
	public async Task Method_ShouldUseSetup()
	{
		IDiamondMembers sut = IDiamondMembers.CreateMock();
		sut.Mock.Setup.GetValue().Returns(42);

		int result = ((IDiamondLeft)sut).GetValue();

		await That(result).IsEqualTo(42);
		await That(sut.Mock.Verify.GetValue()).Once();
	}

	[Test]
	public async Task Method_WhenNotSetUp_ShouldNotCallADefaultImplementation()
	{
		IDiamondMembers sut = IDiamondMembers.CreateMock();

		int result = ((IDiamondRight)sut).GetValue();

		await That(result).IsEqualTo(0).Because("neither of the two inherited default implementations is the most specific one");
	}

	[Test]
	public async Task Property_ShouldUseSetup()
	{
		IDiamondMembers sut = IDiamondMembers.CreateMock();
		sut.Mock.Setup.Name.InitializeWith("initial");

		string result = ((IDefaultImplementedMembers)sut).Name;

		await That(result).IsEqualTo("initial");
	}
}
#endif

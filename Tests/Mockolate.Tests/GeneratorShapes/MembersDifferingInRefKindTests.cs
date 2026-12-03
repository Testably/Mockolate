using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class MembersDifferingInRefKindTests
{
	[Test]
	public async Task Method_ShouldSetUpAndVerifyEachInterfaceSeparately()
	{
		IMembersDifferingInRefKind sut = IMembersDifferingInRefKind.CreateMock();
		sut.Mock.Setup.Read(It.IsAny<int>()).Returns("in");
		sut.Mock.As<IReadByRef>().Setup.Read(It.IsRef<int>(value => value + 1)).Returns("ref");
		sut.Mock.As<IReadByOut>().Setup.Read(It.IsOut(() => 10)).Returns("out");
		int byInValue = 1;
		int byRefValue = 2;

		string byIn = ((IReadByIn)sut).Read(in byInValue);
		string byRef = ((IReadByRef)sut).Read(ref byRefValue);
		string byOut = ((IReadByOut)sut).Read(out int byOutValue);

		await That(byIn).IsEqualTo("in");
		await That(byRef).IsEqualTo("ref");
		await That(byOut).IsEqualTo("out");
		await That(byRefValue).IsEqualTo(3);
		await That(byOutValue).IsEqualTo(10);
		await That(sut.Mock.Verify.Read(It.IsAny<int>())).Once()
			.Because("the calls through the other interfaces are recorded for their own members");
		await That(sut.Mock.As<IReadByIn>().Verify.Read(1)).Once();
		await That(sut.Mock.As<IReadByRef>().Verify.Read(It.IsRef<int>())).Once();
		await That(sut.Mock.As<IReadByOut>().Verify.Read(It.IsOut<int>())).Once();
	}

	[Test]
	public async Task Method_WhenDeclaredNextToTheInheritedMethod_ShouldSetUpAndVerifyEachInterfaceSeparately()
	{
		IReadByRefAndInherited sut = IReadByRefAndInherited.CreateMock();
		sut.Mock.Setup.Read(It.IsRef<int>(_ => true)).Returns("ref");
		sut.Mock.As<IReadByIn>().Setup.Read(It.IsAny<int>()).Returns("in");
		int value = 1;

		string byRef = sut.Read(ref value);
		string byIn = sut.Read(in value);

		await That(byRef).IsEqualTo("ref");
		await That(byIn).IsEqualTo("in");
		await That(sut.Mock.Verify.Read(It.IsRef<int>())).Once();
		await That(sut.Mock.As<IReadByIn>().Verify.Read(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task ClassMock_WhenBothMethodsAreOverridable_ShouldOnlyMockTheMethodOfTheMostDerivedClass()
	{
		MembersDifferingInRefKindDerived sut = MembersDifferingInRefKindDerived.CreateMock();
		sut.Mock.Setup.Read(It.IsRef<int>(_ => true)).Returns("mocked");
		int value = 1;

		string byRef = sut.Read(ref value);
		string byIn = sut.Read(in value);

		await That(byRef).IsEqualTo("mocked");
		await That(byIn).IsEqualTo("in")
			.Because("a class cannot override two methods that differ only in ref and in");
		await That(sut.Mock.Verify.Read(It.IsRef<int>())).Once();
	}

	[Test]
	public async Task ClassMock_WhenTheMostDerivedMethodIsNotOverridable_ShouldMockTheInheritedMethod()
	{
		MembersDifferingInRefKindDerived sut = MembersDifferingInRefKindDerived.CreateMock();
		sut.Mock.Setup.Write(It.IsAny<int>()).Returns("mocked");
		int value = 1;

		string byRef = sut.Write(ref value);
		string byIn = sut.Write(in value);

		await That(byRef).IsEqualTo("ref");
		await That(byIn).IsEqualTo("mocked");
		await That(sut.Mock.Verify.Write(It.IsAny<int>())).Once();
	}
}

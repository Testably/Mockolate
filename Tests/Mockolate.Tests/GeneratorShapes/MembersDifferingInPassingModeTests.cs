using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed class MembersDifferingInPassingModeTests
{
	[Test]
	public async Task Method_ShouldSetUpAndVerifyEachInterfaceSeparately()
	{
		IMembersDifferingInPassingMode sut = IMembersDifferingInPassingMode.CreateMock();
		sut.Mock.Setup.Read(It.IsAny<int>()).Returns("value");
		sut.Mock.As<IReadByInReference>().Setup.Read(It.IsAny<int>()).Returns("in");
		sut.Mock.As<IReadByRefReadOnly>().Setup.Read(It.IsAnyRef<int>()).Returns("ref readonly");
		int value = 1;

		string byValue = ((IReadByValue)sut).Read(value);
		string byIn = ((IReadByInReference)sut).Read(in value);
		string byRefReadOnly = ((IReadByRefReadOnly)sut).Read(in value);

		await That(byValue).IsEqualTo("value");
		await That(byIn).IsEqualTo("in");
		await That(byRefReadOnly).IsEqualTo("ref readonly");
		await That(sut.Mock.Verify.Read(It.IsAny<int>())).Once()
			.Because("the calls through the other interfaces are recorded for their own members");
		await That(sut.Mock.As<IReadByInReference>().Verify.Read(1)).Once();
		await That(sut.Mock.As<IReadByRefReadOnly>().Verify.Read(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task Method_WithOverloadsOfOneInterface_ShouldShareTheSetupAndVerification()
	{
		IOverloadsDifferingInPassingMode sut = IOverloadsDifferingInPassingMode.CreateMock();
		sut.Mock.Setup.Read(1).Returns("one");
		int value = 1;

		string byValue = sut.Read(value);
		string byIn = sut.Read(in value);

		await That(byValue).IsEqualTo("one");
		await That(byIn).IsEqualTo("one");
		await That(sut.Mock.Verify.Read(1)).Twice();
	}

	[Test]
	public async Task Method_WithOverloadsOfOneInterface_WhenTheFirstOneTakesTheParameterByRefReadOnly_ShouldShareItsSetup()
	{
		IOverloadsDifferingInPassingMode sut = IOverloadsDifferingInPassingMode.CreateMock();
		sut.Mock.Setup.Write(It.IsRef<int>(v => v == 1)).Returns("one");
		int value = 1;

		string byRefReadOnly = sut.Write(in value);
		string byValue = sut.Write(value);

		await That(byRefReadOnly).IsEqualTo("one");
		await That(byValue).IsEqualTo("one");
		await That(sut.Mock.Verify.Write(It.Is(1))).Twice();
	}

	[Test]
	public async Task Method_WithOverloadsOfOneInterface_WhenTheyReturnDifferentTypes_ShouldOnlyApplyTheSetupToTheFirstOne()
	{
		IOverloadsDifferingInPassingMode sut = IOverloadsDifferingInPassingMode.CreateMock();
		sut.Mock.Setup.Count(It.IsAny<int>()).Returns(42);
		int value = 1;

		int byValue = sut.Count(value);
		string byIn = sut.Count(in value);

		await That(byValue).IsEqualTo(42);
		await That(byIn).IsEmpty()
			.Because("the setup returns an int, which the overload cannot return");
		await That(sut.Mock.Verify.Count(It.IsAny<int>())).Twice();
	}

	[Test]
	public async Task Method_WithOverloadsOfAnAdditionalInterface_ShouldShareTheSetupOfThatInterface()
	{
		IReadByValue sut = IReadByValue.CreateMock().Implementing<IOverloadsDifferingInPassingMode>();
		sut.Mock.As<IOverloadsDifferingInPassingMode>().Setup.Read(It.IsAny<int>()).Returns("overloads");
		sut.Mock.Setup.Read(It.IsAny<int>()).Returns("value");
		int value = 1;

		string byIn = ((IOverloadsDifferingInPassingMode)sut).Read(in value);

		await That(byIn).IsEqualTo("overloads");
		await That(sut.Mock.Verify.Read(It.IsAny<int>())).Never();
		await That(sut.Mock.As<IOverloadsDifferingInPassingMode>().Verify.Read(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task Method_WithOverloadsOfOneClass_ShouldShareTheSetupAndVerification()
	{
		OverloadsDifferingInPassingModeDerived sut = OverloadsDifferingInPassingModeDerived.CreateMock();
		sut.Mock.Setup.Read(It.IsAny<int>()).Returns("mocked");
		int value = 1;

		string byValue = sut.Read(value);
		string byRefReadOnly = sut.Read(in value);

		await That(byValue).IsEqualTo("mocked");
		await That(byRefReadOnly).IsEqualTo("mocked");
		await That(sut.Mock.Verify.Read(It.IsAny<int>())).Twice();
	}

	[Test]
	public async Task Method_WithClass_WhenTheBaseClassDeclaresTheOverload_ShouldOnlyMockTheMethodOfTheDerivedClass()
	{
		OverloadsDifferingInPassingModeDerived sut = OverloadsDifferingInPassingModeDerived.CreateMock();
		sut.Mock.Setup.Write(It.IsAny<int>()).Returns("mocked");
		int value = 1;

		string byIn = sut.Write(in value);
		string byValue = ((OverloadsDifferingInPassingModeBase)sut).Write(value);

		await That(byIn).IsEqualTo("mocked");
		await That(byValue).IsEqualTo("value")
			.Because("the mock could only call the method of the derived class as base method");
		await That(sut.Mock.Verify.Write(It.IsAny<int>())).Once();
	}
}

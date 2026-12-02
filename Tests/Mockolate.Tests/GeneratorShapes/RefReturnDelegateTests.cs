using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class RefReturnDelegateTests
{
	[Test]
	public async Task WithRefReturn_ShouldReturnTheSetupValue()
	{
		RefReturnDelegate sut = RefReturnDelegate.CreateMock();
		sut.Mock.Setup(It.IsAny<int>()).Returns(1).Returns(2);

		int first = sut(10);
		int second = sut(20);

		await That(first).IsEqualTo(1);
		await That(second).IsEqualTo(2);
		await That(sut.Mock.Verify(10)).Once();
		await That(sut.Mock.Verify(It.IsAny<int>())).Twice();
	}

	[Test]
	public async Task WithRefReturn_WhenNotSetUp_ShouldReturnTheDefaultValue()
	{
		RefReturnDelegate sut = RefReturnDelegate.CreateMock();

		int result = sut(10);

		await That(result).IsEqualTo(0);
	}

	[Test]
	public async Task WithRefReadonlyReturn_ShouldReturnTheSetupValueAndSetTheRefAndOutValues()
	{
		RefReadonlyReturnDelegate sut = RefReadonlyReturnDelegate.CreateMock();
		sut.Mock.Setup(It.IsAny<int>(), It.IsRef<string>(value => value + "!"), It.IsOut(() => 10L)).Returns("foo");
		int index = 1;
		string name = "name";

		string result = sut(in index, ref name, out long ticks);

		await That(result).IsEqualTo("foo");
		await That(name).IsEqualTo("name!");
		await That(ticks).IsEqualTo(10L);
		await That(sut.Mock.Verify(1, It.IsRef<string>(), It.IsOut<long>())).Once();
	}
}

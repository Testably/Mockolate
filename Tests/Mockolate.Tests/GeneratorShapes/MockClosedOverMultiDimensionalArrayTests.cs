using Mockolate.Verify;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class MockClosedOverMultiDimensionalArrayTests
{
	[Test]
	public async Task WithTwoDimensionalArray_ShouldCreateAndSetUpTheMock()
	{
		IRepository<int[,]> sut = IRepository<int[,]>.CreateMock();
		int[,] value = new int[1, 2];
		sut.Mock.Setup.Get(It.IsAny<int[,]>()).Returns(value);

		int[,] result = sut.Get(new int[2, 1]);

		await That(result).IsSameAs(value);
		await That(sut.Mock.Verify.Get(It.IsAny<int[,]>())).Once();
	}

	[Test]
	public async Task WithThreeDimensionalArray_ShouldVerifyTheCall()
	{
		IRepository<int[,,]> sut = IRepository<int[,,]>.CreateMock();

		sut.Get(new int[1, 1, 1]);

		await That(sut.Mock.Verify.Get(It.IsAny<int[,,]>())).Once();
	}

	[Test]
	public async Task WithSingleDimensionalArray_ShouldStillInitializeTheBehavior()
	{
		int[] value = [1, 2, 3,];
		MockBehavior behavior = MockBehavior.Default.Initialize<IRepository<int[]>>(
			setup => setup.Get(It.IsAny<int[]>()).Returns(value));
		IRepository<int[]> sut = IRepository<int[]>.CreateMock(behavior);

		int[] result = sut.Get([4,]);

		await That(result).IsSameAs(value);
	}
}

public interface IRepository<T>
{
	T Get(T key);
}

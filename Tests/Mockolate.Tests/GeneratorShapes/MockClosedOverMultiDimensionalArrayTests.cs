using Mockolate.Tests.GeneratorCoverage;
using Mockolate.Verify;

namespace Mockolate.Tests.GeneratorShapes;

public sealed class MockClosedOverMultiDimensionalArrayTests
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
	public async Task AssemblyGetTypes_ShouldNotThrow()
	{
		Type[] types = typeof(MockClosedOverMultiDimensionalArrayTests).Assembly.GetTypes();

		await That(types).IsNotEmpty();
	}

	[Test]
	public async Task ClosedOverMultiDimensionalArray_ShouldSupportImplementingAnotherInterface()
	{
		IRepository<int[,]> sut = IRepository<int[,]>.CreateMock().Implementing<IPlain>();

		await That(sut).Is<IPlain>();
	}

#if !NET10_0_OR_GREATER
	[Test]
	public async Task ImplementingClosedOverMultiDimensionalArray_ShouldKeepCreateMockLoadable()
	{
		IPlain sut = IPlain.CreateMock().Implementing<IRepository<int[,]>>();

		await That(sut).Is<IRepository<int[,]>>();
		await That(sut.Mock.As<IRepository<int[,]>>()).IsNotNull();
	}
#endif

	[Test]
	public async Task NestedInGenericClosedOverMultiDimensionalArray_ShouldCreateTheMock()
	{
		Outer<int[,]>.IInner sut = Outer<int[,]>.IInner.CreateMock();

		await That(sut).IsNotNull();
	}

	[Test]
	public async Task LoggerFactoryClosedOverMultiDimensionalArray_ShouldOfferGetLogger()
	{
		ILoggerFactoryFor<int[,]> sut = ILoggerFactoryFor<int[,]>.CreateMock();

		Microsoft.Extensions.Logging.ILogger logger = sut.Mock.GetLogger("category");

		await That(logger).IsNotNull();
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

public sealed class Outer<T>
{
	public interface IInner
	{
		T Get(T key);
	}
}

public interface ILoggerFactoryFor<T> : Microsoft.Extensions.Logging.ILoggerFactory
{
}

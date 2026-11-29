namespace Mockolate.Tests.MockProperties;

public sealed partial class SetupPropertyTests
{
	public sealed class SkippingBaseClassTests
	{
		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Getter_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass, int expectedCallCount)
		{
			ChocolateStockBase sut = ChocolateStockBase.CreateMock();
			sut.Mock.Setup.Stock.SkippingBaseClass(skipBaseClass);

			_ = sut.Stock;

			await That(sut.StockGetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Setter_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass, int expectedCallCount)
		{
			ChocolateStockBase sut = ChocolateStockBase.CreateMock();
			sut.Mock.Setup.Stock.SkippingBaseClass(skipBaseClass);

			sut.Stock = 1;

			await That(sut.StockSetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		public async Task WithoutArgument_ShouldSkipTheBaseClassAndReturnTheDefaultValue()
		{
			ChocolateStockBase sut = ChocolateStockBase.CreateMock();
			sut.Mock.Setup.StockReturning2.SkippingBaseClass();

			int result = sut.StockReturning2;

			await That(result).IsEqualTo(0);
		}

		public class ChocolateStockBase
		{
			public int StockGetterCallCount { get; private set; }
			public int StockSetterCallCount { get; private set; }

			public virtual int Stock
			{
				get => StockGetterCallCount++;
				set => StockSetterCallCount += value;
			}

			public virtual int StockReturning2 => 2;
		}
	}
}

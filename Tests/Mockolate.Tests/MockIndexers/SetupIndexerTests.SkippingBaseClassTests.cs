namespace Mockolate.Tests.MockIndexers;

public sealed partial class SetupIndexerTests
{
	public sealed class SkippingBaseClassTests
	{
		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Getter_With1Key_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			_ = sut[1];

			await That(sut.IndexerWith1KeyGetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Setter_With1Key_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			sut[1] = 1;

			await That(sut.IndexerWith1KeySetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Getter_With2Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			_ = sut[1, 2];

			await That(sut.IndexerWith2KeysGetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Setter_With2Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			sut[1, 2] = 1;

			await That(sut.IndexerWith2KeysSetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Getter_With3Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			_ = sut[1, 2, 3];

			await That(sut.IndexerWith3KeysGetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Setter_With3Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			sut[1, 2, 3] = 1;

			await That(sut.IndexerWith3KeysSetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Getter_With4Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			_ = sut[1, 2, 3, 4];

			await That(sut.IndexerWith4KeysGetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Setter_With4Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()].SkippingBaseClass(skipBaseClass);

			sut[1, 2, 3, 4] = 1;

			await That(sut.IndexerWith4KeysSetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Getter_With5Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()]
				.SkippingBaseClass(skipBaseClass);

			_ = sut[1, 2, 3, 4, 5];

			await That(sut.IndexerWith5KeysGetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task Setter_With5Keys_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()]
				.SkippingBaseClass(skipBaseClass);

			sut[1, 2, 3, 4, 5] = 1;

			await That(sut.IndexerWith5KeysSetterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		public async Task WithoutArgument_ShouldSkipTheBaseClassAndReturnTheDefaultValue()
		{
			ChocolateRackBase sut = ChocolateRackBase.CreateMock();
			sut.Mock.Setup[It.IsAny<string>()]
				.SkippingBaseClass();

			int result = sut["returning 2"];

			await That(result).IsEqualTo(0);
		}

		public class ChocolateRackBase
		{
			public int IndexerWith1KeyGetterCallCount { get; private set; }
			public int IndexerWith1KeySetterCallCount { get; private set; }
			public int IndexerWith2KeysGetterCallCount { get; private set; }
			public int IndexerWith2KeysSetterCallCount { get; private set; }
			public int IndexerWith3KeysGetterCallCount { get; private set; }
			public int IndexerWith3KeysSetterCallCount { get; private set; }
			public int IndexerWith4KeysGetterCallCount { get; private set; }
			public int IndexerWith4KeysSetterCallCount { get; private set; }
			public int IndexerWith5KeysGetterCallCount { get; private set; }
			public int IndexerWith5KeysSetterCallCount { get; private set; }

			public virtual int this[int key1]
			{
				get => IndexerWith1KeyGetterCallCount++;
				set => IndexerWith1KeySetterCallCount += value;
			}

			public virtual int this[int key1, int key2]
			{
				get => IndexerWith2KeysGetterCallCount++;
				set => IndexerWith2KeysSetterCallCount += value;
			}

			public virtual int this[int key1, int key2, int key3]
			{
				get => IndexerWith3KeysGetterCallCount++;
				set => IndexerWith3KeysSetterCallCount += value;
			}

			public virtual int this[int key1, int key2, int key3, int key4]
			{
				get => IndexerWith4KeysGetterCallCount++;
				set => IndexerWith4KeysSetterCallCount += value;
			}

			public virtual int this[int key1, int key2, int key3, int key4, int key5]
			{
				get => IndexerWith5KeysGetterCallCount++;
				set => IndexerWith5KeysSetterCallCount += value;
			}

			public virtual int this[string keyReturning2]
				=> 2;
		}
	}
}

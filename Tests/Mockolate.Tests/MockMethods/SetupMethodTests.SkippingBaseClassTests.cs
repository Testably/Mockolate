namespace Mockolate.Tests.MockMethods;

public sealed partial class SetupMethodTests
{
	public sealed class SkippingBaseClassTests
	{
		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task ReturnMethod_With1Parameter_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.ReturnMethodWith1Parameter(It.IsAny<int>()).SkippingBaseClass(skipBaseClass);

			sut.ReturnMethodWith1Parameter(1);

			await That(sut.ReturnMethodWith1ParameterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task ReturnMethod_With2Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.ReturnMethodWith2Parameters(It.IsAny<int>(), It.IsAny<int>()).SkippingBaseClass(skipBaseClass);

			sut.ReturnMethodWith2Parameters(1, 2);

			await That(sut.ReturnMethodWith2ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task ReturnMethod_With3Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.ReturnMethodWith3Parameters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
				.SkippingBaseClass(skipBaseClass);

			sut.ReturnMethodWith3Parameters(1, 2, 3);

			await That(sut.ReturnMethodWith3ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task ReturnMethod_With4Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.ReturnMethodWith4Parameters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
				.SkippingBaseClass(skipBaseClass);

			sut.ReturnMethodWith4Parameters(1, 2, 3, 4);

			await That(sut.ReturnMethodWith4ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task ReturnMethod_With5Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.ReturnMethodWith5Parameters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
				.SkippingBaseClass(skipBaseClass);

			sut.ReturnMethodWith5Parameters(1, 2, 3, 4, 5);

			await That(sut.ReturnMethodWith5ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task ReturnMethod_WithoutParameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.ReturnMethodWithoutParameters().SkippingBaseClass(skipBaseClass);

			sut.ReturnMethodWithoutParameters();

			await That(sut.ReturnMethodWithoutParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task VoidMethod_With1Parameter_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.VoidMethodWith1Parameter(It.IsAny<int>()).SkippingBaseClass(skipBaseClass);

			sut.VoidMethodWith1Parameter(1);

			await That(sut.VoidMethodWith1ParameterCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task VoidMethod_With2Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.VoidMethodWith2Parameters(It.IsAny<int>(), It.IsAny<int>()).SkippingBaseClass(skipBaseClass);

			sut.VoidMethodWith2Parameters(1, 2);

			await That(sut.VoidMethodWith2ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task VoidMethod_With3Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.VoidMethodWith3Parameters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
				.SkippingBaseClass(skipBaseClass);

			sut.VoidMethodWith3Parameters(1, 2, 3);

			await That(sut.VoidMethodWith3ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task VoidMethod_With4Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.VoidMethodWith4Parameters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
				.SkippingBaseClass(skipBaseClass);

			sut.VoidMethodWith4Parameters(1, 2, 3, 4);

			await That(sut.VoidMethodWith4ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task VoidMethod_With5Parameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.VoidMethodWith5Parameters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())
				.SkippingBaseClass(skipBaseClass);

			sut.VoidMethodWith5Parameters(1, 2, 3, 4, 5);

			await That(sut.VoidMethodWith5ParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		[Arguments(false, 1)]
		[Arguments(true, 0)]
		public async Task VoidMethod_WithoutParameters_ShouldCallTheBaseClassUnlessSkipped(bool skipBaseClass,
			int expectedCallCount)
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.VoidMethodWithoutParameters().SkippingBaseClass(skipBaseClass);

			sut.VoidMethodWithoutParameters();

			await That(sut.VoidMethodWithoutParametersCallCount).IsEqualTo(expectedCallCount);
		}

		[Test]
		public async Task WithoutArgument_ShouldSkipTheBaseClassAndReturnTheDefaultValue()
		{
			ChocolateKitchenBase sut = ChocolateKitchenBase.CreateMock();
			sut.Mock.Setup.MethodReturning2().SkippingBaseClass();

			int result = sut.MethodReturning2();

			await That(result).IsEqualTo(0);
		}

		public class ChocolateKitchenBase
		{
			public int VoidMethodWithoutParametersCallCount { get; private set; }
			public int VoidMethodWith1ParameterCallCount { get; private set; }
			public int VoidMethodWith2ParametersCallCount { get; private set; }
			public int VoidMethodWith3ParametersCallCount { get; private set; }
			public int VoidMethodWith4ParametersCallCount { get; private set; }
			public int VoidMethodWith5ParametersCallCount { get; private set; }
			public int ReturnMethodWithoutParametersCallCount { get; private set; }
			public int ReturnMethodWith1ParameterCallCount { get; private set; }
			public int ReturnMethodWith2ParametersCallCount { get; private set; }
			public int ReturnMethodWith3ParametersCallCount { get; private set; }
			public int ReturnMethodWith4ParametersCallCount { get; private set; }
			public int ReturnMethodWith5ParametersCallCount { get; private set; }

			public virtual void VoidMethodWithoutParameters()
				=> VoidMethodWithoutParametersCallCount++;

			public virtual void VoidMethodWith1Parameter(int p1)
				=> VoidMethodWith1ParameterCallCount++;

			public virtual void VoidMethodWith2Parameters(int p1, int p2)
				=> VoidMethodWith2ParametersCallCount++;

			public virtual void VoidMethodWith3Parameters(int p1, int p2, int p3)
				=> VoidMethodWith3ParametersCallCount++;

			public virtual void VoidMethodWith4Parameters(int p1, int p2, int p3, int p4)
				=> VoidMethodWith4ParametersCallCount++;

			public virtual void VoidMethodWith5Parameters(int p1, int p2, int p3, int p4, int p5)
				=> VoidMethodWith5ParametersCallCount++;

			public virtual int ReturnMethodWithoutParameters()
				=> ReturnMethodWithoutParametersCallCount++;

			public virtual int ReturnMethodWith1Parameter(int p1)
				=> ReturnMethodWith1ParameterCallCount++;

			public virtual int ReturnMethodWith2Parameters(int p1, int p2)
				=> ReturnMethodWith2ParametersCallCount++;

			public virtual int ReturnMethodWith3Parameters(int p1, int p2, int p3)
				=> ReturnMethodWith3ParametersCallCount++;

			public virtual int ReturnMethodWith4Parameters(int p1, int p2, int p3, int p4)
				=> ReturnMethodWith4ParametersCallCount++;

			public virtual int ReturnMethodWith5Parameters(int p1, int p2, int p3, int p4, int p5)
				=> ReturnMethodWith5ParametersCallCount++;

			public virtual int MethodReturning2() => 2;
		}
	}
}

using Mockolate.Exceptions;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Behavior;

public sealed partial class MockBehaviorTests
{
	public sealed class SkipInteractionRecordingTests
	{
		[Test]
		public async Task Default_ShouldBeFalse()
		{
			MockBehavior sut = MockBehavior.Default;

			await That(sut.SkipInteractionRecording).IsFalse();
		}

		[Test]
		public async Task SkippingInteractionRecording_ShouldSupportFluentSyntax()
		{
			MockBehavior sut = MockBehavior.Default.SkippingInteractionRecording();

			await That(sut.SkipInteractionRecording).IsTrue();
		}

		[Test]
		public async Task SkippingInteractionRecording_WithFalse_ShouldEnableRecording()
		{
			MockBehavior sut = MockBehavior.Default
				.SkippingInteractionRecording()
				.SkippingInteractionRecording(false);

			await That(sut.SkipInteractionRecording).IsFalse();
		}

		[Test]
		public async Task Indexer_WhenSkipping_ShouldStillStoreAndReturnValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
			sut[7] = "hello";

			string result = sut[7];

			await That(result).IsEqualTo("hello");
		}

		[Test]
		public async Task Method_WhenSkipping_ShouldStillReturnSetupValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
			sut.Mock.Setup.IsInStock(It.IsAny<int>()).Returns(true);

			bool result = sut.IsInStock(42);

			await That(result).IsTrue();
		}

		[Test]
		public async Task WhenSkipping_ShouldNotRecordAnyInteraction()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
			sut.Mock.Setup.IsOpen.InitializeWith(true);
			sut.Mock.Setup.IsInStock(It.IsAny<int>()).Returns(true);

			_ = sut.IsOpen;
			sut.IsOpen = false;
			_ = sut.IsInStock(1);

			IMockInteractions interactions = ((IMock)sut).MockRegistry.Interactions;
			await That(interactions.Count).IsEqualTo(0);
		}

		[Test]
		public async Task PropertyGetter_WhenSkipping_ShouldStillReturnSetupValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
			sut.Mock.Setup.IsOpen.InitializeWith(true);

			bool result = sut.IsOpen;

			await That(result).IsTrue();
		}

		[Test]
		public async Task PropertySetter_WhenSkipping_ShouldStillStoreValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
			sut.Mock.Setup.IsOpen.InitializeWith(false);

			sut.IsOpen = true;
			bool result = sut.IsOpen;

			await That(result).IsTrue();
		}

		[Test]
		public async Task Verify_WhenSkipping_ShouldThrow()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
			sut.Mock.Setup.IsOpen.InitializeWith(true);

			_ = sut.IsOpen;

			await That(async () => await That(sut.Mock.Verify.IsOpen.Got()).Exactly(1))
				.Throws<MockException>()
				.WithMessage("*SkipInteractionRecording*").AsWildcard();
		}

		[Test]
		public async Task WithRecordingEnabled_ShouldRecordAsBefore()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default);
			sut.Mock.Setup.IsOpen.InitializeWith(true);

			_ = sut.IsOpen;
			_ = sut.IsOpen;

			await That(sut.Mock.Verify.IsOpen.Got()).Exactly(2);
		}
	}
}

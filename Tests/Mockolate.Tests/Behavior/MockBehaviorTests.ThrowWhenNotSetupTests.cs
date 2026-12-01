using Mockolate.Exceptions;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Behavior;

public sealed partial class MockBehaviorTests
{
	public sealed class ThrowWhenNotSetupTests
	{
		[Test]
		public async Task ThrowingWhenNotSetup_ShouldSetThrowWhenNotSetup()
		{
			MockBehavior sut = MockBehavior.Default;

			MockBehavior result = sut.ThrowingWhenNotSetup();

			await That(result.ThrowWhenNotSetup).IsTrue();
		}

		[Test]
		public async Task ThrowingWhenNotSetup_WithFalse_ShouldUpdateThrowWhenNotSetup()
		{
			bool initializedValue = true;
			MockBehavior sut = MockBehavior.Default.ThrowingWhenNotSetup(initializedValue);

			MockBehavior result = sut.ThrowingWhenNotSetup(false);

			await That(result.ThrowWhenNotSetup).IsFalse();
		}

		[Test]
		public async Task WhenFalse_ShouldReturnDefaultValueInNotSetupMethods()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default with
			{
				ThrowWhenNotSetup = false,
			});

			string result = sut.GetLabel(5);

			await That(result).IsEqualTo("");
		}

		[Test]
		public async Task WhenTrue_ShouldThrowMockNotSetupException()
		{
			IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default with
			{
				ThrowWhenNotSetup = true,
			});

			void Act()
			{
				sut.GetLabel(5);
			}

			await That(Act).Throws<MockNotSetupException>()
				.WithMessage(
					"The method 'global::Mockolate.TestHelpers.IChocolateShop.GetLabel(int)' was invoked without prior setup.");
		}
	}
}

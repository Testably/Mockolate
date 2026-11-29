using Mockolate.Exceptions;
using Mockolate.Setup;
using Mockolate.TestHelpers;
using Mockolate.Verify;

namespace Mockolate.Tests.Mocks;

public sealed partial class MockExtensionsTests
{
	public sealed class VerifySetupTests
	{
		[Test]
		public async Task WhenMethodSetupIsNotVerifiable_ShouldThrowMockException()
		{
			ChocolateShopBase sut = ChocolateShopBase.CreateMock();
			IMethodSetup setup = new UnverifiableMethodSetup();

			void Act()
			{
				sut.Mock.VerifySetup(setup).Never();
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The setup is not verifiable.");
		}

		[Test]
		public async Task WhenSubjectIsNoMock_ShouldThrowMockException()
		{
			ChocolateShopBase mock = ChocolateShopBase.CreateMock();
			IMethodSetup setup = mock.Mock.Setup.Order(Match.AnyParameters());
			ChocolateShopBase sut = new();

			void Act()
			{
				sut.Mock.VerifySetup(setup).Never();
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The subject is no mock.");
		}

		private sealed class UnverifiableMethodSetup : IMethodSetup
		{
			public string Name { get; } = "Foo";
		}
	}
}

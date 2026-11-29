using Mockolate.Exceptions;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.MockProperties;

public sealed partial class VerifyGotTests
{
	[Test]
	public async Task ShouldIncreaseInvocationCountOfGetter()
	{
		IChocolateRegister sut = IChocolateRegister.CreateMock();

		_ = sut.Balance;

		await That(sut.Mock.Verify.Balance.Got()).Once();
		await That(sut.Mock.Verify.Balance.Set(It.IsAny<int>())).Never();
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task WhenNotSetup_ShouldThrowMockNotSetupExceptionOnlyIfConfigured(bool throwWhenNotSetup)
	{
		IChocolateRegister sut = IChocolateRegister.CreateMock(MockBehavior.Default with
		{
			ThrowWhenNotSetup = throwWhenNotSetup,
		});

		void Act()
		{
			_ = sut.IsOpen;
		}

		await That(Act).Throws<MockNotSetupException>().OnlyIf(throwWhenNotSetup)
			.WithMessage("""
			             The property 'global::Mockolate.TestHelpers.IChocolateRegister.IsOpen' was accessed without prior setup.
			             """);
	}
}

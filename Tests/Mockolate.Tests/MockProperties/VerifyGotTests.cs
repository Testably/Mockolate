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
}

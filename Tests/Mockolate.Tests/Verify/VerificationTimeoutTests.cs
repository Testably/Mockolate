using aweXpect.Chronology;
using Mockolate.Exceptions;
using Mockolate.TestHelpers;
using Mockolate.Verify;

namespace Mockolate.Tests.Verify;

public sealed partial class VerificationTimeoutTests
{
	[Test]
	public async Task Within_WhenVerifiedWithACount_ShouldMarkMatchingInteractionsAsVerified()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		sut.Mock.Setup.IsOpen.InitializeWith(true);
		_ = sut.IsOpen;

		sut.Mock.Verify.IsOpen.Got().Within(10.Milliseconds()).Exactly(1);

		IMockInteractions interactions = ((IMock)sut).MockRegistry.Interactions;
		await That(interactions.GetUnverifiedInteractions()).IsEmpty();
	}

	[Test]
	public async Task Within_WhenVerifyingAPredicate_ShouldMarkMatchingInteractionsAsVerified()
	{
		// Pins the `_interactions.Verified(matchingInteractions);` call inside Awaitable's
		// IVerificationResult.Verify (the records-array path). Statement-removal would skip the
		// bookkeeping and leave the matching record in the unverified set, but the predicate
		// still returns true, so the failure surfaces only via GetUnverifiedInteractions().
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);

		VerificationResult<Mock.IMockVerifyForIChocolateDispenser> result =
			sut.Mock.Verify.Dispense(Match.AnyParameters()).Within(50.Milliseconds());

		bool verified = ((IVerificationResult)result).Verify(arr => arr.Length > 0);

		await That(verified).IsTrue();
		IMockInteractions interactions = ((IMock)sut).MockRegistry.Interactions;
		await That(interactions.GetUnverifiedInteractions()).IsEmpty();
	}

	[Test]
	public async Task Within_WithRecordingDisabled_ShouldThrowMockException()
	{
		IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
		sut.Mock.Setup.IsOpen.InitializeWith(true);
		_ = sut.IsOpen;

		void Act()
		{
			sut.Mock.Verify.IsOpen.Got().Within(10.Milliseconds()).Exactly(1);
		}

		await That(Act).Throws<MockException>()
			.WithMessage("*interaction recording is disabled*").AsWildcard();
	}
}

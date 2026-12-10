using System.Diagnostics;
using System.Threading;
using aweXpect.Chronology;
using Mockolate.Interactions;
using Mockolate.Verify;

namespace Mockolate.Internal.Tests.Internals;

public sealed partial class OrderedVerificationTests
{
	[Test]
	[Arguments(3000, 1000, 2000)]
	[Arguments(3000, 3000, 0)]
	[Arguments(3000, 5000, 0)]
	[Arguments(-1, 5000, -1)]
	public async Task GetRemaining_ShouldSubtractTheElapsedTimeFromTheTimeout(int timeoutMs, int elapsedMs,
		int expectedMs)
	{
		TimeSpan result = OrderedVerification.GetRemaining(
			TimeSpan.FromMilliseconds(timeoutMs), TimeSpan.FromMilliseconds(elapsedMs));

		await That(result).IsEqualTo(TimeSpan.FromMilliseconds(expectedMs));
	}

	[Test]
	public async Task VerifyStep_WhenALaterStepFails_ShouldWaitWithTheTimeSinceTheEarlierWaitStarted()
	{
		OrderedVerification sut = new();
		WaitingStep wait = new(isMatch: true);

		sut.VerifyStep(wait, _ => true);
		Stopwatch sinceWaitStarted = Stopwatch.StartNew();
		SpinWait.SpinUntil(() => sinceWaitStarted.Elapsed >= 100.Milliseconds());
		bool result = sut.VerifyStep(new Step(isMatch: false), _ => false);

		await That(result).IsFalse();
		await That(wait.Elapsed).IsNotNull().And.IsGreaterThanOrEqualTo(100.Milliseconds())
			.Because("the following step only gets the time that is left of the earlier wait");
	}

	[Test]
	public async Task VerifyStep_WhenALaterStepHasItsOwnWait_ShouldShareItsWaitInstead()
	{
		OrderedVerification sut = new();
		WaitingStep firstWait = new(isMatch: true);
		WaitingStep secondWait = new(isMatch: true);

		sut.VerifyStep(firstWait, _ => true);
		sut.VerifyStep(secondWait, _ => true);
		sut.VerifyStep(new Step(isMatch: false), _ => false);

		await That(firstWait.Elapsed).IsNull();
		await That(secondWait.Elapsed).IsNotNull();
	}

	private class Step(bool isMatch) : IVerificationResult
	{
		public string Expectation => "";
		public IMockInteractions Interactions { get; } = new MockInteractions(0);
		public bool Verify(Func<IInteraction[], bool> predicate) => isMatch;
	}

	private sealed class WaitingStep(bool isMatch) : Step(isMatch), IVerificationWait
	{
		public TimeSpan? Elapsed { get; private set; }

		public bool WaitUntil(IMockInteractions interactions, Func<bool> check, TimeSpan elapsed)
		{
			Elapsed = elapsed;
			return check();
		}
	}
}

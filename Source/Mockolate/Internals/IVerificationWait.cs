using System;
using System.Diagnostics;
using Mockolate.Exceptions;
using Mockolate.Interactions;
using Mockolate.Verify;

namespace Mockolate.Internals;

/// <summary>
///     A verification result that waits for interactions, configured with <c>Within</c> or <c>WithCancellation</c>.
/// </summary>
internal interface IVerificationWait
{
	/// <summary>
	///     Re-runs the <paramref name="check" /> whenever an interaction is added to the <paramref name="interactions" />,
	///     until it succeeds or the configured timeout, reduced by the already <paramref name="elapsed" /> time, or the
	///     cancellation stops the wait.
	/// </summary>
	/// <exception cref="MockVerificationTimeoutException">The wait timed out or was cancelled.</exception>
	bool WaitUntil(IMockInteractions interactions, Func<bool> check, TimeSpan elapsed);
}

/// <summary>
///     Verifies the steps of an ordered verification (<c>Then</c>).
/// </summary>
/// <remarks>
///     A step with its own <c>Within</c> or <c>WithCancellation</c> starts a deadline. The following steps without
///     their own wait share it: they only wait for the time that remains, so that a <c>Within</c> on the first step
///     covers the rest of the chain.
/// </remarks>
internal sealed class OrderedVerification
{
	private IVerificationWait? _wait;
	private long _waitStarted;

	/// <summary>
	///     Verifies the <paramref name="step" /> with the <paramref name="predicate" />, which is re-run against the
	///     current interactions until it succeeds while the step waits.
	/// </summary>
	/// <exception cref="MockVerificationTimeoutException">The wait timed out or was cancelled.</exception>
	internal bool VerifyStep(IVerificationResult step, Func<IInteraction[], bool> predicate)
	{
		if (step is IVerificationWait ownWait)
		{
			_wait = ownWait;
			_waitStarted = Stopwatch.GetTimestamp();
			return step.Verify(predicate);
		}

		if (step.Verify(predicate))
		{
			return true;
		}

		if (_wait is null)
		{
			return false;
		}

		TimeSpan elapsed = TimeSpan.FromSeconds((Stopwatch.GetTimestamp() - _waitStarted) / (double)Stopwatch.Frequency);
		return _wait.WaitUntil(step.Interactions, () => step.Verify(predicate), elapsed);
	}
}

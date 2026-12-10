using System;
using Mockolate.Exceptions;
using Mockolate.Interactions;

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

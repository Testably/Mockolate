using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Mockolate.Exceptions;
using Mockolate.Interactions;
using Mockolate.Internals;

namespace Mockolate.Verify;

#pragma warning disable MA0038 // Make method static (deprecated, use CA1822 instead)
/// <summary>
///     Count-assertion extensions on <see cref="VerificationResult{TVerify}" /> that turn a recorded interaction set
///     into a pass/fail check (for example <c>.Once()</c>, <c>.AtLeast(3)</c>, <c>.Then(...)</c>).
/// </summary>
/// <remarks>
///     These methods are the terminators of a verification chain: each one either returns normally when the observed
///     interactions match the expectation, or throws a <see cref="MockVerificationException" />. Use <c>Within</c> or
///     <c>WithCancellation</c> on the <see cref="VerificationResult{TVerify}" /> before a terminator to wait for
///     interactions produced on a background thread.
/// </remarks>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public static class VerificationResultExtensions
{
	private static string ToTimes(this int amount, string verb = "")
		=> (amount, verb) switch
		{
			(0, "") => "never",
			(1, "") => "once",
			(2, "") => "twice",
			(_, "") => FormattableString.Invariant($"{amount} times"),
			(0, _) => $"never {verb}",
			(1, _) => $"{verb} once",
			(2, _) => $"{verb} twice",
			(_, _) => FormattableString.Invariant($"{verb} {amount} times"),
		};

	/// <summary>
	///     Routes count terminators to the allocation-free fast path when the result implements
	///     <see cref="ICountVerifiable" />; otherwise falls back to materialising the matching
	///     interactions through <see cref="IVerificationResult.Verify" /> and counting them. Lets
	///     external implementers of <see cref="IVerificationResult" /> remain whole-interface
	///     implementable while still letting the framework's own results take the fast path.
	/// </summary>
	internal static bool VerifyCount(this IVerificationResult result, Func<int, bool> countPredicate)
		=> result is ICountVerifiable countVerifiable
			? countVerifiable.VerifyCount(countPredicate)
			: result.Verify(arr => countPredicate(arr.Length));

	/// <summary>
	///     Checks that the count of the matching interactions lies between <paramref name="minimum" /> and
	///     <paramref name="maximum" /> (both inclusive), without a delegate or a closure on the fast path.
	/// </summary>
	private static bool VerifyCount(this IVerificationResult result, int minimum, int maximum, out int found)
		=> result is ICountVerifiable countVerifiable
			? countVerifiable.VerifyCount(minimum, maximum, out found)
			: VerifyCountByInteractions(result, minimum, maximum, out found);

	private static bool VerifyCountByInteractions(IVerificationResult result, int minimum, int maximum,
		out int found)
	{
		int count = 0;
		bool isValid = result.Verify(arr =>
		{
			count = arr.Length;
			return count >= minimum && count <= maximum;
		});
		found = count;
		return isValid;
	}

	private static void AssertCount(IVerificationResult result, int minimum, int maximum, string qualifier,
		int times)
	{
		try
		{
			if (!result.VerifyCount(minimum, maximum, out int found))
			{
				throw new MockVerificationException(
					$"Expected that mock {result.Expectation} {qualifier} {times.ToTimes()}, but it {found.ToTimes("did")}.");
			}
		}
		catch (MockVerificationTimeoutException timeoutException)
		{
			throw new MockVerificationException(
				$"Expected that mock {result.Expectation} {qualifier} {times.ToTimes()}, but {timeoutException.Message}.", timeoutException);
		}
	}

	extension<TMock>(VerificationResult<TMock> verificationResult)
	{
		/// <summary>
		///     Asserts that the verified interaction occurred at least <paramref name="times" /> times.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction occurred fewer than <paramref name="times" /> times,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void AtLeast(int times)
			=> AssertCount(verificationResult, times, int.MaxValue, "at least", times);

		/// <summary>
		///     Asserts that the verified interaction occurred at least once.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction did not occur,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void AtLeastOnce()
			=> AssertCount(verificationResult, 1, int.MaxValue, "at least", 1);

		/// <summary>
		///     Asserts that the verified interaction occurred at least twice.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction occurred fewer than two times,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void AtLeastTwice()
			=> AssertCount(verificationResult, 2, int.MaxValue, "at least", 2);

		/// <summary>
		///     Asserts that the verified interaction occurred at most <paramref name="times" /> times.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction occurred more than <paramref name="times" /> times,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void AtMost(int times)
			=> AssertCount(verificationResult, int.MinValue, times, "at most", times);

		/// <summary>
		///     Asserts that the verified interaction occurred between <paramref name="minimum" /> and
		///     <paramref name="maximum" /> times, inclusive.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction count falls outside the
		///     <paramref name="minimum" />-<paramref name="maximum" /> range,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		/// <exception cref="ArgumentOutOfRangeException">
		///     Thrown when <paramref name="minimum" /> is negative or <paramref name="maximum" /> is less than
		///     <paramref name="minimum" />.
		/// </exception>
		public void Between(int minimum, int maximum)
		{
			if (minimum < 0)
			{
				// ReSharper disable once LocalizableElement
				throw new ArgumentOutOfRangeException(nameof(minimum), "Minimum value must be non-negative.");
			}

			if (maximum < minimum)
			{
				throw new ArgumentOutOfRangeException(nameof(maximum),
					// ReSharper disable once LocalizableElement
					"Maximum value must be greater than or equal to minimum.");
			}

			IVerificationResult result = verificationResult;
			try
			{
				if (!result.VerifyCount(minimum, maximum, out int found))
				{
					throw new MockVerificationException(
						FormattableString.Invariant($"Expected that mock {result.Expectation} between {minimum} and {maximum} times, but it {found.ToTimes("did")}."));
				}
			}
			catch (MockVerificationTimeoutException timeoutException)
			{
				throw new MockVerificationException(
					FormattableString.Invariant($"Expected that mock {result.Expectation} between {minimum} and {maximum} times, but {timeoutException.Message}."), timeoutException);
			}
		}

		/// <summary>
		///     Asserts that the verified interaction occurred at most once.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction occurred more than once, or when a preceding <c>Within</c> or
		///     <c>WithCancellation</c> causes verification to time out or be cancelled.
		/// </exception>
		public void AtMostOnce()
			=> AssertCount(verificationResult, int.MinValue, 1, "at most", 1);

		/// <summary>
		///     Asserts that the verified interaction occurred at most twice.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction occurred more than two times, or when verification fails because a
		///     configured wait or cancellation condition times out or is cancelled.
		/// </exception>
		public void AtMostTwice()
			=> AssertCount(verificationResult, int.MinValue, 2, "at most", 2);

		/// <summary>
		///     Asserts that the verified interaction occurred exactly <paramref name="times" /> times.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction count is not equal to <paramref name="times" />,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void Exactly(int times)
			=> AssertCount(verificationResult, times, times, "exactly", times);

		/// <summary>
		///     Asserts that the verified interaction never occurred.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction occurred at least once,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void Never()
		{
			IVerificationResult result = verificationResult;
			try
			{
				if (!result.VerifyCount(0, 0, out int found))
				{
					throw new MockVerificationException(
						$"Expected that mock {0.ToTimes()} {result.Expectation}, but it {found.ToTimes("did")}.");
				}
			}
			catch (MockVerificationTimeoutException timeoutException)
			{
				throw new MockVerificationException(
					$"Expected that mock {0.ToTimes()} {result.Expectation}, but {timeoutException.Message}.", timeoutException);
			}
		}

		/// <summary>
		///     Asserts that the verified interaction occurred exactly once.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction did not occur exactly once,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void Once()
			=> AssertCount(verificationResult, 1, 1, "exactly", 1);

		/// <summary>
		///     Asserts that the verified interaction occurred exactly twice.
		/// </summary>
		/// <exception cref="MockVerificationException">
		///     Thrown when the verified interaction did not occur exactly two times,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void Twice()
			=> AssertCount(verificationResult, 2, 2, "exactly", 2);

		/// <summary>
		///     Verifies that the mock was invoked according to the <paramref name="predicate" />.
		/// </summary>
		/// <param name="predicate">
		///     Receives the actual number of matching interactions and returns <see langword="true" /> if that count is
		///     acceptable.
		/// </param>
		/// <param name="doNotPopulateThisValue">
		///     Populated by the compiler via <see cref="System.Runtime.CompilerServices.CallerArgumentExpressionAttribute" />
		///     to include the source expression of <paramref name="predicate" /> in failure messages.
		/// </param>
		/// <exception cref="MockVerificationException">
		///     Thrown when <paramref name="predicate" /> returns <see langword="false" /> for the observed count,
		///     or when a <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> timeout elapses first.
		/// </exception>
		public void Times(Func<int, bool> predicate,
			[CallerArgumentExpression("predicate")]
			string doNotPopulateThisValue = "")
		{
			IVerificationResult result = verificationResult;
			try
			{
				int found = 0;
				if (!result.VerifyCount(count =>
				    {
					    found = count;
					    return predicate(count);
				    }))
				{
					throw new MockVerificationException(
						$"Expected that mock {result.Expectation} according to the predicate {doNotPopulateThisValue}, but it {found.ToTimes("did")}.");
				}
			}
			catch (MockVerificationTimeoutException timeoutException)
			{
				throw new MockVerificationException(
					$"Expected that mock {result.Expectation} according to the predicate {doNotPopulateThisValue}, but {timeoutException.Message}.", timeoutException);
			}
		}

		/// <summary>
		///     Asserts that the current verification and each of the <paramref name="orderedChecks" /> occurred in the
		///     specified order.
		/// </summary>
		/// <remarks>
		///     With <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> or
		///     <see cref="VerificationResult{TVerify}.WithCancellation(CancellationToken)" />, each verification waits for a
		///     matching interaction after the one of the previous verification. A verification without its own wait shares the
		///     deadline of the previous one, so <c>Within</c> on the first verification limits the time for the whole chain.
		/// </remarks>
		/// <param name="orderedChecks">
		///     Each callback returns a follow-up <see cref="VerificationResult{TVerify}" />; that interaction must have been
		///     recorded strictly after the previous verification in the chain for the assertion to pass.
		/// </param>
		/// <exception cref="MockVerificationException">
		///     Thrown when the expected interactions did not occur in the given order
		///     (for example, a later interaction was recorded before an earlier one, or was missing),
		///     or when a <c>Within</c> timeout elapses or a <c>WithCancellation</c> token is cancelled first.
		/// </exception>
		public void Then(params Func<TMock, VerificationResult<TMock>>[] orderedChecks)
		{
			TMock mockVerify = ((IVerificationResult<TMock>)verificationResult).Object;
			VerifyInOrderOnOneMock(verificationResult, orderedChecks.Length, i => orderedChecks[i](mockVerify));
		}

		/// <summary>
		///     Asserts that the current verification, <paramref name="next" /> and each of the <paramref name="more" />
		///     verifications occurred in the specified order, also when they belong to different mocks.
		/// </summary>
		/// <remarks>
		///     The order of calls on different mocks is only known while it is tracked: call <c>TrackCallOrder</c> on
		///     one of the mocks with the others (<c>sut.Mock.TrackCallOrder(other.Mock)</c>) before the calls. Only the
		///     calls until the returned scope is disposed are compared.
		///     <para />
		///     With <see cref="VerificationResult{TVerify}.Within(TimeSpan)" /> or
		///     <see cref="VerificationResult{TVerify}.WithCancellation(CancellationToken)" />, each verification waits for a
		///     matching interaction after the one of the previous verification. A verification without its own wait shares the
		///     deadline of the previous one, so <c>Within</c> on the first verification limits the time for the whole chain.
		/// </remarks>
		/// <param name="next">The verification whose interaction must have been recorded after the current one.</param>
		/// <param name="more">Further verifications, each recorded after the previous one.</param>
		/// <exception cref="MockVerificationException">
		///     Thrown when the expected interactions did not occur in the given order,
		///     or when a <c>Within</c> timeout elapses or a <c>WithCancellation</c> token is cancelled first.
		/// </exception>
		/// <exception cref="MockException">
		///     Thrown when the verifications belong to different mocks whose call order was not tracked together.
		/// </exception>
		public void Then(IVerificationResult next, params IVerificationResult[] more)
		{
			IVerificationResult[] steps = [verificationResult, next, ..more,];
			if (steps.All(step => ReferenceEquals(step.Interactions, steps[0].Interactions)))
			{
				VerifyInOrderOnOneMock(steps[0], steps.Length - 1, i => steps[i + 1]);
			}
			else
			{
				CallOrderTracker.VerifyInOrder(steps);
			}
		}
	}

	private static void VerifyInOrderOnOneMock(IVerificationResult first, int followingCount,
		Func<int, IVerificationResult> getFollowing)
	{
		List<string> expectations = [];
		string? error = null;
		MockVerificationTimeoutException? timeoutException = null;
		OrderedVerification ordered = new();
		int after = -1;
		IVerificationResult result = first;
		for (int i = 0;; i++)
		{
			expectations.Add(result.Expectation);
			if (error is null)
			{
				error = VerifyStepOnOneMock(ordered, first.Interactions, result, ref after, ref timeoutException);
			}
			else
			{
				// An earlier step already failed: only mark the matching interactions as verified, without waiting.
				_ = result.Verify(_ => true);
			}

			if (i == followingCount)
			{
				break;
			}

			result = getFollowing(i);
		}

		if (error is not null)
		{
			string message = $"Expected that mock {string.Join(", then ", expectations)} in order, but {error}.";
			throw timeoutException is null
				? new MockVerificationException(message)
				: new MockVerificationException(message, timeoutException);
		}
	}

	/// <summary>
	///     Verifies that the <paramref name="step" /> matched an interaction after the position
	///     <paramref name="after" /> in the <paramref name="interactions" /> and advances <paramref name="after" /> to it.
	/// </summary>
	/// <returns>The reason why the step failed, or <see langword="null" /> when it succeeded.</returns>
	private static string? VerifyStepOnOneMock(OrderedVerification ordered, IMockInteractions interactions,
		IVerificationResult step, ref int after, ref MockVerificationTimeoutException? timeoutException)
	{
		int previous = after;
		int found = -1;
		bool hasMatches = false;
		try
		{
			// The predicate is re-run while the step waits, so it only reads its state and works on a fresh
			// snapshot of the interactions each time; `after` is only advanced once the step succeeded.
			if (ordered.VerifyStep(step, matching =>
			    {
				    hasMatches = matching.Length > 0;
				    found = FindFirstAfter(interactions.ToArray(), matching, previous);
				    return found >= 0;
			    }))
			{
				after = found;
				return null;
			}
		}
		catch (MockVerificationTimeoutException exception)
		{
			timeoutException = exception;
			return hasMatches
				? $"{exception.Message} waiting until it {step.Expectation} (a matching call was recorded too early)"
				: $"{exception.Message} waiting until it {step.Expectation}";
		}

		return hasMatches
			? $"it {step.Expectation} too early"
			: $"it {step.Expectation} not at all";
	}

	/// <summary>
	///     Returns the first position after <paramref name="after" /> in the <paramref name="snapshot" /> whose
	///     interaction is one of the <paramref name="matching" /> interactions, or <c>-1</c> if there is none.
	/// </summary>
	/// <remarks>
	///     The membership check uses reference equality, but the search is positional: repeated entries with the same
	///     reference (e.g. shared property-getter access singletons) still resolve to distinct positions, because each
	///     step continues after the position that the previous step matched.
	/// </remarks>
	private static int FindFirstAfter(IInteraction[] snapshot, IInteraction[] matching, int after)
	{
		if (matching.Length == 0)
		{
			return -1;
		}

		HashSet<IInteraction> matched = new(matching);
		for (int i = after + 1; i < snapshot.Length; i++)
		{
			if (matched.Contains(snapshot[i]))
			{
				return i;
			}
		}

		return -1;
	}
}
#pragma warning restore MA0038 // Make method static (deprecated, use CA1822 instead)

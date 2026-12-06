using System.Threading;
using aweXpect.Chronology;
using Mockolate.Exceptions;
using Mockolate.TestHelpers;
using Mockolate.Verify;

namespace Mockolate.Tests.Verify;

public sealed partial class VerificationResultExtensionsTests
{
	[Test]
	[Arguments(0, 0, true)]
	[Arguments(2, 3, false)]
	[Arguments(2, 2, true)]
	[Arguments(2, 1, true)]
	public async Task AtLeast_ShouldThrowWhenCalledLessOften(int count, int times, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).AtLeast(times);
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at least 3 times, but it did twice.");
	}

	[Test]
	public async Task AtLeast_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).AtLeast(5);
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at least 5 times, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, false)]
	[Arguments(1, true)]
	[Arguments(2, true)]
	[Arguments(3, true)]
	public async Task AtLeastOnce_ShouldThrowWhenNeverCalled(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).AtLeastOnce();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at least once, but it never did.");
	}

	[Test]
	public async Task AtLeastOnce_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).AtLeastOnce();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at least once, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, false)]
	[Arguments(1, false)]
	[Arguments(2, true)]
	[Arguments(3, true)]
	public async Task AtLeastTwice_ShouldThrowWhenCalledLessThanTwice(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).AtLeastTwice();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at least twice, but it {count switch { 0 => "never did", _ => "did once", }}.");
	}

	[Test]
	public async Task AtLeastTwice_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).AtLeastTwice();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at least twice, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, 0, true)]
	[Arguments(2, 1, false)]
	[Arguments(2, 2, true)]
	[Arguments(2, 3, true)]
	public async Task AtMost_ShouldThrowWhenCalledMoreOften(int count, int times, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).AtMost(times);
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at most once, but it did twice.");
	}

	[Test]
	public async Task AtMost_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, 5);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).AtMost(4);
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at most 4 times, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, true)]
	[Arguments(1, true)]
	[Arguments(2, false)]
	[Arguments(3, false)]
	public async Task AtMostOnce_ShouldThrowWhenCalledMoreThanOnce(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).AtMostOnce();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at most once, but it did {(count == 2 ? "twice" : $"{count} times")}.");
	}

	[Test]
	public async Task AtMostOnce_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, 2);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).AtMostOnce();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at most once, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, true)]
	[Arguments(1, true)]
	[Arguments(2, true)]
	[Arguments(3, false)]
	public async Task AtMostTwice_ShouldThrowWhenCalledMoreThanTwice(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).AtMostTwice();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at most twice, but it did {count} times.");
	}

	[Test]
	public async Task AtMostTwice_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, 3);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).AtMostTwice();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) at most twice, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, 0, 0, true)]
	[Arguments(1, 0, 2, true)]
	[Arguments(2, 0, 2, true)]
	[Arguments(3, 2, 5, true)]
	[Arguments(1, 2, 5, false)]
	[Arguments(6, 2, 5, false)]
	[Arguments(2, 2, 2, true)]
	public async Task Between_ShouldThrowWhenTheCountIsOutsideTheRange(int count, int minimum, int maximum, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Between(minimum, maximum);
		}

		string expectedDidTimes = count switch
		{
			0 => "never did",
			1 => "did once",
			2 => "did twice",
			_ => $"did {count} times",
		};

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) between {minimum} and {maximum} times, but it {expectedDidTimes}.");
	}

	[Test]
	public async Task Between_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).Between(3, 5);
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) between 3 and 5 times, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	public async Task Between_WithMaximumLessThanMinimum_ShouldThrowArgumentOutOfRangeException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Between(5, 2);
		}

		await That(Act).Throws<ArgumentOutOfRangeException>()
			.WithParamName("maximum").And
			.WithMessage("Maximum value must be greater than or equal to minimum.").AsPrefix();
	}

	[Test]
	public async Task Between_WithNegativeMinimum_ShouldThrowArgumentOutOfRangeException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Between(-1, 5);
		}

		await That(Act).Throws<ArgumentOutOfRangeException>()
			.WithParamName("minimum").And
			.WithMessage("Minimum value must be non-negative.").AsPrefix();
	}

	[Test]
	[Arguments(0, 0, true)]
	[Arguments(2, 3, false)]
	[Arguments(2, 2, true)]
	[Arguments(2, 1, false)]
	public async Task Exactly_ShouldThrowWhenTheCountDiffers(int count, int times, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Exactly(times);
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) exactly {(times == 1 ? "once" : $"{times} times")}, but it did twice.");
	}

	[Test]
	public async Task Exactly_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).Exactly(3);
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) exactly 3 times, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, true)]
	[Arguments(1, false)]
	[Arguments(2, false)]
	[Arguments(3, false)]
	public async Task Never_ShouldThrowWhenCalled(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Never();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock never invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()), but it did {count switch { 1 => "once", 2 => "twice", _ => $"{count} times", }}.");
	}

	[Test]
	public async Task Never_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, 1);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).Never();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock never invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()), but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, false)]
	[Arguments(1, true)]
	[Arguments(2, false)]
	[Arguments(3, false)]
	public async Task Once_ShouldThrowWhenNotCalledExactlyOnce(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Once();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) exactly once, but it {count switch { 0 => "never did", 2 => "did twice", _ => $"did {count} times", }}.");
	}

	[Test]
	public async Task Once_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).Once();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) exactly once, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	public void Then_WithRepeatedPropertyReads_ShouldMatchEachReadSeparately()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		_ = sut.TotalDispensed;
		sut.Dispense("Dark", 1);
		_ = sut.TotalDispensed;

		sut.Mock.Verify.TotalDispensed.Got()
			.Then(m => m.TotalDispensed.Got());
	}

	[Test]
	public async Task Then_ShouldVerifyInOrder()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);
		sut.Dispense("Dark", 2);
		sut.Dispense("Dark", 3);
		sut.Dispense("Dark", 4);

		sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(3))
			.Then(m => m.Dispense(It.IsAny<string>(), It.Is(4)));

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(2))
				.Then(m => m.Dispense(It.IsAny<string>(), It.Is(1)));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), 2), then invoked method Dispense(It.IsAny<string>(), 1) in order, but it invoked method Dispense(It.IsAny<string>(), 1) too early.");
		sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(1))
			.Then(m => m.Dispense(It.IsAny<string>(), It.Is(2)));
	}

	[Test]
	[Arguments(false, 1, 2, 3, 4)]
	[Arguments(true, 1, 2, 2, 4)]
	[Arguments(true, 1, 2, 3, 2, 4)]
	public async Task Then_WithTheSameStepTwice_ShouldRequireTwoMatchingCalls(bool expectMatch, params int[] values)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		foreach (int value in values)
		{
			sut.Dispense("Dark", value);
		}

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(2))
				.Then(m => m.Dispense(It.IsAny<string>(), It.Is(2)));
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectMatch);
	}

	[Test]
	public async Task Then_WhenNoMatch_ShouldFail()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);
		sut.Dispense("Dark", 2);
		sut.Dispense("Dark", 3);
		sut.Dispense("Dark", 4);

		await That(void () => sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(6))
				.Then(m => m.Dispense(It.IsAny<string>(), It.Is(4))))
			.Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), 6), then invoked method Dispense(It.IsAny<string>(), 4) in order, but it invoked method Dispense(It.IsAny<string>(), 6) not at all.");

		await That(void () => sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(1))
				.Then(m => m.Dispense(It.IsAny<string>(), It.Is(6)),
					m => m.Dispense(It.IsAny<string>(), It.Is(3))))
			.Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), 1), then invoked method Dispense(It.IsAny<string>(), 6), then invoked method Dispense(It.IsAny<string>(), 3) in order, but it invoked method Dispense(It.IsAny<string>(), 6) not at all.");

		await That(void () => sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(1))
				.Then(m => m.Dispense(It.IsAny<string>(), It.Is(2)),
					m => m.Dispense(It.IsAny<string>(), It.Is(6))))
			.Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), 1), then invoked method Dispense(It.IsAny<string>(), 2), then invoked method Dispense(It.IsAny<string>(), 6) in order, but it invoked method Dispense(It.IsAny<string>(), 6) not at all.");
	}

	[Test]
	public async Task Then_WhenOnlyPartlyMatch_ShouldFail()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);
		sut.Dispense("Dark", 2);
		sut.Dispense("Dark", 3);
		sut.Dispense("Dark", 4);

		await That(void () => sut.Mock.Verify.Dispense(It.IsAny<string>(), It.Is(2))
				.Then(m => m.Dispense(It.IsAny<string>(), It.Is(1)),
					m => m.Dispense(It.IsAny<string>(), It.Is(4))))
			.Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), 2), then invoked method Dispense(It.IsAny<string>(), 1), then invoked method Dispense(It.IsAny<string>(), 4) in order, but it invoked method Dispense(It.IsAny<string>(), 1) too early.");
	}

	[Test]
	public async Task Times_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).Times(_ => false);
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) according to the predicate _ => false, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	[Arguments(0, true)]
	[Arguments(1, false)]
	[Arguments(2, true)]
	[Arguments(3, false)]
	[Arguments(4, true)]
	[Arguments(5, false)]
	public async Task Times_WithEvenPredicate_ShouldThrowWhenThePredicateDoesNotHold(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Times(n => n % 2 == 0);
		}

		string expectedDidTimes = count switch
		{
			0 => "never did",
			1 => "did once",
			2 => "did twice",
			_ => $"did {count} times",
		};

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) according to the predicate n => n % 2 == 0, but it {expectedDidTimes}.");
	}

	[Test]
	[Arguments(0, false)]
	[Arguments(1, false)]
	[Arguments(2, true)]
	[Arguments(3, true)]
	[Arguments(4, false)]
	[Arguments(5, true)]
	[Arguments(6, false)]
	[Arguments(7, true)]
	public async Task Times_WithPrimePredicate_ShouldThrowWhenThePredicateDoesNotHold(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Times(IsPrime);
		}

		string expectedDidTimes = count switch
		{
			0 => "never did",
			1 => "did once",
			2 => "did twice",
			_ => $"did {count} times",
		};

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) according to the predicate IsPrime, but it {expectedDidTimes}.");

		static bool IsPrime(int number)
		{
			if (number <= 1)
			{
				return false;
			}

			if (number == 2)
			{
				return true;
			}

			if (number % 2 == 0)
			{
				return false;
			}

			int boundary = (int)Math.Floor(Math.Sqrt(number));
			for (int i = 3; i <= boundary; i += 2)
			{
				if (number % i == 0)
				{
					return false;
				}
			}

			return true;
		}
	}

	[Test]
	[Arguments(0, false)]
	[Arguments(1, false)]
	[Arguments(2, true)]
	[Arguments(3, false)]
	public async Task Twice_ShouldThrowWhenNotCalledExactlyTwice(int count, bool expectSuccess)
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		ExecuteDispenseOn(sut, count);

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>()).Twice();
		}

		await That(Act).Throws<MockVerificationException>().OnlyIf(!expectSuccess)
			.WithMessage(
				$"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) exactly twice, but it {count switch { 0 => "never did", 1 => "did once", _ => $"did {count} times", }}.");
	}

	[Test]
	public async Task Twice_WhenTimedOut_ShouldThrowMockVerificationException()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Within(20.Milliseconds()).Twice();
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(It.IsAny<string>(), It.IsAny<int>()) exactly twice, but it timed out after 00:00:00.0200000.");
	}

	[Test]
	public async Task Then_WithinOnTheFirstStep_ShouldWaitForCallsThatArriveLater()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		Task background = Task.Run(async () =>
		{
			await Task.Delay(50, CancellationToken.None);
			sut.Dispense("Dark", 1);
			sut.Dispense("Milk", 1);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(30.Seconds())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()));
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WithinOnEachStep_ShouldWaitForCallsThatArriveLater()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		Task background = Task.Run(async () =>
		{
			await Task.Delay(50, CancellationToken.None);
			sut.Dispense("Dark", 1);
			await Task.Delay(50, CancellationToken.None);
			sut.Dispense("Milk", 1);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(30.Seconds())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()).Within(30.Seconds()));
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WithinOnALaterStep_ShouldWaitForItsCall()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);
		Task background = Task.Run(async () =>
		{
			await Task.Delay(50, CancellationToken.None);
			sut.Dispense("Milk", 1);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()).Within(30.Seconds()));
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WithinAndAMatchTooEarly_ShouldWaitForAMatchAfterThePreviousStep()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Milk", 1);
		sut.Dispense("Dark", 1);
		Task background = Task.Run(async () =>
		{
			await Task.Delay(50, CancellationToken.None);
			sut.Dispense("Milk", 2);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(30.Seconds())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()));
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WithinAndVerificationResults_ShouldWaitForCallsThatArriveLater()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		Task background = Task.Run(async () =>
		{
			await Task.Delay(50, CancellationToken.None);
			sut.Dispense("Dark", 1);
			sut.Dispense("Milk", 1);
			sut.Dispense("White", 1);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(30.Seconds())
				.Then(sut.Mock.Verify.Dispense("Milk", It.IsAny<int>()),
					sut.Mock.Verify.Dispense("White", It.IsAny<int>()));
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WithinAndTheSameStepTwice_ShouldRequireTwoMatchingCalls()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		_ = sut.TotalDispensed;
		Task background = Task.Run(async () =>
		{
			await Task.Delay(50, CancellationToken.None);
			_ = sut.TotalDispensed;
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.TotalDispensed.Got().Within(30.Seconds())
				.Then(m => m.TotalDispensed.Got());
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WhenWithinTimesOut_ShouldThrowWithTheExpectations()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(50.Milliseconds())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()),
					m => m.Dispense("White", It.IsAny<int>()));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(\"Dark\", It.IsAny<int>()), then invoked method Dispense(\"Milk\", It.IsAny<int>()), then invoked method Dispense(\"White\", It.IsAny<int>()) in order, but it timed out after 00:00:00.0500000 waiting until it invoked method Dispense(\"Milk\", It.IsAny<int>()).")
			.And.WithInner<MockVerificationTimeoutException>();
	}

	[Test]
	public async Task Then_WhenWithinOnTheFirstStepTimesOut_ShouldThrowWithTheExpectations()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(50.Milliseconds())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(\"Dark\", It.IsAny<int>()), then invoked method Dispense(\"Milk\", It.IsAny<int>()) in order, but it timed out after 00:00:00.0500000 waiting until it invoked method Dispense(\"Dark\", It.IsAny<int>()).")
			.And.WithInner<MockVerificationTimeoutException>();
	}

	[Test]
	public async Task Then_WhenWithinTimesOutAndAMatchingCallWasTooEarly_ShouldMentionIt()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Milk", 1);
		sut.Dispense("Dark", 1);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()).Within(50.Milliseconds()));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(\"Dark\", It.IsAny<int>()), then invoked method Dispense(\"Milk\", It.IsAny<int>()) in order, but it timed out after 00:00:00.0500000 waiting until it invoked method Dispense(\"Milk\", It.IsAny<int>()) (a matching call was recorded too early).")
			.And.WithInner<MockVerificationTimeoutException>();
	}

	[Test]
	public async Task Then_WithinOnTheFirstStep_ShouldLimitTheTimeForTheWholeChain()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		Task background = Task.Run(async () =>
		{
			await Task.Delay(500, CancellationToken.None);
			sut.Dispense("Dark", 1);
			// Arrives after the deadline of the chain (3s), but within 3s after the first step matched (0.5s),
			// with enough slack that a slow start of the background task does not let the first step time out.
			await Task.Delay(2700, CancellationToken.None);
			sut.Dispense("Milk", 1);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).Within(3.Seconds())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage("*but it timed out after 00:00:03 waiting until it invoked method Dispense(\"Milk\"*").AsWildcard()
			.And.WithInner<MockVerificationTimeoutException>();
		await background;
	}

	[Test]
	public async Task Then_WithInfiniteWithinAndCancellation_ShouldWaitForTheFollowingSteps()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		using CancellationTokenSource cts = new(30.Seconds());
		sut.Dispense("Dark", 1);
		Task background = Task.Run(async () =>
		{
			await Task.Delay(100, CancellationToken.None);
			sut.Dispense("Milk", 1);
		}, CancellationToken.None);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>())
				.Within(Timeout.InfiniteTimeSpan).WithCancellation(cts.Token)
				.Then(m => m.Dispense("Milk", It.IsAny<int>()));
		}

		await That(Act).DoesNotThrow();
		await background;
	}

	[Test]
	public async Task Then_WhenWithCancellationIsCanceled_ShouldThrowThatItTimedOut()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Dark", 1);
		using CancellationTokenSource cts = new();
		cts.Cancel();

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>()).WithCancellation(cts.Token)
				.Then(m => m.Dispense("Milk", It.IsAny<int>()));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(\"Dark\", It.IsAny<int>()), then invoked method Dispense(\"Milk\", It.IsAny<int>()) in order, but it timed out waiting until it invoked method Dispense(\"Milk\", It.IsAny<int>()).")
			.And.WithInner<MockVerificationTimeoutException>();
	}

	[Test]
	public async Task Then_WhenAnEarlierStepFails_ShouldNotWaitForALaterStep()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Dispense("Milk", 1);

		void Act()
		{
			sut.Mock.Verify.Dispense("Dark", It.IsAny<int>())
				.Then(m => m.Dispense("Milk", It.IsAny<int>()).Within(30.Seconds()));
		}

		await That(Act).Throws<MockVerificationException>()
			.WithMessage(
				"Expected that mock invoked method Dispense(\"Dark\", It.IsAny<int>()), then invoked method Dispense(\"Milk\", It.IsAny<int>()) in order, but it invoked method Dispense(\"Dark\", It.IsAny<int>()) not at all.");
	}

	internal static void ExecuteDispenseOn(IChocolateDispenser mock, int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			mock.Dispense("Dark", i);
		}
	}
}

using Mockolate.Parameters;

namespace Mockolate.Tests.Parameters;

public sealed partial class ItTests
{
	public sealed class IsRefTests
	{
		[Test]
		public async Task WithPredicateOnly_ShouldNotChangeValue()
		{
			IRefParameter<string> sut = It.IsRef<string>(_ => true);

			string result = sut.GetValue("foo");

			await That(result).IsEqualTo("foo");
		}

		[Test]
		[Arguments(true)]
		[Arguments(false)]
		public async Task ShouldMatchWhenThePredicateHolds(bool predicateValue)
		{
			IRefParameter<string> sut = It.IsRef<string>(_ => predicateValue, _ => "");

			bool result = ((IParameterMatch<string>)sut).Matches("foo");

			await That(result).IsEqualTo(predicateValue);
		}

		[Test]
		public async Task WithoutPredicate_ShouldAlwaysMatch()
		{
			IVerifyRefParameter<int?> sut = It.IsRef<int?>();

			bool result = ((IParameterMatch<int?>)sut).Matches(42);

			await That(result).IsTrue();
			await That(() => ((IParameterMatch<int?>)sut).InvokeCallbacks(0)).DoesNotThrow();
		}

		[Test]
		public async Task ToString_ShouldDescribeTheMatcher()
		{
			IVerifyRefParameter<int> sut = It.IsRef<int>();
			string expectedResult = "It.IsRef<int>()";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedResult);
		}

		[Test]
		public async Task ToString_WithCallback_ShouldDescribeTheMatcher()
		{
			IRefParameter<int> sut = It.IsRef<int>(_ => 4);
			string expectedResult = "It.IsRef<int>(_ => 4)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedResult);
		}

		[Test]
		public async Task ToString_WithPredicate_ShouldDescribeTheMatcher()
		{
			IRefParameter<int> sut = It.IsRef<int>(v => v > 4);
			string expectedResult = "It.IsRef<int>(v => v > 4)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedResult);
		}

		[Test]
		public async Task ToString_WithPredicateAndCallback_ShouldDescribeTheMatcher()
		{
			IRefParameter<int> sut = It.IsRef<int>(v => v > 4, v => v * 5);
			string expectedResult = "It.IsRef<int>(v => v > 4, v => v * 5)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedResult);
		}

#if NET9_0_OR_GREATER
		[Test]
		public async Task ToString_WithRefStructTransform_ShouldDescribeTheMatcher()
		{
			IRefRefStructParameter<Span<int>> sut = It.IsRef<Span<int>>(value => value);
			string expectedValue = "It.IsRef<Span<int>>(value => value)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithRefStructPredicateAndTransform_ShouldDescribeTheMatcher()
		{
			IRefRefStructParameter<Span<int>> sut =
				It.IsRef<Span<int>>(value => value.Length > 0, value => value);
			string expectedValue = "It.IsRef<Span<int>>(value => value.Length > 0, value => value)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithRefStructPredicateOnly_ShouldDescribeTheMatcher()
		{
			IRefRefStructParameter<Span<int>> sut = It.IsRef<Span<int>>(value => value.Length > 0);
			string expectedValue = "It.IsRef<Span<int>>(value => value.Length > 0)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}
#endif
	}
}

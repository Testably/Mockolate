using Mockolate.Parameters;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Parameters;

public sealed partial class ItTests
{
	public sealed class IsNullTests
	{
		[Test]
		public async Task WhenCalledAgain_ShouldNotInvokeTheCallbackOfAPriorUsage()
		{
			_ = It.IsNull<string?>().Do(_ => throw new InvalidOperationException("callback leaked from prior use"));

			IParameter<string?> subsequent = It.IsNull<string?>();

			await That(() => ((IParameterMatch<string?>)subsequent).InvokeCallbacks(null)).DoesNotThrow();
		}

		[Test]
		public async Task ShouldReturnTheSameInstanceOnEveryCall()
		{
			IParameter<string> first = It.IsNull<string>();
			IParameter<string> second = It.IsNull<string>();

			await That(first).IsSameAs(second);
		}

		[Test]
		public async Task ToString_ShouldDescribeTheMatcher()
		{
			IParameter<string> sut = It.IsNull<string>();
			string expectedValue = "It.IsNull<string>()";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task WhenTypeDoesNotMatch_ShouldReturnFalse()
		{
			ChocolateFlavor flavor = ChocolateFlavor.Dark;
			IParameter<string?> sut = It.IsNull<string?>();

			bool result = sut.Matches(flavor);

			await That(result).IsFalse();
		}

		[Test]
		[Arguments(null, true)]
		[Arguments("", false)]
		[Arguments("foo", false)]
		public async Task WithNullableReferenceType_ShouldMatchWhenNull(string? value, bool expectMatch)
		{
			IParameter<string?> sut = It.IsNull<string?>();

			bool result = ((IParameterMatch<string?>)sut).Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}
	}
}

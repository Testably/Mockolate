using Mockolate.Parameters;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Parameters;

public sealed partial class ItTests
{
	public sealed class IsNotOneOfTests
	{
		[Test]
		[Arguments(1, true)]
		[Arguments(4, true)]
		[Arguments(5, false)]
		[Arguments(6, false)]
		[Arguments(7, false)]
		[Arguments(8, true)]
		[Arguments(-5, true)]
		[Arguments(42, true)]
		public async Task ShouldMatchWhenNotEqualToAny(int value, bool expectMatch)
		{
			IParameter<int> sut = It.IsNotOneOf(5, 6, 7);

			bool result = ((IParameterMatch<int>)sut).Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		public async Task ShouldSupportCovarianceInSetup()
		{
			IBonbonTaster sut = IBonbonTaster.CreateMock();
			ChocolateBonbon value1 = new PralineBonbon();
			ChocolateBonbon value2 = new PralineBonbon();
			ChocolateBonbon other = new TruffleBonbon();
			sut.Mock.Setup.Taste(It.IsNotOneOf(value1, value2))
				.Returns(3);

			int result1 = sut.Taste(other);
			int result2 = sut.Taste(value1);

			await That(result1).IsEqualTo(3);
			await That(result2).IsEqualTo(0);
		}

		[Test]
		public async Task ShouldSupportCovarianceInVerify()
		{
			IBonbonTaster sut = IBonbonTaster.CreateMock();
			PralineBonbon value1 = new();
			PralineBonbon value2 = new();
			PralineBonbon other = new();

			sut.Taste(other);

			await That(sut.Mock.Verify.Taste(It.IsNotOneOf(value1, value2))).Once()
				.Because("'other' is not in [value1, value2]");
			await That(sut.Mock.Verify.Taste(It.IsNotOneOf(other))).Never()
				.Because("'other' IS in [other]");
		}

		[Test]
		public async Task ToString_WithComparer_ShouldIncludeTheComparer()
		{
			IParameter<int> sut = It.IsNotOneOf(3, 5).Using(new AllEqualComparer());
			string expectedValue = "It.IsNotOneOf(3, 5).Using(new AllEqualComparer())";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithNullableIntValues_ShouldDescribeTheMatcher()
		{
			IParameter<int?> sut = It.IsNotOneOf<int?>(3, null, 5);
			string expectedValue = "It.IsNotOneOf(3, null, 5)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithStringValues_ShouldQuoteTheValues()
		{
			IParameter<string> sut = It.IsNotOneOf("foo", "bar");
			string expectedValue = "It.IsNotOneOf(\"foo\", \"bar\")";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task WhenTypeDoesNotMatch_ShouldReturnTrue()
		{
			ChocolateFlavor flavor = ChocolateFlavor.Dark;
			IParameter<int> sut = It.IsNotOneOf(4, 5, 6);

			bool result = sut.Matches(flavor);

			await That(result).IsTrue();
		}

		[Test]
		[Arguments(1)]
		[Arguments(5)]
		[Arguments(-42)]
		public async Task WithComparer_ShouldUseComparer(int value)
		{
			IParameter<int> sut = It.IsNotOneOf(4, 5, 6).Using(new AllEqualComparer());

			bool result = ((IParameterMatch<int>)sut).Matches(value);

			await That(result).IsFalse();
		}

		[Test]
		public async Task WithEmptyValues_ShouldMatch()
		{
			IParameter<int> sut = It.IsNotOneOf<int>();

			bool result = ((IParameterMatch<int>)sut).Matches(5);

			await That(result).IsTrue();
		}

		[Test]
		[Arguments(3, false)]
		[Arguments(4, true)]
		[Arguments(null, false)]
		public async Task WithNullableValues_ShouldMatchWhenNotEqualToAny(int? value, bool expectMatch)
		{
			IParameter<int?> sut = It.IsNotOneOf<int?>(3, null, 5);

			bool result = ((IParameterMatch<int?>)sut).Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		[Arguments("foo", false)]
		[Arguments("baz", true)]
		[Arguments(null, false)]
		public async Task WithNullAsObject_ShouldNotMatchWhenNullIsOneOfTheValues(string? value, bool expectMatch)
		{
			IParameter<string?> sut = It.IsNotOneOf<string?>("foo", null);

			bool result = sut.Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		public async Task WithNullAsObject_WhenNullIsNotOneOfTheValues_ShouldMatch()
		{
			IParameter<string?> sut = It.IsNotOneOf<string?>("foo", "bar");

			bool result = sut.Matches(null);

			await That(result).IsTrue();
		}

		public abstract class ChocolateBonbon;

		public class PralineBonbon : ChocolateBonbon;

		public class TruffleBonbon : ChocolateBonbon;

		public interface IBonbonTaster
		{
			int Taste(ChocolateBonbon bonbon);
		}
	}
}

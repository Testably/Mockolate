using Mockolate.Parameters;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Parameters;

public sealed partial class ItTests
{
	public sealed class IsOneOfTests
	{
		[Test]
		[Arguments(1, false)]
		[Arguments(4, false)]
		[Arguments(5, true)]
		[Arguments(6, true)]
		[Arguments(7, true)]
		[Arguments(8, false)]
		[Arguments(-5, false)]
		[Arguments(42, false)]
		public async Task ShouldMatchWhenEqualToAny(int value, bool expectMatch)
		{
			IParameter<int> sut = It.IsOneOf(5, 6, 7);

			bool result = ((IParameterMatch<int>)sut).Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		public async Task ShouldSupportCovarianceInSetup()
		{
			IChocolateTaster sut = IChocolateTaster.CreateMock();
			DarkChocolate value1 = new();
			DarkChocolate value2 = new();
			MilkChocolate other1 = new();
			sut.Mock.Setup.Taste(It.IsOneOf(value1, value2))
				.Returns(3);

			int result1 = sut.Taste(value1);
			int result2 = sut.Taste(other1);

			await That(result1).IsEqualTo(3);
			await That(result2).IsEqualTo(0);
		}

		[Test]
		public async Task ShouldSupportCovarianceInVerify()
		{
			IChocolateTaster sut = IChocolateTaster.CreateMock();
			sut.Mock.Setup.Taste(It.Satisfies<DarkChocolate>(_ => true))
				.Do(d => d.Bite())
				.Returns(3);
			DarkChocolate value1 = new();
			DarkChocolate value2 = new();
			MilkChocolate other1 = new();
			MilkChocolate other2 = new();

			int result1 = sut.Taste(value1);

			await That(sut.Mock.Verify.Taste(It.IsOneOf(value1, value2))).Once();
			await That(value1.BitesTaken).IsEqualTo(1);
			await That(result1).IsEqualTo(3);
			await That(sut.Mock.Verify.Taste(It.IsOneOf(other1, other2))).Never();
		}

		[Test]
		public async Task ToString_WithComparer_ShouldIncludeTheComparer()
		{
			IParameter<int> sut = It.IsOneOf(3, 5).Using(new AllEqualComparer());
			string expectedValue = "It.IsOneOf(3, 5).Using(new AllEqualComparer())";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithNullableIntValues_ShouldDescribeTheMatcher()
		{
			IParameter<int?> sut = It.IsOneOf<int?>(3, null, 5);
			string expectedValue = "It.IsOneOf(3, null, 5)";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithStringValues_ShouldQuoteTheValues()
		{
			IParameter<string> sut = It.IsOneOf("foo", "bar");
			string expectedValue = "It.IsOneOf(\"foo\", \"bar\")";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task WhenTypeDoesNotMatch_ShouldReturnFalse()
		{
			ChocolateFlavor flavor = ChocolateFlavor.Dark;
			IParameter<int> sut = It.IsOneOf(4, 5, 6);

			bool result = sut.Matches(flavor);

			await That(result).IsFalse();
		}

		[Test]
		[Arguments(1)]
		[Arguments(5)]
		[Arguments(-42)]
		public async Task WithComparer_ShouldUseComparer(int value)
		{
			IParameter<int> sut = It.IsOneOf(4, 5, 6).Using(new AllEqualComparer());

			bool result = ((IParameterMatch<int>)sut).Matches(value);

			await That(result).IsTrue();
		}

		[Test]
		public async Task WithEmptyValues_ShouldNotMatch()
		{
			IParameter<int> sut = It.IsOneOf<int>();

			bool result = ((IParameterMatch<int>)sut).Matches(5);

			await That(result).IsFalse();
		}

		[Test]
		[Arguments(3, true)]
		[Arguments(4, false)]
		[Arguments(null, true)]
		public async Task WithNullableValues_ShouldMatchWhenEqualToAny(int? value, bool expectMatch)
		{
			IParameter<int?> sut = It.IsOneOf<int?>(3, null, 5);

			bool result = ((IParameterMatch<int?>)sut).Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		[Arguments("foo", true)]
		[Arguments("baz", false)]
		[Arguments(null, true)]
		public async Task WithNullAsObject_ShouldMatchWhenNullIsOneOfTheValues(string? value, bool expectMatch)
		{
			IParameter<string?> sut = It.IsOneOf<string?>("foo", null);

			bool result = sut.Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		public async Task WithNullAsObject_WhenNullIsNotOneOfTheValues_ShouldNotMatch()
		{
			IParameter<string?> sut = It.IsOneOf<string?>("foo", "bar");

			bool result = sut.Matches(null);

			await That(result).IsFalse();
		}
	}
}

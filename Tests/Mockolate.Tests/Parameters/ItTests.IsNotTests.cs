using Mockolate.Parameters;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Parameters;

public sealed partial class ItTests
{
	public sealed class IsNotTests
	{
		[Test]
		public async Task WithNull_ShouldOnlyMatchNonNullValues()
		{
			IChocolateTaster sut = IChocolateTaster.CreateMock();
			DarkChocolate value1 = new();
			sut.Mock.Setup.Taste(It.IsNot<IChocolate>(null!))
				.Returns(3);

			int result1 = sut.Taste(value1);
			int result2 = sut.Taste(null!);

			await That(result1).IsEqualTo(3);
			await That(result2).IsEqualTo(0);
		}

		[Test]
		public async Task WithNullOfDerivedType_ShouldOnlyMatchNonNullValues()
		{
			IChocolateTaster sut = IChocolateTaster.CreateMock();
			MilkChocolate value1 = new();
			sut.Mock.Setup.Taste(It.IsNot<DarkChocolate>(null!))
				.Returns(3);

			int result1 = sut.Taste(value1);
			int result2 = sut.Taste(null!);

			await That(result1).IsEqualTo(3);
			await That(result2).IsEqualTo(0);
		}

		[Test]
		[Arguments(1, true)]
		[Arguments(5, false)]
		[Arguments(-5, true)]
		[Arguments(42, true)]
		public async Task ShouldMatchWhenNotEqual(int value, bool expectMatch)
		{
			IParameter<int> sut = It.IsNot(5);

			bool result = ((IParameterMatch<int>)sut).Matches(value);

			await That(result).IsEqualTo(expectMatch);
		}

		[Test]
		public async Task ShouldSupportCovarianceInSetup()
		{
			IChocolateTaster sut = IChocolateTaster.CreateMock();
			DarkChocolate value1 = new();
			MilkChocolate value2 = new();
			sut.Mock.Setup.Taste(It.IsNot(value1))
				.Returns(3);

			int result1 = sut.Taste(value1);
			int result2 = sut.Taste(value2);

			await That(result1).IsEqualTo(0);
			await That(result2).IsEqualTo(3);
		}

		[Test]
		public async Task ToString_ShouldDescribeTheMatcher()
		{
			IParameter<string> sut = It.IsNot("foo");
			string expectedValue = "It.IsNot(\"foo\")";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		public async Task ToString_WithComparer_ShouldIncludeTheComparer()
		{
			IParameter<int> sut = It.IsNot(4).Using(new AllEqualComparer());
			string expectedValue = "It.IsNot(4).Using(new AllEqualComparer())";

			string? result = sut.ToString();

			await That(result).IsEqualTo(expectedValue);
		}

		[Test]
		[Arguments(1)]
		[Arguments(5)]
		[Arguments(-42)]
		public async Task WithComparer_ShouldUseComparer(int value)
		{
			IParameter<int> sut = It.IsNot(5).Using(new AllEqualComparer());

			bool result = ((IParameterMatch<int>)sut).Matches(value);

			await That(result).IsFalse();
		}
	}
}

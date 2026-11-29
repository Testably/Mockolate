using Mockolate.TestHelpers;

namespace Mockolate.Tests.MockIndexers;

public sealed partial class VerifySetIndexerTests
{
	[Test]
	public async Task Set_WithExplicitParameter_ShouldCheckForEquality()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();

		sut[1] = "foo";

		await That(sut.Mock.Verify[1].Set("bar")).Never();
		await That(sut.Mock.Verify[1].Set("foo")).Once();
		await That(sut.Mock.Verify[1].Set("FOO")).Never();
	}

	[Test]
	public async Task WhenKeysAndValueAreNull_ShouldCountTheAccess()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		sut[null, null, null, null] = null;

		await That(sut.Mock.Verify[It.IsAny<int?>(), null, It.IsNull<int?>(), It.IsAny<int?>()].Set(null)).Once();
	}

	[Test]
	public async Task WhenKeyCountDoesNotMatch_ShouldReturnNever()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		sut[1, 2] = "foo";

		await That(sut.Mock.Verify[It.IsAny<int>()].Set(It.Is("foo"))).Never();
		await That(sut.Mock.Verify[It.IsAny<int>(), It.IsAny<int>()].Set(It.Is("foo"))).Once();
		await That(sut.Mock.Verify[It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()].Set(It.Is("foo"))).Never();
	}

	[Test]
	public async Task WhenKeysDoNotMatch_ShouldReturnNever()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		sut[1, 2] = "foo";

		await That(sut.Mock.Verify[It.Is(1), It.Is(2)].Set(It.Is("foo"))).Once();
		await That(sut.Mock.Verify[It.Satisfies<int>(i => i != 1), It.Is(2)].Set(It.Is("foo"))).Never();
		await That(sut.Mock.Verify[It.Is(1), It.Satisfies<int>(i => i != 2)].Set(It.Is("foo"))).Never();
	}

	public sealed class IndexerWith1ParameterTests
	{
		[Test]
		public async Task WithExplicitParameter_ShouldOnlyCountTheExplicitValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock();
			sut[1] = "foo";

			await That(sut.Mock.Verify[1].Set("foo")).Once();
			await That(sut.Mock.Verify[2].Set("foo")).Never();
			await That(sut.Mock.Verify[1].Set("bar")).Never();
		}
	}

	public sealed class IndexerWith2ParametersTests
	{
		[Test]
		public async Task WithExplicitParameter1_ShouldOnlyCountTheExplicitValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock();
			sut[1, 10] = "foo";

			await That(sut.Mock.Verify[1, It.IsAny<int>()].Set(It.IsAny<string>())).Once();
			await That(sut.Mock.Verify[2, It.IsAny<int>()].Set(It.IsAny<string>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter2_ShouldOnlyCountTheExplicitValue()
		{
			IChocolateShop sut = IChocolateShop.CreateMock();
			sut[10, 1] = "foo";

			await That(sut.Mock.Verify[It.IsAny<int>(), 1].Set(It.IsAny<string>())).Once();
			await That(sut.Mock.Verify[It.IsAny<int>(), 2].Set(It.IsAny<string>())).Never();
		}

		[Test]
		public async Task WithExplicitParameters_ShouldOnlyCountTheExplicitValues()
		{
			IChocolateShop sut = IChocolateShop.CreateMock();
			sut[1, 2] = "foo";

			await That(sut.Mock.Verify[1, 2].Set("foo")).Once();
			await That(sut.Mock.Verify[1, 10].Set("foo")).Never();
			await That(sut.Mock.Verify[10, 2].Set("foo")).Never();
			await That(sut.Mock.Verify[1, 2].Set("bar")).Never();
		}
	}
}

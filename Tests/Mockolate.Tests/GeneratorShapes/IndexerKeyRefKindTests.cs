using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class IndexerKeyRefKindTests
{
	[Test]
	public async Task WithInKey_ShouldSetUpAndVerify()
	{
		IIndexerKeyRefKinds sut = IIndexerKeyRefKinds.CreateMock();
		sut.Mock.Setup[2].Returns(5);
		int key = 2;

		int result = sut[in key];
		sut[key] = 7;

		await That(result).IsEqualTo(5);
		await That(sut.Mock.Verify[2].Got()).Once();
		await That(sut.Mock.Verify[It.IsAny<int>()].Set(7)).Once();
	}

	[Test]
	public async Task WithRefReadOnlyKey_ShouldSetUpAndVerifyLikeAnInKey()
	{
		IIndexerKeyRefKinds sut = IIndexerKeyRefKinds.CreateMock();
		sut.Mock.Setup[It.Is(1), "a"].Returns("one");
		int key = 1;

		string result = sut[in key, "a"];

		await That(result).IsEqualTo("one");
		await That(sut.Mock.Verify[1, It.IsAny<string>()].Got()).Once();
	}

	[Test]
	public async Task WithScopedInKey_ShouldSetUpAndVerify()
	{
		IIndexerKeyRefKinds sut = IIndexerKeyRefKinds.CreateMock();
		sut.Mock.Setup[It.Satisfies<long>(key => key > 3)].Returns(9L);

		long result = sut[4L];

		await That(result).IsEqualTo(9L);
		await That(sut.Mock.Verify[4L].Got()).Once();
	}

	[Test]
	public async Task OverriddenIndexer_WithInKey_WhenNotSetUp_ShouldCallTheBaseClass()
	{
		IndexerKeyRefKindsBase sut = IndexerKeyRefKindsBase.CreateMock();
		int key = 3;

		int result = sut[in key];

		await That(result).IsEqualTo(3);
	}

	[Test]
	public async Task AbstractIndexer_WithRefReadOnlyKey_ShouldSetUpAndVerify()
	{
		IndexerKeyRefKindsBase sut = IndexerKeyRefKindsBase.CreateMock();
		sut.Mock.Setup[1, It.IsAny<string>()].Returns("mocked");
		int key = 1;

		string result = sut[in key, "b"];
		sut[in key, "c"] = "value";

		await That(result).IsEqualTo("mocked");
		await That(sut.Mock.Verify[1, "c"].Set("value")).Once();
	}

#if NET10_0_OR_GREATER
	[Test]
	public async Task WithRefReadOnlyRefStructKey_ShouldSetUp()
	{
		IIndexerKeyRefKinds sut = IIndexerKeyRefKinds.CreateMock();
		sut.Mock.Setup[It.IsRefStruct<Packet>(packet => packet.Id == 6)].Returns(12);
		Packet key = new(6);

		int result = sut[in key];

		await That(result).IsEqualTo(12);
	}
#endif
}

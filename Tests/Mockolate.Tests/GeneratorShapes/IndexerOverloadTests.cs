using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class IndexerOverloadTests
{
	[Test]
	public async Task WithInterface_ShouldSetUpAndVerifyBothIndexers()
	{
		IIndexerOverloads sut = IIndexerOverloads.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns(1);
		sut.Mock.Setup[It.IsAny<string>()].Returns(2);

		int byIndex = sut[5];
		int byKey = sut["five"];

		await That(byIndex).IsEqualTo(1);
		await That(byKey).IsEqualTo(2);
		await That(sut.Mock.Verify[5].Got()).Once();
		await That(sut.Mock.Verify["five"].Got()).Once();
		await That(sut.Mock.Verify[It.IsAny<int>()].Got()).Once();
		await That(sut.Mock.Verify[It.IsAny<string>()].Got()).Once();
	}

	[Test]
	public async Task WithInterface_WhenTheIndexersHaveTheSameParameters_ShouldSetUpAndVerifyTheSecondIndexerThroughItsInterface()
	{
		IIndexerSiblings sut = IIndexerSiblings.CreateMock();
		sut.Mock.As<IIndexerByIndex>().Setup[It.IsAny<int>()].Returns("index");

		string byIndex = ((IIndexerByIndex)sut)[2];
		((IIndexerByIndex)sut)[3] = "value";

		await That(byIndex).IsEqualTo("index");
		await That(sut.Mock.As<IIndexerByIndex>().Verify[2].Got()).Once();
		await That(sut.Mock.As<IIndexerByIndex>().Verify[3].Set("value")).Once();
	}

	[Test]
	public async Task ClassMock_ShouldSetUpAndVerifyTheIndexersOfBothClasses()
	{
		IndexerOverloadsDerived sut = IndexerOverloadsDerived.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns(42);
		sut.Mock.Setup[It.IsAny<string>()].Returns("mocked");

		int inherited = ((IndexerOverloadsBase)sut)[1];
		string declared = sut["key"];

		await That(inherited).IsEqualTo(42);
		await That(declared).IsEqualTo("mocked");
		await That(sut.Mock.Verify[1].Got()).Once();
		await That(sut.Mock.Verify["key"].Got()).Once();
	}

	[Test]
	public async Task ClassMock_WhenTheHidingIndexerRenamesTheParameter_ShouldOnlyMockTheHidingIndexer()
	{
		IndexerOverloadsDerived sut = IndexerOverloadsDerived.CreateMock();
		sut.Mock.Setup[It.IsAny<bool>()].Returns("mocked");

		string hiding = sut[true];
		string hidden = ((IndexerOverloadsBase)sut)[true];

		await That(hiding).IsEqualTo("mocked");
		await That(hidden).IsEqualTo("base")
			.Because("the hidden indexer cannot be overridden by the mock");
		await That(sut.Mock.Verify[It.IsAny<bool>()].Got()).Once();
	}

	[Test]
	public async Task ClassMock_WithAbstractIndexers_ShouldSetUpAndVerifyTheIndexersOfBothClasses()
	{
		AbstractIndexerOverloadsDerived sut = AbstractIndexerOverloadsDerived.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns(42);
		sut.Mock.Setup[It.IsAny<string>()].Returns("mocked");

		int inherited = sut[1];
		string declared = sut["key"];
		sut[2] = 3;
		sut["other"] = "value";

		await That(inherited).IsEqualTo(42);
		await That(declared).IsEqualTo("mocked");
		await That(sut.Mock.Verify[1].Got()).Once();
		await That(sut.Mock.Verify["key"].Got()).Once();
		await That(sut.Mock.Verify[2].Set(3)).Once();
		await That(sut.Mock.Verify["other"].Set("value")).Once();
	}
}

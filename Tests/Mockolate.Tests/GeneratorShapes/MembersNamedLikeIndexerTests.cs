using System;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class MembersNamedLikeIndexerTests
{
	[Test]
	public async Task Property_ShouldSetUpAndVerifyThePropertyAndTheIndexerSeparately()
	{
		IPropertyNamedLikeIndexer sut = IPropertyNamedLikeIndexer.CreateMock();
		sut.Mock.Setup.Item.InitializeWith(3);
		sut.Mock.As<IItemIndexer>().Setup[It.IsAny<int>()].Returns("indexed");

		int item = sut.Item;
		string indexed = sut[1];

		await That(item).IsEqualTo(3);
		await That(indexed).IsEqualTo("indexed");
		await That(sut.Mock.Verify.Item.Got()).Once();
		await That(sut.Mock.As<IItemIndexer>().Verify[1].Got()).Once();
	}

	[Test]
	public async Task Property_WhenDeclaredNextToTheInheritedIndexer_ShouldSetUpAndVerifyThePropertyAndTheIndexerSeparately()
	{
		IPropertyNamedLikeInheritedIndexer sut = IPropertyNamedLikeInheritedIndexer.CreateMock();
		sut.Mock.Setup.Item.InitializeWith(3);
		sut.Mock.As<IItemIndexer>().Setup[It.IsAny<int>()].Returns("indexed");

		int item = sut.Item;
		string indexed = sut[1];

		await That(item).IsEqualTo(3);
		await That(indexed).IsEqualTo("indexed");
		await That(sut.Mock.Verify.Item.Got()).Once();
		await That(sut.Mock.As<IItemIndexer>().Verify[1].Got()).Once();
	}

	[Test]
	public async Task Method_ShouldSetUpAndVerifyTheMethodAndTheIndexerSeparately()
	{
		IMethodNamedLikeIndexer sut = IMethodNamedLikeIndexer.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns("indexed");
		sut.Mock.As<IItemMethod>().Setup.Item().Returns(3);

		string indexed = sut[1];
		int item = sut.Item();

		await That(indexed).IsEqualTo("indexed");
		await That(item).IsEqualTo(3);
		await That(sut.Mock.Verify[1].Got()).Once();
		await That(sut.Mock.As<IItemMethod>().Verify.Item()).Once();
	}

	[Test]
	public async Task Event_ShouldRaiseTheEventAndSetUpTheIndexerSeparately()
	{
		IEventNamedLikeIndexer sut = IEventNamedLikeIndexer.CreateMock();
		sut.Mock.As<IItemIndexer>().Setup[It.IsAny<int>()].Returns("indexed");
		int raised = 0;
		sut.Item += (_, _) => raised++;

		sut.Mock.Raise.Item(sut, EventArgs.Empty);
		string indexed = sut[1];

		await That(raised).IsEqualTo(1);
		await That(indexed).IsEqualTo("indexed");
		await That(sut.Mock.Verify.Item.Subscribed()).Once();
		await That(sut.Mock.As<IItemIndexer>().Verify[1].Got()).Once();
	}

	[Test]
	public async Task ClassMock_ShouldOnlyMockTheIndexerOfTheMostDerivedClass()
	{
		PropertyNamedLikeIndexerDerived sut = PropertyNamedLikeIndexerDerived.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns("mocked");

		string indexed = sut[1];
		int item = sut.Item;

		await That(indexed).IsEqualTo("mocked");
		await That(item).IsEqualTo(1)
			.Because("a class cannot override a property named Item next to an indexer");
		await That(sut.Mock.Verify[1].Got()).Once();
	}
}

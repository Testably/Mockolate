using aweXpect.Chronology;

namespace Mockolate.Tests.MockIndexers;

public sealed partial class IndexerInteractionsTests
{
	[Test]
	public async Task ToString_WithGetterAnd5Keys_ShouldDescribeTheAccess()
	{
		MockInteractions interactions = new(0);
		IndexerGetterAccess<string, int, long?, TimeSpan, bool> interaction =
			((IMockInteractions)interactions).RegisterInteraction(
				new IndexerGetterAccess<string, int, long?, TimeSpan, bool>(
					"SomeProperty",
					4,
					7L,
					150.Seconds(),
					true));
		string expectedValue = "get indexer [\"SomeProperty\", 4, 7, 00:02:30, True]";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}

	[Test]
	public async Task ToString_WithGetterAnd5Keys_WhenSomeKeysAreNull_ShouldShowNull()
	{
		MockInteractions interactions = new(0);
		IndexerGetterAccess<string?, int, long?, TimeSpan, bool?> interaction =
			((IMockInteractions)interactions).RegisterInteraction(
				new IndexerGetterAccess<string?, int, long?, TimeSpan, bool?>(
					null,
					4,
					null,
					150.Seconds(),
					null));
		string expectedValue = "get indexer [null, 4, null, 00:02:30, null]";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}

	[Test]
	public async Task ToString_WithSetterAnd5Keys_ShouldDescribeTheAccess()
	{
		MockInteractions interactions = new(0);
		IndexerSetterAccess<string, int, long?, TimeSpan, bool, int> interaction =
			((IMockInteractions)interactions).RegisterInteraction(
				new IndexerSetterAccess<string, int, long?, TimeSpan, bool, int>(
					"SomeProperty",
					4,
					7L,
					150.Seconds(),
					true,
					6));
		string expectedValue = "set indexer [\"SomeProperty\", 4, 7, 00:02:30, True] to 6";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}

	[Test]
	public async Task ToString_WithSetterAnd5Keys_WhenSomeKeysAndTheValueAreNull_ShouldShowNull()
	{
		MockInteractions interactions = new(0);
		IndexerSetterAccess<string?, int, long?, TimeSpan, bool?, string?> interaction =
			((IMockInteractions)interactions).RegisterInteraction(
				new IndexerSetterAccess<string?, int, long?, TimeSpan, bool?, string?>(
					null,
					4,
					null,
					150.Seconds(),
					null,
					null));
		string expectedValue = "set indexer [null, 4, null, 00:02:30, null] to null";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}
}

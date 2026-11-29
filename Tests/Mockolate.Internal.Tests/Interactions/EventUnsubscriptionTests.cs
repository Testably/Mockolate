using Mockolate.Interactions;
using Mockolate.Internal.Tests.TestHelpers;

namespace Mockolate.Internal.Tests.Interactions;

public sealed partial class EventUnsubscriptionTests
{
	[Test]
	public async Task ToString_ShouldDescribeTheUnsubscription()
	{
		MockInteractions interactions = new(0);
		EventUnsubscription interaction = ((IMockInteractions)interactions).RegisterInteraction(
			new EventUnsubscription("global::Mockolate.InteractionsTests.SomeEvent", this, Helper.GetMethodInfo()));
		string expectedValue = "unsubscribe from event SomeEvent";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}
}

using Mockolate.Interactions;
using Mockolate.Internal.Tests.TestHelpers;

namespace Mockolate.Internal.Tests.Interactions;

public sealed partial class EventSubscriptionTests
{
	[Test]
	public async Task ToString_ShouldDescribeTheSubscription()
	{
		MockInteractions interactions = new(0);
		EventSubscription interaction = ((IMockInteractions)interactions).RegisterInteraction(
			new EventSubscription("global::Mockolate.InteractionsTests.SomeEvent", this, Helper.GetMethodInfo()));
		string expectedValue = "subscribe to event SomeEvent";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}
}

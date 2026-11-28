using aweXpect.Chronology;

namespace Mockolate.Tests.MockMethods;

public sealed partial class MethodInteractionsTests
{
	[Test]
	public async Task ToString_With5Parameters_ShouldDescribeTheInvocation()
	{
		MockInteractions interactions = new(0);
		MethodInvocation<string, int, long?, TimeSpan, bool> interaction = ((IMockInteractions)interactions).RegisterInteraction(
			new MethodInvocation<string, int, long?, TimeSpan, bool>(
				"global::Mockolate.InteractionsTests.SomeMethod",
				"foo",
				4,
				7L,
				150.Seconds(),
				true));
		string expectedValue = "invoke method SomeMethod(\"foo\", 4, 7, 00:02:30, True)";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}

	[Test]
	public async Task ToString_With5Parameters_WhenTheArgumentsAreNull_ShouldShowNull()
	{
		MockInteractions interactions = new(0);
		MethodInvocation<string?, int?, long?, TimeSpan?, bool?> interaction = ((IMockInteractions)interactions).RegisterInteraction(
			new MethodInvocation<string?, int?, long?, TimeSpan?, bool?>(
				"SomeMethod",
				null,
				null,
				null,
				null,
				null));
		string expectedValue = "invoke method SomeMethod(null, null, null, null, null)";

		await That(interaction.ToString()).IsEqualTo(expectedValue);
	}
}

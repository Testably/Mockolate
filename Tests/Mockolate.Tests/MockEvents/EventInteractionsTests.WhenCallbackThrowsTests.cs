namespace Mockolate.Tests.MockEvents;

public sealed partial class EventInteractionsTests
{
	public sealed class WhenCallbackThrowsTests
	{
		[Test]
		public async Task Subscribe_ShouldStillRecordTheSubscription()
		{
			ThrowingCallbackEventService sut = ThrowingCallbackEventService.CreateMock();
			sut.Mock.Setup.Event.OnSubscribed
				.Do(() => throw new InvalidOperationException("callback throws"));

			void Act()
			{
				sut.Event += Handler;
			}

			await That(Act).Throws<InvalidOperationException>();
			await That(sut.Mock.Verify.Event.Subscribed()).Once();

			static void Handler(int value)
			{
			}
		}

		[Test]
		public async Task Unsubscribe_ShouldStillRecordTheUnsubscription()
		{
			ThrowingCallbackEventService sut = ThrowingCallbackEventService.CreateMock();
			sut.Mock.Setup.Event.OnUnsubscribed
				.Do(() => throw new InvalidOperationException("callback throws"));

			void Act()
			{
				sut.Event -= Handler;
			}

			await That(Act).Throws<InvalidOperationException>();
			await That(sut.Mock.Verify.Event.Unsubscribed()).Once();

			static void Handler(int value)
			{
			}
		}

		public delegate void ThrowingCallbackEventHandler(int value);

		public class ThrowingCallbackEventService
		{
#pragma warning disable CA1070
			public virtual event ThrowingCallbackEventHandler? Event
			{
				add => throw new InvalidOperationException("base add throws");
				remove => throw new InvalidOperationException("base remove throws");
			}
#pragma warning restore CA1070
		}
	}
}

namespace Mockolate.Tests.MockEvents;

public sealed partial class EventInteractionsTests
{
	public sealed class WhenBaseThrowsTests
	{
		[Test]
		public async Task Subscribe_WithSkippingBaseClass_ShouldRecordTheSubscriptionWithoutThrowing()
		{
			ThrowingBaseEventService
				sut = ThrowingBaseEventService.CreateMock(MockBehavior.Default.SkippingBaseClass());

			void Act()
			{
				sut.Event += Handler;
			}

			await That(Act).DoesNotThrow();
			await That(sut.Mock.Verify.Event.Subscribed()).Once();

			static void Handler(int value)
			{
			}
		}

		[Test]
		public async Task Subscribe_ShouldStillRecordTheSubscription()
		{
			ThrowingBaseEventService sut = ThrowingBaseEventService.CreateMock();

			void Act()
			{
				sut.Event += Handler;
			}

			await That(Act).Throws<InvalidOperationException>().WithMessage("base add throws");
			await That(sut.Mock.Verify.Event.Subscribed()).Once();

			static void Handler(int value)
			{
			}
		}

		[Test]
		public async Task Unsubscribe_WithSkippingBaseClass_ShouldRecordTheUnsubscriptionWithoutThrowing()
		{
			ThrowingBaseEventService
				sut = ThrowingBaseEventService.CreateMock(MockBehavior.Default.SkippingBaseClass());

			void Act()
			{
				sut.Event -= Handler;
			}

			await That(Act).DoesNotThrow();
			await That(sut.Mock.Verify.Event.Unsubscribed()).Once();

			static void Handler(int value)
			{
			}
		}

		[Test]
		public async Task Unsubscribe_ShouldStillRecordTheUnsubscription()
		{
			ThrowingBaseEventService sut = ThrowingBaseEventService.CreateMock();

			void Act()
			{
				sut.Event -= Handler;
			}

			await That(Act).Throws<InvalidOperationException>().WithMessage("base remove throws");
			await That(sut.Mock.Verify.Event.Unsubscribed()).Once();

			static void Handler(int value)
			{
			}
		}

		public delegate void ThrowingBaseEventHandler(int value);

		public class ThrowingBaseEventService
		{
#pragma warning disable CA1070
			public virtual event ThrowingBaseEventHandler? Event
			{
				add => throw new InvalidOperationException("base add throws");
				remove => throw new InvalidOperationException("base remove throws");
			}
#pragma warning restore CA1070
		}
	}
}

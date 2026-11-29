using Mockolate.Exceptions;

namespace Mockolate.Tests.MockEvents;

public sealed partial class RaiseTests
{
	[Test]
	public async Task WhenSubscribing_ShouldRecordEachSubscription()
	{
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();
		EventHandler handler = (_, _) => { };

		sut.Triggered += handler;
		sut.Triggered += handler;

		await That(sut.Mock.Verify.Triggered.Subscribed()).Exactly(2);
		await That(sut.Mock.Verify.Triggered.Unsubscribed()).Never();
	}

	[Test]
	public async Task WhenUnsubscribing_ShouldRecordTheUnsubscription()
	{
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();
		EventHandler handler = (_, _) => { };

		sut.Triggered -= handler;

		await That(sut.Mock.Verify.Triggered.Subscribed()).Never();
		await That(sut.Mock.Verify.Triggered.Unsubscribed()).Once();
	}

	[Test]
	public async Task WhenMockInheritsEventMultipleTimes_ShouldRaiseAndVerifyTheMostDerivedEvent()
	{
		IChocolateOven sut = IChocolateOven.CreateMock().Implementing<IChocolateOvenBase>();
		int callCount = 0;

		sut.Preheated += Subject_Preheated;
		sut.Mock.Raise.Preheated(this, "event data");
		sut.Preheated -= Subject_Preheated;

		await That(sut.Mock.Verify.Preheated.Subscribed()).Once();
		await That(sut.Mock.Verify.Preheated.Unsubscribed()).Once();
		await That(callCount).IsEqualTo(1);

		void Subject_Preheated(object? sender, string e)
		{
			callCount++;
		}
	}

	[Test]
	public async Task WhenSubscribedToOtherEvent_ShouldNotTrigger()
	{
		int callCount = 0;
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };

		sut.Silenced += handler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Silenced -= handler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());

		await That(callCount).IsEqualTo(0);
	}

	[Test]
	public async Task WhenSubscriptionThrows_ShouldNotWrapException()
	{
		IChocolateOven sut = IChocolateOven.CreateMock().Implementing<IChocolateOvenBase>();

		sut.Preheated += SubscriptionThrowingException;

		void Act()
		{
			sut.Mock.Raise.Preheated(this, "event data");
		}

		await That(Act).Throws<MockException>().WithMessage("Subscription exception");

		void SubscriptionThrowingException(object? sender, string e)
		{
			throw new MockException("Subscription exception");
		}
	}

	[Test]
	public async Task WhenUnsubscribedFromOtherEvent_ShouldNotAffectOtherSubscriptions()
	{
		int callCount = 0;
		int otherCallCount = 0;
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };
		EventHandler otherHandler = (_, _) => { otherCallCount++; };

		sut.Triggered += handler;
		sut.Silenced += otherHandler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Silenced(Match.WithDefaultParameters());
		sut.Silenced -= otherHandler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Silenced(Match.WithDefaultParameters());
		sut.Triggered -= handler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Silenced(Match.WithDefaultParameters());

		await That(callCount).IsEqualTo(2);
		await That(otherCallCount).IsEqualTo(1);
	}

	[Test]
	public async Task WithDefaultParameters_ShouldOnlyInvokeSubscribedHandlers()
	{
		int callCount = 0;
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };

		sut.Triggered += handler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Triggered -= handler;
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());
		sut.Mock.Raise.Triggered(Match.WithDefaultParameters());

		await That(callCount).IsEqualTo(2);
	}

	[Test]
	public async Task ShouldOnlyInvokeSubscribedHandlers()
	{
		int callCount = 0;
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };

		sut.Triggered += handler;
		sut.Mock.Raise.Triggered(this, EventArgs.Empty);
		sut.Mock.Raise.Triggered(this, EventArgs.Empty);
		sut.Triggered -= handler;
		sut.Mock.Raise.Triggered(this, EventArgs.Empty);
		sut.Mock.Raise.Triggered(this, EventArgs.Empty);

		await That(callCount).IsEqualTo(2);
	}

	[Test]
	public async Task WithoutSubscription_ShouldNotThrow()
	{
		IChocolateAlarm sut = IChocolateAlarm.CreateMock();

		void Act()
		{
			sut.Mock.Raise.Triggered(this, EventArgs.Empty);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	public async Task WhenBaseClassRaisesTheEventAfterUnsubscribe_ShouldNotForwardToSubscribers()
	{
		BroadcastingService sut = BroadcastingService.CreateMock();
		int received = -1;

		void Handler(int value)
		{
			received = value;
		}

		sut.Ping += Handler;
		sut.Ping -= Handler;
		sut.TriggerPing(42);

		await That(received).IsEqualTo(-1);
	}

	[Test]
	public async Task WhenBaseClassRaisesTheEvent_ShouldForwardToSubscribers()
	{
		BroadcastingService sut = BroadcastingService.CreateMock();
		int received = -1;
		sut.Ping += value => received = value;

		sut.TriggerPing(42);

		await That(received).IsEqualTo(42);
	}

	[Test]
	public async Task WithSkippingBaseClass_WhenBaseClassRaisesTheEvent_ShouldNotForwardToSubscribers()
	{
		BroadcastingService sut = BroadcastingService.CreateMock(MockBehavior.Default.SkippingBaseClass());
		int received = -1;
		sut.Ping += value => received = value;

		sut.TriggerPing(42);

		await That(received).IsEqualTo(-1);
	}

	public delegate void PingDelegate(int value);

	public class BroadcastingService
	{
#pragma warning disable CA1070
		public virtual event PingDelegate? Ping;
#pragma warning restore CA1070

		public void TriggerPing(int value) => Ping?.Invoke(value);
	}

	public interface IChocolateOven : IChocolateOvenBase
	{
		new event EventHandler<string> Preheated;
	}

	public interface IChocolateOvenBase
	{
		event EventHandler<long> Preheated;
	}

	public interface IChocolateAlarm
	{
		event EventHandler? Triggered;
		event EventHandler? Silenced;
	}
}

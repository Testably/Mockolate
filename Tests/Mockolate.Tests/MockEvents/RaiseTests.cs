using Mockolate.Exceptions;

namespace Mockolate.Tests.MockEvents;

public sealed partial class RaiseTests
{
	[Test]
	public async Task AddEvent_WithoutMethod_ShouldThrowMockException()
	{
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		MockRegistry registry = ((IMock)sut).MockRegistry;

		void Act()
		{
			registry.AddEvent(nameof(IRaiseEvent.SomeEvent), this, null);
		}

		await That(Act).Throws<MockException>()
			.WithMessage("The method of an event subscription may not be null.");
	}

	[Test]
	public async Task RemoveEvent_WithoutMethod_ShouldThrowMockException()
	{
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		MockRegistry registry = ((IMock)sut).MockRegistry;

		void Act()
		{
			registry.RemoveEvent(nameof(IRaiseEvent.SomeEvent), this, null);
		}

		await That(Act).Throws<MockException>()
			.WithMessage("The method of an event unsubscription may not be null.");
	}

	[Test]
	public async Task WhenSubscribing_ShouldRecordEachSubscription()
	{
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		EventHandler handler = (_, _) => { };

		sut.SomeEvent += handler;
		sut.SomeEvent += handler;

		await That(sut.Mock.Verify.SomeEvent.Subscribed()).Exactly(2);
		await That(sut.Mock.Verify.SomeEvent.Unsubscribed()).Never();
	}

	[Test]
	public async Task WhenUnsubscribing_ShouldRecordTheUnsubscription()
	{
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		EventHandler handler = (_, _) => { };

		sut.SomeEvent -= handler;

		await That(sut.Mock.Verify.SomeEvent.Subscribed()).Never();
		await That(sut.Mock.Verify.SomeEvent.Unsubscribed()).Once();
	}

	[Test]
	public async Task WhenMockInheritsEventMultipleTimes_ShouldRaiseAndVerifyTheMostDerivedEvent()
	{
		IMyEventService sut = IMyEventService.CreateMock().Implementing<IMyEventServiceBase1>();
		int callCount = 0;

		sut.SomeEvent += Subject_SomeEvent;
		sut.Mock.Raise.SomeEvent(this, "event data");
		sut.SomeEvent -= Subject_SomeEvent;

		await That(sut.Mock.Verify.SomeEvent.Subscribed()).Once();
		await That(sut.Mock.Verify.SomeEvent.Unsubscribed()).Once();
		await That(callCount).IsEqualTo(1);

		void Subject_SomeEvent(object? sender, string e)
		{
			callCount++;
		}
	}

	[Test]
	public async Task WhenSubscribedToOtherEvent_ShouldNotTrigger()
	{
		int callCount = 0;
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };

		sut.SomeOtherEvent += handler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.SomeOtherEvent -= handler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());

		await That(callCount).IsEqualTo(0);
	}

	[Test]
	public async Task WhenSubscriptionThrows_ShouldNotWrapException()
	{
		IMyEventService sut = IMyEventService.CreateMock().Implementing<IMyEventServiceBase1>();

		sut.SomeEvent += SubscriptionThrowingException;

		void Act()
		{
			sut.Mock.Raise.SomeEvent(this, "event data");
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
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };
		EventHandler otherHandler = (_, _) => { otherCallCount++; };

		sut.SomeEvent += handler;
		sut.SomeOtherEvent += otherHandler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeOtherEvent(Match.WithDefaultParameters());
		sut.SomeOtherEvent -= otherHandler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeOtherEvent(Match.WithDefaultParameters());
		sut.SomeEvent -= handler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeOtherEvent(Match.WithDefaultParameters());

		await That(callCount).IsEqualTo(2);
		await That(otherCallCount).IsEqualTo(1);
	}

	[Test]
	public async Task WithDefaultParameters_ShouldOnlyInvokeSubscribedHandlers()
	{
		int callCount = 0;
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };

		sut.SomeEvent += handler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.SomeEvent -= handler;
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());
		sut.Mock.Raise.SomeEvent(Match.WithDefaultParameters());

		await That(callCount).IsEqualTo(2);
	}

	[Test]
	public async Task ShouldOnlyInvokeSubscribedHandlers()
	{
		int callCount = 0;
		IRaiseEvent sut = IRaiseEvent.CreateMock();
		EventHandler handler = (_, _) => { callCount++; };

		sut.SomeEvent += handler;
		sut.Mock.Raise.SomeEvent(this, EventArgs.Empty);
		sut.Mock.Raise.SomeEvent(this, EventArgs.Empty);
		sut.SomeEvent -= handler;
		sut.Mock.Raise.SomeEvent(this, EventArgs.Empty);
		sut.Mock.Raise.SomeEvent(this, EventArgs.Empty);

		await That(callCount).IsEqualTo(2);
	}

	[Test]
	public async Task WithoutSubscription_ShouldNotThrow()
	{
		IRaiseEvent sut = IRaiseEvent.CreateMock();

		void Act()
		{
			sut.Mock.Raise.SomeEvent(this, EventArgs.Empty);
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

	public interface IMyEventService : IMyEventServiceBase1
	{
		new event EventHandler<string> SomeEvent;
	}

	public interface IMyEventServiceBase1
	{
		event EventHandler<long> SomeEvent;
	}

	public interface IRaiseEvent
	{
		event EventHandler? SomeEvent;
		event EventHandler? SomeOtherEvent;
	}
}

namespace Mockolate.Tests.MockEvents;

public sealed partial class RaiseTests
{
	public sealed class WithProtectedEventsTests
	{
		[Test]
		public async Task WhenSubscribing_ShouldRecordEachSubscription()
		{
			ChocolateFountain sut = ChocolateFountain.CreateMock();
			EventHandler handler = (_, _) => { };

			sut.SubscribeToOverflowed += handler;
			sut.SubscribeToOverflowed += handler;

			await That(sut.Mock.VerifyProtected.Overflowed.Subscribed()).Exactly(2);
			await That(sut.Mock.VerifyProtected.Overflowed.Unsubscribed()).Never();
		}

		[Test]
		public async Task WhenUnsubscribing_ShouldRecordTheUnsubscription()
		{
			ChocolateFountain sut = ChocolateFountain.CreateMock();
			EventHandler handler = (_, _) => { };

			sut.SubscribeToOverflowed -= handler;

			await That(sut.Mock.VerifyProtected.Overflowed.Subscribed()).Never();
			await That(sut.Mock.VerifyProtected.Overflowed.Unsubscribed()).Once();
		}

		[Test]
		public async Task WithDefaultParameters_ShouldOnlyInvokeSubscribedHandlers()
		{
			int callCount = 0;
			ChocolateFountain sut = ChocolateFountain.CreateMock();
			EventHandler handler = (_, _) => { callCount++; };

			sut.SubscribeToOverflowed += handler;
			sut.Mock.RaiseProtected.Overflowed(Match.WithDefaultParameters());
			sut.Mock.RaiseProtected.Overflowed(Match.WithDefaultParameters());
			sut.SubscribeToOverflowed -= handler;
			sut.Mock.RaiseProtected.Overflowed(Match.WithDefaultParameters());
			sut.Mock.RaiseProtected.Overflowed(Match.WithDefaultParameters());

			await That(callCount).IsEqualTo(2);
		}

		[Test]
		public async Task ShouldOnlyInvokeSubscribedHandlers()
		{
			int callCount = 0;
			ChocolateFountain sut = ChocolateFountain.CreateMock();
			EventHandler handler = (_, _) => { callCount++; };

			sut.SubscribeToOverflowed += handler;
			sut.Mock.RaiseProtected.Overflowed(this, EventArgs.Empty);
			sut.Mock.RaiseProtected.Overflowed(this, EventArgs.Empty);
			sut.SubscribeToOverflowed -= handler;
			sut.Mock.RaiseProtected.Overflowed(this, EventArgs.Empty);
			sut.Mock.RaiseProtected.Overflowed(this, EventArgs.Empty);

			await That(callCount).IsEqualTo(2);
		}

#pragma warning disable CS0067 // Event is never used
#pragma warning disable CA1070 // Do not declare event fields as virtual
		public class ChocolateFountain
		{
			public event EventHandler? SubscribeToOverflowed
			{
				add => Overflowed += value;
				remove => Overflowed -= value;
			}

			protected virtual event EventHandler? Overflowed;
		}
#pragma warning restore CA1070 // Do not declare event fields as virtual
#pragma warning restore CS0067 // Event is never used
	}
}

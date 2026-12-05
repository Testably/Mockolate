using System.Net.Http;
using System.Threading;
using Mockolate.Exceptions;
using Mockolate.TestHelpers;
using Mockolate.Verify;
using Mockolate.Web;

namespace Mockolate.Tests.Web;

public sealed partial class HttpClientTests
{
	public sealed class ThenTests
	{
		[Test]
		public async Task WithOtherTrackedMock_WhenInOrder_ShouldSucceed()
		{
			HttpClient httpClient = HttpClient.CreateMock();
			IChocolateDispenser dispenser = IChocolateDispenser.CreateMock();
			using IDisposable _ = httpClient.Mock.TrackCallOrder(dispenser.Mock);

			await httpClient.GetAsync("https://www.testably.org/first", CancellationToken.None);
			dispenser.Dispense("Dark", 1);
			await httpClient.PostAsync("https://www.testably.org/second", new StringContent("content"),
				CancellationToken.None);

			void Act()
			{
				httpClient.Mock.Verify.GetAsync(It.Matches("*first"))
					.Then(dispenser.Mock.Verify.Dispense("Dark", 1),
						httpClient.Mock.Verify.PostAsync(It.Matches("*second"), It.IsAny<HttpContent?>()));
			}

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WithSendAsync_WhenInOrder_ShouldSucceed()
		{
			HttpClient httpClient = HttpClient.CreateMock();

			await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Delete, "https://www.testably.org/first"),
				CancellationToken.None);
			await httpClient.GetAsync("https://www.testably.org/second", CancellationToken.None);

			void Act()
			{
				httpClient.Mock.Verify.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>())
					.Then(httpClient.Mock.Verify.GetAsync(It.Matches("*second")));
			}

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WithSendAsync_WhenTooEarly_ShouldThrow()
		{
			HttpClient httpClient = HttpClient.CreateMock();

			await httpClient.GetAsync("https://www.testably.org/first", CancellationToken.None);
			await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Delete, "https://www.testably.org/second"),
				CancellationToken.None);

			void Act()
			{
				httpClient.Mock.Verify.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>())
					.Then(httpClient.Mock.Verify.GetAsync(It.Matches("*first")));
			}

			await That(Act).Throws<MockVerificationException>()
				.WithMessage(
					"""Expected that mock invoked method SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()), then invoked method SendAsync(GET-Request with Uri matching It.Matches("*first"), It.IsAny<CancellationToken>()) in order, but it invoked method SendAsync(GET-Request with Uri matching It.Matches("*first"), It.IsAny<CancellationToken>()) too early.""");
		}

		[Test]
		public async Task WithDerivedHandler_WhenInOrder_ShouldSucceed()
		{
			CustomHttpMessageHandler handler = CustomHttpMessageHandler.CreateMock();
			HttpClient httpClient = HttpClient.CreateMock([handler,]);
			IChocolateDispenser dispenser = IChocolateDispenser.CreateMock();
			using IDisposable _ = httpClient.Mock.TrackCallOrder(dispenser.Mock);

			dispenser.Dispense("Dark", 1);
			await httpClient.GetAsync("https://www.testably.org/first", CancellationToken.None);

			void Act()
			{
				dispenser.Mock.Verify.Dispense("Dark", 1)
					.Then(httpClient.Mock.Verify.GetAsync(It.Matches("*first")));
			}

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WithDerivedHandler_WhenTooEarly_ShouldThrowWithRecordedOrder()
		{
			CustomHttpMessageHandler handler = CustomHttpMessageHandler.CreateMock();
			HttpClient httpClient = HttpClient.CreateMock([handler,]);
			IChocolateDispenser dispenser = IChocolateDispenser.CreateMock();
			using IDisposable _ = dispenser.Mock.TrackCallOrder(httpClient.Mock);

			await httpClient.GetAsync("https://www.testably.org/first", CancellationToken.None);
			dispenser.Dispense("Dark", 1);

			void Act()
			{
				dispenser.Mock.Verify.Dispense("Dark", 1)
					.Then(httpClient.Mock.Verify.GetAsync(It.Matches("*first")));
			}

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("""
				             Expected that Mockolate.TestHelpers.IChocolateDispenser mock invoked method Dispense("Dark", 1), then Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock invoked method SendAsync(GET-Request with Uri matching It.Matches("*first"), It.IsAny<CancellationToken>()) in order, but Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock invoked method SendAsync(GET-Request with Uri matching It.Matches("*first"), It.IsAny<CancellationToken>()) too early.
				             Recorded order:
				               1. Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock: invoke method SendAsync(*)
				               2. Mockolate.TestHelpers.IChocolateDispenser mock: invoke method Dispense("Dark", 1)
				             """).AsWildcard().IgnoringNewlineStyle();
		}

		[Test]
		public async Task WithDerivedHandlerAndSendAsync_WhenInOrder_ShouldSucceed()
		{
			CustomHttpMessageHandler handler = CustomHttpMessageHandler.CreateMock();
			HttpClient httpClient = HttpClient.CreateMock([handler,]);
			using IDisposable _ = httpClient.Mock.TrackCallOrder(handler.Mock);

			await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Delete, "https://www.testably.org/first"),
				CancellationToken.None);
			await httpClient.GetAsync("https://www.testably.org/second", CancellationToken.None);

			void Act()
			{
				httpClient.Mock.Verify.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>())
					.Then(httpClient.Mock.Verify.GetAsync(It.Matches("*second")));
			}

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WithDerivedHandlerAndSendAsync_WhenTooEarly_ShouldThrow()
		{
			CustomHttpMessageHandler handler = CustomHttpMessageHandler.CreateMock();
			HttpClient httpClient = HttpClient.CreateMock([handler,]);
			using IDisposable _ = httpClient.Mock.TrackCallOrder(handler.Mock);

			await httpClient.GetAsync("https://www.testably.org/first", CancellationToken.None);
			await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Delete, "https://www.testably.org/second"),
				CancellationToken.None);

			void Act()
			{
				httpClient.Mock.Verify.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>())
					.Then(httpClient.Mock.Verify.GetAsync(It.Matches("*first")));
			}

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("""
				             Expected that System.Net.Http.HttpClient mock invoked method SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()), then Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock invoked method SendAsync(GET-Request with Uri matching It.Matches("*first"), It.IsAny<CancellationToken>()) in order, but Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock invoked method SendAsync(GET-Request with Uri matching It.Matches("*first"), It.IsAny<CancellationToken>()) too early.
				             Recorded order:
				               1. Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock: invoke method SendAsync(*)
				               2. System.Net.Http.HttpClient mock: invoke method SendAsync(*)
				               3. Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock: invoke method SendAsync(*)
				             """).AsWildcard().IgnoringNewlineStyle();
		}

		[Test]
		public async Task WithDerivedHandler_WhenHandlerIsTrackedByAnotherScope_ShouldThrowMockException()
		{
			CustomHttpMessageHandler handler = CustomHttpMessageHandler.CreateMock();
			HttpClient httpClient = HttpClient.CreateMock([handler,]);
			using IDisposable _ = handler.Mock.TrackCallOrder(IChocolateDispenser.CreateMock().Mock);

			void Act()
			{
				httpClient.Mock.TrackCallOrder(IChocolateDispenser.CreateMock().Mock);
			}

			await That(Act).Throws<MockException>()
				.WithMessage(
					"The call order of the Mockolate.Tests.Web.HttpClientTests.ThenTests.CustomHttpMessageHandler mock is already tracked. Dispose the previous scope before tracking it again.");
		}

		public abstract class CustomHttpMessageHandler : HttpMessageHandler;
	}
}

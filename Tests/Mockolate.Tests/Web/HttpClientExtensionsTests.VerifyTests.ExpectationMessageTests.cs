using System.Net.Http;
using Mockolate.Exceptions;
using Mockolate.Verify;
using Mockolate.Web;

namespace Mockolate.Tests.Web;

public sealed partial class HttpClientExtensionsTests
{
	public sealed partial class VerifyTests
	{
		public sealed class ExpectationMessageTests
		{
			[Test]
			public async Task DeleteAsync_WithStringUri_WhenVerificationFails_ShouldMentionSendAsyncInMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.DeleteAsync(It.Matches("*testably*")).AtLeastOnce();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*SendAsync*").AsWildcard();
			}

			[Test]
			public async Task DeleteAsync_WithUri_WhenVerificationFails_ShouldMentionSendAsyncInMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.DeleteAsync(It.IsUri("*testably*")).AtLeastOnce();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*SendAsync*").AsWildcard();
			}

			[Test]
			public async Task PutAsync_WithStringUri_WhenVerificationFails_ShouldMentionSendAsyncInMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.PutAsync(It.Matches("*testably*"), It.IsAny<HttpContent>()).AtLeastOnce();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*SendAsync*").AsWildcard();
			}

			[Test]
			public async Task PutAsync_WithUri_WhenVerificationFails_ShouldMentionSendAsyncInMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.PutAsync(It.IsUri("*testably*"), It.IsAny<HttpContent>()).AtLeastOnce();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*SendAsync*").AsWildcard();
			}

			[Test]
			public async Task GetAsync_WithStringUri_ShouldIncludeMethodAndUriInVerificationMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.GetAsync(It.Matches("*testably.org*")).Once();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*GET-Request with Uri matching It.Matches(\"*testably.org*\")*").AsWildcard();
			}

			[Test]
			public async Task GetAsync_WithUri_ShouldIncludeMethodAndUriInVerificationMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.GetAsync(It.IsUri().ForHttps()).Once();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*GET-Request with https Uri*").AsWildcard();
			}

			[Test]
			public async Task PostAsync_WithMediaType_ShouldIncludeMethodUriAndContentInVerificationMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify
						.PostAsync(It.IsAny<string?>(), It.IsHttpContent("application/json"))
						.Once();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*POST-Request with Uri matching It.IsAny<string>() and Http content with media type \"application/json\"*").AsWildcard();
			}

			[Test]
			public async Task PostAsync_WithStringContent_ShouldIncludeMethodUriAndContentInVerificationMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify
						.PostAsync(It.IsUri(), It.IsHttpContent().WithString("foo").Exactly())
						.Once();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*POST-Request with any Uri and string content equal to \"foo\"*").AsWildcard();
			}

			[Test]
			public async Task SendAsync_ShouldIncludeRequestMessageInVerificationMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify
						.SendAsync(It.IsHttpRequestMessage(HttpMethod.Delete).WhoseUriIs("*api*"), It.IsAny<System.Threading.CancellationToken>())
						.Once();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*DELETE-Request with Uri matching \"*api*\"*")
					.AsWildcard();
			}

#if NET8_0_OR_GREATER
			[Test]
			public async Task PatchAsync_WithStringUri_WhenVerificationFails_ShouldMentionSendAsyncInMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.PatchAsync(It.Matches("*testably*"), It.IsAny<HttpContent>()).AtLeastOnce();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*SendAsync*").AsWildcard();
			}

			[Test]
			public async Task PatchAsync_WithUri_WhenVerificationFails_ShouldMentionSendAsyncInMessage()
			{
				HttpClient httpClient = HttpClient.CreateMock();

				void Act()
				{
					httpClient.Mock.Verify.PatchAsync(It.IsUri("*testably*"), It.IsAny<HttpContent>()).AtLeastOnce();
				}

				await That(Act).Throws<MockVerificationException>()
					.WithMessage("*SendAsync*").AsWildcard();
			}
#endif
		}
	}
}

#pragma warning disable CA1873 // Avoid potentially expensive logging
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.Logging;
using Mockolate.Exceptions;
using Mockolate.Verify;

namespace Mockolate.Tests.Logging;

public sealed partial class LoggerTests
{
	public sealed class WithScopeTests
	{
		[Test]
		public async Task WithScopeProperty_ShouldMatchTheLogCallsInsideTheScope()
		{
			ILogger logger = ILogger.CreateMock();

			logger.LogWarning("before");
			using (logger.BeginScope(new Dictionary<string, object?> { ["Tenant"] = "acme", }))
			{
				logger.LogWarning("inside");
			}

			logger.LogWarning("after");

			await That(logger.Mock.Verify.LogWarning().WithScopeProperty("Tenant", "acme")).Once();
			await That(logger.Mock.Verify.LogWarning().WithScopeProperty("Tenant", "acme").WithMessage("inside")).Once();
			await That(logger.Mock.Verify.LogWarning().WithScopeProperty("Tenant", "other")).Never();
		}

		[Test]
		public async Task WithScopeProperty_WithMatcher_ShouldMatchTheValue()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("Order {OrderId}", 42))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError().WithScopeProperty("OrderId", It.Satisfies<int>(id => id > 40))).Once();
			await That(logger.Mock.Verify.LogError().WithScopeProperty("OrderId", It.Satisfies<int>(id => id < 40))).Never();
		}

		[Test]
		public async Task WithScopeProperty_WithNestedScopes_ShouldUseTheInnermostScopeWithTheProperty()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope(new Dictionary<string, object?> { ["Tenant"] = "outer", ["Region"] = "eu", }))
			using (logger.BeginScope(new Dictionary<string, object?> { ["Tenant"] = "inner", }))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError().WithScopeProperty("Tenant", "inner")).Once();
			await That(logger.Mock.Verify.LogError().WithScopeProperty("Tenant", "outer")).Never()
				.Because("the innermost scope with the property decides");
			await That(logger.Mock.Verify.LogError().WithScopeProperty("Region", "eu")).Once()
				.Because("an outer scope still provides the properties that the inner scopes do not have");
		}

		[Test]
		public async Task WithScope_ShouldMatchTheFormattedStateOfAnyActiveScope()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("outer"))
			using (logger.BeginScope("Order {OrderId}", 42))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError().WithScope("outer")).Once();
			await That(logger.Mock.Verify.LogError().WithScope("Order 42")).Once();
			await That(logger.Mock.Verify.LogError().WithScope(It.Matches("Order*"))).Once();
			await That(logger.Mock.Verify.LogError().WithScope("other")).Never();
		}

		[Test]
		public async Task WithScope_WithMessageTemplate_ShouldMatchTheTemplateAndProperties()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("Order {OrderId}", 42))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError()
				.WithScope(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 42))).Once();
			await That(logger.Mock.Verify.LogError()
				.WithScope(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 43))).Never();
		}

		[Test]
		public async Task WithScope_WhenTheScopeIsDisposedTwice_ShouldRestoreTheEnclosingScopeOnce()
		{
			ILogger logger = ILogger.CreateMock();

			IDisposable? outer = logger.BeginScope("outer");
			IDisposable? inner = logger.BeginScope("inner");
			inner?.Dispose();
			inner?.Dispose();
			logger.LogError("failed");
			outer?.Dispose();

			await That(logger.Mock.Verify.LogError().WithScope("outer")).Once();
			await That(logger.Mock.Verify.LogError().WithScope("inner")).Never();
		}

		[Test]
		public async Task WithScope_ShouldFlowAcrossAwait()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("outer"))
			{
				await Task.Yield();
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError().WithScope("outer")).Once();
		}

		[Test]
		public async Task WithScope_ShouldNotLeakIntoParallelFlows()
		{
			ILogger logger = ILogger.CreateMock();
			using SemaphoreSlim scopeOpened = new(0);
			using SemaphoreSlim logged = new(0);

			Task scoped = Task.Run(async () =>
			{
				using (logger.BeginScope("scoped"))
				{
					scopeOpened.Release();
					await logged.WaitAsync();
				}
			});
			await scopeOpened.WaitAsync();
			logger.LogError("outside");
			logged.Release();
			await scoped;

			await That(logger.Mock.Verify.LogError().WithScope("scoped")).Never();
		}

		[Test]
		public async Task Setup_WithScopeProperty_ShouldOnlyApplyInsideTheScope()
		{
			List<string> messages = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.LogError().WithScopeProperty("OrderId", 42)
				.Do((_, _, message, _) => messages.Add(message));

			logger.LogError("before");
			using (logger.BeginScope("Order {OrderId}", 42))
			{
				logger.LogError("inside");
			}

			await That(messages).IsEqualTo(["inside",]);
		}

		[Test]
		public async Task WithSetupReturningAScope_ShouldNotTrackTheScope()
		{
			ILogger logger = ILogger.CreateMock();
			using CancellationTokenSource scope = new();
			logger.Mock.Setup.BeginScope().Returns(scope);

			using (logger.BeginScope("returned"))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError().WithScope("returned")).Never()
				.Because("the mock cannot see when a scope that a setup returns ends");
		}

		[Test]
		public async Task WithSetupWithoutReturnValue_ShouldTrackTheScope()
		{
			int calls = 0;
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.BeginScope().Do(() => calls++);

			using (logger.BeginScope("tracked"))
			{
				logger.LogError("failed");
			}

			await That(calls).IsEqualTo(1);
			await That(logger.Mock.Verify.LogError().WithScope("tracked")).Once();
		}

		[Test]
		public async Task Verify_WhenNotMatching_ShouldDescribeTheScopeFilters()
		{
			ILogger logger = ILogger.CreateMock();

			void Act() => logger.Mock.Verify.LogError().WithScope("Order 42")
				.WithScope(It.MatchesTemplate("Order {OrderId}")).WithScopeProperty("OrderId", 42).Once();

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("Expected that mock invoked method LogError().WithScope(\"Order 42\").WithScope(It.MatchesTemplate(\"Order {OrderId}\")).WithScopeProperty(\"OrderId\", 42) exactly once, but it never did.");
		}
	}
}

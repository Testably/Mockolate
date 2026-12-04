#pragma warning disable CA1873 // Avoid potentially expensive logging
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.Logging;
using Mockolate.Exceptions;
using Mockolate.Setup;
using Mockolate.TestHelpers;
using Mockolate.Verify;

namespace Mockolate.Tests.Logging;

public sealed partial class LoggerTests
{
	public sealed class BeginScopeTests
	{
		private static readonly Func<ILogger, int, IDisposable?> s_orderScope =
			LoggerMessage.DefineScope<int>("Order {OrderId}");

		[Test]
		public async Task Do_ShouldReceiveTheFormattedState()
		{
			List<string> scopes = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.BeginScope().Do(message => scopes.Add(message));

			using (logger.BeginScope("Order {OrderId}", 42))
			using (logger.BeginScope(7))
			{
			}

			await That(scopes).IsEqualTo(["Order 42", "7",]);
		}

		[Test]
		public async Task Returns_ShouldReturnTheValueForMatchingScopes()
		{
			ILogger logger = ILogger.CreateMock();
			using CancellationTokenSource scope = new();
			logger.Mock.Setup.BeginScope().WithProperty("OrderId", 42).Returns(scope);

			IDisposable? matching = logger.BeginScope("Order {OrderId}", 42);
			IDisposable? other = logger.BeginScope("Order {OrderId}", 43);

			await That(matching).IsSameAs(scope);
			await That(other).IsNotSameAs(scope).And.IsNotNull();
		}

		[Test]
		public async Task Throws_ShouldThrowForMatchingScopes()
		{
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.BeginScope().WithMessage("blocked").Throws<InvalidOperationException>();

			void Act() => logger.BeginScope("blocked");

			await That(Act).Throws<InvalidOperationException>();
			await That(() => logger.BeginScope("allowed")).DoesNotThrow();
		}

		[Test]
		public async Task Setup_WithTypedAndScopeSetups_ShouldUseTheLatest()
		{
			ILogger logger = ILogger.CreateMock();
			using CancellationTokenSource typedScope = new();
			using CancellationTokenSource scope = new();
			logger.Mock.Setup.BeginScope<string>(It.IsAny<string>()).Returns(typedScope);
			logger.Mock.Setup.BeginScope().Returns(scope);

			IDisposable? result = logger.BeginScope("scope");

			await That(result).IsSameAs(scope);
		}

		[Test]
		public async Task Setup_WithScopeAndTypedSetups_ShouldUseTheLatest()
		{
			ILogger logger = ILogger.CreateMock();
			using CancellationTokenSource typedScope = new();
			using CancellationTokenSource scope = new();
			logger.Mock.Setup.BeginScope().Returns(scope);
			logger.Mock.Setup.BeginScope<string>(It.IsAny<string>()).Returns(typedScope);

			IDisposable? result = logger.BeginScope("scope");

			await That(result).IsSameAs(typedScope);
		}

		[Test]
		public async Task Setup_WhenInScenario_ShouldOnlyApplyInScenario()
		{
			List<string> scopes = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.InScenario("busy", scenario => scenario.Setup.BeginScope().Do(message => scopes.Add(message)));

			logger.BeginScope("before")?.Dispose();
			logger.Mock.TransitionTo("busy");
			logger.BeginScope("in scenario")?.Dispose();

			await That(scopes).IsEqualTo(["in scenario",]);
		}

		[Test]
		public async Task Setup_WithCategory_ShouldOnlyMatchTheScopesOfTheCategory()
		{
			int calls = 0;
			ILogger<LoggerTests> logger = ILogger<LoggerTests>.CreateMock();
			logger.Mock.Setup.BeginScope().WithCategory<LoggerTests>().Do(() => calls++);
			logger.Mock.Setup.BeginScope().WithCategory("Other").Do(() => calls += 10);

			logger.BeginScope("scope")?.Dispose();

			await That(calls).IsEqualTo(1);
		}

		[Test]
		public async Task SetupGeneric_ShouldStillMatchTheScopesOfAnyStateType()
		{
			List<object?> states = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.SetupGeneric.BeginScope(It.IsAny<object?>()).Do(state => states.Add(state));

			logger.BeginScope("scope")?.Dispose();
			logger.BeginScope(42)?.Dispose();

			await That(states).IsEqualTo(["scope", 42,]);
		}

		[Test]
		public async Task SetupGeneric_WithATypedMatcher_ShouldOnlyMatchTheScopesOfThatStateType()
		{
			List<object?> states = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.SetupGeneric.BeginScope(It.IsAny<string>()).Do(state => states.Add(state));

			logger.BeginScope("scope")?.Dispose();
			logger.BeginScope<object>("object")?.Dispose();
			logger.BeginScope(42)?.Dispose();

			await That(states).IsEqualTo(["scope",]);
			await That(logger.Mock.VerifyGeneric.BeginScope(It.IsAny<string>())).Once();
			await That(logger.Mock.VerifyGeneric.BeginScope(It.IsAny<object>())).Exactly(3);
		}

		[Test]
		public async Task Verify_WithMessageTemplate_ShouldMatchTheTemplateAndProperties()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("Order {OrderId}", 42))
			{
			}

			await That(logger.Mock.Verify.BeginScope()
				.WithMessage(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 42))).Once();
			await That(logger.Mock.Verify.BeginScope()
				.WithMessage(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 43))).Never();
		}

		[Test]
		public async Task Verify_WithDefineScope_ShouldMatchTheTemplate()
		{
			ILogger logger = ILogger.CreateMock();

			using (s_orderScope(logger, 42))
			{
			}

			await That(logger.Mock.Verify.BeginScope()
				.WithMessage(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 42))).Once();
		}

		[Test]
		public async Task Verify_WithProperty_ShouldMatchDictionaryScopes()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope(new Dictionary<string, object?> { ["Tenant"] = "acme", }))
			{
			}

			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "acme")).Once();
			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", It.Matches("ac*"))).Once();
			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "other")).Never();
			await That(logger.Mock.Verify.BeginScope().WithProperty("Region", "acme")).Never();
		}

		[Test]
		public async Task Verify_WithProperty_WhenStateIsNotStructured_ShouldNotMatch()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope(new Dictionary<string, string> { ["Tenant"] = "acme", }))
			{
			}

			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "acme")).Never()
				.Because("the logging providers only read the properties of key/value pairs with object values");
		}

		[Test]
		public async Task Verify_WithMessage_ShouldMatchTheFormattedState()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("Order {OrderId}", 42))
			using (logger.BeginScope("plain"))
			{
			}

			await That(logger.Mock.Verify.BeginScope().WithMessage("Order 42")).Once();
			await That(logger.Mock.Verify.BeginScope().WithMessage(It.Matches("Order*"))).Once();
			await That(logger.Mock.Verify.BeginScope()).Twice();
		}

		[Test]
		public async Task Verify_WithCategory_ShouldMatchTheCategoryOfTheLogger()
		{
			ILogger<LoggerTests> logger = ILogger<LoggerTests>.CreateMock();

			using (logger.BeginScope("scope"))
			{
			}

			await That(logger.Mock.Verify.BeginScope().WithCategory<LoggerTests>()).Once();
			await That(logger.Mock.Verify.BeginScope().WithCategory("Other")).Never();
		}

		[Test]
		public async Task Verify_WithTypedVerification_ShouldStillMatch()
		{
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope("scope"))
			{
			}

			await That(logger.Mock.Verify.BeginScope<string>(It.Is("scope"))).Once();
		}

		[Test]
		public async Task Verify_WhenNotMatching_ShouldDescribeTheFilters()
		{
			ILogger logger = ILogger.CreateMock();

			void Act() => logger.Mock.Verify.BeginScope().WithMessage("Order 42").WithProperty("OrderId", 42)
				.WithCategory("Orders").Once();

			await That(Act).Throws<MockVerificationException>()
				.WithMessage("Expected that mock invoked method BeginScope().WithMessage(\"Order 42\").WithProperty(\"OrderId\", 42).WithCategory(\"Orders\") exactly once, but it never did.");
		}

		[Test]
		public async Task VerifySetup_ShouldCountTheScopesMatchingTheSetup()
		{
			ILogger logger = ILogger.CreateMock();
			IMethodSetup setup = logger.Mock.Setup.BeginScope().WithProperty("OrderId", 42);

			logger.BeginScope("Order {OrderId}", 42)?.Dispose();
			logger.BeginScope("Order {OrderId}", 43)?.Dispose();
			logger.BeginScope("Order {OrderId}", 42)?.Dispose();

			await That(logger.Mock.VerifySetup(setup)).Twice();
		}

		[Test]
		public async Task VerifyThatAllSetupsAreUsed_ShouldConsiderTheScopesMatchingTheSetup()
		{
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.BeginScope().WithMessage("used");
			logger.Mock.Setup.BeginScope().WithMessage("unused");

			logger.BeginScope("used")?.Dispose();
			bool allUsedBefore = logger.Mock.VerifyThatAllSetupsAreUsed();
			logger.BeginScope("unused")?.Dispose();
			bool allUsedAfter = logger.Mock.VerifyThatAllSetupsAreUsed();

			await That(allUsedBefore).IsFalse();
			await That(allUsedAfter).IsTrue();
		}

		[Test]
		public async Task WithoutSetup_ShouldReturnAScope()
		{
			ILogger logger = ILogger.CreateMock();

			IDisposable? scope = logger.BeginScope("scope");

			await That(scope).IsNotNull()
				.Because("the mock tracks the scope until it is disposed");
		}

		[Test]
		public async Task WithWrappedLogger_ShouldForwardTheScopeAndDisposeIt()
		{
			ScopeRecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);

			using (logger.BeginScope("Order {OrderId}", 42))
			{
				logger.LogError("failed");
			}

			await That(wrapped.Scopes).IsEqualTo(["Order 42",]);
			await That(wrapped.DisposedScopes).IsEqualTo(1);
			await That(logger.Mock.Verify.LogError().WithScopeProperty("OrderId", 42)).Once();
		}

		[Test]
		public async Task WithWrappedLogger_WhenSetupReturnsAValue_ShouldDisposeTheWrappedScope()
		{
			ScopeRecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);
			using CancellationTokenSource scope = new();
			logger.Mock.Setup.BeginScope().Returns(scope);

			IDisposable? result = logger.BeginScope("scope");

			await That(result).IsSameAs(scope);
			await That(wrapped.DisposedScopes).IsEqualTo(1)
				.Because("the setup replaces the scope of the wrapped logger, which must not stay open");
		}

		[Test]
		public async Task WithWrappedLogger_WhenSetupThrows_ShouldDisposeTheWrappedScope()
		{
			ScopeRecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);
			logger.Mock.Setup.BeginScope().Throws<InvalidOperationException>();

			void Act() => logger.BeginScope("scope");

			await That(Act).Throws<InvalidOperationException>();
			await That(wrapped.DisposedScopes).IsEqualTo(1);
		}

		[Test]
		public async Task WithWrappedLogger_WhenGenericSetupThrows_ShouldDisposeTheWrappedScope()
		{
			ScopeRecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);
			logger.Mock.SetupGeneric.BeginScope(It.IsAny<object?>()).Throws<InvalidOperationException>();

			void Act() => logger.BeginScope("scope");

			await That(Act).Throws<InvalidOperationException>();
			await That(wrapped.DisposedScopes).IsEqualTo(1);
		}

		[Test]
		public async Task WithWrappedLogger_WhenCallbackThrows_ShouldDisposeTheWrappedScope()
		{
			ScopeRecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);
			logger.Mock.Setup.BeginScope().Do(() => throw new InvalidOperationException());

			void Act() => logger.BeginScope("scope");

			await That(Act).Throws<InvalidOperationException>();
			await That(wrapped.DisposedScopes).IsEqualTo(1);
		}

		[Test]
		public async Task WithWrappedLogger_WhenNotSetup_ShouldReturnATrackedScopeThatDisposesTheWrappedScope()
		{
			ScopeRecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);

			IDisposable? scope = logger.BeginScope("scope");
			bool disposedBefore = wrapped.DisposedScopes > 0;
			scope?.Dispose();

			await That(disposedBefore).IsFalse();
			await That(wrapped.DisposedScopes).IsEqualTo(1);
		}

		[Test]
		public async Task WithThrowingWhenNotSetup_ShouldReturnATrackedScope()
		{
			ILogger logger = ILogger.CreateMock(MockBehavior.Default.ThrowingWhenNotSetup());
			logger.Mock.Setup.LogError();

			using (logger.BeginScope("scope"))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.LogError().WithScope("scope")).Once();
		}

		[Test]
		public async Task CombinationMock_ShouldSupportScopeSetupsAndVerifications()
		{
			List<string> scopes = [];
			IChocolateDispenser mock = IChocolateDispenser.CreateMock().Implementing<ILogger>();
			mock.Mock.As<ILogger>().Setup.BeginScope().Do(message => scopes.Add(message));
			ILogger logger = (ILogger)mock;

			using (logger.BeginScope("Order {OrderId}", 42))
			{
				logger.LogError("failed");
			}

			await That(scopes).IsEqualTo(["Order 42",]);
			await That(mock.Mock.As<ILogger>().Verify.BeginScope().WithProperty("OrderId", 42)).Once();
			await That(mock.Mock.As<ILogger>().Verify.LogError().WithScopeProperty("OrderId", 42)).Once();
		}

		private sealed class ScopeRecordingLogger : ILogger
		{
			public List<string> Scopes { get; } = [];

			public int DisposedScopes { get; private set; }

			public IDisposable BeginScope<TState>(TState state) where TState : notnull
			{
				Scopes.Add(state.ToString()!);
				return new Scope(this);
			}

			public bool IsEnabled(LogLevel logLevel)
				=> true;

			public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
				Func<TState, Exception?, string> formatter)
			{
			}

			private sealed class Scope(ScopeRecordingLogger logger) : IDisposable
			{
				public void Dispose()
					=> logger.DisposedScopes++;
			}
		}
	}
}

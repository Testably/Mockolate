#pragma warning disable CA1873 // Avoid potentially expensive logging
#pragma warning disable CA2254 // Template should be a static expression
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Mockolate.Setup;
using Mockolate.Verify;

namespace Mockolate.Tests.Logging;

public sealed partial class LoggerTests
{
	public sealed class CaptureTests
	{
		[Test]
		public async Task Log_ShouldCallTheFormatterOnceWhenTheCallIsMade()
		{
			int formatterCalls = 0;
			ILogger logger = ILogger.CreateMock();

			logger.Log(LogLevel.Information, 0, "state", null, (state, _) =>
			{
				formatterCalls++;
				return state;
			});

			await That(formatterCalls).IsEqualTo(1)
				.Because("the message is formatted when the call is made, even when nothing inspects it");
		}

		[Test]
		public async Task Log_WithSetupsAndVerifications_ShouldNotCallTheFormatterAgain()
		{
			int formatterCalls = 0;
			List<string> messages = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.LogInformation().WithMessage(It.Matches("st*"));
			logger.Mock.Setup.LogInformation().WithMessage("state").Do((_, _, message, _) => messages.Add(message));

			logger.Log(LogLevel.Information, 0, "state", null, (state, _) =>
			{
				formatterCalls++;
				return state;
			});

			await That(logger.Mock.Verify.LogInformation().WithMessage("state")).Once();
			await That(logger.Mock.Verify.Log().WithMessage(It.Matches("*tat*"))).Once();
			await That(messages).IsEqualTo(["state",]);
			await That(formatterCalls).IsEqualTo(1);
		}

		[Test]
		public async Task Log_WhenTheArgumentsChangeAfterTheCall_ShouldMatchTheLoggedMessageAndProperties()
		{
			ILogger logger = ILogger.CreateMock();

			object?[] reused = ["Dark",];
			logger.LogInformation("There is no {Type} chocolate", reused);
			reused[0] = "Milk";

			await That(logger.Mock.Verify.LogInformation().WithMessage("There is no Dark chocolate")).Once();
			await That(logger.Mock.Verify.LogInformation().WithMessage("There is no Milk chocolate")).Never();
			await That(logger.Mock.Verify.LogInformation()
				.WithMessage(It.MatchesTemplate("There is no {Type} chocolate").WithProperty("Type", "Dark"))).Once();
			await That(logger.Mock.Verify.LogInformation()
				.WithMessage(It.MatchesTemplate("There is no {Type} chocolate").WithProperty("Type", "Milk"))).Never();
		}

		[Test]
		public async Task Log_WhenTheStateChangesAfterTheCall_ShouldMatchTheLoggedMessageAndProperties()
		{
			MutableState state = new("Order {OrderId}") { Value = 1, };
			ILogger logger = ILogger.CreateMock();

			logger.Log(LogLevel.Warning, 0, state, null, (s, _) => s.ToString());
			state.Value = 2;

			await That(logger.Mock.Verify.LogWarning().WithMessage("Order 1")).Once();
			await That(logger.Mock.Verify.LogWarning().WithMessage("Order 2")).Never();
			await That(logger.Mock.Verify.LogWarning()
				.WithMessage(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 1))).Once();
			await That(logger.Mock.Verify.LogWarning()
				.WithMessage(It.MatchesTemplate("Order {OrderId}").WithProperty("OrderId", 2))).Never();
		}

		[Test]
		public async Task Log_WhenTheLevelIsDisabled_ShouldStillRecordAndFormatTheCall()
		{
			int formatterCalls = 0;
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.IsEnabled(It.IsAny<LogLevel>()).Returns(false);

			logger.Log(LogLevel.Debug, 0, "state", null, (state, _) =>
			{
				formatterCalls++;
				return state;
			});

			await That(formatterCalls).IsEqualTo(1);
			await That(logger.Mock.Verify.LogDebug().WithMessage("state")).Once()
				.Because("the mock records the calls the code under test makes, whatever IsEnabled answers");
			await That(logger.Mock.Verify.IsEnabled(It.IsAny<LogLevel>())).Never()
				.Because("the mock does not call IsEnabled itself");
		}

		[Test]
		public async Task Log_WhenTheFormatterThrows_ShouldRecordTheCallWithAMessageThatNamesTheException()
		{
			int formatterCalls = 0;
			List<string> messages = [];
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.LogError().Do((_, _, message, _) => messages.Add(message));

			logger.Log<string>(LogLevel.Error, 0, "state", null, (_, _) =>
			{
				formatterCalls++;
				throw new FormatException("bad format");
			});

			await That(formatterCalls).IsEqualTo(1);
			await That(messages).IsEqualTo(["<formatter threw FormatException: bad format>",]);
			await That(logger.Mock.Verify.LogError().WithMessage("<formatter threw FormatException: bad format>")).Once();
		}

		[Test]
		public async Task Log_WhenTheFormatterThrowsInsideACatchBlock_ShouldKeepTheOriginalException()
		{
			ILogger logger = ILogger.CreateMock();
			InvalidOperationException original = new("original");

			void Act()
			{
				try
				{
					throw original;
				}
				catch (InvalidOperationException exception)
				{
					logger.Log<string>(LogLevel.Error, 0, "state", exception, (_, _) => throw new FormatException("bad format"));
					throw;
				}
			}

			await That(Act).Throws<InvalidOperationException>().Which.IsSameAs(original);
			await That(logger.Mock.Verify.LogError().WithException<InvalidOperationException>()).Once();
		}

		[Test]
		public async Task Log_WhenTheFormatterThrowsAndTheLevelIsDisabled_ShouldNotThrow()
		{
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.IsEnabled(It.IsAny<LogLevel>()).Returns(false);

			void Act()
				=> logger.Log<string>(LogLevel.Debug, 0, "state", null, (_, _) => throw new FormatException("bad format"));

			await That(Act).DoesNotThrow();
			await That(logger.Mock.Verify.LogDebug().WithMessage(It.Matches("<formatter threw FormatException:*"))).Once();
		}

		[Test]
		public async Task Log_WhenTheFormatterThrows_ShouldStillCallTheWrappedLogger()
		{
			SwallowingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);

			logger.Log<string>(LogLevel.Error, 0, "state", null, (_, _) => throw new FormatException("bad format"));

			await That(wrapped.Failures).IsEqualTo(["bad format",])
				.Because("the wrapped logger receives the original formatter and decides itself what to do when it throws");
			await That(logger.Mock.Verify.LogError()).Once();
		}

		[Test]
		public async Task Log_WhenTheFormatterThrowsAndTheWrappedLoggerRethrows_ShouldThrowAndStillRecordTheCall()
		{
			LoggerClassTests.RecordingLogger wrapped = new();
			ILogger logger = ILogger.CreateMock().Wrapping(wrapped);
			FormatException formatException = new("bad format");

			void Act()
			{
				try
				{
					throw new InvalidOperationException("original");
				}
				catch (InvalidOperationException exception)
				{
					logger.Log<string>(LogLevel.Error, 0, "state", exception, (_, _) => throw formatException);
					throw;
				}
			}

			await That(Act).Throws<FormatException>().Which.IsSameAs(formatException)
				.Because("the wrapped logger calls the original formatter and lets its exception escape");
			await That(logger.Mock.Verify.LogError().WithMessage("<formatter threw FormatException: bad format>")).Once();
		}

		[Test]
		public async Task Log_WhenTheMessageOfTheFormatterExceptionThrows_ShouldNameTheExceptionType()
		{
			ILogger logger = ILogger.CreateMock();

			logger.Log<string>(LogLevel.Error, 0, "state", null, (_, _) => throw new ExceptionWithThrowingMessage());

			await That(logger.Mock.Verify.LogError().WithMessage("<formatter threw ExceptionWithThrowingMessage>")).Once();
		}

		[Test]
		public async Task Log_WithoutFormatter_WhenToStringThrows_ShouldNameToString()
		{
			ILogger logger = ILogger.CreateMock();

			logger.Log(LogLevel.Error, 0, new ThrowingState(), null, null!);

			await That(logger.Mock.Verify.LogError().WithMessage("<ToString() threw FormatException: bad scope>")).Once();
		}

		[Test]
		public async Task Log_WhenTheFormatterReturnsNull_ShouldUseAnEmptyMessage()
		{
			ILogger logger = ILogger.CreateMock();

			logger.Log<string>(LogLevel.Error, 0, "state", null, (_, _) => null!);

			await That(logger.Mock.Verify.LogError().WithMessage("")).Once();
		}

		[Test]
		public async Task BeginScope_WhenTheStateChangesAfterTheCall_ShouldMatchTheFormattedStateAndPropertiesOfTheStart()
		{
			MutableState state = new("Tenant {Tenant}") { Value = "acme", };
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope(state))
			{
				logger.LogError("before");
				state.Value = "other";
				logger.LogError("after");
			}

			await That(logger.Mock.Verify.BeginScope().WithMessage("Tenant acme")).Once();
			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "acme")).Once();
			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "other")).Never();
			await That(logger.Mock.Verify.LogError().WithScope("Tenant acme")).Twice();
			await That(logger.Mock.Verify.LogError().WithScopeProperty("Tenant", "acme")).Twice()
				.Because("the scope keeps the state it had when it began");
			await That(logger.Mock.Verify.LogError().WithScope(It.MatchesTemplate("Tenant {Tenant}").WithProperty("Tenant", "other"))).Never();
		}

		[Test]
		public async Task BeginScope_WhenTheDictionaryChangesAfterTheCall_ShouldMatchThePropertiesOfTheStart()
		{
			Dictionary<string, object?> state = new() { ["Tenant"] = "acme", };
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope(state))
			{
				state["Tenant"] = "other";
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.BeginScope().WithProperty("Tenant", "acme")).Once();
			await That(logger.Mock.Verify.LogError().WithScopeProperty("Tenant", "acme")).Once();
		}

		[Test]
		public async Task BeginScope_ShouldFormatTheStateOnce()
		{
			CountingState state = new();
			ILogger logger = ILogger.CreateMock();
			logger.Mock.Setup.BeginScope().WithMessage("counting");

			using (logger.BeginScope(state))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.BeginScope().WithMessage("counting")).Once();
			await That(logger.Mock.Verify.LogError().WithScope("counting")).Once();
			await That(state.ToStringCalls).IsEqualTo(1);
		}

		[Test]
		public async Task BeginScope_WhenTheStateThrowsWhileFormatting_ShouldRecordTheScopeWithAMessageThatNamesTheException()
		{
			ThrowingState state = new();
			ILogger logger = ILogger.CreateMock();

			using (logger.BeginScope(state))
			{
				logger.LogError("failed");
			}

			await That(logger.Mock.Verify.BeginScope().WithMessage("<ToString() threw FormatException: bad scope>")).Once();
			await That(logger.Mock.Verify.LogError().WithScope("<ToString() threw FormatException: bad scope>")).Once();
		}

		[Test]
		public async Task BeginScope_WhenTheStateChangesAfterTheCall_ShouldDescribeTheScopeWithItsFormattedState()
		{
			MutableState state = new("Tenant {Tenant}") { Value = "acme", };
			ILogger logger = ILogger.CreateMock();
			using (logger.BeginScope(state))
			{
			}

			state.Value = "other";
			string[] interactions = ((IMock)logger).MockRegistry.Interactions
				.Select(interaction => interaction.ToString()!)
				.ToArray();

			await That(interactions).HasSingle().Which.EndsWith("BeginScope<LoggerTests.CaptureTests.MutableState>(Tenant acme)");
		}

		[Test]
		public async Task Log_WhenTheStateCannotBeEnumerated_ShouldTreatItAsNotStructured()
		{
			ILogger logger = ILogger.CreateMock();

			logger.Log(LogLevel.Error, 0, new ThrowingProperties(), null, (_, _) => "message");

			await That(logger.Mock.Verify.LogError().WithMessage("message")).Once();
			await That(logger.Mock.Verify.LogError().WithMessage(It.MatchesTemplate("message"))).Never();
		}

		private sealed class MutableState(string template) : IReadOnlyList<KeyValuePair<string, object?>>
		{
			private readonly string _name = template.Substring(template.IndexOf('{') + 1,
				template.IndexOf('}') - template.IndexOf('{') - 1);

			public object? Value { get; set; }

			public int Count => 2;

			public KeyValuePair<string, object?> this[int index]
				=> index switch
				{
					0 => new KeyValuePair<string, object?>(_name, Value),
					1 => new KeyValuePair<string, object?>("{OriginalFormat}", template),
					_ => throw new ArgumentOutOfRangeException(nameof(index)),
				};

			public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
			{
				for (int i = 0; i < Count; i++)
				{
					yield return this[i];
				}
			}

			IEnumerator IEnumerable.GetEnumerator()
				=> GetEnumerator();

			public override string ToString()
				=> template.Replace("{" + _name + "}", Value?.ToString());
		}

		private sealed class CountingState
		{
			public int ToStringCalls { get; private set; }

			public override string ToString()
			{
				ToStringCalls++;
				return "counting";
			}
		}

		private sealed class ThrowingProperties : IEnumerable<KeyValuePair<string, object?>>
		{
			public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
				=> throw new InvalidOperationException("not enumerable");

			IEnumerator IEnumerable.GetEnumerator()
				=> GetEnumerator();
		}

		private sealed class SwallowingLogger : ILogger
		{
			public List<string> Failures { get; } = [];

			public IDisposable? BeginScope<TState>(TState state) where TState : notnull
				=> null;

			public bool IsEnabled(LogLevel logLevel)
				=> true;

			public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
				Func<TState, Exception?, string> formatter)
			{
				try
				{
					_ = formatter(state, exception);
				}
				catch (FormatException formatException)
				{
					Failures.Add(formatException.Message);
				}
			}
		}

		private sealed class ExceptionWithThrowingMessage : Exception
		{
			public override string Message => throw new InvalidOperationException("no message");
		}

		private sealed class ThrowingState
		{
			public override string ToString()
				=> throw new FormatException("bad scope");
		}
	}
}

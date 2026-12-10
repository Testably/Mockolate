using System.Text;
using Mockolate.SourceGenerators.Entities;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	private const string LoggerFullName = "global::Microsoft.Extensions.Logging.ILogger";

	private static readonly string[] LogLevelNames = ["Trace", "Debug", "Information", "Warning", "Error", "Critical",];

	/// <summary>
	///     The category type <c>T</c> of a mocked <c>ILogger&lt;T&gt;</c>, or <see langword="null" /> for any other type.
	/// </summary>
	internal static string? GetLoggerCategoryType(string classFullName)
	{
		const string genericLoggerPrefix = LoggerFullName + "<";
		return classFullName.StartsWith(genericLoggerPrefix, StringComparison.Ordinal) &&
		       classFullName.EndsWith(">", StringComparison.Ordinal)
			? classFullName.Substring(genericLoggerPrefix.Length, classFullName.Length - genericLoggerPrefix.Length - 1)
			: null;
	}

	private static void AppendLoggerMockExtensions(StringBuilder sb, Class @class, string name)
	{
		if (!HasAdapter(@class, MockAdapter.LoggerFactory))
		{
			return;
		}

		sb.AppendLine();
		sb.Append("\t/// <inheritdoc cref=\"MockExtensionsFor").Append(name).Append("\" />").AppendLine();
		sb.Append("\textension(global::Mockolate.Mock.IMockFor").Append(name).Append(" mock)").AppendLine();
		sb.Append("\t{").AppendLine();
		sb.AppendXmlSummary("Gets the logger mock that <c>CreateLogger</c> returns for the <paramref name=\"categoryName\" /> when it has no setup.");
		sb.AppendXmlRemarks("Use it to set up or verify the logger before the code under test creates it.");
		sb.AppendXmlParam("categoryName", "The category name of the logger.");
		sb.Append("\t\tpublic global::Microsoft.Extensions.Logging.ILogger GetLogger(string categoryName)").AppendLine();
		sb.Append("\t\t\t=> global::Mockolate.MockolateLogging.CreateLogger(((global::Mockolate.IMock)mock).MockRegistry, categoryName);").AppendLine();
		sb.AppendLine();
		sb.AppendXmlSummary("Gets the logger mock that <c>CreateLogger</c> returns for the category of <typeparamref name=\"TCategoryName\" /> when it has no setup.");
		sb.AppendXmlRemarks("The category name is the one that <c>ILogger&lt;TCategoryName&gt;</c> uses, so this is the logger that a <c>Logger&lt;TCategoryName&gt;</c> created by the factory writes to.");
		sb.AppendXmlTypeParam("TCategoryName", "The type whose name is the category name of the logger.");
		sb.Append("\t\tpublic global::Microsoft.Extensions.Logging.ILogger<TCategoryName> GetLogger<TCategoryName>()").AppendLine();
		sb.Append("\t\t\t=> global::Mockolate.MockolateLogging.GetLogger<TCategoryName>(((global::Mockolate.IMock)mock).MockRegistry);").AppendLine();
		sb.Append("\t}").AppendLine();
	}

	public static string Logging(bool hasLoggerFactory, LoggerMockNames loggerMockNames)
	{
		StringBuilder sb = InitializeBuilder();
		sb.Append("""
		          #nullable enable annotations

		          namespace Mockolate.Interactions
		          {
		          	/// <summary>
		          	///     A recorded call of <c>ILogger.Log</c> or <c>ILogger.BeginScope</c> with its formatted message.
		          	/// </summary>
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal interface ILogEntry : global::Mockolate.Interactions.IMethodInteraction
		          	{
		          		/// <summary>
		          		///     The message of the entry, formatted from its state when the call was made.
		          		/// </summary>
		          		string Message { get; }

		          		/// <summary>
		          		///     The category of the logger, or <see langword="null" /> when the logger has none.
		          		/// </summary>
		          		string? Category { get; }

		          		/// <summary>
		          		///     The properties of the structured state, with the message template as <c>{OriginalFormat}</c>, as they were
		          		///     when the call was made, or <see langword="null" /> when the state is not structured. It is a snapshot that must
		          		///     not be modified.
		          		/// </summary>
		          		global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>>? Properties { get; }
		          	}

		          	/// <summary>
		          	///     A recorded call of <c>ILogger.Log</c> with its formatted message.
		          	/// </summary>
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal interface ILogInvocation : ILogEntry
		          	{
		          		/// <summary>
		          		///     The level of the log entry.
		          		/// </summary>
		          		global::Microsoft.Extensions.Logging.LogLevel LogLevel { get; }

		          		/// <summary>
		          		///     The event id of the log entry.
		          		/// </summary>
		          		global::Microsoft.Extensions.Logging.EventId EventId { get; }

		          		/// <summary>
		          		///     The exception of the log entry.
		          		/// </summary>
		          		global::System.Exception? Exception { get; }

		          		/// <summary>
		          		///     The structured state of the log entry with the message template and its properties, as it was when the
		          		///     call was made, or <see langword="null" /> when the state is not structured. It is a snapshot that must not be
		          		///     modified.
		          		/// </summary>
		          		global::System.Collections.Generic.IReadOnlyList<global::System.Collections.Generic.KeyValuePair<string, object?>>? State { get; }

		          		/// <summary>
		          		///     The innermost scope that was active when the entry was logged, or <see langword="null" /> when none was.
		          		/// </summary>
		          		global::Mockolate.MockolateLogging.LogScope? Scope { get; }
		          	}

		          	/// <summary>
		          	///     A recorded call of <c>ILogger.BeginScope</c>.
		          	/// </summary>
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal interface IScopeInvocation : ILogEntry
		          	{
		          	}

		          	/// <summary>
		          	///     A recorded call of <c>ILogger.BeginScope</c> with the state type <typeparamref name="TState" />.
		          	/// </summary>
		          	/// <remarks>
		          	///     The state is formatted with <c>ToString()</c> and its properties are copied when <c>BeginScope</c> is called, so
		          	///     that later changes of the state do not change what the logging setups and verifications see. When
		          	///     <c>ToString()</c> throws, the message names the exception instead, see
		          	///     <see cref="global::Mockolate.MockolateLogging.FormatFailure" />.
		          	/// </remarks>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class ScopeInvocation<TState> : global::Mockolate.Interactions.MethodInvocation<TState>, IScopeInvocation
		          	{
		          		/// <inheritdoc cref="ScopeInvocation{TState}" />
		          		public ScopeInvocation(string name, string? category, TState state)
		          			: base(name, global::Mockolate.Internals.TypeArguments.Of<TState>(), state)
		          		{
		          			Category = category;
		          			Properties = global::Mockolate.MockolateLogging.CaptureProperties(state);
		          			try
		          			{
		          				Message = state?.ToString() ?? "";
		          			}
		          			catch (global::System.Exception formatException)
		          			{
		          				Message = global::Mockolate.MockolateLogging.FormatFailure("ToString()", formatException);
		          			}
		          		}

		          		/// <inheritdoc />
		          		public string Message { get; }

		          		/// <inheritdoc />
		          		public string? Category { get; }

		          		/// <summary>
		          		///     The properties of the structured state as they were when the scope began, or <see langword="null" /> when the
		          		///     state is not structured or could not be enumerated. It is a snapshot that must not be modified.
		          		/// </summary>
		          		internal global::System.Collections.Generic.KeyValuePair<string, object?>[]? Properties { get; }

		          		/// <inheritdoc />
		          		global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>>? ILogEntry.Properties
		          			=> Properties;

		          		/// <inheritdoc cref="object.ToString()" />
		          		public override string ToString()
		          			=> $"invoke method {(global::Mockolate.Internals.ValueFormatter.FormatMethodName(Name))}({((object?)Parameter1 switch { null => "null", string => $"\"{Message}\"", _ => Message, })})";
		          	}

		          	/// <summary>
		          	///     A recorded call of <c>ILogger.Log</c> with the state type <typeparamref name="TState" />.
		          	/// </summary>
		          	/// <remarks>
		          	///     The mock calls the formatter once, when the call is made, and the properties of a structured state are
		          	///     copied, so that later changes of the state do not change what the logging setups and verifications see.
		          	///     When the formatter throws, the message names the exception instead, see
		          	///     <see cref="global::Mockolate.MockolateLogging.FormatFailure" />.
		          	/// </remarks>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class LogInvocation<TState> : global::Mockolate.Interactions.MethodInvocation<global::Microsoft.Extensions.Logging.LogLevel, global::Microsoft.Extensions.Logging.EventId, TState, global::System.Exception?, global::System.Func<TState, global::System.Exception?, string>>, ILogInvocation
		          	{
		          		private readonly global::System.Collections.Generic.KeyValuePair<string, object?>[]? _properties;

		          		/// <inheritdoc cref="LogInvocation{TState}" />
		          		public LogInvocation(string name, string? category, global::Mockolate.MockolateLogging.LogScope? scope, global::Microsoft.Extensions.Logging.LogLevel logLevel, global::Microsoft.Extensions.Logging.EventId eventId, TState state, global::System.Exception? exception, global::System.Func<TState, global::System.Exception?, string> formatter)
		          			: base(name, global::Mockolate.Internals.TypeArguments.Of<TState>(), logLevel, eventId, state, exception, formatter)
		          		{
		          			Category = category;
		          			Scope = scope;
		          			_properties = global::Mockolate.MockolateLogging.CaptureProperties(state);
		          			try
		          			{
		          				// A missing formatter is tolerated like a missing message: the state formats itself.
		          				Message = (formatter is null ? state?.ToString() : formatter(state, exception)) ?? "";
		          			}
		          			catch (global::System.Exception formatException)
		          			{
		          				Message = global::Mockolate.MockolateLogging.FormatFailure(formatter is null ? "ToString()" : "formatter", formatException);
		          			}
		          		}

		          		/// <inheritdoc />
		          		global::Microsoft.Extensions.Logging.LogLevel ILogInvocation.LogLevel => Parameter1;

		          		/// <inheritdoc />
		          		global::Microsoft.Extensions.Logging.EventId ILogInvocation.EventId => Parameter2;

		          		/// <inheritdoc />
		          		public string Message { get; }

		          		/// <inheritdoc />
		          		global::System.Exception? ILogInvocation.Exception => Parameter4;

		          		/// <inheritdoc />
		          		public string? Category { get; }

		          		/// <inheritdoc />
		          		public global::Mockolate.MockolateLogging.LogScope? Scope { get; }

		          		/// <inheritdoc />
		          		global::System.Collections.Generic.IReadOnlyList<global::System.Collections.Generic.KeyValuePair<string, object?>>? ILogInvocation.State
		          			=> _properties;

		          		/// <inheritdoc />
		          		global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>>? ILogEntry.Properties
		          			=> _properties;

		          		/// <inheritdoc cref="object.ToString()" />
		          		public override string ToString()
		          			=> $"invoke method Log({Parameter1}, {Parameter2}, {Message}, {Parameter4?.ToString() ?? "null"})";
		          	}
		          }

		          namespace Mockolate.Parameters
		          {
		          	/// <summary>
		          	///     Matches the message template and the properties of a call of <c>ILogger.Log</c> or <c>ILogger.BeginScope</c>.
		          	/// </summary>
		          	/// <remarks>
		          	///     Created by <c>It.MatchesTemplate(…)</c> and passed to <c>WithMessage(…)</c> or <c>WithScope(…)</c> of a logging setup or verification.
		          	/// </remarks>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class LogTemplateMatch
		          	{
		          		private const string OriginalFormat = "{OriginalFormat}";
		          		private readonly string _template;
		          		private readonly global::System.Text.StringBuilder _description = new();
		          		private (string Name, global::System.Func<object?, bool> Matches)[] _properties = [];

		          		/// <inheritdoc cref="LogTemplateMatch" />
		          		public LogTemplateMatch(string template)
		          		{
		          			_template = template;
		          			_description.Append("It.MatchesTemplate(\"").Append(template).Append("\")");
		          		}

		          		/// <summary>
		          		///     Additionally requires the property <paramref name="name" /> to equal the <paramref name="value" />.
		          		/// </summary>
		          		public LogTemplateMatch WithProperty(string name, object? value)
		          			=> Add(name, Is(value), Describe(value));

		          		/// <summary>
		          		///     Additionally requires the property <paramref name="name" /> to match the <paramref name="value" />.
		          		/// </summary>
		          		public LogTemplateMatch WithProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          			=> Add(name, Is(value), value.ToString());

		          		/// <summary>
		          		///     Whether the structured <paramref name="state" /> of a log call or scope has the template and the properties.
		          		/// </summary>
		          		public bool Matches(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>>? state)
		          		{
		          			if (state is null || !TryGetValue(state, OriginalFormat, out object? template) || !string.Equals(template as string, _template, global::System.StringComparison.Ordinal))
		          			{
		          				return false;
		          			}

		          			foreach ((string name, global::System.Func<object?, bool> matches) in global::System.Threading.Volatile.Read(ref _properties))
		          			{
		          				if (!TryGetValue(state, name, out object? actual) || !matches(actual))
		          				{
		          					return false;
		          				}
		          			}

		          			return true;
		          		}

		          		/// <summary>
		          		///     Whether a property value equals the <paramref name="value" />.
		          		/// </summary>
		          		internal static global::System.Func<object?, bool> Is(object? value)
		          			=> actual => Equals(actual, value);

		          		/// <summary>
		          		///     Whether a property value matches the <paramref name="value" />.
		          		/// </summary>
		          		internal static global::System.Func<object?, bool> Is<T>(global::Mockolate.Parameters.IParameter<T> value)
		          		{
		          			global::Mockolate.Parameters.IParameterMatch<T> match = global::Mockolate.CovariantParameterAdapter<T>.Wrap(value);
		          			return actual => actual is T typed ? match.Matches(typed) : actual is null && default(T) is null && match.Matches(default!);
		          		}

		          		/// <summary>
		          		///     The <paramref name="value" /> as it is written in a setup or verification.
		          		/// </summary>
		          		internal static string? Describe(object? value)
		          			=> value switch
		          			{
		          				null => "null",
		          				string text => $"\"{text}\"",
		          				_ => value.ToString(),
		          			};

		          		/// <summary>
		          		///     Gets the property <paramref name="name" /> of the structured <paramref name="state" />.
		          		/// </summary>
		          		internal static bool TryGetValue(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>> state, string name, out object? value)
		          		{
		          			if (state is global::System.Collections.Generic.IReadOnlyList<global::System.Collections.Generic.KeyValuePair<string, object?>> list)
		          			{
		          				for (int i = 0; i < list.Count; i++)
		          				{
		          					if (list[i].Key == name)
		          					{
		          						value = list[i].Value;
		          						return true;
		          					}
		          				}
		          			}
		          			else
		          			{
		          				foreach (global::System.Collections.Generic.KeyValuePair<string, object?> property in state)
		          				{
		          					if (property.Key == name)
		          					{
		          						value = property.Value;
		          						return true;
		          					}
		          				}
		          			}

		          			value = null;
		          			return false;
		          		}

		          		/// <inheritdoc cref="object.ToString()" />
		          		public override string ToString()
		          		{
		          			lock (_description)
		          			{
		          				return _description.ToString();
		          			}
		          		}

		          		private LogTemplateMatch Add(string name, global::System.Func<object?, bool> matches, string? description)
		          		{
		          			lock (_description)
		          			{
		          				global::System.Threading.Volatile.Write(ref _properties, [.. _properties, (name, matches),]);
		          				_description.Append(".WithProperty(\"").Append(name).Append("\", ").Append(description).Append(')');
		          			}

		          			return this;
		          		}
		          	}
		          }

		          namespace Mockolate.Setup
		          {
		          	/// <summary>
		          	///     A setup of the calls of <c>ILogger.Log</c>, whatever the state type of the call is.
		          	/// </summary>
		          	/// <remarks>
		          	///     The callbacks receive the level, the event id, the formatted message and the exception.
		          	/// </remarks>
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal interface ILogSetup : global::Mockolate.Setup.IVoidMethodSetupWithCallback<global::Microsoft.Extensions.Logging.LogLevel, global::Microsoft.Extensions.Logging.EventId, string, global::System.Exception?>
		          	{
		          		/// <summary>
		          		///     Also matches the calls on a higher level.
		          		/// </summary>
		          		ILogSetup OrHigher();

		          		/// <summary>
		          		///     Only matches the calls whose formatted message is exactly the <paramref name="message" />.
		          		/// </summary>
		          		ILogSetup WithMessage(string message);

		          		/// <summary>
		          		///     Only matches the calls whose formatted message matches the <paramref name="message" />, e.g. <c>It.Matches("*failed*")</c>.
		          		/// </summary>
		          		ILogSetup WithMessage(global::Mockolate.Parameters.IParameter<string> message);

		          		/// <summary>
		          		///     Only matches the calls with the message template and properties of <paramref name="template" />, created by <c>It.MatchesTemplate(…)</c>.
		          		/// </summary>
		          		ILogSetup WithMessage(global::Mockolate.Parameters.LogTemplateMatch template);

		          		/// <summary>
		          		///     Only matches the calls whose exception matches the <paramref name="exception" />.
		          		/// </summary>
		          		ILogSetup WithException(global::Mockolate.Parameters.IParameter<global::System.Exception?> exception);

		          		/// <summary>
		          		///     Only matches the calls with an exception of type <typeparamref name="TException" />.
		          		/// </summary>
		          		ILogSetup WithException<TException>() where TException : global::System.Exception;

		          		/// <summary>
		          		///     Only matches the calls with the <paramref name="eventId" />.
		          		/// </summary>
		          		ILogSetup WithEventId(global::Microsoft.Extensions.Logging.EventId eventId);

		          		/// <summary>
		          		///     Only matches the calls whose event id matches the <paramref name="eventId" />.
		          		/// </summary>
		          		ILogSetup WithEventId(global::Mockolate.Parameters.IParameter<global::Microsoft.Extensions.Logging.EventId> eventId);

		          		/// <summary>
		          		///     Only matches the calls of a logger with the <paramref name="categoryName" />.
		          		/// </summary>
		          		ILogSetup WithCategory(string categoryName);

		          		/// <summary>
		          		///     Only matches the calls of a logger with the category of <typeparamref name="TCategoryName" />.
		          		/// </summary>
		          		ILogSetup WithCategory<TCategoryName>();

		          		/// <summary>
		          		///     Only matches the calls inside an active scope whose state formats exactly to the <paramref name="message" />.
		          		/// </summary>
		          		ILogSetup WithScope(string message);

		          		/// <summary>
		          		///     Only matches the calls inside an active scope whose formatted state matches the <paramref name="message" />.
		          		/// </summary>
		          		ILogSetup WithScope(global::Mockolate.Parameters.IParameter<string> message);

		          		/// <summary>
		          		///     Only matches the calls inside an active scope with the message template and properties of <paramref name="template" />, created by <c>It.MatchesTemplate(…)</c>.
		          		/// </summary>
		          		ILogSetup WithScope(global::Mockolate.Parameters.LogTemplateMatch template);

		          		/// <summary>
		          		///     Only matches the calls where the innermost active scope with the property <paramref name="name" /> has the <paramref name="value" />.
		          		/// </summary>
		          		ILogSetup WithScopeProperty(string name, object? value);

		          		/// <summary>
		          		///     Only matches the calls where the innermost active scope with the property <paramref name="name" /> has a value that matches the <paramref name="value" />.
		          		/// </summary>
		          		ILogSetup WithScopeProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value);
		          	}

		          	/// <summary>
		          	///     A setup of the calls of <c>ILogger.BeginScope</c>, whatever the state type of the call is.
		          	/// </summary>
		          	/// <remarks>
		          	///     The callbacks receive the formatted state.
		          	/// </remarks>
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal interface IScopeSetup : global::Mockolate.Setup.IReturnMethodSetupWithCallback<global::System.IDisposable?, string>
		          	{
		          		/// <summary>
		          		///     Only matches the scopes whose state formats exactly to the <paramref name="message" />.
		          		/// </summary>
		          		IScopeSetup WithMessage(string message);

		          		/// <summary>
		          		///     Only matches the scopes whose formatted state matches the <paramref name="message" />, e.g. <c>It.Matches("Order *")</c>.
		          		/// </summary>
		          		IScopeSetup WithMessage(global::Mockolate.Parameters.IParameter<string> message);

		          		/// <summary>
		          		///     Only matches the scopes with the message template and properties of <paramref name="template" />, created by <c>It.MatchesTemplate(…)</c>.
		          		/// </summary>
		          		IScopeSetup WithMessage(global::Mockolate.Parameters.LogTemplateMatch template);

		          		/// <summary>
		          		///     Only matches the scopes whose state has the property <paramref name="name" /> with the <paramref name="value" />.
		          		/// </summary>
		          		IScopeSetup WithProperty(string name, object? value);

		          		/// <summary>
		          		///     Only matches the scopes whose state has the property <paramref name="name" /> with a value that matches the <paramref name="value" />.
		          		/// </summary>
		          		IScopeSetup WithProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value);

		          		/// <summary>
		          		///     Only matches the scopes of a logger with the <paramref name="categoryName" />.
		          		/// </summary>
		          		IScopeSetup WithCategory(string categoryName);

		          		/// <summary>
		          		///     Only matches the scopes of a logger with the category of <typeparamref name="TCategoryName" />.
		          		/// </summary>
		          		IScopeSetup WithCategory<TCategoryName>();
		          	}
		          }

		          namespace Mockolate.Verify
		          {
		          	/// <summary>
		          	///     A verification of the calls of <c>ILogger.Log</c>, whatever the state type of the call is.
		          	/// </summary>
		          	/// <remarks>
		          	///     Narrow it down with the <c>With…</c> members and terminate it with a count assertion.
		          	/// </remarks>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class LogVerificationResult<TVerify> : global::Mockolate.Internals.FilteredVerificationResult<TVerify>
		          	{
		          		private readonly global::Mockolate.MockolateLogging.LogFilter _filter;

		          		/// <inheritdoc cref="LogVerificationResult{TVerify}" />
		          		public LogVerificationResult(TVerify verify, global::Mockolate.Internals.MockRegistry mockRegistry, global::Mockolate.MockolateLogging.LogFilter filter)
		          			: base(verify, mockRegistry)
		          		{
		          			_filter = filter;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.OrHigher()" />
		          		public LogVerificationResult<TVerify> OrHigher()
		          		{
		          			_filter.OrHigher();
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithMessage(string)" />
		          		public LogVerificationResult<TVerify> WithMessage(string message)
		          		{
		          			_filter.WithMessage(message);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithMessage(global::Mockolate.Parameters.IParameter{string})" />
		          		public LogVerificationResult<TVerify> WithMessage(global::Mockolate.Parameters.IParameter<string> message)
		          		{
		          			_filter.WithMessage(message);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithMessage(global::Mockolate.Parameters.LogTemplateMatch)" />
		          		public LogVerificationResult<TVerify> WithMessage(global::Mockolate.Parameters.LogTemplateMatch template)
		          		{
		          			_filter.WithMessage(template);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithException(global::Mockolate.Parameters.IParameter{global::System.Exception})" />
		          		public LogVerificationResult<TVerify> WithException(global::Mockolate.Parameters.IParameter<global::System.Exception?> exception)
		          		{
		          			_filter.WithException(exception);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithException{TException}()" />
		          		public LogVerificationResult<TVerify> WithException<TException>() where TException : global::System.Exception
		          		{
		          			_filter.WithException<TException>();
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithEventId(global::Microsoft.Extensions.Logging.EventId)" />
		          		public LogVerificationResult<TVerify> WithEventId(global::Microsoft.Extensions.Logging.EventId eventId)
		          		{
		          			_filter.WithEventId(eventId);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithEventId(global::Mockolate.Parameters.IParameter{global::Microsoft.Extensions.Logging.EventId})" />
		          		public LogVerificationResult<TVerify> WithEventId(global::Mockolate.Parameters.IParameter<global::Microsoft.Extensions.Logging.EventId> eventId)
		          		{
		          			_filter.WithEventId(eventId);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithCategory(string)" />
		          		public LogVerificationResult<TVerify> WithCategory(string categoryName)
		          		{
		          			_filter.WithCategory(categoryName);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithCategory{TCategoryName}()" />
		          		public LogVerificationResult<TVerify> WithCategory<TCategoryName>()
		          		{
		          			_filter.WithCategory<TCategoryName>();
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithScope(string)" />
		          		public LogVerificationResult<TVerify> WithScope(string message)
		          		{
		          			_filter.WithScope(message);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithScope(global::Mockolate.Parameters.IParameter{string})" />
		          		public LogVerificationResult<TVerify> WithScope(global::Mockolate.Parameters.IParameter<string> message)
		          		{
		          			_filter.WithScope(message);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithScope(global::Mockolate.Parameters.LogTemplateMatch)" />
		          		public LogVerificationResult<TVerify> WithScope(global::Mockolate.Parameters.LogTemplateMatch template)
		          		{
		          			_filter.WithScope(template);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithScopeProperty(string, object)" />
		          		public LogVerificationResult<TVerify> WithScopeProperty(string name, object? value)
		          		{
		          			_filter.WithScopeProperty(name, value);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.ILogSetup.WithScopeProperty{T}(string, global::Mockolate.Parameters.IParameter{T})" />
		          		public LogVerificationResult<TVerify> WithScopeProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          		{
		          			_filter.WithScopeProperty(name, value);
		          			return this;
		          		}

		          		/// <inheritdoc />
		          		protected override bool Matches(global::Mockolate.Interactions.IInteraction interaction)
		          			=> interaction is global::Mockolate.Interactions.ILogInvocation log && _filter.Matches(log);

		          		/// <inheritdoc />
		          		protected override string Describe()
		          			=> _filter.ToString();
		          	}

		          	/// <summary>
		          	///     A verification of the calls of <c>ILogger.BeginScope</c>, whatever the state type of the call is.
		          	/// </summary>
		          	/// <remarks>
		          	///     Narrow it down with the <c>With…</c> members and terminate it with a count assertion.
		          	/// </remarks>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class ScopeVerificationResult<TVerify> : global::Mockolate.Internals.FilteredVerificationResult<TVerify>
		          	{
		          		private readonly global::Mockolate.MockolateLogging.ScopeFilter _filter;

		          		/// <inheritdoc cref="ScopeVerificationResult{TVerify}" />
		          		public ScopeVerificationResult(TVerify verify, global::Mockolate.Internals.MockRegistry mockRegistry, global::Mockolate.MockolateLogging.ScopeFilter filter)
		          			: base(verify, mockRegistry)
		          		{
		          			_filter = filter;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithMessage(string)" />
		          		public ScopeVerificationResult<TVerify> WithMessage(string message)
		          		{
		          			_filter.WithMessage(message);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithMessage(global::Mockolate.Parameters.IParameter{string})" />
		          		public ScopeVerificationResult<TVerify> WithMessage(global::Mockolate.Parameters.IParameter<string> message)
		          		{
		          			_filter.WithMessage(message);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithMessage(global::Mockolate.Parameters.LogTemplateMatch)" />
		          		public ScopeVerificationResult<TVerify> WithMessage(global::Mockolate.Parameters.LogTemplateMatch template)
		          		{
		          			_filter.WithMessage(template);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithProperty(string, object)" />
		          		public ScopeVerificationResult<TVerify> WithProperty(string name, object? value)
		          		{
		          			_filter.WithProperty(name, value);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithProperty{T}(string, global::Mockolate.Parameters.IParameter{T})" />
		          		public ScopeVerificationResult<TVerify> WithProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          		{
		          			_filter.WithProperty(name, value);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithCategory(string)" />
		          		public ScopeVerificationResult<TVerify> WithCategory(string categoryName)
		          		{
		          			_filter.WithCategory(categoryName);
		          			return this;
		          		}

		          		/// <inheritdoc cref="global::Mockolate.Setup.IScopeSetup.WithCategory{TCategoryName}()" />
		          		public ScopeVerificationResult<TVerify> WithCategory<TCategoryName>()
		          		{
		          			_filter.WithCategory<TCategoryName>();
		          			return this;
		          		}

		          		/// <inheritdoc />
		          		protected override bool Matches(global::Mockolate.Interactions.IInteraction interaction)
		          			=> interaction is global::Mockolate.Interactions.IScopeInvocation scope && _filter.Matches(scope);

		          		/// <inheritdoc />
		          		protected override string Describe()
		          			=> _filter.ToString();
		          	}
		          }

		          namespace Mockolate
		          {
		          	/// <summary>
		          	///     Setups and verifications of <c>ILogger.Log</c>, whatever the state type of the call is.
		          	/// </summary>
		          	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal static class MockolateLogging
		          	{
		          		private const string LogName = "global::Microsoft.Extensions.Logging.ILogger.Log";
		          		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<global::Mockolate.Internals.MockRegistry, global::Mockolate.Internals.MockRegistry> s_factoryRegistries = new();
		          		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<global::Mockolate.Internals.MockRegistry, string> s_categories = new();
		          		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<global::Mockolate.Internals.MockRegistry, global::System.Threading.AsyncLocal<LogScope?>> s_scopes = new();

		          		/// <inheritdoc cref="MockolateLogging" />
		          		extension(global::Mockolate.It _)
		          		{
		          			/// <summary>
		          			///     Matches a call of <c>ILogger.Log</c> or <c>ILogger.BeginScope</c> with the message <paramref name="template" />, e.g. <c>"Order {OrderId} failed"</c>.
		          			/// </summary>
		          			/// <remarks>
		          			///     Pass it to <c>WithMessage(…)</c> or <c>WithScope(…)</c> of a logging setup or verification and check the properties with <c>.WithProperty(…)</c>.
		          			/// </remarks>
		          			/// <param name="template">The message template, compared exactly.</param>
		          			public static global::Mockolate.Parameters.LogTemplateMatch MatchesTemplate(string template)
		          				=> new(template);
		          		}


		          """);
		AppendLogEntryExtensions(sb, "(global::Mockolate.Setup.IMockSetup<global::Microsoft.Extensions.Logging.ILogger> setup)",
			"global::Mockolate.Setup.ILogSetup", "SetupLog(setup, ", "Sets up the calls of <c>ILogger.Log</c>",
			"global::Mockolate.Setup.IScopeSetup", "SetupScope(setup, ", "Sets up the calls of <c>ILogger.BeginScope</c>");
		AppendLogEntryExtensions(sb,
			"<TVerify>(TVerify verify) where TVerify : class, global::Mockolate.Verify.IMockVerify<global::Microsoft.Extensions.Logging.ILogger>",
			"global::Mockolate.Verify.LogVerificationResult<TVerify>",
			"VerifyLog(verify, ", "Verifies the calls of <c>ILogger.Log</c>",
			"global::Mockolate.Verify.ScopeVerificationResult<TVerify>", "VerifyScope(verify, ",
			"Verifies the calls of <c>ILogger.BeginScope</c>");
		sb.Append("""
		          		/// <summary>
		          		///     Dispatches a call of <c>ILogger.Log</c>: setups of the state type <typeparamref name="TState" /> and logging
		          		///     setups both apply, the latest matching one wins.
		          		/// </summary>
		          		/// <remarks>
		          		///     The <paramref name="callBase" /> calls the implementation of a mocked class, unless the setup or the behavior
		          		///     skips the base class.
		          		/// </remarks>
		          		/// <param name="registry">The registry of the mock.</param>
		          		/// <param name="memberId">The member id of <c>Log</c> in the mock.</param>
		          		/// <param name="logName">The name of <c>Log</c> in the mock without its type arguments, under which the typed setups and verifications of the mock address it.</param>
		          		/// <param name="category">The category of the logger, or <see langword="null" /> to use the one of a logger of a factory.</param>
		          		/// <param name="logLevel">The level of the call.</param>
		          		/// <param name="eventId">The event id of the call.</param>
		          		/// <param name="state">The state of the call.</param>
		          		/// <param name="exception">The exception of the call.</param>
		          		/// <param name="formatter">The formatter of the call.</param>
		          		/// <param name="callBase">Calls the base implementation, or <see langword="null" /> when there is none.</param>
		          		public static void DispatchLog<TState>(global::Mockolate.Internals.MockRegistry registry, int memberId, string logName, string? category, global::Microsoft.Extensions.Logging.LogLevel logLevel, global::Microsoft.Extensions.Logging.EventId eventId, TState state, global::System.Exception? exception, global::System.Func<TState, global::System.Exception?, string> formatter, global::System.Action? callBase = null)
		          		{
		          			string name = $"{logName}<{typeof(TState)}>";
		          			if (category is null && s_categories.TryGetValue(registry, out string? registeredCategory))
		          			{
		          				category = registeredCategory;
		          			}

		          			_ = s_factoryRegistries.TryGetValue(registry, out global::Mockolate.Internals.MockRegistry? factoryRegistry);
		          			global::Mockolate.Interactions.LogInvocation<TState> invocation = new(name, category, GetCurrentScope(factoryRegistry ?? registry), logLevel, eventId, state, exception, formatter);
		          			global::Mockolate.Setup.MethodSetup? setup = null;
		          			if (string.IsNullOrEmpty(registry.Scenario))
		          			{
		          				global::Mockolate.Setup.MethodSetup[]? snapshot = registry.GetMethodSetupSnapshot(memberId);
		          				if (snapshot is not null)
		          				{
		          					for (int i = snapshot.Length - 1; i >= 0; i--)
		          					{
		          						if (IsMatchingSetup(snapshot[i]))
		          						{
		          							setup = snapshot[i];
		          							break;
		          						}
		          					}
		          				}

		          				setup ??= FindSetup(registry.GetFallbackMethodSetups<global::Mockolate.Setup.MethodSetup>(memberId, name, LogName));
		          			}
		          			else
		          			{
		          				setup = FindSetup(registry.GetMethodSetups<global::Mockolate.Setup.MethodSetup>(name, LogName));
		          			}

		          			global::Mockolate.Setup.VoidMethodSetup<global::Microsoft.Extensions.Logging.LogLevel, global::Microsoft.Extensions.Logging.EventId, TState, global::System.Exception?, global::System.Func<TState, global::System.Exception?, string>>? methodSetup = setup as global::Mockolate.Setup.VoidMethodSetup<global::Microsoft.Extensions.Logging.LogLevel, global::Microsoft.Extensions.Logging.EventId, TState, global::System.Exception?, global::System.Func<TState, global::System.Exception?, string>>;
		          			LogSetup? logSetup = setup as LogSetup;
		          			registry.RegisterInteraction(invocation);
		          			factoryRegistry?.RegisterInteraction(invocation);

		          			bool hasWrappedResult = false;
		          			try
		          			{
		          				if (registry.Wraps is global::Microsoft.Extensions.Logging.ILogger wraps)
		          				{
		          					wraps.Log<TState>(logLevel, eventId, state, exception, formatter);
		          					hasWrappedResult = true;
		          				}

		          				if (callBase is not null && !hasWrappedResult &&
		          				    !(methodSetup?.SkipBaseClass(registry.Behavior) ?? logSetup?.SkipBaseClass(registry.Behavior) ?? registry.Behavior.SkipBaseClass))
		          				{
		          					callBase();
		          					hasWrappedResult = true;
		          				}
		          			}
		          			finally
		          			{
		          				methodSetup?.TriggerCallbacks(logLevel, eventId, state, exception, formatter);
		          				logSetup?.TriggerCallbacks(logLevel, eventId, invocation.Message, exception);
		          			}

		          			if (methodSetup is null && logSetup is null && !hasWrappedResult && registry.Behavior.ThrowWhenNotSetup)
		          			{
		          				throw new global::Mockolate.Exceptions.MockNotSetupException($"The method '{logName}<TState>(LogLevel, EventId, TState, Exception?, Func<TState, Exception?, string>)' was invoked without prior setup.");
		          			}

		          			// Typed setups of the state type and logging setups are searched together, so the latest matching one wins.
		          			bool IsMatchingSetup(global::Mockolate.Setup.MethodSetup candidate)
		          				=> candidate switch
		          				{
		          					global::Mockolate.Setup.VoidMethodSetup<global::Microsoft.Extensions.Logging.LogLevel, global::Microsoft.Extensions.Logging.EventId, TState, global::System.Exception?, global::System.Func<TState, global::System.Exception?, string>> typedSetup => typedSetup.Name == name && typedSetup.Matches(logLevel, eventId, state, exception, formatter),
		          					LogSetup messageSetup => messageSetup.MatchesLog(invocation),
		          					_ => false,
		          				};

		          			global::Mockolate.Setup.MethodSetup? FindSetup(global::System.Collections.Generic.IEnumerable<global::Mockolate.Setup.MethodSetup>? setups)
		          			{
		          				if (setups is not null)
		          				{
		          					foreach (global::Mockolate.Setup.MethodSetup candidate in setups)
		          					{
		          						if (IsMatchingSetup(candidate))
		          						{
		          							return candidate;
		          						}
		          					}
		          				}

		          				return null;
		          			}
		          		}

		          		/// <summary>
		          		///     Dispatches a call of <c>ILogger.BeginScope</c>: typed setups of the state type, setups for any type argument and
		          		///     scope setups all apply, the latest matching one wins.
		          		/// </summary>
		          		/// <remarks>
		          		///     Unless a setup returns a value, the returned scope is tracked until it is disposed, so that the log calls
		          		///     inside it can be matched by their scopes. It disposes the result of a wrapped logger or of the base
		          		///     implementation as well.
		          		/// </remarks>
		          		/// <param name="registry">The registry of the mock.</param>
		          		/// <param name="memberId">The member id of <c>BeginScope</c> in the mock.</param>
		          		/// <param name="scopeName">The name of <c>BeginScope</c> in the mock without its type arguments, under which the typed setups and verifications of the mock address it.</param>
		          		/// <param name="category">The category of the logger, or <see langword="null" /> to use the one of a logger of a factory.</param>
		          		/// <param name="state">The state of the scope.</param>
		          		/// <param name="callBase">Calls the base implementation, or <see langword="null" /> when there is none.</param>
		          		public static global::System.IDisposable? DispatchScope<TState>(global::Mockolate.Internals.MockRegistry registry, int memberId, string scopeName, string? category, TState state, global::System.Func<global::System.IDisposable?>? callBase = null)
		          		{
		          			string name = $"{scopeName}<{typeof(TState)}>";
		          			string anyTypeName = scopeName + "<>";
		          			if (category is null && s_categories.TryGetValue(registry, out string? registeredCategory))
		          			{
		          				category = registeredCategory;
		          			}

		          			global::Mockolate.Interactions.ScopeInvocation<TState> invocation = new(name, category, state);
		          			global::Mockolate.Setup.MethodSetup? setup = null;
		          			if (string.IsNullOrEmpty(registry.Scenario))
		          			{
		          				global::Mockolate.Setup.MethodSetup[]? snapshot = registry.GetMethodSetupSnapshot(memberId);
		          				if (snapshot is not null)
		          				{
		          					for (int i = snapshot.Length - 1; i >= 0; i--)
		          					{
		          						if (IsMatchingSetup(snapshot[i]))
		          						{
		          							setup = snapshot[i];
		          							break;
		          						}
		          					}
		          				}

		          				setup ??= FindSetup(registry.GetFallbackMethodSetups<global::Mockolate.Setup.MethodSetup>(memberId, name, anyTypeName));
		          			}
		          			else
		          			{
		          				setup = FindSetup(registry.GetMethodSetups<global::Mockolate.Setup.MethodSetup>(memberId, name, anyTypeName));
		          			}

		          			ScopeSetup? scopeSetup = setup as ScopeSetup;
		          			global::Mockolate.Setup.ReturnMethodSetup<global::System.IDisposable?, TState>? methodSetup = scopeSetup is null ? setup as global::Mockolate.Setup.ReturnMethodSetup<global::System.IDisposable?, TState> : null;
		          			global::Mockolate.Setup.VoidMethodSetup<object?>? anyTypeSetup = setup as global::Mockolate.Setup.VoidMethodSetup<object?>;
		          			_ = s_factoryRegistries.TryGetValue(registry, out global::Mockolate.Internals.MockRegistry? factoryRegistry);
		          			registry.RegisterInteraction(invocation);
		          			factoryRegistry?.RegisterInteraction(invocation);

		          			global::System.IDisposable? wrappedResult = null;
		          			global::System.IDisposable? returnValue = null;
		          			bool hasReturnValue = false;
		          			// The scope of a wrapped logger or of the base implementation is disposed when a setup replaces it or throws, so that it does not stay open.
		          			try
		          			{
		          				try
		          				{
		          					bool hasWrappedResult = false;
		          					if (registry.Wraps is global::Microsoft.Extensions.Logging.ILogger wraps)
		          					{
		          						wrappedResult = wraps.BeginScope<TState>(state);
		          						hasWrappedResult = true;
		          					}

		          					if (callBase is not null && !hasWrappedResult &&
		          					    !(methodSetup?.SkipBaseClass(registry.Behavior) ?? anyTypeSetup?.SkipBaseClass(registry.Behavior) ?? scopeSetup?.SkipBaseClass(registry.Behavior) ?? registry.Behavior.SkipBaseClass))
		          					{
		          						wrappedResult = callBase();
		          					}
		          				}
		          				finally
		          				{
		          					methodSetup?.TriggerCallbacks(state);
		          					anyTypeSetup?.TriggerCallbacks(state);
		          					scopeSetup?.TriggerCallbacks(invocation.Message);
		          				}

		          				if (methodSetup?.HasReturnCallbacks == true)
		          				{
		          					hasReturnValue = methodSetup.TryGetReturnValue(state, out returnValue);
		          				}
		          				else if (scopeSetup?.HasReturnCallbacks == true)
		          				{
		          					hasReturnValue = scopeSetup.TryGetReturnValue(invocation.Message, out returnValue);
		          				}
		          			}
		          			catch
		          			{
		          				wrappedResult?.Dispose();
		          				throw;
		          			}

		          			if (hasReturnValue)
		          			{
		          				wrappedResult?.Dispose();
		          				return returnValue;
		          			}

		          			global::System.Threading.AsyncLocal<LogScope?> current = s_scopes.GetValue(factoryRegistry ?? registry, static _ => new global::System.Threading.AsyncLocal<LogScope?>());
		          			LogScope scope = new(state, invocation.Message, invocation.Properties, current, wrappedResult);
		          			current.Value = scope;
		          			return scope;

		          			// Typed setups of the state type, setups for any type argument and scope setups are searched together, so the latest matching one wins.
		          			// A scope setup is checked first, as it is a typed setup of the state type string as well.
		          			bool IsMatchingSetup(global::Mockolate.Setup.MethodSetup candidate)
		          				=> candidate switch
		          				{
		          					ScopeSetup scopeCandidate => scopeCandidate.MatchesScope(invocation),
		          					global::Mockolate.Setup.ReturnMethodSetup<global::System.IDisposable?, TState> typedSetup => typedSetup.Name == name && typedSetup.Matches(state),
		          					global::Mockolate.Setup.VoidMethodSetup<object?> anyTypeCandidate => anyTypeCandidate.Name == anyTypeName && global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(anyTypeCandidate, 0, typeof(TState), global::Mockolate.Internals.ParameterTypeDependency.TypeParameter) && anyTypeCandidate.Matches(state),
		          					_ => false,
		          				};

		          			global::Mockolate.Setup.MethodSetup? FindSetup(global::System.Collections.Generic.IEnumerable<global::Mockolate.Setup.MethodSetup>? setups)
		          			{
		          				if (setups is not null)
		          				{
		          					foreach (global::Mockolate.Setup.MethodSetup candidate in setups)
		          					{
		          						if (IsMatchingSetup(candidate))
		          						{
		          							return candidate;
		          						}
		          					}
		          				}

		          				return null;
		          			}
		          		}

		          		/// <summary>
		          		///     Answers <c>ILogger.IsEnabled</c> without a setup: every level is enabled, so that logging code that checks
		          		///     <c>IsEnabled</c> first still reaches <c>Log</c>.
		          		/// </summary>
		          		/// <param name="registry">The registry of the mock.</param>
		          		/// <param name="logLevel">The level of the call.</param>
		          		public static bool IsEnabled(global::Mockolate.Internals.MockRegistry registry, global::Microsoft.Extensions.Logging.LogLevel logLevel)
		          			=> true;

		          		private static global::Mockolate.Internals.IMockAdapterAccess GetAccess(object mock)
		          			=> mock is global::Mockolate.Internals.IMockAdapterAccess access && (access.GetMemberId("Log") >= 0 || access.GetMemberId("CreateLogger") >= 0) ? access : throw new global::Mockolate.Exceptions.MockException($"The logging setups and verifications do not support '{mock}'.");

		          		private static global::Mockolate.Setup.ILogSetup SetupLog(object setup, global::Microsoft.Extensions.Logging.LogLevel? logLevel, string entry)
		          		{
		          			global::Mockolate.Internals.IMockAdapterAccess access = GetAccess(setup);
		          			LogSetup methodSetup = new(access.MockRegistry, new LogFilter(logLevel, entry));
		          			access.MockRegistry.SetupMethod(access.GetMemberId("Log"), access.Scenario, methodSetup);
		          			return methodSetup;
		          		}

		          		internal static global::Mockolate.Verify.LogVerificationResult<TVerify> VerifyLog<TVerify>(TVerify verify, global::Microsoft.Extensions.Logging.LogLevel? logLevel, string entry)
		          			where TVerify : class
		          			=> new(verify, GetAccess(verify).MockRegistry, new LogFilter(logLevel, entry));

		          		private static global::Mockolate.Setup.IScopeSetup SetupScope(object setup, string entry)
		          		{
		          			global::Mockolate.Internals.IMockAdapterAccess access = GetAccess(setup);
		          			int memberId = access.GetMemberId("BeginScope");
		          			if (memberId < 0)
		          			{
		          				throw CannotInterceptScopes(setup);
		          			}

		          			ScopeSetup methodSetup = new(access.MockRegistry, access.GetMemberName("BeginScope") + ">", new ScopeFilter(entry));
		          			access.MockRegistry.SetupMethod(memberId, access.Scenario, methodSetup);
		          			return methodSetup;
		          		}

		          		internal static global::Mockolate.Verify.ScopeVerificationResult<TVerify> VerifyScope<TVerify>(TVerify verify, string entry)
		          			where TVerify : class
		          		{
		          			global::Mockolate.Internals.IMockAdapterAccess access = GetAccess(verify);
		          			if (access.GetMemberId("BeginScope") < 0)
		          			{
		          				throw CannotInterceptScopes(verify);
		          			}

		          			return new(verify, access.MockRegistry, new ScopeFilter(entry));
		          		}

		          		internal static global::Mockolate.Verify.ScopeVerificationResult<TVerify> VerifyFactoryScope<TVerify>(TVerify verify, string entry)
		          			where TVerify : class
		          			=> new(verify, GetAccess(verify).MockRegistry, new ScopeFilter(entry));

		          		private static global::Mockolate.Exceptions.MockException CannotInterceptScopes(object mock)
		          			=> new($"The scope setups and verifications do not support '{mock}', because it cannot intercept 'BeginScope'.");

		          		private static LogScope? GetCurrentScope(global::Mockolate.Internals.MockRegistry owner)
		          			=> s_scopes.TryGetValue(owner, out global::System.Threading.AsyncLocal<LogScope?>? current) ? current.Value : null;

		          		/// <summary>
		          		///     Copies the properties of a structured <paramref name="state" />, so that they keep the values they had when
		          		///     the call was made, or returns <see langword="null" /> when the state is not structured.
		          		/// </summary>
		          		/// <remarks>
		          		///     Only the key/value pairs are copied: a value that is a mutable object is the same object afterwards. A state
		          		///     that is only an <c>IEnumerable</c> is enumerated once for the copy. When the enumeration throws, the state
		          		///     counts as not structured.
		          		/// </remarks>
		          		internal static global::System.Collections.Generic.KeyValuePair<string, object?>[]? CaptureProperties<TState>(TState state)
		          		{
		          			try
		          			{
		          				return CopyProperties(state);
		          			}
		          			catch (global::System.Exception)
		          			{
		          				return null;
		          			}
		          		}

		          		/// <summary>
		          		///     The message of a log call or scope whose state could not be formatted: <c>&lt;formatter threw FormatException: …&gt;</c>
		          		///     or <c>&lt;ToString() threw FormatException: …&gt;</c>.
		          		/// </summary>
		          		internal static string FormatFailure(string source, global::System.Exception exception)
		          		{
		          			string message;
		          			try
		          			{
		          				message = exception.Message;
		          			}
		          			catch (global::System.Exception)
		          			{
		          				return $"<{source} threw {exception.GetType().Name}>";
		          			}

		          			return $"<{source} threw {exception.GetType().Name}: {message}>";
		          		}

		          		private static global::System.Collections.Generic.KeyValuePair<string, object?>[]? CopyProperties<TState>(TState state)
		          		{
		          			if (state is global::System.Collections.Generic.IReadOnlyList<global::System.Collections.Generic.KeyValuePair<string, object?>> list)
		          			{
		          				int count = list.Count;
		          				if (count == 0)
		          				{
		          					return [];
		          				}

		          				global::System.Collections.Generic.KeyValuePair<string, object?>[] properties = new global::System.Collections.Generic.KeyValuePair<string, object?>[count];
		          				for (int i = 0; i < count; i++)
		          				{
		          					properties[i] = list[i];
		          				}

		          				return properties;
		          			}

		          			return state is global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>> enumerable ? [.. enumerable,] : null;
		          		}

		          """);
		if (hasLoggerFactory)
		{
			sb.Append("""
			          		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<global::Mockolate.Internals.MockRegistry, LoggerFactoryState> s_loggerFactories = new();

			          		/// <summary>
			          		///     Returns the logger mock of the factory with the <paramref name="factoryRegistry" /> for the <paramref name="categoryName" />.
			          		/// </summary>
			          		/// <remarks>
			          		///     The logger records its calls of <c>ILogger.Log</c> on the factory as well, so that the factory can verify them.
			          		/// </remarks>
			          		public static global::Microsoft.Extensions.Logging.ILogger CreateLogger(global::Mockolate.Internals.MockRegistry factoryRegistry, string categoryName)
			          		{
			          			LoggerFactoryState state = s_loggerFactories.GetValue(factoryRegistry, static _ => new LoggerFactoryState());
			          			lock (state.Loggers)
			          			{
			          				if (!state.Loggers.TryGetValue(categoryName, out global::Microsoft.Extensions.Logging.ILogger? logger))
			          				{
			          					logger = global::Microsoft.Extensions.Logging.ILogger.CreateMock(factoryRegistry.Behavior);
			          					global::Mockolate.Internals.MockRegistry loggerRegistry = ((global::Mockolate.IMock)logger).MockRegistry;
			          					s_factoryRegistries.Add(loggerRegistry, factoryRegistry);
			          					s_categories.Add(loggerRegistry, categoryName);
			          					factoryRegistry.ShareVerifiedInteractions(loggerRegistry);
			          					state.Loggers.Add(categoryName, logger);
			          				}

			          				return logger;
			          			}
			          		}

			          		/// <summary>
			          		///     Returns the logger mock of the factory with the <paramref name="factoryRegistry" /> for the category of <typeparamref name="TCategoryName" />.
			          		/// </summary>
			          		/// <remarks>
			          		///     The returned logger shares the registry of the logger that <see cref="CreateLogger" /> returns for the category.
			          		/// </remarks>
			          		public static global::Microsoft.Extensions.Logging.ILogger<TCategoryName> GetLogger<TCategoryName>(global::Mockolate.Internals.MockRegistry factoryRegistry)
			          		{
			          			global::Mockolate.Internals.MockRegistry registry = ((global::Mockolate.IMock)CreateLogger(factoryRegistry, CategoryName<TCategoryName>.Value)).MockRegistry;

			          """);
			foreach ((string categoryType, string name) in loggerMockNames.CategoryLoggers)
			{
				sb.Append("\t\t\tif (IsSameType<TCategoryName, ").Append(categoryType).Append(">())").AppendLine();
				sb.Append("\t\t\t{").AppendLine();
				sb.Append("\t\t\t\treturn (global::Microsoft.Extensions.Logging.ILogger<TCategoryName>)(object)new global::Mockolate.Mock.")
					.Append(name).Append("(registry);").AppendLine();
				sb.Append("\t\t\t}").AppendLine();
				sb.AppendLine();
			}

			sb.Append("""
			          			return new CategoryLogger<TCategoryName>(registry);
			          		}

			          		/// <summary>
			          		///     Clears the interactions of the factory with the <paramref name="factoryRegistry" /> and of all loggers it created.
			          		/// </summary>
			          		public static void ClearFactoryInteractions(global::Mockolate.Internals.MockRegistry factoryRegistry)
			          		{
			          			factoryRegistry.ClearAllInteractions();
			          			if (s_loggerFactories.TryGetValue(factoryRegistry, out LoggerFactoryState? state))
			          			{
			          				global::Microsoft.Extensions.Logging.ILogger[] loggers;
			          				lock (state.Loggers)
			          				{
			          					loggers = new global::Microsoft.Extensions.Logging.ILogger[state.Loggers.Count];
			          					state.Loggers.Values.CopyTo(loggers, 0);
			          				}

			          				foreach (global::Microsoft.Extensions.Logging.ILogger logger in loggers)
			          				{
			          					((global::Mockolate.IMock)logger).MockRegistry.ClearAllInteractions();
			          				}
			          			}
			          		}

			          		private static bool IsSameType<T1, T2>()
			          			=> typeof(T1) == typeof(T2);

			          		private sealed class CategoryLogger<TCategoryName> : global::Mockolate.Mock.
			          """).Append(loggerMockNames.LoggerName).Append("""
			          , global::Microsoft.Extensions.Logging.ILogger<TCategoryName>
			          		{
			          			public CategoryLogger(global::Mockolate.Internals.MockRegistry mockRegistry)
			          				: base(mockRegistry)
			          			{
			          			}
			          		}

			          		private sealed class LoggerFactoryState
			          		{
			          			public global::System.Collections.Generic.Dictionary<string, global::Microsoft.Extensions.Logging.ILogger> Loggers { get; } = new();
			          		}

			          """);
		}

		sb.Append("""
		          		/// <summary>
		          		///     The category name that <c>Logger&lt;TCategoryName&gt;</c> requests from its factory.
		          		/// </summary>
		          		internal static class CategoryName<TCategoryName>
		          		{
		          			/// <summary>
		          			///     The category name of <typeparamref name="TCategoryName" />.
		          			/// </summary>
		          			public static readonly string Value = GetValue();

		          			private static string GetValue()
		          			{
		          				CategoryNameCapture capture = new();
		          				_ = new global::Microsoft.Extensions.Logging.Logger<TCategoryName>(capture);
		          				return capture.CategoryName;
		          			}
		          		}

		          		private sealed class CategoryNameCapture : global::Microsoft.Extensions.Logging.ILoggerFactory
		          		{
		          			public string CategoryName { get; private set; } = "";

		          			public global::Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
		          			{
		          				CategoryName = categoryName;
		          				return global::Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
		          			}

		          			public void AddProvider(global::Microsoft.Extensions.Logging.ILoggerProvider provider)
		          			{
		          			}

		          			public void Dispose()
		          			{
		          			}
		          		}

		          		/// <summary>
		          		///     A scope of a logger mock, tracked from <c>BeginScope</c> until it is disposed.
		          		/// </summary>
		          		/// <remarks>
		          		///     Disposing it restores the enclosing scope, as <c>LoggerExternalScopeProvider</c> does, and then disposes the
		          		///     scope of a wrapped logger or of the base implementation.
		          		/// </remarks>
		          		internal sealed class LogScope : global::System.IDisposable
		          		{
		          			private readonly global::System.Threading.AsyncLocal<LogScope?> _current;
		          			private readonly global::System.IDisposable? _inner;
		          			private int _isDisposed;

		          			public LogScope(object? state, string message, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>>? properties, global::System.Threading.AsyncLocal<LogScope?> current, global::System.IDisposable? inner)
		          			{
		          				State = state;
		          				Message = message;
		          				Properties = properties;
		          				Parent = current.Value;
		          				_current = current;
		          				_inner = inner;
		          			}

		          			/// <summary>
		          			///     The state of the scope, as passed to <c>BeginScope</c>.
		          			/// </summary>
		          			/// <remarks>
		          			///     This is the state object itself, so it reflects changes made after <c>BeginScope</c>; the
		          			///     <see cref="Message" /> and the <see cref="Properties" /> keep the values from the start of the scope.
		          			/// </remarks>
		          			public object? State { get; }

		          			/// <summary>
		          			///     The enclosing scope, or <see langword="null" /> for an outermost scope.
		          			/// </summary>
		          			public LogScope? Parent { get; }

		          			/// <summary>
		          			///     The formatted state of the scope, as it was when the scope began.
		          			/// </summary>
		          			public string Message { get; }

		          			/// <summary>
		          			///     The properties of the structured state, as they were when the scope began, or <see langword="null" /> when
		          			///     the state is not structured. It is a snapshot that must not be modified.
		          			/// </summary>
		          			public global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object?>>? Properties { get; }

		          			/// <inheritdoc />
		          			public void Dispose()
		          			{
		          				if (global::System.Threading.Interlocked.Exchange(ref _isDisposed, 1) == 0)
		          				{
		          					_current.Value = Parent;
		          					_inner?.Dispose();
		          				}
		          			}

		          			/// <inheritdoc cref="object.ToString()" />
		          			public override string ToString()
		          				=> Message;
		          		}

		          		/// <summary>
		          		///     The conditions of a logging setup or verification, shared by both.
		          		/// </summary>
		          		internal abstract class EntryFilter<TEntry>
		          			where TEntry : global::Mockolate.Interactions.ILogEntry
		          		{
		          			private readonly global::System.Text.StringBuilder _description = new();
		          			private global::System.Func<TEntry, bool>[] _conditions = [];

		          			protected EntryFilter(string entry)
		          			{
		          				_description.Append(entry);
		          			}

		          			public void WithMessage(string message)
		          				=> Add(entry => string.Equals(entry.Message, message, global::System.StringComparison.Ordinal), $".WithMessage(\"{message}\")");

		          			public void WithMessage(global::Mockolate.Parameters.IParameter<string> message)
		          			{
		          				global::Mockolate.Parameters.IParameterMatch<string> match = global::Mockolate.CovariantParameterAdapter<string>.Wrap(message);
		          				Add(entry => match.Matches(entry.Message), $".WithMessage({message})");
		          			}

		          			public void WithMessage(global::Mockolate.Parameters.LogTemplateMatch template)
		          				=> Add(entry => template.Matches(entry.Properties), $".WithMessage({template})");

		          			public void WithCategory(string categoryName)
		          				=> Add(entry => string.Equals(entry.Category, categoryName, global::System.StringComparison.Ordinal), $".WithCategory(\"{categoryName}\")");

		          			public void WithCategory<TCategoryName>()
		          				=> Add(entry => string.Equals(entry.Category, CategoryName<TCategoryName>.Value, global::System.StringComparison.Ordinal), $".WithCategory<{typeof(TCategoryName).Name}>()");

		          			public virtual bool Matches(TEntry entry)
		          			{
		          				foreach (global::System.Func<TEntry, bool> condition in global::System.Threading.Volatile.Read(ref _conditions))
		          				{
		          					if (!condition(entry))
		          					{
		          						return false;
		          					}
		          				}

		          				return true;
		          			}

		          			public override string ToString()
		          			{
		          				lock (_description)
		          				{
		          					return _description.ToString();
		          				}
		          			}

		          			protected void Add(global::System.Func<TEntry, bool> condition, string description)
		          			{
		          				lock (_description)
		          				{
		          					global::System.Threading.Volatile.Write(ref _conditions, [.. _conditions, condition,]);
		          					_description.Append(description);
		          				}
		          			}

		          			protected void Append(string description)
		          			{
		          				lock (_description)
		          				{
		          					_description.Append(description);
		          				}
		          			}
		          		}

		          		/// <summary>
		          		///     The conditions of a scope setup or verification, shared by both.
		          		/// </summary>
		          		internal sealed class ScopeFilter : EntryFilter<global::Mockolate.Interactions.IScopeInvocation>
		          		{
		          			public ScopeFilter(string entry)
		          				: base(entry)
		          			{
		          			}

		          			public void WithProperty(string name, object? value)
		          				=> AddProperty(name, global::Mockolate.Parameters.LogTemplateMatch.Is(value), global::Mockolate.Parameters.LogTemplateMatch.Describe(value));

		          			public void WithProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          				=> AddProperty(name, global::Mockolate.Parameters.LogTemplateMatch.Is(value), value.ToString());

		          			private void AddProperty(string name, global::System.Func<object?, bool> matches, string? description)
		          				=> Add(scope => scope.Properties is { } properties &&
		          				                global::Mockolate.Parameters.LogTemplateMatch.TryGetValue(properties, name, out object? actual) && matches(actual),
		          					$".WithProperty(\"{name}\", {description})");
		          		}

		          		/// <summary>
		          		///     The conditions of a logging setup or verification of <c>ILogger.Log</c>, shared by both.
		          		/// </summary>
		          		internal sealed class LogFilter : EntryFilter<global::Mockolate.Interactions.ILogInvocation>
		          		{
		          			private readonly global::Microsoft.Extensions.Logging.LogLevel? _logLevel;
		          			private volatile bool _orHigher;

		          			public LogFilter(global::Microsoft.Extensions.Logging.LogLevel? logLevel, string entry)
		          				: base(entry)
		          			{
		          				_logLevel = logLevel;
		          			}

		          			public void OrHigher()
		          			{
		          				_orHigher = true;
		          				Append(".OrHigher()");
		          			}

		          			public void WithException(global::Mockolate.Parameters.IParameter<global::System.Exception?> exception)
		          			{
		          				global::Mockolate.Parameters.IParameterMatch<global::System.Exception?> match = global::Mockolate.CovariantParameterAdapter<global::System.Exception?>.Wrap(exception);
		          				Add(log => match.Matches(log.Exception), $".WithException({exception})");
		          			}

		          			public void WithException<TException>() where TException : global::System.Exception
		          				=> Add(log => log.Exception is TException, $".WithException<{typeof(TException).Name}>()");

		          			public void WithEventId(global::Microsoft.Extensions.Logging.EventId eventId)
		          				=> Add(log => log.EventId.Id == eventId.Id, $".WithEventId({eventId.Id})");

		          			public void WithEventId(global::Mockolate.Parameters.IParameter<global::Microsoft.Extensions.Logging.EventId> eventId)
		          			{
		          				global::Mockolate.Parameters.IParameterMatch<global::Microsoft.Extensions.Logging.EventId> match = global::Mockolate.CovariantParameterAdapter<global::Microsoft.Extensions.Logging.EventId>.Wrap(eventId);
		          				Add(log => match.Matches(log.EventId), $".WithEventId({eventId})");
		          			}

		          			public void WithScope(string message)
		          				=> Add(log => HasScope(log.Scope, scope => string.Equals(scope.Message, message, global::System.StringComparison.Ordinal)), $".WithScope(\"{message}\")");

		          			public void WithScope(global::Mockolate.Parameters.IParameter<string> message)
		          			{
		          				global::Mockolate.Parameters.IParameterMatch<string> match = global::Mockolate.CovariantParameterAdapter<string>.Wrap(message);
		          				Add(log => HasScope(log.Scope, scope => match.Matches(scope.Message)), $".WithScope({message})");
		          			}

		          			public void WithScope(global::Mockolate.Parameters.LogTemplateMatch template)
		          				=> Add(log => HasScope(log.Scope, scope => template.Matches(scope.Properties)), $".WithScope({template})");

		          			public void WithScopeProperty(string name, object? value)
		          				=> AddScopeProperty(name, global::Mockolate.Parameters.LogTemplateMatch.Is(value), global::Mockolate.Parameters.LogTemplateMatch.Describe(value));

		          			public void WithScopeProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          				=> AddScopeProperty(name, global::Mockolate.Parameters.LogTemplateMatch.Is(value), value.ToString());

		          			public override bool Matches(global::Mockolate.Interactions.ILogInvocation log)
		          				=> (_logLevel is not { } logLevel || (_orHigher ? log.LogLevel >= logLevel : log.LogLevel == logLevel)) && base.Matches(log);

		          			private void AddScopeProperty(string name, global::System.Func<object?, bool> matches, string? description)
		          				=> Add(log =>
		          				{
		          					for (LogScope? scope = log.Scope; scope is not null; scope = scope.Parent)
		          					{
		          						if (scope.Properties is { } properties && global::Mockolate.Parameters.LogTemplateMatch.TryGetValue(properties, name, out object? actual))
		          						{
		          							return matches(actual);
		          						}
		          					}

		          					return false;
		          				}, $".WithScopeProperty(\"{name}\", {description})");

		          			private static bool HasScope(LogScope? scope, global::System.Func<LogScope, bool> predicate)
		          			{
		          				for (; scope is not null; scope = scope.Parent)
		          				{
		          					if (predicate(scope))
		          					{
		          						return true;
		          					}
		          				}

		          				return false;
		          			}
		          		}

		          		private sealed class LogSetup : global::Mockolate.Setup.VoidMethodSetup<global::Microsoft.Extensions.Logging.LogLevel, global::Microsoft.Extensions.Logging.EventId, string, global::System.Exception?>.WithParameterCollection, global::Mockolate.Internals.IMethodSetupForAnyTypeArguments, global::Mockolate.Setup.ILogSetup
		          		{
		          			private readonly LogFilter _filter;

		          			public LogSetup(global::Mockolate.Internals.MockRegistry mockRegistry, LogFilter filter)
		          				: base(mockRegistry, LogName,
		          					global::Mockolate.CovariantParameterAdapter<global::Microsoft.Extensions.Logging.LogLevel>.Wrap(global::Mockolate.It.IsAny<global::Microsoft.Extensions.Logging.LogLevel>()),
		          					global::Mockolate.CovariantParameterAdapter<global::Microsoft.Extensions.Logging.EventId>.Wrap(global::Mockolate.It.IsAny<global::Microsoft.Extensions.Logging.EventId>()),
		          					global::Mockolate.CovariantParameterAdapter<string>.Wrap(global::Mockolate.It.IsAny<string>()),
		          					global::Mockolate.CovariantParameterAdapter<global::System.Exception?>.Wrap(global::Mockolate.It.IsAny<global::System.Exception?>()))
		          			{
		          				_filter = filter;
		          			}

		          			public bool MatchesLog(global::Mockolate.Interactions.ILogInvocation log)
		          				=> _filter.Matches(log);

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.OrHigher()
		          			{
		          				_filter.OrHigher();
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithMessage(string message)
		          			{
		          				_filter.WithMessage(message);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithMessage(global::Mockolate.Parameters.IParameter<string> message)
		          			{
		          				_filter.WithMessage(message);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithMessage(global::Mockolate.Parameters.LogTemplateMatch template)
		          			{
		          				_filter.WithMessage(template);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithException(global::Mockolate.Parameters.IParameter<global::System.Exception?> exception)
		          			{
		          				_filter.WithException(exception);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithException<TException>()
		          			{
		          				_filter.WithException<TException>();
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithEventId(global::Microsoft.Extensions.Logging.EventId eventId)
		          			{
		          				_filter.WithEventId(eventId);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithEventId(global::Mockolate.Parameters.IParameter<global::Microsoft.Extensions.Logging.EventId> eventId)
		          			{
		          				_filter.WithEventId(eventId);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithCategory(string categoryName)
		          			{
		          				_filter.WithCategory(categoryName);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithCategory<TCategoryName>()
		          			{
		          				_filter.WithCategory<TCategoryName>();
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithScope(string message)
		          			{
		          				_filter.WithScope(message);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithScope(global::Mockolate.Parameters.IParameter<string> message)
		          			{
		          				_filter.WithScope(message);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithScope(global::Mockolate.Parameters.LogTemplateMatch template)
		          			{
		          				_filter.WithScope(template);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithScopeProperty(string name, object? value)
		          			{
		          				_filter.WithScopeProperty(name, value);
		          				return this;
		          			}

		          			global::Mockolate.Setup.ILogSetup global::Mockolate.Setup.ILogSetup.WithScopeProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          			{
		          				_filter.WithScopeProperty(name, value);
		          				return this;
		          			}

		          			/// <inheritdoc cref="object.ToString()" />
		          			public override string ToString()
		          				=> _filter.ToString();

		          			protected override bool MatchesInteraction(global::Mockolate.Interactions.IMethodInteraction interaction)
		          				=> interaction is global::Mockolate.Interactions.ILogInvocation log && _filter.Matches(log);
		          		}

		          		private sealed class ScopeSetup : global::Mockolate.Setup.ReturnMethodSetup<global::System.IDisposable?, string>.WithParameterCollection, global::Mockolate.Internals.IMethodSetupForAnyTypeArguments, global::Mockolate.Setup.IScopeSetup
		          		{
		          			private readonly ScopeFilter _filter;

		          			public ScopeSetup(global::Mockolate.Internals.MockRegistry mockRegistry, string name, ScopeFilter filter)
		          				: base(mockRegistry, name, global::Mockolate.CovariantParameterAdapter<string>.Wrap(global::Mockolate.It.IsAny<string>()))
		          			{
		          				_filter = filter;
		          			}

		          			public bool MatchesScope(global::Mockolate.Interactions.IScopeInvocation scope)
		          				=> _filter.Matches(scope);

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithMessage(string message)
		          			{
		          				_filter.WithMessage(message);
		          				return this;
		          			}

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithMessage(global::Mockolate.Parameters.IParameter<string> message)
		          			{
		          				_filter.WithMessage(message);
		          				return this;
		          			}

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithMessage(global::Mockolate.Parameters.LogTemplateMatch template)
		          			{
		          				_filter.WithMessage(template);
		          				return this;
		          			}

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithProperty(string name, object? value)
		          			{
		          				_filter.WithProperty(name, value);
		          				return this;
		          			}

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithProperty<T>(string name, global::Mockolate.Parameters.IParameter<T> value)
		          			{
		          				_filter.WithProperty(name, value);
		          				return this;
		          			}

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithCategory(string categoryName)
		          			{
		          				_filter.WithCategory(categoryName);
		          				return this;
		          			}

		          			global::Mockolate.Setup.IScopeSetup global::Mockolate.Setup.IScopeSetup.WithCategory<TCategoryName>()
		          			{
		          				_filter.WithCategory<TCategoryName>();
		          				return this;
		          			}

		          			/// <inheritdoc cref="object.ToString()" />
		          			public override string ToString()
		          				=> _filter.ToString();

		          			protected override bool MatchesInteraction(global::Mockolate.Interactions.IMethodInteraction interaction)
		          				=> interaction is global::Mockolate.Interactions.IScopeInvocation scope && _filter.Matches(scope);
		          		}
		          	}

		          """);
		if (hasLoggerFactory)
		{
			// The verify extensions of loggers and logger factories differ only in the constraint of their receiver,
			// so they need separate classes.
			sb.Append("""

			          	/// <summary>
			          	///     Verifications of <c>ILogger.Log</c> on all loggers that a logger factory mock created.
			          	/// </summary>
			          	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
			          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
			          	[global::Microsoft.CodeAnalysis.Embedded]
			          	internal static class MockolateLoggerFactoryLogging
			          	{

			          """);
			AppendLogEntryExtensions(sb,
				"<TVerify>(TVerify verify) where TVerify : class, global::Mockolate.Verify.IMockVerify<global::Microsoft.Extensions.Logging.ILoggerFactory>",
				"global::Mockolate.Verify.LogVerificationResult<TVerify>",
				"global::Mockolate.MockolateLogging.VerifyLog(verify, ",
				"Verifies the calls of <c>ILogger.Log</c> on all loggers that the factory created",
				"global::Mockolate.Verify.ScopeVerificationResult<TVerify>", "global::Mockolate.MockolateLogging.VerifyFactoryScope(verify, ",
				"Verifies the calls of <c>ILogger.BeginScope</c> on all loggers that the factory created");
			sb.Append("\t}").AppendLine();
		}

		sb.Append("""
		          }

		          #nullable disable annotations

		          """);
		return sb.ToString();
	}

#pragma warning disable S107 // Methods should not have too many parameters
	private static void AppendLogEntryExtensions(StringBuilder sb, string receiver, string returnType, string call,
		string summary, string scopeReturnType, string scopeCall, string scopeSummary)
#pragma warning restore S107
	{
		sb.Append("\t\t/// <inheritdoc cref=\"MockolateLogging\" />").AppendLine();
		sb.Append("\t\textension").Append(receiver).AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.AppendXmlSummary($"{scopeSummary} of any state type.", "\t\t\t");
		sb.AppendXmlRemarks("Narrow it down with <c>WithMessage(…)</c>, <c>WithProperty(…)</c> and <c>WithCategory(…)</c>.", "\t\t\t");
		sb.Append("\t\t\tpublic ").Append(scopeReturnType).Append(" BeginScope()").AppendLine();
		sb.Append("\t\t\t\t=> ").Append(scopeCall).Append("\"BeginScope()\");").AppendLine();
		sb.AppendLine();
		AppendLogEntry(sb, returnType, "Log", "", $"{call}null, \"Log()\")", $"{summary} on any level.", hasLogLevel: false);
		AppendLogEntry(sb, returnType, "Log", "global::Microsoft.Extensions.Logging.LogLevel logLevel",
			$"{call}logLevel, \"Log(\" + logLevel + \")\")", $"{summary} on the <paramref name=\"logLevel\" />.", hasLogLevel: true);
		foreach (string level in LogLevelNames)
		{
			AppendLogEntry(sb, returnType, "Log" + level, "",
				$"{call}global::Microsoft.Extensions.Logging.LogLevel.{level}, \"Log{level}()\")",
				$"{summary} on the level <c>{level}</c>.", hasLogLevel: false);
		}

		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();
	}

	private static void AppendLogEntry(StringBuilder sb, string returnType, string name, string parameters, string body,
		string summary, bool hasLogLevel)
	{
		sb.AppendXmlSummary(summary, "\t\t\t");
		sb.AppendXmlRemarks("Narrow it down with <c>OrHigher()</c>, <c>WithMessage(…)</c>, <c>WithException(…)</c>, <c>WithEventId(…)</c>, <c>WithCategory(…)</c> and <c>WithScope…(…)</c>.", "\t\t\t");
		if (hasLogLevel)
		{
			sb.AppendXmlParam("logLevel", "The level of the calls.", "\t\t\t");
		}

		sb.Append("\t\t\tpublic ").Append(returnType).Append(' ').Append(name).Append('(').Append(parameters).Append(')')
			.AppendLine();
		sb.Append("\t\t\t\t=> ").Append(body).Append(';').AppendLine();
		sb.AppendLine();
	}
}

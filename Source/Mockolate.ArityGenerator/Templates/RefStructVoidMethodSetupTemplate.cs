namespace Mockolate.ArityGenerator.Templates;

internal static class RefStructVoidMethodSetupTemplate
{
	public static string Render()
		=> RefStruct.File(["System", "System.ComponentModel", "Mockolate.Interactions", "Mockolate.Parameters",],
			a => Interface(a) + "\n" + Class(a));

	private static string Interface(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Sets up a method returning <see langword="void" /> with {{a.CountWord}} parameters of which at least
			///     one is a ref struct. See <see cref="IRefStructVoidMethodSetup{T}" /> for design rationale.
			/// </summary>
			public interface IRefStructVoidMethodSetup<{{t}}> : IMethodSetup
				{{RefStruct.Constraints(a)}}
			{
				/// <inheritdoc cref="IRefStructVoidMethodSetup{T}.SkippingBaseClass(bool)" />
				IRefStructVoidMethodSetup<{{t}}> SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IRefStructVoidMethodSetup{T}.DoesNotThrow()" />
				IRefStructVoidMethodSetup<{{t}}> DoesNotThrow();

				/// <inheritdoc cref="IRefStructVoidMethodSetup{T}.Throws{TException}()" />
				IRefStructVoidMethodSetup<{{t}}> Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IRefStructVoidMethodSetup{T}.Throws(Exception)" />
				IRefStructVoidMethodSetup<{{t}}> Throws(Exception exception);

				/// <inheritdoc cref="IRefStructVoidMethodSetup{T}.Throws(Func{Exception})" />
				IRefStructVoidMethodSetup<{{t}}> Throws(Func<Exception> exceptionFactory);
			}

			""";
	}

	private static string Class(Arity a)
	{
		string t = a.Types;
		string setup = $"IRefStructVoidMethodSetup<{t}>";
		string values = a.Join(i => $"T{i} value{i}");
		return $$"""
			/// <summary>
			///     Concrete ref-struct-compatible setup for a <see langword="void" /> method with {{a.CountWord}}
			///     parameters of which at least one is a ref struct. See <see cref="RefStructVoidMethodSetup{T}" />.
			/// </summary>
			/// <remarks>
			///     This type is public only so that generated code can use it; it is not intended to be used directly.
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public sealed class RefStructVoidMethodSetup<{{t}}> : MethodSetup, {{setup}}
				{{RefStruct.Constraints(a)}}
			{
				{{RefStruct.Fields(a)}}
				private Func<Exception?>? _returnAction;
				private bool? _skipBaseClass;

				/// <inheritdoc cref="RefStructVoidMethodSetup{{{t}}}" />
				public RefStructVoidMethodSetup(string name,
					{{RefStruct.MatcherParameters(a)}})
					: base(name)
				{
					{{RefStruct.AssignMatchers(a)}}
				}

				/// <summary>
				///     Checks whether this setup's matchers accept the given values.
				/// </summary>
				public bool Matches({{values}})
					=> {{RefStruct.Matches(a, "value")}};

				{{RefStruct.GetMatchers(a)}}

				/// <summary>
				///     Invokes any matcher-level callbacks and applies the currently configured throw (if any).
				/// </summary>
				public void Invoke({{values}})
				{
					{{RefStruct.InvokeCallbacks(a, "value")}}
					if (_returnAction is null)
					{
						return;
					}

					Exception? exception = _returnAction();
					if (exception is not null)
					{
						throw exception;
					}
				}

				/// <summary>
				///     The flag indicating if the base class implementation should be skipped.
				/// </summary>
				public bool SkipBaseClass(MockBehavior behavior)
					=> _skipBaseClass ?? behavior.SkipBaseClass;

				/// <inheritdoc cref="IRefStructVoidMethodSetup{{{t}}}.SkippingBaseClass(bool)" />
				{{setup}} {{setup}}.SkippingBaseClass(bool skipBaseClass)
				{
					_skipBaseClass = skipBaseClass;
					return this;
				}

				/// <inheritdoc cref="IRefStructVoidMethodSetup{{{t}}}.DoesNotThrow()" />
				{{setup}} {{setup}}.DoesNotThrow()
				{
					_returnAction = static () => null;
					return this;
				}

				/// <inheritdoc cref="IRefStructVoidMethodSetup{{{t}}}.Throws{TException}()" />
				{{setup}} {{setup}}.Throws<TException>()
				{
					_returnAction = static () => new TException();
					return this;
				}

				/// <inheritdoc cref="IRefStructVoidMethodSetup{{{t}}}.Throws(Exception)" />
				{{setup}} {{setup}}.Throws(Exception exception)
				{
					_returnAction = () => exception;
					return this;
				}

				/// <inheritdoc cref="IRefStructVoidMethodSetup{{{t}}}.Throws(Func{Exception})" />
				{{setup}} {{setup}}.Throws(Func<Exception> exceptionFactory)
				{
					_returnAction = exceptionFactory;
					return this;
				}

				/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
				protected override bool MatchesInteraction(IMethodInteraction interaction)
					=> interaction is RefStructMethodInvocation invocation && string.Equals(invocation.Name, Name, StringComparison.Ordinal);

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"void {Name}({{RefStruct.Describe(a)}})";
			}

			""";
	}
}

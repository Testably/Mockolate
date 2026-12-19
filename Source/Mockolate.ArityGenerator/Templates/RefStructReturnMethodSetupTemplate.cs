namespace Mockolate.ArityGenerator.Templates;

internal static class RefStructReturnMethodSetupTemplate
{
	public static string Render()
		=> RefStruct.File(["System", "System.ComponentModel", "Mockolate.Interactions", "Mockolate.Parameters",],
			a => Interface(a) + "\n" + Class(a));

	private static string Interface(Arity a)
	{
		string setup = $"IRefStructReturnMethodSetup<TReturn, {a.Types}>";
		return $$"""
			/// <summary>
			///     Sets up a method returning <typeparamref name="TReturn" /> with {{a.CountWord}} parameters of which
			///     at least one is a ref struct. See <see cref="IRefStructReturnMethodSetup{TReturn, T}" />.
			/// </summary>
			public interface {{setup}} : IMethodSetup
				{{RefStruct.Constraints(a)}}
			{
				/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.SkippingBaseClass(bool)" />
				{{setup}} SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Returns(TReturn)" />
				{{setup}} Returns(TReturn returnValue);

				/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Returns(Func{TReturn})" />
				{{setup}} Returns(Func<TReturn> returnFactory);

				/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Throws{TException}()" />
				{{setup}} Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Throws(Exception)" />
				{{setup}} Throws(Exception exception);

				/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Throws(Func{Exception})" />
				{{setup}} Throws(Func<Exception> exceptionFactory);
			}

			""";
	}

	private static string Class(Arity a)
	{
		string t = a.Types;
		string values = a.Join(i => $"T{i} value{i}");
		return $$"""
			/// <summary>
			///     Concrete ref-struct-compatible return setup for arity {{a.Count}}.
			///     See <see cref="RefStructReturnMethodSetup{TReturn, T}" />.
			/// </summary>
			/// <remarks>
			///     This type is public only so that generated code can use it; it is not intended to be used directly.
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public sealed class RefStructReturnMethodSetup<TReturn, {{t}}> : MethodSetup, IRefStructReturnMethodSetup<TReturn, {{t}}>
				{{RefStruct.Constraints(a)}}
			{
				{{RefStruct.Fields(a)}}
				private Func<TReturn>? _returnFactory;
				private Func<Exception?>? _throwAction;
				private bool? _skipBaseClass;

				/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, {{t}}}" />
				public RefStructReturnMethodSetup(string name,
					{{RefStruct.MatcherParameters(a)}})
					: base(name)
				{
					{{RefStruct.AssignMatchers(a)}}
				}

				/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.Matches(T)" />
				public bool Matches({{values}})
					=> {{RefStruct.Matches(a, "value")}};

				{{RefStruct.GetMatchers(a)}}

				/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.Invoke(T, Func{TReturn})" />
				public TReturn Invoke({{values}}, Func<TReturn>? defaultFactory = null)
				{
					{{RefStruct.InvokeCallbacks(a, "value")}}
					if (_throwAction is not null)
					{
						Exception? exception = _throwAction();
						if (exception is not null)
						{
							throw exception;
						}
					}

					if (_returnFactory is not null)
					{
						return _returnFactory();
					}

					return defaultFactory is not null ? defaultFactory() : default!;
				}

				/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.HasReturnValue" />
				public bool HasReturnValue => _returnFactory is not null;

				/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.SkipBaseClass(MockBehavior)" />
				public bool SkipBaseClass(MockBehavior behavior)
					=> _skipBaseClass ?? behavior.SkipBaseClass;

			{{RefStruct.ReturnsAndThrows($"IRefStructReturnMethodSetup<TReturn, {t}>", "TReturn")}}

				/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
				protected override bool MatchesInteraction(IMethodInteraction interaction)
					=> interaction is RefStructMethodInvocation invocation && string.Equals(invocation.Name, Name, StringComparison.Ordinal);

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{typeof(TReturn).Name} {Name}({{RefStruct.Describe(a)}})";
			}

			""";
	}
}

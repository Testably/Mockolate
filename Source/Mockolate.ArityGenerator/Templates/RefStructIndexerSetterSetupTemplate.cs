namespace Mockolate.ArityGenerator.Templates;

internal static class RefStructIndexerSetterSetupTemplate
{
	public static string Render()
		=> RefStruct.File(["System", "System.ComponentModel", "Mockolate.Interactions", "Mockolate.Parameters",],
			a => Interface(a) + "\n" + Class(a));

	private static string Interface(Arity a)
	{
		string setup = $"IRefStructIndexerSetterSetup<TValue, {a.Types}>";
		return $$"""
			/// <summary>
			///     Setter setup for a ref-struct-keyed indexer with {{a.CountWord}} keys.
			///     See <see cref="IRefStructIndexerSetterSetup{TValue, T}" />.
			/// </summary>
			public interface {{setup}} : IMethodSetup
				{{RefStruct.Constraints(a)}}
			{
				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.SkippingBaseClass(bool)" />
				{{setup}} SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.OnSet(Action{TValue})" />
				{{setup}} OnSet(Action<TValue> callback);

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.Throws{TException}()" />
				{{setup}} Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.Throws(Exception)" />
				{{setup}} Throws(Exception exception);

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.Throws(Func{Exception})" />
				{{setup}} Throws(Func<Exception> exceptionFactory);
			}

			""";
	}

	private static string Class(Arity a)
	{
		string t = a.Types;
		string setup = $"IRefStructIndexerSetterSetup<TValue, {t}>";
		return $$"""
			/// <summary>
			///     Concrete setter setup for a ref-struct-keyed indexer with {{a.CountWord}} keys.
			///     See <see cref="RefStructIndexerSetterSetup{TValue, T}" />.
			/// </summary>
			/// <remarks>
			///     Projection-based write-then-read correlation is supported at arity 2+ when every
			///     ref-struct slot carries an <see cref="IRefStructProjectionMatch{T}" /> matcher and every
			///     non-ref-struct slot supplies a boxed raw key on
			///     <see cref="Invoke({{t}}, TValue, {{a.Join(_ => "object?")}})" />. The combined
			///     <see cref="RefStructIndexerSetup{TValue, {{t}}}" /> facade wires
			///     <see cref="BoundGetter" /> to forward setter writes into the companion getter's storage.
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public sealed class RefStructIndexerSetterSetup<TValue, {{t}}> : MethodSetup,
				{{setup}}
				{{RefStruct.Constraints(a)}}
			{
				{{RefStruct.Fields(a)}}
				private Action<TValue>? _onSet;
				private Func<Exception?>? _throwAction;
				private bool? _skipBaseClass;

				/// <inheritdoc cref="RefStructIndexerSetterSetup{TValue, {{t}}}" />
				public RefStructIndexerSetterSetup(string name,
					{{RefStruct.MatcherParameters(a)}})
					: base(name)
				{
					{{RefStruct.AssignMatchers(a)}}
				}

				/// <inheritdoc cref="RefStructIndexerSetterSetup{TValue, T}.BoundGetter" />
				internal RefStructIndexerGetterSetup<TValue, {{t}}>? BoundGetter { get; set; }

				/// <summary>
				///     Checks whether this setup's key matchers accept the given values.
				/// </summary>
				public bool Matches({{a.Join(i => $"T{i} value{i}")}})
					=> {{RefStruct.Matches(a, "value")}};

				/// <summary>
				///     Invokes matcher callbacks, runs the <c>OnSet</c> callback, applies any throw, and —
				///     if a getter is bound — forwards the write to the getter's storage using the
				///     per-slot projections plus the caller-supplied {{a.Join(i => $"<paramref name=\"rawKey{i}\" />", "/")}}
				///     for non-ref-struct slots.
				/// </summary>
				public void Invoke({{a.Join(i => $"T{i} k{i}")}}, TValue value,
					{{a.Join(i => $"object? rawKey{i} = null")}})
				{
					{{RefStruct.InvokeCallbacks(a, "k")}}
					_onSet?.Invoke(value);

					if (_throwAction is not null)
					{
						Exception? exception = _throwAction();
						if (exception is not null)
						{
							throw exception;
						}
					}

					BoundGetter?.StoreValue({{a.Join(i => $"k{i}")}}, value, {{a.Join(i => $"rawKey{i}")}});
				}

				/// <inheritdoc cref="RefStructIndexerSetterSetup{TValue, T}.SkipBaseClass(MockBehavior)" />
				public bool SkipBaseClass(MockBehavior behavior)
					=> _skipBaseClass ?? behavior.SkipBaseClass;

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, {{t}}}.SkippingBaseClass(bool)" />
				{{setup}} {{setup}}.SkippingBaseClass(bool skipBaseClass)
				{
					_skipBaseClass = skipBaseClass;
					return this;
				}

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, {{t}}}.OnSet(Action{TValue})" />
				{{setup}} {{setup}}.OnSet(Action<TValue> callback)
				{
					_onSet = callback;
					return this;
				}

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, {{t}}}.Throws{TException}()" />
				{{setup}} {{setup}}.Throws<TException>()
				{
					_throwAction = static () => new TException();
					return this;
				}

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, {{t}}}.Throws(Exception)" />
				{{setup}} {{setup}}.Throws(Exception exception)
				{
					_throwAction = () => exception;
					return this;
				}

				/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, {{t}}}.Throws(Func{Exception})" />
				{{setup}} {{setup}}.Throws(Func<Exception> exceptionFactory)
				{
					_throwAction = exceptionFactory;
					return this;
				}

				/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
				protected override bool MatchesInteraction(IMethodInteraction interaction)
					=> interaction is RefStructMethodInvocation invocation && string.Equals(invocation.Name, Name, StringComparison.Ordinal);

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{Name}({{RefStruct.Describe(a)}}) = {typeof(TValue).Name}";
			}

			""";
	}
}

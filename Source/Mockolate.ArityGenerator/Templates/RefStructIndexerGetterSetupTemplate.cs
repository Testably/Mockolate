namespace Mockolate.ArityGenerator.Templates;

internal static class RefStructIndexerGetterSetupTemplate
{
	public static string Render()
		=> RefStruct.File(["System", "System.ComponentModel", "Mockolate.Interactions", "Mockolate.Internals", "Mockolate.Parameters",],
			a => Interface(a) + "\n" + Class(a));

	private static string Interface(Arity a)
	{
		string setup = $"IRefStructIndexerGetterSetup<TValue, {a.Types}>";
		return $$"""
			/// <summary>
			///     Ref-struct-safe indexer getter setup for arity {{a.Count}}. See <see cref="IRefStructIndexerGetterSetup{TValue, T}" />.
			/// </summary>
			public interface {{setup}} : IMethodSetup
				{{RefStruct.Constraints(a)}}
			{
				/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.SkippingBaseClass(bool)" />
				{{setup}} SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Returns(TValue)" />
				{{setup}} Returns(TValue returnValue);

				/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Returns(Func{TValue})" />
				{{setup}} Returns(Func<TValue> returnFactory);

				/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws{TException}()" />
				{{setup}} Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws(Exception)" />
				{{setup}} Throws(Exception exception);

				/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws(Func{Exception})" />
				{{setup}} Throws(Func<Exception> exceptionFactory);
			}

			""";
	}

	private static string Class(Arity a)
	{
		string t = a.Types;
		string values = a.Join(i => $"T{i} value{i}");
		string valueArguments = a.Join(i => $"value{i}");
		string rawKeyRefs = a.Join(i => $"<paramref name=\"rawKey{i}\" />", "/");
		string resolveKeys = a.Join(i => $"!RefStructStorageHelper.TryResolveKey(_projection{i}, value{i}, rawKey{i}, out object key{i})", " ||\n\t\t    ");
		return $$"""
			/// <summary>
			///     Ref-struct-compatible indexer getter setup for arity {{a.Count}}. See <see cref="RefStructIndexerGetterSetup{TValue, T}" />.
			/// </summary>
			/// <remarks>
			///     <para>
			///         Projection-based write-then-read storage is supported at arity 2+ when every
			///         ref-struct slot carries a projection matcher
			///         (<see cref="It.IsRefStructBy{T, TProjected}(RefStructProjection{T, TProjected})" />).
			///         Non-ref-struct slots use their raw value (boxed by the caller and passed as
			///         <c>rawKey_i</c>) as the dispatch key. If any ref-struct slot lacks a projection,
			///         storage is not activated — setter writes will not feed back into getter reads.
			///     </para>
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public sealed class RefStructIndexerGetterSetup<TValue, {{t}}> : MethodSetup, IRefStructIndexerGetterSetup<TValue, {{t}}>
				{{RefStruct.Constraints(a)}}
			{
				{{RefStruct.Fields(a)}}
				{{a.Lines(i => $"private readonly IRefStructProjectionMatch<T{i}>? _projection{i};", "\t")}}
				private readonly IndexerValueStorage<TValue>? _storage;
				private Func<TValue>? _returnFactory;
				private Func<Exception?>? _throwAction;
				private bool? _skipBaseClass;

				/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, {{t}}}" />
				public RefStructIndexerGetterSetup(string name,
					{{RefStruct.MatcherParameters(a)}})
					: base(name)
				{
					{{RefStruct.AssignMatchers(a)}}
					{{a.Lines(i => $"_projection{i} = matcher{i} as IRefStructProjectionMatch<T{i}>;", "\t\t")}}

					if ({{a.Join(i => $"RefStructStorageHelper.IsSlotStorageReady(_projection{i})", " &&\n\t\t    ")}})
					{
						_storage = new IndexerValueStorage<TValue>();
					}
				}

				/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}.Matches(T)" />
				public bool Matches({{values}})
					=> {{RefStruct.Matches(a, "value")}};

				/// <summary>
				///     Attempts to read a previously-stored value for the keys derived from the ref-struct
				///     projections and the caller-supplied {{rawKeyRefs}}.
				///     Returns <see langword="false" /> if storage is inactive or the key path has not been
				///     written.
				/// </summary>
				internal bool TryGetStoredValue({{values}}, {{a.Join(i => $"object? rawKey{i}")}}, out TValue value)
				{
					if (_storage is null ||
					    {{resolveKeys}})
					{
						value = default!;
						return false;
					}

					IndexerValueStorage<TValue>? node = _storage.{{a.Join(i => $"GetChild(key{i})", "?.")}};
					if (node is not null && node.HasValue)
					{
						value = node.Value;
						return true;
					}

					value = default!;
					return false;
				}

				/// <summary>
				///     Stores <paramref name="value" /> under the key path derived from the ref-struct
				///     projections and the caller-supplied {{rawKeyRefs}}.
				///     No-op when storage is inactive or when the configured matchers reject the keys.
				/// </summary>
				internal void StoreValue({{values}}, TValue value, {{a.Join(i => $"object? rawKey{i}")}})
				{
					if (_storage is null || !Matches({{valueArguments}}) ||
					    {{resolveKeys}})
					{
						return;
					}

					IndexerValueStorage<TValue> leaf = _storage.{{a.Join(i => $"GetOrAddChild(key{i})", ".")}};
					leaf.Value = value;
					leaf.HasValue = true;
				}

				/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}.Invoke(T, Func{TValue})" />
				public TValue Invoke({{values}},
					{{a.Join(i => $"object? rawKey{i} = null")}},
					Func<TValue>? defaultFactory = null)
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

					if (_storage is not null &&
					    TryGetStoredValue({{valueArguments}}, {{a.Join(i => $"rawKey{i}")}}, out TValue stored))
					{
						return stored;
					}

					if (_returnFactory is not null)
					{
						return _returnFactory();
					}

					return defaultFactory is not null ? defaultFactory() : default!;
				}

				/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}.HasReturnValue" />
				public bool HasReturnValue => _returnFactory is not null || _storage is not null;

				/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}.SkipBaseClass(MockBehavior)" />
				public bool SkipBaseClass(MockBehavior behavior)
					=> _skipBaseClass ?? behavior.SkipBaseClass;

			{{RefStruct.ReturnsAndThrows($"IRefStructIndexerGetterSetup<TValue, {t}>", "TValue")}}

				/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
				protected override bool MatchesInteraction(IMethodInteraction interaction)
					=> interaction is RefStructMethodInvocation invocation && string.Equals(invocation.Name, Name, StringComparison.Ordinal);

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{typeof(TValue).Name} this[{{RefStruct.Describe(a)}}]";
			}

			""";
	}
}

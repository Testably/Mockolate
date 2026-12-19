#if NET9_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Mockolate.Interactions;
using Mockolate.Parameters;

namespace Mockolate.Setup;

/// <summary>
///     Concrete ref-struct-compatible indexer getter setup for a single ref struct key
///     of type <typeparamref name="T" />.
/// </summary>
/// <remarks>
///     <para>
///         Semantically equivalent to a method <c>TValue get_Item(T key)</c>. Uses
///         <see cref="RefStructMethodInvocation" /> with the CLR getter name convention
///         (<c>get_Item</c>) for interaction matching rather than introducing a separate indexer
///         interaction type. See <see cref="RefStructReturnMethodSetup{TReturn, T}" /> for the
///         underlying design rationale on why the full callback/builder chain is omitted.
///     </para>
///     <para>
///         When the configured key matcher is a projection matcher
///         (<see cref="IRefStructProjectionMatch{T}" />, produced by
///         <see cref="It.IsRefStructBy{T, TProjected}(RefStructProjection{T, TProjected})" />
///         and its predicated overload), the setup activates an internal storage dictionary
///         keyed by the boxed projection. The companion
///         <see cref="RefStructIndexerSetterSetup{TValue, T}" /> writes into this storage and
///         <see cref="Invoke(T, Func{TValue})" /> reads from it, providing write-then-read
///         correlation under the projected key.
///     </para>
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public sealed class RefStructIndexerGetterSetup<TValue, T> : MethodSetup, IRefStructIndexerGetterSetup<TValue, T>
	where T : allows ref struct
{
	private readonly IParameterMatch<T>? _matcher;
	private readonly IRefStructProjectionMatch<T>? _projectionMatcher;
	private readonly Dictionary<object, TValue>? _storage;
	private Func<TValue>? _returnFactory;
	private Func<Exception?>? _throwAction;
	private bool? _skipBaseClass;

	/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}" />
	/// <param name="name">
	///     The fully qualified indexer getter name. Use <c>"get_Item"</c> to match the CLR
	///     convention unless the interface declares a custom IndexerName.
	/// </param>
	/// <param name="matcher">
	///     The key matcher. <see langword="null" /> matches any key. If the matcher additionally
	///     implements <see cref="IRefStructProjectionMatch{T}" />, a projection-keyed storage
	///     dictionary is activated for setter→getter correlation.
	/// </param>
	public RefStructIndexerGetterSetup(string name, IParameterMatch<T>? matcher = null)
		: base(name)
	{
		_matcher = matcher;
		if (matcher is IRefStructProjectionMatch<T> projectionMatcher)
		{
			_projectionMatcher = projectionMatcher;
			_storage = [];
		}
	}

	/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.Matches(T)" />
	public bool Matches(T value)
		=> _matcher is null || _matcher.Matches(value);

	/// <summary>
	///     Attempts to read a previously-stored value for the projected form of
	///     <paramref name="key" />. Returns <see langword="false" /> if storage is inactive
	///     (no projection matcher was supplied) or no value has been stored for the projected
	///     key.
	/// </summary>
	internal bool TryGetStoredValue(T key, out TValue value)
	{
		if (_storage is null || _projectionMatcher is null)
		{
			value = default!;
			return false;
		}

		object projectedKey = _projectionMatcher.Project(key);
		return _storage.TryGetValue(projectedKey, out value!);
	}

	/// <summary>
	///     Stores <paramref name="value" /> under the projected form of <paramref name="key" />.
	///     No-op when storage is inactive, or when the configured matcher rejects the key.
	/// </summary>
	internal void StoreValue(T key, TValue value)
	{
		if (_storage is null || _projectionMatcher is null)
		{
			return;
		}

		if (_matcher is not null && !_matcher.Matches(key))
		{
			return;
		}

		object projectedKey = _projectionMatcher.Project(key);
		_storage[projectedKey] = value;
	}

	/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.Invoke(T, Func{TReturn})" />
	public TValue Invoke(T value, Func<TValue>? defaultFactory = null)
	{
		_matcher?.InvokeCallbacks(value);
		if (_throwAction is not null)
		{
			Exception? exception = _throwAction();
			if (exception is not null)
			{
				throw exception;
			}
		}

		if (_storage is not null && _projectionMatcher is not null)
		{
			object projectedKey = _projectionMatcher.Project(value);
			if (_storage.TryGetValue(projectedKey, out TValue? stored))
			{
				return stored;
			}
		}

		if (_returnFactory is not null)
		{
			return _returnFactory();
		}

		return defaultFactory is not null ? defaultFactory() : default!;
	}

	/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.HasReturnValue" />
	/// <remarks>
	///     Also reports <see langword="true" /> when the setup has a projection matcher and
	///     therefore owns a storage dictionary — so that <see cref="Invoke(T, Func{TValue})" />
	///     is invoked on the return path and can serve stored values (or fall through to the
	///     default factory if the bucket is empty).
	/// </remarks>
	public bool HasReturnValue => _returnFactory is not null || _storage is not null;

	/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}.SkipBaseClass(MockBehavior)" />
	public bool SkipBaseClass(MockBehavior behavior)
		=> _skipBaseClass ?? behavior.SkipBaseClass;

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.SkippingBaseClass(bool)" />
	IRefStructIndexerGetterSetup<TValue, T> IRefStructIndexerGetterSetup<TValue, T>.SkippingBaseClass(bool skipBaseClass)
	{
		_skipBaseClass = skipBaseClass;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Returns(TValue)" />
	IRefStructIndexerGetterSetup<TValue, T> IRefStructIndexerGetterSetup<TValue, T>.Returns(TValue returnValue)
	{
		_returnFactory = () => returnValue;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Returns(Func{TValue})" />
	IRefStructIndexerGetterSetup<TValue, T> IRefStructIndexerGetterSetup<TValue, T>.Returns(Func<TValue> returnFactory)
	{
		_returnFactory = returnFactory;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws{TException}()" />
	IRefStructIndexerGetterSetup<TValue, T> IRefStructIndexerGetterSetup<TValue, T>.Throws<TException>()
	{
		_throwAction = static () => new TException();
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws(Exception)" />
	IRefStructIndexerGetterSetup<TValue, T> IRefStructIndexerGetterSetup<TValue, T>.Throws(Exception exception)
	{
		_throwAction = () => exception;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws(Func{Exception})" />
	IRefStructIndexerGetterSetup<TValue, T> IRefStructIndexerGetterSetup<TValue, T>.Throws(Func<Exception> exceptionFactory)
	{
		_throwAction = exceptionFactory;
		return this;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> interaction is RefStructMethodInvocation invocation && string.Equals(invocation.Name, Name, StringComparison.Ordinal);

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> _matcher is null
			? $"{typeof(TValue).Name} this[<{typeof(T).Name} ref struct>]"
			: $"{typeof(TValue).Name} this[{_matcher}]";
}
#endif

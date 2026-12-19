#if NET9_0_OR_GREATER
using System;
using System.ComponentModel;
using Mockolate.Interactions;
using Mockolate.Parameters;

namespace Mockolate.Setup;

/// <summary>
///     Concrete setter setup for a ref-struct-keyed indexer with a single key of type
///     <typeparamref name="T" /> and value type <typeparamref name="TValue" />.
/// </summary>
/// <remarks>
///     <para>
///         Uses <see cref="RefStructMethodInvocation" /> with the CLR setter name convention
///         (<c>set_Item</c>) for interaction matching. <typeparamref name="TValue" /> is not
///         anti-constrained with <c>allows ref struct</c>: the setup stores an
///         <see cref="Action{TValue}" /> for the <c>OnSet</c> callback and a
///         <see cref="Func{Exception}" /> for the throw slot, both of which are illegal for a
///         ref-struct <typeparamref name="TValue" />. Indexers whose value type is itself a ref
///         struct are out of the scope of this setup.
///     </para>
///     <para>
///         When combined with a getter via <see cref="RefStructIndexerSetup{TValue, T}" /> and
///         a projection-bearing key matcher
///         (<see cref="It.IsRefStructBy{T, TProjected}(RefStructProjection{T, TProjected})" />),
///         setter writes are forwarded to the bound getter's storage dictionary so a subsequent
///         read of a key with the same projection returns the written value. A standalone
///         setter-only setup (with no bound getter) never stores — there is nothing to read the
///         value back from.
///     </para>
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public sealed class RefStructIndexerSetterSetup<TValue, T> : MethodSetup, IRefStructIndexerSetterSetup<TValue, T>
	where T : allows ref struct
{
	private readonly IParameterMatch<T>? _matcher;
	private Action<TValue>? _onSet;
	private Func<Exception?>? _throwAction;
	private bool? _skipBaseClass;

	/// <inheritdoc cref="RefStructIndexerSetterSetup{TValue, T}" />
	/// <param name="name">
	///     The fully qualified indexer setter name. Use <c>"set_Item"</c> to match the CLR
	///     convention unless the interface declares a custom IndexerName.
	/// </param>
	/// <param name="matcher">The key matcher. <see langword="null" /> matches any key.</param>
	public RefStructIndexerSetterSetup(string name, IParameterMatch<T>? matcher = null)
		: base(name)
	{
		_matcher = matcher;
	}

	/// <summary>
	///     The companion getter setup whose storage dictionary should receive writes performed
	///     via this setter. Set by the combined
	///     <see cref="RefStructIndexerSetup{TValue, T}" /> facade after both inner setups are
	///     constructed. <see langword="null" /> for setter-only setups — such setups never store.
	/// </summary>
	internal RefStructIndexerGetterSetup<TValue, T>? BoundGetter { get; set; }

	/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}.Matches(T)" />
	public bool Matches(T value)
		=> _matcher is null || _matcher.Matches(value);

	/// <summary>
	///     Invokes matcher callbacks, runs the configured <c>OnSet</c> callback (if any),
	///     applies the configured throw (if any), and finally — if a getter is bound and a
	///     projection matcher is in place — stores <paramref name="value" /> under the
	///     projected form of <paramref name="key" /> on the bound getter's storage.
	/// </summary>
	public void Invoke(T key, TValue value)
	{
		_matcher?.InvokeCallbacks(key);
		_onSet?.Invoke(value);

		if (_throwAction is not null)
		{
			Exception? exception = _throwAction();
			if (exception is not null)
			{
				throw exception;
			}
		}

		BoundGetter?.StoreValue(key, value);
	}

	/// <inheritdoc cref="RefStructIndexerGetterSetup{TValue, T}.SkipBaseClass(MockBehavior)" />
	public bool SkipBaseClass(MockBehavior behavior)
		=> _skipBaseClass ?? behavior.SkipBaseClass;

	/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.SkippingBaseClass(bool)" />
	IRefStructIndexerSetterSetup<TValue, T> IRefStructIndexerSetterSetup<TValue, T>.SkippingBaseClass(bool skipBaseClass)
	{
		_skipBaseClass = skipBaseClass;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.OnSet(Action{TValue})" />
	IRefStructIndexerSetterSetup<TValue, T> IRefStructIndexerSetterSetup<TValue, T>.OnSet(Action<TValue> callback)
	{
		_onSet = callback;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.Throws{TException}()" />
	IRefStructIndexerSetterSetup<TValue, T> IRefStructIndexerSetterSetup<TValue, T>.Throws<TException>()
	{
		_throwAction = static () => new TException();
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.Throws(Exception)" />
	IRefStructIndexerSetterSetup<TValue, T> IRefStructIndexerSetterSetup<TValue, T>.Throws(Exception exception)
	{
		_throwAction = () => exception;
		return this;
	}

	/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.Throws(Func{Exception})" />
	IRefStructIndexerSetterSetup<TValue, T> IRefStructIndexerSetterSetup<TValue, T>.Throws(Func<Exception> exceptionFactory)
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
			? $"{Name}(<{typeof(T).Name} ref struct>) = {typeof(TValue).Name}"
			: $"{Name}({_matcher}) = {typeof(TValue).Name}";
}
#endif

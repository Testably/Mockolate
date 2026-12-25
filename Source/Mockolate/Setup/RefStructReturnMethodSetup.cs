#if NET9_0_OR_GREATER
using System;
using System.ComponentModel;
using Mockolate.Interactions;
using Mockolate.Parameters;

namespace Mockolate.Setup;

/// <summary>
///     Concrete ref-struct-compatible setup for a method returning <typeparamref name="TReturn" />
///     with a single ref struct parameter of type <typeparamref name="T" />.
/// </summary>
/// <remarks>
///     See <see cref="RefStructVoidMethodSetup{T}" /> for the overall design rationale. Return
///     semantics: when the setup matches, <see cref="Invoke" /> runs matcher-level callbacks,
///     applies the configured throw (if any), then returns the configured value. Configuration
///     order: a later <c>Returns</c> / <c>Throws</c> overwrites an earlier one in the same slot.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public sealed class RefStructReturnMethodSetup<TReturn, T> : MethodSetup, IRefStructReturnMethodSetup<TReturn, T>
	where T : allows ref struct
{
	private readonly IParameterMatch<T>? _matcher;
	private Func<TReturn>? _returnFactory;
	private Func<Exception?>? _throwAction;
	private bool? _skipBaseClass;

	/// <inheritdoc cref="RefStructReturnMethodSetup{TReturn, T}" />
	public RefStructReturnMethodSetup(string name, IParameterMatch<T>? matcher = null)
		: base(name)
	{
		_matcher = matcher;
	}

	/// <inheritdoc cref="RefStructVoidMethodSetup{T}.Matches(T)" />
	public bool Matches(T value)
		=> _matcher is null || _matcher.Matches(value);

	/// <summary>
	///     Returns the matcher for the first (and only) parameter slot.
	/// </summary>
	[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
	public IParameterMatch<T>? GetMatcher1()
		=> _matcher;

	/// <summary>
	///     Invokes matcher callbacks, applies any configured throw, and returns the configured
	///     value. If no return value is configured, falls back to <paramref name="defaultFactory" />
	///     or <see langword="default" />.
	/// </summary>
	public TReturn Invoke(T value, Func<TReturn>? defaultFactory = null)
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

		if (_returnFactory is not null)
		{
			return _returnFactory();
		}

		return defaultFactory is not null ? defaultFactory() : default!;
	}

	/// <summary>
	///     Whether a return value has been explicitly configured on this setup.
	/// </summary>
	public bool HasReturnValue => _returnFactory is not null;

	/// <inheritdoc cref="RefStructVoidMethodSetup{T}.SkipBaseClass(MockBehavior)" />
	public bool SkipBaseClass(MockBehavior behavior)
		=> _skipBaseClass ?? behavior.SkipBaseClass;

	/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.SkippingBaseClass(bool)" />
	IRefStructReturnMethodSetup<TReturn, T> IRefStructReturnMethodSetup<TReturn, T>.SkippingBaseClass(bool skipBaseClass)
	{
		_skipBaseClass = skipBaseClass;
		return this;
	}

	/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Returns(TReturn)" />
	IRefStructReturnMethodSetup<TReturn, T> IRefStructReturnMethodSetup<TReturn, T>.Returns(TReturn returnValue)
	{
		_returnFactory = () => returnValue;
		return this;
	}

	/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Returns(Func{TReturn})" />
	IRefStructReturnMethodSetup<TReturn, T> IRefStructReturnMethodSetup<TReturn, T>.Returns(Func<TReturn> returnFactory)
	{
		_returnFactory = returnFactory;
		return this;
	}

	/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Throws{TException}()" />
	IRefStructReturnMethodSetup<TReturn, T> IRefStructReturnMethodSetup<TReturn, T>.Throws<TException>()
	{
		_throwAction = static () => new TException();
		return this;
	}

	/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Throws(Exception)" />
	IRefStructReturnMethodSetup<TReturn, T> IRefStructReturnMethodSetup<TReturn, T>.Throws(Exception exception)
	{
		_throwAction = () => exception;
		return this;
	}

	/// <inheritdoc cref="IRefStructReturnMethodSetup{TReturn, T}.Throws(Func{Exception})" />
	IRefStructReturnMethodSetup<TReturn, T> IRefStructReturnMethodSetup<TReturn, T>.Throws(Func<Exception> exceptionFactory)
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
			? $"{typeof(TReturn).Name} {Name}(<{typeof(T).Name} ref struct>)"
			: $"{typeof(TReturn).Name} {Name}({_matcher})";
}
#endif

using System;
using System.ComponentModel;
using System.Diagnostics;
using Mockolate.Interactions;
using Mockolate.Internals;
using Mockolate.Parameters;

namespace Mockolate.Setup;

/// <summary>
///     Sets up a method returning <typeparamref name="TReturn" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public abstract class ReturnMethodSetup<TReturn>
	: MethodSetup, IReturnMethodSetupCallbackBuilder<TReturn>, IReturnMethodSetupReturnBuilder<TReturn>
{
	private readonly MockRegistry _mockRegistry;
	private Callbacks<Action<int>>? _callbacks;
	private Callbacks<Func<int, TReturn>>? _returnCallbacks;
	private TReturn _returnValue = default!;
	private bool _hasReturnValue;
	private int _returnValueCount;
	private bool? _skipBaseClass;

	/// <summary>
	///     The return callbacks, after turning a directly stored return value into a regular callback.
	/// </summary>
	private Callbacks<Func<int, TReturn>>? ReturnCallbacks
	{
		get
		{
			if (_hasReturnValue)
			{
				TReturn returnValue = _returnValue;
				_hasReturnValue = false;
				_returnValue = default!;
				_returnCallbacks = _returnCallbacks.Register(
					new Callback<Func<int, TReturn>>((_) => returnValue), _returnValueCount);
			}

			return _returnCallbacks;
		}
	}

	/// <inheritdoc cref="ReturnMethodSetup{TReturn, T1}" />
	protected ReturnMethodSetup(MockRegistry mockRegistry, string name) : base(name)
	{
		_mockRegistry = mockRegistry;
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.SkippingBaseClass(bool)" />
	IReturnMethodSetup<TReturn> IReturnMethodSetup<TReturn>.SkippingBaseClass(bool skipBaseClass)
	{
		_skipBaseClass = skipBaseClass;
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Do(Action)" />
	IReturnMethodSetupCallbackBuilder<TReturn> IReturnMethodSetup<TReturn>.Do(Action callback)
	{
		Callback<Action<int>> currentCallback = new(Delegate);
		_callbacks = _callbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		void Delegate(int _)
		{
			callback();
		}
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Do(Action{int})" />
	IReturnMethodSetupCallbackBuilder<TReturn> IReturnMethodSetup<TReturn>.Do(Action<int> callback)
	{
		Callback<Action<int>> currentCallback = new(callback);
		_callbacks = _callbacks.Register(currentCallback);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.TransitionTo(string)" />
	IReturnMethodSetupParallelCallbackBuilder<TReturn> IReturnMethodSetup<TReturn>.TransitionTo(string scenario)
	{
		Callback<Action<int>> currentCallback = new(_ => _mockRegistry.TransitionTo(scenario));
		currentCallback.InParallel();
		_callbacks = _callbacks.Register(currentCallback);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Returns(Func{TReturn})" />
	IReturnMethodSetupReturnBuilder<TReturn> IReturnMethodSetup<TReturn>.Returns(Func<TReturn> callback)
	{
		Callback<Func<int, TReturn>> currentCallback = new(Delegate);
		_returnCallbacks = ReturnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		TReturn Delegate(int _)
		{
			return callback();
		}
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Returns(TReturn)" />
	IReturnMethodSetupReturnBuilder<TReturn> IReturnMethodSetup<TReturn>.Returns(TReturn returnValue)
	{
		if (!_hasReturnValue && _returnCallbacks is null)
		{
			_returnValue = returnValue;
			_hasReturnValue = true;
			return this;
		}

		Callback<Func<int, TReturn>> currentCallback = new(Delegate);
		_returnCallbacks = ReturnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		TReturn Delegate(int _)
		{
			return returnValue;
		}
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Throws{TException}()" />
	IReturnMethodSetupReturnBuilder<TReturn> IReturnMethodSetup<TReturn>.Throws<TException>()
	{
		Callback<Func<int, TReturn>> currentCallback = new(Delegate);
		_returnCallbacks = ReturnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		TReturn Delegate(int _)
		{
			throw new TException();
		}
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Throws(Exception)" />
	IReturnMethodSetupReturnBuilder<TReturn> IReturnMethodSetup<TReturn>.Throws(Exception exception)
	{
		Callback<Func<int, TReturn>> currentCallback = new(Delegate);
		_returnCallbacks = ReturnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		TReturn Delegate(int _)
		{
			throw exception;
		}
	}

	/// <inheritdoc cref="IReturnMethodSetup{TReturn}.Throws(Func{Exception})" />
	IReturnMethodSetupReturnBuilder<TReturn> IReturnMethodSetup<TReturn>.Throws(Func<Exception> callback)
	{
		Callback<Func<int, TReturn>> currentCallback = new(Delegate);
		_returnCallbacks = ReturnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		TReturn Delegate(int _)
		{
			throw callback();
		}
	}

	/// <inheritdoc cref="IReturnMethodSetupCallbackBuilder{TReturn}.InParallel()" />
	IReturnMethodSetupParallelCallbackBuilder<TReturn> IReturnMethodSetupCallbackBuilder<TReturn>.InParallel()
	{
		_callbacks?.Active?.InParallel();
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetupParallelCallbackBuilder{TReturn}.When(Func{int, bool})" />
	IReturnMethodSetupCallbackWhenBuilder<TReturn> IReturnMethodSetupParallelCallbackBuilder<TReturn>.When(
		Func<int, bool> predicate)
	{
		_callbacks?.Active?.When(predicate);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetupCallbackWhenBuilder{TReturn}.For(int)" />
	IReturnMethodSetupCallbackWhenBuilder<TReturn> IReturnMethodSetupCallbackWhenBuilder<TReturn>.For(int times)
	{
		_callbacks?.Active?.For(times);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetupCallbackWhenBuilder{TReturn}.Only(int)" />
	IReturnMethodSetup<TReturn> IReturnMethodSetupCallbackWhenBuilder<TReturn>.Only(int times)
	{
		_callbacks?.Active?.Only(times);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetupReturnBuilder{TReturn}.When(Func{int, bool})" />
	IReturnMethodSetupReturnWhenBuilder<TReturn> IReturnMethodSetupReturnBuilder<TReturn>.When(
		Func<int, bool> predicate)
	{
		ReturnCallbacks?.Active?.When(predicate);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetupReturnWhenBuilder{TReturn}.For(int)" />
	IReturnMethodSetupReturnWhenBuilder<TReturn> IReturnMethodSetupReturnWhenBuilder<TReturn>.For(int times)
	{
		ReturnCallbacks?.Active?.For(times);
		return this;
	}

	/// <inheritdoc cref="IReturnMethodSetupReturnWhenBuilder{TReturn}.Only(int)" />
	IReturnMethodSetup<TReturn> IReturnMethodSetupReturnWhenBuilder<TReturn>.Only(int times)
	{
		ReturnCallbacks?.Active?.Only(times);
		return this;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> interaction is MethodInvocation;

	/// <summary>
	///     Flag indicating, if any return callbacks have been registered on this setup.
	/// </summary>
	public bool HasReturnCallbacks => _hasReturnValue || _returnCallbacks is { Count: > 0, };

	/// <summary>
	///     Gets the flag indicating if the base class implementation should be skipped.
	/// </summary>
	public bool SkipBaseClass(MockBehavior behavior)
		=> _skipBaseClass ?? behavior.SkipBaseClass;

	/// <summary>
	///     Tries to get the registered return value if any is set up.
	/// </summary>
	public bool TryGetReturnValue(out TReturn returnValue)
	{
		if (_hasReturnValue)
		{
			_returnValueCount++;
			returnValue = _returnValue;
			return true;
		}

		if (_returnCallbacks != null)
		{
			foreach (Callback<Func<int, TReturn>> _ in _returnCallbacks)
			{
				Callback<Func<int, TReturn>> returnCallback =
					_returnCallbacks[_returnCallbacks.CurrentIndex % _returnCallbacks.Count];
				if (returnCallback.Invoke<object?, TReturn>(ref _returnCallbacks.CurrentIndex, state: null,
					    static (count, @delegate, _) => @delegate(count),
					    out TReturn? newValue))
				{
					returnValue = newValue;
					return true;
				}
			}
		}

		returnValue = default!;
		return false;
	}

	/// <summary>
	///     Check if the setup matches the specified parameters.
	/// </summary>
	public abstract bool Matches();

	/// <summary>
	///     Triggers any configured parameter callbacks for the method setup without parameters.
	/// </summary>
	public virtual void TriggerCallbacks()
	{
		bool wasInvoked = false;
		if (_callbacks is not null)
		{
			int currentCallbacksIndex = _callbacks.CurrentIndex;
			for (int i = 0; i < _callbacks.Count; i++)
			{
				Callback<Action<int>> callback =
					_callbacks[(currentCallbacksIndex + i) % _callbacks.Count];
				if (callback.Invoke<object?>(wasInvoked, ref _callbacks.CurrentIndex, state: null,
					    static (count, @delegate, _) => @delegate(count)))
				{
					wasInvoked = true;
				}
			}
		}
	}

	/// <summary>
	///     Setup for a method with one parameter matching against individual <see cref="IParameterMatch{T}" />.
	/// </summary>
	public class WithParameterCollection : ReturnMethodSetup<TReturn>
	{
		/// <inheritdoc cref="ReturnMethodSetup{TReturn}" />
		public WithParameterCollection(MockRegistry mockRegistry, string name)
			: base(mockRegistry, name)
		{
		}

		/// <inheritdoc cref="ReturnMethodSetup{TReturn}.Matches()" />
		public override bool Matches()
			=> true;

		/// <inheritdoc cref="object.ToString()" />
		public override string ToString()
			=> $"{FormatType(typeof(TReturn))} {ValueFormatter.FormatMethodName(Name)}()";
	}
}

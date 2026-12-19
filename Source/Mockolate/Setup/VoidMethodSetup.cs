using System;
using System.ComponentModel;
using System.Diagnostics;
using Mockolate.Interactions;
using Mockolate.Internals;
using Mockolate.Parameters;

namespace Mockolate.Setup;

/// <summary>
///     Sets up a method returning <see langword="void" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public abstract class VoidMethodSetup : MethodSetup,
	IVoidMethodSetupCallbackBuilder, IVoidMethodSetupReturnBuilder
{
	private readonly MockRegistry _mockRegistry;
	private Callbacks<Action<int>>? _callbacks;
	private Callbacks<Action<int>>? _returnCallbacks;
	private bool? _skipBaseClass;

	/// <inheritdoc cref="VoidMethodSetup{TReturn, T1}" />
	protected VoidMethodSetup(MockRegistry mockRegistry, string name) : base(name)
	{
		_mockRegistry = mockRegistry;
	}

	/// <inheritdoc cref="IVoidMethodSetup.SkippingBaseClass(bool)" />
	IVoidMethodSetup IVoidMethodSetup.SkippingBaseClass(bool skipBaseClass)
	{
		_skipBaseClass = skipBaseClass;
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetup.Do(Action)" />
	IVoidMethodSetupCallbackBuilder IVoidMethodSetup.Do(Action callback)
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

	/// <inheritdoc cref="IVoidMethodSetup.Do(Action{int})" />
	IVoidMethodSetupCallbackBuilder IVoidMethodSetup.Do(Action<int> callback)
	{
		Callback<Action<int>> currentCallback = new(callback);
		_callbacks = _callbacks.Register(currentCallback);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetup.TransitionTo(string)" />
	IVoidMethodSetupParallelCallbackBuilder IVoidMethodSetup.TransitionTo(string scenario)
	{
		Callback<Action<int>> currentCallback = new(_ => _mockRegistry.TransitionTo(scenario));
		currentCallback.InParallel();
		_callbacks = _callbacks.Register(currentCallback);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetup.DoesNotThrow()" />
	IVoidMethodSetup IVoidMethodSetup.DoesNotThrow()
	{
		Callback<Action<int>> currentCallback = new(Delegate);
		_returnCallbacks = _returnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		void Delegate(int _)
		{
		}
	}

	/// <inheritdoc cref="IVoidMethodSetup.Throws{TException}()" />
	IVoidMethodSetupReturnBuilder IVoidMethodSetup.Throws<TException>()
	{
		Callback<Action<int>> currentCallback = new(Delegate);
		_returnCallbacks = _returnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		void Delegate(int _)
		{
			throw new TException();
		}
	}

	/// <inheritdoc cref="IVoidMethodSetup.Throws(Exception)" />
	IVoidMethodSetupReturnBuilder IVoidMethodSetup.Throws(Exception exception)
	{
		Callback<Action<int>> currentCallback = new(Delegate);
		_returnCallbacks = _returnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		void Delegate(int _)
		{
			throw exception;
		}
	}

	/// <inheritdoc cref="IVoidMethodSetup.Throws(Func{Exception})" />
	IVoidMethodSetupReturnBuilder IVoidMethodSetup.Throws(Func<Exception> callback)
	{
		Callback<Action<int>> currentCallback = new(Delegate);
		_returnCallbacks = _returnCallbacks.Register(currentCallback);
		return this;

		[DebuggerNonUserCode]
		void Delegate(int _)
		{
			throw callback();
		}
	}

	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder.InParallel()" />
	IVoidMethodSetupParallelCallbackBuilder IVoidMethodSetupCallbackBuilder.InParallel()
	{
		_callbacks?.Active?.InParallel();
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder.When(Func{int, bool})" />
	IVoidMethodSetupCallbackWhenBuilder IVoidMethodSetupParallelCallbackBuilder.When(Func<int, bool> predicate)
	{
		_callbacks?.Active?.When(predicate);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder.For(int)" />
	IVoidMethodSetupCallbackWhenBuilder IVoidMethodSetupCallbackWhenBuilder.For(int times)
	{
		_callbacks?.Active?.For(times);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder.Only(int)" />
	IVoidMethodSetup IVoidMethodSetupCallbackWhenBuilder.Only(int times)
	{
		_callbacks?.Active?.Only(times);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder.When(Func{int, bool})" />
	IVoidMethodSetupReturnWhenBuilder IVoidMethodSetupReturnBuilder.When(Func<int, bool> predicate)
	{
		_returnCallbacks?.Active?.When(predicate);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder.For(int)" />
	IVoidMethodSetupReturnWhenBuilder IVoidMethodSetupReturnWhenBuilder.For(int times)
	{
		_returnCallbacks?.Active?.For(times);
		return this;
	}

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder.Only(int)" />
	IVoidMethodSetup IVoidMethodSetupReturnWhenBuilder.Only(int times)
	{
		_returnCallbacks?.Active?.Only(times);
		return this;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> interaction is MethodInvocation;

	/// <summary>
	///     Gets the flag indicating if the base class implementation should be skipped.
	/// </summary>
	public bool SkipBaseClass(MockBehavior behavior)
		=> _skipBaseClass ?? behavior.SkipBaseClass;

	/// <summary>
	///     Check if the setup matches the specified parameters.
	/// </summary>
	public abstract bool Matches();

	/// <summary>
	///     Triggers any configured parameter callbacks for the method setup without parameters.
	/// </summary>
	public void TriggerCallbacks()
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

		if (_returnCallbacks is not null)
		{
			foreach (Callback<Action<int>> _ in _returnCallbacks)
			{
				Callback<Action<int>> returnCallback =
					_returnCallbacks[_returnCallbacks.CurrentIndex % _returnCallbacks.Count];
				if (returnCallback.Invoke<object?>(ref _returnCallbacks.CurrentIndex, state: null,
					    static (count, @delegate, _) => @delegate(count)))
				{
					return;
				}
			}
		}
	}

	/// <summary>
	///     Setup for a method with three parameters matching against individual typed parameters.
	/// </summary>
	public class WithParameterCollection : VoidMethodSetup
	{
		/// <inheritdoc cref="VoidMethodSetup" />
		public WithParameterCollection(
			MockRegistry mockRegistry,
			string name)
			: base(mockRegistry, name)
		{
		}

		/// <inheritdoc cref="VoidMethodSetup.Matches()" />
		public override bool Matches()
			=> true;

		/// <inheritdoc cref="object.ToString()" />
		public override string ToString()
			=> $"void {ValueFormatter.FormatMethodName(Name)}()";
	}
}

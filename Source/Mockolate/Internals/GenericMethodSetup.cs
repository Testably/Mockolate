using System;
using System.ComponentModel;
using System.Diagnostics;
using Mockolate.Interactions;
using Mockolate.Parameters;
using Mockolate.Setup;

namespace Mockolate.Internals;

/// <summary>
///     Setup for a generic method without parameters, for any type argument.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetup : VoidMethodSetup.WithParameterCollection, IMethodSetupForAnyTypeArguments,
	IGenericMethodSetupCallbackBuilder, IGenericMethodSetupReturnBuilder
{
	/// <inheritdoc cref="VoidMethodSetup" />
	public GenericMethodSetup(MockRegistry mockRegistry, string name)
		: base(mockRegistry, name)
	{
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 0, isCallOf: null, out _);

	/// <inheritdoc />
	IGenericMethodSetup IGenericMethodSetup.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder IGenericMethodSetup.Do(Action callback)
	{
		((IVoidMethodSetup)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder IGenericMethodSetup.Do(Action<int> callback)
	{
		((IVoidMethodSetup)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder IGenericMethodSetup.TransitionTo(string scenario)
	{
		((IVoidMethodSetup)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup IGenericMethodSetup.DoesNotThrow()
	{
		((IVoidMethodSetup)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder IGenericMethodSetup.Throws<TException>()
	{
		((IVoidMethodSetup)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder IGenericMethodSetup.Throws(Exception exception)
	{
		((IVoidMethodSetup)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder IGenericMethodSetup.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder IGenericMethodSetupCallbackBuilder.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder IGenericMethodSetupParallelCallbackBuilder.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder IGenericMethodSetupCallbackWhenBuilder.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup IGenericMethodSetupCallbackWhenBuilder.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder IGenericMethodSetupReturnBuilder.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder IGenericMethodSetupReturnWhenBuilder.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup IGenericMethodSetupReturnWhenBuilder.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with one parameter, for any type argument, matching against
///     <see cref="IParameters" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetupWithParameters<T1> : VoidMethodSetup<T1>.WithParameters, IMethodSetupForAnyTypeArguments,
	IGenericMethodSetupCallbackBuilder<T1>, IGenericMethodSetupReturnBuilder<T1>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1}" />
	public GenericMethodSetupWithParameters(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameters parameters, string parameterName1)
		: base(mockRegistry, name, parameters, parameterName1)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 1, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   Matches(p1Value);

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetup<T1>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1> IGenericMethodSetup<T1>.Do(Action callback)
	{
		((IVoidMethodSetup<T1>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1> IGenericMethodSetup<T1>.Do(Action<T1> callback)
	{
		((IVoidMethodSetupWithCallback<T1>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1> IGenericMethodSetup<T1>.Do(Action<int, T1> callback)
	{
		((IVoidMethodSetupWithCallback<T1>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1> IGenericMethodSetup<T1>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetup<T1>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws<TException>()
	{
		((IVoidMethodSetup<T1>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws(Func<T1, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1> IGenericMethodSetupCallbackBuilder<T1>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1> IGenericMethodSetupParallelCallbackBuilder<T1>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1> IGenericMethodSetupCallbackWhenBuilder<T1>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetupCallbackWhenBuilder<T1>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1> IGenericMethodSetupReturnBuilder<T1>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1> IGenericMethodSetupReturnWhenBuilder<T1>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetupReturnWhenBuilder<T1>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with one parameter, for any type argument, matching against an individual
///     <see cref="IParameterMatch{T}" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetup<T1> : VoidMethodSetup<T1>.WithParameterCollection, IMethodSetupForAnyTypeArguments,
	IGenericMethodParameterTypes, IGenericMethodSetupCallbackBuilder<T1>, IGenericMethodSetupReturnBuilder<T1>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1}" />
	public GenericMethodSetup(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameterMatch<T1> parameter1)
		: base(mockRegistry, name, parameter1)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 1, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.MatchesType(Parameter1, invocation, 0) &&
		   Matches(p1Value);

	/// <inheritdoc cref="IGenericMethodParameterTypes.MatchesParameterType(int, Type, ParameterTypeDependency)" />
	bool IGenericMethodParameterTypes.MatchesParameterType(int index, Type parameterType, ParameterTypeDependency dependency)
		=> index switch
		{
			0 => GenericMethodInvocations.MatchesType(Parameter1, parameterType, dependency),
			_ => true,
		};

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetup<T1>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1> IGenericMethodSetup<T1>.Do(Action callback)
	{
		((IVoidMethodSetup<T1>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1> IGenericMethodSetup<T1>.Do(Action<T1> callback)
	{
		((IVoidMethodSetupWithCallback<T1>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1> IGenericMethodSetup<T1>.Do(Action<int, T1> callback)
	{
		((IVoidMethodSetupWithCallback<T1>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1> IGenericMethodSetup<T1>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetup<T1>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws<TException>()
	{
		((IVoidMethodSetup<T1>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1> IGenericMethodSetup<T1>.Throws(Func<T1, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1> IGenericMethodSetupCallbackBuilder<T1>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1> IGenericMethodSetupParallelCallbackBuilder<T1>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1> IGenericMethodSetupCallbackWhenBuilder<T1>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetupCallbackWhenBuilder<T1>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1> IGenericMethodSetupReturnBuilder<T1>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1> IGenericMethodSetupReturnWhenBuilder<T1>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1> IGenericMethodSetupReturnWhenBuilder<T1>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with two parameters, for any type argument, matching against
///     <see cref="IParameters" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetupWithParameters<T1, T2> : VoidMethodSetup<T1, T2>.WithParameters, IMethodSetupForAnyTypeArguments,
	IGenericMethodSetupCallbackBuilder<T1, T2>, IGenericMethodSetupReturnBuilder<T1, T2>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1, T2}" />
	public GenericMethodSetupWithParameters(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameters parameters, string parameterName1, string parameterName2)
		: base(mockRegistry, name, parameters, parameterName1, parameterName2)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 2, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 1, out T2 p2Value) &&
		   Matches(p1Value, p2Value);

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetup<T1, T2>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1, T2>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Do(Action callback)
	{
		((IVoidMethodSetup<T1, T2>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Do(Action<T1, T2> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Do(Action<int, T1, T2> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1, T2>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetup<T1, T2>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1, T2>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws<TException>()
	{
		((IVoidMethodSetup<T1, T2>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1, T2>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1, T2>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws(Func<T1, T2, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2> IGenericMethodSetupCallbackBuilder<T1, T2>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1, T2>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2> IGenericMethodSetupParallelCallbackBuilder<T1, T2>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1, T2>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2> IGenericMethodSetupCallbackWhenBuilder<T1, T2>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetupCallbackWhenBuilder<T1, T2>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2> IGenericMethodSetupReturnBuilder<T1, T2>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1, T2>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2> IGenericMethodSetupReturnWhenBuilder<T1, T2>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetupReturnWhenBuilder<T1, T2>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with two parameters, for any type argument, matching against individual
///     <see cref="IParameterMatch{T}" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetup<T1, T2> : VoidMethodSetup<T1, T2>.WithParameterCollection, IMethodSetupForAnyTypeArguments,
	IGenericMethodParameterTypes, IGenericMethodSetupCallbackBuilder<T1, T2>, IGenericMethodSetupReturnBuilder<T1, T2>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1, T2}" />
	public GenericMethodSetup(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameterMatch<T1> parameter1, IParameterMatch<T2> parameter2)
		: base(mockRegistry, name, parameter1, parameter2)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 2, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 1, out T2 p2Value) &&
		   GenericMethodInvocations.MatchesType(Parameter1, invocation, 0) &&
		   GenericMethodInvocations.MatchesType(Parameter2, invocation, 1) &&
		   Matches(p1Value, p2Value);

	/// <inheritdoc cref="IGenericMethodParameterTypes.MatchesParameterType(int, Type, ParameterTypeDependency)" />
	bool IGenericMethodParameterTypes.MatchesParameterType(int index, Type parameterType, ParameterTypeDependency dependency)
		=> index switch
		{
			0 => GenericMethodInvocations.MatchesType(Parameter1, parameterType, dependency),
			1 => GenericMethodInvocations.MatchesType(Parameter2, parameterType, dependency),
			_ => true,
		};

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetup<T1, T2>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1, T2>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Do(Action callback)
	{
		((IVoidMethodSetup<T1, T2>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Do(Action<T1, T2> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Do(Action<int, T1, T2> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2> IGenericMethodSetup<T1, T2>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1, T2>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetup<T1, T2>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1, T2>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws<TException>()
	{
		((IVoidMethodSetup<T1, T2>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1, T2>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1, T2>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2> IGenericMethodSetup<T1, T2>.Throws(Func<T1, T2, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2> IGenericMethodSetupCallbackBuilder<T1, T2>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1, T2>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2> IGenericMethodSetupParallelCallbackBuilder<T1, T2>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1, T2>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2> IGenericMethodSetupCallbackWhenBuilder<T1, T2>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetupCallbackWhenBuilder<T1, T2>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2> IGenericMethodSetupReturnBuilder<T1, T2>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1, T2>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2> IGenericMethodSetupReturnWhenBuilder<T1, T2>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2> IGenericMethodSetupReturnWhenBuilder<T1, T2>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with three parameters, for any type argument, matching against
///     <see cref="IParameters" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetupWithParameters<T1, T2, T3> : VoidMethodSetup<T1, T2, T3>.WithParameters, IMethodSetupForAnyTypeArguments,
	IGenericMethodSetupCallbackBuilder<T1, T2, T3>, IGenericMethodSetupReturnBuilder<T1, T2, T3>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1, T2, T3}" />
	public GenericMethodSetupWithParameters(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameters parameters, string parameterName1, string parameterName2, string parameterName3)
		: base(mockRegistry, name, parameters, parameterName1, parameterName2, parameterName3)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 3, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 1, out T2 p2Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 2, out T3 p3Value) &&
		   Matches(p1Value, p2Value, p3Value);

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Do(Action callback)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Do(Action<T1, T2, T3> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Do(Action<int, T1, T2, T3> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1, T2, T3>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws<TException>()
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws(Func<T1, T2, T3, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3> IGenericMethodSetupCallbackBuilder<T1, T2, T3>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1, T2, T3>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> IGenericMethodSetupReturnBuilder<T1, T2, T3>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1, T2, T3>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with three parameters, for any type argument, matching against individual
///     <see cref="IParameterMatch{T}" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetup<T1, T2, T3> : VoidMethodSetup<T1, T2, T3>.WithParameterCollection, IMethodSetupForAnyTypeArguments,
	IGenericMethodParameterTypes, IGenericMethodSetupCallbackBuilder<T1, T2, T3>, IGenericMethodSetupReturnBuilder<T1, T2, T3>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1, T2, T3}" />
	public GenericMethodSetup(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameterMatch<T1> parameter1, IParameterMatch<T2> parameter2, IParameterMatch<T3> parameter3)
		: base(mockRegistry, name, parameter1, parameter2, parameter3)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 3, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 1, out T2 p2Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 2, out T3 p3Value) &&
		   GenericMethodInvocations.MatchesType(Parameter1, invocation, 0) &&
		   GenericMethodInvocations.MatchesType(Parameter2, invocation, 1) &&
		   GenericMethodInvocations.MatchesType(Parameter3, invocation, 2) &&
		   Matches(p1Value, p2Value, p3Value);

	/// <inheritdoc cref="IGenericMethodParameterTypes.MatchesParameterType(int, Type, ParameterTypeDependency)" />
	bool IGenericMethodParameterTypes.MatchesParameterType(int index, Type parameterType, ParameterTypeDependency dependency)
		=> index switch
		{
			0 => GenericMethodInvocations.MatchesType(Parameter1, parameterType, dependency),
			1 => GenericMethodInvocations.MatchesType(Parameter2, parameterType, dependency),
			2 => GenericMethodInvocations.MatchesType(Parameter3, parameterType, dependency),
			_ => true,
		};

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Do(Action callback)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Do(Action<T1, T2, T3> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Do(Action<int, T1, T2, T3> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1, T2, T3>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws<TException>()
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1, T2, T3>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3> IGenericMethodSetup<T1, T2, T3>.Throws(Func<T1, T2, T3, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3> IGenericMethodSetupCallbackBuilder<T1, T2, T3>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1, T2, T3>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> IGenericMethodSetupReturnBuilder<T1, T2, T3>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1, T2, T3>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with four parameters, for any type argument, matching against
///     <see cref="IParameters" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetupWithParameters<T1, T2, T3, T4> : VoidMethodSetup<T1, T2, T3, T4>.WithParameters, IMethodSetupForAnyTypeArguments,
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4>, IGenericMethodSetupReturnBuilder<T1, T2, T3, T4>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1, T2, T3, T4}" />
	public GenericMethodSetupWithParameters(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameters parameters, string parameterName1, string parameterName2, string parameterName3, string parameterName4)
		: base(mockRegistry, name, parameters, parameterName1, parameterName2, parameterName3, parameterName4)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 4, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 1, out T2 p2Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 2, out T3 p3Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 3, out T4 p4Value) &&
		   Matches(p1Value, p2Value, p3Value, p4Value);

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Do(Action callback)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Do(Action<T1, T2, T3, T4> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3, T4>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Do(Action<int, T1, T2, T3, T4> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3, T4>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws<TException>()
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws(Func<T1, T2, T3, T4, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3, T4>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupReturnBuilder<T1, T2, T3, T4>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1, T2, T3, T4>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>)this).Only(times);
		return this;
	}
}

/// <summary>
///     Setup for a generic method with four parameters, for any type argument, matching against individual
///     <see cref="IParameterMatch{T}" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class GenericMethodSetup<T1, T2, T3, T4> : VoidMethodSetup<T1, T2, T3, T4>.WithParameterCollection, IMethodSetupForAnyTypeArguments,
	IGenericMethodParameterTypes, IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4>, IGenericMethodSetupReturnBuilder<T1, T2, T3, T4>
{
	private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

	/// <inheritdoc cref="VoidMethodSetup{T1, T2, T3, T4}" />
	public GenericMethodSetup(MockRegistry mockRegistry, string name,
		Func<IMethodInvocationParameters, bool>? isCallOf, IParameterMatch<T1> parameter1, IParameterMatch<T2> parameter2, IParameterMatch<T3> parameter3,
		IParameterMatch<T4> parameter4)
		: base(mockRegistry, name, parameter1, parameter2, parameter3, parameter4)
	{
		_isCallOf = isCallOf;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
	protected override bool MatchesInteraction(IMethodInteraction interaction)
		=> GenericMethodInvocations.TryGetInvocation(interaction, Name, 4, _isCallOf, out IMethodInvocationParameters invocation) &&
		   GenericMethodInvocations.TryGetValue(invocation, 0, out T1 p1Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 1, out T2 p2Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 2, out T3 p3Value) &&
		   GenericMethodInvocations.TryGetValue(invocation, 3, out T4 p4Value) &&
		   GenericMethodInvocations.MatchesType(Parameter1, invocation, 0) &&
		   GenericMethodInvocations.MatchesType(Parameter2, invocation, 1) &&
		   GenericMethodInvocations.MatchesType(Parameter3, invocation, 2) &&
		   GenericMethodInvocations.MatchesType(Parameter4, invocation, 3) &&
		   Matches(p1Value, p2Value, p3Value, p4Value);

	/// <inheritdoc cref="IGenericMethodParameterTypes.MatchesParameterType(int, Type, ParameterTypeDependency)" />
	bool IGenericMethodParameterTypes.MatchesParameterType(int index, Type parameterType, ParameterTypeDependency dependency)
		=> index switch
		{
			0 => GenericMethodInvocations.MatchesType(Parameter1, parameterType, dependency),
			1 => GenericMethodInvocations.MatchesType(Parameter2, parameterType, dependency),
			2 => GenericMethodInvocations.MatchesType(Parameter3, parameterType, dependency),
			3 => GenericMethodInvocations.MatchesType(Parameter4, parameterType, dependency),
			_ => true,
		};

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.SkippingBaseClass(bool skipBaseClass)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).SkippingBaseClass(skipBaseClass);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Do(Action callback)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Do(Action<T1, T2, T3, T4> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3, T4>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Do(Action<int, T1, T2, T3, T4> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3, T4>)this).Do(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.TransitionTo(string scenario)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).TransitionTo(scenario);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.DoesNotThrow()
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).DoesNotThrow();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws<TException>()
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Throws<TException>();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws(Exception exception)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Throws(exception);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws(Func<Exception> callback)
	{
		((IVoidMethodSetup<T1, T2, T3, T4>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> IGenericMethodSetup<T1, T2, T3, T4>.Throws(Func<T1, T2, T3, T4, Exception> callback)
	{
		((IVoidMethodSetupWithCallback<T1, T2, T3, T4>)this).Throws(callback);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4> IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4>.InParallel()
	{
		((IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4>)this).InParallel();
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>.For(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>.Only(int times)
	{
		((IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>)this).Only(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupReturnBuilder<T1, T2, T3, T4>.When(Func<int, bool> predicate)
	{
		((IVoidMethodSetupReturnBuilder<T1, T2, T3, T4>)this).When(predicate);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>.For(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>)this).For(times);
		return this;
	}

	/// <inheritdoc />
	IGenericMethodSetup<T1, T2, T3, T4> IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>.Only(int times)
	{
		((IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>)this).Only(times);
		return this;
	}
}

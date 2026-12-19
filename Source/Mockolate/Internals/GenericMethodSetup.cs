using System;
using System.ComponentModel;
using System.Diagnostics;
using Mockolate.Interactions;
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

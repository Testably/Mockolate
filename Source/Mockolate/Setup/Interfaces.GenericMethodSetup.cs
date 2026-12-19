using System;

namespace Mockolate.Setup;

/// <summary>
///     Sets up a generic method without parameters for any type argument.
/// </summary>
/// <remarks>
///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
///     supports can be added later.
///     It serves generic methods with and without a return value alike, because a setup for any type argument
///     returns no value.
/// </remarks>
public interface IGenericMethodSetup : IVoidMethodSetup
{
	/// <inheritdoc cref="IVoidMethodSetup.SkippingBaseClass(bool)" />
	new IGenericMethodSetup SkippingBaseClass(bool skipBaseClass = true);

	/// <inheritdoc cref="IVoidMethodSetup.Do(Action)" />
	new IGenericMethodSetupCallbackBuilder Do(Action callback);

	/// <inheritdoc cref="IVoidMethodSetup.Do(Action{int})" />
	new IGenericMethodSetupCallbackBuilder Do(Action<int> callback);

	/// <inheritdoc cref="IVoidMethodSetup.TransitionTo(string)" />
	new IGenericMethodSetupParallelCallbackBuilder TransitionTo(string scenario);

	/// <inheritdoc cref="IVoidMethodSetup.DoesNotThrow()" />
	new IGenericMethodSetup DoesNotThrow();

	/// <inheritdoc cref="IVoidMethodSetup.Throws{TException}()" />
	new IGenericMethodSetupReturnBuilder Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IVoidMethodSetup.Throws(Exception)" />
	new IGenericMethodSetupReturnBuilder Throws(Exception exception);

	/// <inheritdoc cref="IVoidMethodSetup.Throws(Func{Exception})" />
	new IGenericMethodSetupReturnBuilder Throws(Func<Exception> callback);
}

/// <summary>
///     Sets up a callback for a generic method without parameters for any type argument.
/// </summary>
public interface IGenericMethodSetupCallbackBuilder
	: IGenericMethodSetupParallelCallbackBuilder, IVoidMethodSetupCallbackBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder.InParallel()" />
	new IGenericMethodSetupParallelCallbackBuilder InParallel();
}

/// <summary>
///     Sets up a parallel callback for a generic method without parameters for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupParallelCallbackBuilder
	: IGenericMethodSetupCallbackWhenBuilder, IVoidMethodSetupParallelCallbackBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder.When(Func{int, bool})" />
	new IGenericMethodSetupCallbackWhenBuilder When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a generic method without parameters for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupCallbackWhenBuilder
	: IGenericMethodSetup, IVoidMethodSetupCallbackWhenBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder.For(int)" />
	new IGenericMethodSetupCallbackWhenBuilder For(int times);

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder.Only(int)" />
	new IGenericMethodSetup Only(int times);
}

/// <summary>
///     Sets up a return callback for a generic method without parameters for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnBuilder
	: IGenericMethodSetupReturnWhenBuilder, IVoidMethodSetupReturnBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder.When(Func{int, bool})" />
	new IGenericMethodSetupReturnWhenBuilder When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when return callback for a generic method without parameters for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnWhenBuilder
	: IGenericMethodSetup, IVoidMethodSetupReturnWhenBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder.For(int)" />
	new IGenericMethodSetupReturnWhenBuilder For(int times);

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder.Only(int)" />
	new IGenericMethodSetup Only(int times);
}

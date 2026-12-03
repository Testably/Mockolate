using System;

namespace Mockolate.Setup;

/// <summary>
///     Sets up a generic method without parameters returning <see langword="void" /> for any type argument.
/// </summary>
/// <remarks>
///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
///     supports can be added later.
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
///     Sets up a callback for a generic method without parameters returning <see langword="void" /> for any type argument.
/// </summary>
public interface IGenericMethodSetupCallbackBuilder
	: IGenericMethodSetupParallelCallbackBuilder, IVoidMethodSetupCallbackBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder.InParallel()" />
	new IGenericMethodSetupParallelCallbackBuilder InParallel();
}

/// <summary>
///     Sets up a parallel callback for a generic method without parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupParallelCallbackBuilder
	: IGenericMethodSetupCallbackWhenBuilder, IVoidMethodSetupParallelCallbackBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder.When(Func{int, bool})" />
	new IGenericMethodSetupCallbackWhenBuilder When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a generic method without parameters returning <see langword="void" /> for any type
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
///     Sets up a return callback for a generic method without parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnBuilder
	: IGenericMethodSetupReturnWhenBuilder, IVoidMethodSetupReturnBuilder
{
	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder.When(Func{int, bool})" />
	new IGenericMethodSetupReturnWhenBuilder When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when return callback for a generic method without parameters returning <see langword="void" /> for any type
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

/// <summary>
///     Sets up a generic method with one parameter returning <see langword="void" /> for any type argument.
/// </summary>
/// <remarks>
///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
///     supports can be added later.
/// </remarks>
public interface IGenericMethodSetup<out T1> : IVoidMethodSetupWithCallback<T1>
{
	/// <inheritdoc cref="IVoidMethodSetup{T1}.SkippingBaseClass(bool)" />
	new IGenericMethodSetup<T1> SkippingBaseClass(bool skipBaseClass = true);

	/// <inheritdoc cref="IVoidMethodSetup{T1}.Do(Action)" />
	new IGenericMethodSetupCallbackBuilder<T1> Do(Action callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1}.Do(Action{T1})" />
	new IGenericMethodSetupCallbackBuilder<T1> Do(Action<T1> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1}.Do(Action{int, T1})" />
	new IGenericMethodSetupCallbackBuilder<T1> Do(Action<int, T1> callback);

	/// <inheritdoc cref="IVoidMethodSetup{T1}.TransitionTo(string)" />
	new IGenericMethodSetupParallelCallbackBuilder<T1> TransitionTo(string scenario);

	/// <inheritdoc cref="IVoidMethodSetup{T1}.DoesNotThrow()" />
	new IGenericMethodSetup<T1> DoesNotThrow();

	/// <inheritdoc cref="IVoidMethodSetup{T1}.Throws{TException}()" />
	new IGenericMethodSetupReturnBuilder<T1> Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IVoidMethodSetup{T1}.Throws(Exception)" />
	new IGenericMethodSetupReturnBuilder<T1> Throws(Exception exception);

	/// <inheritdoc cref="IVoidMethodSetup{T1}.Throws(Func{Exception})" />
	new IGenericMethodSetupReturnBuilder<T1> Throws(Func<Exception> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1}.Throws(Func{T1, Exception})" />
	new IGenericMethodSetupReturnBuilder<T1> Throws(Func<T1, Exception> callback);
}

/// <summary>
///     Sets up a callback for a generic method with one parameter returning <see langword="void" /> for any type argument.
/// </summary>
public interface IGenericMethodSetupCallbackBuilder<out T1>
	: IGenericMethodSetupParallelCallbackBuilder<T1>, IVoidMethodSetupCallbackBuilder<T1>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder{T1}.InParallel()" />
	new IGenericMethodSetupParallelCallbackBuilder<T1> InParallel();
}

/// <summary>
///     Sets up a parallel callback for a generic method with one parameter returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupParallelCallbackBuilder<out T1>
	: IGenericMethodSetupCallbackWhenBuilder<T1>, IVoidMethodSetupParallelCallbackBuilder<T1>
{
	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder{T1}.When(Func{int, bool})" />
	new IGenericMethodSetupCallbackWhenBuilder<T1> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a generic method with one parameter returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupCallbackWhenBuilder<out T1>
	: IGenericMethodSetup<T1>, IVoidMethodSetupCallbackWhenBuilder<T1>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1}.For(int)" />
	new IGenericMethodSetupCallbackWhenBuilder<T1> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1}.Only(int)" />
	new IGenericMethodSetup<T1> Only(int times);
}

/// <summary>
///     Sets up a return callback for a generic method with one parameter returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnBuilder<out T1>
	: IGenericMethodSetupReturnWhenBuilder<T1>, IVoidMethodSetupReturnBuilder<T1>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder{T1}.When(Func{int, bool})" />
	new IGenericMethodSetupReturnWhenBuilder<T1> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when return callback for a generic method with one parameter returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnWhenBuilder<out T1>
	: IGenericMethodSetup<T1>, IVoidMethodSetupReturnWhenBuilder<T1>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1}.For(int)" />
	new IGenericMethodSetupReturnWhenBuilder<T1> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1}.Only(int)" />
	new IGenericMethodSetup<T1> Only(int times);
}

/// <summary>
///     Sets up a generic method with two parameters returning <see langword="void" /> for any type argument.
/// </summary>
/// <remarks>
///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
///     supports can be added later.
/// </remarks>
public interface IGenericMethodSetup<out T1, out T2> : IVoidMethodSetupWithCallback<T1, T2>
{
	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.SkippingBaseClass(bool)" />
	new IGenericMethodSetup<T1, T2> SkippingBaseClass(bool skipBaseClass = true);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.Do(Action)" />
	new IGenericMethodSetupCallbackBuilder<T1, T2> Do(Action callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2}.Do(Action{T1, T2})" />
	new IGenericMethodSetupCallbackBuilder<T1, T2> Do(Action<T1, T2> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2}.Do(Action{int, T1, T2})" />
	new IGenericMethodSetupCallbackBuilder<T1, T2> Do(Action<int, T1, T2> callback);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.TransitionTo(string)" />
	new IGenericMethodSetupParallelCallbackBuilder<T1, T2> TransitionTo(string scenario);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.DoesNotThrow()" />
	new IGenericMethodSetup<T1, T2> DoesNotThrow();

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.Throws{TException}()" />
	new IGenericMethodSetupReturnBuilder<T1, T2> Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.Throws(Exception)" />
	new IGenericMethodSetupReturnBuilder<T1, T2> Throws(Exception exception);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2}.Throws(Func{Exception})" />
	new IGenericMethodSetupReturnBuilder<T1, T2> Throws(Func<Exception> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2}.Throws(Func{T1, T2, Exception})" />
	new IGenericMethodSetupReturnBuilder<T1, T2> Throws(Func<T1, T2, Exception> callback);
}

/// <summary>
///     Sets up a callback for a generic method with two parameters returning <see langword="void" /> for any type argument.
/// </summary>
public interface IGenericMethodSetupCallbackBuilder<out T1, out T2>
	: IGenericMethodSetupParallelCallbackBuilder<T1, T2>, IVoidMethodSetupCallbackBuilder<T1, T2>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder{T1, T2}.InParallel()" />
	new IGenericMethodSetupParallelCallbackBuilder<T1, T2> InParallel();
}

/// <summary>
///     Sets up a parallel callback for a generic method with two parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupParallelCallbackBuilder<out T1, out T2>
	: IGenericMethodSetupCallbackWhenBuilder<T1, T2>, IVoidMethodSetupParallelCallbackBuilder<T1, T2>
{
	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder{T1, T2}.When(Func{int, bool})" />
	new IGenericMethodSetupCallbackWhenBuilder<T1, T2> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a generic method with two parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupCallbackWhenBuilder<out T1, out T2>
	: IGenericMethodSetup<T1, T2>, IVoidMethodSetupCallbackWhenBuilder<T1, T2>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1, T2}.For(int)" />
	new IGenericMethodSetupCallbackWhenBuilder<T1, T2> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1, T2}.Only(int)" />
	new IGenericMethodSetup<T1, T2> Only(int times);
}

/// <summary>
///     Sets up a return callback for a generic method with two parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnBuilder<out T1, out T2>
	: IGenericMethodSetupReturnWhenBuilder<T1, T2>, IVoidMethodSetupReturnBuilder<T1, T2>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder{T1, T2}.When(Func{int, bool})" />
	new IGenericMethodSetupReturnWhenBuilder<T1, T2> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when return callback for a generic method with two parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnWhenBuilder<out T1, out T2>
	: IGenericMethodSetup<T1, T2>, IVoidMethodSetupReturnWhenBuilder<T1, T2>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1, T2}.For(int)" />
	new IGenericMethodSetupReturnWhenBuilder<T1, T2> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1, T2}.Only(int)" />
	new IGenericMethodSetup<T1, T2> Only(int times);
}

/// <summary>
///     Sets up a generic method with three parameters returning <see langword="void" /> for any type argument.
/// </summary>
/// <remarks>
///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
///     supports can be added later.
/// </remarks>
public interface IGenericMethodSetup<out T1, out T2, out T3> : IVoidMethodSetupWithCallback<T1, T2, T3>
{
	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.SkippingBaseClass(bool)" />
	new IGenericMethodSetup<T1, T2, T3> SkippingBaseClass(bool skipBaseClass = true);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.Do(Action)" />
	new IGenericMethodSetupCallbackBuilder<T1, T2, T3> Do(Action callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2, T3}.Do(Action{T1, T2, T3})" />
	new IGenericMethodSetupCallbackBuilder<T1, T2, T3> Do(Action<T1, T2, T3> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2, T3}.Do(Action{int, T1, T2, T3})" />
	new IGenericMethodSetupCallbackBuilder<T1, T2, T3> Do(Action<int, T1, T2, T3> callback);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.TransitionTo(string)" />
	new IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3> TransitionTo(string scenario);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.DoesNotThrow()" />
	new IGenericMethodSetup<T1, T2, T3> DoesNotThrow();

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.Throws{TException}()" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3> Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.Throws(Exception)" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3> Throws(Exception exception);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3}.Throws(Func{Exception})" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3> Throws(Func<Exception> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2, T3}.Throws(Func{T1, T2, T3, Exception})" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3> Throws(Func<T1, T2, T3, Exception> callback);
}

/// <summary>
///     Sets up a callback for a generic method with three parameters returning <see langword="void" /> for any type argument.
/// </summary>
public interface IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3>
	: IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3>, IVoidMethodSetupCallbackBuilder<T1, T2, T3>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder{T1, T2, T3}.InParallel()" />
	new IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3> InParallel();
}

/// <summary>
///     Sets up a parallel callback for a generic method with three parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3>
	: IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3>, IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3>
{
	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder{T1, T2, T3}.When(Func{int, bool})" />
	new IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a generic method with three parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3>
	: IGenericMethodSetup<T1, T2, T3>, IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1, T2, T3}.For(int)" />
	new IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1, T2, T3}.Only(int)" />
	new IGenericMethodSetup<T1, T2, T3> Only(int times);
}

/// <summary>
///     Sets up a return callback for a generic method with three parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnBuilder<out T1, out T2, out T3>
	: IGenericMethodSetupReturnWhenBuilder<T1, T2, T3>, IVoidMethodSetupReturnBuilder<T1, T2, T3>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder{T1, T2, T3}.When(Func{int, bool})" />
	new IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when return callback for a generic method with three parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3>
	: IGenericMethodSetup<T1, T2, T3>, IVoidMethodSetupReturnWhenBuilder<T1, T2, T3>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1, T2, T3}.For(int)" />
	new IGenericMethodSetupReturnWhenBuilder<T1, T2, T3> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1, T2, T3}.Only(int)" />
	new IGenericMethodSetup<T1, T2, T3> Only(int times);
}

/// <summary>
///     Sets up a generic method with four parameters returning <see langword="void" /> for any type argument.
/// </summary>
/// <remarks>
///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
///     supports can be added later.
/// </remarks>
public interface IGenericMethodSetup<out T1, out T2, out T3, out T4> : IVoidMethodSetupWithCallback<T1, T2, T3, T4>
{
	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.SkippingBaseClass(bool)" />
	new IGenericMethodSetup<T1, T2, T3, T4> SkippingBaseClass(bool skipBaseClass = true);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.Do(Action)" />
	new IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> Do(Action callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2, T3, T4}.Do(Action{T1, T2, T3, T4})" />
	new IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> Do(Action<T1, T2, T3, T4> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2, T3, T4}.Do(Action{int, T1, T2, T3, T4})" />
	new IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4> Do(Action<int, T1, T2, T3, T4> callback);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.TransitionTo(string)" />
	new IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4> TransitionTo(string scenario);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.DoesNotThrow()" />
	new IGenericMethodSetup<T1, T2, T3, T4> DoesNotThrow();

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.Throws{TException}()" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.Throws(Exception)" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> Throws(Exception exception);

	/// <inheritdoc cref="IVoidMethodSetup{T1, T2, T3, T4}.Throws(Func{Exception})" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> Throws(Func<Exception> callback);

	/// <inheritdoc cref="IVoidMethodSetupWithCallback{T1, T2, T3, T4}.Throws(Func{T1, T2, T3, T4, Exception})" />
	new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4> Throws(Func<T1, T2, T3, T4, Exception> callback);
}

/// <summary>
///     Sets up a callback for a generic method with four parameters returning <see langword="void" /> for any type argument.
/// </summary>
public interface IGenericMethodSetupCallbackBuilder<out T1, out T2, out T3, out T4>
	: IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>, IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder{T1, T2, T3, T4}.InParallel()" />
	new IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4> InParallel();
}

/// <summary>
///     Sets up a parallel callback for a generic method with four parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupParallelCallbackBuilder<out T1, out T2, out T3, out T4>
	: IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>, IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4>
{
	/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder{T1, T2, T3, T4}.When(Func{int, bool})" />
	new IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a generic method with four parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupCallbackWhenBuilder<out T1, out T2, out T3, out T4>
	: IGenericMethodSetup<T1, T2, T3, T4>, IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4>
{
	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1, T2, T3, T4}.For(int)" />
	new IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{T1, T2, T3, T4}.Only(int)" />
	new IGenericMethodSetup<T1, T2, T3, T4> Only(int times);
}

/// <summary>
///     Sets up a return callback for a generic method with four parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnBuilder<out T1, out T2, out T3, out T4>
	: IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4>, IVoidMethodSetupReturnBuilder<T1, T2, T3, T4>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnBuilder{T1, T2, T3, T4}.When(Func{int, bool})" />
	new IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when return callback for a generic method with four parameters returning <see langword="void" /> for any type
///     argument.
/// </summary>
public interface IGenericMethodSetupReturnWhenBuilder<out T1, out T2, out T3, out T4>
	: IGenericMethodSetup<T1, T2, T3, T4>, IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4>
{
	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1, T2, T3, T4}.For(int)" />
	new IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4> For(int times);

	/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{T1, T2, T3, T4}.Only(int)" />
	new IGenericMethodSetup<T1, T2, T3, T4> Only(int times);
}

#if NET9_0_OR_GREATER
using System;

namespace Mockolate.Setup;

/// <summary>
///     Sets up a method returning <typeparamref name="TReturn" /> with a single ref struct
///     parameter of type <typeparamref name="T" />.
/// </summary>
/// <remarks>
///     <para>
///         The ref-struct-safe counterpart to <see cref="IReturnMethodSetup{TReturn, T}" />. The
///         surface is deliberately narrower: only <c>Returns</c>, <c>Throws</c>, and
///         <c>SkippingBaseClass</c> are supported, because <c>Do(Action&lt;T&gt;)</c>,
///         <c>Func&lt;T, TReturn&gt;</c>, and the full builder chain all require a
///         <typeparamref name="T" /> that can flow through a delegate type parameter — impossible
///         for a ref struct.
///     </para>
///     <para>
///         <typeparamref name="TReturn" /> is not constrained with <c>allows ref struct</c>: the
///         setup stores <c>Func&lt;TReturn&gt;</c> for the return factory, which is illegal for
///         a ref struct <typeparamref name="TReturn" />. Ref-struct-returning methods are a
///         separate design scope.
///     </para>
/// </remarks>
public interface IRefStructReturnMethodSetup<TReturn, T> : IMethodSetup
	where T : allows ref struct
{
	/// <inheritdoc cref="IReturnMethodSetup{TReturn, T1}.SkippingBaseClass(bool)" />
	IRefStructReturnMethodSetup<TReturn, T> SkippingBaseClass(bool skipBaseClass = true);

	/// <summary>
	///     Registers the <paramref name="returnValue" /> to be returned when the method is
	///     invoked with a matching parameter.
	/// </summary>
	IRefStructReturnMethodSetup<TReturn, T> Returns(TReturn returnValue);

	/// <summary>
	///     Registers a <paramref name="returnFactory" /> whose return value is used when the
	///     method is invoked with a matching parameter.
	/// </summary>
	IRefStructReturnMethodSetup<TReturn, T> Returns(Func<TReturn> returnFactory);

	/// <inheritdoc cref="IReturnMethodSetup{TReturn, T1}.Throws{TException}()" />
	IRefStructReturnMethodSetup<TReturn, T> Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IReturnMethodSetup{TReturn, T1}.Throws(Exception)" />
	IRefStructReturnMethodSetup<TReturn, T> Throws(Exception exception);

	/// <inheritdoc cref="IReturnMethodSetup{TReturn, T1}.Throws(Func{Exception})" />
	IRefStructReturnMethodSetup<TReturn, T> Throws(Func<Exception> exceptionFactory);
}
#endif

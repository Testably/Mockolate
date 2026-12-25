#if NET9_0_OR_GREATER
using System;

namespace Mockolate.Setup;

/// <summary>
///     Sets up the getter of an indexer returning <typeparamref name="TValue" /> with a single
///     ref struct index parameter of type <typeparamref name="T" />.
/// </summary>
/// <remarks>
///     <para>
///         The ref-struct-safe counterpart to <see cref="IIndexerGetterSetup{TValue, T}" />.
///         Surface mirrors <see cref="IRefStructReturnMethodSetup{TReturn, T}" />: the indexer
///         getter is structurally a method <c>TValue get_Item(T key)</c>, so the narrow surface
///         (<c>SkippingBaseClass</c> / <c>Returns</c> / <c>Throws</c>) carries over directly.
///     </para>
///     <para>
///         The setter side is covered by <see cref="IRefStructIndexerSetterSetup{TValue, T}" />,
///         and <see cref="IRefStructIndexerSetup{TValue, T}" /> composes both halves for a
///         combined getter+setter setup. When the underlying setup is constructed with a
///         projection matcher (<see cref="Mockolate.Parameters.IRefStructProjectionMatch{T}" />,
///         produced by
///         <see cref="It.IsRefStructBy{T, TProjected}(RefStructProjection{T, TProjected})" />),
///         the combined setup stores setter writes under the projected key and returns them on
///         subsequent getter reads of any key that projects to the same value.
///     </para>
///     <para>
///         <typeparamref name="TValue" /> is not anti-constrained for the same reason as
///         <c>TReturn</c> in <see cref="IRefStructReturnMethodSetup{TReturn, T}" /> — the setup
///         stores <c>Func&lt;TValue&gt;</c>, illegal for a ref struct.
///     </para>
/// </remarks>
public interface IRefStructIndexerGetterSetup<TValue, T> : IMethodSetup
	where T : allows ref struct
{
	/// <summary>
	///     Specifies if calling the base class implementation should be skipped on indexer read.
	/// </summary>
	IRefStructIndexerGetterSetup<TValue, T> SkippingBaseClass(bool skipBaseClass = true);

	/// <summary>
	///     Registers the <paramref name="returnValue" /> to be returned when the indexer is read
	///     with a matching key.
	/// </summary>
	IRefStructIndexerGetterSetup<TValue, T> Returns(TValue returnValue);

	/// <summary>
	///     Registers a <paramref name="returnFactory" /> whose return value is used when the
	///     indexer is read with a matching key.
	/// </summary>
	IRefStructIndexerGetterSetup<TValue, T> Returns(Func<TValue> returnFactory);

	/// <summary>
	///     Configures a new <typeparamref name="TException" /> to throw when the indexer is read
	///     with a matching key.
	/// </summary>
	IRefStructIndexerGetterSetup<TValue, T> Throws<TException>()
		where TException : Exception, new();

	/// <summary>
	///     Configures the given <paramref name="exception" /> to throw when the indexer is read
	///     with a matching key.
	/// </summary>
	IRefStructIndexerGetterSetup<TValue, T> Throws(Exception exception);

	/// <summary>
	///     Configures <paramref name="exceptionFactory" /> to be invoked to produce the exception
	///     to throw when the indexer is read with a matching key.
	/// </summary>
	IRefStructIndexerGetterSetup<TValue, T> Throws(Func<Exception> exceptionFactory);
}
#endif

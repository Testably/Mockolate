#if NET9_0_OR_GREATER
using System;

namespace Mockolate.Setup;

/// <summary>
///     Combined setup for a ref-struct-keyed indexer that has both a getter and a setter, with a
///     single key of type <typeparamref name="T" /> and value type <typeparamref name="TValue" />.
/// </summary>
/// <remarks>
///     <para>
///         Composes an underlying <see cref="IRefStructIndexerGetterSetup{TValue, T}" /> and an
///         <see cref="IRefStructIndexerSetterSetup{TValue, T}" />. <c>Returns</c> wires the getter;
///         <c>OnSet</c> wires the setter; <c>Throws</c> applies to both accessors (whichever is
///         invoked). <c>SkippingBaseClass</c> forwards to both underlying setups.
///     </para>
///     <para>
///         Write→read correlation depends on the supplied matcher. When the matcher is a
///         projection matcher (<see cref="Mockolate.Parameters.IRefStructProjectionMatch{T}" />,
///         produced by
///         <see cref="It.IsRefStructBy{T, TProjected}(RefStructProjection{T, TProjected})" />),
///         a value written via the setter is stored under the projected key and returned by
///         subsequent getter reads of any key with the same projection. With a non-projection
///         matcher (e.g. <see cref="It.IsAnyRefStruct{T}" /> or <see cref="It.IsRefStruct{T}" />)
///         the two halves share only the matcher and throw slot — the getter always returns its
///         configured <c>Returns(...)</c> value or the framework default, never a prior setter
///         write.
///     </para>
/// </remarks>
public interface IRefStructIndexerSetup<TValue, T> : IMethodSetup
	where T : allows ref struct
{
	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.SkippingBaseClass(bool)" />
	IRefStructIndexerSetup<TValue, T> SkippingBaseClass(bool skipBaseClass = true);

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Returns(TValue)" />
	IRefStructIndexerSetup<TValue, T> Returns(TValue returnValue);

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Returns(Func{TValue})" />
	IRefStructIndexerSetup<TValue, T> Returns(Func<TValue> returnFactory);

	/// <inheritdoc cref="IRefStructIndexerSetterSetup{TValue, T}.OnSet(Action{TValue})" />
	IRefStructIndexerSetup<TValue, T> OnSet(Action<TValue> callback);

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws{TException}()" />
	IRefStructIndexerSetup<TValue, T> Throws<TException>()
		where TException : Exception, new();

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws(Exception)" />
	IRefStructIndexerSetup<TValue, T> Throws(Exception exception);

	/// <inheritdoc cref="IRefStructIndexerGetterSetup{TValue, T}.Throws(Func{Exception})" />
	IRefStructIndexerSetup<TValue, T> Throws(Func<Exception> exceptionFactory);
}
#endif

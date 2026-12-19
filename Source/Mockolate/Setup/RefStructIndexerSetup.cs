#if NET9_0_OR_GREATER
using System;
using System.ComponentModel;
using Mockolate.Parameters;

namespace Mockolate.Setup;

/// <summary>
///     Concrete combined getter + setter setup for a ref-struct-keyed indexer with a single key
///     of type <typeparamref name="T" /> and value type <typeparamref name="TValue" />.
/// </summary>
/// <remarks>
///     <para>
///         Composes a <see cref="RefStructIndexerGetterSetup{TValue, T}" /> and a
///         <see cref="RefStructIndexerSetterSetup{TValue, T}" />. The two inner setups share the
///         same key matcher; <see cref="Getter" /> is registered under the CLR <c>get_Item</c>
///         name, <see cref="Setter" /> under <c>set_Item</c>. Both names are supplied at
///         construction so the facade can use fully-qualified accessor names consistent with
///         method setup naming.
///     </para>
///     <para>
///         When the supplied <c>matcher</c> is a projection matcher
///         (<see cref="Parameters.IRefStructProjectionMatch{T}" />, produced by
///         <see cref="It.IsRefStructBy{T, TProjected}(RefStructProjection{T, TProjected})" />),
///         the combined setup wires the setter's <c>BoundGetter</c> slot to point at the getter
///         so that writes performed through the setter are stored under the projected key and
///         subsequently returned by reads of any key with the same projection.
///     </para>
///     <para>
///         Without a projection matcher (e.g. <see cref="It.IsAnyRefStruct{T}" /> or
///         <see cref="It.IsRefStruct{T}" />), storage is not activated — the getter always
///         returns its configured <c>Returns(...)</c> value or the framework default, and the
///         setter's write is not surfaced on subsequent reads. Returning the framework default
///         under these circumstances is intentional: returning a stale or unprojected
///         last-write-wins value would be misleading.
///     </para>
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public sealed class RefStructIndexerSetup<TValue, T> : MethodSetup, IRefStructIndexerSetup<TValue, T>
	where T : allows ref struct
{
	/// <summary>
	///     The underlying getter setup. Registered with the mock registry under the getter name.
	/// </summary>
	public RefStructIndexerGetterSetup<TValue, T> Getter { get; }

	/// <summary>
	///     The underlying setter setup. Registered with the mock registry under the setter name.
	/// </summary>
	public RefStructIndexerSetterSetup<TValue, T> Setter { get; }

	/// <inheritdoc cref="RefStructIndexerSetup{TValue, T}" />
	public RefStructIndexerSetup(string getterName, string setterName, IParameterMatch<T>? matcher = null)
		: base(getterName)
	{
		Getter = new RefStructIndexerGetterSetup<TValue, T>(getterName, matcher);
		Setter = new RefStructIndexerSetterSetup<TValue, T>(setterName, matcher);
		Setter.BoundGetter = Getter;
	}

	/// <inheritdoc cref="MethodSetup.MatchesInteraction(Mockolate.Interactions.IMethodInteraction)" />
	/// <remarks>
	///     The combined setup itself is not registered directly with the registry; only
	///     <see cref="Getter" /> and <see cref="Setter" /> are. This override exists to satisfy the
	///     abstract contract and returns <see langword="false" /> so the combined instance never
	///     participates in <see cref="Internals.MockRegistry.GetMethodSetups{T}(string)" /> lookups.
	/// </remarks>
	protected override bool MatchesInteraction(Interactions.IMethodInteraction interaction) => false;

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.SkippingBaseClass(bool skipBaseClass)
	{
		((IRefStructIndexerGetterSetup<TValue, T>)Getter).SkippingBaseClass(skipBaseClass);
		((IRefStructIndexerSetterSetup<TValue, T>)Setter).SkippingBaseClass(skipBaseClass);
		return this;
	}

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.Returns(TValue returnValue)
	{
		((IRefStructIndexerGetterSetup<TValue, T>)Getter).Returns(returnValue);
		return this;
	}

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.Returns(Func<TValue> returnFactory)
	{
		((IRefStructIndexerGetterSetup<TValue, T>)Getter).Returns(returnFactory);
		return this;
	}

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.OnSet(Action<TValue> callback)
	{
		((IRefStructIndexerSetterSetup<TValue, T>)Setter).OnSet(callback);
		return this;
	}

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.Throws<TException>()
	{
		((IRefStructIndexerGetterSetup<TValue, T>)Getter).Throws<TException>();
		((IRefStructIndexerSetterSetup<TValue, T>)Setter).Throws<TException>();
		return this;
	}

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.Throws(Exception exception)
	{
		((IRefStructIndexerGetterSetup<TValue, T>)Getter).Throws(exception);
		((IRefStructIndexerSetterSetup<TValue, T>)Setter).Throws(exception);
		return this;
	}

	IRefStructIndexerSetup<TValue, T> IRefStructIndexerSetup<TValue, T>.Throws(Func<Exception> exceptionFactory)
	{
		((IRefStructIndexerGetterSetup<TValue, T>)Getter).Throws(exceptionFactory);
		((IRefStructIndexerSetterSetup<TValue, T>)Setter).Throws(exceptionFactory);
		return this;
	}
}
#endif

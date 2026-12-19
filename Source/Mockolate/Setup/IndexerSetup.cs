using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Mockolate.Interactions;
using Mockolate.Internals;

namespace Mockolate.Setup;

/// <summary>
///     Base class for indexer setups.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public abstract class IndexerSetup : IInteractiveIndexerSetup
{
	/// <summary>
	///     The mock registry this setup belongs to.
	/// </summary>
	private readonly MockRegistry _mockRegistry;

	/// <summary>
	///     Initializes a new instance of the <see cref="IndexerSetup" /> class bound to the given
	///     <paramref name="mockRegistry" />.
	/// </summary>
	protected IndexerSetup(MockRegistry mockRegistry)
	{
		_mockRegistry = mockRegistry;
	}

	/// <inheritdoc cref="IInteractiveIndexerSetup.Matches(IndexerAccess)" />
	bool IInteractiveIndexerSetup.Matches(IndexerAccess indexerAccess)
		=> MatchesAccess(indexerAccess);

	/// <inheritdoc cref="IInteractiveIndexerSetup.SkipBaseClass()" />
	public abstract bool? SkipBaseClass();

	/// <summary>
	///     Transitions the associated mock registry to the given <paramref name="scenario" />.
	/// </summary>
	/// <param name="scenario">The scenario name to switch to.</param>
	protected void TransitionScenario(string scenario)
		=> _mockRegistry.TransitionTo(scenario);

	/// <summary>
	///     Returns whether this setup applies to the given <paramref name="access" />.
	/// </summary>
	/// <param name="access">The recorded access being matched.</param>
	/// <returns><see langword="true" /> when this setup should handle the access.</returns>
	protected abstract bool MatchesAccess(IndexerAccess access);

	/// <summary>
	///     Runs the getter flow for <paramref name="access" /> using <paramref name="baseValue" /> as the seed.
	/// </summary>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The recorded access whose arguments identify the slot.</param>
	/// <param name="behavior">The mock's active behavior.</param>
	/// <param name="baseValue">The value produced by the base-class indexer (or a caller-supplied default).</param>
	/// <returns>The resolved getter value.</returns>
	public abstract TResult GetResult<TResult>(IndexerAccess access, MockBehavior behavior, TResult baseValue);

	/// <summary>
	///     Runs the getter flow for <paramref name="access" />, materializing the default value with the
	///     <paramref name="defaultValueGenerator" /> when no stored value or initialization is present.
	/// </summary>
	/// <remarks>
	///     The source generator emits a <see langword="static" /> lambda for the <paramref name="defaultValueGenerator" />, so that
	///     the typed default value of the indexer's declared type is used without a closure allocation.
	/// </remarks>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The recorded access whose arguments identify the slot.</param>
	/// <param name="behavior">The mock's active behavior.</param>
	/// <param name="defaultValueGenerator">Cached factory invoked with the <paramref name="behavior" /> when a default value is needed.</param>
	/// <returns>The resolved getter value.</returns>
	public abstract TResult GetResult<TResult>(IndexerAccess access, MockBehavior behavior,
		Func<MockBehavior, TResult> defaultValueGenerator);

	/// <summary>
	///     Runs the getter flow for <paramref name="access" /> using <paramref name="defaultValueGenerator" /> as the
	///     fallback when no value has been stored or initialized.
	/// </summary>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The recorded access whose arguments identify the slot.</param>
	/// <param name="behavior">The mock's active behavior.</param>
	/// <param name="defaultValueGenerator">Lazy producer of the default value; only invoked when a default is actually needed.</param>
	/// <returns>The resolved getter value.</returns>
	public abstract TResult GetResult<TResult>(IndexerAccess access, MockBehavior behavior,
		Func<TResult> defaultValueGenerator);

	/// <summary>
	///     Runs the setter flow for <paramref name="access" /> with the given <paramref name="value" />.
	/// </summary>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The recorded access whose arguments identify the slot.</param>
	/// <param name="behavior">The mock's active behavior.</param>
	/// <param name="value">The value being assigned.</param>
	public abstract void SetResult<TResult>(IndexerAccess access, MockBehavior behavior, TResult value);

	/// <summary>
	///     Attempts to cast the specified value to the type parameter <typeparamref name="T" />,
	///     returning a value that indicates whether the cast was successful.
	/// </summary>
	/// <remarks>
	///     If value is not of type <typeparamref name="T" /> and is not <see langword="null" />,
	///     result is set to the default value for type <typeparamref name="T" /> as provided
	///     by the <paramref name="behavior" />.
	/// </remarks>
	protected static bool TryCast<T>([NotNullWhen(false)] object? value, out T result, MockBehavior behavior)
	{
		if (value is T typedValue)
		{
			result = typedValue;
			return true;
		}

		result = default!;
		return value is null;
	}

	/// <summary>
	///     Returns a formatted string representation of the given <paramref name="type" />.
	/// </summary>
	protected static string FormatType(Type type)
		=> type.FormatType();
}

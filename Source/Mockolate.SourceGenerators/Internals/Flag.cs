namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     A <see cref="bool" /> in an incremental pipeline, as one of two shared instances.
/// </summary>
/// <remarks>
///     The runtime shares generic code only across reference-type arguments, so every pipeline stage carrying a
///     <see cref="bool" /> made the compiler JIT its own copy of Roslyn's node code.
/// </remarks>
internal sealed class Flag
{
	private Flag()
	{
	}

	/// <summary>
	///     The flag that converts to <see langword="true" />.
	/// </summary>
	public static Flag True { get; } = new();

	/// <summary>
	///     The flag that converts to <see langword="false" />.
	/// </summary>
	public static Flag False { get; } = new();

	/// <summary>
	///     The flag for the <paramref name="value" />.
	/// </summary>
	public static Flag From(bool value) => value ? True : False;

	/// <summary>
	///     Converts the <paramref name="flag" /> to a <see cref="bool" />.
	/// </summary>
	public static implicit operator bool(Flag flag) => ReferenceEquals(flag, True);
}

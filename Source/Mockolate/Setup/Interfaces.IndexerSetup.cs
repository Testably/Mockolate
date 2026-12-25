using Mockolate.Interactions;

namespace Mockolate.Setup;

/// <summary>
///     Interface for hiding some implementation details of <see cref="IndexerSetup" />.
/// </summary>
public interface IInteractiveIndexerSetup : ISetup
{
	/// <summary>
	///     Gets the flag indicating if the base class implementation should be skipped.
	/// </summary>
	bool? SkipBaseClass();

	/// <summary>
	///     Checks if the <paramref name="indexerAccess" /> matches the setup.
	/// </summary>
	bool Matches(IndexerAccess indexerAccess);
}

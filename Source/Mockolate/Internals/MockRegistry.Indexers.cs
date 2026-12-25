using System.Threading;
using Mockolate.Setup;

namespace Mockolate.Internals;

public partial class MockRegistry
{
	/// <summary>
	///     Whether an indexer setup can exist that is not registered under the <paramref name="memberId" />, so
	///     that the generated lookup by member id is not sufficient.
	/// </summary>
	private bool HasIndexerSetupsBeyond(int memberId)
	{
		if (!string.IsNullOrEmpty(Scenario) || Setup.Indexers.Count > 0)
		{
			return true;
		}

		IndexerSetup[]?[]? table = Volatile.Read(ref _indexerSetupsByMemberId);
		if (table is not null)
		{
			for (int i = 0; i < table.Length; i++)
			{
				if (i != memberId && table[i] is not null)
				{
					return true;
				}
			}
		}

		return false;
	}
}

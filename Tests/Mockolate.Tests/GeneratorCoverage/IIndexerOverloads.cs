using System.Collections.Generic;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Inherits two indexers with different parameters from unrelated interfaces. Indexers are overloaded by their
///     parameters, so both are set up and verified on the mock itself.
/// </summary>
public interface IIndexerOverloads : IReadOnlyList<int>, IReadOnlyDictionary<string, int>
{
}

public interface IIndexerByPosition
{
	string this[int position] { get; set; }
}

public interface IIndexerByIndex
{
	string this[int index] { get; set; }
}

/// <summary>
///     Inherits two indexers with the same parameter type, so the second one must be implemented explicitly.
/// </summary>
public interface IIndexerSiblings : IIndexerByPosition, IIndexerByIndex
{
}

public class IndexerOverloadsBase
{
	public virtual int this[int index] => index;
	public virtual string this[bool flag] => "base";
}

/// <summary>
///     Adds an indexer overload to the inherited one, and hides another one under a different parameter name. The mock
///     overrides both overloads, but not the hidden indexer.
/// </summary>
public class IndexerOverloadsDerived : IndexerOverloadsBase
{
	public virtual string this[string key] => key;
	public new virtual string this[bool toggle] => "derived";
}

public abstract class AbstractIndexerOverloadsBase
{
	public abstract int this[int index] { get; set; }
}

/// <summary>
///     Adds an abstract indexer overload to the inherited abstract one, so the mock must implement both.
/// </summary>
public abstract class AbstractIndexerOverloadsDerived : AbstractIndexerOverloadsBase
{
	public abstract string this[string key] { get; set; }
}

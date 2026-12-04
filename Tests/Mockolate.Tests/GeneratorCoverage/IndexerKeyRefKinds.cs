namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Indexers with <see langword="in" /> and <c>ref readonly</c> keys. The mock has to repeat the modifiers, or it
///     does not implement or override them (CS0535, CS0115); a <c>ref readonly</c> key is set up like an
///     <see langword="in" /> key.
/// </summary>
public interface IIndexerKeyRefKinds
{
	int this[in int key] { get; set; }
	string this[ref readonly int key, in string name] { get; }
	long this[scoped in long key] { get; }
#if NET10_0_OR_GREATER
	int this[ref readonly Packet key] { get; }
#endif
}

/// <inheritdoc cref="IIndexerKeyRefKinds" />
public abstract class IndexerKeyRefKindsBase
{
	public virtual int this[in int key] => key;
	public abstract string this[ref readonly int key, in string name] { get; set; }
}

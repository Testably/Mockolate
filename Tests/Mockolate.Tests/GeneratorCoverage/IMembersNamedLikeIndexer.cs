namespace Mockolate.Tests.GeneratorCoverage;

public interface IItemProperty
{
	int Item { get; }
}

public interface IItemMethod
{
	int Item();
}

public interface IItemEvent
{
	event System.EventHandler Item;
}

public interface IItemIndexer
{
	string this[int index] { get; }
}

/// <summary>
///     Inherits an indexer and a property with the name <c>Item</c>, under which C# declares an indexer. A type cannot
///     declare both (CS0102), so the generated mock implements the second one explicitly.
/// </summary>
public interface IPropertyNamedLikeIndexer : IItemProperty, IItemIndexer
{
}

/// <inheritdoc cref="IPropertyNamedLikeIndexer" />
public interface IMethodNamedLikeIndexer : IItemIndexer, IItemMethod
{
}

/// <inheritdoc cref="IPropertyNamedLikeIndexer" />
public interface IEventNamedLikeIndexer : IItemEvent, IItemIndexer
{
}

/// <summary>
///     Declares a property with the name <c>Item</c> next to the inherited indexer.
/// </summary>
public interface IPropertyNamedLikeInheritedIndexer : IItemIndexer
{
	int Item { get; }
}

public class PropertyNamedLikeIndexerBase
{
	public virtual int Item => 1;
}

/// <summary>
///     A class cannot override a property with the name <c>Item</c> next to an indexer, so the mock only overrides the
///     indexer of the most derived class.
/// </summary>
public class PropertyNamedLikeIndexerDerived : PropertyNamedLikeIndexerBase
{
	public virtual string this[int index] => "derived";
}

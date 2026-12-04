using System;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Properties and indexers that return by reference. They cannot have a setter (CS8147), and the mock needs a
///     location to return a reference to, which an implementation by value does not provide (CS8152).
/// </summary>
public interface IRefReturningProperties
{
	ref int Value { get; }
	ref readonly string Name { get; }
	ref int this[int index] { get; }
	ref readonly string this[string key, int index] { get; }
	int Count { get; set; }
}

/// <summary>
///     The type parameter of the type, which a field of the mock class can name.
/// </summary>
public interface IRefReturningProperties<T>
{
	ref T Value { get; }
	ref readonly T this[int index] { get; }
}

public abstract class RefReturningPropertiesBase
{
	private int _value = 7;
	private string _name = "base";

	public abstract ref int Value { get; }
	public abstract ref readonly string Name { get; }
	public abstract ref int this[int index] { get; }
	public virtual ref int VirtualValue => ref _value;
	public virtual ref readonly string VirtualName => ref _name;
	public virtual ref int this[string key] => ref _value;
	protected abstract ref int ProtectedValue { get; }
	protected virtual ref int this[long index] => ref _value;

	public int BaseValue => _value;

	public ref int CallProtectedValue() => ref ProtectedValue;

	public ref int CallProtectedIndexer(long index) => ref this[index];
}

/// <summary>
///     A second interface for a mock that implements <see cref="IRefReturningProperties" /> as an additional interface.
/// </summary>
public interface IRefReturningPropertiesSibling
{
	ref int Value { get; }
	ref readonly string this[int index] { get; }
}

/// <summary>
///     Indexers whose storage would get the same name, and a member named like the storage of the property.
/// </summary>
public interface IRefReturningPropertyNameClashes
{
	ref int this[int index] { get; }
	ref string this[string key] { get; }
	ref int Value { get; }
	int _refReturnStorage_global__Mockolate_Tests_GeneratorCoverage_IRefReturningPropertyNameClashes_Value { get; }
}

/// <summary>
///     Properties and indexers that return a ref struct by reference. A ref struct only lives on the stack, so the mock
///     has no location to return a reference to: these members throw, and the other members of the type can still be
///     set up.
/// </summary>
public interface IRefStructRefReturningProperties
{
	ref Span<int> Buffer { get; }
	ref readonly ReadOnlySpan<char> Text { get; }
	ref Span<int> this[int index] { get; }
	int Count { get; }
}

#if NET10_0_OR_GREATER
public interface IStaticRefReturningProperties
{
	static abstract ref int Value { get; }
	static abstract ref readonly string Name { get; }
}

/// <summary>
///     A ref-struct key routes the indexer through the ref-struct pipeline, which has to return a reference too.
/// </summary>
public interface IRefReturningPropertiesWithRefStructKey
{
	ref int this[Packet packet] { get; }
	ref readonly string this[Packet packet, int index] { get; }
}
#endif

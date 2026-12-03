using System;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Methods that return a ref struct by reference. A ref struct only lives on the stack, so the mock has no location
///     to return a reference to (a field fails with CS8345, a type argument with CS9244): these methods throw, and the
///     other members of the type can still be set up.
/// </summary>
public interface IRefStructRefReturns
{
	ref Span<int> GetSpan();
	ref readonly ReadOnlySpan<char> PeekSpan();
	ref Span<T> GetSpan<T>();
	ref readonly ReadOnlySpan<T> PeekSpan<T>(int index);
	ref Span<int> Select(ref Span<int> first, ref Span<int> second);
	int GetCount();
}

/// <inheritdoc cref="IRefStructRefReturns" />
public abstract class RefStructRefReturnsBase
{
	public abstract ref Span<int> GetSpan();
	public virtual ref Span<int> Select(ref Span<int> span) => ref span;
	public virtual ref Span<T> Select<T>(ref Span<T> span) => ref span;
	protected abstract ref readonly ReadOnlySpan<T> PeekSpan<T>();
	public virtual int GetCount() => 1;

	public ref readonly ReadOnlySpan<T> CallPeekSpan<T>() => ref PeekSpan<T>();
}

/// <inheritdoc cref="IRefStructRefReturns" />
public delegate ref Span<int> RefStructRefReturnDelegate();

/// <inheritdoc cref="IRefStructRefReturns" />
public delegate ref readonly ReadOnlySpan<T> RefStructRefReturnDelegate<T>(int index);

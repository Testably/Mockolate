#if NET10_0_OR_GREATER
using System;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Members with a ref struct parameter that return a span by value. The ref-struct pipeline has to wrap the span
///     like every other span return, because a span cannot be a type argument of its setup (CS9244).
/// </summary>
public interface IRefStructSpanReturns
{
	Span<int> Get(Packet packet);
	ReadOnlySpan<char> Peek(scoped Packet packet, int count);
	Span<int> this[Packet key] { get; set; }
}

/// <inheritdoc cref="IRefStructSpanReturns" />
public abstract class RefStructSpanReturnsBase
{
	public virtual Span<int> Get(Packet packet) => new([packet.Id,]);
}
#endif

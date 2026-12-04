#if NET8_0_OR_GREATER
using System;
#endif

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Members with <see langword="scoped" /> parameters. The mock has to repeat the modifier, or it does not implement
///     or override them (CS8987) and the delegate mock cannot be created from its <c>Invoke</c> method (CS8986).
/// </summary>
public interface IScopedParameters
{
	ref int Select(scoped ref int value, ref int fallback);
	ref readonly int Peek(scoped in int value);
#if NET8_0_OR_GREATER
	Span<int> Fill(scoped ReadOnlySpan<int> source, Span<int> target);
	Span<int> this[scoped ReadOnlySpan<char> key] { get; }
#endif
#if NET10_0_OR_GREATER
	ref int Read(scoped Packet packet);
#endif
}

/// <inheritdoc cref="IScopedParameters" />
public abstract class ScopedParametersBase
{
	protected ScopedParametersBase(scoped ref int seed)
	{
		Seed = seed;
	}

	public int Seed { get; }

	public virtual ref int Select(scoped ref int value, ref int fallback) => ref fallback;
#if NET8_0_OR_GREATER
	public abstract Span<int> Fill(scoped ReadOnlySpan<int> source, Span<int> target);
#endif
}

#if NET8_0_OR_GREATER
/// <inheritdoc cref="IScopedParameters" />
public delegate Span<int> ScopedFiller(scoped ReadOnlySpan<int> source, Span<int> target);
#endif

#if NET8_0_OR_GREATER
using System;
using System.Diagnostics.CodeAnalysis;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Members with <c>[UnscopedRef]</c> parameters. The mock has to repeat the attribute, or the result of the wrapped
///     or base member, which may refer to the parameter, cannot leave the mock (CS9077, CS8347).
/// </summary>
public interface IUnscopedRefParameters
{
	Span<int> Get([UnscopedRef] ref int value);
	ref int Select([UnscopedRef] ref int value);
}

/// <inheritdoc cref="IUnscopedRefParameters" />
public abstract class UnscopedRefParametersBase
{
	public virtual Span<int> Get([UnscopedRef] ref int value) => new(ref value);
}

/// <inheritdoc cref="IUnscopedRefParameters" />
public delegate Span<int> UnscopedRefDelegate([UnscopedRef] ref int value);
#endif

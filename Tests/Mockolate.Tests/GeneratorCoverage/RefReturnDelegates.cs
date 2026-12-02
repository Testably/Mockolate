namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     A delegate that returns by reference, so the mock needs a location to return a reference to.
/// </summary>
public delegate ref int RefReturnDelegate(int index);

/// <inheritdoc cref="RefReturnDelegate" />
public delegate ref readonly string RefReadonlyReturnDelegate(in int index, ref string name, out long ticks);

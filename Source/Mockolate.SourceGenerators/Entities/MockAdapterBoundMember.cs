namespace Mockolate.SourceGenerators.Entities;

/// <summary>
///     The <paramref name="Method" /> of the mocked type that the adapted member <paramref name="Member" /> binds to its
///     hook: the member of the interface with the expected signature, or the method of a class that implements it.
/// </summary>
internal readonly record struct MockAdapterBoundMember(string Member, Method Method);

namespace Mockolate.SourceGenerators.Entities;

/// <summary>
///     An adapter of a mocked type: the type is or implements the adapted interface.
/// </summary>
/// <param name="Adapter">The adapter.</param>
/// <param name="Context">The context of the intercepting hooks, if any.</param>
/// <param name="Members">
///     The methods of the mock that are bound to the hooks of the adapted members: for an interface the members with
///     the expected signatures, for a class the methods that implement them, as the most derived overrides.
/// </param>
internal sealed record MockAdapterBinding(
	MockAdapter Adapter,
	string? Context,
	EquatableArray<MockAdapterBoundMember> Members)
{
	/// <summary>
	///     Whether the <paramref name="method" /> of the mocked type is bound to the adapted member <paramref name="name" />.
	/// </summary>
	/// <remarks>
	///     Only the method with the expected signature is bound, so another overload with the same name is mocked like
	///     any other member.
	/// </remarks>
	internal bool IsMember(Method method, string name)
		=> Members.Any(member =>
			string.Equals(member.Member, name, StringComparison.Ordinal) && Method.EqualityComparer.Equals(member.Method, method));
}

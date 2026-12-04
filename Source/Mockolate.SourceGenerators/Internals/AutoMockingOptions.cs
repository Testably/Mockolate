using Mockolate.SourceGenerators.Entities;
using Type = Mockolate.SourceGenerators.Entities.Type;

namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     The namespaces of the <c>MockolateAutoMockingExcludedNamespaces</c> and
///     <c>MockolateAutoMockingIncludedNamespaces</c> build properties.
/// </summary>
/// <remarks>
///     Interfaces in the framework namespaces (<c>System</c>, <c>Microsoft</c>, <c>Windows</c>, except the
///     <see cref="BuiltInIncludedNamespaces" />) and in the excluded namespaces get no auto-mock, unless their namespace
///     is included. A namespace also stands for its nested namespaces.
/// </remarks>
internal sealed record AutoMockingOptions(
	EquatableArray<string> ExcludedNamespaces,
	EquatableArray<string> IncludedNamespaces)
{
	/// <summary>
	///     The namespaces in <c>System</c>, <c>Microsoft</c> or <c>Windows</c> that Mockolate does not treat as framework
	///     namespaces, so that their interfaces are auto-mocked like those of any other namespace.
	/// </summary>
	/// <remarks>
	///     <c>System.IO.Abstractions</c> holds the file system interfaces of Testably.Abstractions and
	///     TestableIO.System.IO.Abstractions. As for any other namespace, the excluded namespaces of the project keep the
	///     generator from discovering mocks in them, and the included namespaces of the project win over the excluded ones.
	/// </remarks>
	internal static readonly string[] BuiltInIncludedNamespaces = ["System.IO.Abstractions",];

	/// <summary>
	///     Whether an un-configured member returning the <paramref name="type" /> can return an auto-mock.
	/// </summary>
	public bool CanReturnAutoMock(Type type)
		=> type.IsAutoMockable && IsAllowed(type.IsInFrameworkNamespace ? type.Namespace : null);

	/// <summary>
	///     Whether the <paramref name="mock" /> can be returned as an auto-mock.
	/// </summary>
	/// <remarks>
	///     The excluded namespaces only keep the generator from discovering mocks, so a mock that the project creates
	///     with <c>CreateMock</c> is still used.
	/// </remarks>
	public bool CanReturnAutoMock(MockClass mock)
		=> mock.IsAutoMockable && IsAllowed(mock.FrameworkNamespace);

	/// <summary>
	///     Whether the generator may discover a mock for auto-mocking of an interface in the <paramref name="namespace" />.
	/// </summary>
	public bool CanDiscover(string @namespace, bool isFrameworkNamespace)
		=> ((!isFrameworkNamespace || IsBuiltIn(@namespace)) && !Contains(ExcludedNamespaces, @namespace)) ||
		   Contains(IncludedNamespaces, @namespace);

	private bool IsAllowed(string? frameworkNamespace)
		=> frameworkNamespace is null || IsBuiltIn(frameworkNamespace) ||
		   Contains(IncludedNamespaces, frameworkNamespace);

	/// <summary>
	///     Whether the <paramref name="namespace" /> is one of the <see cref="BuiltInIncludedNamespaces" /> or nested in one.
	/// </summary>
	internal static bool IsBuiltIn(string @namespace)
		=> Contains(BuiltInIncludedNamespaces, @namespace);

	private static bool Contains(IEnumerable<string> namespaces, string @namespace)
		=> namespaces.Any(item => string.Equals(@namespace, item, StringComparison.Ordinal) ||
		                          @namespace.StartsWith(item + ".", StringComparison.Ordinal));
}

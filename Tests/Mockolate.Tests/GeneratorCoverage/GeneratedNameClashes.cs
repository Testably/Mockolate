namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Members named like the members that the generator declares in a mock class: the member count, the registry and
///     its factories, the member ids (<c>Overloaded_2</c> equals the suffixed id of the second overload) and the
///     storage of the ref returns, whose names would repeat for the overloads. The generic method <c>Mock</c> hides
///     the <c>Mock</c> accessor, which is therefore named <c>Mockolate_Mock</c>.
/// </summary>
public interface IGeneratedNameClashes
{
	int MemberCount { get; }
	int CreateInteractions { get; }
	int MockRegistry { get; }
	int MockolateCreateRegistryFromBehavior { get; }
	int MemberId_Overloaded { get; }
	int PropertyAccess_MemberCount_Get { get; }
	int Overloaded(int value);
	int Overloaded(string value);
	int Overloaded_2();
	ref int GetByRef(int key);
	ref int GetByRef(string key);
	T Mock<T>();
}

/// <summary>
///     Members that a mock cannot override, but that share their names with the members of the mock class.
/// </summary>
public class GeneratedNameClashesBase
{
#pragma warning disable CA1051 // Do not declare visible instance fields
	public int MemberCount = 1;
#pragma warning restore CA1051
#pragma warning disable CA1822 // Mark members as static
	public int MockRegistry => 2;
	public static int MockRegistryProvider => 3;
	public int Mock => 4;
	public int CreateInteractions() => 5;
#pragma warning restore CA1822

#pragma warning disable CA1034 // Nested types should not be visible
	public class MockolateCreateRegistryFromBehavior;
#pragma warning restore CA1034
}

/// <summary>
///     Inherits the names of <see cref="GeneratedNameClashesBase" />, and has a member named like the property through
///     which the setup callback of <c>CreateMock</c> reaches the protected members.
/// </summary>
public class GeneratedNameClashes : GeneratedNameClashesBase
{
	public virtual int Protected => GetProtected();
	protected virtual int GetProtected() => 6;
}

public interface IHasChild
{
	int Child();
}

/// <summary>
///     Inherits a member with its own name, so that the mock class cannot be named after it (CS0542). It is only
///     reachable through <see cref="IGeneratedNameClashRoot" />, so it is mocked for auto-mocking alone.
/// </summary>
#pragma warning disable CA1715 // Identifiers should have correct prefix
public interface Child : IHasChild;
#pragma warning restore CA1715

public interface IGeneratedNameClashRoot
{
	Child GetChild();
}

public class Node
{
	public virtual Node? Parent { get; set; }
}

/// <summary>
///     Inherits a virtual member with its own name, so that the mock class cannot be named after it (CS0542).
/// </summary>
public class Parent : Node;

#if NET10_0_OR_GREATER
/// <summary>
///     A static member named like the provider of the registry for the static members.
/// </summary>
public interface IStaticGeneratedNameClashes
{
	static abstract int MockRegistryProvider { get; }
}
#endif

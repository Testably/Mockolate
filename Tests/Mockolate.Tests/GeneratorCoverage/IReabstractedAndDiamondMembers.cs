#if !NETFRAMEWORK
using System;

namespace Mockolate.Tests.GeneratorCoverage;

public interface IDefaultImplementedMembers
{
	int GetValue() => 1;
	string Name { get => "default"; set { } }
	int this[int index] => index;
	event EventHandler? Changed { add { } remove { } }
	protected int GetProtectedValue() => 1;
	internal int GetInternalValue() => 1;
}

/// <summary>
///     Declares every member of <see cref="IDefaultImplementedMembers" /> abstract again, so the mock must implement
///     them without a default implementation to call.
/// </summary>
public interface IReabstractedMembers : IDefaultImplementedMembers
{
	abstract int IDefaultImplementedMembers.GetValue();
	abstract string IDefaultImplementedMembers.Name { get; set; }
	abstract int IDefaultImplementedMembers.this[int index] { get; }
	abstract event EventHandler? IDefaultImplementedMembers.Changed;
	abstract int IDefaultImplementedMembers.GetProtectedValue();
	abstract int IDefaultImplementedMembers.GetInternalValue();
}

public interface IDiamondLeft : IDefaultImplementedMembers
{
	int IDefaultImplementedMembers.GetValue() => 2;
	string IDefaultImplementedMembers.Name { get => "left"; set { } }
	int IDefaultImplementedMembers.this[int index] => index * 2;
	event EventHandler? IDefaultImplementedMembers.Changed { add { } remove { } }
	int IDefaultImplementedMembers.GetProtectedValue() => 2;
	int IDefaultImplementedMembers.GetInternalValue() => 2;
}

public interface IDiamondRight : IDefaultImplementedMembers
{
	int IDefaultImplementedMembers.GetValue() => 3;
	string IDefaultImplementedMembers.Name { get => "right"; set { } }
	int IDefaultImplementedMembers.this[int index] => index * 3;
	event EventHandler? IDefaultImplementedMembers.Changed { add { } remove { } }
	int IDefaultImplementedMembers.GetProtectedValue() => 3;
	int IDefaultImplementedMembers.GetInternalValue() => 3;
}

/// <summary>
///     Inherits two default implementations of every member of <see cref="IDefaultImplementedMembers" />, so neither is
///     the most specific one and the mock must implement them.
/// </summary>
public interface IDiamondMembers : IDiamondLeft, IDiamondRight
{
}
#endif

using System;
using System.Collections;
using System.Collections.Generic;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Inherits members with the same signature from two base interfaces, so the generated mock implements the members of
///     the second one explicitly: methods and properties whose types convert to each other, events with different delegate
///     types, generic methods with different constraints, methods with optional parameters and indexers with the same and
///     with another type.
/// </summary>
public interface ISiblingMembersWithSameSignature : IFirstSibling, ISecondSibling
{
}

public interface IFirstSibling
{
	IEnumerable<int> All();
	string Name { get; }
	event Action Changed;
	IDisposable Open<T>();
	int Take(int amount, int row = 1);
	int this[int slot] { get; set; }
	int this[string slot] { get; }
}

public interface ISecondSibling
{
	IEnumerable All();
	object Name { get; }
	event EventHandler Changed;
	IDisposable Open<T>() where T : class;
	int Take(int amount, int row = 2);
	int this[int slot] { get; set; }
	string this[string slot] { get; }
}

/// <summary>
///     Has no member in common with <see cref="ISiblingMembersWithSameSignature" /> and is combined with it.
/// </summary>
public interface ISiblingMembersHost
{
	int Count();
}

public interface ISiblingMembersOfOneClass : IFirstClassSibling, ISecondClassSibling
{
}

public interface IFirstClassSibling
{
	int Get();
	int Size { get; }
	int Fixed();
}

public interface ISecondClassSibling
{
	int Get();
	int Size { get; }
	int Fixed();
}

/// <summary>
///     Implements the members of two interfaces with one member each, of which <c>Fixed</c> is not virtual.
/// </summary>
public class SiblingMembersImplementation : ISiblingMembersOfOneClass
{
	public virtual int Get() => 1;
	public virtual int Size => 1;
	public int Fixed() => 1;
}

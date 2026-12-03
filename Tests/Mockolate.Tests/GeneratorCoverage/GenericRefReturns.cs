using System;
using System.Collections.Generic;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Methods that return by reference a type that uses a type parameter of the method. The mock needs a location to
///     return a reference to, and a field of the mock class cannot name the type parameter of a method (CS0246).
/// </summary>
public interface IGenericRefReturns
{
	ref T Get<T>();
	ref T Get<T>(int index);
	ref TValue Get<TKey, TValue>(TKey key) where TKey : notnull;
	ref readonly T Peek<T>();
	ref List<T> GetList<T>();
	ref T[] GetArray<T>();
	ref T? GetOrDefault<T>();
	ref T GetStruct<T>() where T : struct;
	ref T? GetNullableStruct<T>() where T : struct;
	ref T GetClass<T>() where T : class;
	ref T? GetNullableClass<T>() where T : class;
	ref T GetUnmanaged<T>() where T : unmanaged;
	ref T GetNotNull<T>() where T : notnull;
	ref T GetNew<T>() where T : new();
	ref T GetException<T>() where T : Exception;
	ref T GetComparable<T>() where T : IComparable<T>;
	ref int GetCount();
}

/// <summary>
///     Combines the type parameter of the type, which a field of the mock class can name, with a type parameter of the
///     method, also when the method reuses the name of the type parameter of the type.
/// </summary>
public interface IGenericRefReturns<T>
{
	ref T Get();
	ref TOther Get<TOther>();
	ref KeyValuePair<T, TOther> GetPair<TOther>();
#pragma warning disable CS0693 // Type parameter has the same name as the type parameter from outer type
	ref T GetShadowed<T>();
#pragma warning restore CS0693
}

public abstract class GenericRefReturnsBase
{
	public abstract ref T Get<T>();
	public abstract ref readonly T Peek<T>();
	public virtual ref T GetVirtual<T>() => ref Storage<T>.Value;
	public virtual ref readonly T PeekVirtual<T>() => ref Storage<T>.Value;
	protected abstract ref T GetProtected<T>() where T : struct;

	public ref T CallGetProtected<T>() where T : struct => ref GetProtected<T>();

	public static class Storage<T>
	{
#pragma warning disable CA2211 // Non-constant fields should not be visible
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor
		[ThreadStatic] public static T Value;
#pragma warning restore CS8618
#pragma warning restore CA2211
	}
}

public abstract class GenericRefReturnsBase<T>
	where T : notnull
{
	public abstract ref T Get();
	public abstract ref TOther Get<TOther>();
	public abstract ref Dictionary<T, TOther> GetLookup<TOther>();
}

/// <summary>
///     A second interface for a mock that implements <see cref="IGenericRefReturns" /> as an additional interface.
/// </summary>
public interface IGenericRefReturnsSibling
{
	ref T Get<T>();
	ref readonly T PeekSibling<T>();
}

#if NET10_0_OR_GREATER
public interface IStaticGenericRefReturns
{
	static abstract ref T Get<T>();
	static abstract ref readonly T Peek<T>();
	static abstract ref T Get<T>(int index);
}

/// <summary>
///     A ref-struct parameter routes the method through the ref-struct pipeline, which has to return a reference too.
/// </summary>
public interface IGenericRefReturnsWithRefStructParameter
{
	ref T Get<T>(Packet packet);
	ref readonly T Peek<T>(Packet packet);
	ref int GetCount(Packet packet);
	ref readonly string PeekName(Packet packet);
}
#endif

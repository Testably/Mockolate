using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mockolate.Internals;

/// <summary>
///     The type arguments of a call of a generic method, created once per closed method, so that recording a call
///     does not allocate them.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class TypeArguments
{
	/// <summary>
	///     The read-only list of the type argument <typeparamref name="T1" />.
	/// </summary>
	public static IReadOnlyList<Type> Of<T1>()
		=> Holder<T1>.Value;

	/// <summary>
	///     The read-only list of the type arguments <typeparamref name="T1" /> and <typeparamref name="T2" />.
	/// </summary>
	public static IReadOnlyList<Type> Of<T1, T2>()
		=> Holder<T1, T2>.Value;

	/// <summary>
	///     The read-only list of the type arguments <typeparamref name="T1" />, <typeparamref name="T2" /> and
	///     <typeparamref name="T3" />.
	/// </summary>
	public static IReadOnlyList<Type> Of<T1, T2, T3>()
		=> Holder<T1, T2, T3>.Value;

	/// <summary>
	///     The read-only list of the type arguments <typeparamref name="T1" />, <typeparamref name="T2" />,
	///     <typeparamref name="T3" /> and <typeparamref name="T4" />.
	/// </summary>
	public static IReadOnlyList<Type> Of<T1, T2, T3, T4>()
		=> Holder<T1, T2, T3, T4>.Value;

	private static class Holder<T1>
	{
		internal static readonly IReadOnlyList<Type> Value = Array.AsReadOnly(new[] { typeof(T1), });
	}

	private static class Holder<T1, T2>
	{
		internal static readonly IReadOnlyList<Type> Value = Array.AsReadOnly(new[] { typeof(T1), typeof(T2), });
	}

	private static class Holder<T1, T2, T3>
	{
		internal static readonly IReadOnlyList<Type> Value =
			Array.AsReadOnly(new[] { typeof(T1), typeof(T2), typeof(T3), });
	}

	private static class Holder<T1, T2, T3, T4>
	{
		internal static readonly IReadOnlyList<Type> Value =
			Array.AsReadOnly(new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), });
	}
}

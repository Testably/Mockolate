using System;
using System.Collections.Generic;
using System.Diagnostics;
using Mockolate.Internals;

namespace Mockolate.Interactions;

/// <summary>
///     An invocation of a method without parameters.
/// </summary>
[DebuggerDisplay("{ToString()}")]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public class MethodInvocation(string name) : IMethodInteraction, IMethodInvocationParameters, IMethodInvocationTypeArguments
{
	/// <summary>
	///     The name of the method.
	/// </summary>
	public string Name { get; } = name;

	private readonly IReadOnlyList<Type> _typeArguments = Type.EmptyTypes;

	/// <summary>
	///     An invocation of a generic method, which records the <paramref name="typeArguments" /> of the call.
	/// </summary>
	/// <param name="name">The name of the method, followed by the type arguments, e.g. <c>global::Ns.IFoo.Write&lt;System.String&gt;</c>.</param>
	/// <param name="typeArguments">The type arguments of the called method, in the order of its type parameters.</param>
	public MethodInvocation(string name, IReadOnlyList<Type> typeArguments)
		: this(name)
	{
		_typeArguments = typeArguments ?? throw new ArgumentNullException(nameof(typeArguments));
	}

	IReadOnlyList<Type> IMethodInvocationTypeArguments.GetTypeArguments()
		=> _typeArguments;

	int IMethodInvocationParameters.ParameterCount => 0;

	object? IMethodInvocationParameters.GetParameterValueAt(int index)
		=> null;

	Type? IMethodInvocationParameters.GetParameterTypeAt(int index)
		=> null;

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"invoke method {ValueFormatter.FormatMethodName(Name)}()";
}

/// <summary>
///     An invocation of a method with a single <paramref name="parameter1" />.
/// </summary>
[DebuggerDisplay("{ToString()}")]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public class MethodInvocation<T1>(string name, T1 parameter1) : IMethodInteraction, IMethodInvocationParameters, IMethodInvocationTypeArguments
{
	/// <summary>
	///     The name of the method.
	/// </summary>
	public string Name { get; } = name;

	private readonly IReadOnlyList<Type> _typeArguments = Type.EmptyTypes;

	/// <summary>
	///     An invocation of a generic method, which records the <paramref name="typeArguments" /> of the call.
	/// </summary>
	/// <param name="name">The name of the method, followed by the type arguments, e.g. <c>global::Ns.IFoo.Write&lt;System.String&gt;</c>.</param>
	/// <param name="typeArguments">The type arguments of the called method, in the order of its type parameters.</param>
	/// <param name="parameter1">The single parameter value of the method.</param>
	public MethodInvocation(string name, IReadOnlyList<Type> typeArguments, T1 parameter1)
		: this(name, parameter1)
	{
		_typeArguments = typeArguments ?? throw new ArgumentNullException(nameof(typeArguments));
	}

	/// <summary>
	///     The single parameter value of the method.
	/// </summary>
	public T1 Parameter1 { get; } = parameter1;

	IReadOnlyList<Type> IMethodInvocationTypeArguments.GetTypeArguments()
		=> _typeArguments;

	int IMethodInvocationParameters.ParameterCount => 1;

	object? IMethodInvocationParameters.GetParameterValueAt(int index)
		=> index switch
		{
			0 => Parameter1,
			_ => null,
		};

	Type? IMethodInvocationParameters.GetParameterTypeAt(int index)
		=> index switch
		{
			0 => typeof(T1),
			_ => null,
		};

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"invoke method {ValueFormatter.FormatMethodName(Name)}({ValueFormatter.Format(Parameter1)})";
}

/// <summary>
///     An invocation of a method with two parameters <paramref name="parameter1" /> and <paramref name="parameter2" />.
/// </summary>
[DebuggerDisplay("{ToString()}")]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public class MethodInvocation<T1, T2>(string name, T1 parameter1, T2 parameter2)
	: IMethodInteraction, IMethodInvocationParameters, IMethodInvocationTypeArguments
{
	/// <summary>
	///     The name of the method.
	/// </summary>
	public string Name { get; } = name;

	private readonly IReadOnlyList<Type> _typeArguments = Type.EmptyTypes;

	/// <summary>
	///     An invocation of a generic method, which records the <paramref name="typeArguments" /> of the call.
	/// </summary>
	/// <param name="name">The name of the method, followed by the type arguments, e.g. <c>global::Ns.IFoo.Write&lt;System.String&gt;</c>.</param>
	/// <param name="typeArguments">The type arguments of the called method, in the order of its type parameters.</param>
	/// <param name="parameter1">The first parameter value of the method.</param>
	/// <param name="parameter2">The second parameter value of the method.</param>
	public MethodInvocation(string name, IReadOnlyList<Type> typeArguments, T1 parameter1, T2 parameter2)
		: this(name, parameter1, parameter2)
	{
		_typeArguments = typeArguments ?? throw new ArgumentNullException(nameof(typeArguments));
	}

	/// <summary>
	///     The first parameter value of the method.
	/// </summary>
	public T1 Parameter1 { get; } = parameter1;

	/// <summary>
	///     The second parameter value of the method.
	/// </summary>
	public T2 Parameter2 { get; } = parameter2;

	IReadOnlyList<Type> IMethodInvocationTypeArguments.GetTypeArguments()
		=> _typeArguments;

	int IMethodInvocationParameters.ParameterCount => 2;

	object? IMethodInvocationParameters.GetParameterValueAt(int index)
		=> index switch
		{
			0 => Parameter1,
			1 => Parameter2,
			_ => null,
		};

	Type? IMethodInvocationParameters.GetParameterTypeAt(int index)
		=> index switch
		{
			0 => typeof(T1),
			1 => typeof(T2),
			_ => null,
		};

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"invoke method {ValueFormatter.FormatMethodName(Name)}({ValueFormatter.Format(Parameter1)}, {ValueFormatter.Format(Parameter2)})";
}

/// <summary>
///     An invocation of a method with three parameters <paramref name="parameter1" />, <paramref name="parameter2" /> and
///     <paramref name="parameter3" />.
/// </summary>
[DebuggerDisplay("{ToString()}")]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public class MethodInvocation<T1, T2, T3>(string name, T1 parameter1, T2 parameter2, T3 parameter3)
	: IMethodInteraction, IMethodInvocationParameters, IMethodInvocationTypeArguments
{
	/// <summary>
	///     The name of the method.
	/// </summary>
	public string Name { get; } = name;

	private readonly IReadOnlyList<Type> _typeArguments = Type.EmptyTypes;

	/// <summary>
	///     An invocation of a generic method, which records the <paramref name="typeArguments" /> of the call.
	/// </summary>
	/// <param name="name">The name of the method, followed by the type arguments, e.g. <c>global::Ns.IFoo.Write&lt;System.String&gt;</c>.</param>
	/// <param name="typeArguments">The type arguments of the called method, in the order of its type parameters.</param>
	/// <param name="parameter1">The first parameter value of the method.</param>
	/// <param name="parameter2">The second parameter value of the method.</param>
	/// <param name="parameter3">The third parameter value of the method.</param>
	public MethodInvocation(string name, IReadOnlyList<Type> typeArguments, T1 parameter1, T2 parameter2, T3 parameter3)
		: this(name, parameter1, parameter2, parameter3)
	{
		_typeArguments = typeArguments ?? throw new ArgumentNullException(nameof(typeArguments));
	}

	/// <summary>
	///     The first parameter value of the method.
	/// </summary>
	public T1 Parameter1 { get; } = parameter1;

	/// <summary>
	///     The second parameter value of the method.
	/// </summary>
	public T2 Parameter2 { get; } = parameter2;

	/// <summary>
	///     The third parameter value of the method.
	/// </summary>
	public T3 Parameter3 { get; } = parameter3;

	IReadOnlyList<Type> IMethodInvocationTypeArguments.GetTypeArguments()
		=> _typeArguments;

	int IMethodInvocationParameters.ParameterCount => 3;

	object? IMethodInvocationParameters.GetParameterValueAt(int index)
		=> index switch
		{
			0 => Parameter1,
			1 => Parameter2,
			2 => Parameter3,
			_ => null,
		};

	Type? IMethodInvocationParameters.GetParameterTypeAt(int index)
		=> index switch
		{
			0 => typeof(T1),
			1 => typeof(T2),
			2 => typeof(T3),
			_ => null,
		};

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"invoke method {ValueFormatter.FormatMethodName(Name)}({ValueFormatter.Format(Parameter1)}, {ValueFormatter.Format(Parameter2)}, {ValueFormatter.Format(Parameter3)})";
}

/// <summary>
///     An invocation of a method with four parameters <paramref name="parameter1" />, <paramref name="parameter2" />,
///     <paramref name="parameter3" /> and <paramref name="parameter4" />.
/// </summary>
[DebuggerDisplay("{ToString()}")]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public class MethodInvocation<T1, T2, T3, T4>(string name, T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4)
	: IMethodInteraction, IMethodInvocationParameters, IMethodInvocationTypeArguments
{
	/// <summary>
	///     The name of the method.
	/// </summary>
	public string Name { get; } = name;

	private readonly IReadOnlyList<Type> _typeArguments = Type.EmptyTypes;

	/// <summary>
	///     An invocation of a generic method, which records the <paramref name="typeArguments" /> of the call.
	/// </summary>
	/// <param name="name">The name of the method, followed by the type arguments, e.g. <c>global::Ns.IFoo.Write&lt;System.String&gt;</c>.</param>
	/// <param name="typeArguments">The type arguments of the called method, in the order of its type parameters.</param>
	/// <param name="parameter1">The first parameter value of the method.</param>
	/// <param name="parameter2">The second parameter value of the method.</param>
	/// <param name="parameter3">The third parameter value of the method.</param>
	/// <param name="parameter4">The fourth parameter value of the method.</param>
	public MethodInvocation(string name, IReadOnlyList<Type> typeArguments, T1 parameter1, T2 parameter2, T3 parameter3, T4 parameter4)
		: this(name, parameter1, parameter2, parameter3, parameter4)
	{
		_typeArguments = typeArguments ?? throw new ArgumentNullException(nameof(typeArguments));
	}

	/// <summary>
	///     The first parameter value of the method.
	/// </summary>
	public T1 Parameter1 { get; } = parameter1;

	/// <summary>
	///     The second parameter value of the method.
	/// </summary>
	public T2 Parameter2 { get; } = parameter2;

	/// <summary>
	///     The third parameter value of the method.
	/// </summary>
	public T3 Parameter3 { get; } = parameter3;

	/// <summary>
	///     The fourth parameter value of the method.
	/// </summary>
	public T4 Parameter4 { get; } = parameter4;

	IReadOnlyList<Type> IMethodInvocationTypeArguments.GetTypeArguments()
		=> _typeArguments;

	int IMethodInvocationParameters.ParameterCount => 4;

	object? IMethodInvocationParameters.GetParameterValueAt(int index)
		=> index switch
		{
			0 => Parameter1,
			1 => Parameter2,
			2 => Parameter3,
			3 => Parameter4,
			_ => null,
		};

	Type? IMethodInvocationParameters.GetParameterTypeAt(int index)
		=> index switch
		{
			0 => typeof(T1),
			1 => typeof(T2),
			2 => typeof(T3),
			3 => typeof(T4),
			_ => null,
		};

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"invoke method {ValueFormatter.FormatMethodName(Name)}({ValueFormatter.Format(Parameter1)}, {ValueFormatter.Format(Parameter2)}, {ValueFormatter.Format(Parameter3)}, {ValueFormatter.Format(Parameter4)})";
}

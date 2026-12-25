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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Mockolate.Interactions;
using Mockolate.Parameters;
using Mockolate.Setup;

namespace Mockolate.Internals;

/// <summary>
///     Recognizes the recorded calls of a generic method for any type argument.
/// </summary>
/// <remarks>
///     The name of the open method marks each type parameter with a comma, e.g. <c>Ns.IFoo.Send&lt;,&gt;</c> for two
///     type parameters. A call is recorded with the type arguments in their place, e.g.
///     <c>Ns.IFoo.Send&lt;System.String, System.Int32&gt;</c>, and with the type arguments themselves
///     (<see cref="IMethodInvocationTypeArguments.GetTypeArguments()" />). Its name therefore starts with the name of the open
///     method up to the last <c>&lt;</c>, as the type arguments of a generic containing type precede it, and it has as
///     many type arguments as the open method has type parameters.
///     <para />
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class GenericMethodInvocations
{
	/// <summary>
	///     Checks whether <paramref name="interaction" /> is a call of the open generic method
	///     <paramref name="genericMethodName" /> with <paramref name="parameterCount" /> parameters, and of the overload that
	///     <paramref name="isCallOf" /> recognizes, when other overloads have the same name and as many type parameters
	///     and parameters.
	/// </summary>
	public static bool TryGetInvocation(IInteraction interaction, string genericMethodName, int parameterCount,
		Func<IMethodInvocationParameters, bool>? isCallOf, out IMethodInvocationParameters invocation)
	{
		if (interaction is IMethodInteraction method and IMethodInvocationParameters parameters &&
		    IsCallOf(method, genericMethodName) && parameters.ParameterCount == parameterCount &&
		    (isCallOf is null || isCallOf(parameters)))
		{
			invocation = parameters;
			return true;
		}

		invocation = null!;
		return false;
	}

	private static bool IsCallOf(IMethodInteraction method, string genericMethodName)
	{
		int prefixLength = genericMethodName.AsSpan().LastIndexOf('<') + 1;
		string name = method.Name;
		return name.Length > prefixLength &&
		       string.CompareOrdinal(name, 0, genericMethodName, 0, prefixLength) == 0 &&
		       method.GetTypeArguments().Count == genericMethodName.Length - prefixLength;
	}

	/// <summary>
	///     Checks whether the parameter at the zero-based <paramref name="parameterIndex" /> has the type of the type
	///     argument at the zero-based <paramref name="typeArgumentIndex" /> of the called generic method.
	/// </summary>
	/// <param name="invocation">The invocation of the generic method.</param>
	/// <param name="parameterIndex">The zero-based index of the parameter.</param>
	/// <param name="typeArgumentIndex">The zero-based index of the type argument.</param>
	/// <param name="isNullable">Whether the parameter is a <see cref="Nullable{T}" /> of the type argument.</param>
	public static bool IsTypeArgument(IMethodInvocationParameters invocation, int parameterIndex, int typeArgumentIndex,
		bool isNullable = false)
	{
		if (invocation is not IMethodInvocationTypeArguments method ||
		    invocation.GetParameterTypeAt(parameterIndex) is not { } type)
		{
			return false;
		}

		if (isNullable)
		{
			type = Nullable.GetUnderlyingType(type);
			if (type is null)
			{
				return false;
			}
		}

		IReadOnlyList<Type> typeArguments = method.GetTypeArguments();
		return typeArgumentIndex >= 0 && typeArgumentIndex < typeArguments.Count &&
		       typeArguments[typeArgumentIndex] == type;
	}

	/// <summary>
	///     Gets the argument at the zero-based <paramref name="index" /> as <typeparamref name="T" />.
	/// </summary>
	/// <returns>
	///     <see langword="false" /> when the argument is no <typeparamref name="T" />.
	/// </returns>
	public static bool TryGetValue<T>(IMethodInvocationParameters invocation, int index, out T value)
	{
		object? argument = invocation.GetParameterValueAt(index);
		if (argument is T typed)
		{
			value = typed;
			return true;
		}

		value = default!;
		return argument is null && default(T) is null;
	}

	/// <summary>
	///     Checks whether the argument at the zero-based <paramref name="index" /> matches <paramref name="match" />.
	/// </summary>
	/// <remarks>
	///     A <see cref="TypeArgumentParameterMatch" /> also checks the type that the parameter has in the call.
	/// </remarks>
	public static bool Matches<T>(IParameterMatch<T> match, IMethodInvocationParameters invocation, int index)
		=> MatchesType(match, invocation, index) && TryGetValue(invocation, index, out T value) && match.Matches(value);

	/// <summary>
	///     Checks whether <paramref name="match" /> matches the type that the parameter at the zero-based
	///     <paramref name="index" /> has in the call, which only a <see cref="TypeArgumentParameterMatch" /> restricts.
	/// </summary>
	public static bool MatchesType<T>(IParameterMatch<T> match, IMethodInvocationParameters invocation, int index)
		=> match is not TypeArgumentParameterMatch typeArgumentMatch ||
		   typeArgumentMatch.MatchesType(invocation, index);

	/// <summary>
	///     Checks whether <paramref name="match" /> matches a call in which the parameter has the type
	///     <paramref name="parameterType" />, which depends on a type argument as <paramref name="dependency" /> tells and
	///     which only a <see cref="TypeArgumentParameterMatch" /> restricts.
	/// </summary>
	public static bool MatchesType<T>(IParameterMatch<T> match, Type parameterType, ParameterTypeDependency dependency)
		=> match is not TypeArgumentParameterMatch typeArgumentMatch ||
		   typeArgumentMatch.MatchesType(parameterType, dependency);

	/// <summary>
	///     Checks whether the matcher of <paramref name="setup" /> for the parameter at the zero-based
	///     <paramref name="index" /> matches a call in which the parameter has the type <paramref name="parameterType" />,
	///     which depends on a type argument as <paramref name="dependency" /> tells.
	/// </summary>
	public static bool MatchesParameterType(MethodSetup setup, int index, Type parameterType,
		ParameterTypeDependency dependency)
		=> setup is not IGenericMethodParameterTypes parameterTypes ||
		   parameterTypes.MatchesParameterType(index, parameterType, dependency);

	/// <summary>
	///     Checks whether the arguments match <paramref name="parameters" />, e.g. <see cref="Match.AnyParameters()" />.
	/// </summary>
	public static bool Matches(IParameters parameters, IMethodInvocationParameters invocation,
		params string[] parameterNames)
	{
		switch (parameters)
		{
			case IParametersMatch match:
			{
				object?[] values = new object?[parameterNames.Length];
				for (int i = 0; i < values.Length; i++)
				{
					values[i] = invocation.GetParameterValueAt(i);
				}

				return match.Matches(values);
			}
			case INamedParametersMatch match:
			{
				(string, object?)[] values = new (string, object?)[parameterNames.Length];
				for (int i = 0; i < values.Length; i++)
				{
					values[i] = (parameterNames[i], invocation.GetParameterValueAt(i));
				}

				return match.Matches(values);
			}
			default:
				return true;
		}
	}
}

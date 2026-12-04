using System;
using System.ComponentModel;
using System.Diagnostics;
using Mockolate.Parameters;

namespace Mockolate.Internals;

/// <summary>
///     The matcher of a parameter whose type depends on a type argument, in a setup or verification of a generic method
///     for any type argument. The type of the matcher selects the type arguments of the calls it matches, and the
///     matcher then checks the value of the call.
/// </summary>
/// <remarks>
///     A call matches when the type that the parameter has in the call, e.g. <see cref="string" /> for a parameter
///     <c>T value</c> of a call <c>Write&lt;string&gt;(…)</c>, converts to the type of the matcher: it is the same type,
///     derives from it or implements it, or is boxed to it, so a matcher of <see langword="object" /> matches every type
///     argument. When the parameter type only partly depends on a type argument, e.g. <c>IRequest&lt;T&gt;</c> or
///     <c>T?</c> of a value type <c>T</c>, a call also matches when the type of the matcher is the underlying type of
///     that nullable value type, or implements or derives from the parameter type exactly, e.g. a matcher of
///     <c>Ping : IRequest&lt;int&gt;</c> matches the calls with <c>IRequest&lt;int&gt;</c> but not those with
///     <c>IRequest&lt;object&gt;</c>. When the parameter does not depend on a type argument in the called overload,
///     only the value is checked.
///     <para />
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class TypeArgumentParameterMatch : IParameterMatch<object?>
{
	private readonly IParameter _parameter;
	private readonly ParameterTypeDependency _dependency;
	private readonly Func<IMethodInvocationParameters, ParameterTypeDependency>? _dependencyOf;
	private TypeCheck? _lastTypeCheck;

	private TypeArgumentParameterMatch(IParameter parameter, Type matcherType, ParameterTypeDependency dependency,
		Func<IMethodInvocationParameters, ParameterTypeDependency>? dependencyOf)
	{
		_parameter = parameter;
		MatcherType = matcherType;
		_dependency = dependency;
		_dependencyOf = dependencyOf;
	}

	/// <summary>
	///     The type of the matcher, which selects the type arguments of the calls it matches.
	/// </summary>
	public Type MatcherType { get; }

	/// <inheritdoc cref="IParameterMatch{T}.Matches(T)" />
	public bool Matches(object? value)
		=> _parameter.Matches(value);

	/// <inheritdoc cref="IParameterMatch{T}.InvokeCallbacks(T)" />
	public void InvokeCallbacks(object? value)
		=> _parameter.InvokeCallbacks(value);

	/// <summary>
	///     Creates the matcher from a <paramref name="parameter" /> of the type <typeparamref name="T" />, or from
	///     <see langword="null" />, which matches a <see langword="null" /> argument of the type <typeparamref name="T" />.
	/// </summary>
	/// <param name="parameter">The matcher, or <see langword="null" />.</param>
	/// <param name="dependency">How the type of the parameter depends on a type argument in a recorded call.</param>
	/// <param name="dependencyOf">
	///     Tells, for the setups and verifications of overloads that differ in it, how the type of the parameter depends
	///     on a type argument in a recorded call; <see langword="null" /> when it is always <paramref name="dependency" />.
	/// </param>
	public static TypeArgumentParameterMatch Create<T>(IParameter<T>? parameter, ParameterTypeDependency dependency,
		Func<IMethodInvocationParameters, ParameterTypeDependency>? dependencyOf = null)
		=> new(parameter ?? Matchers.IsNull<T>(), typeof(T), dependency, dependencyOf);

	/// <summary>
	///     Creates the matcher from a <paramref name="parameter" /> whose type is the type argument of the
	///     <see cref="IParameter{T}" /> it implements, or <see langword="object" /> when it implements none or several,
	///     or from <see langword="null" />, which matches a <see langword="null" /> argument of any type argument.
	/// </summary>
	/// <param name="parameter">The matcher, or <see langword="null" />.</param>
	/// <param name="dependency">How the type of the parameter depends on a type argument in a recorded call.</param>
	/// <param name="dependencyOf">
	///     Tells, for the setups and verifications of overloads that differ in it, how the type of the parameter depends
	///     on a type argument in a recorded call; <see langword="null" /> when it is always <paramref name="dependency" />.
	/// </param>
	public static TypeArgumentParameterMatch Create(IParameter? parameter, ParameterTypeDependency dependency,
		Func<IMethodInvocationParameters, ParameterTypeDependency>? dependencyOf = null)
		=> parameter is null
			? new TypeArgumentParameterMatch(Matchers.IsNull<object?>(), typeof(object), dependency, dependencyOf)
			: new TypeArgumentParameterMatch(parameter, GetMatcherType(parameter), dependency, dependencyOf);

	/// <summary>
	///     Checks whether the recorded call <paramref name="invocation" />, whose parameter at the zero-based
	///     <paramref name="index" /> this matcher matches, has the type arguments that the type of the matcher selects.
	/// </summary>
	public bool MatchesType(IMethodInvocationParameters invocation, int index)
		=> MatchesType(invocation.GetParameterTypeAt(index), _dependencyOf?.Invoke(invocation) ?? _dependency);

	/// <summary>
	///     Checks whether a call whose parameter has the type <paramref name="parameterType" /> has the type arguments
	///     that the type of the matcher selects.
	/// </summary>
	/// <param name="parameterType">The type of the parameter in the call, or <see langword="null" /> when it is unknown, which matches.</param>
	/// <param name="dependency">How the type of the parameter depends on a type argument in the called overload.</param>
	public bool MatchesType(Type? parameterType, ParameterTypeDependency dependency)
	{
		if (parameterType is null || dependency == ParameterTypeDependency.Independent ||
		    MatcherType == typeof(object))
		{
			return true;
		}

		TypeCheck? lastTypeCheck = _lastTypeCheck;
		if (lastTypeCheck is not null && lastTypeCheck.ParameterType == parameterType &&
		    lastTypeCheck.Dependency == dependency)
		{
			return lastTypeCheck.Result;
		}

		bool result = IsImplicitlyConvertible(parameterType, MatcherType) ||
		              (dependency == ParameterTypeDependency.PartlyDependent &&
		               (Nullable.GetUnderlyingType(parameterType) == MatcherType ||
		                IsBaseTypeOrInterface(parameterType, MatcherType)));
		_lastTypeCheck = new TypeCheck(parameterType, dependency, result);
		return result;
	}

	/// <inheritdoc cref="object.ToString()" />
	public override string? ToString()
		=> _parameter.ToString();

	/// <summary>
	///     An identity, reference (also a variant one), boxing or nullable conversion.
	/// </summary>
	private static bool IsImplicitlyConvertible(Type from, Type to)
		=> to.IsAssignableFrom(from) ||
		   (!to.IsValueType && Nullable.GetUnderlyingType(from) is { } underlyingType &&
		    to.IsAssignableFrom(underlyingType));

	/// <summary>
	///     Whether <paramref name="baseType" /> is <paramref name="type" />, one of its base types or one of its
	///     interfaces, without a variant conversion, so that the type arguments of <paramref name="baseType" /> follow
	///     from <paramref name="type" />.
	/// </summary>
	private static bool IsBaseTypeOrInterface(Type baseType, Type type)
	{
		if (baseType.IsInterface)
		{
			return Array.IndexOf(type.GetInterfaces(), baseType) >= 0;
		}

		for (Type? current = type; current is not null; current = current.BaseType)
		{
			if (current == baseType)
			{
				return true;
			}
		}

		return false;
	}

	private static Type GetMatcherType(IParameter parameter)
	{
		Type? matcherType = null;
		foreach (Type @interface in parameter.GetType().GetInterfaces())
		{
			if (@interface.IsGenericType && @interface.GetGenericTypeDefinition() == typeof(IParameter<>))
			{
				Type typeArgument = @interface.GetGenericArguments()[0];
				if (matcherType is not null && matcherType != typeArgument)
				{
					return typeof(object);
				}

				matcherType = typeArgument;
			}
		}

		return matcherType ?? typeof(object);
	}

	/// <summary>
	///     The result of the last check of a parameter type, as a matcher mostly sees calls of the same type arguments.
	/// </summary>
	private sealed class TypeCheck(Type parameterType, ParameterTypeDependency dependency, bool result)
	{
		public Type ParameterType { get; } = parameterType;
		public ParameterTypeDependency Dependency { get; } = dependency;
		public bool Result { get; } = result;
	}
}

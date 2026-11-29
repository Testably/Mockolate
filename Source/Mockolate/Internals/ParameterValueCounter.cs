using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;

namespace Mockolate.Internals;

/// <summary>
///     Counts the values of an <see cref="IParameterValueProvider" />, one test case for each, when the test framework
///     integrations create the test cases.
/// </summary>
/// <remarks>
///     It is public only for <c>IParameterValueProvider.CountValues</c> and the code that the source generator emits.
/// </remarks>
#if !DEBUG
[DebuggerNonUserCode]
#endif
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ParameterValueCounter
{
	/// <summary>
	///     The number of values that the <paramref name="provider" /> provides for the <paramref name="parameter" />,
	///     <see langword="null" /> when it provides one value, or <c>0</c> when they cannot be counted yet.
	/// </summary>
	/// <remarks>
	///     A provider whose <see cref="ProvidesValuesForAttribute" /> declares no collection that the parameter cannot take
	///     provides one value without being called. Otherwise, the provider is called and the value is discarded; a
	///     <see langword="null" /> value cannot be counted, because the collection may not exist yet, e.g. before a one-time
	///     setup.
	/// </remarks>
	public static int? CountValues(IParameterValueProvider provider, ParameterInfo parameter)
	{
		if (!MayProvideCollection(provider, parameter))
		{
			return null;
		}

		return provider.ProvideValue(parameter) is { } value ? Count(value, parameter) : 0;
	}

	/// <summary>
	///     The number of elements of the <paramref name="value" />, or <see langword="null" /> when it is no collection
	///     that the <paramref name="parameter" /> cannot take.
	/// </summary>
	public static int? Count(object? value, ParameterInfo parameter)
	{
		if (value is not IEnumerable elements || parameter.ParameterType.IsInstanceOfType(value))
		{
			return null;
		}

		int count = 0;
		foreach (object? _ in elements)
		{
			count++;
		}

		return count;
	}

	/// <summary>
	///     Whether a value of the <paramref name="valueType" /> may be a collection that the <paramref name="parameter" />
	///     cannot take: the parameter cannot take every value of the type, and the type is a collection or a type that a
	///     collection can derive from.
	/// </summary>
	public static bool MayBeCollection(Type valueType, ParameterInfo parameter)
	{
		if (CanTake(parameter.ParameterType, valueType))
		{
			return false;
		}

		// A nullable collection struct, such as an ImmutableArray<int>?, is boxed as the collection.
		Type type = Nullable.GetUnderlyingType(valueType) ?? valueType;
		return typeof(IEnumerable).IsAssignableFrom(type) || !(type.IsValueType || type.IsSealed);
	}

	/// <summary>
	///     Whether the <paramref name="provider" /> may return a collection that the <paramref name="parameter" /> cannot
	///     take: it declares no types with <see cref="ProvidesValuesForAttribute" />, or one of them is such a collection.
	/// </summary>
	private static bool MayProvideCollection(IParameterValueProvider provider, ParameterInfo parameter)
	{
		object[] attributes = provider.GetType().GetCustomAttributes(typeof(ProvidesValuesForAttribute), true);
		if (attributes.Length == 0 || ((ProvidesValuesForAttribute)attributes[0]).Types is not { Length: > 0, } types)
		{
			return true;
		}

		return Array.Exists(types, type => type is not null &&
		                                   typeof(IEnumerable).IsAssignableFrom(type) &&
		                                   !CanTake(parameter.ParameterType, type));
	}

	/// <summary>
	///     Whether the <paramref name="parameterType" /> can take a value of the <paramref name="type" />. A generic type
	///     definition such as <c>List&lt;&gt;</c> stands for its constructed types, so it fits <see langword="object" /> and
	///     a constructed type of itself or of one of its base classes, but not of an interface, whose lookup trimming
	///     does not support.
	/// </summary>
	private static bool CanTake(Type parameterType, Type type)
	{
		if (!type.IsGenericTypeDefinition)
		{
			return parameterType.IsAssignableFrom(type);
		}

		if (parameterType == typeof(object))
		{
			return true;
		}

		if (!parameterType.IsGenericType)
		{
			return false;
		}

		Type definition = parameterType.GetGenericTypeDefinition();
		for (Type? candidate = type; candidate is not null; candidate = candidate.BaseType)
		{
			if (candidate.IsGenericType && candidate.GetGenericTypeDefinition() == definition)
			{
				return true;
			}
		}

		return false;
	}
}

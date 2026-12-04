using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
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
[Experimental(ExperimentalDiagnostics.ParameterValueProviders,
	UrlFormat = ExperimentalDiagnostics.ParameterValueProvidersUrl)]
public static class ParameterValueCounter
{
	/// <summary>
	///     The number of values that the <paramref name="provider" /> provides for the parameter of the
	///     <paramref name="context" />, <see langword="null" /> when it provides one value, or <c>0</c> when they cannot be
	///     counted yet.
	/// </summary>
	/// <remarks>
	///     A provider whose <see cref="ProvidesValuesForAttribute" /> declares no collection that the parameter cannot take
	///     provides one value without being called. Otherwise, the provider is called and the elements of the value are
	///     kept on the <paramref name="context" /> for <see cref="GetCountedElements(ParameterValueContext)" />; a
	///     <see langword="null" /> value cannot be counted, because the collection may not exist yet, e.g. before a one-time setup.
	/// </remarks>
	public static int? CountValues(IParameterValueProvider provider, ParameterValueContext context)
		=> CountValues(provider, context, null);

	/// <summary>
	///     Like <see cref="CountValues(IParameterValueProvider, ParameterValueContext)" />, for a provider whose values are
	///     all of the <paramref name="valueType" />, so that only the declared types that narrow it count.
	/// </summary>
	internal static int? CountValues(IParameterValueProvider provider, ParameterValueContext context, Type? valueType)
	{
		if (!MayProvideCollection(provider, context.Parameter, valueType))
		{
			return null;
		}

		object? value = provider.ProvideValue(context);
		if (value is null)
		{
			return 0;
		}

		object?[]? elements = GetElements(value, context.Parameter);
		context.CountedElements = elements;
		return elements?.Length;
	}

	/// <summary>
	///     Gets the elements that <see cref="CountValues(IParameterValueProvider, ParameterValueContext)" /> counted with
	///     the <paramref name="context" />, so that the test case names can show them.
	/// </summary>
	/// <returns>
	///     The counted elements, or <see langword="null" /> when no elements were counted with the
	///     <paramref name="context" />, e.g. because the provider counts its values itself.
	/// </returns>
	public static object?[]? GetCountedElements(ParameterValueContext context)
		=> context.CountedElements;

	/// <summary>
	///     The elements of the <paramref name="value" />, or <see langword="null" /> when it is no collection that the
	///     <paramref name="parameter" /> cannot take.
	/// </summary>
	/// <remarks>
	///     A parameter that can take the value always gets it as a whole. This includes a collection of its own type or
	///     of one of its base types or interfaces, such as a tree node that enumerates its child nodes, for every parameter
	///     of that element type or of a base type of it, because it can take the collection too. The Mockolate0016
	///     analyzer relies on it and does not report such a collection as ambiguous.
	/// </remarks>
	public static object?[]? GetElements(object? value, ParameterInfo parameter)
	{
		if (value is not IEnumerable collection || parameter.ParameterType.IsInstanceOfType(value))
		{
			return null;
		}

		List<object?> elements = [];
		foreach (object? element in collection)
		{
			elements.Add(element);
		}

		return elements.ToArray();
	}

	/// <summary>
	///     Whether a value of the <paramref name="valueType" /> may be a collection that the <paramref name="parameter" />
	///     cannot take: the parameter cannot take every value of the type, and the type is a collection or a type that a
	///     collection can derive from.
	/// </summary>
	internal static bool MayBeCollection(Type valueType, ParameterInfo parameter)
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
	///     With a <paramref name="valueType" />, a declared type only counts when it narrows it, like in the analyzer.
	/// </summary>
	private static bool MayProvideCollection(IParameterValueProvider provider, ParameterInfo parameter, Type? valueType)
	{
		object[] attributes = provider.GetType().GetCustomAttributes(typeof(ProvidesValuesForAttribute), true);
		if (attributes.Length == 0 || ((ProvidesValuesForAttribute)attributes[0]).Types is not { Length: > 0, } declared)
		{
			return true;
		}

		Type[] types = valueType is null
			? declared
			: Array.FindAll(declared, type => type is not null && Narrows(type, valueType));
		if (types.Length == 0)
		{
			return true;
		}

		return Array.Exists(types, type => type is not null &&
		                                   typeof(IEnumerable).IsAssignableFrom(type) &&
		                                   !CanTake(parameter.ParameterType, type));
	}

	/// <summary>
	///     Whether every value of the declared <paramref name="type" /> is a <paramref name="valueType" />, like in the
	///     analyzer. An open generic type such as <c>List&lt;&gt;</c> only narrows <see langword="object" /> and a non-generic
	///     base class or interface of it, because it would lose the type arguments of a constructed
	///     <paramref name="valueType" />.
	/// </summary>
	private static bool Narrows(Type type, Type valueType)
	{
		if (!type.IsGenericTypeDefinition)
		{
			return valueType.IsAssignableFrom(type);
		}

		return valueType == typeof(object) || (!valueType.IsGenericType && valueType.IsAssignableFrom(type));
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

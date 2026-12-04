using System.Diagnostics.CodeAnalysis;

namespace Mockolate;

/// <summary>
///     Provides the value of a test parameter of an <c>[AutoMockArguments]</c> test, when an attribute that implements it
///     is applied to the parameter.
/// </summary>
/// <remarks>
///     Mockolate calls <see cref="ProvideValue(ParameterValueContext)" /> once per test case and shares the value with the
///     classes under test like a created parameter. A returned collection that the parameter cannot take, such as an
///     <c>int[]</c> for an <see langword="int" /> parameter, runs one test case for each element. To count them,
///     Mockolate also calls the provider when it creates the test cases, unless the
///     <see cref="ProvidesValuesForAttribute" /> of the attribute declares no collection type that the parameter cannot
///     take; on .NET 8 or later, it asks <c>CountValues</c> instead, which a provider can implement and which an
///     <c>IParameterValueProvider&lt;T&gt;</c> answers from its type where it can. With NUnit and MSTest, when
///     the provider was called to count and returned a simple element such as a number, Mockolate calls it once more to
///     check that the values that the names of the test cases show do not change. Mark the attribute with
///     <see cref="ProvidesValuesForAttribute" />, so that the analyzer reports parameters of other types.
///     <para>
///         Experimental (<c>MockolateExp001</c>): the shape of the value providers may change in a minor version.
///     </para>
/// </remarks>
[Experimental(Internals.ExperimentalDiagnostics.ParameterValueProviders,
	UrlFormat = Internals.ExperimentalDiagnostics.ParameterValueProvidersUrl)]
public interface IParameterValueProvider
{
	/// <summary>
	///     Provides the value of the <see cref="ParameterValueContext.Parameter" /> of the <paramref name="context" />.
	/// </summary>
	/// <param name="context">The context of the test parameter; the value must be assignable to the type of its <see cref="ParameterValueContext.Parameter" />.</param>
	/// <returns>The value of the test parameter, or a collection of its values, one test case for each.</returns>
	object? ProvideValue(ParameterValueContext context);
#if NET8_0_OR_GREATER

	/// <summary>
	///     Counts the values that <see cref="ProvideValue(ParameterValueContext)" /> returns for the
	///     <see cref="ParameterValueContext.Parameter" /> of the <paramref name="context" /> when Mockolate creates the
	///     test cases, one test case for each.
	/// </summary>
	/// <remarks>
	///     By default, it calls <see cref="ProvideValue(ParameterValueContext)" /> and counts the elements of a returned
	///     collection that the parameter cannot take, unless the <see cref="ProvidesValuesForAttribute" /> of the
	///     provider's type declares no such collection type; a returned <see langword="null" /> cannot be counted yet.
	///     Implement it to count without creating the values; the names of NUnit and MSTest test cases then show the index
	///     of each value. Each test case checks that <see cref="ProvideValue(ParameterValueContext)" /> then returns this
	///     number of values. A provider library must target .NET 8 or later for its implementation to be used; one built
	///     for .NET Standard only gets the default.
	/// </remarks>
	/// <param name="context">The context with the test parameter.</param>
	/// <returns>
	///     The number of values, one test case for each; <see langword="null" /> when
	///     <see cref="ProvideValue(ParameterValueContext)" /> returns one value, for which <c>1</c> works as well; or
	///     <c>0</c> or less when the values cannot be counted yet, so that one test case runs, which takes a single value
	///     or a single element and fails otherwise. An exception counts as <c>0</c>.
	/// </returns>
	int? CountValues(ParameterValueContext context)
		=> Internals.ParameterValueCounter.CountValues(this, context);
#endif
}
#if NET8_0_OR_GREATER

/// <summary>
///     Provides the value of type <typeparamref name="T" /> of a test parameter of an <c>[AutoMockArguments]</c> test,
///     when an attribute that implements it is applied to the parameter.
/// </summary>
/// <remarks>
///     It implements <see cref="IParameterValueProvider.ProvideValue(ParameterValueContext)" />, so an attribute only
///     implements <see cref="ProvideValue(ParameterValueContext)" />, and the analyzer reports parameters that cannot
///     take a <typeparamref name="T" />; the types of a <see cref="ProvidesValuesForAttribute" /> only count where they
///     narrow it. A <typeparamref name="T" /> that is a collection which the parameter cannot take runs one test case for
///     each element, as for <see cref="IParameterValueProvider" />. With two <typeparamref name="T" />, C# cannot choose
///     between their implementations of the untyped members, so the provider must implement them itself. An untyped
///     <see cref="IParameterValueProvider.ProvideValue(ParameterValueContext)" /> that the provider inherits from a base
///     class replaces this implementation.
///     <para>
///         Experimental (<c>MockolateExp001</c>): the shape of the value providers may change in a minor version.
///     </para>
/// </remarks>
/// <typeparam name="T">The type of the provided values.</typeparam>
[Experimental(Internals.ExperimentalDiagnostics.ParameterValueProviders,
	UrlFormat = Internals.ExperimentalDiagnostics.ParameterValueProvidersUrl)]
public interface IParameterValueProvider<out T> : IParameterValueProvider
{
	/// <summary>
	///     Provides the value of the <see cref="ParameterValueContext.Parameter" /> of the <paramref name="context" />.
	/// </summary>
	/// <param name="context">The context of the test parameter; the value must be assignable to the type of its <see cref="ParameterValueContext.Parameter" />.</param>
	/// <returns>The value of the test parameter, or a collection of its values, one test case for each.</returns>
	new T ProvideValue(ParameterValueContext context);

	/// <inheritdoc />
	object? IParameterValueProvider.ProvideValue(ParameterValueContext context) => ProvideValue(context);

	/// <inheritdoc />
	/// <remarks>
	///     By default, a <typeparamref name="T" /> that cannot be a collection which the parameter cannot take provides one
	///     value without a call to <see cref="ProvideValue(ParameterValueContext)" />; otherwise, it counts like
	///     <see cref="IParameterValueProvider.CountValues(ParameterValueContext)" />.
	/// </remarks>
	int? IParameterValueProvider.CountValues(ParameterValueContext context)
		=> Internals.ParameterValueCounter.MayBeCollection(typeof(T), context.Parameter)
			? Internals.ParameterValueCounter.CountValues(this, context, typeof(T))
			: null;
}
#endif

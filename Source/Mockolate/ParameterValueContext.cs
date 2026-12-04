using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Mockolate;

/// <summary>
///     The context in which an <see cref="IParameterValueProvider" /> provides or counts the values of a test parameter.
/// </summary>
/// <remarks>
///     Mockolate creates it when it counts and when it provides the values of a parameter with a value provider;
///     construct one to call a provider in its own unit tests. Later versions may add properties to it without breaking
///     the providers.
///     <para>
///         Experimental (<c>MockolateExp001</c>): the shape of the value providers may change in a minor version.
///     </para>
/// </remarks>
[Experimental(Internals.ExperimentalDiagnostics.ParameterValueProviders,
	UrlFormat = Internals.ExperimentalDiagnostics.ParameterValueProvidersUrl)]
#if !DEBUG
[DebuggerNonUserCode]
#endif
public sealed class ParameterValueContext
{
	/// <summary>
	///     Creates the context for the test <paramref name="parameter" />.
	/// </summary>
	/// <param name="parameter">The test parameter whose value is provided.</param>
	public ParameterValueContext(ParameterInfo parameter)
	{
		Parameter = parameter;
	}

	/// <summary>
	///     The test parameter, whose <see cref="ParameterInfo.ParameterType" /> the provided value must be assignable to.
	/// </summary>
	public ParameterInfo Parameter { get; }

	internal object?[]? CountedElements { get; set; }
}

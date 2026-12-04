namespace Mockolate.Internals;

/// <summary>
///     The diagnostic IDs of the experimental APIs of Mockolate, which the compiler reports when user code uses them.
/// </summary>
internal static class ExperimentalDiagnostics
{
	/// <summary>
	///     The value providers of test parameters: <see cref="IParameterValueProvider" />, its typed variant,
	///     <see cref="ParameterValueContext" /> and <see cref="ProvidesValuesForAttribute" />.
	/// </summary>
	/// <remarks>
	///     The source generator emits <c>#pragma warning disable MockolateExp001</c> around the code that uses them.
	/// </remarks>
	public const string ParameterValueProviders = "MockolateExp001";

	/// <summary>
	///     The documentation of <see cref="ParameterValueProviders" />.
	/// </summary>
	public const string ParameterValueProvidersUrl = "https://docs.testably.org/Mockolate/analyzers#mockolateexp001";
}

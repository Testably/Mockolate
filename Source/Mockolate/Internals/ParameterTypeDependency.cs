using System.ComponentModel;

namespace Mockolate.Internals;

/// <summary>
///     How the type of a parameter of a called generic method depends on its type arguments, which decides how a
///     <see cref="TypeArgumentParameterMatch" /> checks it.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public enum ParameterTypeDependency
{
	/// <summary>
	///     The type of the parameter does not depend on a type argument, e.g. <c>object value</c> of an overload that
	///     shares a setup with <c>T value</c>: only the value is checked.
	/// </summary>
	Independent,

	/// <summary>
	///     The type of the parameter is a type parameter, e.g. <c>T value</c>.
	/// </summary>
	TypeParameter,

	/// <summary>
	///     The type of the parameter only partly depends on a type argument, e.g. <c>IRequest&lt;T&gt; request</c> or
	///     <c>T? value</c> of a value type <c>T</c>.
	/// </summary>
	PartlyDependent,
}

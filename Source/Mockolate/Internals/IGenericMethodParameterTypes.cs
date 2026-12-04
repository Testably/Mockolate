using System;
using System.ComponentModel;

namespace Mockolate.Internals;

/// <summary>
///     A setup of a generic method for any type argument whose matchers select the type arguments of the calls they
///     match, see <see cref="TypeArgumentParameterMatch" />.
/// </summary>
/// <remarks>
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IGenericMethodParameterTypes
{
	/// <summary>
	///     Checks whether the matcher of the parameter at the zero-based <paramref name="index" /> matches a call in which
	///     the parameter has the type <paramref name="parameterType" />, which depends on a type argument as
	///     <paramref name="dependency" /> tells.
	/// </summary>
	bool MatchesParameterType(int index, Type parameterType, ParameterTypeDependency dependency);
}

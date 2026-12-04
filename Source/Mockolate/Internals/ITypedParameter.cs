using System;

namespace Mockolate.Internals;

/// <summary>
///     A built-in matcher that tells the type argument of the <see cref="Parameters.IParameter{T}" /> it implements,
///     which <see cref="TypeArgumentParameterMatch" /> could otherwise only find with reflection that is not trim-safe.
/// </summary>
internal interface ITypedParameter
{
	/// <summary>
	///     The type argument of the <see cref="Parameters.IParameter{T}" /> that the matcher implements.
	/// </summary>
	Type ParameterType { get; }
}

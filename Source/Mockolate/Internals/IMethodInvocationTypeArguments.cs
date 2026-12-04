using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mockolate.Internals;

/// <summary>
///     Gives access to the type arguments of a recorded method invocation.
/// </summary>
/// <remarks>
///     Read them with the <c>GetTypeArguments()</c> extension of <see cref="Interactions.MethodInteractionExtensions" />.
///     <para />
///     This type is public only so that generated code can use it; it is not intended to be used directly.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IMethodInvocationTypeArguments
{
	/// <summary>
	///     Gets the type arguments of the called method, or an empty list when the method is not generic.
	/// </summary>
	IReadOnlyList<Type> GetTypeArguments();
}

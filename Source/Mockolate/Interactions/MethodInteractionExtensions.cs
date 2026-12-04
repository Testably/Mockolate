using System;
using System.Collections.Generic;
using Mockolate.Internals;

namespace Mockolate.Interactions;

/// <summary>
///     Extension methods for <see cref="IMethodInteraction" />s.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public static class MethodInteractionExtensions
{
	/// <summary>
	///     Extensions for recorded method interactions.
	/// </summary>
	/// <param name="interaction">The recorded method interaction.</param>
	extension(IMethodInteraction interaction)
	{
		/// <summary>
		///     Gets the type arguments of the called method, e.g. <c>[typeof(string)]</c> for a call of
		///     <c>Write&lt;string&gt;(value)</c>, or an empty list when the method is not generic.
		/// </summary>
		/// <remarks>
		///     The type arguments of a generic type that declares the method are not included.
		/// </remarks>
		public IReadOnlyList<Type> GetTypeArguments()
			=> interaction is IMethodInvocationTypeArguments typeArguments
				? typeArguments.GetTypeArguments()
				: Type.EmptyTypes;
	}
}

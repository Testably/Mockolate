using System.Diagnostics.CodeAnalysis;

#if NETFRAMEWORK
namespace System.Diagnostics.CodeAnalysis
{
	/// <summary>
	///     An internal polyfill, as PolySharp declares it on frameworks without the attribute.
	/// </summary>
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Parameter,
		AllowMultiple = false, Inherited = false)]
	internal sealed class UnscopedRefAttribute : Attribute
	{
	}
}
#endif

namespace Mockolate.Tests.GeneratorCoverage
{
	/// <summary>
	///     Members with <c>[UnscopedRef]</c> parameters on every framework, also with the internal polyfill of the test
	///     project on .NET Framework, which the mock has to repeat as well.
	/// </summary>
	public interface IUnscopedRefPolyfillParameters
	{
		ref int Select([UnscopedRef] ref int value);
	}

	/// <inheritdoc cref="IUnscopedRefPolyfillParameters" />
	public class UnscopedRefPolyfillParameters : IUnscopedRefPolyfillParameters
	{
		public ref int Select([UnscopedRef] ref int value) => ref value;
	}
}

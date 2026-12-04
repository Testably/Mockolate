namespace Mockolate.SourceGenerators.Entities;

/// <summary>
///     The dedicated mocks that the adapters provide, which a project can turn off with a build property.
/// </summary>
[Flags]
internal enum MockAdapterFeatures
{
	/// <summary>
	///     No adapter.
	/// </summary>
	None = 0,

	/// <summary>
	///     The logger and logger factory mocks, turned off with <c>MockolateDisableLoggingSupport</c>.
	/// </summary>
	Logging = 1,

	/// <summary>
	///     The memory cache mocks, turned off with <c>MockolateDisableMemoryCacheSupport</c>.
	/// </summary>
	MemoryCache = 2,
}

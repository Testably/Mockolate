using System.Text;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	public static string Caching()
	{
		StringBuilder sb = InitializeBuilder();
		sb.Append("""
		          #nullable enable annotations

		          namespace Mockolate.Interactions
		          {
		          	/// <summary>
		          	///     An entry that a mocked <c>IMemoryCache</c> stored, when the entry that <c>CreateEntry</c> returned was disposed.
		          	/// </summary>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class CacheSetInvocation : global::Mockolate.Interactions.MethodInvocation<object, object?>
		          	{
		          		/// <inheritdoc cref="CacheSetInvocation" />
		          		public CacheSetInvocation(global::Microsoft.Extensions.Caching.Memory.ICacheEntry entry)
		          			: base("global::Microsoft.Extensions.Caching.Memory.IMemoryCache.Set", entry.Key, entry.Value)
		          		{
		          			AbsoluteExpiration = entry.AbsoluteExpiration;
		          			AbsoluteExpirationRelativeToNow = entry.AbsoluteExpirationRelativeToNow;
		          			SlidingExpiration = entry.SlidingExpiration;
		          			Size = entry.Size;
		          			Priority = entry.Priority;
		          		}

		          		/// <summary>
		          		///     The absolute expiration of the entry.
		          		/// </summary>
		          		public global::System.DateTimeOffset? AbsoluteExpiration { get; }

		          		/// <summary>
		          		///     The absolute expiration of the entry, relative to now.
		          		/// </summary>
		          		public global::System.TimeSpan? AbsoluteExpirationRelativeToNow { get; }

		          		/// <summary>
		          		///     The sliding expiration of the entry.
		          		/// </summary>
		          		public global::System.TimeSpan? SlidingExpiration { get; }

		          		/// <summary>
		          		///     The size of the entry.
		          		/// </summary>
		          		public long? Size { get; }

		          		/// <summary>
		          		///     The priority of the entry.
		          		/// </summary>
		          		public global::Microsoft.Extensions.Caching.Memory.CacheItemPriority Priority { get; }
		          	}
		          }

		          namespace Mockolate.Setup
		          {
		          	/// <summary>
		          	///     A setup of the reads of the matching keys of a mocked <c>IMemoryCache</c>.
		          	/// </summary>
		          	/// <typeparam name="TItem">The type of the values of the matching keys.</typeparam>
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal interface ICacheGetSetup<TItem>
		          	{
		          		/// <summary>
		          		///     Gives the matching keys the start value <paramref name="value" />. The cache keeps behaving like a cache, so
		          		///     storing or removing a key replaces the start value.
		          		/// </summary>
		          		void InitializeWith(TItem value);

		          		/// <summary>
		          		///     Reads of the matching keys always return the <paramref name="value" />.
		          		/// </summary>
		          		global::Mockolate.Setup.IMethodSetup Returns(TItem value);

		          		/// <summary>
		          		///     Reads of the matching keys always miss, also after an entry was stored, e.g. so that <c>GetOrCreate</c>
		          		///     calls the factory every time.
		          		/// </summary>
		          		global::Mockolate.Setup.IMethodSetup Misses();

		          		/// <summary>
		          		///     Reads of the matching keys throw an exception of type <typeparamref name="TException" />.
		          		/// </summary>
		          		global::Mockolate.Setup.IMethodSetup Throws<TException>()
		          			where TException : global::System.Exception, new();

		          		/// <summary>
		          		///     Reads of the matching keys throw the <paramref name="exception" />.
		          		/// </summary>
		          		global::Mockolate.Setup.IMethodSetup Throws(global::System.Exception exception);
		          	}
		          }

		          namespace Mockolate.Verify
		          {
		          	/// <summary>
		          	///     A verification of the entries that a mocked <c>IMemoryCache</c> stored.
		          	/// </summary>
		          	/// <remarks>
		          	///     Narrow it down with the <c>With…</c> members and terminate it with a count assertion.
		          	/// </remarks>
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal sealed class CacheSetVerificationResult<TVerify> : global::Mockolate.Internals.FilteredVerificationResult<TVerify>
		          	{
		          		private readonly global::Mockolate.Parameters.IParameter _key;
		          		private readonly global::Mockolate.Parameters.IParameter _value;
		          		private readonly object _lock = new();
		          		private (string Name, global::Mockolate.Parameters.IParameter Parameter, global::System.Func<global::Mockolate.Interactions.CacheSetInvocation, object?> Selector)[] _filters = [];

		          		/// <inheritdoc cref="CacheSetVerificationResult{TVerify}" />
		          		public CacheSetVerificationResult(TVerify verify, global::Mockolate.Internals.MockRegistry mockRegistry, global::Mockolate.Parameters.IParameter key, global::Mockolate.Parameters.IParameter value)
		          			: base(verify, mockRegistry)
		          		{
		          			_key = key;
		          			_value = value;
		          		}

		          		/// <summary>
		          		///     Only counts the entries with the absolute expiration <paramref name="absoluteExpiration" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithAbsoluteExpiration(global::System.DateTimeOffset? absoluteExpiration)
		          			=> WithAbsoluteExpiration(global::Mockolate.It.Is(absoluteExpiration, global::Mockolate.Internals.ValueFormatter.Format(absoluteExpiration)));

		          		/// <summary>
		          		///     Only counts the entries whose absolute expiration matches the <paramref name="absoluteExpiration" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithAbsoluteExpiration(global::Mockolate.Parameters.IParameter<global::System.DateTimeOffset?> absoluteExpiration)
		          			=> Add(absoluteExpiration, entry => entry.AbsoluteExpiration, "WithAbsoluteExpiration");

		          		/// <summary>
		          		///     Only counts the entries whose absolute expiration matches the <paramref name="absoluteExpiration" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithAbsoluteExpiration(global::Mockolate.Parameters.IParameter<global::System.DateTimeOffset> absoluteExpiration)
		          			=> Add(absoluteExpiration, entry => entry.AbsoluteExpiration, "WithAbsoluteExpiration");

		          		/// <summary>
		          		///     Only counts the entries with the absolute expiration relative to now <paramref name="absoluteExpirationRelativeToNow" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithAbsoluteExpirationRelativeToNow(global::System.TimeSpan? absoluteExpirationRelativeToNow)
		          			=> WithAbsoluteExpirationRelativeToNow(global::Mockolate.It.Is(absoluteExpirationRelativeToNow, global::Mockolate.Internals.ValueFormatter.Format(absoluteExpirationRelativeToNow)));

		          		/// <summary>
		          		///     Only counts the entries whose absolute expiration relative to now matches the <paramref name="absoluteExpirationRelativeToNow" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithAbsoluteExpirationRelativeToNow(global::Mockolate.Parameters.IParameter<global::System.TimeSpan?> absoluteExpirationRelativeToNow)
		          			=> Add(absoluteExpirationRelativeToNow, entry => entry.AbsoluteExpirationRelativeToNow, "WithAbsoluteExpirationRelativeToNow");

		          		/// <summary>
		          		///     Only counts the entries whose absolute expiration relative to now matches the <paramref name="absoluteExpirationRelativeToNow" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithAbsoluteExpirationRelativeToNow(global::Mockolate.Parameters.IParameter<global::System.TimeSpan> absoluteExpirationRelativeToNow)
		          			=> Add(absoluteExpirationRelativeToNow, entry => entry.AbsoluteExpirationRelativeToNow, "WithAbsoluteExpirationRelativeToNow");

		          		/// <summary>
		          		///     Only counts the entries with the sliding expiration <paramref name="slidingExpiration" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithSlidingExpiration(global::System.TimeSpan? slidingExpiration)
		          			=> WithSlidingExpiration(global::Mockolate.It.Is(slidingExpiration, global::Mockolate.Internals.ValueFormatter.Format(slidingExpiration)));

		          		/// <summary>
		          		///     Only counts the entries whose sliding expiration matches the <paramref name="slidingExpiration" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithSlidingExpiration(global::Mockolate.Parameters.IParameter<global::System.TimeSpan?> slidingExpiration)
		          			=> Add(slidingExpiration, entry => entry.SlidingExpiration, "WithSlidingExpiration");

		          		/// <summary>
		          		///     Only counts the entries whose sliding expiration matches the <paramref name="slidingExpiration" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithSlidingExpiration(global::Mockolate.Parameters.IParameter<global::System.TimeSpan> slidingExpiration)
		          			=> Add(slidingExpiration, entry => entry.SlidingExpiration, "WithSlidingExpiration");

		          		/// <summary>
		          		///     Only counts the entries with the size <paramref name="size" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithSize(long? size)
		          			=> WithSize(global::Mockolate.It.Is(size, global::Mockolate.Internals.ValueFormatter.Format(size)));

		          		/// <summary>
		          		///     Only counts the entries whose size matches the <paramref name="size" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithSize(global::Mockolate.Parameters.IParameter<long?> size)
		          			=> Add(size, entry => entry.Size, "WithSize");

		          		/// <summary>
		          		///     Only counts the entries whose size matches the <paramref name="size" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithSize(global::Mockolate.Parameters.IParameter<long> size)
		          			=> Add(size, entry => entry.Size, "WithSize");

		          		/// <summary>
		          		///     Only counts the entries with the priority <paramref name="priority" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithPriority(global::Microsoft.Extensions.Caching.Memory.CacheItemPriority priority)
		          			=> WithPriority(global::Mockolate.It.Is(priority, global::Mockolate.Internals.ValueFormatter.Format(priority)));

		          		/// <summary>
		          		///     Only counts the entries whose priority matches the <paramref name="priority" />.
		          		/// </summary>
		          		public CacheSetVerificationResult<TVerify> WithPriority(global::Mockolate.Parameters.IParameter<global::Microsoft.Extensions.Caching.Memory.CacheItemPriority> priority)
		          			=> Add(priority, entry => entry.Priority, "WithPriority");

		          		/// <inheritdoc />
		          		protected override bool Matches(global::Mockolate.Interactions.IInteraction interaction)
		          		{
		          			if (interaction is not global::Mockolate.Interactions.CacheSetInvocation entry ||
		          			    !_key.Matches(entry.Parameter1) || !_value.Matches(entry.Parameter2))
		          			{
		          				return false;
		          			}

		          			foreach ((string Name, global::Mockolate.Parameters.IParameter Parameter, global::System.Func<global::Mockolate.Interactions.CacheSetInvocation, object?> Selector) filter in global::System.Threading.Volatile.Read(ref _filters))
		          			{
		          				if (!filter.Parameter.Matches(filter.Selector(entry)))
		          				{
		          					return false;
		          				}
		          			}

		          			return true;
		          		}

		          		/// <inheritdoc />
		          		protected override string Describe()
		          		{
		          			global::System.Text.StringBuilder description = new();
		          			description.Append("Set(").Append(_key).Append(", ").Append(_value).Append(')');
		          			foreach ((string Name, global::Mockolate.Parameters.IParameter Parameter, global::System.Func<global::Mockolate.Interactions.CacheSetInvocation, object?> Selector) filter in global::System.Threading.Volatile.Read(ref _filters))
		          			{
		          				description.Append('.').Append(filter.Name).Append('(').Append(filter.Parameter).Append(')');
		          			}

		          			return description.ToString();
		          		}

		          		private CacheSetVerificationResult<TVerify> Add(global::Mockolate.Parameters.IParameter parameter, global::System.Func<global::Mockolate.Interactions.CacheSetInvocation, object?> selector, string name)
		          		{
		          			lock (_lock)
		          			{
		          				global::System.Threading.Volatile.Write(ref _filters, [.. _filters, (name, parameter, selector),]);
		          			}

		          			return this;
		          		}
		          	}
		          }

		          namespace Mockolate
		          {
		          	/// <summary>
		          	///     The cache behavior, setups and verifications of a mocked <c>IMemoryCache</c>.
		          	/// </summary>
		          	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		          	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		          	[global::Microsoft.CodeAnalysis.Embedded]
		          	internal static class MockolateCaching
		          	{
		          		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<global::Mockolate.Internals.MockRegistry, CacheState> s_states = new();

		          		/// <inheritdoc cref="MockolateCaching" />
		          		extension(global::Mockolate.Setup.IMockSetup<global::Microsoft.Extensions.Caching.Memory.IMemoryCache> setup)
		          		{
		          			/// <summary>
		          			///     Sets up the reads of the <paramref name="key" />, e.g. with <c>Get</c>, <c>TryGetValue</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Setup.ICacheGetSetup<object?> Get(object key)
		          				=> setup.Get<object?>(key);

		          			/// <summary>
		          			///     Sets up the reads of the keys that match the <paramref name="key" />, e.g. with <c>Get</c>, <c>TryGetValue</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Setup.ICacheGetSetup<object?> Get(global::Mockolate.Parameters.IParameter key)
		          				=> setup.Get<object?>(key);

		          			/// <summary>
		          			///     Sets up the reads of the <paramref name="key" /> with values of type <typeparamref name="TItem" />, e.g. with
		          			///     <c>Get&lt;TItem&gt;</c>, <c>TryGetValue&lt;TItem&gt;</c> or <c>GetOrCreate&lt;TItem&gt;</c>.
		          			/// </summary>
		          			public global::Mockolate.Setup.ICacheGetSetup<TItem> Get<TItem>(object key)
		          				=> setup.Get<TItem>(global::Mockolate.It.Is(key, global::Mockolate.Internals.ValueFormatter.Format(key)));

		          			/// <summary>
		          			///     Sets up the reads of the keys that match the <paramref name="key" /> with values of type
		          			///     <typeparamref name="TItem" />, e.g. with <c>Get&lt;TItem&gt;</c>, <c>TryGetValue&lt;TItem&gt;</c> or
		          			///     <c>GetOrCreate&lt;TItem&gt;</c>.
		          			/// </summary>
		          			public global::Mockolate.Setup.ICacheGetSetup<TItem> Get<TItem>(global::Mockolate.Parameters.IParameter key)
		          				=> new CacheGetSetup<TItem>(GetAccess(setup), key);
		          		}

		          		/// <inheritdoc cref="MockolateCaching" />
		          		extension<TVerify>(TVerify verify) where TVerify : class, global::Mockolate.Verify.IMockVerify<global::Microsoft.Extensions.Caching.Memory.IMemoryCache>
		          		{
		          			/// <summary>
		          			///     Verifies the reads of the <paramref name="key" />, e.g. with <c>Get</c>, <c>TryGetValue</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.VerificationResult<TVerify> Get(object key)
		          				=> verify.Get(global::Mockolate.It.Is(key, global::Mockolate.Internals.ValueFormatter.Format(key)));

		          			/// <summary>
		          			///     Verifies the reads of the keys that match the <paramref name="key" />, e.g. with <c>Get</c>, <c>TryGetValue</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.VerificationResult<TVerify> Get(global::Mockolate.Parameters.IParameter key)
		          			{
		          				global::Mockolate.Internals.IMockAdapterAccess access = GetAccess(verify);
		          				return access.MockRegistry.VerifyMethod<TVerify, global::Mockolate.Interactions.MethodInvocation<object, object?>>(
		          					verify, access.GetMemberId("TryGetValue"), access.GetMemberName("TryGetValue"),
		          					invocation => key.Matches(invocation.Parameter1), () => $"Get({key})");
		          			}

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with the <paramref name="value" />, e.g. with
		          			///     <c>Set</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, object? value)
		          				=> verify.Set(global::Mockolate.It.Is(key, global::Mockolate.Internals.ValueFormatter.Format(key)), global::Mockolate.It.Is(value, global::Mockolate.Internals.ValueFormatter.Format(value)));

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with a value that matches the <paramref name="value" />,
		          			///     e.g. with <c>Set</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, global::Mockolate.Parameters.IParameter? value)
		          				=> verify.Set(global::Mockolate.It.Is(key, global::Mockolate.Internals.ValueFormatter.Format(key)), value);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with the <paramref name="value" />,
		          			///     e.g. with <c>Set</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, object? value)
		          				=> verify.Set(key, global::Mockolate.It.Is(value, global::Mockolate.Internals.ValueFormatter.Format(value)));

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with a value that matches the
		          			///     <paramref name="value" />, e.g. with <c>Set</c> or <c>GetOrCreate</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, global::Mockolate.Parameters.IParameter? value)
		          				=> new(verify, GetAccess(verify).MockRegistry, key, value ?? global::Mockolate.It.IsNull<object?>());

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with the <paramref name="value" /> and the
		          			///     <paramref name="absoluteExpirationRelativeToNow" />, e.g. with <c>Set(key, value, absoluteExpirationRelativeToNow)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, object? value, global::System.TimeSpan absoluteExpirationRelativeToNow)
		          				=> verify.Set(key, value).WithAbsoluteExpirationRelativeToNow(absoluteExpirationRelativeToNow);

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with a value that matches the <paramref name="value" />
		          			///     and the <paramref name="absoluteExpirationRelativeToNow" />, e.g. with <c>Set(key, value, absoluteExpirationRelativeToNow)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, global::Mockolate.Parameters.IParameter? value, global::System.TimeSpan absoluteExpirationRelativeToNow)
		          				=> verify.Set(key, value).WithAbsoluteExpirationRelativeToNow(absoluteExpirationRelativeToNow);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with the <paramref name="value" />
		          			///     and the <paramref name="absoluteExpirationRelativeToNow" />, e.g. with <c>Set(key, value, absoluteExpirationRelativeToNow)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, object? value, global::System.TimeSpan absoluteExpirationRelativeToNow)
		          				=> verify.Set(key, value).WithAbsoluteExpirationRelativeToNow(absoluteExpirationRelativeToNow);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with a value that matches the
		          			///     <paramref name="value" /> and the <paramref name="absoluteExpirationRelativeToNow" />, e.g. with
		          			///     <c>Set(key, value, absoluteExpirationRelativeToNow)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, global::Mockolate.Parameters.IParameter? value, global::System.TimeSpan absoluteExpirationRelativeToNow)
		          				=> verify.Set(key, value).WithAbsoluteExpirationRelativeToNow(absoluteExpirationRelativeToNow);

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with the <paramref name="value" /> and the
		          			///     <paramref name="absoluteExpiration" />, e.g. with <c>Set(key, value, absoluteExpiration)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, object? value, global::System.DateTimeOffset absoluteExpiration)
		          				=> verify.Set(key, value).WithAbsoluteExpiration(absoluteExpiration);

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with a value that matches the <paramref name="value" />
		          			///     and the <paramref name="absoluteExpiration" />, e.g. with <c>Set(key, value, absoluteExpiration)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, global::Mockolate.Parameters.IParameter? value, global::System.DateTimeOffset absoluteExpiration)
		          				=> verify.Set(key, value).WithAbsoluteExpiration(absoluteExpiration);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with the <paramref name="value" />
		          			///     and the <paramref name="absoluteExpiration" />, e.g. with <c>Set(key, value, absoluteExpiration)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, object? value, global::System.DateTimeOffset absoluteExpiration)
		          				=> verify.Set(key, value).WithAbsoluteExpiration(absoluteExpiration);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with a value that matches the
		          			///     <paramref name="value" /> and the <paramref name="absoluteExpiration" />, e.g. with <c>Set(key, value, absoluteExpiration)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, global::Mockolate.Parameters.IParameter? value, global::System.DateTimeOffset absoluteExpiration)
		          				=> verify.Set(key, value).WithAbsoluteExpiration(absoluteExpiration);

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with the <paramref name="value" /> and the expiration,
		          			///     size and priority of the <paramref name="options" />, e.g. with <c>Set(key, value, options)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, object? value, global::Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions? options)
		          				=> WithOptions(verify.Set(key, value), options);

		          			/// <summary>
		          			///     Verifies the entries stored for the <paramref name="key" /> with a value that matches the <paramref name="value" />
		          			///     and the expiration, size and priority of the <paramref name="options" />, e.g. with <c>Set(key, value, options)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(object key, global::Mockolate.Parameters.IParameter? value, global::Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions? options)
		          				=> WithOptions(verify.Set(key, value), options);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with the <paramref name="value" />
		          			///     and the expiration, size and priority of the <paramref name="options" />, e.g. with <c>Set(key, value, options)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, object? value, global::Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions? options)
		          				=> WithOptions(verify.Set(key, value), options);

		          			/// <summary>
		          			///     Verifies the entries stored for the keys that match the <paramref name="key" /> with a value that matches the
		          			///     <paramref name="value" /> and the expiration, size and priority of the <paramref name="options" />, e.g. with
		          			///     <c>Set(key, value, options)</c>.
		          			/// </summary>
		          			public global::Mockolate.Verify.CacheSetVerificationResult<TVerify> Set(global::Mockolate.Parameters.IParameter key, global::Mockolate.Parameters.IParameter? value, global::Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions? options)
		          				=> WithOptions(verify.Set(key, value), options);
		          		}

		          		private static global::Mockolate.Verify.CacheSetVerificationResult<TVerify> WithOptions<TVerify>(global::Mockolate.Verify.CacheSetVerificationResult<TVerify> result, global::Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions? options)
		          		{
		          			options ??= new global::Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions();
		          			return result.WithAbsoluteExpiration(options.AbsoluteExpiration)
		          				.WithAbsoluteExpirationRelativeToNow(options.AbsoluteExpirationRelativeToNow)
		          				.WithSlidingExpiration(options.SlidingExpiration)
		          				.WithSize(options.Size)
		          				.WithPriority(options.Priority);
		          		}

		          		/// <summary>
		          		///     Answers <c>IMemoryCache.TryGetValue</c> without a matching setup from the entries that the mock stored.
		          		/// </summary>
		          		/// <remarks>
		          		///     A strict mock throws when the key has no entry and no setup matched.
		          		/// </remarks>
		          		public static bool TryGetValue(global::Mockolate.Internals.MockRegistry registry, bool hasSetup, object key, out object? value)
		          		{
		          			if (GetState(registry).TryGetValue(key, registry.Scenario, out value))
		          			{
		          				return true;
		          			}

		          			if (!hasSetup && registry.Behavior.ThrowWhenNotSetup)
		          			{
		          				throw new global::Mockolate.Exceptions.MockNotSetupException($"The key {(global::Mockolate.Internals.ValueFormatter.Format(key))} of the cache was read without prior setup or stored entry.");
		          			}

		          			return false;
		          		}

		          		/// <summary>
		          		///     Answers <c>IMemoryCache.CreateEntry</c> without a setup with an entry that the mock stores when it is disposed.
		          		/// </summary>
		          		public static global::Microsoft.Extensions.Caching.Memory.ICacheEntry CreateEntry(global::Mockolate.Internals.MockRegistry registry, object key)
		          			=> new CacheEntry(registry, key ?? throw new global::System.ArgumentNullException(nameof(key)));

		          		/// <summary>
		          		///     Records the <paramref name="entry" /> of a wrapped cache or the base implementation when it is disposed with a value.
		          		/// </summary>
		          		public static global::Microsoft.Extensions.Caching.Memory.ICacheEntry RecordEntry(global::Mockolate.Internals.MockRegistry registry, global::Microsoft.Extensions.Caching.Memory.ICacheEntry entry)
		          			=> new RecordingCacheEntry(registry, entry);

		          		/// <summary>
		          		///     Removes the entry of the <paramref name="key" /> from the entries that the mock stored.
		          		/// </summary>
		          		public static void Remove(global::Mockolate.Internals.MockRegistry registry, object key)
		          			=> GetState(registry).Remove(key);

		          		private static CacheState GetState(global::Mockolate.Internals.MockRegistry registry)
		          			=> s_states.GetValue(registry, static _ => new CacheState());

		          		private static global::Mockolate.Internals.IMockAdapterAccess GetAccess(object mock)
		          			=> mock is global::Mockolate.Internals.IMockAdapterAccess access && access.GetMemberId("TryGetValue") >= 0 ? access : throw new global::Mockolate.Exceptions.MockException($"The cache setups and verifications only support mocks of 'IMemoryCache' and of classes whose 'TryGetValue', 'CreateEntry' and 'Remove' are abstract, not '{mock}'.");

		          		private sealed class CacheState
		          		{
		          			private readonly object _lock = new();
		          			private readonly global::System.Collections.Concurrent.ConcurrentDictionary<object, (bool IsRemoved, object? Value, long Sequence)> _entries = new();
		          			private (global::Mockolate.Parameters.IParameter Key, string Scenario, object? Value, long Sequence)[] _initializers = [];
		          			private long _sequence;

		          			public void Initialize(global::Mockolate.Parameters.IParameter key, string scenario, object? value)
		          			{
		          				lock (_lock)
		          				{
		          					global::System.Threading.Volatile.Write(ref _initializers, [.. _initializers, (key, scenario, value, global::System.Threading.Interlocked.Increment(ref _sequence)),]);
		          				}
		          			}

		          			public bool TryGetValue(object key, string scenario, out object? value)
		          			{
		          				long removedAt = 0;
		          				if (_entries.TryGetValue(key, out (bool IsRemoved, object? Value, long Sequence) entry))
		          				{
		          					if (!entry.IsRemoved)
		          					{
		          						value = entry.Value;
		          						return true;
		          					}

		          					removedAt = entry.Sequence;
		          				}

		          				(global::Mockolate.Parameters.IParameter Key, string Scenario, object? Value, long Sequence)[] initializers = global::System.Threading.Volatile.Read(ref _initializers);
		          				return (scenario.Length > 0 && TryGetStartValue(initializers, key, scenario, removedAt, out value)) ||
		          				       TryGetStartValue(initializers, key, "", removedAt, out value);
		          			}

		          			private static bool TryGetStartValue((global::Mockolate.Parameters.IParameter Key, string Scenario, object? Value, long Sequence)[] initializers, object key, string scenario, long removedAt, out object? value)
		          			{
		          				for (int i = initializers.Length - 1; i >= 0 && initializers[i].Sequence > removedAt; i--)
		          				{
		          					if (initializers[i].Scenario == scenario && initializers[i].Key.Matches(key))
		          					{
		          						value = initializers[i].Value;
		          						return true;
		          					}
		          				}

		          				value = null;
		          				return false;
		          			}

		          			public void Set(object key, object? value)
		          			{
		          				lock (_lock)
		          				{
		          					_entries[key] = (false, value, 0);
		          				}
		          			}

		          			public void Remove(object key)
		          			{
		          				lock (_lock)
		          				{
		          					foreach ((global::Mockolate.Parameters.IParameter Key, string Scenario, object? Value, long Sequence) initializer in _initializers)
		          					{
		          						if (initializer.Key.Matches(key))
		          						{
		          							_entries[key] = (true, null, global::System.Threading.Interlocked.Increment(ref _sequence));
		          							return;
		          						}
		          					}

		          					_entries.TryRemove(key, out _);
		          				}
		          			}
		          		}

		          		private sealed class CacheEntry(global::Mockolate.Internals.MockRegistry registry, object key) : global::Microsoft.Extensions.Caching.Memory.ICacheEntry
		          		{
		          			private object? _value;
		          			private bool _hasValue;
		          			private bool _isDisposed;
		          			private global::System.TimeSpan? _absoluteExpirationRelativeToNow;
		          			private global::System.TimeSpan? _slidingExpiration;
		          			private long? _size;

		          			public object Key => key;

		          			public object? Value
		          			{
		          				get => _value;
		          				set
		          				{
		          					_value = value;
		          					_hasValue = true;
		          				}
		          			}

		          			public global::System.DateTimeOffset? AbsoluteExpiration { get; set; }

		          			public global::System.TimeSpan? AbsoluteExpirationRelativeToNow
		          			{
		          				get => _absoluteExpirationRelativeToNow;
		          				set => _absoluteExpirationRelativeToNow = value <= global::System.TimeSpan.Zero
		          					? throw new global::System.ArgumentOutOfRangeException(nameof(AbsoluteExpirationRelativeToNow), value, "The relative expiration value must be positive.")
		          					: value;
		          			}

		          			public global::System.TimeSpan? SlidingExpiration
		          			{
		          				get => _slidingExpiration;
		          				set => _slidingExpiration = value <= global::System.TimeSpan.Zero
		          					? throw new global::System.ArgumentOutOfRangeException(nameof(SlidingExpiration), value, "The sliding expiration value must be positive.")
		          					: value;
		          			}

		          			public global::System.Collections.Generic.IList<global::Microsoft.Extensions.Primitives.IChangeToken> ExpirationTokens { get; } = new global::System.Collections.Generic.List<global::Microsoft.Extensions.Primitives.IChangeToken>();

		          			public global::System.Collections.Generic.IList<global::Microsoft.Extensions.Caching.Memory.PostEvictionCallbackRegistration> PostEvictionCallbacks { get; } = new global::System.Collections.Generic.List<global::Microsoft.Extensions.Caching.Memory.PostEvictionCallbackRegistration>();

		          			public global::Microsoft.Extensions.Caching.Memory.CacheItemPriority Priority { get; set; } = global::Microsoft.Extensions.Caching.Memory.CacheItemPriority.Normal;

		          			public long? Size
		          			{
		          				get => _size;
		          				set => _size = value < 0
		          					? throw new global::System.ArgumentOutOfRangeException(nameof(value), value, "value must be non-negative.")
		          					: value;
		          			}

		          			public void Dispose()
		          			{
		          				if (_isDisposed)
		          				{
		          					return;
		          				}

		          				_isDisposed = true;
		          				if (_hasValue)
		          				{
		          					GetState(registry).Set(key, _value);
		          					if (!registry.Behavior.SkipInteractionRecording)
		          					{
		          						registry.RegisterInteraction(new global::Mockolate.Interactions.CacheSetInvocation(this));
		          					}
		          				}
		          			}
		          		}

		          		private sealed class RecordingCacheEntry(global::Mockolate.Internals.MockRegistry registry, global::Microsoft.Extensions.Caching.Memory.ICacheEntry entry) : global::Microsoft.Extensions.Caching.Memory.ICacheEntry
		          		{
		          			private bool _hasValue;
		          			private bool _isDisposed;

		          			public object Key => entry.Key;

		          			public object? Value
		          			{
		          				get => entry.Value;
		          				set
		          				{
		          					entry.Value = value;
		          					_hasValue = true;
		          				}
		          			}

		          			public global::System.DateTimeOffset? AbsoluteExpiration { get => entry.AbsoluteExpiration; set => entry.AbsoluteExpiration = value; }

		          			public global::System.TimeSpan? AbsoluteExpirationRelativeToNow { get => entry.AbsoluteExpirationRelativeToNow; set => entry.AbsoluteExpirationRelativeToNow = value; }

		          			public global::System.TimeSpan? SlidingExpiration { get => entry.SlidingExpiration; set => entry.SlidingExpiration = value; }

		          			public global::System.Collections.Generic.IList<global::Microsoft.Extensions.Primitives.IChangeToken> ExpirationTokens => entry.ExpirationTokens;

		          			public global::System.Collections.Generic.IList<global::Microsoft.Extensions.Caching.Memory.PostEvictionCallbackRegistration> PostEvictionCallbacks => entry.PostEvictionCallbacks;

		          			public global::Microsoft.Extensions.Caching.Memory.CacheItemPriority Priority { get => entry.Priority; set => entry.Priority = value; }

		          			public long? Size { get => entry.Size; set => entry.Size = value; }

		          			public void Dispose()
		          			{
		          				if (_isDisposed)
		          				{
		          					entry.Dispose();
		          					return;
		          				}

		          				_isDisposed = true;
		          				global::Mockolate.Interactions.CacheSetInvocation? invocation = _hasValue && !registry.Behavior.SkipInteractionRecording
		          					? new global::Mockolate.Interactions.CacheSetInvocation(entry)
		          					: null;
		          				entry.Dispose();
		          				if (invocation is not null)
		          				{
		          					registry.RegisterInteraction(invocation);
		          				}
		          			}
		          		}

		          		private sealed class CacheGetSetup<TItem>(global::Mockolate.Internals.IMockAdapterAccess access, global::Mockolate.Parameters.IParameter key) : global::Mockolate.Setup.ICacheGetSetup<TItem>
		          		{
		          			public void InitializeWith(TItem value)
		          			{
		          				if (access.MockRegistry.Wraps is not null)
		          				{
		          					throw new global::Mockolate.Exceptions.MockException("The mock wraps a cache, so store the start value in the wrapped cache instead of using 'InitializeWith'.");
		          				}

		          				GetState(access.MockRegistry).Initialize(key, access.Scenario, value);
		          			}

		          			public global::Mockolate.Setup.IMethodSetup Returns(TItem value)
		          			{
		          				global::Mockolate.Setup.ReturnMethodSetup<bool, object, object?>.WithParameterCollection setup = Create(global::Mockolate.It.IsOut<object?>(() => value));
		          				((global::Mockolate.Setup.IReturnMethodSetup<bool, object, object?>)setup).Returns(true);
		          				return Register(setup);
		          			}

		          			public global::Mockolate.Setup.IMethodSetup Misses()
		          			{
		          				global::Mockolate.Setup.ReturnMethodSetup<bool, object, object?>.WithParameterCollection setup = Create(global::Mockolate.It.IsOut<object?>(() => null));
		          				((global::Mockolate.Setup.IReturnMethodSetup<bool, object, object?>)setup).Returns(false);
		          				return Register(setup);
		          			}

		          			public global::Mockolate.Setup.IMethodSetup Throws<TException>()
		          				where TException : global::System.Exception, new()
		          			{
		          				global::Mockolate.Setup.ReturnMethodSetup<bool, object, object?>.WithParameterCollection setup = Create(global::Mockolate.It.IsAnyOut<object?>());
		          				((global::Mockolate.Setup.IReturnMethodSetup<bool, object, object?>)setup).Throws<TException>();
		          				return Register(setup);
		          			}

		          			public global::Mockolate.Setup.IMethodSetup Throws(global::System.Exception exception)
		          			{
		          				global::Mockolate.Setup.ReturnMethodSetup<bool, object, object?>.WithParameterCollection setup = Create(global::Mockolate.It.IsAnyOut<object?>());
		          				((global::Mockolate.Setup.IReturnMethodSetup<bool, object, object?>)setup).Throws(exception);
		          				return Register(setup);
		          			}

		          			private global::Mockolate.Setup.ReturnMethodSetup<bool, object, object?>.WithParameterCollection Create(global::Mockolate.Parameters.IOutParameter<object?> value)
		          				=> new(access.MockRegistry, access.GetMemberName("TryGetValue"), new global::Mockolate.CovariantParameterAdapter<object>(key), (global::Mockolate.Parameters.IParameterMatch<object?>)value);

		          			private global::Mockolate.Setup.IMethodSetup Register(global::Mockolate.Setup.ReturnMethodSetup<bool, object, object?>.WithParameterCollection setup)
		          			{
		          				access.MockRegistry.SetupMethod(access.GetMemberId("TryGetValue"), access.Scenario, setup);
		          				return setup;
		          			}
		          		}
		          	}
		          }

		          #nullable disable annotations

		          """);
		return sb.ToString();
	}
}

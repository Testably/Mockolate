using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using Mockolate.Exceptions;
using Mockolate.Interactions;
using Mockolate.Setup;
#if !NET11_0_OR_GREATER
using Mockolate.Internals.Polyfills;
#endif

namespace Mockolate.Internals;

public partial class MockRegistry
{
	private IMockInteractions? _interactions;
	private readonly int _interactionMemberCount;

	/// <summary>
	///     Gets the collection of interactions recorded by the mock object.
	/// </summary>
	public IMockInteractions Interactions => _interactions ?? EnsureInteractions();

	private IMockInteractions EnsureInteractions()
		=> LazyInitializer.EnsureInitialized(ref _interactions,
			() => new MockInteractions(_interactionMemberCount, Behavior.SkipInteractionRecording));

	/// <summary>
	///     Clears all interactions recorded by the mock object.
	/// </summary>
	public void ClearAllInteractions()
		=> Interactions.Clear();

	/// <summary>
	///     Whether every interaction of the mock is verified, except for the calls of the
	///     <paramref name="ignoredNames" />.
	/// </summary>
	/// <remarks>
	///     An adapter ignores the calls that the code around the adapted calls makes itself, e.g. the calls of
	///     <c>ILogger.IsEnabled</c> before <c>ILogger.Log</c>.
	/// </remarks>
	/// <param name="ignoredNames">
	///     The names of the ignored calls; a name that ends with <c>&lt;</c> is the prefix of the names of a generic
	///     method.
	/// </param>
	public bool AreAllInteractionsVerified(params string[] ignoredNames)
	{
		foreach (IInteraction interaction in Interactions.GetUnverifiedInteractions())
		{
			if (interaction is not IMethodInteraction { Name: { } name, } || !IsIgnored(name))
			{
				return false;
			}
		}

		return true;

		bool IsIgnored(string name)
		{
			foreach (string ignoredName in ignoredNames)
			{
				if (ignoredName.EndsWith('<', StringComparison.Ordinal)
					? name.StartsWith(ignoredName, StringComparison.Ordinal)
					: string.Equals(name, ignoredName, StringComparison.Ordinal))
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	///     Shares the verifications of this registry and <paramref name="other" />, so that an interaction recorded
	///     on both counts as verified on both when a verification on either of them matched it.
	/// </summary>
	/// <param name="other">The registry that records some of the interactions of this registry as well.</param>
	public void ShareVerifiedInteractions(MockRegistry other)
	{
		if (Interactions is MockInteractions interactions &&
		    other.Interactions is MockInteractions otherInteractions)
		{
			interactions.ShareVerificationsWith(otherInteractions);
			otherInteractions.ShareVerificationsWith(interactions);
		}
	}

	/// <summary>
	///     Tracks the order of the calls across the <paramref name="mock" />, the <paramref name="other" /> mock and the
	///     <paramref name="more" /> mocks until the returned scope is disposed, so that <c>Then</c> can verify the order
	///     of calls on different mocks.
	/// </summary>
	/// <param name="mock">The mock that records its interactions in this registry.</param>
	/// <param name="other">The <c>Mock</c> property of another mock.</param>
	/// <param name="more">The <c>Mock</c> properties of further mocks.</param>
	/// <returns>The scope that ends the tracking when it is disposed.</returns>
	/// <exception cref="MockException">
	///     The call order of one of the mocks cannot be tracked or is already tracked.
	/// </exception>
	public IDisposable TrackCallOrder(IMock mock, IMock other, IMock[] more)
	{
		List<(string Name, MockInteractions Interactions)> mocks = [];
		Add(mock.ToString(), Interactions);
		AddHttpMessageHandler(mock);
		Add(other.ToString(), other.MockRegistry.Interactions);
		AddHttpMessageHandler(other);
		foreach (IMock another in more)
		{
			Add(another.ToString(), another.MockRegistry.Interactions);
			AddHttpMessageHandler(another);
		}

		return CallOrderTracker.Track(mocks);

		// The HTTP verifications of an HttpClient mock read the calls of its HttpMessageHandler mock, which records them
		// separately when it is a mock of a derived handler type.
		void AddHttpMessageHandler(IMock tracked)
		{
			if (tracked is HttpClient && tracked.MockRegistry.ConstructorParameters is { Length: > 0, } constructorParameters &&
			    constructorParameters[0] is HttpMessageHandler and IMock httpMessageHandlerMock)
			{
				Add(httpMessageHandlerMock.ToString(), httpMessageHandlerMock.MockRegistry.Interactions);
			}
		}

		void Add(string name, IMockInteractions interactions)
		{
			if (interactions is not MockInteractions mockInteractions)
			{
				throw new MockException(
					$"The call order of the {name} cannot be tracked, because it records its interactions in a {interactions.GetType()}.");
			}

			if (!mocks.Exists(tracked => ReferenceEquals(tracked.Interactions, mockInteractions)))
			{
				mocks.Add((name, mockInteractions));
			}
		}
	}

	/// <summary>
	///     Returns the current snapshot of default-scope method setups registered under the generator-emitted
	///     <paramref name="memberId" />, or <see langword="null" /> when no setup has been registered.
	/// </summary>
	/// <remarks>
	///     The returned array is immutable — callers may iterate it without a lock. Setups are appended in
	///     registration order, so callers interested in latest-registered-first should walk the array in reverse.
	///     This accessor only sees setups registered via the <c>SetupMethod(int, ...)</c> overloads; scenario-scoped
	///     and legacy string-keyed registrations are retrieved via <see cref="GetMethodSetups{T}(string)" />.
	/// </remarks>
	/// <param name="memberId">The generator-emitted member id.</param>
	/// <returns>The setups array for the member, or <see langword="null" /> when none are registered.</returns>
	public MethodSetup[]? GetMethodSetupSnapshot(int memberId)
	{
		MethodSetup[]?[]? table = Volatile.Read(ref _setupsByMemberId);
		if (table is null || (uint)memberId >= (uint)table.Length)
		{
			return null;
		}

		return table[memberId];
	}

	/// <summary>
	///     Returns the current snapshot of default-scope indexer setups registered under the generator-emitted
	///     <paramref name="memberId" />, or <see langword="null" /> when no setup has been registered.
	/// </summary>
	/// <remarks>
	///     The returned array is immutable — callers may iterate it without a lock. Setups are appended in
	///     registration order, so callers walking for latest-registered-first should iterate in reverse.
	/// </remarks>
	/// <param name="memberId">The generator-emitted member id.</param>
	/// <returns>The setups array for the member, or <see langword="null" /> when none are registered.</returns>
	public IndexerSetup[]? GetIndexerSetupSnapshot(int memberId)
	{
		IndexerSetup[]?[]? table = Volatile.Read(ref _indexerSetupsByMemberId);
		if (table is null || (uint)memberId >= (uint)table.Length)
		{
			return null;
		}

		return table[memberId];
	}

	/// <summary>
	///     Returns the current snapshot of default-scope event setups registered under the generator-emitted
	///     subscribe-side <paramref name="memberId" />, or <see langword="null" /> when no setup has been registered.
	/// </summary>
	/// <remarks>
	///     The returned array is immutable — callers may iterate it without a lock. Setups are appended in
	///     registration order. Both subscribe and unsubscribe dispatch consult this snapshot under the
	///     subscribe-side member id; the bucket is shared because a single <see cref="EventSetup" /> wires both
	///     directions.
	/// </remarks>
	/// <param name="memberId">The generator-emitted subscribe-side member id.</param>
	/// <returns>The setups array for the event, or <see langword="null" /> when none are registered.</returns>
	internal EventSetup[]? GetEventSetupSnapshot(int memberId)
	{
		EventSetup[]?[]? table = Volatile.Read(ref _eventSetupsByMemberId);
		if (table is null || (uint)memberId >= (uint)table.Length)
		{
			return null;
		}

		return table[memberId];
	}

	/// <summary>
	///     Returns the current default-scope property setup registered under the generator-emitted
	///     <paramref name="memberId" />, or <see langword="null" /> when no setup has been registered.
	/// </summary>
	/// <remarks>
	///     Property dispatch reads the snapshot via <see cref="GetProperty{TResult}(int, PropertyGetterAccess, System.Func{Mockolate.MockBehavior,TResult}, Func{TResult}?)" />
	///     and falls back to the cold path when the snapshot is empty, so this accessor is intended for
	///     diagnostics and tests that need to verify the fast-path table directly.
	/// </remarks>
	/// <param name="memberId">The generator-emitted member id for the property accessor.</param>
	/// <returns>The setup for the property, or <see langword="null" /> when none is registered.</returns>
	internal PropertySetup? GetPropertySetupSnapshot(int memberId)
	{
		PropertySetup?[]? table = Volatile.Read(ref _propertySetupsByMemberId);
		if (table is null || (uint)memberId >= (uint)table.Length)
		{
			return null;
		}

		return table[memberId];
	}

	/// <summary>
	///     Enumerates method setups of type <typeparamref name="T" /> matching <paramref name="methodName" />
	///     in latest-registered-first order, scenario-scoped setups before default-scope setups.
	/// </summary>
	/// <remarks>
	///     The caller iterates and evaluates each setup's matcher on the stack (passing ref-struct
	///     values where applicable), so no predicate closure is captured.
	///     Order: scenario-scoped dict (newest first), then default-scope memberId-keyed snapshot
	///     entries (newest first within each bucket, with buckets visited in memberId/index order),
	///     then default-scope hand-written dict entries. The caller is expected to stop on the first
	///     match so scenarios override the default scope.
	///     When the call stays entirely on the default scope and neither the snapshot table nor the
	///     dict has any entries, the empty-storage fast path returns <see cref="Array.Empty{T}" />
	///     directly so the dispatch hot path skips an iterator state-machine allocation per call.
	/// </remarks>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="methodName">The simple method name.</param>
	/// <returns>A lazy stream of matching setups, scenario-scoped first.</returns>
	public IEnumerable<T> GetMethodSetups<T>(string methodName) where T : MethodSetup
		=> GetMethodSetups<T>(methodName, alternativeMethodName: null);

	/// <summary>
	///     Enumerates method setups of type <typeparamref name="T" /> named <paramref name="methodName" /> or
	///     <paramref name="alternativeMethodName" />, in the order of <see cref="GetMethodSetups{T}(string)" />.
	/// </summary>
	/// <remarks>
	///     Lets a dispatch that accepts setups of two names pick the latest matching one across both names.
	/// </remarks>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="methodName">The simple method name.</param>
	/// <param name="alternativeMethodName">The other accepted method name.</param>
	/// <returns>A lazy stream of matching setups, scenario-scoped first.</returns>
	public IEnumerable<T> GetMethodSetups<T>(string methodName, string? alternativeMethodName) where T : MethodSetup
		=> GetMethodSetups<T>(-1, methodName, alternativeMethodName);

	/// <summary>
	///     Enumerates method setups of type <typeparamref name="T" /> named <paramref name="methodName" /> or
	///     <paramref name="alternativeMethodName" />, in the order of <see cref="GetMethodSetups{T}(string)" />, but
	///     searches the snapshot bucket of <paramref name="memberId" /> before the other buckets of the default scope.
	/// </summary>
	/// <remarks>
	///     Setups of one member are ordered newest first only within its bucket. A setup that is registered for several
	///     members, such as a setup for any type argument of overloads that share its signature, would otherwise win over
	///     a newer setup in the bucket of the called member.
	/// </remarks>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="memberId">The generator-emitted member id of the called method.</param>
	/// <param name="methodName">The simple method name.</param>
	/// <param name="alternativeMethodName">The other accepted method name.</param>
	/// <returns>A lazy stream of matching setups, scenario-scoped first.</returns>
	public IEnumerable<T> GetMethodSetups<T>(int memberId, string methodName, string? alternativeMethodName)
		where T : MethodSetup
	{
		MockSetups? setups = _setups;
		if (!string.IsNullOrEmpty(Scenario) && setups is not null &&
		    setups.TryGetScenario(Scenario, out MockScenarioSetup? scopedBucket))
		{
			return EnumerateScopedAndGlobalMethodSetups<T>(memberId, methodName, alternativeMethodName, scopedBucket);
		}

		MethodSetup[]?[]? snapshot = Volatile.Read(ref _setupsByMemberId);
		if (snapshot is null)
		{
			return setups is null
				? Array.Empty<T>()
				: setups.Methods.EnumerateByName<T>(methodName, alternativeMethodName);
		}

		return memberId < 0
			? EnumerateGlobalMethodSetups<T>(methodName, alternativeMethodName, snapshot, -1)
			: EnumerateMemberAndGlobalMethodSetups<T>(memberId, methodName, alternativeMethodName, snapshot);
	}

	private IEnumerable<T> EnumerateMemberAndGlobalMethodSetups<T>(int memberId, string methodName,
		string? alternativeMethodName, MethodSetup[]?[] snapshot) where T : MethodSetup
	{
		foreach (T setup in EnumerateBucketByName<T>(methodName, alternativeMethodName, snapshot, memberId))
		{
			yield return setup;
		}

		foreach (T setup in EnumerateGlobalMethodSetups<T>(methodName, alternativeMethodName, snapshot, memberId))
		{
			yield return setup;
		}
	}

	private static IEnumerable<T> EnumerateBucketByName<T>(string methodName, string? alternativeMethodName,
		MethodSetup[]?[] snapshot, int memberId) where T : MethodSetup
	{
		if ((uint)memberId >= (uint)snapshot.Length || snapshot[memberId] is not { } bucket)
		{
			yield break;
		}

		for (int i = bucket.Length - 1; i >= 0; i--)
		{
			if (bucket[i] is T typed && typed.HasName(methodName, alternativeMethodName))
			{
				yield return typed;
			}
		}
	}

	/// <summary>
	///     Enumerates the default-scope method setups of type <typeparamref name="T" /> matching
	///     <paramref name="methodName" />, in the order of <see cref="GetMethodSetups{T}(string)" />, but without
	///     the snapshot bucket of <paramref name="memberId" /> (see <see cref="GetMethodSetupSnapshot(int)" />).
	/// </summary>
	/// <remarks>
	///     Generator-emitted dispatch calls this only when no scenario is active and after it searched the
	///     snapshot bucket of <paramref name="memberId" /> for a setup of type <typeparamref name="T" /> without
	///     a match, so the matchers of that bucket are not evaluated a second time. When no other bucket holds a
	///     setup of type <typeparamref name="T" /> with the same name, the common case of an unmatched call
	///     returns the string-keyed setups, or <see langword="null" /> when there are none, so that it enumerates
	///     nothing.
	/// </remarks>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="memberId">The generator-emitted member id whose snapshot bucket was already searched.</param>
	/// <param name="methodName">The simple method name.</param>
	/// <returns>
	///     A lazy stream of the remaining default-scope setups, or <see langword="null" /> when there are none.
	/// </returns>
	public IEnumerable<T>? GetFallbackMethodSetups<T>(int memberId, string methodName) where T : MethodSetup
		=> GetFallbackMethodSetups<T>(memberId, methodName, alternativeMethodName: null);

	/// <summary>
	///     Enumerates the default-scope method setups of type <typeparamref name="T" /> named
	///     <paramref name="methodName" /> or <paramref name="alternativeMethodName" />, in the order of
	///     <see cref="GetFallbackMethodSetups{T}(int, string)" />.
	/// </summary>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="memberId">The generator-emitted member id whose snapshot bucket was already searched.</param>
	/// <param name="methodName">The simple method name.</param>
	/// <param name="alternativeMethodName">The other accepted method name.</param>
	/// <returns>
	///     A lazy stream of the remaining default-scope setups, or <see langword="null" /> when there are none.
	/// </returns>
	public IEnumerable<T>? GetFallbackMethodSetups<T>(int memberId, string methodName, string? alternativeMethodName)
		where T : MethodSetup
	{
		MethodSetup[]?[]? snapshot = Volatile.Read(ref _setupsByMemberId);
		if (snapshot is not null &&
		    HasNamedSetupInOtherBucket<T>(methodName, alternativeMethodName, memberId, snapshot))
		{
			return EnumerateGlobalMethodSetups<T>(methodName, alternativeMethodName, snapshot, memberId);
		}

		return _setups is { Methods.HasStorage: true, } setups
			? setups.Methods.EnumerateByName<T>(methodName, alternativeMethodName)
			: null;
	}

	private static bool HasNamedSetupInOtherBucket<T>(string methodName, string? alternativeMethodName, int memberId,
		MethodSetup[]?[] snapshot) where T : MethodSetup
	{
		MethodSetup[]? searched = GetBucket(snapshot, memberId);
		for (int b = 0; b < snapshot.Length; b++)
		{
			MethodSetup[]? bucket = snapshot[b];
			if (b == memberId || bucket is null)
			{
				continue;
			}

			foreach (MethodSetup setup in bucket)
			{
				if (setup is T && setup.HasName(methodName, alternativeMethodName) &&
				    !IsIn(searched, setup))
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	///     Enumerates the method setups of type <typeparamref name="T" /> named <paramref name="methodName" /> or
	///     <paramref name="alternativeMethodName" /> in the active scenario, newest first, or returns
	///     <see langword="null" /> when no scenario with setups is active.
	/// </summary>
	/// <remarks>
	///     Together with <see cref="GetDefaultMethodSetups{T}(int, string, string?)" />, it enumerates the setups of
	///     <see cref="GetMethodSetups{T}(int, string, string?)" /> while a scenario is active, but lets the caller tell
	///     the scopes apart, e.g. to prefer a setup for a specific type argument over one for any type argument only
	///     within one scope.
	/// </remarks>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="methodName">The simple method name.</param>
	/// <param name="alternativeMethodName">The other accepted method name.</param>
	/// <returns>A lazy stream of the scenario-scoped setups, or <see langword="null" />.</returns>
	public IEnumerable<T>? GetScenarioMethodSetups<T>(string methodName, string? alternativeMethodName)
		where T : MethodSetup
		=> !string.IsNullOrEmpty(Scenario) && _setups is { } setups &&
		   setups.TryGetScenario(Scenario, out MockScenarioSetup? scopedBucket)
			? scopedBucket.Methods.EnumerateByName<T>(methodName, alternativeMethodName)
			: null;

	/// <summary>
	///     Enumerates the default-scope method setups of type <typeparamref name="T" /> named
	///     <paramref name="methodName" /> or <paramref name="alternativeMethodName" />, in the order in which
	///     <see cref="GetMethodSetups{T}(int, string, string?)" /> enumerates them after the setups of an active scenario.
	/// </summary>
	/// <typeparam name="T">The concrete <see cref="MethodSetup" /> subtype to return.</typeparam>
	/// <param name="memberId">The generator-emitted member id of the called method.</param>
	/// <param name="methodName">The simple method name.</param>
	/// <param name="alternativeMethodName">The other accepted method name.</param>
	/// <returns>A lazy stream of the default-scope setups.</returns>
	public IEnumerable<T> GetDefaultMethodSetups<T>(int memberId, string methodName, string? alternativeMethodName)
		where T : MethodSetup
	{
		MethodSetup[]?[]? snapshot = Volatile.Read(ref _setupsByMemberId);
		if (snapshot is not null)
		{
			foreach (T setup in EnumerateBucketByName<T>(methodName, alternativeMethodName, snapshot, memberId))
			{
				yield return setup;
			}

			foreach (T setup in EnumerateSnapshotByName<T>(methodName, alternativeMethodName, snapshot, memberId))
			{
				yield return setup;
			}
		}

		if (_setups is { } setups)
		{
			foreach (T setup in setups.Methods.EnumerateByName<T>(methodName, alternativeMethodName))
			{
				yield return setup;
			}
		}
	}

	private IEnumerable<T> EnumerateScopedAndGlobalMethodSetups<T>(int memberId, string methodName,
		string? alternativeMethodName, MockScenarioSetup scopedBucket) where T : MethodSetup
	{
		foreach (T setup in scopedBucket.Methods.EnumerateByName<T>(methodName, alternativeMethodName))
		{
			yield return setup;
		}

		MethodSetup[]?[]? snapshot = Volatile.Read(ref _setupsByMemberId);
		if (snapshot is not null)
		{
			foreach (T setup in EnumerateBucketByName<T>(methodName, alternativeMethodName, snapshot, memberId))
			{
				yield return setup;
			}

			foreach (T setup in EnumerateSnapshotByName<T>(methodName, alternativeMethodName, snapshot, memberId))
			{
				yield return setup;
			}
		}

		foreach (T setup in Setup.Methods.EnumerateByName<T>(methodName, alternativeMethodName))
		{
			yield return setup;
		}
	}

	private IEnumerable<T> EnumerateGlobalMethodSetups<T>(string methodName, string? alternativeMethodName,
		MethodSetup[]?[] snapshot, int excludedMemberId) where T : MethodSetup
	{
		foreach (T setup in EnumerateSnapshotByName<T>(methodName, alternativeMethodName, snapshot, excludedMemberId))
		{
			yield return setup;
		}

		// Hand-written SetupMethod(MethodSetup) entries (e.g. the HttpClientExtensions pipeline) live
		// only in the root dict; when no MockSetups has been allocated there can be none, so the loop
		// is skipped entirely and never forces the lazy allocation.
		if (_setups is { } setups)
		{
			foreach (T setup in setups.Methods.EnumerateByName<T>(methodName, alternativeMethodName))
			{
				yield return setup;
			}
		}
	}

	private static IEnumerable<T> EnumerateSnapshotByName<T>(string methodName, string? alternativeMethodName,
		MethodSetup[]?[] snapshot, int excludedMemberId) where T : MethodSetup
	{
		// Walk every memberId bucket: the snapshot is keyed by member id, but a name-based caller
		// (scenario-active dispatch, ref-struct dispatch) doesn't know the id, so we filter by Name
		// after the type-test. The outer scan is proportional to snapshot.Length (the memberId table
		// size / mocked member count), not interaction count; the table may be sparse for a method.
		MethodSetup[]? searched = GetBucket(snapshot, excludedMemberId);
		for (int b = 0; b < snapshot.Length; b++)
		{
			MethodSetup[]? bucket = snapshot[b];
			if (b == excludedMemberId || bucket is null)
			{
				continue;
			}

			for (int i = bucket.Length - 1; i >= 0; i--)
			{
				if (bucket[i] is T typed && typed.HasName(methodName, alternativeMethodName) &&
				    !IsIn(searched, typed))
				{
					yield return typed;
				}
			}
		}
	}

	private static MethodSetup[]? GetBucket(MethodSetup[]?[] snapshot, int memberId)
		=> (uint)memberId < (uint)snapshot.Length ? snapshot[memberId] : null;

	// A setup for several members, such as one for any type argument of overloads that share its signature, is in the
	// bucket of each of them, and was already checked with the bucket of the called member.
	private static bool IsIn(MethodSetup[]? searched, MethodSetup setup)
		=> searched is not null && Array.IndexOf(searched, setup) >= 0;

	/// <summary>
	///     Returns the latest registered indexer setup of type <typeparamref name="T" /> that satisfies
	///     <paramref name="predicate" />, or <see langword="null" /> when no setup matches. Scenario-scoped setups
	///     take precedence over default-scope setups.
	/// </summary>
	/// <typeparam name="T">The concrete <see cref="IndexerSetup" /> subtype to return.</typeparam>
	/// <param name="predicate">Argument matcher applied to each candidate setup.</param>
	/// <returns>The matching setup, or <see langword="null" /> when none was found.</returns>
	internal T? GetIndexerSetup<T>(Func<T, bool> predicate) where T : IndexerSetup
	{
		// Stryker disable once String : TryGetScenario returns the root bucket when given a null or empty name, so replacing the IsNullOrEmpty guard with a null/empty comparison just re-searches the same global Indexers and produces the same result.
		if (!string.IsNullOrEmpty(Scenario) &&
		    Setup.TryGetScenario(Scenario, out MockScenarioSetup? scopedBucket))
		{
			T? scoped = scopedBucket.Indexers.GetMatching(predicate);
			if (scoped is not null)
			{
				return scoped;
			}
		}

		T? snapshot = GetMatchingIndexerSetupFromSnapshot(predicate);
		if (snapshot is not null)
		{
			return snapshot;
		}

		return Setup.Indexers.GetMatching(predicate);
	}

	/// <summary>
	///     Returns the latest registered indexer setup of type <typeparamref name="T" /> that matches the
	///     <paramref name="access" />, or <see langword="null" /> when no setup matches. Scenario-scoped setups take
	///     precedence over default-scope setups.
	/// </summary>
	/// <typeparam name="T">The concrete <see cref="IndexerSetup" /> subtype to return.</typeparam>
	/// <param name="access">The indexer access whose argument values must be matched.</param>
	/// <returns>The matching setup, or <see langword="null" /> when none was found.</returns>
	public T? GetIndexerSetup<T>(IndexerAccess access) where T : IndexerSetup
	{
		if (!string.IsNullOrEmpty(Scenario) &&
		    Setup.TryGetScenario(Scenario, out MockScenarioSetup? scopedBucket))
		{
			T? scoped = scopedBucket.Indexers.GetMatching<T>(access);
			if (scoped is not null)
			{
				return scoped;
			}
		}

		T? snapshot = GetMatchingIndexerSetupFromSnapshot<T>(access);
		if (snapshot is not null)
		{
			return snapshot;
		}

		return Setup.Indexers.GetMatching<T>(access);
	}

	private T? GetMatchingIndexerSetupFromSnapshot<T>(Func<T, bool> predicate) where T : IndexerSetup
	{
		IndexerSetup[]?[]? table = Volatile.Read(ref _indexerSetupsByMemberId);
		if (table is null)
		{
			return null;
		}

		// Walk every memberId bucket: the snapshot is keyed by member id, but predicate-based callers
		// don't know which id to consult, so we filter by type then by predicate. Buckets are walked
		// by ascending memberId/index order; within each bucket, reverse iteration means the latest
		// registration wins.
		for (int b = 0; b < table.Length; b++)
		{
			IndexerSetup[]? bucket = table[b];
			if (bucket is null)
			{
				continue;
			}

			for (int i = bucket.Length - 1; i >= 0; i--)
			{
				if (bucket[i] is T typed && predicate(typed))
				{
					return typed;
				}
			}
		}

		return null;
	}

	private T? GetMatchingIndexerSetupFromSnapshot<T>(IndexerAccess access) where T : IndexerSetup
	{
		IndexerSetup[]?[]? table = Volatile.Read(ref _indexerSetupsByMemberId);
		if (table is null)
		{
			return null;
		}

		for (int b = 0; b < table.Length; b++)
		{
			IndexerSetup[]? bucket = table[b];
			if (bucket is null)
			{
				continue;
			}

			for (int i = bucket.Length - 1; i >= 0; i--)
			{
				if (bucket[i] is T typed &&
				    ((IInteractiveIndexerSetup)typed).Matches(access))
				{
					return typed;
				}
			}
		}

		return null;
	}

	/// <summary>
	///     Handles the no-matching-setup fallback for an indexer getter: returns any previously stored value, throws
	///     when <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" />, or otherwise stores and
	///     returns the value of the <paramref name="defaultValueGenerator" />.
	/// </summary>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The indexer access whose arguments identify the record.</param>
	/// <param name="defaultValueGenerator">Cached factory invoked with the active <see cref="MockBehavior" /> when a default value is needed.</param>
	/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
	/// <returns>The stored value, or the freshly generated default.</returns>
	/// <exception cref="MockNotSetupException"><see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" /> and no value was previously stored for this access.</exception>
	public TResult GetIndexerFallback<TResult>(IndexerAccess access, Func<MockBehavior, TResult> defaultValueGenerator,
		int signatureIndex)
	{
		access.AttachStorage(Setup.Indexers.GetOrCreateStorage<TResult>(signatureIndex));
		if (access.TryFindStoredValue(out TResult stored))
		{
			return stored;
		}

		if (Behavior.ThrowWhenNotSetup)
		{
			throw new MockNotSetupException($"{access} was accessed without prior setup.");
		}

		TResult value = AutoMocks.Or(Behavior, defaultValueGenerator(Behavior), access);
		access.StoreValue(value);
		return value;
	}

	/// <summary>
	///     Invokes the getter flow of the given <paramref name="setup" /> for the given <paramref name="access" />,
	///     ensuring the indexer value storage is wired up before dispatching.
	/// </summary>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The indexer access whose arguments identify the record.</param>
	/// <param name="setup">The previously matched indexer setup.</param>
	/// <param name="defaultValueGenerator">Cached factory invoked with the active <see cref="MockBehavior" /> when a default value is needed.</param>
	/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
	/// <returns>The value produced by the setup.</returns>
	public TResult ApplyIndexerSetup<TResult>(IndexerAccess access, IndexerSetup setup,
		Func<MockBehavior, TResult> defaultValueGenerator, int signatureIndex)
	{
		access.AttachStorage(Setup.Indexers.GetOrCreateStorage<TResult>(signatureIndex));
		return setup.GetResult(access, Behavior, defaultValueGenerator);
	}

	/// <summary>
	///     Applies an indexer getter using a pre-computed <paramref name="baseValue" /> and an optional matching
	///     <paramref name="setup" />. Returns the final getter result.
	/// </summary>
	/// <remarks>
	///     When <paramref name="setup" /> is <see langword="null" />, returns any previously stored value or the
	///     <paramref name="baseValue" /> (which is then stored).
	/// </remarks>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The indexer access whose arguments identify the record.</param>
	/// <param name="setup">The matching indexer setup, or <see langword="null" /> to fall through to stored/base value.</param>
	/// <param name="baseValue">Value returned by the base-class indexer (or a caller-supplied default).</param>
	/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
	/// <returns>The final getter result.</returns>
	public TResult ApplyIndexerGetter<TResult>(IndexerAccess access, IndexerSetup? setup, TResult baseValue,
		int signatureIndex)
	{
		access.AttachStorage(Setup.Indexers.GetOrCreateStorage<TResult>(signatureIndex));
		if (setup is null)
		{
			if (access.TryFindStoredValue(out TResult stored))
			{
				return stored;
			}

			access.StoreValue(baseValue);
			return baseValue;
		}

		return setup.GetResult(access, Behavior, baseValue);
	}

	/// <summary>
	///     Applies an indexer getter using a lazy <paramref name="defaultValueGenerator" /> and an optional matching
	///     <paramref name="setup" />. Returns the final getter result.
	/// </summary>
	/// <remarks>
	///     When <paramref name="setup" /> is <see langword="null" />, returns any previously stored value, or (if
	///     <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" />) throws a
	///     <see cref="MockNotSetupException" />, otherwise stores and returns the <paramref name="defaultValueGenerator" />'s
	///     value.
	/// </remarks>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The indexer access whose arguments identify the record.</param>
	/// <param name="setup">The matching indexer setup, or <see langword="null" /> to fall through to stored/default value.</param>
	/// <param name="defaultValueGenerator">Lazy producer of the default value &#8212; only invoked when a default is actually needed.</param>
	/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
	/// <returns>The final getter result.</returns>
	/// <exception cref="MockNotSetupException"><paramref name="setup" /> is <see langword="null" />, <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" />, and no value was previously stored.</exception>
	internal TResult ApplyIndexerGetter<TResult>(IndexerAccess access, IndexerSetup? setup,
		Func<TResult> defaultValueGenerator, int signatureIndex)
	{
		access.AttachStorage(Setup.Indexers.GetOrCreateStorage<TResult>(signatureIndex));
		if (setup is null)
		{
			if (access.TryFindStoredValue(out TResult stored))
			{
				return stored;
			}

			if (Behavior.ThrowWhenNotSetup)
			{
				throw new MockNotSetupException($"{access} was accessed without prior setup.");
			}

			TResult value = defaultValueGenerator();
			access.StoreValue(value);
			return value;
		}

		return setup.GetResult(access, Behavior, defaultValueGenerator);
	}

	/// <summary>
	///     Applies an indexer setter for the given <paramref name="access" /> with the given <paramref name="value" />
	///     and optional matching <paramref name="setup" />.
	/// </summary>
	/// <typeparam name="TResult">The indexer's value type.</typeparam>
	/// <param name="access">The indexer access whose arguments identify the record.</param>
	/// <param name="setup">The matching indexer setup, or <see langword="null" /> to simply store the value.</param>
	/// <param name="value">The value being assigned.</param>
	/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
	/// <returns><see langword="true" /> when the base-class setter should be skipped.</returns>
	public bool ApplyIndexerSetter<TResult>(IndexerAccess access, IndexerSetup? setup, TResult value,
		int signatureIndex)
	{
		access.AttachStorage(Setup.Indexers.GetOrCreateStorage<TResult>(signatureIndex));
		if (setup is null)
		{
			access.StoreValue(value);
			return Behavior.SkipBaseClass;
		}

		setup.SetResult(access, Behavior, value);
		return setup.SkipBaseClass() ?? Behavior.SkipBaseClass;
	}

	/// <summary>
	///     Appends <paramref name="interaction" /> to the mock's recorded interactions.
	/// </summary>
	/// <remarks>
	///     Has no effect when <see cref="MockBehavior.SkipInteractionRecording" /> is <see langword="true" />.
	/// </remarks>
	/// <param name="interaction">The recorded interaction to append.</param>
	public void RegisterInteraction(IInteraction interaction)
	{
		if (!Behavior.SkipInteractionRecording)
		{
			Interactions.RegisterInteraction(interaction);
		}
	}

	private IEnumerable<EventSetup> GetEventSetupsByName(string name)
	{
		// Scenario-scoped setups override default scope when at least one matches the name. The
		// underlying GetByName already returns a materialized List, so a Count check is cheaper than
		// the lazy "did we yield anything?" flag pattern this used to track.
		if (!string.IsNullOrEmpty(Scenario) &&
		    Setup.TryGetScenario(Scenario, out MockScenarioSetup? scopedBucket))
		{
			List<EventSetup> scoped = scopedBucket.Events.GetByName(name);
			if (scoped.Count > 0)
			{
				return scoped;
			}
		}

		return EnumerateDefaultScopeEventSetupsByName(name);
	}

	/// <summary>
	///     Walks the memberId-keyed snapshot table for generator-emitted setups (the
	///     <c>SetupEvent(int, ...)</c> overloads bypass the dict), then the root dict for legacy
	///     <c>SetupEvent(EventSetup)</c> entries. The unsubscribe-side dispatch always lands here
	///     because the snapshot is keyed by subscribe id only — the bucket walk reunites it with its
	///     setup.
	/// </summary>
	private IEnumerable<EventSetup> EnumerateDefaultScopeEventSetupsByName(string name)
	{
		foreach (EventSetup setup in EnumerateEventSnapshotByName(name))
		{
			yield return setup;
		}

		foreach (EventSetup setup in Setup.Events.GetByName(name))
		{
			yield return setup;
		}
	}

	private IEnumerable<EventSetup> EnumerateEventSnapshotByName(string name)
	{
		EventSetup[]?[]? table = Volatile.Read(ref _eventSetupsByMemberId);
		if (table is null)
		{
			yield break;
		}

		foreach (EventSetup[]? bucket in table)
		{
			if (bucket is null)
			{
				continue;
			}

			foreach (EventSetup setup in bucket)
			{
				if (setup.Name.Equals(name, StringComparison.Ordinal))
				{
					yield return setup;
				}
			}
		}
	}

	/// <summary>
	///     Executes the getter flow for the property named <paramref name="propertyName" />, honoring configured
	///     setups and the active <see cref="MockBehavior" />.
	/// </summary>
	/// <typeparam name="TResult">The property's value type.</typeparam>
	/// <param name="propertyName">The simple property name.</param>
	/// <param name="defaultValueGenerator">Producer of the default value when no setup supplies one.</param>
	/// <param name="baseValueAccessor">Optional accessor for the base-class getter; when <see langword="null" /> only the default/initial value is considered.</param>
	/// <returns>The resolved getter value.</returns>
	/// <exception cref="MockNotSetupException">No setup exists for the property and <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" />.</exception>
	internal TResult GetProperty<TResult>(string propertyName, Func<TResult> defaultValueGenerator,
		Func<TResult>? baseValueAccessor)
	{
		IInteraction? interaction = null;
		if (!Behavior.SkipInteractionRecording)
		{
			interaction = Interactions.RegisterInteraction(
				new PropertyGetterAccess(propertyName));
		}

		return ResolveGetterInternal(propertyName, defaultValueGenerator, baseValueAccessor, interaction);
	}

	/// <summary>
	///     Singleton-aware overload of <see cref="GetProperty{TResult}(string, Func{TResult}, Func{TResult}?)" />.
	///     Records the shared <paramref name="access" /> singleton emitted by the source generator
	///     (one static instance per non-indexer property), avoiding the per-call
	///     <see cref="PropertyGetterAccess" /> allocation. Sharing one reference across recorded
	///     accesses is safe because the only reference-keyed bookkeeping in the codebase tolerates
	///     it — the <c>_verified</c> filter is all-or-nothing per matched property, and
	///     <c>Then</c> walks the snapshot positionally rather than mapping interactions to a
	///     position via a dictionary.
	/// </summary>
	/// <typeparam name="TResult">The property's value type.</typeparam>
	/// <param name="access">The shared <see cref="PropertyGetterAccess" /> singleton for the property.</param>
	/// <param name="defaultValueGenerator">Producer of the default value when no setup supplies one.</param>
	/// <param name="baseValueAccessor">Optional accessor for the base-class getter; when <see langword="null" /> only the default/initial value is considered.</param>
	/// <returns>The resolved getter value.</returns>
	/// <exception cref="MockNotSetupException">No setup exists for the property and <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" />.</exception>
	public TResult GetProperty<TResult>(PropertyGetterAccess access, Func<TResult> defaultValueGenerator,
		Func<TResult>? baseValueAccessor)
	{
		IInteraction? interaction = null;
		if (!Behavior.SkipInteractionRecording)
		{
			interaction = Interactions.RegisterInteraction(access);
		}

		return ResolveGetterInternal(access.Name, defaultValueGenerator, baseValueAccessor, interaction);
	}

	/// <summary>
	///     Allocation-free overload of <see cref="GetProperty{TResult}(PropertyGetterAccess, Func{TResult}, Func{TResult}?)" />
	///     that records the shared <paramref name="access" /> singleton emitted by the source generator,
	///     avoiding the per-call <see cref="PropertyGetterAccess" /> allocation. The
	///     <see cref="PropertyGetterRecords" /> stores only a sequence number per call and emits the
	///     same singleton for every recorded record on verification; the cold-path fall-through likewise
	///     registers the singleton.
	/// </summary>
	/// <remarks>
	///     Avoids the per-call closure allocation by accepting a static <see cref="Func{T, TResult}" /> that takes
	///     the active <see cref="MockBehavior" /> as its argument — the source generator emits a <see langword="static" />
	///     lambda so the C# compiler caches the delegate in a static field.
	/// </remarks>
	/// <typeparam name="TResult">The property's value type.</typeparam>
	/// <param name="memberId">The generator-emitted member id for the property getter.</param>
	/// <param name="access">The shared <see cref="PropertyGetterAccess" /> singleton for the property.</param>
	/// <param name="defaultValueGenerator">Cached factory invoked with the active <see cref="MockBehavior" /> when a default value is needed.</param>
	/// <param name="baseValueAccessor">Optional accessor for the base-class getter; when <see langword="null" /> only the default/initial value is considered. Pass <see langword="null" /> for the no-wrapping fast path.</param>
	/// <returns>The resolved getter value.</returns>
	/// <exception cref="MockNotSetupException">No setup exists for the property and <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" />.</exception>
	public TResult GetProperty<TResult>(int memberId, PropertyGetterAccess access,
		Func<MockBehavior, TResult> defaultValueGenerator, Func<TResult>? baseValueAccessor = null)
	{
		if (!Behavior.SkipInteractionRecording)
		{
			RecordPropertyGetter(memberId, access);
		}

		return ResolveProperty(memberId, access.Name, defaultValueGenerator, baseValueAccessor);
	}

	private TResult ResolveProperty<TResult>(int memberId, string propertyName,
		Func<MockBehavior, TResult> defaultValueGenerator, Func<TResult>? baseValueAccessor)
	{
		if (baseValueAccessor is not null || !string.IsNullOrEmpty(Scenario))
		{
			return ResolvePropertySlow(propertyName, defaultValueGenerator, baseValueAccessor);
		}

		// Hot path: setup registered via SetupProperty(int, ...), no scenario active, no base accessor.
		PropertySetup?[]? table = Volatile.Read(ref _propertySetupsByMemberId);
		if (table is not null && (uint)memberId < (uint)table.Length && table[memberId] is { } snapshot)
		{
			return ReadPropertySetup(snapshot, defaultValueGenerator);
		}

		TResult value = ResolvePropertySlow(propertyName, defaultValueGenerator, baseValueAccessor: null);
		PublishResolvedPropertySetup(memberId, propertyName);
		return value;
	}

	private TResult ReadPropertySetup<TResult>(PropertySetup setup,
		Func<MockBehavior, TResult> defaultValueGenerator)
	{
		if (!setup.IsValueInitialized)
		{
			// First read of a not-yet-initialized setup: seed it with the default value.
			// Mirrors ResolvePropertySetup's contract — without this the next read would
			// auto-init via the cold path and overwrite a value set by a prior setter.
			((IInteractivePropertySetup)setup).InitializeWith(defaultValueGenerator(Behavior));
		}

		if (setup is PropertySetup<TResult> typed)
		{
			return typed.InvokeGetterTyped();
		}

		if (setup is PropertySetup.Default<TResult> defaultSetup)
		{
			return defaultSetup.Value;
		}

		return setup.InvokeGetter(Behavior, defaultValueGenerator);
	}

	/// <summary>
	///     Indexes the setup that the cold path resolved for a property without a setup under its
	///     <paramref name="memberId" />, so that the next reads and writes take the hot path instead of
	///     looking the setup up by name again.
	/// </summary>
	private void PublishResolvedPropertySetup(int memberId, string propertyName)
	{
		if (memberId >= 0 && _setups is { } setups &&
		    setups.Properties.TryGetValue(propertyName, out PropertySetup? setup))
		{
			PublishPropertyToMemberIdBucket(memberId, setup);
		}
	}

	private TResult ResolvePropertySlow<TResult>(string propertyName,
		Func<MockBehavior, TResult> defaultValueGenerator, Func<TResult>? baseValueAccessor)
	{
		// Cold path: scenario, uninitialized snapshot, base-class wrapping, or legacy SetupProperty overload.
		// Bridge to the existing closure-based resolver via a per-call adapter — this allocation is
		// acceptable because we only land here outside the hot path. It lives in its own method, because
		// the closure captures a parameter and would otherwise be allocated on the hot path, too.
		MockBehavior behavior = Behavior;
		Func<TResult> bridge = () => defaultValueGenerator(behavior);
		return ResolveGetterInternal(propertyName, bridge, baseValueAccessor, interaction: null);
	}

	private void RecordPropertyGetter(int memberId, PropertyGetterAccess access)
	{
		if (memberId >= 0 && Interactions is MockInteractions mockInteractions)
		{
			PropertyGetterRecords.Append(mockInteractions, memberId, access);
			return;
		}

		Interactions.RegisterInteraction(access);
	}

	private TResult ResolveGetterInternal<TResult>(string propertyName, Func<TResult> defaultValueGenerator,
		Func<TResult>? baseValueAccessor, IInteraction? interaction)
	{
		PropertySetup matchingSetup;
		if (baseValueAccessor is null)
		{
			// Stryker disable once Boolean : forceReinit only matters when a base class accessor exists; on this branch there is none, so flipping it to true triggers an extra InitializeWith call that is gated by _isUserInitialized || _isInitialized and becomes a no-op.
			matchingSetup = ResolvePropertySetup(propertyName, defaultValueGenerator, baseValueAccessor: null, forceReinitWhenFound: false);

			return ((IInteractivePropertySetup)matchingSetup).InvokeGetter(interaction, Behavior,
				defaultValueGenerator);
		}

		ExceptionDispatchInfo? capturedBaseException = null;
		Func<TResult> safeBaseValueAccessor = () =>
		{
			try
			{
				return baseValueAccessor();
			}
			catch (Exception ex)
			{
				capturedBaseException = ExceptionDispatchInfo.Capture(ex);
				return default!;
			}
		};

		matchingSetup = ResolvePropertySetup(
			propertyName, defaultValueGenerator, safeBaseValueAccessor, forceReinitWhenFound: true);

		TResult result = ((IInteractivePropertySetup)matchingSetup).InvokeGetter(interaction, Behavior,
			defaultValueGenerator);

		capturedBaseException?.Throw();
		return result;
	}

	/// <summary>
	///     Executes the setter flow for the property named <paramref name="propertyName" />, honoring configured
	///     setups and the active <see cref="MockBehavior" />.
	/// </summary>
	/// <remarks>
	///     Returns a flag indicating whether the base-class setter should be skipped.
	/// </remarks>
	/// <typeparam name="T">The property's value type.</typeparam>
	/// <param name="propertyName">The simple property name.</param>
	/// <param name="value">The value being assigned.</param>
	/// <returns><see langword="true" /> when the base-class setter should be skipped.</returns>
	public bool SetProperty<T>(string propertyName, T value)
	{
		IInteraction? interaction = null;
		if (!Behavior.SkipInteractionRecording)
		{
			interaction = Interactions.RegisterInteraction(
				new PropertySetterAccess<T>(propertyName, value));
		}

		PropertySetup matchingSetup = ResolvePropertySetup<T>(propertyName, defaultValueGenerator: null, baseValueAccessor: null, forceReinitWhenFound: false);

		((IInteractivePropertySetup)matchingSetup).InvokeSetter(interaction, value, Behavior);
		return ((IInteractivePropertySetup)matchingSetup).SkipBaseClass() ?? Behavior.SkipBaseClass;
	}

	/// <summary>
	///     Member-id-keyed overload of <see cref="SetProperty{T}(string, T)" /> that records via the typed
	///     <see cref="PropertySetterRecords{T}" /> when the mock is wired to a
	///     <see cref="MockInteractions" />, falling back to the legacy list otherwise.
	/// </summary>
	/// <typeparam name="T">The property's value type.</typeparam>
	/// <param name="memberId">The generator-emitted member id for the property setter.</param>
	/// <param name="propertyName">The simple property name.</param>
	/// <param name="value">The value being assigned.</param>
	/// <returns><see langword="true" /> when the base-class setter should be skipped.</returns>
	internal bool SetProperty<T>(int memberId, string propertyName, T value)
	{
		if (!Behavior.SkipInteractionRecording)
		{
			RecordPropertySetter(memberId, propertyName, value);
		}

		// Stryker disable once Boolean : forceReinitWhenFound only has an observable effect when defaultValueGenerator is non-null. Here it is null, so the only side effect of flipping to true is an extra InitializeWith(null) call that early-returns under the _isUserInitialized || _isInitialized guard inside PropertySetup<T>.InitializeValue.
		PropertySetup matchingSetup = ResolvePropertySetup<T>(propertyName, defaultValueGenerator: null, baseValueAccessor: null, forceReinitWhenFound: false);

		((IInteractivePropertySetup)matchingSetup).InvokeSetter(invocation: null, value, Behavior);
		return ((IInteractivePropertySetup)matchingSetup).SkipBaseClass() ?? Behavior.SkipBaseClass;
	}

	/// <summary>
	///     Allocation-free overload of <see cref="SetProperty{T}(string, T)" /> that uses the
	///     member-id-keyed property setup snapshot for default-scope dispatch and bypasses the string-keyed
	///     dictionary scan when a snapshot setup is registered.
	/// </summary>
	/// <typeparam name="T">The property's value type.</typeparam>
	/// <param name="memberId">The generator-emitted member id for the property setter.</param>
	/// <param name="propertyName">The simple property name.</param>
	/// <param name="setterMemberId">The generator-emitted member id for the property setter accessor (for PropertySetterRecords dispatch).</param>
	/// <param name="value">The value being assigned.</param>
	/// <returns><see langword="true" /> when the base-class setter should be skipped.</returns>
	public bool SetProperty<T>(int memberId, int setterMemberId, string propertyName, T value)
	{
		if (!Behavior.SkipInteractionRecording)
		{
			RecordPropertySetter(setterMemberId, propertyName, value);
		}

		PropertySetup? matchingSetup = null;
		if (string.IsNullOrEmpty(Scenario))
		{
			PropertySetup?[]? table = Volatile.Read(ref _propertySetupsByMemberId);
			if (table is not null && (uint)memberId < (uint)table.Length)
			{
				matchingSetup = table[memberId];
			}
		}

		if (matchingSetup is not null)
		{
			if (!matchingSetup.IsValueInitialized)
			{
				// Mirror the OLD ResolvePropertySetup<T>(propertyName, null, null, false) call: mark the
				// setup as initialized without overwriting _value, so a subsequent reader's IsValueInitialized
				// check short-circuits to the value about to be written below.
				((IInteractivePropertySetup)matchingSetup).InitializeWith(value: null);
			}
		}
		else
		{
			// Stryker disable once Boolean : same equivalence as the SetProperty(int, string, T) path — defaultValueGenerator is null here, so flipping forceReinit only triggers an InitializeWith(null) call that early-returns under the _isUserInitialized || _isInitialized guard.
			matchingSetup = ResolvePropertySetup<T>(propertyName, defaultValueGenerator: null, baseValueAccessor: null, forceReinitWhenFound: false);
			if (string.IsNullOrEmpty(Scenario))
			{
				PublishResolvedPropertySetup(memberId, propertyName);
			}
		}

		// The exact types skip the generic virtual call; a derived setup may override the setter flow.
		if (matchingSetup.GetType() == typeof(PropertySetup<T>))
		{
			((PropertySetup<T>)matchingSetup).InvokeSetterTyped(value);
		}
		else
		{
			if (matchingSetup is PropertySetup.Default<T> defaultSetup)
			{
				defaultSetup.Value = value;
				return Behavior.SkipBaseClass;
			}

			((IInteractivePropertySetup)matchingSetup).InvokeSetter(invocation: null, value, Behavior);
		}

		return ((IInteractivePropertySetup)matchingSetup).SkipBaseClass() ?? Behavior.SkipBaseClass;
	}

	private void RecordPropertySetter<T>(int memberId, string propertyName, T value)
	{
		if (memberId >= 0 && Interactions is MockInteractions mockInteractions)
		{
			PropertySetterRecords<T>.Append(mockInteractions, memberId, propertyName, value);
			return;
		}

		Interactions.RegisterInteraction(new PropertySetterAccess<T>(propertyName, value));
	}

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
	private PropertySetup ResolvePropertySetup<TResult>(
		string propertyName,
		Func<TResult>? defaultValueGenerator,
		Func<TResult>? baseValueAccessor,
		bool forceReinitWhenFound)
	{
		bool hasGeneratedValue = false;
		TResult generatedValue = default!;
		PropertySetup? existingSetup = null;
		if (!string.IsNullOrEmpty(Scenario) &&
		    Setup.TryGetScenario(Scenario, out MockScenarioSetup? scopedBucket) &&
		    scopedBucket.Properties.TryGetValue(propertyName, out PropertySetup? scopedSetup))
		{
			existingSetup = scopedSetup;
		}

		if (existingSetup is null && !Setup.Properties.TryGetValue(propertyName, out existingSetup))
		{
			if (Behavior.ThrowWhenNotSetup)
			{
				throw new MockNotSetupException(
					$"The property '{propertyName}' was accessed without prior setup.");
			}

			existingSetup = Setup.Properties.Add(new PropertySetup.Default<TResult>(propertyName, GetInitialValue()));
			// A user setup that was added concurrently still needs its initial value.
			if (existingSetup is PropertySetup.Default)
			{
				return existingSetup;
			}
		}

		if (forceReinitWhenFound || !existingSetup.IsValueInitialized)
		{
			object? initialValue;
			if (defaultValueGenerator is null)
			{
				initialValue = null;
			}
			else
			{
				bool skipBase = ((IInteractivePropertySetup)existingSetup).SkipBaseClass() ?? Behavior.SkipBaseClass;
				if (!skipBase && baseValueAccessor is not null)
				{
					initialValue = baseValueAccessor.Invoke();
				}
				else
				{
					if (existingSetup.IsValueInitialized)
					{
						// The setup ignores a new initial value, so none is generated, e.g. a new auto-mock on every read.
						return existingSetup;
					}

					initialValue = hasGeneratedValue ? generatedValue : defaultValueGenerator();
				}
			}

			((IInteractivePropertySetup)existingSetup).InitializeWith(initialValue);
		}

		return existingSetup;

		TResult GetInitialValue()
		{
			if (defaultValueGenerator is null)
			{
				return default!;
			}

			if (!Behavior.SkipBaseClass && baseValueAccessor is not null)
			{
				return baseValueAccessor.Invoke();
			}

			generatedValue = defaultValueGenerator();
			hasGeneratedValue = true;
			return generatedValue;
		}
	}
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high

	/// <summary>
	///     Records a subscription to the event named <paramref name="name" /> and fires registered
	///     <c>OnSubscribed</c> callbacks.
	/// </summary>
	/// <param name="name">The simple event name.</param>
	/// <param name="target">The subscribing handler's target (<see langword="null" /> for static methods).</param>
	/// <param name="method">The subscribing handler's method.</param>
	/// <exception cref="MockException"><paramref name="method" /> is <see langword="null" />.</exception>
	public void AddEvent(string name, object? target, MethodInfo? method)
	{
		if (method is null)
		{
			throw new MockException("The method of an event subscription may not be null.");
		}

		if (!Behavior.SkipInteractionRecording)
		{
			Interactions.RegisterInteraction(new EventSubscription(name, target, method));
		}

		foreach (EventSetup setup in GetEventSetupsByName(name))
		{
			setup.InvokeSubscribed(target, method);
		}
	}

	/// <summary>
	///     Member-id-keyed overload of <see cref="AddEvent(string, object?, MethodInfo?)" /> that records via the
	///     typed <see cref="EventRecords" /> when the mock is wired to a <see cref="MockInteractions" />,
	///     falling back to the legacy list otherwise.
	/// </summary>
	/// <param name="memberId">The generator-emitted member id for the event subscribe.</param>
	/// <param name="name">The simple event name.</param>
	/// <param name="target">The subscribing handler's target (<see langword="null" /> for static methods).</param>
	/// <param name="method">The subscribing handler's method.</param>
	/// <exception cref="MockException"><paramref name="method" /> is <see langword="null" />.</exception>
	public void AddEvent(int memberId, string name, object? target, MethodInfo? method)
	{
		if (method is null)
		{
			throw new MockException("The method of an event subscription may not be null.");
		}

		if (!Behavior.SkipInteractionRecording)
		{
			RecordEvent(memberId, name, target, method, isSubscribe: true);
		}

		// Hot path: setups registered via SetupEvent(int, ...), no scenario active.
		// The snapshot is keyed off the subscribe-side member id (the value the proxy passes here),
		// so a non-null snapshot replaces the string-keyed dictionary scan entirely.
		if (string.IsNullOrEmpty(Scenario))
		{
			EventSetup[]? snapshot = GetEventSetupSnapshot(memberId);
			if (snapshot is not null)
			{
				for (int i = 0; i < snapshot.Length; i++)
				{
					snapshot[i].InvokeSubscribed(target, method);
				}

				return;
			}
		}

		foreach (EventSetup setup in GetEventSetupsByName(name))
		{
			setup.InvokeSubscribed(target, method);
		}
	}

	/// <summary>
	///     Records an unsubscription from the event named <paramref name="name" /> and fires registered
	///     <c>OnUnsubscribed</c> callbacks.
	/// </summary>
	/// <param name="name">The simple event name.</param>
	/// <param name="target">The unsubscribing handler's target (<see langword="null" /> for static methods).</param>
	/// <param name="method">The unsubscribing handler's method.</param>
	/// <exception cref="MockException"><paramref name="method" /> is <see langword="null" />.</exception>
	public void RemoveEvent(string name, object? target, MethodInfo? method)
	{
		if (method is null)
		{
			throw new MockException("The method of an event unsubscription may not be null.");
		}

		if (!Behavior.SkipInteractionRecording)
		{
			Interactions.RegisterInteraction(new EventUnsubscription(name, target, method));
		}

		foreach (EventSetup setup in GetEventSetupsByName(name))
		{
			setup.InvokeUnsubscribed(target, method);
		}
	}

	/// <summary>
	///     Member-id-keyed overload of <see cref="RemoveEvent(string, object?, MethodInfo?)" /> that records via
	///     the typed <see cref="EventRecords" /> when the mock is wired to a <see cref="MockInteractions" />,
	///     falling back to the legacy list otherwise.
	/// </summary>
	/// <param name="memberId">The generator-emitted member id for the event unsubscribe.</param>
	/// <param name="name">The simple event name.</param>
	/// <param name="target">The unsubscribing handler's target (<see langword="null" /> for static methods).</param>
	/// <param name="method">The unsubscribing handler's method.</param>
	/// <exception cref="MockException"><paramref name="method" /> is <see langword="null" />.</exception>
	public void RemoveEvent(int memberId, string name, object? target, MethodInfo? method)
	{
		if (method is null)
		{
			throw new MockException("The method of an event unsubscription may not be null.");
		}

		if (!Behavior.SkipInteractionRecording)
		{
			RecordEvent(memberId, name, target, method, isSubscribe: false);
		}

		// Hot path: setups registered via SetupEvent(int, ...), no scenario active. The proxy passes the
		// unsubscribe-side member id here; a snapshot is only present when the source generator emitted the
		// fast SetupEvent(int, ...) overload AND keyed it under this same id. Today only the subscribe id
		// participates, so the dictionary fall-through still serves the unsubscribe path.
		if (string.IsNullOrEmpty(Scenario))
		{
			EventSetup[]? snapshot = GetEventSetupSnapshot(memberId);
			if (snapshot is not null)
			{
				for (int i = 0; i < snapshot.Length; i++)
				{
					snapshot[i].InvokeUnsubscribed(target, method);
				}

				return;
			}
		}

		foreach (EventSetup setup in GetEventSetupsByName(name))
		{
			setup.InvokeUnsubscribed(target, method);
		}
	}

	private void RecordEvent(int memberId, string name, object? target, MethodInfo method, bool isSubscribe)
	{
		if (memberId >= 0 && Interactions is MockInteractions mockInteractions)
		{
			EventRecords.Append(mockInteractions, memberId,
				isSubscribe ? EventRecordKind.Subscribe : EventRecordKind.Unsubscribe, name, target, method);
			return;
		}

		if (isSubscribe)
		{
			Interactions.RegisterInteraction(new EventSubscription(name, target, method));
		}
		else
		{
			Interactions.RegisterInteraction(new EventUnsubscription(name, target, method));
		}
	}
}

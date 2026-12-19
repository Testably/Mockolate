using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Mockolate.Exceptions;
using Mockolate.Interactions;
using Mockolate.Parameters;
using Mockolate.Setup;
using Mockolate.Verify;

namespace Mockolate.Internals;

public partial class MockRegistry
{
	/// <summary>
	///     Counts invocations of the method named <paramref name="methodName" /> on <paramref name="subject" /> whose
	///     recorded interaction satisfies <paramref name="predicate" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type; returned to the caller so chaining can continue.</typeparam>
	/// <typeparam name="TMethod">The concrete <see cref="IMethodInteraction" /> subtype to filter on.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="methodName">The simple method name (e.g. <c>"Greet"</c>).</param>
	/// <param name="predicate">Argument predicate applied to each matching interaction.</param>
	/// <param name="expectation">Factory producing the expectation description used in failure messages.</param>
	/// <returns>A verification result exposing <c>AnyParameters()</c> in addition to the usual terminators.</returns>
	internal VerificationResult<T>.IgnoreParameters VerifyMethod<T, TMethod>(T subject, string methodName, Func<TMethod, bool> predicate, Func<string> expectation) where TMethod : IMethodInteraction
	{
		return new VerificationResult<T>.IgnoreParameters(
			subject,
			Interactions,
			methodName,
			Predicate,
			OverloadFilter,
			InvokedMethodExpectation(expectation));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is TMethod method && predicate(method);
		}

		[DebuggerNonUserCode]
		static bool OverloadFilter(IInteraction interaction)
		{
			return interaction is TMethod;
		}
	}

	/// <summary>
	///     Member-id-keyed fast-path overload of
	///     <see cref="VerifyMethod{T, TMethod}(T, string, Func{TMethod, bool}, Func{string})" />. When the mock is
	///     wired to a <see cref="MockInteractions" /> with typed records of the member <paramref name="memberId" />, the
	///     resulting <see cref="VerificationResult{T}.IgnoreParameters" /> walks only those records instead of the
	///     full shared interaction list. Falls back to the legacy full-list scan otherwise.
	/// </summary>
	/// <typeparam name="T">The verification facade type; returned to the caller so chaining can continue.</typeparam>
	/// <typeparam name="TMethod">The concrete <see cref="IMethodInteraction" /> subtype to filter on.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="memberId">The generator-emitted member id for the method.</param>
	/// <param name="methodName">The simple method name (e.g. <c>"Greet"</c>).</param>
	/// <param name="predicate">Argument predicate applied to each matching interaction.</param>
	/// <param name="expectation">Factory producing the expectation description used in failure messages.</param>
	public VerificationResult<T>.IgnoreParameters VerifyMethod<T, TMethod>(T subject, int memberId, string methodName, Func<TMethod, bool> predicate, Func<string> expectation) where TMethod : IMethodInteraction
	{
		MemberRecords? records = TryGetRecords(memberId);
		if (records is null)
		{
			return VerifyMethod(subject, methodName, predicate, expectation);
		}

		return new VerificationResult<T>.IgnoreParameters(
			subject,
			Interactions,
			records,
			methodName,
			Predicate,
			InvokedMethodExpectation(expectation));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is TMethod method && predicate(method);
		}
	}

	/// <summary>
	///     Counts invocations of the generic method <paramref name="genericMethodName" /> with
	///     <paramref name="parameterCount" /> parameters, for any type argument, whose arguments satisfy
	///     <paramref name="predicate" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type; returned to the caller so chaining can continue.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="genericMethodName">
	///     The name of the open generic method with a comma for each further type parameter (e.g.
	///     <c>"Send&lt;,&gt;"</c>).
	/// </param>
	/// <param name="parameterCount">The number of parameters of the method.</param>
	/// <param name="isCallOf">
	///     Recognizes the calls of the method, when other overloads have the same name and as many type parameters and
	///     parameters; otherwise <see langword="null" />.
	/// </param>
	/// <param name="predicate">Argument predicate applied to each call of the method.</param>
	/// <param name="expectation">Factory producing the expectation description used in failure messages.</param>
	public VerificationResult<T> VerifyGenericMethod<T>(T subject, string genericMethodName, int parameterCount,
		Func<IMethodInvocationParameters, bool>? isCallOf, Func<IMethodInvocationParameters, bool> predicate,
		Func<string> expectation)
	{
		return new VerificationResult<T>(subject, Interactions, Predicate, InvokedMethodExpectation(expectation));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return GenericMethodInvocations.TryGetInvocation(interaction, genericMethodName, parameterCount,
				       isCallOf, out IMethodInvocationParameters invocation) &&
			       predicate(invocation);
		}
	}

	/// <summary>
	///     Counts getter accesses of the property named <paramref name="propertyName" /> on <paramref name="subject" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="propertyName">The simple property name.</param>
	/// <returns>A verification result pending a count terminator (e.g. <c>.Once()</c>).</returns>
	internal VerificationResult<T> VerifyProperty<T>(T subject, string propertyName)
	{
		return new VerificationResult<T>(subject,
			Interactions,
			Predicate,
			GotPropertyExpectation(propertyName));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is PropertyGetterAccess property &&
			       property.Name.Equals(propertyName, StringComparison.Ordinal);
		}
	}

	/// <summary>
	///     Counts setter accesses of the property named <paramref name="propertyName" /> on <paramref name="subject" />
	///     where the assigned value matches <paramref name="value" />.
	/// </summary>
	/// <typeparam name="TSubject">The verification facade type.</typeparam>
	/// <typeparam name="TValue">The property's type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="propertyName">The simple property name.</param>
	/// <param name="value">Parameter matcher evaluated against the assigned value.</param>
	/// <returns>A verification result pending a count terminator.</returns>
	internal VerificationResult<TSubject> VerifyProperty<TSubject, TValue>(TSubject subject, string propertyName,
		IParameterMatch<TValue> value)
	{
		return new VerificationResult<TSubject>(subject,
			Interactions,
			Predicate,
			SetPropertyExpectation(propertyName, value));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is PropertySetterAccess<TValue> property &&
			       property.Name.Equals(propertyName, StringComparison.Ordinal) &&
			       value.Matches(property.Value);
		}
	}

	/// <summary>
	///     Counts invocations on <paramref name="subject" /> that match the <paramref name="methodSetup" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="methodSetup">An existing method setup. Must also implement <see cref="IVerifiableMethodSetup" />.</param>
	/// <returns>A verification result pending a count terminator.</returns>
	/// <exception cref="MockException"><paramref name="methodSetup" /> does not implement <see cref="IVerifiableMethodSetup" />.</exception>
	public VerificationResult<T> Method<T>(T subject, IMethodSetup methodSetup)
	{
		if (methodSetup is not IVerifiableMethodSetup verifiableMethodSetup)
		{
			throw new MockException("The setup is not verifiable.");
		}

		if (methodSetup is IMethodSetupForAnyTypeArguments)
		{
			return new VerificationResult<T>(subject, Interactions, Predicate, InvokedMethodSetupExpectation(methodSetup));
		}

		return new VerificationResult<T>.IgnoreParameters(
			subject,
			Interactions,
			methodSetup.Name,
			Predicate,
			InvokedMethodSetupExpectation(methodSetup));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is IMethodInteraction methodInteraction &&
			       verifiableMethodSetup.Matches(methodInteraction);
		}
	}

	/// <summary>
	///     Counts indexer getter accesses on <paramref name="subject" /> whose recorded interaction satisfies
	///     <paramref name="gotPredicate" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="gotPredicate">Predicate evaluated against each recorded interaction.</param>
	/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
	/// <returns>A verification result pending a count terminator.</returns>
	internal VerificationResult<T> IndexerGot<T>(T subject,
		Func<IInteraction, bool> gotPredicate,
		Func<string> parametersDescription)
		=> new(subject,
			Interactions,
			gotPredicate,
			GotIndexerExpectation(parametersDescription));

	/// <summary>
	///     Member-id-keyed fast-path overload of
	///     <see cref="IndexerGot{T}(T, Func{IInteraction, bool}, Func{string})" />. Walks only the typed indexer
	///     getter records when the mock is wired to a <see cref="MockInteractions" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="memberId">The generator-emitted member id for the indexer getter.</param>
	/// <param name="gotPredicate">Predicate evaluated against each recorded interaction.</param>
	/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
	public VerificationResult<T> IndexerGot<T>(T subject, int memberId,
		Func<IInteraction, bool> gotPredicate,
		Func<string> parametersDescription)
		=> new(subject,
			Interactions,
			TryGetRecords(memberId),
			gotPredicate,
			GotIndexerExpectation(parametersDescription));

	/// <summary>
	///     Counts indexer setter accesses on <paramref name="subject" /> where the recorded interaction matches
	///     <paramref name="setPredicate" /> and the assigned value matches <paramref name="value" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <typeparam name="TValue">The indexer's value type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="setPredicate">Predicate evaluated against each recorded interaction and the expected value matcher.</param>
	/// <param name="value">Parameter matcher evaluated against the assigned value.</param>
	/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
	/// <returns>A verification result pending a count terminator.</returns>
	internal VerificationResult<T> IndexerSet<T, TValue>(T subject,
		Func<IInteraction, IParameterMatch<TValue>, bool> setPredicate,
		IParameterMatch<TValue> value,
		Func<string> parametersDescription)
	{
		return new VerificationResult<T>(subject,
			Interactions,
			Predicate,
			SetIndexerExpectation(parametersDescription, value));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return setPredicate(interaction, value);
		}
	}

	/// <summary>
	///     Member-id-keyed fast-path overload of
	///     <see cref="IndexerSet{T, TValue}(T, Func{IInteraction, IParameterMatch{TValue}, bool}, IParameterMatch{TValue}, Func{string})" />.
	///     Walks only the typed indexer setter records when the mock is wired to a <see cref="MockInteractions" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <typeparam name="TValue">The indexer's value type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="memberId">The generator-emitted member id for the indexer setter.</param>
	/// <param name="setPredicate">Predicate evaluated against each recorded interaction and the expected value matcher.</param>
	/// <param name="value">Parameter matcher evaluated against the assigned value.</param>
	/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
	public VerificationResult<T> IndexerSet<T, TValue>(T subject, int memberId,
		Func<IInteraction, IParameterMatch<TValue>, bool> setPredicate,
		IParameterMatch<TValue> value,
		Func<string> parametersDescription)
	{
		return new VerificationResult<T>(subject,
			Interactions,
			TryGetRecords(memberId),
			Predicate,
			SetIndexerExpectation(parametersDescription, value));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return setPredicate(interaction, value);
		}
	}

	/// <summary>
	///     Counts subscriptions (<c>+=</c>) to the event named <paramref name="eventName" /> on <paramref name="subject" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="eventName">The simple event name.</param>
	/// <returns>A verification result pending a count terminator.</returns>
	internal VerificationResult<T> SubscribedTo<T>(T subject, string eventName)
	{
		return new VerificationResult<T>(subject, Interactions,
			Predicate,
			SubscribedToEventExpectation(eventName));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is EventSubscription @event &&
			       @event.Name.Equals(eventName, StringComparison.Ordinal);
		}
	}

	/// <summary>
	///     Counts unsubscriptions (<c>-=</c>) from the event named <paramref name="eventName" /> on <paramref name="subject" />.
	/// </summary>
	/// <typeparam name="T">The verification facade type.</typeparam>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="eventName">The simple event name.</param>
	/// <returns>A verification result pending a count terminator.</returns>
	internal VerificationResult<T> UnsubscribedFrom<T>(T subject, string eventName)
	{
		return new VerificationResult<T>(subject, Interactions,
			Predicate,
			UnsubscribedFromEventExpectation(eventName));

		[DebuggerNonUserCode]
		bool Predicate(IInteraction interaction)
		{
			return interaction is EventUnsubscription @event &&
			       @event.Name.Equals(eventName, StringComparison.Ordinal);
		}
	}

	/// <summary>
	///     Typed fast-path Verify for parameterless methods. Walks the typed
	///     <see cref="MethodRecords" /> via <see cref="IRecordCountSource" /> so count terminators
	///     run allocation-free.
	/// </summary>
	public VerificationResult<T>.IgnoreParameters VerifyMethod<T>(T subject, int memberId, string methodName,
		Func<string> expectation)
	{
		if (TryGetRecords(memberId, static (f, id) => new MethodRecords(f, id)) is { } typed)
		{
			return new Method0CountSource<T>(subject, Interactions, typed, methodName,
				expectation, static (_, e) => InvokedMethodText(e));
		}

		return VerifyMethod<T, IMethodInteraction>(subject, methodName, _ => true, expectation);
	}

	/// <summary>
	///     Typed fast-path Verify for property getter accesses.
	/// </summary>
	internal VerificationResult<T> VerifyPropertyTyped<T>(T subject, int memberId, string propertyName)
	{
		if (TryGetRecords(memberId, static (f, id) => new PropertyGetterRecords(f, id)) is { } typed)
		{
			return new PropertyGetterCountSource<T>(subject, Interactions, typed,
				propertyName, static (_, name) => GotPropertyText(name));
		}

		return VerifyProperty(subject, propertyName);
	}

	/// <summary>
	///     Typed fast-path Verify for property setter accesses.
	/// </summary>
	internal VerificationResult<TSubject> VerifyPropertyTyped<TSubject, TValue>(TSubject subject, int memberId,
		string propertyName, IParameterMatch<TValue> value)
	{
		if (TryGetRecords(memberId, static (f, id) => new PropertySetterRecords<TValue>(f, id)) is { } typed)
		{
			return new PropertySetterCountSource<TSubject, TValue>(subject, Interactions, typed, value,
				propertyName, static (state, name)
					=> SetPropertyText(name, ((PropertySetterCountSource<TSubject, TValue>)state!).Value));
		}

		return VerifyProperty(subject, propertyName, value);
	}

	/// <summary>
	///     Typed fast-path Verify for event subscribe.
	/// </summary>
	internal VerificationResult<T> SubscribedToTyped<T>(T subject, int memberId, string eventName)
	{
		if (TryGetRecords(memberId, static (f, id) => new EventRecords(f, id)) is { } typed)
		{
			return new EventCountSource<T>(subject, Interactions, typed,
				eventName, static (_, name) => SubscribedToEventText(name));
		}

		return SubscribedTo(subject, eventName);
	}

	/// <summary>
	///     Typed fast-path Verify for event unsubscribe.
	/// </summary>
	internal VerificationResult<T> UnsubscribedFromTyped<T>(T subject, int memberId, string eventName)
	{
		if (TryGetRecords(memberId, static (f, id) => new EventRecords(f, id)) is { } typed)
		{
			return new EventCountSource<T>(subject, Interactions, typed,
				eventName, static (_, name) => UnsubscribedFromEventText(name));
		}

		return UnsubscribedFrom(subject, eventName);
	}

	private static VerificationExpectation InvokedMethodExpectation(Func<string> expectation)
		=> new(expectation, argument: null, static (state, _) => InvokedMethodText(state));

	private static VerificationExpectation InvokedMethodSetupExpectation(IMethodSetup methodSetup)
		=> new(methodSetup, argument: null, static (state, _) => $"invoked method {state}");

	private static VerificationExpectation GotPropertyExpectation(string propertyName)
		=> new(propertyName, argument: null, static (state, _) => GotPropertyText(state));

	private static VerificationExpectation SetPropertyExpectation(string propertyName, object value)
		=> new(propertyName, value, static (state, value) => SetPropertyText(state, value));

	private static VerificationExpectation GotIndexerExpectation(Func<string> parametersDescription)
		=> new(parametersDescription, argument: null, static (state, _) => GotIndexerText(state));

	private static VerificationExpectation SetIndexerExpectation(Func<string> parametersDescription, object value)
		=> new(parametersDescription, value, static (state, value) => SetIndexerText(state, value));

	private static VerificationExpectation SubscribedToEventExpectation(string eventName)
		=> new(eventName, argument: null, static (state, _) => SubscribedToEventText(state));

	private static VerificationExpectation UnsubscribedFromEventExpectation(string eventName)
		=> new(eventName, argument: null, static (state, _) => UnsubscribedFromEventText(state));

	private static string InvokedMethodText(object? expectation)
		=> $"invoked method {((Func<string>)expectation!)()}";

	private static string GotPropertyText(object? propertyName)
		=> $"got property {((string)propertyName!).SubstringAfterLast('.')}";

	private static string SetPropertyText(object? propertyName, object? value)
		=> $"set property {((string)propertyName!).SubstringAfterLast('.')} to {value}";

	private static string GotIndexerText(object? parametersDescription)
		=> $"got indexer {((Func<string>)parametersDescription!)()}";

	private static string SetIndexerText(object? parametersDescription, object? value)
		=> $"set indexer {((Func<string>)parametersDescription!)()} to {value}";

	private static string SubscribedToEventText(object? eventName)
		=> $"subscribed to event {((string)eventName!).SubstringAfterLast('.')}";

	private static string UnsubscribedFromEventText(object? eventName)
		=> $"unsubscribed from event {((string)eventName!).SubstringAfterLast('.')}";

	/// <summary>
	///     The view on the typed records of the member, or <see langword="null" /> when it has none, so that the
	///     caller verifies against all interactions of the mock instead.
	/// </summary>
	private MemberRecords? TryGetRecords(int memberId)
		=> Interactions is MockInteractions mockInteractions ? mockInteractions.FindRecords(memberId) : null;

	/// <inheritdoc cref="TryGetRecords(int)" />
	private TRecords? TryGetRecords<TRecords>(int memberId, Func<MockInteractions, int, TRecords> factory)
		where TRecords : MemberRecords
		=> Interactions is MockInteractions mockInteractions ? mockInteractions.FindRecords(memberId, factory) : null;

	/// <summary>
	///     Returns every registered setup (indexer, property, method) that was not hit by any of the given
	///     <paramref name="interactions" />.
	/// </summary>
	/// <remarks>
	///     The default-scope method and indexer snapshot tables populated by the
	///     <see cref="SetupMethod(int, MethodSetup)" /> / <see cref="SetupIndexer(int, IndexerSetup)" /> overloads
	///     are walked alongside the string-keyed lists, so generator-emitted setups are visible to the
	///     diagnostic enumeration even though they bypass the dictionary.
	/// </remarks>
	/// <param name="interactions">The interactions to check against.</param>
	/// <returns>The unused setups; empty when every setup was exercised.</returns>
	public IReadOnlyCollection<ISetup> GetUnusedSetups(IMockInteractions interactions)
	{
		List<ISetup> unusedSetups =
		[
			..Setup.Indexers.EnumerateUnusedSetupsBy(interactions),
			..Setup.Properties.EnumerateUnusedSetupsBy(interactions),
			..Setup.Methods.EnumerateUnusedSetupsBy(interactions),
			..EnumerateUnusedMethodSnapshotSetups(interactions),
			..EnumerateUnusedIndexerSnapshotSetups(interactions),
		];
		return unusedSetups;
	}

	private IEnumerable<MethodSetup> EnumerateUnusedMethodSnapshotSetups(IMockInteractions interactions)
	{
		MethodSetup[]?[]? table = Volatile.Read(ref _setupsByMemberId);
		if (table is null)
		{
			yield break;
		}

		List<IMethodInteraction> methodInteractions = [];
		foreach (IInteraction interaction in interactions)
		{
			if (interaction is IMethodInteraction method)
			{
				methodInteractions.Add(method);
			}
		}

		HashSet<MethodSetup> visited = [];
		foreach (MethodSetup[]? bucket in table)
		{
			if (bucket is null)
			{
				continue;
			}

			foreach (MethodSetup setup in bucket)
			{
				if (!visited.Add(setup))
				{
					continue;
				}

				bool matched = false;
				foreach (IMethodInteraction interaction in methodInteractions)
				{
					if (((IVerifiableMethodSetup)setup).Matches(interaction))
					{
						matched = true;
						break;
					}
				}

				if (!matched)
				{
					yield return setup;
				}
			}
		}
	}

	private IEnumerable<IndexerSetup> EnumerateUnusedIndexerSnapshotSetups(IMockInteractions interactions)
	{
		IndexerSetup[]?[]? table = Volatile.Read(ref _indexerSetupsByMemberId);
		if (table is null)
		{
			yield break;
		}

		List<IndexerAccess> indexerAccesses = [];
		foreach (IInteraction interaction in interactions)
		{
			if (interaction is IndexerAccess access)
			{
				indexerAccesses.Add(access);
			}
		}

		foreach (IndexerSetup[]? bucket in table)
		{
			if (bucket is null)
			{
				continue;
			}

			foreach (IndexerSetup setup in bucket)
			{
				bool matched = false;
				foreach (IndexerAccess access in indexerAccesses)
				{
					if (((IInteractiveIndexerSetup)setup).Matches(access))
					{
						matched = true;
						break;
					}
				}

				if (!matched)
				{
					yield return setup;
				}
			}
		}
	}
}

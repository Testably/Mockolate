using System;
using System.Runtime.CompilerServices;
using Mockolate.Interactions;
using Mockolate.Internals;
using Mockolate.Parameters;

namespace Mockolate.Verify;

/// <summary>
///     Verifications on an indexer of type <typeparamref name="TParameter" />.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public class VerificationIndexerResult<TSubject, TParameter>
{
	private readonly Func<IInteraction, bool>? _gotPredicate;
	private readonly Func<IInteraction, IParameterMatch<TParameter>, bool>? _setPredicate;

	/// <summary>The mock registry holding the recorded interactions.</summary>
	private protected readonly MockRegistry MockRegistry;

	/// <summary>Factory producing the indexer-argument description used in failure messages.</summary>
	private protected readonly Func<string> ParametersDescription;

	/// <summary>The verification facade the result is bound to.</summary>
	private protected readonly TSubject Subject;

	/// <summary>Member id of the indexer getter, or <c>-1</c> when unknown.</summary>
	private protected readonly int GetMemberId;

	/// <summary>Member id of the indexer setter, or <c>-1</c> when unknown.</summary>
	private protected readonly int SetMemberId;

	/// <summary>
	///     Member-id-keyed constructor used by generated mocks to enable per-member fast Verify walks.
	/// </summary>
	/// <param name="subject">The verification facade the result is bound to.</param>
	/// <param name="mockRegistry">The mock registry holding the recorded interactions.</param>
	/// <param name="getMemberId">Member id of the indexer getter, or <c>-1</c> when unknown.</param>
	/// <param name="setMemberId">Member id of the indexer setter, or <c>-1</c> when unknown.</param>
	/// <param name="gotPredicate">Predicate evaluated against each recorded indexer-getter interaction.</param>
	/// <param name="setPredicate">Predicate evaluated against each recorded indexer-setter interaction and the value matcher.</param>
	/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
	public VerificationIndexerResult(TSubject subject, MockRegistry mockRegistry,
		int getMemberId, int setMemberId,
		Func<IInteraction, bool> gotPredicate,
		Func<IInteraction, IParameterMatch<TParameter>, bool> setPredicate,
		Func<string> parametersDescription)
	{
		Subject = subject;
		MockRegistry = mockRegistry;
		GetMemberId = getMemberId;
		SetMemberId = setMemberId;
		_gotPredicate = gotPredicate;
		_setPredicate = setPredicate;
		ParametersDescription = parametersDescription;
	}

	/// <summary>
	///     Predicate-free constructor used by the typed-match subclasses, which dispatch through
	///     <see cref="MockRegistry.IndexerGotTyped{T, T1}" /> / <see cref="MockRegistry.IndexerSetTyped{T, T1, TValue}" />
	///     and never consult the base predicates.
	/// </summary>
	private protected VerificationIndexerResult(TSubject subject, MockRegistry mockRegistry,
		int getMemberId, int setMemberId,
		Func<string> parametersDescription)
	{
		Subject = subject;
		MockRegistry = mockRegistry;
		GetMemberId = getMemberId;
		SetMemberId = setMemberId;
		_gotPredicate = null;
		_setPredicate = null;
		ParametersDescription = parametersDescription;
	}

	/// <summary>
	///     Verifies the indexer read access on the mock.
	/// </summary>
	public virtual VerificationResult<TSubject> Got()
		=> MockRegistry.IndexerGot(Subject, GetMemberId, _gotPredicate!, ParametersDescription);

	/// <summary>
	///     Verifies the indexer write access on the mock with the given <paramref name="value" />.
	/// </summary>
	public virtual VerificationResult<TSubject> Set(IParameter<TParameter> value)
		=> MockRegistry.IndexerSet(Subject, SetMemberId, _setPredicate!,
			value.AsParameterMatch(), ParametersDescription);

	/// <summary>
	///     Verifies the indexer write access on the mock with the given <paramref name="value" />.
	/// </summary>
	[OverloadResolutionPriority(1)]
	public virtual VerificationResult<TSubject> Set(TParameter value,
		[CallerArgumentExpression(nameof(value))]
		string doNotPopulateThisValue = "")
		// IsValueType first: only a reference type can be a matcher, and testing a value type would box it.
		=> !typeof(TParameter).IsValueType && value is IParameter<TParameter> parameter
			? Set(parameter)
			: MockRegistry.IndexerSet(Subject, SetMemberId, _setPredicate!,
				(IParameterMatch<TParameter>)It.Is(value, doNotPopulateThisValue), ParametersDescription);
}

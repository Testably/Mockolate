namespace Mockolate.ArityGenerator.Templates;

internal static class VerificationIndexerResultTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Verify",
			["System", "System.Runtime.CompilerServices", "Mockolate.Internals", "Mockolate.Parameters",],
			a => Result(a) + "\n" + Getter(a) + "\n" + Setter(a));

	private static string Result(Arity a)
	{
		string t = a.Types;
		string matches = a.Join(i => $"_match{i}");
		string docs = a.Count == 1
			? """
				/// <summary>
				///     Verifications on a 1-key indexer of type <typeparamref name="TParameter" />.
				///     Bypasses the predicate-based <see cref="VerificationIndexerResult{TSubject, TParameter}" />
				///     hot path and dispatches through the typed
				///     <see cref="MockRegistry.IndexerGotTyped{T, T1}" /> /
				///     <see cref="MockRegistry.IndexerSetTyped{T, T1, TValue}" /> overloads.
				/// </summary>
				"""
			: $$"""
				/// <summary>
				///     Verifications on a {{a.Count}}-key indexer of type <typeparamref name="TParameter" />. See
				///     <see cref="VerificationIndexerResult{TSubject, T1, TParameter}" /> for rationale.
				/// </summary>
				""";
		return $$"""
			{{docs}}
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public sealed class VerificationIndexerResult<TSubject, {{t}}, TParameter>
				: VerificationIndexerResult<TSubject, TParameter>
			{
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}

				/// <inheritdoc cref="VerificationIndexerResult{TSubject, {{t}}, TParameter}" />
				public VerificationIndexerResult(TSubject subject, MockRegistry mockRegistry,
					int getMemberId, int setMemberId,
					{{a.Join(i => $"IParameterMatch<T{i}> match{i}")}},
					Func<string> parametersDescription)
					: base(subject, mockRegistry, getMemberId, setMemberId, parametersDescription)
				{
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
				}

				/// <inheritdoc />
				public override VerificationResult<TSubject> Got()
					=> MockRegistry.IndexerGotTyped(Subject, GetMemberId, {{matches}}, ParametersDescription);

				/// <inheritdoc />
				public override VerificationResult<TSubject> Set(IParameter<TParameter> value)
					=> MockRegistry.IndexerSetTyped(Subject, SetMemberId,
						{{matches}}, value.AsParameterMatch(), ParametersDescription);

				/// <inheritdoc />
				public override VerificationResult<TSubject> Set(TParameter value,
					[CallerArgumentExpression(nameof(value))]
					string doNotPopulateThisValue = "")
					=> !typeof(TParameter).IsValueType && value is IParameter<TParameter> parameter
						? Set(parameter)
						: MockRegistry.IndexerSetTyped(Subject, SetMemberId,
							{{matches}}, (IParameterMatch<TParameter>)It.Is(value, doNotPopulateThisValue), ParametersDescription);
			}

			""";
	}

	private static string Getter(Arity a)
	{
		string t = a.Types;
		string docs = a.Count == 1
			? """
				/// <summary>
				///     Verifications on a 1-key indexer that the mock only reads.
				/// </summary>
				/// <remarks>
				///     Used instead of <see cref="VerificationIndexerResult{TSubject, T1, TParameter}" /> when the mock has no
				///     setter to intercept, either because the indexer is declared without one or because its setter is not
				///     accessible from the mock's assembly. Writes then never reach the mock, so offering <c>Set(...)</c> here
				///     would always report zero interactions. The value type is not a type parameter because only <c>Set(...)</c>
				///     needs it.
				/// </remarks>
				"""
			: $$"""
				/// <summary>
				///     Verifications on a {{a.Count}}-key indexer that the mock only reads. See
				///     <see cref="VerificationIndexerGetterResult{TSubject, T1}" /> for rationale.
				/// </summary>
				""";
		return $$"""
			{{docs}}
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public class VerificationIndexerGetterResult<TSubject, {{t}}>
			{
				private readonly int _getMemberId;
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}
				private readonly MockRegistry _mockRegistry;
				private readonly Func<string> _parametersDescription;
				private readonly TSubject _subject;

				/// <inheritdoc cref="VerificationIndexerGetterResult{TSubject, {{t}}}" />
				/// <param name="subject">The verification facade the result is bound to.</param>
				/// <param name="mockRegistry">The mock registry holding the recorded interactions.</param>
				/// <param name="getMemberId">Member id of the indexer getter, or <c>-1</c> when unknown.</param>
				{{a.Lines(MatchParam, "\t")}}
				/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
				public VerificationIndexerGetterResult(TSubject subject, MockRegistry mockRegistry, int getMemberId,
					{{a.Join(i => $"IParameterMatch<T{i}> match{i}")}}, Func<string> parametersDescription)
				{
					_subject = subject;
					_mockRegistry = mockRegistry;
					_getMemberId = getMemberId;
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
					_parametersDescription = parametersDescription;
				}

				/// <inheritdoc cref="VerificationIndexerResult{TSubject, TParameter}.Got()" />
				public VerificationResult<TSubject> Got()
					=> _mockRegistry.IndexerGotTyped(_subject, _getMemberId, {{a.Join(i => $"_match{i}")}}, _parametersDescription);
			}

			""";
	}

	private static string Setter(Arity a)
	{
		string t = a.Types;
		string matches = a.Join(i => $"_match{i}");
		string docs = a.Count == 1
			? """
				/// <summary>
				///     Verifications on a 1-key indexer of type <typeparamref name="TParameter" /> that the mock only writes.
				/// </summary>
				/// <remarks>
				///     The write-only counterpart of <see cref="VerificationIndexerGetterResult{TSubject, T1}" />: the mock has
				///     no getter to intercept, so <c>Got()</c> is not offered.
				/// </remarks>
				"""
			: $$"""
				/// <summary>
				///     Verifications on a {{a.Count}}-key indexer of type <typeparamref name="TParameter" /> that the mock only writes. See
				///     <see cref="VerificationIndexerSetterResult{TSubject, T1, TParameter}" /> for rationale.
				/// </summary>
				""";
		return $$"""
			{{docs}}
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public class VerificationIndexerSetterResult<TSubject, {{t}}, TParameter>
			{
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}
				private readonly MockRegistry _mockRegistry;
				private readonly Func<string> _parametersDescription;
				private readonly int _setMemberId;
				private readonly TSubject _subject;

				/// <inheritdoc cref="VerificationIndexerSetterResult{TSubject, {{t}}, TParameter}" />
				/// <param name="subject">The verification facade the result is bound to.</param>
				/// <param name="mockRegistry">The mock registry holding the recorded interactions.</param>
				/// <param name="setMemberId">Member id of the indexer setter, or <c>-1</c> when unknown.</param>
				{{a.Lines(MatchParam, "\t")}}
				/// <param name="parametersDescription">Factory producing the indexer-argument description used in failure messages.</param>
				public VerificationIndexerSetterResult(TSubject subject, MockRegistry mockRegistry, int setMemberId,
					{{a.Join(i => $"IParameterMatch<T{i}> match{i}")}}, Func<string> parametersDescription)
				{
					_subject = subject;
					_mockRegistry = mockRegistry;
					_setMemberId = setMemberId;
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
					_parametersDescription = parametersDescription;
				}

				/// <inheritdoc cref="VerificationIndexerResult{TSubject, TParameter}.Set(IParameter{TParameter})" />
				public VerificationResult<TSubject> Set(IParameter<TParameter> value)
					=> _mockRegistry.IndexerSetTyped(_subject, _setMemberId, {{matches}},
						value.AsParameterMatch(), _parametersDescription);

				/// <inheritdoc cref="VerificationIndexerResult{TSubject, TParameter}.Set(TParameter, string)" />
				[OverloadResolutionPriority(1)]
				public VerificationResult<TSubject> Set(TParameter value,
					[CallerArgumentExpression(nameof(value))]
					string doNotPopulateThisValue = "")
					=> !typeof(TParameter).IsValueType && value is IParameter<TParameter> parameter
						? Set(parameter)
						: _mockRegistry.IndexerSetTyped(_subject, _setMemberId, {{matches}},
							(IParameterMatch<TParameter>)It.Is(value, doNotPopulateThisValue), _parametersDescription);
			}

			""";
	}

	private static string MatchParam(uint index)
		=> $"/// <param name=\"match{index}\">The matcher for the {Arity.Ordinal(index)} indexer parameter.</param>";
}

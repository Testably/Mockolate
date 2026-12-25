namespace Mockolate.ArityGenerator.Templates;

internal static class MethodCountSourcesTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Verify",
			["System", "System.Collections.Generic", "Mockolate.Interactions", "Mockolate.Internals", "Mockolate.Parameters",],
			a => Method(a) + "\n" + Literal(a) + "\n" + State(a) + "\n" + IndexerGetter(a) + "\n" + IndexerSetter(a));

	private static string Method(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Allocation-free count source backed by a {{a.Count}}-parameter method records and {{a.Plural("a typed matcher", "typed matchers")}}.
			/// </summary>
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			internal sealed class Method{{a.Count}}CountSource<TVerify, {{t}}> : VerificationResult<TVerify>.IgnoreParameters, IMethodRecordCountSource
			{
				private readonly MethodRecords<{{t}}> _records;
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}
				{{a.Lines(i => $"private readonly IParameter<T{i}>? _parameter{i};", "\t")}}

				public Method{{a.Count}}CountSource(TVerify verify, IMockInteractions interactions, MethodRecords<{{t}}> records,
					string methodName, {{a.Join(i => $"IParameterMatch<T{i}> match{i}")}},
					{{a.Join(i => $"IParameter<T{i}>? parameter{i}")}},
					object? expectationArgument, Func<object?, object?, string> expectationFactory)
					: base(verify, interactions, records, methodName, expectationArgument, expectationFactory)
				{
					_records = records;
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
					{{a.Lines(i => $"_parameter{i} = parameter{i};", "\t\t")}}
				}

				public int Count() => _records.ConsumeMatching({{a.Join(i => $"_match{i}")}});
				public int CountAll() => _records.ConsumeAll();

				public bool Matches(IInteraction interaction)
					=> interaction is MethodInvocation<{{t}}> m && {{a.Join(i => $"_match{i}.Matches(m.Parameter{i})", " && ")}};

				public string Describe(Func<{{a.Join(i => $"IParameter<T{i}>?")}}, string> expectation)
					=> expectation({{a.Join(i => $"_parameter{i}")}});
			}

			""";
	}

	private static string Literal(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Allocation-free count source backed by a {{a.Count}}-parameter method records and {{a.Plural("a captured literal value", "captured literal values")}}.
			///     Sibling of <see cref="Method{{a.Count}}CountSource{TVerify, {{t}}}" /> that fuses the expected {{a.Plural("value", "values")}} into the source so
			///     no <see cref="IParameterMatch{T}" /> wrapper has to be allocated for bare-value verifies.
			/// </summary>
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			internal sealed class Method{{a.Count}}LiteralCountSource<TVerify, {{t}}> : VerificationResult<TVerify>.IgnoreParameters, IMethodRecordCountSource
			{
				private readonly MethodRecords<{{t}}> _records;
				{{a.Lines(i => $"private readonly T{i} _value{i};", "\t")}}

				public Method{{a.Count}}LiteralCountSource(TVerify verify, IMockInteractions interactions, MethodRecords<{{t}}> records,
					string methodName, {{a.Join(i => $"T{i} value{i}")}},
					object? expectationArgument, Func<object?, object?, string> expectationFactory)
					: base(verify, interactions, records, methodName, expectationArgument, expectationFactory)
				{
					_records = records;
					{{a.Lines(i => $"_value{i} = value{i};", "\t\t")}}
				}

				public int Count() => _records.ConsumeMatchingLiteral({{a.Join(i => $"_value{i}")}});
				public int CountAll() => _records.ConsumeAll();

				public bool Matches(IInteraction interaction)
					=> interaction is MethodInvocation<{{t}}> m &&
					   {{a.Join(i => $"EqualityComparer<T{i}>.Default.Equals(_value{i}, m.Parameter{i})", " &&\n\t\t   ")}};

				public string Describe(Func<{{t}}, string> expectation)
					=> expectation({{a.Join(i => $"_value{i}")}});
			}

			""";
	}

	private static string State(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Allocation-free count source backed by a {{a.Count}}-parameter method records and {{a.Plural("a typed matcher", "typed matchers")}}. It keeps the
			///     caller's arguments as <typeparamref name="TState" />, so the failure message needs no closure.
			/// </summary>
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			internal sealed class Method{{a.Count}}StateCountSource<TVerify, {{t}}, TState> : VerificationResult<TVerify>.IgnoreParameters, IMethodRecordCountSource
			{
				private readonly MethodRecords<{{t}}> _records;
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}
				private readonly TState _state;

				public Method{{a.Count}}StateCountSource(TVerify verify, IMockInteractions interactions, MethodRecords<{{t}}> records,
					string methodName, {{a.Join(i => $"IParameterMatch<T{i}> match{i}")}}, TState state,
					object? expectationArgument, Func<object?, object?, string> expectationFactory)
					: base(verify, interactions, records, methodName, expectationArgument, expectationFactory)
				{
					_records = records;
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
					_state = state;
				}

				public int Count() => _records.ConsumeMatching({{a.Join(i => $"_match{i}")}});
				public int CountAll() => _records.ConsumeAll();

				public bool Matches(IInteraction interaction)
					=> interaction is MethodInvocation<{{t}}> m && {{a.Join(i => $"_match{i}.Matches(m.Parameter{i})", " && ")}};

				public string Describe(Func<TState, string> expectation)
					=> expectation(_state);
			}

			""";
	}

	private static string IndexerGetter(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Allocation-free count source backed by a {{a.Count}}-key indexer getter records.
			/// </summary>
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			internal sealed class IndexerGetter{{a.Count}}CountSource<TVerify, {{t}}> : VerificationResult<TVerify>, IRecordCountSource
			{
				private readonly IndexerGetterRecords<{{t}}> _records;
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}

				public IndexerGetter{{a.Count}}CountSource(TVerify verify, IMockInteractions interactions, IndexerGetterRecords<{{t}}> records,
					{{a.Join(i => $"IParameterMatch<T{i}> match{i}")}},
					object? expectationArgument, Func<object?, object?, string> expectationFactory)
					: base(verify, interactions, records, expectationArgument, expectationFactory)
				{
					_records = records;
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
				}

				public int Count() => _records.ConsumeMatching({{a.Join(i => $"_match{i}")}});

				public bool Matches(IInteraction interaction)
					=> interaction is IndexerGetterAccess<{{t}}> g && {{a.Join(i => $"_match{i}.Matches(g.Parameter{i})", " && ")}};
			}

			""";
	}

	private static string IndexerSetter(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Allocation-free count source backed by a {{a.Count}}-key indexer setter records.
			/// </summary>
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			internal sealed class IndexerSetter{{a.Count}}CountSource<TVerify, {{t}}, TValue> : VerificationResult<TVerify>, IRecordCountSource
			{
				private readonly IndexerSetterRecords<{{t}}, TValue> _records;
				{{a.Lines(i => $"private readonly IParameterMatch<T{i}> _match{i};", "\t")}}

				public IndexerSetter{{a.Count}}CountSource(TVerify verify, IMockInteractions interactions, IndexerSetterRecords<{{t}}, TValue> records,
					{{a.Join(i => $"IParameterMatch<T{i}> match{i}")}}, IParameterMatch<TValue> matchValue,
					object? expectationArgument, Func<object?, object?, string> expectationFactory)
					: base(verify, interactions, records, expectationArgument, expectationFactory)
				{
					_records = records;
					{{a.Lines(i => $"_match{i} = match{i};", "\t\t")}}
					Value = matchValue;
				}

				public IParameterMatch<TValue> Value { get; }

				public int Count() => _records.ConsumeMatching({{a.Join(i => $"_match{i}")}}, Value);

				public bool Matches(IInteraction interaction)
					=> interaction is IndexerSetterAccess<{{t}}, TValue> s && {{a.Join(i => $"_match{i}.Matches(s.Parameter{i})", " && ")}} && Value.Matches(s.TypedValue);
			}

			""";
	}
}

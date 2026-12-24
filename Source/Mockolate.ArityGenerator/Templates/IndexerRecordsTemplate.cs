namespace Mockolate.ArityGenerator.Templates;

internal static class IndexerRecordsTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Internals",
			["System.ComponentModel", "System.Diagnostics", "Mockolate.Interactions", "Mockolate.Parameters",],
			a => Getter(a) + "\n" + Setter(a));

	private static string Getter(Arity a) => Records(a, "Getter", "gets", a.Types,
		$$"""
			///     Counts recorded indexer getter accesses whose {{a.Plural("key satisfies <paramref name=\"match1\" />", "keys satisfy the supplied matchers")}},
			///     marking each matched record as verified. Allocation-free fast path for count-only verification.
		""");

	private static string Setter(Arity a) => Records(a, "Setter", "sets", $"{a.Types}, TValue",
		$$"""
			///     Counts recorded indexer setter accesses whose {{a.Plural("key", "keys")}} and assigned value satisfy the supplied
			///     matchers, marking each matched record as verified. Allocation-free fast path for count-only
			///     verification.
		""", hasValue: true);

	private static string Records(Arity a, string accessor, string accesses, string types, string consumeMatchingSummary,
		bool hasValue = false)
	{
		string WithValue(string text) => hasValue ? text : "";

		return $$"""
			/// <summary>
			///     Records and typed view for indexer {{accessor.ToLowerInvariant()}}s with {{a.Plural("a single key", $"{a.CountWord} keys")}}.
			/// </summary>
			[DebuggerDisplay("{Count} indexer {{accesses}}")]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			[EditorBrowsable(EditorBrowsableState.Never)]
			public sealed class Indexer{{accessor}}Records<{{types}}> : MemberRecords
			{
				/// <summary>
				///     Creates a view on the calls of the member <paramref name="memberId" /> that <paramref name="owner" /> recorded.
				/// </summary>
				/// <param name="owner">The interactions of the mock that the calls are recorded in.</param>
				/// <param name="memberId">The id of the member whose calls the view reads.</param>
				public Indexer{{accessor}}Records(MockInteractions owner, int memberId) : base(owner, memberId)
				{
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, {{a.Join(i => $"T{i} parameter{i}")}}{{WithValue(", TValue value")}})
				{
					Record r = new();
					r.MemberId = memberId;
					{{a.Lines(i => $"r.P{i} = parameter{i};", "\t\t")}}{{WithValue("\n\t\tr.Value = value;")}}
					owner.Push(r);
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, Indexer{{accessor}}Access<{{types}}> access)
				{
					Record r = new();
					r.MemberId = memberId;
					{{a.Lines(i => $"r.P{i} = access.Parameter{i};", "\t\t")}}{{WithValue("\n\t\tr.Value = access.TypedValue;")}}
					r.Boxed = access;
					owner.Push(r);
				}

				/// <summary>
			{{consumeMatchingSummary}}
				/// </summary>
				public int ConsumeMatching({{a.Join(i => $"IParameterMatch<T{i}> match{i}")}}{{WithValue(", IParameterMatch<TValue> matchValue")}})
				{
					int matches = 0;
					for (RecordNode? node = First; node is not null; node = Following(node))
					{
						Record r = (Record)node;
						if ({{a.Join(i => $"match{i}.Matches(r.P{i})", " && ")}}{{WithValue(" && matchValue.Matches(r.Value)")}})
						{
							matches++;
							node.Verified = true;
						}
					}

					return matches;
				}

				private sealed class Record : RecordNode
				{
					{{a.Lines(i => $"public T{i} P{i} = default!;", "\t\t")}}{{WithValue("\n\t\tpublic TValue Value = default!;")}}

					protected override IInteraction CreateInteraction()
						=> new Indexer{{accessor}}Access<{{types}}>({{a.Join(i => $"P{i}")}}{{WithValue(", Value")}});
				}
			}

			""";
	}
}

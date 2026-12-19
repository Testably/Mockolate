namespace Mockolate.ArityGenerator.Templates;

internal static class IndexerRecordsTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Internals",
			["System.ComponentModel", "System.Diagnostics", "Mockolate.Interactions", "Mockolate.Parameters",],
			a => Getter(a) + "\n" + Setter(a));

	private static string Getter(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Records and typed view for indexer getters with {{a.Plural("a single key", $"{a.CountWord} keys")}}.
			/// </summary>
			[DebuggerDisplay("{Count} indexer gets")]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			[EditorBrowsable(EditorBrowsableState.Never)]
			public sealed class IndexerGetterRecords<{{t}}> : MemberRecords
			{
				/// <summary>
				///     Creates a view on the calls of the member <paramref name="memberId" /> that <paramref name="owner" /> recorded.
				/// </summary>
				/// <param name="owner">The interactions of the mock that the calls are recorded in.</param>
				/// <param name="memberId">The id of the member whose calls the view reads.</param>
				public IndexerGetterRecords(MockInteractions owner, int memberId) : base(owner, memberId)
				{
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, {{a.Join(i => $"T{i} parameter{i}")}})
				{
					Record r = new();
					r.MemberId = memberId;
					{{a.Lines(i => $"r.P{i} = parameter{i};", "\t\t")}}
					owner.Push(r);
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, IndexerGetterAccess<{{t}}> access)
				{
					Record r = new();
					r.MemberId = memberId;
					{{a.Lines(i => $"r.P{i} = access.Parameter{i};", "\t\t")}}
					r.Boxed = access;
					owner.Push(r);
				}

				/// <summary>
				///     Counts recorded indexer getter accesses whose {{a.Plural("key satisfies <paramref name=\"match1\" />", "keys satisfy the supplied matchers")}},
				///     marking each matched record as verified. Allocation-free fast path for count-only verification.
				/// </summary>
				public int ConsumeMatching({{a.Join(i => $"IParameterMatch<T{i}> match{i}")}})
				{
					int matches = 0;
					for (RecordNode? node = First; node is not null; node = Following(node))
					{
						Record r = (Record)node;
						if ({{a.Join(i => $"match{i}.Matches(r.P{i})", " && ")}})
						{
							matches++;
							node.Verified = true;
						}
					}

					return matches;
				}

				private sealed class Record : RecordNode
				{
					{{a.Lines(i => $"public T{i} P{i} = default!;", "\t\t")}}

					protected override IInteraction CreateInteraction()
						=> new IndexerGetterAccess<{{t}}>({{a.Join(i => $"P{i}")}});
				}
			}

			""";
	}

	private static string Setter(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Records and typed view for indexer setters with {{a.Plural("a single key", $"{a.CountWord} keys")}}.
			/// </summary>
			[DebuggerDisplay("{Count} indexer sets")]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			[EditorBrowsable(EditorBrowsableState.Never)]
			public sealed class IndexerSetterRecords<{{t}}, TValue> : MemberRecords
			{
				/// <summary>
				///     Creates a view on the calls of the member <paramref name="memberId" /> that <paramref name="owner" /> recorded.
				/// </summary>
				/// <param name="owner">The interactions of the mock that the calls are recorded in.</param>
				/// <param name="memberId">The id of the member whose calls the view reads.</param>
				public IndexerSetterRecords(MockInteractions owner, int memberId) : base(owner, memberId)
				{
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, {{a.Join(i => $"T{i} parameter{i}")}}, TValue value)
				{
					Record r = new();
					r.MemberId = memberId;
					{{a.Lines(i => $"r.P{i} = parameter{i};", "\t\t")}}
					r.Value = value;
					owner.Push(r);
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, IndexerSetterAccess<{{t}}, TValue> access)
				{
					Record r = new();
					r.MemberId = memberId;
					{{a.Lines(i => $"r.P{i} = access.Parameter{i};", "\t\t")}}
					r.Value = access.TypedValue;
					r.Boxed = access;
					owner.Push(r);
				}

				/// <summary>
				///     Counts recorded indexer setter accesses whose {{a.Plural("key", "keys")}} and assigned value satisfy the supplied
				///     matchers, marking each matched record as verified. Allocation-free fast path for count-only
				///     verification.
				/// </summary>
				public int ConsumeMatching({{a.Join(i => $"IParameterMatch<T{i}> match{i}")}}, IParameterMatch<TValue> matchValue)
				{
					int matches = 0;
					for (RecordNode? node = First; node is not null; node = Following(node))
					{
						Record r = (Record)node;
						if ({{a.Join(i => $"match{i}.Matches(r.P{i})", " && ")}} && matchValue.Matches(r.Value))
						{
							matches++;
							node.Verified = true;
						}
					}

					return matches;
				}

				private sealed class Record : RecordNode
				{
					{{a.Lines(i => $"public T{i} P{i} = default!;", "\t\t")}}
					public TValue Value = default!;

					protected override IInteraction CreateInteraction()
						=> new IndexerSetterAccess<{{t}}, TValue>({{a.Join(i => $"P{i}")}}, Value);
				}
			}

			""";
	}
}

namespace Mockolate.ArityGenerator.Templates;

internal static class MethodRecordsTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Internals",
			["System.Collections.Generic", "System.ComponentModel", "System.Diagnostics", "Mockolate.Interactions", "Mockolate.Parameters",],
			Declaration);

	private static string Declaration(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Records and typed view for {{a.Count}}-parameter methods.
			/// </summary>
			[DebuggerDisplay("{Count} method calls")]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			[EditorBrowsable(EditorBrowsableState.Never)]
			public sealed class MethodRecords<{{t}}> : MemberRecords
			{
				/// <summary>
				///     Creates a view on the calls of the member <paramref name="memberId" /> that <paramref name="owner" /> recorded.
				/// </summary>
				/// <param name="owner">The interactions of the mock that the calls are recorded in.</param>
				/// <param name="memberId">The id of the member whose calls the view reads.</param>
				public MethodRecords(MockInteractions owner, int memberId) : base(owner, memberId)
				{
				}

				/// <summary>
				///     Records a call of the member <paramref name="memberId" /> in the <paramref name="owner" />.
				/// </summary>
				public static void Append(MockInteractions owner, int memberId, string name, {{a.Join(i => $"T{i} parameter{i}")}})
				{
					Record r = new();
					r.MemberId = memberId;
					r.Name = name;
					{{a.Lines(i => $"r.P{i} = parameter{i};", "\t\t")}}
					owner.Push(r);
				}

				/// <summary>
				///     Counts recorded calls whose {{a.Plural("parameter satisfies <paramref name=\"match1\" />", "parameters satisfy the supplied matchers")}}, marking each
				///     matched record as verified so it is skipped by a later
				///     <see cref="IMockInteractions.GetUnverifiedInteractions" /> walk. Walks the typed storage in
				///     place and never allocates an <see cref="IInteraction" />, so count-only verification is
				///     allocation-free in the common case.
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

				/// <summary>
				///     Literal-value variant of <see cref="ConsumeMatching({{a.Join(i => $"IParameterMatch{{T{i}}}")}})" /> — compares each
				///     recorded parameter against {{a.Plural("<paramref name=\"value1\" />", "the supplied values")}} using
				///     <see cref="EqualityComparer{T}.Default" />, sparing the per-call {{a.Plural("<see cref=\"IParameterMatch{T1}\" /> allocation that the matcher overload requires", "matcher allocations")}}.
				/// </summary>
				public int ConsumeMatchingLiteral({{a.Join(i => $"T{i} value{i}")}})
				{
					int matches = 0;
					{{a.Lines(i => $"EqualityComparer<T{i}> cmp{i} = EqualityComparer<T{i}>.Default;", "\t\t")}}
					for (RecordNode? node = First; node is not null; node = Following(node))
					{
						Record r = (Record)node;
						if ({{a.Join(i => $"cmp{i}.Equals(value{i}, r.P{i})", " && ")}})
						{
							matches++;
							node.Verified = true;
						}
					}

					return matches;
				}

				private sealed class Record : RecordNode
				{
					public string Name = null!;
					{{a.Lines(i => $"public T{i} P{i} = default!;", "\t\t")}}

					protected override IInteraction CreateInteraction()
						=> new MethodInvocation<{{t}}>(Name, {{a.Join(i => $"P{i}")}});
				}
			}

			""";
	}
}

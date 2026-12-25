namespace Mockolate.ArityGenerator.Templates;

internal static class MockRegistryVerifyTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Internals",
			["System", "System.Collections.Generic", "Mockolate.Interactions", "Mockolate.Parameters", "Mockolate.Verify",],
			Declaration);

	private static string Declaration(Arity a)
	{
		string t = a.Types;
		uint n = a.Count;
		string matchParams = a.Join(i => $"IParameterMatch<T{i}> match{i}");
		string matches = a.Join(i => $"match{i}");
		string matchCondition = a.Join(i => $"match{i}.Matches(m.Parameter{i})", " && ");
		string parameterParams = a.Join(i => $"IParameter<T{i}>? parameter{i}");
		string parameters = a.Join(i => $"parameter{i}");
		string parameterTypes = a.Join(i => $"IParameter<T{i}>?");
		string literals = a.Join(i => $"literalValue{i}");
		string standardParams = """
			/// <param name="subject">The verification facade the result is bound to.</param>
			/// <param name="memberId">The generator-emitted member id for the method.</param>
			/// <param name="methodName">The simple method name (e.g. <c>"Greet"</c>).</param>
			""";
		string matchDocs = a.Lines(i => $"/// <param name=\"match{i}\">The matcher for the {Arity.Ordinal(i)} parameter.</param>", "\t");
		return $$"""
			public partial class MockRegistry
			{
				/// <summary>
				///     Typed fast-path Verify for {{n}}-parameter methods.
				/// </summary>
				public VerificationResult<T>.IgnoreParameters VerifyMethod<T, {{t}}>(T subject, int memberId, string methodName,
					{{matchParams}}, Func<string> expectation)
				{
					if (TryGetRecords(memberId, static (f, id) => new MethodRecords<{{t}}>(f, id)) is { } typed)
					{
						return new Method{{n}}CountSource<T, {{t}}>(subject, Interactions, typed, methodName, {{matches}},
							{{a.Join(i => $"parameter{i}: null")}}, expectation, static (_, e) => InvokedMethodText(e));
					}

					return VerifyMethod<T, MethodInvocation<{{t}}>>(subject, methodName,
						m => {{matchCondition}}, expectation);
				}

				/// <summary>
				///     Typed fast-path Verify for {{n}}-parameter methods. The failure message is built from
				///     {{a.Plural("<paramref name=\"parameter1\" />", "the parameters as passed by the caller")}} only when the verification fails.
				/// </summary>
				{{standardParams.Replace("\n", "\n\t")}}
				{{matchDocs}}
				{{a.Lines(i => $"/// <param name=\"parameter{i}\">The {Arity.Ordinal(i)} parameter as passed by the caller, used for the failure message.</param>", "\t")}}
				/// <param name="expectation">A static formatter for the expectation description used in failure messages.</param>
				public VerificationResult<T>.IgnoreParameters VerifyMethod<T, {{t}}>(T subject, int memberId, string methodName,
					{{matchParams}},
					{{parameterParams}},
					Func<{{parameterTypes}}, string> expectation)
				{
					if (TryGetRecords(memberId, static (f, id) => new MethodRecords<{{t}}>(f, id)) is { } typed)
					{
						return new Method{{n}}CountSource<T, {{t}}>(subject, Interactions, typed, methodName, {{matches}},
							{{parameters}}, expectation, static (state, format)
								=> $"invoked method {((Method{{n}}CountSource<T, {{t}}>)state!).Describe((Func<{{parameterTypes}}, string>)format!)}");
					}

					return VerifyMethodWithoutRecords(subject, methodName, {{matches}}, {{parameters}}, expectation);
				}

				private VerificationResult<T>.IgnoreParameters VerifyMethodWithoutRecords<T, {{t}}>(T subject, string methodName,
					{{matchParams}},
					{{parameterParams}},
					Func<{{parameterTypes}}, string> expectation)
					=> VerifyMethod<T, MethodInvocation<{{t}}>>(subject, methodName,
						m => {{matchCondition}},
						() => expectation({{parameters}}));

				/// <summary>
				///     Literal-value fast-path Verify for {{n}}-parameter methods. The failure message is built from
				///     {{a.Plural("<paramref name=\"literalValue1\" />", "the literal values")}} only when the verification fails.
				/// </summary>
				{{standardParams.Replace("\n", "\n\t")}}
				{{a.Lines(i => $"/// <param name=\"literalValue{i}\">The expected value of the {Arity.Ordinal(i)} parameter.</param>", "\t")}}
				/// <param name="expectation">A static formatter for the expectation description used in failure messages.</param>
				public VerificationResult<T>.IgnoreParameters VerifyMethod<T, {{t}}>(T subject, int memberId, string methodName,
					{{a.Join(i => $"T{i} literalValue{i}")}}, Func<{{t}}, string> expectation)
				{
					if (TryGetRecords(memberId, static (f, id) => new MethodRecords<{{t}}>(f, id)) is { } typed)
					{
						return new Method{{n}}LiteralCountSource<T, {{t}}>(subject, Interactions, typed, methodName,
							{{literals}}, expectation, static (state, format)
								=> $"invoked method {((Method{{n}}LiteralCountSource<T, {{t}}>)state!).Describe((Func<{{t}}, string>)format!)}");
					}

					return VerifyMethodWithoutRecords(subject, methodName, {{literals}}, expectation);
				}

				private VerificationResult<T>.IgnoreParameters VerifyMethodWithoutRecords<T, {{t}}>(T subject, string methodName,
					{{a.Join(i => $"T{i} literalValue{i}")}}, Func<{{t}}, string> expectation)
					=> VerifyMethod<T, MethodInvocation<{{t}}>>(subject, methodName,
						m => {{a.Join(i => $"EqualityComparer<T{i}>.Default.Equals(literalValue{i}, m.Parameter{i})", " && ")}},
						() => expectation({{literals}}));

				/// <summary>
				///     Typed fast-path Verify for {{n}}-parameter methods whose failure message is formatted from
				///     <paramref name="state" /> only when the verification fails, so the caller needs no closure.
				/// </summary>
				{{standardParams.Replace("\n", "\n\t")}}
				{{matchDocs}}
				/// <param name="state">The arguments as passed by the caller, used for the failure message.</param>
				/// <param name="expectation">A static formatter for the expectation description used in failure messages.</param>
				public VerificationResult<T>.IgnoreParameters VerifyMethod<T, {{t}}, TState>(T subject, int memberId, string methodName,
					{{matchParams}}, TState state, Func<TState, string> expectation)
				{
					if (TryGetRecords(memberId, static (f, id) => new MethodRecords<{{t}}>(f, id)) is { } typed)
					{
						return new Method{{n}}StateCountSource<T, {{t}}, TState>(subject, Interactions, typed, methodName,
							{{matches}}, state, expectation, static (source, format)
								=> $"invoked method {((Method{{n}}StateCountSource<T, {{t}}, TState>)source!).Describe((Func<TState, string>)format!)}");
					}

					return VerifyMethodWithoutRecords(subject, methodName, {{matches}}, state, expectation);
				}

				private VerificationResult<T>.IgnoreParameters VerifyMethodWithoutRecords<T, {{t}}, TState>(T subject, string methodName,
					{{matchParams}}, TState state, Func<TState, string> expectation)
					=> VerifyMethod<T, MethodInvocation<{{t}}>>(subject, methodName,
						m => {{matchCondition}},
						() => expectation(state));

				/// <summary>
				///     Typed fast-path Verify for {{n}}-key indexer getter.
				/// </summary>
				internal VerificationResult<T> IndexerGotTyped<T, {{t}}>(T subject, int memberId,
					{{matchParams}}, Func<string> parametersDescription)
				{
					if (TryGetRecords(memberId, static (f, id) => new IndexerGetterRecords<{{t}}>(f, id)) is { } typed)
					{
						return new IndexerGetter{{n}}CountSource<T, {{t}}>(subject, Interactions, typed, {{matches}},
							parametersDescription, static (_, description) => GotIndexerText(description));
					}

					return IndexerGot(subject,
						interaction => interaction is IndexerGetterAccess<{{t}}> g && {{a.Join(i => $"match{i}.Matches(g.Parameter{i})", " && ")}},
						parametersDescription);
				}

				/// <summary>
				///     Typed fast-path Verify for {{n}}-key indexer setter.
				/// </summary>
				internal VerificationResult<T> IndexerSetTyped<T, {{t}}, TValue>(T subject, int memberId,
					{{matchParams}}, IParameterMatch<TValue> value, Func<string> parametersDescription)
				{
					if (TryGetRecords(memberId, static (f, id) => new IndexerSetterRecords<{{t}}, TValue>(f, id)) is { } typed)
					{
						return new IndexerSetter{{n}}CountSource<T, {{t}}, TValue>(subject, Interactions, typed, {{matches}}, value,
							parametersDescription, static (state, description)
								=> SetIndexerText(description, ((IndexerSetter{{n}}CountSource<T, {{t}}, TValue>)state!).Value));
					}

					return IndexerSet(subject,
						(interaction, v) => interaction is IndexerSetterAccess<{{t}}, TValue> s && {{a.Join(i => $"match{i}.Matches(s.Parameter{i})", " && ")}} && v.Matches(s.TypedValue),
						value, parametersDescription);
				}
			}

			""";
	}
}

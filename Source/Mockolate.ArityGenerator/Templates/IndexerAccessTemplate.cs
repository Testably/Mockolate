namespace Mockolate.ArityGenerator.Templates;

internal static class IndexerAccessTemplate
{
	public static string RenderGetter()
		=> Template.File("Mockolate.Interactions", ["System.Diagnostics", "Mockolate.Internals",], Getter);

	public static string RenderSetter()
		=> Template.File("Mockolate.Interactions", ["System.Diagnostics", "Mockolate.Internals",], Setter);

	private static string Getter(Arity a) => $$"""
		/// <summary>
		///     An access of an indexer getter with {{TypedParameters(a)}}.
		/// </summary>
		[DebuggerDisplay("{ToString()}")]
		#if !DEBUG
		[DebuggerNonUserCode]
		#endif
		public class IndexerGetterAccess<{{a.Types}}>({{a.Join(i => $"T{i} parameter{i}")}}) : IndexerAccess
		{
			{{a.Lines(i => Property(a, i), "\t", blankLines: true)}}

		{{Overrides(a)}}

			/// <inheritdoc cref="object.ToString()" />
			public override string ToString()
				=> $"get indexer [{{Formatted(a)}}]";
		}

		""";

	private static string Setter(Arity a) => $$"""
		/// <summary>
		///     An access of an indexer setter with {{TypedParameters(a)}}.
		/// </summary>
		[DebuggerDisplay("{ToString()}")]
		#if !DEBUG
		[DebuggerNonUserCode]
		#endif
		public class IndexerSetterAccess<{{a.Types}}, TValue>({{a.Join(i => $"T{i} parameter{i}")}}, TValue value) : IndexerAccess
		{
			{{a.Lines(i => Property(a, i), "\t", blankLines: true)}}

			/// <summary>
			///     The typed value the indexer was being set to.
			/// </summary>
			public TValue TypedValue { get; } = value;

		{{Overrides(a)}}

			/// <inheritdoc cref="object.ToString()" />
			public override string ToString()
				=> $"set indexer [{{Formatted(a)}}] to {ValueFormatter.Format(TypedValue)}";
		}

		""";

	private static string TypedParameters(Arity a) => a.Plural("a single typed parameter", $"{a.CountWord} typed parameters");

	private static string Formatted(Arity a) => a.Join(i => "{ValueFormatter.Format(Parameter" + i + ")}");

	private static string Property(Arity a, uint index) => $$"""
		/// <summary>
		///     The {{a.Position(index)}} parameter value of the indexer.
		/// </summary>
		public T{{index}} Parameter{{index}} { get; } = parameter{{index}};
		""";

	private static string Overrides(Arity a) => $$"""
			/// <inheritdoc cref="IndexerAccess.ParameterCount" />
			public override int ParameterCount => {{a.Count}};

			/// <inheritdoc cref="IndexerAccess.GetParameterValueAt(int)" />
			public override object? GetParameterValueAt(int index)
				=> index switch
				{
					{{a.Lines(i => $"{i - 1} => Parameter{i},", "\t\t\t")}}
					_ => null,
				};

			/// <inheritdoc cref="IndexerAccess.TraverseStorage(Mockolate.Internals.IndexerValueStorage?, bool)" />
			protected override IndexerValueStorage? TraverseStorage(IndexerValueStorage? storage, bool createMissing)
			{
				IndexerValueStorage? s = storage;
				if (s is null)
				{
					return null;
				}

				{{a.Lines(i => TraverseStep(a, i), "\t\t", blankLines: true)}}
			}
		""";

	private static string TraverseStep(Arity a, uint index) => index < a.Count
		? $$"""
			s = createMissing ? s.GetOrAddChildDispatch(Parameter{{index}}) : s.GetChildDispatch(Parameter{{index}});
			if (s is null)
			{
				return null;
			}
			"""
		: $"return createMissing ? s.GetOrAddChildDispatch(Parameter{index}) : s.GetChildDispatch(Parameter{index});";
}

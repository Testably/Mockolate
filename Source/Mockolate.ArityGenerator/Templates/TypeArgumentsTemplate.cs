namespace Mockolate.ArityGenerator.Templates;

internal static class TypeArgumentsTemplate
{
	public static string Render() => Template.File("Mockolate.Internals", ["System", "System.Collections.Generic",], Declaration);

	private static string Declaration(Arity a) => $$"""
		public static partial class TypeArguments
		{
			/// <summary>
			///     The read-only list of the type {{a.Plural("argument", "arguments")}} {{a.TypeParamRefs}}.
			/// </summary>
			public static IReadOnlyList<Type> Of<{{a.Types}}>()
				=> Holder<{{a.Types}}>.Value;

			private static class Holder<{{a.Types}}>
			{
				internal static readonly IReadOnlyList<Type> Value = Array.AsReadOnly(new[] { {{a.Join(i => $"typeof(T{i})")}}, });
			}
		}

		""";
}

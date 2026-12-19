namespace Mockolate.ArityGenerator;

/// <summary>
///     The parts of a template that depend on the number of parameters.
/// </summary>
internal sealed class Arity(int count)
{
	private static readonly string[] CountWords = ["zero", "one", "two", "three", "four",];
	private static readonly string[] OrdinalWords = ["zeroth", "first", "second", "third", "fourth",];

	/// <summary>
	///     The arities the library declares: one to four parameters.
	/// </summary>
	public static Arity[] All { get; } = [new(1), new(2), new(3), new(4),];

	/// <summary>
	///     The number of parameters.
	/// </summary>
	public int Count { get; } = count;

	/// <summary>
	///     The type parameters, e.g. <c>T1, T2</c>.
	/// </summary>
	public string Types => Join(i => $"T{i}");

	/// <summary>
	///     The discards for the parameters, e.g. <c>_, _</c>.
	/// </summary>
	public string Discards => Join(_ => "_");

	/// <summary>
	///     The number of parameters as a word, e.g. <c>two</c>.
	/// </summary>
	public string CountWord => CountWords[Count];

	/// <summary>
	///     The number of parameters in words, e.g. <c>one parameter</c> or <c>two parameters</c>.
	/// </summary>
	public string Parameters => Count == 1 ? "one parameter" : $"{CountWord} parameters";

	/// <summary>
	///     The <paramref name="singular" /> for one parameter, otherwise the <paramref name="plural" />.
	/// </summary>
	public string Plural(string singular, string plural) => Count == 1 ? singular : plural;

	/// <summary>
	///     The documentation references to the type parameters, e.g. <c>T1, T2 and T3</c>.
	/// </summary>
	public string TypeParamRefs => List(i => $"<typeparamref name=\"T{i}\" />");

	/// <summary>
	///     The ordinal of the parameter at the one-based <paramref name="index" />, e.g. <c>second</c>.
	/// </summary>
	public static string Ordinal(int index) => OrdinalWords[index];

	/// <summary>
	///     The <see cref="Ordinal(int)" /> of the parameter at the one-based <paramref name="index" />, or <c>single</c>
	///     when there is only one parameter.
	/// </summary>
	public string Position(int index) => Count == 1 ? "single" : Ordinal(index);

	/// <summary>
	///     The documentation references to the parameters with the <paramref name="name" />, e.g. <c>p1, p2 and p3</c>.
	/// </summary>
	public string ParamRefs(Func<int, string> name) => List(i => $"<paramref name=\"{name(i)}\" />");

	/// <summary>
	///     The <paramref name="item" /> of every parameter, separated by the <paramref name="separator" />.
	/// </summary>
	public string Join(Func<int, string> item, string separator = ", ")
		=> string.Join(separator, Enumerable.Range(1, Count).Select(item));

	/// <summary>
	///     The <paramref name="item" /> of every parameter on its own lines, indented by the <paramref name="indent" />.
	/// </summary>
	public string Lines(Func<int, string> item, string indent, bool blankLines = false)
		=> Join(i => item(i).Replace("\n", "\n" + indent), blankLines ? "\n\n" + indent : "\n" + indent);

	/// <summary>
	///     The <paramref name="item" /> of every parameter as an enumeration, e.g. <c>a, b and c</c>.
	/// </summary>
	public string List(Func<int, string> item)
		=> Count == 1 ? item(1) : $"{string.Join(", ", Enumerable.Range(1, Count - 1).Select(item))} and {item(Count)}";

	/// <summary>
	///     The <paramref name="condition" /> of every parameter combined with <c>&amp;&amp;</c>, in parentheses for more than one.
	/// </summary>
	public string And(Func<int, string> condition) => Count == 1 ? condition(1) : $"({Join(condition, " && ")})";

	/// <summary>
	///     The state that passes the parameters with the <paramref name="prefix" /> to a static lambda: the single value or
	///     a value tuple.
	/// </summary>
	public string State(string prefix) => Count == 1 ? $"{prefix}1" : $"({Join(i => $"{prefix}{i}")})";

	/// <summary>
	///     The arguments that the static lambda reads from the <see cref="State(string)" />.
	/// </summary>
	public string StateArguments(string prefix) => Count == 1 ? "state" : Join(i => $"state.{prefix}{i}");
}

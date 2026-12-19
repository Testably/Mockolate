namespace Mockolate.ArityGenerator.Templates;

/// <summary>
///     The parts that the templates of the ref struct setups share. The templates start at two parameters, because the
///     setups with one parameter use other public names (<c>T</c>, <c>matcher</c>, <c>value</c>) and are written by hand.
/// </summary>
internal static class RefStruct
{
	/// <summary>
	///     A file in the <c>Mockolate.Setup</c> namespace that declares the <paramref name="declaration" /> for two to four
	///     parameters on the frameworks that support <c>allows ref struct</c>.
	/// </summary>
	public static string File(string[] usings, Func<Arity, string> declaration)
		=> Template.File("Mockolate.Setup", usings, declaration, 2, "NET9_0_OR_GREATER");

	/// <summary>
	///     The <c>allows ref struct</c> constraints of the type parameters.
	/// </summary>
	public static string Constraints(Arity a) => a.Lines(i => $"where T{i} : allows ref struct", "\t");

	/// <summary>
	///     The fields of the parameter matchers.
	/// </summary>
	public static string Fields(Arity a) => a.Lines(i => $"private readonly IParameterMatch<T{i}>? _matcher{i};", "\t");

	/// <summary>
	///     The optional constructor parameters of the parameter matchers.
	/// </summary>
	public static string MatcherParameters(Arity a) => a.Join(i => $"IParameterMatch<T{i}>? matcher{i} = null", ",\n\t\t");

	/// <summary>
	///     The assignments of the constructor parameters to the matcher fields.
	/// </summary>
	public static string AssignMatchers(Arity a) => a.Lines(i => $"_matcher{i} = matcher{i};", "\t\t");

	/// <summary>
	///     Whether every matcher accepts the parameter with the <paramref name="name" /> prefix.
	/// </summary>
	public static string Matches(Arity a, string name)
		=> a.Join(i => $"(_matcher{i} is null || _matcher{i}.Matches({name}{i}))", "\n\t\t   && ");

	/// <summary>
	///     The calls of the matcher callbacks with the parameter with the <paramref name="name" /> prefix.
	/// </summary>
	public static string InvokeCallbacks(Arity a, string name) => a.Lines(i => $"_matcher{i}?.InvokeCallbacks({name}{i});", "\t\t");

	/// <summary>
	///     The interpolation holes that describe the matchers in <c>ToString()</c>.
	/// </summary>
	public static string Describe(Arity a)
		=> a.Join(i => "{_matcher" + i + "?.ToString() ?? $\"<{typeof(T" + i + ").Name} ref struct>\"}");

	/// <summary>
	///     The methods that return the matcher of each parameter slot.
	/// </summary>
	public static string GetMatchers(Arity a) => a.Lines(i => $$"""
		/// <summary>
		///     Returns the matcher for the {{Arity.Ordinal(i)}} parameter slot.
		/// </summary>
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		public IParameterMatch<T{{i}}>? GetMatcher{{i}}()
			=> _matcher{{i}};
		""", "\t", blankLines: true);

	/// <summary>
	///     The explicit implementations of the <paramref name="setup" /> interface whose methods return the
	///     <paramref name="value" /> type or throw.
	/// </summary>
	public static string ReturnsAndThrows(string setup, string value) => $$"""
			{{setup}} {{setup}}.SkippingBaseClass(bool skipBaseClass)
			{
				_skipBaseClass = skipBaseClass;
				return this;
			}

			{{setup}} {{setup}}.Returns({{value}} returnValue)
			{
				_returnFactory = () => returnValue;
				return this;
			}

			{{setup}} {{setup}}.Returns(Func<{{value}}> returnFactory)
			{
				_returnFactory = returnFactory;
				return this;
			}

			{{setup}} {{setup}}.Throws<TException>()
			{
				_throwAction = static () => new TException();
				return this;
			}

			{{setup}} {{setup}}.Throws(Exception exception)
			{
				_throwAction = () => exception;
				return this;
			}

			{{setup}} {{setup}}.Throws(Func<Exception> exceptionFactory)
			{
				_throwAction = exceptionFactory;
				return this;
			}
		""";
}

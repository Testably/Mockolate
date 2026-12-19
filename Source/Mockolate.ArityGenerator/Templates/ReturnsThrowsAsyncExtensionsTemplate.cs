namespace Mockolate.ArityGenerator.Templates;

internal static class ReturnsThrowsAsyncExtensionsTemplate
{
	public static string Render()
		=> Template.File("Mockolate", ["System", "System.Threading.Tasks", "Mockolate.Setup",], Declaration);

	private static string Declaration(Arity a) => $$"""
		public static partial class ReturnsThrowsAsyncExtensions
		{
		{{Blocks(a, "Task", "task")}}

		#if NET8_0_OR_GREATER
		{{Blocks(a, "ValueTask", "value-task")}}
		#endif
		}

		""";

	private static string Blocks(Arity a, string task, string kind)
	{
		string g = $"{task}<TReturn>, {a.Types}";
		string typeParams = $$"""
			/// <typeparam name="TReturn">The {{kind}} result type produced by the asynchronous method.</typeparam>
				{{a.Lines(i => $"/// <typeparam name=\"T{i}\">The type of the {Arity.Ordinal(i)} method argument.</typeparam>", "\t")}}
				/// <param name="setup">The method setup to extend.</param>
			""";
		return $$"""
				/// <summary>
				///     Extensions for method setups returning a <see cref="{{task}}{TResult}" /> with {{a.Parameters}}.
				/// </summary>
				{{typeParams}}
				extension<TReturn, {{a.Types}}>(IReturnMethodSetup<{{g}}> setup)
				{
					/// <summary>
					///     Appends <paramref name="returnValue" /> to the sequence - the next matching invocation returns a completed
					///     <see cref="{{task}}{TReturn}" /> carrying this value.
					/// </summary>
					/// <remarks>
					///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
					///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
					/// </remarks>
					/// <param name="returnValue">The value returned on the next matching invocation.</param>
					/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
					public IReturnMethodSetupReturnBuilder<{{g}}> ReturnsAsync(TReturn returnValue)
						=> setup.Returns({{task}}.FromResult(returnValue));

					/// <summary>
					///     Appends a lazy async return to the sequence; <paramref name="callback" /> is invoked on each matching
					///     invocation and its result is wrapped in a completed <see cref="{{task}}{TReturn}" />.
					/// </summary>
					/// <remarks>
					///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
					///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
					/// </remarks>
					/// <param name="callback">The factory invoked on every matching invocation to produce the return value.</param>
					/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
					public IReturnMethodSetupReturnBuilder<{{g}}> ReturnsAsync(Func<TReturn> callback)
						=> setup.Returns(() => {{task}}.FromResult(callback()));

					/// <summary>
					///     Appends an entry that faults the returned <see cref="{{task}}{TReturn}" /> with <paramref name="exception" />
					///     so awaiting it throws.
					/// </summary>
					/// <remarks>
					///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
					///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
					/// </remarks>
					/// <param name="exception">The exception to throw on the next matching invocation.</param>
					/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
					public IReturnMethodSetupReturnBuilder<{{g}}> ThrowsAsync(Exception exception)
						=> setup.Returns({{task}}.FromException<TReturn>(exception));

					/// <summary>
					///     Appends an entry that invokes <paramref name="callback" /> to build the exception the returned
					///     <see cref="{{task}}{TReturn}" /> is faulted with.
					/// </summary>
					/// <remarks>
					///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
					///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
					/// </remarks>
					/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
					/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
					public IReturnMethodSetupReturnBuilder<{{g}}> ThrowsAsync(Func<Exception> callback)
						=> setup.Returns(() => {{task}}.FromException<TReturn>(callback()));
				}

				/// <summary>
				///     Extensions for method callback setups returning a <see cref="{{task}}{TResult}" /> with {{a.Parameters}}.
				/// </summary>
				{{typeParams}}
				extension<TReturn, {{a.Types}}>(IReturnMethodSetupWithCallback<{{g}}> setup)
				{
					/// <summary>
					///     Appends a lazy async return that receives the method's {{a.Plural("argument", "arguments")}} and produces the value wrapped in a
					///     completed <see cref="{{task}}{TReturn}" />.
					/// </summary>
					/// <remarks>
					///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
					///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
					/// </remarks>
					/// <param name="callback">The factory invoked on every matching invocation; receives the method arguments and produces the return value.</param>
					/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
					public IReturnMethodSetupReturnBuilder<{{g}}> ReturnsAsync(Func<{{a.Types}}, TReturn> callback)
						=> setup.Returns(({{a.Join(i => $"v{i}")}}) => {{task}}.FromResult(callback({{a.Join(i => $"v{i}")}})));

					/// <summary>
					///     Appends an entry that invokes <paramref name="callback" /> with the method's {{a.Plural("argument", "arguments")}} to build the
					///     exception the returned <see cref="{{task}}{TReturn}" /> is faulted with.
					/// </summary>
					/// <remarks>
					///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
					///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
					/// </remarks>
					/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
					/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
					public IReturnMethodSetupReturnBuilder<{{g}}> ThrowsAsync(Func<{{a.Types}}, Exception> callback)
						=> setup.Returns(({{a.Join(i => $"p{i}")}}) => {{task}}.FromException<TReturn>(callback({{a.Join(i => $"p{i}")}})));
				}
			""";
	}
}

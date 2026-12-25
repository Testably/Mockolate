namespace Mockolate.ArityGenerator.Templates;

internal static class MethodSetupInterfacesTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Setup", ["System",], a => Return(a) + "\n" + Void(a));

	private static string Return(Arity a)
	{
		string g = $"TReturn, {a.Types}";
		string v = $"in TReturn, {a.Join(i => $"out T{i}")}";
		return $$"""
			/// <summary>
			///     Setup for a mocked method with {{a.Parameters}} that returns
			///     <typeparamref name="TReturn" />.
			/// </summary>
			/// <remarks>
			///     Reached via <c>sut.Mock.Setup.MethodName(...)</c>. Chain <see cref="Returns(TReturn)" /> /
			///     <see cref="Throws{TException}" /> to define a sequence of responses, and <see cref="Do(Action)" /> to attach
			///     side-effects. Consecutive <c>Returns</c>/<c>Throws</c>/<c>Do</c> calls build a sequence that cycles once
			///     exhausted - terminate with <c>.Forever()</c> to freeze on the last entry, or use <c>.For(n)</c> / <c>.Only(n)</c>
			///     / <c>.When(predicate)</c> on the builders to control repetition and gating.
			///     <para />
			///     For async methods, use the <c>.ReturnsAsync(...)</c> / <c>.ThrowsAsync(...)</c> overloads from
			///     <see cref="ReturnsThrowsAsyncExtensions" /> instead of wrapping a <see cref="System.Threading.Tasks.Task" /> in
			///     <c>.Returns(...)</c>.
			/// </remarks>
			public interface IReturnMethodSetup<{{v}}> : IMethodSetup
			{
				/// <summary>
				///     Overrides <see cref="MockBehavior.SkipBaseClass" /> for this method only.
				/// </summary>
				/// <remarks>
				///     Only meaningful for class mocks. When <see langword="false" /> (the default on mocks) the base-class
				///     implementation runs and its return value is used as the default value for un-configured invocations; when
				///     <see langword="true" /> the base-class implementation is skipped entirely.
				/// </remarks>
				/// <param name="skipBaseClass">Whether to skip the base-class implementation. Defaults to <see langword="true" />.</param>
				/// <returns>The same setup instance, to allow chaining.</returns>
				IReturnMethodSetup<{{g}}> SkippingBaseClass(bool skipBaseClass = true);

				/// <summary>
				///     Appends a side-effect callback to the sequence; <paramref name="callback" /> runs whenever the method is
				///     invoked.
				/// </summary>
				/// <param name="callback">The action to invoke on every matching invocation.</param>
				/// <returns>A builder for chaining repetition/gating operators.</returns>
				IReturnMethodSetupCallbackBuilder<{{g}}> Do(Action callback);

				/// <summary>
				///     Switches the mock's current scenario to <paramref name="scenario" /> whenever the method is invoked - useful
				///     to model state transitions.
				/// </summary>
				/// <param name="scenario">The name of the scenario to transition to.</param>
				/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
				IReturnMethodSetupParallelCallbackBuilder<{{g}}> TransitionTo(string scenario);

				/// <summary>
				///     Appends a lazy return to the sequence; <paramref name="callback" /> is invoked on each matching invocation
				///     and its result is returned.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="callback">The factory invoked on every matching invocation to produce the return value.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Returns(Func<TReturn> callback);

				/// <summary>
				///     Appends <paramref name="returnValue" /> to the sequence - the next matching invocation returns this value.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="returnValue">The value returned on the next matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Returns(TReturn returnValue);

				/// <summary>
				///     Appends an entry that throws a freshly-constructed <typeparamref name="TException" /> on the next matching
				///     invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <typeparam name="TException">The exception type; a new instance is created per invocation.</typeparam>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Throws<TException>()
					where TException : Exception, new();

				/// <summary>
				///     Appends an entry that throws <paramref name="exception" /> on the next matching invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="exception">The exception to throw on the next matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Throws(Exception exception);

				/// <summary>
				///     Appends an entry that invokes <paramref name="callback" /> to build the exception thrown on the next
				///     matching invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Throws(Func<Exception> callback);
			}

			/// <summary>
			///     Parameter-aware overloads for <see cref="IReturnMethodSetup{{{g}}}" /> - <c>Do</c>,
			///     <c>Returns</c> and <c>Throws</c> variants whose callbacks receive the method's {{a.Plural("argument", "arguments")}}.
			/// </summary>
			public interface IReturnMethodSetupWithCallback<{{v}}> : IReturnMethodSetup<{{g}}>
			{
				/// <summary>
				///     Appends a side-effect callback that receives the method's {{a.Plural("argument", "arguments")}} whenever the method is invoked.
				/// </summary>
				/// <param name="callback">The action to invoke on every matching invocation; receives the method arguments.</param>
				/// <returns>A builder for chaining repetition/gating operators.</returns>
				IReturnMethodSetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}> callback);

				/// <summary>
				///     Appends a side-effect callback that receives a zero-based invocation counter and the method's {{a.Plural("argument", "arguments")}}.
				/// </summary>
				/// <param name="callback">The action to invoke on every matching invocation; receives a zero-based invocation counter and the method arguments.</param>
				/// <returns>A builder for chaining repetition/gating operators.</returns>
				IReturnMethodSetupCallbackBuilder<{{g}}> Do(Action<int, {{a.Types}}> callback);

				/// <summary>
				///     Appends a lazy return that receives the method's {{a.Plural("argument", "arguments")}} and produces the value to return.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="callback">The factory invoked on every matching invocation; receives the method arguments and produces the return value.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TReturn> callback);

				/// <summary>
				///     Appends an entry that invokes <paramref name="callback" /> with the method's {{a.Plural("argument", "arguments")}} to build the
				///     exception thrown on the next matching invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
				///     first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IReturnMethodSetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, Exception> callback);
			}

			/// <summary>
			///     Sets up a callback for a method returning <typeparamref name="TReturn" />.
			/// </summary>
			public interface IReturnMethodSetupCallbackBuilder<{{v}}>
				: IReturnMethodSetupParallelCallbackBuilder<{{g}}>
			{
				/// <summary>
				///     Runs the callback in parallel to the other callbacks.
				/// </summary>
				/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
				IReturnMethodSetupParallelCallbackBuilder<{{g}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel callback for a method returning <typeparamref name="TReturn" />.
			/// </summary>
			public interface IReturnMethodSetupParallelCallbackBuilder<{{v}}>
				: IReturnMethodSetupCallbackWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the callback to only execute for method invocations where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the method has been invoked so far.
				/// </remarks>
				/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IReturnMethodSetupCallbackWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when callback for a method returning <typeparamref name="TReturn" />.
			/// </summary>
			public interface IReturnMethodSetupCallbackWhenBuilder<{{v}}>
				: IReturnMethodSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the callback for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IReturnMethodSetupParallelCallbackBuilder{TReturn}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />
				///     ).
				/// </remarks>
				/// <param name="times">The number of executions before the callback cycles back to the first entry in the sequence.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IReturnMethodSetupCallbackWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the callback after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IReturnMethodSetupParallelCallbackBuilder{TReturn}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />
				///     ).
				/// </remarks>
				/// <param name="times">The number of executions after which the callback stops firing.</param>
				/// <returns>The outer setup for chaining additional returns/throws.</returns>
				IReturnMethodSetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Sets up a return/throw builder for a method returning <typeparamref name="TReturn" />.
			/// </summary>
			public interface IReturnMethodSetupReturnBuilder<{{v}}>
				: IReturnMethodSetupReturnWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the return/throw to only execute for method invocations where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the method has been invoked so far.
				/// </remarks>
				/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IReturnMethodSetupReturnWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when builder for returns/throws for a method returning <typeparamref name="TReturn" />.
			/// </summary>
			public interface IReturnMethodSetupReturnWhenBuilder<{{v}}>
				: IReturnMethodSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the return/throw for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IReturnMethodSetupReturnBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />
				///     ).
				/// </remarks>
				/// <param name="times">The number of executions before the callback cycles back to the first entry in the sequence.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IReturnMethodSetupReturnWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the return/throw after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IReturnMethodSetupReturnBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />
				///     ).
				/// </remarks>
				/// <param name="times">The number of executions after which the callback stops firing.</param>
				/// <returns>The outer setup for chaining additional returns/throws.</returns>
				IReturnMethodSetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Allows ignoring the provided parameters.
			/// </summary>
			public interface IReturnMethodSetupParameterIgnorer<{{v}}>
				: IReturnMethodSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Replaces the explicit parameter matcher with <see cref="Match.AnyParameters()" />.
				/// </summary>
				/// <returns>The same setup instance, to allow chaining.</returns>
				IReturnMethodSetup<{{g}}> AnyParameters();
			}

			""";
	}

	private static string Void(Arity a)
	{
		string g = a.Types;
		string v = a.Join(i => $"out T{i}");
		return $$"""
			/// <summary>
			///     Setup for a mocked method with {{a.Parameters}} that returns <see langword="void" />.
			/// </summary>
			/// <remarks>
			///     Reached via <c>sut.Mock.Setup.MethodName(...)</c>. Chain <see cref="Throws{TException}" /> /
			///     <see cref="DoesNotThrow" /> to build a sequence of responses, and <see cref="Do(Action)" /> to attach
			///     side-effects. Consecutive entries form a sequence that cycles once exhausted - terminate with
			///     <c>.Forever()</c> to freeze on the last entry, or use <c>.For(n)</c> / <c>.Only(n)</c> /
			///     <c>.When(predicate)</c> on the builders to control repetition and gating.
			/// </remarks>
			public interface IVoidMethodSetup<{{v}}> : IMethodSetup
			{
				/// <summary>
				///     Overrides <see cref="MockBehavior.SkipBaseClass" /> for this method only.
				/// </summary>
				/// <remarks>
				///     Only meaningful for class mocks. When <see langword="false" /> (the default on mocks) the base-class
				///     implementation runs as part of the invocation; when <see langword="true" /> it is skipped entirely.
				/// </remarks>
				/// <param name="skipBaseClass">Whether to skip the base-class implementation. Defaults to <see langword="true" />.</param>
				/// <returns>The same setup instance, to allow chaining.</returns>
				IVoidMethodSetup<{{g}}> SkippingBaseClass(bool skipBaseClass = true);

				/// <summary>
				///     Appends a side-effect callback to the sequence; <paramref name="callback" /> runs whenever the method is
				///     invoked.
				/// </summary>
				/// <param name="callback">The action to invoke on every matching invocation.</param>
				/// <returns>A builder for chaining repetition/gating operators.</returns>
				IVoidMethodSetupCallbackBuilder<{{g}}> Do(Action callback);

				/// <summary>
				///     Switches the mock's current scenario to <paramref name="scenario" /> whenever the method is invoked - useful
				///     to model state transitions.
				/// </summary>
				/// <param name="scenario">The name of the scenario to transition to.</param>
				/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
				IVoidMethodSetupParallelCallbackBuilder<{{g}}> TransitionTo(string scenario);

				/// <summary>
				///     Appends a &quot;does-nothing&quot; entry to the sequence - useful between <see cref="Throws{TException}" />
				///     entries to model &quot;throw, succeed, throw&quot; patterns.
				/// </summary>
				/// <remarks>
				///     Call <c>Throws</c>/<c>DoesNotThrow</c> multiple times to build a sequence; once exhausted it cycles back
				///     to the first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <returns>The same setup instance, to allow chaining.</returns>
				IVoidMethodSetup<{{g}}> DoesNotThrow();

				/// <summary>
				///     Appends an entry that throws a freshly-constructed <typeparamref name="TException" /> on the next matching
				///     invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Throws</c>/<c>DoesNotThrow</c> multiple times to build a sequence; once exhausted it cycles back
				///     to the first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <typeparam name="TException">The exception type; a new instance is created per invocation.</typeparam>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IVoidMethodSetupReturnBuilder<{{g}}> Throws<TException>()
					where TException : Exception, new();

				/// <summary>
				///     Appends an entry that throws <paramref name="exception" /> on the next matching invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Throws</c>/<c>DoesNotThrow</c> multiple times to build a sequence; once exhausted it cycles back
				///     to the first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="exception">The exception to throw on the next matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IVoidMethodSetupReturnBuilder<{{g}}> Throws(Exception exception);

				/// <summary>
				///     Appends an entry that invokes <paramref name="callback" /> to build the exception thrown on the next
				///     matching invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Throws</c>/<c>DoesNotThrow</c> multiple times to build a sequence; once exhausted it cycles back
				///     to the first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IVoidMethodSetupReturnBuilder<{{g}}> Throws(Func<Exception> callback);
			}

			/// <summary>
			///     Parameter-aware overloads for <see cref="IVoidMethodSetup{{{g}}}" /> - <c>Do</c> and <c>Throws</c>
			///     variants whose callbacks receive the method's {{a.Plural("argument", "arguments")}}.
			/// </summary>
			public interface IVoidMethodSetupWithCallback<{{v}}> : IVoidMethodSetup<{{g}}>
			{
				/// <summary>
				///     Appends a side-effect callback that receives the method's {{a.Plural("argument", "arguments")}} whenever the method is invoked.
				/// </summary>
				/// <param name="callback">The action to invoke on every matching invocation; receives the method arguments.</param>
				/// <returns>A builder for chaining repetition/gating operators.</returns>
				IVoidMethodSetupCallbackBuilder<{{g}}> Do(Action<{{g}}> callback);

				/// <summary>
				///     Appends a side-effect callback that receives a zero-based invocation counter and the method's {{a.Plural("argument", "arguments")}}.
				/// </summary>
				/// <param name="callback">The action to invoke on every matching invocation; receives a zero-based invocation counter and the method arguments.</param>
				/// <returns>A builder for chaining repetition/gating operators.</returns>
				IVoidMethodSetupCallbackBuilder<{{g}}> Do(Action<int, {{g}}> callback);

				/// <summary>
				///     Appends an entry that invokes <paramref name="callback" /> with the method's {{a.Plural("argument", "arguments")}} to build the
				///     exception thrown on the next matching invocation.
				/// </summary>
				/// <remarks>
				///     Call <c>Throws</c>/<c>DoesNotThrow</c> multiple times to build a sequence; once exhausted it cycles back
				///     to the first entry unless the last one is followed by <c>.Forever()</c>.
				/// </remarks>
				/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
				/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
				IVoidMethodSetupReturnBuilder<{{g}}> Throws(Func<{{g}}, Exception> callback);
			}

			/// <summary>
			///     Sets up a callback for a method returning <see langword="void" />.
			/// </summary>
			public interface IVoidMethodSetupCallbackBuilder<{{v}}>
				: IVoidMethodSetupParallelCallbackBuilder<{{g}}>
			{
				/// <summary>
				///     Runs the callback in parallel to the other callbacks.
				/// </summary>
				/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
				IVoidMethodSetupParallelCallbackBuilder<{{g}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel callback for a method returning <see langword="void" />.
			/// </summary>
			public interface IVoidMethodSetupParallelCallbackBuilder<{{v}}>
				: IVoidMethodSetupCallbackWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the callback to only execute for method invocations where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the method has been invoked so far.
				/// </remarks>
				/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IVoidMethodSetupCallbackWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when callback for a method returning <see langword="void" />.
			/// </summary>
			public interface IVoidMethodSetupCallbackWhenBuilder<{{v}}>
				: IVoidMethodSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the callback for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IVoidMethodSetupParallelCallbackBuilder.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				/// <param name="times">The number of executions before the callback cycles back to the first entry in the sequence.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IVoidMethodSetupCallbackWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the callback after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IVoidMethodSetupParallelCallbackBuilder.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				/// <param name="times">The number of executions after which the callback stops firing.</param>
				/// <returns>The outer setup for chaining additional returns/throws.</returns>
				IVoidMethodSetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Sets up a throw builder for a method returning <see langword="void" />.
			/// </summary>
			public interface IVoidMethodSetupReturnBuilder<{{v}}>
				: IVoidMethodSetupReturnWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the throw to only execute for method invocations where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the method has been invoked so far.
				/// </remarks>
				/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IVoidMethodSetupReturnWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when builder for throws for a method returning <see langword="void" />.
			/// </summary>
			public interface IVoidMethodSetupReturnWhenBuilder<{{v}}>
				: IVoidMethodSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the throw for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IVoidMethodSetupReturnBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				/// <param name="times">The number of executions before the callback cycles back to the first entry in the sequence.</param>
				/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
				IVoidMethodSetupReturnWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the throw after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IVoidMethodSetupReturnBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				/// <param name="times">The number of executions after which the callback stops firing.</param>
				/// <returns>The outer setup for chaining additional returns/throws.</returns>
				IVoidMethodSetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Allows ignoring the provided parameters.
			/// </summary>
			public interface IVoidMethodSetupParameterIgnorer<{{v}}>
				: IVoidMethodSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Replaces the explicit parameter matcher with <see cref="Match.AnyParameters()" />.
				/// </summary>
				/// <returns>The same setup instance, to allow chaining.</returns>
				IVoidMethodSetup<{{g}}> AnyParameters();
			}

			""";
	}
}

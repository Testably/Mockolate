using System;
using Mockolate.Interactions;

namespace Mockolate.Setup;

/// <summary>
///     Marker interface for method setups.
/// </summary>
public interface IMethodSetup : ISetup
{
	/// <summary>
	///     The name of the method.
	/// </summary>
	string Name { get; }
}

/// <summary>
///     Interface for verifiable method setup.
/// </summary>
public interface IVerifiableMethodSetup
{
	/// <summary>
	///     Checks if the setup matches the method invocations.
	/// </summary>
	bool Matches(IMethodInteraction interaction);
}

/// <summary>
///     Setup for a parameterless mocked method that returns <typeparamref name="TReturn" />.
/// </summary>
/// <remarks>
///     Reached via <c>sut.Mock.Setup.MethodName()</c>. Chain <see cref="Returns(TReturn)" /> /
///     <see cref="Throws{TException}" /> to define a sequence of responses, and <see cref="Do(Action)" /> to attach
///     side-effects. Consecutive <c>Returns</c>/<c>Throws</c>/<c>Do</c> calls build a sequence that cycles once
///     exhausted - terminate with <c>.Forever()</c> to freeze on the last entry, or use <c>.For(n)</c> / <c>.Only(n)</c>
///     / <c>.When(predicate)</c> on the builders to control repetition and gating.
///     <para />
///     For async methods, use the <c>.ReturnsAsync(...)</c> / <c>.ThrowsAsync(...)</c> overloads from
///     <see cref="ReturnsThrowsAsyncExtensions" /> instead of wrapping a <see cref="System.Threading.Tasks.Task" /> in
///     <c>.Returns(...)</c>.
/// </remarks>
public interface IReturnMethodSetup<in TReturn> : IMethodSetup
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
	IReturnMethodSetup<TReturn> SkippingBaseClass(bool skipBaseClass = true);

	/// <summary>
	///     Appends a side-effect callback to the sequence; <paramref name="callback" /> runs whenever the method is
	///     invoked.
	/// </summary>
	/// <param name="callback">The action to invoke on every matching invocation.</param>
	/// <returns>A builder for chaining repetition/gating operators.</returns>
	IReturnMethodSetupCallbackBuilder<TReturn> Do(Action callback);

	/// <summary>
	///     Appends a side-effect callback that receives a zero-based invocation counter.
	/// </summary>
	/// <param name="callback">The action to invoke on every matching invocation; receives a zero-based invocation counter.</param>
	/// <returns>A builder for chaining repetition/gating operators.</returns>
	IReturnMethodSetupCallbackBuilder<TReturn> Do(Action<int> callback);

	/// <summary>
	///     Switches the mock's current scenario to <paramref name="scenario" /> whenever the method is invoked - useful
	///     to model state transitions.
	/// </summary>
	/// <param name="scenario">The name of the scenario to transition to.</param>
	/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
	IReturnMethodSetupParallelCallbackBuilder<TReturn> TransitionTo(string scenario);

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
	IReturnMethodSetupReturnBuilder<TReturn> Returns(Func<TReturn> callback);

	/// <summary>
	///     Appends <paramref name="returnValue" /> to the sequence - the next matching invocation returns this value.
	/// </summary>
	/// <remarks>
	///     Call <c>Returns</c>/<c>Throws</c> multiple times to build a sequence; once exhausted it cycles back to the
	///     first entry unless the last one is followed by <c>.Forever()</c>.
	/// </remarks>
	/// <param name="returnValue">The value returned on the next matching invocation.</param>
	/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
	IReturnMethodSetupReturnBuilder<TReturn> Returns(TReturn returnValue);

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
	IReturnMethodSetupReturnBuilder<TReturn> Throws<TException>()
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
	IReturnMethodSetupReturnBuilder<TReturn> Throws(Exception exception);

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
	IReturnMethodSetupReturnBuilder<TReturn> Throws(Func<Exception> callback);
}

/// <summary>
///     Sets up a callback for a method returning <typeparamref name="TReturn" />.
/// </summary>
public interface IReturnMethodSetupCallbackBuilder<in TReturn>
	: IReturnMethodSetupParallelCallbackBuilder<TReturn>
{
	/// <summary>
	///     Runs the callback in parallel to the other callbacks.
	/// </summary>
	/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
	IReturnMethodSetupParallelCallbackBuilder<TReturn> InParallel();
}

/// <summary>
///     Sets up a parallel callback for a method returning <typeparamref name="TReturn" />.
/// </summary>
public interface IReturnMethodSetupParallelCallbackBuilder<in TReturn>
	: IReturnMethodSetupCallbackWhenBuilder<TReturn>
{
	/// <summary>
	///     Limits the callback to only execute for method invocations where the predicate returns true.
	/// </summary>
	/// <remarks>
	///     Provides a zero-based counter indicating how many times the method has been invoked so far.
	/// </remarks>
	/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
	/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
	IReturnMethodSetupCallbackWhenBuilder<TReturn> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a method returning <typeparamref name="TReturn" />.
/// </summary>
public interface IReturnMethodSetupCallbackWhenBuilder<in TReturn>
	: IReturnMethodSetup<TReturn>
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
	IReturnMethodSetupCallbackWhenBuilder<TReturn> For(int times);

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
	IReturnMethodSetup<TReturn> Only(int times);
}

/// <summary>
///     Sets up a return/throw builder for a method returning <typeparamref name="TReturn" />.
/// </summary>
public interface IReturnMethodSetupReturnBuilder<in TReturn>
	: IReturnMethodSetupReturnWhenBuilder<TReturn>
{
	/// <summary>
	///     Limits the return/throw to only execute for method invocations where the predicate returns true.
	/// </summary>
	/// <remarks>
	///     Provides a zero-based counter indicating how many times the method has been invoked so far.
	/// </remarks>
	/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
	/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
	IReturnMethodSetupReturnWhenBuilder<TReturn> When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when builder for returns/throws for a method returning <typeparamref name="TReturn" />.
/// </summary>
public interface IReturnMethodSetupReturnWhenBuilder<in TReturn>
	: IReturnMethodSetup<TReturn>
{
	/// <summary>
	///     Repeats the return/throw for the given number of <paramref name="times" />.
	/// </summary>
	/// <remarks>
	///     The number of times is only counted for actual executions (
	///     <see cref="IReturnMethodSetupReturnBuilder{TReturn}.When(Func{int, bool})" /> evaluates to
	///     <see langword="true" />
	///     ).
	/// </remarks>
	/// <param name="times">The number of executions before the callback cycles back to the first entry in the sequence.</param>
	/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
	IReturnMethodSetupReturnWhenBuilder<TReturn> For(int times);

	/// <summary>
	///     Deactivates the callback after the given number of <paramref name="times" />.
	/// </summary>
	/// <remarks>
	///     The number of times is only counted for actual executions (
	///     <see cref="IReturnMethodSetupReturnBuilder{TReturn}.When(Func{int, bool})" /> evaluates to
	///     <see langword="true" />
	///     ).
	/// </remarks>
	/// <param name="times">The number of executions after which the callback stops firing.</param>
	/// <returns>The outer setup for chaining additional returns/throws.</returns>
	IReturnMethodSetup<TReturn> Only(int times);
}

/// <summary>
///     Setup for a parameterless mocked method that returns <see langword="void" />.
/// </summary>
/// <remarks>
///     Reached via <c>sut.Mock.Setup.MethodName()</c>. Chain <see cref="Throws{TException}" /> /
///     <see cref="DoesNotThrow" /> to build a sequence of responses, and <see cref="Do(Action)" /> to attach
///     side-effects. Consecutive entries form a sequence that cycles once exhausted - terminate with
///     <c>.Forever()</c> to freeze on the last entry, or use <c>.For(n)</c> / <c>.Only(n)</c> /
///     <c>.When(predicate)</c> on the builders to control repetition and gating.
/// </remarks>
public interface IVoidMethodSetup : IMethodSetup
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
	IVoidMethodSetup SkippingBaseClass(bool skipBaseClass = true);

	/// <summary>
	///     Appends a side-effect callback to the sequence; <paramref name="callback" /> runs whenever the method is
	///     invoked.
	/// </summary>
	/// <param name="callback">The action to invoke on every matching invocation.</param>
	/// <returns>A builder for chaining repetition/gating operators.</returns>
	IVoidMethodSetupCallbackBuilder Do(Action callback);

	/// <summary>
	///     Appends a side-effect callback that receives a zero-based invocation counter.
	/// </summary>
	/// <param name="callback">The action to invoke on every matching invocation; receives a zero-based invocation counter.</param>
	/// <returns>A builder for chaining repetition/gating operators.</returns>
	IVoidMethodSetupCallbackBuilder Do(Action<int> callback);

	/// <summary>
	///     Switches the mock's current scenario to <paramref name="scenario" /> whenever the method is invoked - useful
	///     to model state transitions.
	/// </summary>
	/// <param name="scenario">The name of the scenario to transition to.</param>
	/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
	IVoidMethodSetupParallelCallbackBuilder TransitionTo(string scenario);

	/// <summary>
	///     Appends a &quot;does-nothing&quot; entry to the sequence - useful between <see cref="Throws{TException}" />
	///     entries to model &quot;throw, succeed, throw&quot; patterns.
	/// </summary>
	/// <remarks>
	///     Call <c>Throws</c>/<c>DoesNotThrow</c> multiple times to build a sequence; once exhausted it cycles back
	///     to the first entry unless the last one is followed by <c>.Forever()</c>.
	/// </remarks>
	/// <returns>The same setup instance, to allow chaining.</returns>
	IVoidMethodSetup DoesNotThrow();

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
	IVoidMethodSetupReturnBuilder Throws<TException>()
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
	IVoidMethodSetupReturnBuilder Throws(Exception exception);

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
	IVoidMethodSetupReturnBuilder Throws(Func<Exception> callback);
}

/// <summary>
///     Sets up a callback for a method returning <see langword="void" />.
/// </summary>
public interface IVoidMethodSetupCallbackBuilder : IVoidMethodSetupParallelCallbackBuilder
{
	/// <summary>
	///     Runs the callback in parallel to the other callbacks.
	/// </summary>
	/// <returns>A builder for chaining <c>.When(...)</c>, <c>.For(n)</c>, or <c>.Only(n)</c>.</returns>
	IVoidMethodSetupParallelCallbackBuilder InParallel();
}

/// <summary>
///     Sets up a parallel callback for a method returning <see langword="void" />.
/// </summary>
public interface IVoidMethodSetupParallelCallbackBuilder : IVoidMethodSetupCallbackWhenBuilder
{
	/// <summary>
	///     Limits the callback to only execute for method invocations where the predicate returns true.
	/// </summary>
	/// <remarks>
	///     Provides a zero-based counter indicating how many times the method has been invoked so far.
	/// </remarks>
	/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
	/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
	IVoidMethodSetupCallbackWhenBuilder When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when callback for a method returning <see langword="void" />.
/// </summary>
public interface IVoidMethodSetupCallbackWhenBuilder : IVoidMethodSetup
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
	IVoidMethodSetupCallbackWhenBuilder For(int times);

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
	IVoidMethodSetup Only(int times);
}

/// <summary>
///     Sets up a throw builder for a method returning <see langword="void" />.
/// </summary>
public interface IVoidMethodSetupReturnBuilder : IVoidMethodSetupReturnWhenBuilder
{
	/// <summary>
	///     Limits the throw to only execute for method invocations where the predicate returns true.
	/// </summary>
	/// <remarks>
	///     Provides a zero-based counter indicating how many times the method has been invoked so far.
	/// </remarks>
	/// <param name="predicate">A predicate receiving a zero-based counter of how many times the method has been invoked so far.</param>
	/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
	IVoidMethodSetupReturnWhenBuilder When(Func<int, bool> predicate);
}

/// <summary>
///     Sets up a when builder for throws for a method returning <see langword="void" />.
/// </summary>
public interface IVoidMethodSetupReturnWhenBuilder : IVoidMethodSetup
{
	/// <summary>
	///     Repeats the throw for the given number of <paramref name="times" />.
	/// </summary>
	/// <remarks>
	///     The number of times is only counted for actual executions (
	///     <see cref="IVoidMethodSetupReturnBuilder.When(Func{int, bool})" /> evaluates to
	///     <see langword="true" />).
	/// </remarks>
	/// <param name="times">The number of executions before the callback cycles back to the first entry in the sequence.</param>
	/// <returns>A builder for chaining <c>.For(n)</c> or <c>.Only(n)</c>.</returns>
	IVoidMethodSetupReturnWhenBuilder For(int times);

	/// <summary>
	///     Deactivates the throw after the given number of <paramref name="times" />.
	/// </summary>
	/// <remarks>
	///     The number of times is only counted for actual executions (
	///     <see cref="IVoidMethodSetupReturnBuilder.When(Func{int, bool})" /> evaluates to
	///     <see langword="true" />).
	/// </remarks>
	/// <param name="times">The number of executions after which the callback stops firing.</param>
	/// <returns>The outer setup for chaining additional returns/throws.</returns>
	IVoidMethodSetup Only(int times);
}

namespace Mockolate.ArityGenerator.Templates;

internal static class IndexerSetupInterfacesTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Setup", ["System",], a => ReadWrite(a) + "\n" + AccessorRestricted(a));

	private static string ReadWrite(Arity a)
	{
		string g = $"TValue, {a.Types}";
		string v = $"TValue, {a.Join(i => $"out T{i}")}";
		string refs = a.TypeParamRefs;
		return $$"""
			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer getter for {{refs}}.
			/// </summary>
			public interface IIndexerGetterSetup<{{v}}>
			{
				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's getter is accessed.
				/// </summary>
				IIndexerGetterSetupCallbackBuilder<{{g}}> Do(Action callback);

				/// <summary>
				///     Transitions the scenario to the given <paramref name="scenario" /> whenever the indexer is read.
				/// </summary>
				/// <param name="scenario">The name of the new scenario.</param>
				IIndexerGetterSetupParallelCallbackBuilder<{{g}}> TransitionTo(string scenario);
			}

			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer getter for {{refs}} with callback support for the {{a.Plural("parameter", "parameters")}}.
			/// </summary>
			public interface IIndexerGetterSetupWithCallback<{{v}}> : IIndexerGetterSetup<{{g}}>
			{
				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's getter is accessed.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer.
				/// </remarks>
				IIndexerGetterSetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}> callback);

				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's getter is accessed.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer and the value of the indexer as last parameter.
				/// </remarks>
				IIndexerGetterSetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}, TValue> callback);

				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's getter is accessed.
				/// </summary>
				/// <remarks>
				///     The callback receives an incrementing access counter as first parameter, the {{a.Plural("parameter", "parameters")}} of the indexer and the
				///     value of the indexer as last parameter.
				/// </remarks>
				IIndexerGetterSetupCallbackBuilder<{{g}}> Do(Action<int, {{a.Types}}, TValue> callback);
			}

			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer setter for {{refs}}.
			/// </summary>
			public interface IIndexerSetterSetup<{{v}}>
			{
				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's setter is accessed.
				/// </summary>
				IIndexerSetterSetupCallbackBuilder<{{g}}> Do(Action callback);

				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's setter is accessed.
				/// </summary>
				/// <remarks>
				///     The callback receives the value the indexer is set to as single parameter.
				/// </remarks>
				IIndexerSetterSetupCallbackBuilder<{{g}}> Do(Action<TValue> callback);

				/// <summary>
				///     Transitions the scenario to the given <paramref name="scenario" /> whenever the indexer is written to.
				/// </summary>
				/// <param name="scenario">The name of the new scenario.</param>
				IIndexerSetterSetupParallelCallbackBuilder<{{g}}> TransitionTo(string scenario);
			}

			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer setter for {{refs}} with callback support for the {{a.Plural("parameter", "parameters")}}.
			/// </summary>
			public interface IIndexerSetterSetupWithCallback<{{v}}> : IIndexerSetterSetup<{{g}}>
			{
				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's setter is accessed.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer and the value the indexer is set to as last parameter.
				/// </remarks>
				IIndexerSetterSetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}, TValue> callback);

				/// <summary>
				///     Registers a callback to be invoked whenever the indexer's setter is accessed.
				/// </summary>
				/// <remarks>
				///     The callback receives an incrementing access counter as first parameter, the {{a.Plural("parameter", "parameters")}} of the indexer and the
				///     value the indexer is set to as last parameter.
				/// </remarks>
				IIndexerSetterSetupCallbackBuilder<{{g}}> Do(Action<int, {{a.Types}}, TValue> callback);
			}

			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetup<{{v}}>
			{
				/// <summary>
				///     Sets up callbacks on the getter.
				/// </summary>
				IIndexerGetterSetupWithCallback<{{g}}> OnGet { get; }

				/// <summary>
				///     Sets up callbacks on the setter.
				/// </summary>
				IIndexerSetterSetupWithCallback<{{g}}> OnSet { get; }

				/// <summary>
				///     Specifies if calling the base class implementation should be skipped.
				/// </summary>
				/// <remarks>
				///     If set to <see langword="false" /> (default value), the base class implementation gets called and
				///     its return values are used as default values.
				///     <para />
				///     If not specified, use <see cref="MockBehavior.SkipBaseClass" />.
				/// </remarks>
				IIndexerSetup<{{g}}> SkippingBaseClass(bool skipBaseClass = true);

				/// <summary>
				///     Initializes the indexer with the given <paramref name="value" />.
				/// </summary>
				IIndexerSetup<{{g}}> InitializeWith(TValue value);

				/// <summary>
				///     Registers the <paramref name="returnValue" /> for this indexer.
				/// </summary>
				IIndexerSetupReturnBuilder<{{g}}> Returns(TValue returnValue);

				/// <summary>
				///     Registers a <paramref name="callback" /> to setup the return value for this indexer.
				/// </summary>
				IIndexerSetupReturnBuilder<{{g}}> Returns(Func<TValue> callback);

				/// <summary>
				///     Registers an <typeparamref name="TException" /> to throw when the indexer is read.
				/// </summary>
				IIndexerSetupReturnBuilder<{{g}}> Throws<TException>() where TException : Exception, new();

				/// <summary>
				///     Registers an <paramref name="exception" /> to throw when the indexer is read.
				/// </summary>
				IIndexerSetupReturnBuilder<{{g}}> Throws(Exception exception);

				/// <summary>
				///     Registers a <paramref name="callback" /> that will calculate the exception to throw when the indexer is read.
				/// </summary>
				IIndexerSetupReturnBuilder<{{g}}> Throws(Func<Exception> callback);
			}

			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer for {{refs}} with callback support for the {{a.Plural("parameter", "parameters")}}.
			/// </summary>
			public interface IIndexerSetupWithCallback<{{v}}> : IIndexerSetup<{{g}}>
			{
				/// <summary>
				///     Initializes the indexer according to the given <paramref name="valueGenerator" />.
				/// </summary>
				IIndexerSetup<{{g}}> InitializeWith(Func<{{a.Types}}, TValue> valueGenerator);

				/// <summary>
				///     Registers a <paramref name="callback" /> to setup the return value for this indexer.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer.
				/// </remarks>
				IIndexerSetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TValue> callback);

				/// <summary>
				///     Registers a <paramref name="callback" /> to setup the return value for this indexer.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer and the value of the indexer as last parameter.
				/// </remarks>
				IIndexerSetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TValue, TValue> callback);

				/// <summary>
				///     Registers a <paramref name="callback" /> that will calculate the exception to throw when the indexer is read.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer.
				/// </remarks>
				IIndexerSetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, Exception> callback);

				/// <summary>
				///     Registers a <paramref name="callback" /> that will calculate the exception to throw when the indexer is read.
				/// </summary>
				/// <remarks>
				///     The callback receives the {{a.Plural("parameter", "parameters")}} of the indexer and the value of the indexer as last parameter.
				/// </remarks>
				IIndexerSetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, TValue, Exception> callback);
			}

			/// <summary>
			///     Sets up a callback for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerGetterSetupCallbackBuilder<{{v}}>
				: IIndexerGetterSetupParallelCallbackBuilder<{{g}}>
			{
				/// <summary>
				///     Runs the callback in parallel to the other callbacks.
				/// </summary>
				IIndexerGetterSetupParallelCallbackBuilder<{{g}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel callback for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerGetterSetupParallelCallbackBuilder<{{v}}>
				: IIndexerGetterSetupCallbackWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the callback to only execute for indexer accesses where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the indexer has been accessed so far.
				/// </remarks>
				IIndexerGetterSetupCallbackWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when callback for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerGetterSetupCallbackWhenBuilder<{{v}}>
				: IIndexerSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the callback for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IIndexerGetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				IIndexerGetterSetupCallbackWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the callback after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IIndexerGetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				IIndexerSetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Sets up a setter callback for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetterSetupCallbackBuilder<{{v}}>
				: IIndexerSetterSetupParallelCallbackBuilder<{{g}}>
			{
				/// <summary>
				///     Runs the callback in parallel to the other callbacks.
				/// </summary>
				IIndexerSetterSetupParallelCallbackBuilder<{{g}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel setter callback for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetterSetupParallelCallbackBuilder<{{v}}>
				: IIndexerSetterSetupCallbackWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the callback to only execute for indexer accesses where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the indexer has been accessed so far.
				/// </remarks>
				IIndexerSetterSetupCallbackWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when setter callback for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetterSetupCallbackWhenBuilder<{{v}}>
				: IIndexerSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the callback for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IIndexerSetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				IIndexerSetterSetupCallbackWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the callback after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IIndexerSetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				IIndexerSetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Sets up a return/throw builder for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetupReturnBuilder<{{v}}>
				: IIndexerSetupReturnWhenBuilder<{{g}}>
			{
				/// <summary>
				///     Limits the return/throw to only execute for indexer accesses where the predicate returns true.
				/// </summary>
				/// <remarks>
				///     Provides a zero-based counter indicating how many times the indexer has been accessed so far.
				/// </remarks>
				IIndexerSetupReturnWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when builder for returns/throws for a <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetupReturnWhenBuilder<{{v}}>
				: IIndexerSetupWithCallback<{{g}}>
			{
				/// <summary>
				///     Repeats the return/throw for the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IIndexerSetupReturnBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				IIndexerSetupReturnWhenBuilder<{{g}}> For(int times);

				/// <summary>
				///     Deactivates the return/throw after the given number of <paramref name="times" />.
				/// </summary>
				/// <remarks>
				///     The number of times is only counted for actual executions (
				///     <see cref="IIndexerSetupReturnBuilder{{{g}}}.When(Func{int, bool})" /> evaluates to
				///     <see langword="true" />).
				/// </remarks>
				IIndexerSetup<{{g}}> Only(int times);
			}

			""";
	}

	private static string AccessorRestricted(Arity a)
	{
		string g = $"TValue, {a.Types}";
		string v = $"TValue, {a.Join(i => $"out T{i}")}";
		string refs = a.TypeParamRefs;
		return $$"""
			/// <summary>
			///     Setup for a mocked <typeparamref name="TValue" /> indexer for {{refs}} that the mock only
			///     reads.
			/// </summary>
			/// <remarks>
			///     Used instead of <see cref="IIndexerSetup{{{g}}}" /> when the mock has no setter to intercept,
			///     either because the indexer is declared without one or because its setter is not accessible from the mock's
			///     assembly. Writes then never reach the mock, so <see cref="IIndexerSetup{{{g}}}.OnSet" /> is
			///     not offered.
			/// </remarks>
			public interface IIndexerGetterOnlySetup<{{v}}>
			{
				/// <inheritdoc cref="IIndexerSetup{{{g}}}.OnGet" />
				IIndexerGetterOnlyGetterSetup<{{g}}> OnGet { get; }

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.SkippingBaseClass(bool)" />
				IIndexerGetterOnlySetup<{{g}}> SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.InitializeWith(TValue)" />
				/// <remarks>
				///     Seeds the value that reads return. Unlike a read-write indexer there is no setter to update the
				///     slot afterwards, so it stays at <paramref name="value" /> unless a <c>Returns</c> entry applies.
				/// </remarks>
				IIndexerGetterOnlySetup<{{g}}> InitializeWith(TValue value);

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.InitializeWith(Func{{{a.Types}}, TValue})" />
				IIndexerGetterOnlySetup<{{g}}> InitializeWith(Func<{{a.Types}}, TValue> valueGenerator);

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Returns(TValue)" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Returns(TValue returnValue);

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Returns(Func{TValue})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Returns(Func<TValue> callback);

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Returns(Func{{{a.Types}}, TValue})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TValue> callback);

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Returns(Func{{{a.Types}}, TValue, TValue})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TValue, TValue> callback);

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Throws{TException}()" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Throws(Exception)" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Throws(Exception exception);

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Throws(Func{Exception})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Throws(Func<Exception> callback);

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Throws(Func{{{a.Types}}, Exception})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, Exception> callback);

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Throws(Func{{{a.Types}}, TValue, Exception})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, TValue, Exception> callback);
			}

			/// <summary>
			///     Setup for a mocked <typeparamref name="TValue" /> indexer for {{refs}} that the mock only
			///     writes.
			/// </summary>
			/// <remarks>
			///     The write-only counterpart of <see cref="IIndexerGetterOnlySetup{{{g}}}" />: the mock has no
			///     getter to intercept, so <see cref="IIndexerSetup{{{g}}}.OnGet" />, <c>InitializeWith</c> and
			///     the <c>Returns</c>/<c>Throws</c> read-sequence are not offered.
			/// </remarks>
			public interface IIndexerSetterOnlySetup<{{v}}>
			{
				/// <inheritdoc cref="IIndexerSetup{{{g}}}.OnSet" />
				IIndexerSetterOnlySetterSetup<{{g}}> OnSet { get; }

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.SkippingBaseClass(bool)" />
				IIndexerSetterOnlySetup<{{g}}> SkippingBaseClass(bool skipBaseClass = true);
			}

			/// <summary>
			///     Setup for attaching side-effects to the getter of a get-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			/// <remarks>
			///     The counterpart of <see cref="IIndexerGetterSetupWithCallback{{{g}}}" /> for
			///     <see cref="IIndexerGetterOnlySetup{{{g}}}" />: the returned builders stay on the getter-only
			///     surface, so chaining can never reach <see cref="IIndexerSetup{{{g}}}.OnSet" />.
			/// </remarks>
			public interface IIndexerGetterOnlyGetterSetup<{{v}}>
			{
				/// <inheritdoc cref="IIndexerGetterSetup{{{g}}}.Do(Action)" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> Do(Action callback);

				/// <inheritdoc cref="IIndexerGetterSetupWithCallback{{{g}}}.Do(Action{{{a.Types}}})" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}> callback);

				/// <inheritdoc cref="IIndexerGetterSetupWithCallback{{{g}}}.Do(Action{{{a.Types}}, TValue})" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}, TValue> callback);

				/// <inheritdoc cref="IIndexerGetterSetupWithCallback{{{g}}}.Do(Action{int, {{a.Types}}, TValue})" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> Do(Action<int, {{a.Types}}, TValue> callback);

				/// <inheritdoc cref="IIndexerGetterSetup{{{g}}}.TransitionTo(string)" />
				IIndexerGetterOnlySetupParallelCallbackBuilder<{{g}}> TransitionTo(string scenario);
			}

			/// <summary>
			///     Sets up a callback for a get-only <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerGetterOnlySetupCallbackBuilder<{{v}}>
				: IIndexerGetterOnlySetupParallelCallbackBuilder<{{g}}>
			{
				/// <inheritdoc cref="IIndexerGetterSetupCallbackBuilder{{{g}}}.InParallel()" />
				IIndexerGetterOnlySetupParallelCallbackBuilder<{{g}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel callback for a get-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			public interface IIndexerGetterOnlySetupParallelCallbackBuilder<{{v}}>
				: IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}>
			{
				/// <inheritdoc cref="IIndexerGetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when callback for a get-only <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerGetterOnlySetupCallbackWhenBuilder<{{v}}>
				: IIndexerGetterOnlySetup<{{g}}>
			{
				/// <inheritdoc cref="IIndexerGetterSetupCallbackWhenBuilder{{{g}}}.For(int)" />
				IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}> For(int times);

				/// <inheritdoc cref="IIndexerGetterSetupCallbackWhenBuilder{{{g}}}.Only(int)" />
				IIndexerGetterOnlySetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Sets up a return/throw builder for a get-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			public interface IIndexerGetterOnlySetupReturnBuilder<{{v}}>
				: IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}>
			{
				/// <inheritdoc cref="IIndexerSetupReturnBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when builder for returns/throws for a get-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			public interface IIndexerGetterOnlySetupReturnWhenBuilder<{{v}}>
				: IIndexerGetterOnlySetup<{{g}}>
			{
				/// <inheritdoc cref="IIndexerSetupReturnWhenBuilder{{{g}}}.For(int)" />
				IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}> For(int times);

				/// <inheritdoc cref="IIndexerSetupReturnWhenBuilder{{{g}}}.Only(int)" />
				IIndexerGetterOnlySetup<{{g}}> Only(int times);
			}

			/// <summary>
			///     Setup for attaching side-effects to the setter of a set-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			/// <remarks>
			///     The counterpart of <see cref="IIndexerSetterSetupWithCallback{{{g}}}" /> for
			///     <see cref="IIndexerSetterOnlySetup{{{g}}}" />: the returned builders stay on the setter-only
			///     surface, so chaining can never reach <see cref="IIndexerSetup{{{g}}}.OnGet" /> or the
			///     <c>Returns</c>/<c>Throws</c> read-sequence.
			/// </remarks>
			public interface IIndexerSetterOnlySetterSetup<{{v}}>
			{
				/// <inheritdoc cref="IIndexerSetterSetup{{{g}}}.Do(Action)" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> Do(Action callback);

				/// <inheritdoc cref="IIndexerSetterSetup{{{g}}}.Do(Action{TValue})" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> Do(Action<TValue> callback);

				/// <inheritdoc cref="IIndexerSetterSetupWithCallback{{{g}}}.Do(Action{{{a.Types}}, TValue})" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> Do(Action<{{a.Types}}, TValue> callback);

				/// <inheritdoc cref="IIndexerSetterSetupWithCallback{{{g}}}.Do(Action{int, {{a.Types}}, TValue})" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> Do(Action<int, {{a.Types}}, TValue> callback);

				/// <inheritdoc cref="IIndexerSetterSetup{{{g}}}.TransitionTo(string)" />
				IIndexerSetterOnlySetupParallelCallbackBuilder<{{g}}> TransitionTo(string scenario);
			}

			/// <summary>
			///     Sets up a setter callback for a set-only <typeparamref name="TValue" /> indexer for {{refs}}.
			/// </summary>
			public interface IIndexerSetterOnlySetupCallbackBuilder<{{v}}>
				: IIndexerSetterOnlySetupParallelCallbackBuilder<{{g}}>
			{
				/// <inheritdoc cref="IIndexerSetterSetupCallbackBuilder{{{g}}}.InParallel()" />
				IIndexerSetterOnlySetupParallelCallbackBuilder<{{g}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel setter callback for a set-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			public interface IIndexerSetterOnlySetupParallelCallbackBuilder<{{v}}>
				: IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}>
			{
				/// <inheritdoc cref="IIndexerSetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when setter callback for a set-only <typeparamref name="TValue" /> indexer for
			///     {{refs}}.
			/// </summary>
			public interface IIndexerSetterOnlySetupCallbackWhenBuilder<{{v}}>
				: IIndexerSetterOnlySetup<{{g}}>
			{
				/// <inheritdoc cref="IIndexerSetterSetupCallbackWhenBuilder{{{g}}}.For(int)" />
				IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}> For(int times);

				/// <inheritdoc cref="IIndexerSetterSetupCallbackWhenBuilder{{{g}}}.Only(int)" />
				IIndexerSetterOnlySetup<{{g}}> Only(int times);
			}

			""";
	}
}

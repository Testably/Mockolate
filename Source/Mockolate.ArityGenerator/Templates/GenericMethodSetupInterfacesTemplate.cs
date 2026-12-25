namespace Mockolate.ArityGenerator.Templates;

internal static class GenericMethodSetupInterfacesTemplate
{
	public static string Render() => Template.File("Mockolate.Setup", ["System",], Declaration);

	private static string Declaration(Arity a)
	{
		string t = a.Types;
		string v = a.Join(i => $"out T{i}");
		string any = $"a generic method with {a.Parameters} for any type argument";
		return $$"""
			/// <summary>
			///     Sets up {{any}}.
			/// </summary>
			/// <remarks>
			///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
			///     supports can be added later.
			///     It serves generic methods with and without a return value alike, because a setup for any type argument
			///     returns no value.
			/// </remarks>
			public interface IGenericMethodSetup<{{v}}> : IVoidMethodSetupWithCallback<{{t}}>
			{
				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.SkippingBaseClass(bool)" />
				new IGenericMethodSetup<{{t}}> SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.Do(Action)" />
				new IGenericMethodSetupCallbackBuilder<{{t}}> Do(Action callback);

				/// <inheritdoc cref="IVoidMethodSetupWithCallback{{{t}}}.Do(Action{{{t}}})" />
				new IGenericMethodSetupCallbackBuilder<{{t}}> Do(Action<{{t}}> callback);

				/// <inheritdoc cref="IVoidMethodSetupWithCallback{{{t}}}.Do(Action{int, {{t}}})" />
				new IGenericMethodSetupCallbackBuilder<{{t}}> Do(Action<int, {{t}}> callback);

				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.TransitionTo(string)" />
				new IGenericMethodSetupParallelCallbackBuilder<{{t}}> TransitionTo(string scenario);

				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.DoesNotThrow()" />
				new IGenericMethodSetup<{{t}}> DoesNotThrow();

				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.Throws{TException}()" />
				new IGenericMethodSetupReturnBuilder<{{t}}> Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.Throws(Exception)" />
				new IGenericMethodSetupReturnBuilder<{{t}}> Throws(Exception exception);

				/// <inheritdoc cref="IVoidMethodSetup{{{t}}}.Throws(Func{Exception})" />
				new IGenericMethodSetupReturnBuilder<{{t}}> Throws(Func<Exception> callback);

				/// <inheritdoc cref="IVoidMethodSetupWithCallback{{{t}}}.Throws(Func{{{t}}, Exception})" />
				new IGenericMethodSetupReturnBuilder<{{t}}> Throws(Func<{{t}}, Exception> callback);
			}

			/// <summary>
			///     Sets up a callback for {{any}}.
			/// </summary>
			public interface IGenericMethodSetupCallbackBuilder<{{v}}>
				: IGenericMethodSetupParallelCallbackBuilder<{{t}}>, IVoidMethodSetupCallbackBuilder<{{t}}>
			{
				/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder{{{t}}}.InParallel()" />
				new IGenericMethodSetupParallelCallbackBuilder<{{t}}> InParallel();
			}

			/// <summary>
			///     Sets up a parallel callback for {{any}}.
			/// </summary>
			public interface IGenericMethodSetupParallelCallbackBuilder<{{v}}>
				: IGenericMethodSetupCallbackWhenBuilder<{{t}}>, IVoidMethodSetupParallelCallbackBuilder<{{t}}>
			{
				/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder{{{t}}}.When(Func{int, bool})" />
				new IGenericMethodSetupCallbackWhenBuilder<{{t}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when callback for {{any}}.
			/// </summary>
			public interface IGenericMethodSetupCallbackWhenBuilder<{{v}}>
				: IGenericMethodSetup<{{t}}>, IVoidMethodSetupCallbackWhenBuilder<{{t}}>
			{
				/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{{{t}}}.For(int)" />
				new IGenericMethodSetupCallbackWhenBuilder<{{t}}> For(int times);

				/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{{{t}}}.Only(int)" />
				new IGenericMethodSetup<{{t}}> Only(int times);
			}

			/// <summary>
			///     Sets up a return callback for {{any}}.
			/// </summary>
			public interface IGenericMethodSetupReturnBuilder<{{v}}>
				: IGenericMethodSetupReturnWhenBuilder<{{t}}>, IVoidMethodSetupReturnBuilder<{{t}}>
			{
				/// <inheritdoc cref="IVoidMethodSetupReturnBuilder{{{t}}}.When(Func{int, bool})" />
				new IGenericMethodSetupReturnWhenBuilder<{{t}}> When(Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when return callback for {{any}}.
			/// </summary>
			public interface IGenericMethodSetupReturnWhenBuilder<{{v}}>
				: IGenericMethodSetup<{{t}}>, IVoidMethodSetupReturnWhenBuilder<{{t}}>
			{
				/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{{{t}}}.For(int)" />
				new IGenericMethodSetupReturnWhenBuilder<{{t}}> For(int times);

				/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{{{t}}}.Only(int)" />
				new IGenericMethodSetup<{{t}}> Only(int times);
			}

			""";
	}
}

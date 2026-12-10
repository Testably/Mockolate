using System.Text;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	private const string GenericMethodSetupTypeParametersPlaceholder = "T1, T2, T3, T4, T5";

	/// <summary>
	///     The <c>IGenericMethodSetup</c> interfaces of a method with <paramref name="numberOfParameters" /> parameters, which
	///     the setups of <c>SetupGeneric</c> return. Mockolate declares them for up to four parameters.
	/// </summary>
	private static void AppendGenericMethodSetupInterfaces(StringBuilder sb, int numberOfParameters)
		=> sb.Append(GenericMethodSetupInterfacesTemplate
				.Replace(GenericMethodSetupTypeParametersPlaceholder, GetGenericTypeParameters(numberOfParameters))
				.Replace("with 5 parameters", FormattableString.Invariant($"with {numberOfParameters} parameters")))
			.AppendLine();

	/// <summary>
	///     The explicit implementations of the <c>IGenericMethodSetup</c> interfaces of a method with
	///     <paramref name="numberOfParameters" /> parameters, which forward to the void method setup and return the setup.
	/// </summary>
	private static void AppendGenericMethodSetupImplementation(StringBuilder sb, int numberOfParameters)
		=> sb.Append(GenericMethodSetupImplementationTemplate
				.Replace(GenericMethodSetupTypeParametersPlaceholder, GetGenericTypeParameters(numberOfParameters)))
			.AppendLine();

	private const string GenericMethodSetupInterfacesTemplate = """
			/// <summary>
			///     Sets up a generic method with 5 parameters for any type argument.
			/// </summary>
			/// <remarks>
			///     The dedicated type of the setups of <c>SetupGeneric</c>, so that members only a setup for any type argument
			///     supports can be added later.
			///     It serves generic methods with and without a return value alike, because a setup for any type argument
			///     returns no value.
			/// </remarks>
			[global::Microsoft.CodeAnalysis.Embedded]
			internal interface IGenericMethodSetup<T1, T2, T3, T4, T5> : IVoidMethodSetupWithCallback<T1, T2, T3, T4, T5>
			{
				/// <inheritdoc />
				new IGenericMethodSetup<T1, T2, T3, T4, T5> SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc />
				new IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5> Do(global::System.Action callback);

				/// <inheritdoc />
				new IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5> Do(global::System.Action<T1, T2, T3, T4, T5> callback);

				/// <inheritdoc />
				new IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5> Do(global::System.Action<int, T1, T2, T3, T4, T5> callback);

				/// <inheritdoc />
				new IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5> TransitionTo(string scenario);

				/// <inheritdoc />
				new IGenericMethodSetup<T1, T2, T3, T4, T5> DoesNotThrow();

				/// <inheritdoc />
				new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> Throws<TException>()
					where TException : global::System.Exception, new();

				/// <inheritdoc />
				new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> Throws(global::System.Exception exception);

				/// <inheritdoc />
				new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> Throws(global::System.Func<global::System.Exception> callback);

				/// <inheritdoc />
				new IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> Throws(global::System.Func<T1, T2, T3, T4, T5, global::System.Exception> callback);
			}

			/// <summary>
			///     Sets up a callback for a generic method with 5 parameters for any type argument.
			/// </summary>
			[global::Microsoft.CodeAnalysis.Embedded]
			internal interface IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5>
				: IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5>, IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4, T5>
			{
				/// <inheritdoc />
				new IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5> InParallel();
			}

			/// <summary>
			///     Sets up a parallel callback for a generic method with 5 parameters for any type
			///     argument.
			/// </summary>
			[global::Microsoft.CodeAnalysis.Embedded]
			internal interface IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5>
				: IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>, IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5>
			{
				/// <inheritdoc />
				new IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5> When(global::System.Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when callback for a generic method with 5 parameters for any type
			///     argument.
			/// </summary>
			[global::Microsoft.CodeAnalysis.Embedded]
			internal interface IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>
				: IGenericMethodSetup<T1, T2, T3, T4, T5>, IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>
			{
				/// <inheritdoc />
				new IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5> For(int times);

				/// <inheritdoc />
				new IGenericMethodSetup<T1, T2, T3, T4, T5> Only(int times);
			}

			/// <summary>
			///     Sets up a return callback for a generic method with 5 parameters for any type
			///     argument.
			/// </summary>
			[global::Microsoft.CodeAnalysis.Embedded]
			internal interface IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5>
				: IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>, IVoidMethodSetupReturnBuilder<T1, T2, T3, T4, T5>
			{
				/// <inheritdoc />
				new IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5> When(global::System.Func<int, bool> predicate);
			}

			/// <summary>
			///     Sets up a when return callback for a generic method with 5 parameters for any type
			///     argument.
			/// </summary>
			[global::Microsoft.CodeAnalysis.Embedded]
			internal interface IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>
				: IGenericMethodSetup<T1, T2, T3, T4, T5>, IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>
			{
				/// <inheritdoc />
				new IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5> For(int times);

				/// <inheritdoc />
				new IGenericMethodSetup<T1, T2, T3, T4, T5> Only(int times);
			}
		""";

	private const string GenericMethodSetupImplementationTemplate = """
					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.SkippingBaseClass(bool skipBaseClass)
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).SkippingBaseClass(skipBaseClass);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Do(global::System.Action callback)
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).Do(callback);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Do(global::System.Action<T1, T2, T3, T4, T5> callback)
					{
						((global::Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4, T5>)this).Do(callback);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Do(global::System.Action<int, T1, T2, T3, T4, T5> callback)
					{
						((global::Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4, T5>)this).Do(callback);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.TransitionTo(string scenario)
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).TransitionTo(scenario);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.DoesNotThrow()
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).DoesNotThrow();
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Throws<TException>()
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).Throws<TException>();
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Throws(global::System.Exception exception)
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).Throws(exception);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Throws(global::System.Func<global::System.Exception> callback)
					{
						((global::Mockolate.Setup.IVoidMethodSetup<T1, T2, T3, T4, T5>)this).Throws(callback);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5>.Throws(global::System.Func<T1, T2, T3, T4, T5, global::System.Exception> callback)
					{
						((global::Mockolate.Setup.IVoidMethodSetupWithCallback<T1, T2, T3, T4, T5>)this).Throws(callback);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupCallbackBuilder<T1, T2, T3, T4, T5>.InParallel()
					{
						((global::Mockolate.Setup.IVoidMethodSetupCallbackBuilder<T1, T2, T3, T4, T5>)this).InParallel();
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5>.When(global::System.Func<int, bool> predicate)
					{
						((global::Mockolate.Setup.IVoidMethodSetupParallelCallbackBuilder<T1, T2, T3, T4, T5>)this).When(predicate);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>.For(int times)
					{
						((global::Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>)this).For(times);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>.Only(int times)
					{
						((global::Mockolate.Setup.IVoidMethodSetupCallbackWhenBuilder<T1, T2, T3, T4, T5>)this).Only(times);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupReturnBuilder<T1, T2, T3, T4, T5>.When(global::System.Func<int, bool> predicate)
					{
						((global::Mockolate.Setup.IVoidMethodSetupReturnBuilder<T1, T2, T3, T4, T5>)this).When(predicate);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>.For(int times)
					{
						((global::Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>)this).For(times);
						return this;
					}

					/// <inheritdoc />
					global::Mockolate.Setup.IGenericMethodSetup<T1, T2, T3, T4, T5> global::Mockolate.Setup.IGenericMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>.Only(int times)
					{
						((global::Mockolate.Setup.IVoidMethodSetupReturnWhenBuilder<T1, T2, T3, T4, T5>)this).Only(times);
						return this;
					}
			""";
}

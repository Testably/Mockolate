namespace Mockolate.ArityGenerator.Templates;

internal static class SetupExtensionsTemplate
{
	public static string Render()
		=> Template.File("Mockolate", ["Mockolate.Setup",], Declaration);

	private static string Declaration(Arity a)
	{
		string ps = a.Parameters;
		string indexer = $"TValue, {a.Types}";
		string method = $"TReturn, {a.Types}";
		string t = a.Types;
		const string anyType = " Keeps the setup for any type argument.";
		return $$"""
			public static partial class SetupExtensions
			{
			{{ReturnWhen($"indexer setups with {ps}", indexer, $"IIndexerSetupReturnWhenBuilder<{indexer}>", $"IIndexerSetup<{indexer}>")}}

			{{CallbackWhen($"indexer getter callback setups with {ps}", indexer, $"IIndexerGetterSetupCallbackWhenBuilder<{indexer}>", $"IIndexerSetup<{indexer}>")}}

			{{CallbackWhen($"indexer setter callback setups with {ps}", indexer, $"IIndexerSetterSetupCallbackWhenBuilder<{indexer}>", $"IIndexerSetup<{indexer}>")}}

			{{ReturnWhen($"setups of get-only indexers with {ps}", indexer, $"IIndexerGetterOnlySetupReturnWhenBuilder<{indexer}>", $"IIndexerGetterOnlySetup<{indexer}>")}}

			{{CallbackWhen($"getter callback setups of get-only indexers with {ps}", indexer, $"IIndexerGetterOnlySetupCallbackWhenBuilder<{indexer}>", $"IIndexerGetterOnlySetup<{indexer}>")}}

			{{CallbackWhen($"setter callback setups of set-only indexers with {ps}", indexer, $"IIndexerSetterOnlySetupCallbackWhenBuilder<{indexer}>", $"IIndexerSetterOnlySetup<{indexer}>")}}

			{{ReturnWhen($"method setup returning <typeparamref name=\"TReturn\" /> with {ps}", method, $"IReturnMethodSetupReturnWhenBuilder<{method}>", $"IReturnMethodSetup<{method}>")}}

			{{CallbackWhen($"method callback setup returning <typeparamref name=\"TReturn\" /> with {ps}", method, $"IReturnMethodSetupCallbackWhenBuilder<{method}>", $"IReturnMethodSetup<{method}>")}}

			{{ReturnWhen($"method setup returning void with {ps}", t, $"IVoidMethodSetupReturnWhenBuilder<{t}>", $"IVoidMethodSetup<{t}>")}}

			{{CallbackWhen($"method callback setup returning void with {ps}", t, $"IVoidMethodSetupCallbackWhenBuilder<{t}>", $"IVoidMethodSetup<{t}>")}}

				/// <summary>
				///     Extensions for the setup of a generic method with {{ps}} for any type argument.
				/// </summary>
				extension<{{t}}>(IGenericMethodSetupReturnWhenBuilder<{{t}}> setup)
				{
					/// <summary>
					///     Deactivates the preceding <c>Throws(...)</c> entry after a single invocation,
					///     so subsequent invocations fall through to the next sequence entry (or to the mock's default behaviour).
					/// </summary>
					/// <remarks>
					///     Equivalent to <c>.Only(1)</c>.{{anyType}}
					/// </remarks>
					public IGenericMethodSetup<{{t}}> OnlyOnce()
						=> setup.Only(1);
				}

			{{CallbackWhen($"the callback setup of a generic method with {ps} for any type argument", t, $"IGenericMethodSetupCallbackWhenBuilder<{t}>", $"IGenericMethodSetup<{t}>", anyType)}}
			}

			""";
	}

	private static string ReturnWhen(string subject, string generics, string builder, string setup) => $$"""
			/// <summary>
			///     Extensions for {{subject}}.
			/// </summary>
			extension<{{generics}}>({{builder}} setup)
			{
				/// <summary>
				///     Terminates the return/throw sequence by repeating the preceding entry forever instead of cycling
				///     back to the first entry once the end is reached.
				/// </summary>
				/// <remarks>
				///     Equivalent to <c>.For(int.MaxValue)</c>. Applies only to the preceding <c>Returns(...)</c>/<c>Throws(...)</c>
				///     entry; earlier entries in the sequence still run once each in order.
				/// </remarks>
				public void Forever()
					=> setup.For(int.MaxValue);

				/// <summary>
				///     Deactivates the preceding <c>Returns(...)</c>/<c>Throws(...)</c> entry after a single invocation,
				///     so subsequent invocations fall through to the next sequence entry (or to the mock's default behaviour).
				/// </summary>
				/// <remarks>
				///     Equivalent to <c>.Only(1)</c>.
				/// </remarks>
				public {{setup}} OnlyOnce()
					=> setup.Only(1);
			}
		""";

	private static string CallbackWhen(string subject, string generics, string builder, string setup, string remark = "") => $$"""
			/// <summary>
			///     Extensions for {{subject}}.
			/// </summary>
			extension<{{generics}}>({{builder}} setup)
			{
				/// <summary>
				///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
				///     fall through to the next callback in the sequence (or are skipped).
				/// </summary>
				/// <remarks>
				///     Equivalent to <c>.Only(1)</c>.{{remark}}
				/// </remarks>
				public {{setup}} OnlyOnce()
					=> setup.Only(1);
			}
		""";
}

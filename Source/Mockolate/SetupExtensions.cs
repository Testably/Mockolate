using Mockolate.Setup;

namespace Mockolate;

#pragma warning disable MA0038 // Make method static (deprecated, use CA1822 instead)
/// <summary>
///     Extensions for indexer, property and method setups.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public static partial class SetupExtensions
{
	/// <summary>
	///     Extensions for property setups.
	/// </summary>
	extension<T>(IPropertySetupReturnWhenBuilder<T> setup)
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
		public IPropertySetup<T> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for property getter callback setups.
	/// </summary>
	extension<T>(IPropertyGetterSetupCallbackWhenBuilder<T> setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IPropertySetup<T> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for property setter callback setups.
	/// </summary>
	extension<T>(IPropertySetterSetupCallbackWhenBuilder<T> setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IPropertySetup<T> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for setups of get-only properties.
	/// </summary>
	extension<T>(IPropertyGetterOnlySetupReturnWhenBuilder<T> setup)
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
		public IPropertyGetterOnlySetup<T> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for getter callback setups of get-only properties.
	/// </summary>
	extension<T>(IPropertyGetterOnlySetupCallbackWhenBuilder<T> setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IPropertyGetterOnlySetup<T> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for setter callback setups of set-only properties.
	/// </summary>
	extension<T>(IPropertySetterOnlySetupCallbackWhenBuilder<T> setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IPropertySetterOnlySetup<T> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for event subscription callback setups.
	/// </summary>
	extension(IEventSubscriptionSetupCallbackWhenBuilder setup)
	{
		/// <summary>
		///     Terminates the callback sequence by repeating the preceding <c>Do(...)</c> entry forever instead of
		///     cycling back to the first entry once the end is reached.
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.For(int.MaxValue)</c>. Applies only to the preceding <c>Do(...)</c> entry.
		/// </remarks>
		public void Forever()
			=> setup.For(int.MaxValue);

		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IEventSetup OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for event unsubscription callback setups.
	/// </summary>
	extension(IEventUnsubscriptionSetupCallbackWhenBuilder setup)
	{
		/// <summary>
		///     Terminates the callback sequence by repeating the preceding <c>Do(...)</c> entry forever instead of
		///     cycling back to the first entry once the end is reached.
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.For(int.MaxValue)</c>. Applies only to the preceding <c>Do(...)</c> entry.
		/// </remarks>
		public void Forever()
			=> setup.For(int.MaxValue);

		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IEventSetup OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for method setup returning <typeparamref name="TReturn" /> without parameters.
	/// </summary>
	extension<TReturn>(IReturnMethodSetupReturnWhenBuilder<TReturn> setup)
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
		public IReturnMethodSetup<TReturn> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for method callback setup returning <typeparamref name="TReturn" /> without parameters.
	/// </summary>
	extension<TReturn>(IReturnMethodSetupCallbackWhenBuilder<TReturn> setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IReturnMethodSetup<TReturn> OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for method setup returning void without parameters.
	/// </summary>
	extension(IVoidMethodSetupReturnWhenBuilder setup)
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
		public IVoidMethodSetup OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for method callback setup returning void without parameters.
	/// </summary>
	extension(IVoidMethodSetupCallbackWhenBuilder setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>.
		/// </remarks>
		public IVoidMethodSetup OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for the setup of a generic method without parameters for any type argument.
	/// </summary>
	extension(IGenericMethodSetupReturnWhenBuilder setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Throws(...)</c> entry after a single invocation,
		///     so subsequent invocations fall through to the next sequence entry (or to the mock's default behaviour).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>. Keeps the setup for any type argument.
		/// </remarks>
		public IGenericMethodSetup OnlyOnce()
			=> setup.Only(1);
	}

	/// <summary>
	///     Extensions for the callback setup of a generic method without parameters for any type argument.
	/// </summary>
	extension(IGenericMethodSetupCallbackWhenBuilder setup)
	{
		/// <summary>
		///     Deactivates the preceding <c>Do(...)</c> callback after a single invocation, so subsequent invocations
		///     fall through to the next callback in the sequence (or are skipped).
		/// </summary>
		/// <remarks>
		///     Equivalent to <c>.Only(1)</c>. Keeps the setup for any type argument.
		/// </remarks>
		public IGenericMethodSetup OnlyOnce()
			=> setup.Only(1);
	}
}
#pragma warning restore MA0038 // Make method static (deprecated, use CA1822 instead)

using System;
using System.Threading.Tasks;
using Mockolate.Setup;

namespace Mockolate;

#pragma warning disable MA0038 // Make method static (deprecated, use CA1822 instead)
/// <summary>
///     Extensions for setting up return values and throwing exceptions for <see langword="async" /> methods.
/// </summary>
#if !DEBUG
[System.Diagnostics.DebuggerNonUserCode]
#endif
public static partial class ReturnsThrowsAsyncExtensions
{
	/// <summary>
	///     Extensions for method setups returning a <see cref="Task{TResult}" /> without parameters.
	/// </summary>
	/// <typeparam name="TReturn">The task result type produced by the asynchronous method.</typeparam>
	/// <param name="setup">The method setup to extend.</param>
	extension<TReturn>(IReturnMethodSetup<Task<TReturn>> setup)
	{
		/// <summary>
		///     Appends <paramref name="returnValue" /> to the sequence - the next matching invocation returns a completed
		///     <see cref="Task{TReturn}" /> carrying this value.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="returnValue">The value returned on the next matching invocation.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<Task<TReturn>> ReturnsAsync(TReturn returnValue)
			=> setup.Returns(Task.FromResult(returnValue));

		/// <summary>
		///     Appends a lazy async return to the sequence; <paramref name="callback" /> is invoked on each matching
		///     invocation and its result is wrapped in a completed <see cref="Task{TReturn}" />.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="callback">The factory invoked on every matching invocation to produce the return value.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<Task<TReturn>> ReturnsAsync(Func<TReturn> callback)
			=> setup.Returns(() => Task.FromResult(callback()));

		/// <summary>
		///     Appends an entry that faults the returned <see cref="Task{TReturn}" /> with <paramref name="exception" />
		///     so awaiting it throws.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="exception">The exception to throw on the next matching invocation.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<Task<TReturn>> ThrowsAsync(Exception exception)
			=> setup.Returns(Task.FromException<TReturn>(exception));

		/// <summary>
		///     Appends an entry that invokes <paramref name="callback" /> to build the exception the returned
		///     <see cref="Task{TReturn}" /> is faulted with.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<Task<TReturn>> ThrowsAsync(Func<Exception> callback)
			=> setup.Returns(() => Task.FromException<TReturn>(callback()));
	}

#if NET8_0_OR_GREATER
#pragma warning disable CA2012 // Use ValueTasks correctly
	/// <summary>
	///     Extensions for method setups returning a <see cref="ValueTask{TResult}" /> without parameters.
	/// </summary>
	/// <typeparam name="TReturn">The value-task result type produced by the asynchronous method.</typeparam>
	/// <param name="setup">The method setup to extend.</param>
	extension<TReturn>(IReturnMethodSetup<ValueTask<TReturn>> setup)
	{
		/// <summary>
		///     Appends <paramref name="returnValue" /> to the sequence - the next matching invocation returns a completed
		///     <see cref="ValueTask{TReturn}" /> carrying this value.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="returnValue">The value returned on the next matching invocation.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<ValueTask<TReturn>> ReturnsAsync(TReturn returnValue)
			=> setup.Returns(ValueTask.FromResult(returnValue));

		/// <summary>
		///     Appends a lazy async return to the sequence; <paramref name="callback" /> is invoked on each matching
		///     invocation and its result is wrapped in a completed <see cref="ValueTask{TReturn}" />.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="callback">The factory invoked on every matching invocation to produce the return value.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<ValueTask<TReturn>> ReturnsAsync(Func<TReturn> callback)
			=> setup.Returns(() => ValueTask.FromResult(callback()));

		/// <summary>
		///     Appends an entry that faults the returned <see cref="ValueTask{TReturn}" /> with <paramref name="exception" />
		///     so awaiting it throws.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="exception">The exception to throw on the next matching invocation.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<ValueTask<TReturn>> ThrowsAsync(Exception exception)
			=> setup.Returns(ValueTask.FromException<TReturn>(exception));

		/// <summary>
		///     Appends an entry that invokes <paramref name="callback" /> to build the exception the returned
		///     <see cref="ValueTask{TReturn}" /> is faulted with.
		/// </summary>
		/// <remarks>
		///     Call <c>ReturnsAsync</c>/<c>ThrowsAsync</c> multiple times to build a sequence; once exhausted it cycles
		///     back to the first entry unless the last one is followed by <c>.Forever()</c>.
		/// </remarks>
		/// <param name="callback">The factory that produces the exception thrown on every matching invocation.</param>
		/// <returns>A builder for chaining additional returns/throws or gating operators.</returns>
		public IReturnMethodSetupReturnBuilder<ValueTask<TReturn>> ThrowsAsync(Func<Exception> callback)
			=> setup.Returns(() => ValueTask.FromException<TReturn>(callback()));
	}
#pragma warning restore CA2012 // Use ValueTasks correctly
#endif
}
#pragma warning restore MA0038 // Make method static (deprecated, use CA1822 instead)

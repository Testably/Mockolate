using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     Two values of an incremental pipeline.
/// </summary>
internal sealed record Combined<T1, T2>(T1 First, T2 Second);

/// <summary>
///     Three values of an incremental pipeline.
/// </summary>
internal sealed record Combined<T1, T2, T3>(T1 First, T2 Second, T3 Third);

/// <summary>
///     Four values of an incremental pipeline.
/// </summary>
internal sealed record Combined<T1, T2, T3, T4>(T1 First, T2 Second, T3 Third, T4 Fourth);

/// <summary>
///     Five values of an incremental pipeline.
/// </summary>
internal sealed record Combined<T1, T2, T3, T4, T5>(T1 First, T2 Second, T3 Third, T4 Fourth, T5 Fifth);

/// <summary>
///     Combines several incremental providers without nesting value tuples.
/// </summary>
/// <remarks>
///     Chained <c>Combine</c> calls carry <c>((a, b), c)</c> tuples, and the runtime JITs a separate copy of Roslyn's
///     generic node code for each such value-type shape. Flattening into a <see cref="Combined{T1,T2}" /> after every
///     <c>Combine</c> keeps all stages on the shared reference-type code.
/// </remarks>
internal static class CombinedExtensions
{
	extension<T1>(IncrementalValueProvider<T1> first)
	{
		public IncrementalValueProvider<Combined<T1, T2, T3>> CombineWith<T2, T3>(
			IncrementalValueProvider<T2> second, IncrementalValueProvider<T3> third)
			=> first.Combine(second)
				.Select(static (source, _) => new Combined<T1, T2>(source.Left, source.Right))
				.Combine(third)
				.Select(static (source, _) => new Combined<T1, T2, T3>(source.Left.First, source.Left.Second, source.Right));

		public IncrementalValueProvider<Combined<T1, T2, T3, T4>> CombineWith<T2, T3, T4>(
			IncrementalValueProvider<T2> second, IncrementalValueProvider<T3> third, IncrementalValueProvider<T4> fourth)
			=> first.CombineWith(second, third)
				.Combine(fourth)
				.Select(static (source, _) => new Combined<T1, T2, T3, T4>(
					source.Left.First, source.Left.Second, source.Left.Third, source.Right));

		public IncrementalValueProvider<Combined<T1, T2, T3, T4, T5>> CombineWith<T2, T3, T4, T5>(
			IncrementalValueProvider<T2> second, IncrementalValueProvider<T3> third, IncrementalValueProvider<T4> fourth,
			IncrementalValueProvider<T5> fifth)
			=> first.CombineWith(second, third, fourth)
				.Combine(fifth)
				.Select(static (source, _) => new Combined<T1, T2, T3, T4, T5>(
					source.Left.First, source.Left.Second, source.Left.Third, source.Left.Fourth, source.Right));
	}

	extension<T1>(IncrementalValuesProvider<T1> first)
	{
		public IncrementalValuesProvider<Combined<T1, T2, T3, T4, T5>> CombineWith<T2, T3, T4, T5>(
			IncrementalValueProvider<T2> second, IncrementalValueProvider<T3> third, IncrementalValueProvider<T4> fourth,
			IncrementalValueProvider<T5> fifth)
			=> first.Combine(second.CombineWith(third, fourth, fifth))
				.Select(static (source, _) => new Combined<T1, T2, T3, T4, T5>(
					source.Left, source.Right.First, source.Right.Second, source.Right.Third, source.Right.Fourth));
	}
}

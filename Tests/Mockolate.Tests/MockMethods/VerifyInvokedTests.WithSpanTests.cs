#if NET8_0_OR_GREATER

namespace Mockolate.Tests.MockMethods;

public sealed partial class VerifyInvokedTests
{
	public sealed class WithSpanTests
	{
		[Test]
		public async Task Memory_WithPredicate_ShouldOnlyCountMatchingCalls()
		{
			SpanMock sut = SpanMock.CreateMock();

			sut.Method(new Memory<int>([1, 2, 3,]));

			await That(sut.Mock.Verify.Method(It.Satisfies<Memory<int>>(v => v.Length == 2))).Never();
			await That(sut.Mock.Verify.Method(It.Satisfies<Memory<int>>(v => v.Length == 3))).Once();
			await That(sut.Mock.Verify.Method(It.Satisfies<Memory<int>>(v => v.Length == 4))).Never();
		}

		[Test]
		public async Task Memory_WithoutPredicate_ShouldCountEveryMemoryCall()
		{
			SpanMock sut = SpanMock.CreateMock();

			sut.Method(new Memory<int>());
			sut.Method(new Span<int>([1, 2, 3,]));
			sut.Method(new Memory<int>([1, 2,]));

			await That(sut.Mock.Verify.Method(It.IsAny<Memory<int>>())).Twice();
		}

		[Test]
		public async Task ReadOnlySpan_WithPredicate_ShouldOnlyCountMatchingCalls()
		{
			SpanMock sut = SpanMock.CreateMock();

			sut.Method(new ReadOnlySpan<int>([1, 2, 3,]));

			await That(sut.Mock.Verify.Method(It.IsReadOnlySpan<int>(v => v.Length == 2))).Never();
			await That(sut.Mock.Verify.Method(It.IsReadOnlySpan<int>(v => v.Length == 3))).Once();
			await That(sut.Mock.Verify.Method(It.IsReadOnlySpan<int>(v => v.Length == 4))).Never();
		}

		[Test]
		public async Task ReadOnlySpan_WithoutPredicate_ShouldCountEveryReadOnlySpanCall()
		{
			SpanMock sut = SpanMock.CreateMock();

			sut.Method(new ReadOnlySpan<int>());
			sut.Method(new Span<int>([1, 2, 3,]));
			sut.Method(new ReadOnlySpan<int>([1, 2,]));

			await That(sut.Mock.Verify.Method(It.IsAnyReadOnlySpan<int>())).Twice();
		}

		[Test]
		public async Task Span_WithPredicate_ShouldOnlyCountMatchingCalls()
		{
			SpanMock sut = SpanMock.CreateMock();

			sut.Method(new Span<int>([1, 2, 3,]));

			await That(sut.Mock.Verify.Method(It.IsSpan<int>(v => v.Length == 2))).Never();
			await That(sut.Mock.Verify.Method(It.IsSpan<int>(v => v.Length == 3))).Once();
			await That(sut.Mock.Verify.Method(It.IsSpan<int>(v => v.Length == 4))).Never();
		}

		[Test]
		public async Task Span_WithoutPredicate_ShouldCountEverySpanCall()
		{
			SpanMock sut = SpanMock.CreateMock();

			sut.Method(new Span<int>());
			sut.Method(new ReadOnlySpan<int>([1, 2, 3,]));
			sut.Method(new Span<int>([1, 2,]));

			await That(sut.Mock.Verify.Method(It.IsAnySpan<int>())).Twice();
		}

		internal class SpanMock
		{
			public virtual int Method(Memory<int> value)
				=> value.Length;

			public virtual int Method(ReadOnlySpan<int> value)
				=> value.Length;

			public virtual int Method(Span<int> value)
				=> value.Length;
		}
	}
}
#endif

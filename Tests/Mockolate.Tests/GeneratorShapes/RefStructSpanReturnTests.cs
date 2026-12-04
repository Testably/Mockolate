#if NET10_0_OR_GREATER
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class RefStructSpanReturnTests
{
	[Test]
	public async Task Method_ShouldReturnTheSetUpSpan()
	{
		IRefStructSpanReturns sut = IRefStructSpanReturns.CreateMock();
		sut.Mock.Setup.Get(It.IsRefStruct<Packet>(packet => packet.Id == 1)).Returns(new Span<int>([1, 2,]));

		int[] matching = sut.Get(new Packet(1)).ToArray();
		int[] other = sut.Get(new Packet(2)).ToArray();

		await That(matching).IsEqualTo([1, 2,]);
		await That(other).IsEmpty();
	}

	[Test]
	public async Task Method_WithScopedParameter_ShouldReturnTheSetUpReadOnlySpan()
	{
		IRefStructSpanReturns sut = IRefStructSpanReturns.CreateMock();
		sut.Mock.Setup.Peek(It.IsAnyRefStruct<Packet>(), It.Is(2)).Returns(new ReadOnlySpan<char>(['a', 'b',]));

		string result = sut.Peek(new Packet(1), 2).ToString();

		await That(result).IsEqualTo("ab");
	}

	[Test]
	public async Task Method_WhenNotSetUp_ShouldReturnAnEmptySpan()
	{
		IRefStructSpanReturns sut = IRefStructSpanReturns.CreateMock();

		int length = sut.Get(new Packet(1)).Length;

		await That(length).IsEqualTo(0);
	}

	[Test]
	public async Task Indexer_ShouldReturnTheSetUpSpan()
	{
		IRefStructSpanReturns sut = IRefStructSpanReturns.CreateMock();
		sut.Mock.Setup[It.IsAnyRefStruct<Packet>()].Returns(new Span<int>([3,]));

		int[] result = sut[new Packet(1)].ToArray();

		await That(result).IsEqualTo([3,]);
	}

	[Test]
	public async Task OverriddenMethod_ShouldReturnTheSetUpSpan()
	{
		RefStructSpanReturnsBase sut = RefStructSpanReturnsBase.CreateMock();
		sut.Mock.Setup.Get(It.IsAnyRefStruct<Packet>()).Returns(new Span<int>([4,]));

		int[] result = sut.Get(new Packet(1)).ToArray();

		await That(result).IsEqualTo([4,]);
	}
}
#endif

using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class ScopedParameterTests
{
	[Test]
	public async Task Method_WithScopedRefParameter_ShouldSetUpAndVerify()
	{
		IScopedParameters sut = IScopedParameters.CreateMock();
		sut.Mock.Setup.Select(It.IsRef<int>(value => value * 2), It.IsAnyRef<int>()).Returns(5);
		int value = 3;
		int fallback = 0;

		int result = sut.Select(ref value, ref fallback);

		await That(result).IsEqualTo(5);
		await That(value).IsEqualTo(6);
		await That(sut.Mock.Verify.Select(It.IsRef<int>(), It.IsRef<int>())).Once();
	}

	[Test]
	public async Task Method_WithScopedInParameter_ShouldSetUpAndVerify()
	{
		IScopedParameters sut = IScopedParameters.CreateMock();
		sut.Mock.Setup.Peek(It.Is(2)).Returns(7);
		int value = 2;

		int result = sut.Peek(in value);

		await That(result).IsEqualTo(7);
		await That(sut.Mock.Verify.Peek(It.Is(2))).Once();
	}

	[Test]
	public async Task Constructor_WithScopedRefParameter_ShouldPassTheValueToTheBaseConstructor()
	{
		ScopedParametersBase sut = ScopedParametersBase.CreateMock([4,]);

		await That(sut.Seed).IsEqualTo(4);
	}

	[Test]
	public async Task OverriddenMethod_WithScopedRefParameter_ShouldSetUpAndVerify()
	{
		ScopedParametersBase sut = ScopedParametersBase.CreateMock([1,]);
		sut.Mock.Setup.Select(It.IsAnyRef<int>(), It.IsAnyRef<int>()).Returns(9);
		int value = 1;
		int fallback = 2;

		int result = sut.Select(ref value, ref fallback);

		await That(result).IsEqualTo(9);
		await That(sut.Mock.Verify.Select(It.IsRef<int>(), It.IsRef<int>())).Once();
	}

#if NET8_0_OR_GREATER
	[Test]
	public async Task Method_WithScopedSpanParameter_ShouldSetUpAndVerify()
	{
		IScopedParameters sut = IScopedParameters.CreateMock();
		sut.Mock.Setup.Fill(It.IsReadOnlySpan<int>(source => source.Length == 2), It.IsAnySpan<int>())
			.Returns(new System.Span<int>([1, 2,]));

		int[] result = sut.Fill([3, 4,], new int[2]).ToArray();

		await That(result).IsEqualTo([1, 2,]);
		await That(sut.Mock.Verify.Fill(It.IsAnyReadOnlySpan<int>(), It.IsAnySpan<int>())).Once();
	}

	[Test]
	public async Task Indexer_WithScopedSpanParameter_ShouldSetUpAndVerify()
	{
		IScopedParameters sut = IScopedParameters.CreateMock();
		sut.Mock.Setup[It.IsReadOnlySpan<char>(key => key is ['a',])].Returns(new System.Span<int>([8,]));

		int[] result = sut["a"].ToArray();

		await That(result).IsEqualTo([8,]);
		await That(sut.Mock.Verify[It.IsAnyReadOnlySpan<char>()].Got()).Once();
	}

	[Test]
	public async Task OverriddenMethod_WithScopedSpanParameter_ShouldSetUpAndVerify()
	{
		ScopedParametersBase sut = ScopedParametersBase.CreateMock([1,]);
		sut.Mock.Setup.Fill(It.IsAnyReadOnlySpan<int>(), It.IsAnySpan<int>()).Returns(new System.Span<int>([6,]));

		int[] result = sut.Fill([1,], new int[1]).ToArray();

		await That(result).IsEqualTo([6,]);
		await That(sut.Mock.Verify.Fill(It.IsAnyReadOnlySpan<int>(), It.IsAnySpan<int>())).Once();
	}

	[Test]
	public async Task Delegate_WithScopedSpanParameter_ShouldSetUpAndVerify()
	{
		ScopedFiller sut = ScopedFiller.CreateMock();
		sut.Mock.Setup(It.IsAnyReadOnlySpan<int>(), It.IsAnySpan<int>()).Returns(new System.Span<int>([5,]));

		int[] result = sut([1,], new int[1]).ToArray();

		await That(result).IsEqualTo([5,]);
		await That(sut.Mock.Verify(It.IsAnyReadOnlySpan<int>(), It.IsAnySpan<int>())).Once();
	}
#endif

#if NET10_0_OR_GREATER
	[Test]
	public async Task Method_WithScopedRefStructParameter_ShouldSetUp()
	{
		IScopedParameters sut = IScopedParameters.CreateMock();
		sut.Mock.Setup.Read(It.IsRefStruct<Packet>(packet => packet.Id == 3)).Returns(4);

		int result = sut.Read(new Packet(3));

		await That(result).IsEqualTo(4);
	}
#endif
}

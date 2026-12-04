#if NET8_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class UnscopedRefParameterTests
{
	[Test]
	public async Task Method_ShouldSetUpAndVerify()
	{
		IUnscopedRefParameters sut = IUnscopedRefParameters.CreateMock();
		sut.Mock.Setup.Get(It.IsRef<int>(value => value + 1)).Returns(new Span<int>([7,]));
		int value = 1;

		int[] result = sut.Get(ref value).ToArray();

		await That(result).IsEqualTo([7,]);
		await That(value).IsEqualTo(2);
		await That(sut.Mock.Verify.Get(It.IsRef<int>())).Once();
	}

	[Test]
	public async Task Method_WhenWrapping_ShouldReturnTheSpanOfTheWrappedInstance()
	{
		IUnscopedRefParameters sut = IUnscopedRefParameters.CreateMock().Wrapping(new UnscopedRefParameters());
		int value = 3;

		Span<int> result = sut.Get(ref value);
		result[0] = 4;

		await That(value).IsEqualTo(4).Because("the span of the wrapped instance refers to the argument");
	}

	[Test]
	public async Task RefReturningMethod_ShouldSetUpAndVerify()
	{
		IUnscopedRefParameters sut = IUnscopedRefParameters.CreateMock();
		sut.Mock.Setup.Select(It.IsAnyRef<int>()).Returns(5);
		int value = 1;

		int result = sut.Select(ref value);

		await That(result).IsEqualTo(5);
		await That(sut.Mock.Verify.Select(It.IsRef<int>())).Once();
	}

	[Test]
	public async Task OverriddenMethod_WithoutSetup_ShouldCallTheBaseClass()
	{
		UnscopedRefParametersBase sut = UnscopedRefParametersBase.CreateMock();
		int value = 6;

		Span<int> result = sut.Get(ref value);
		result[0] = 8;

		await That(value).IsEqualTo(8).Because("the span of the base class refers to the argument");
	}

	[Test]
	public async Task Delegate_ShouldSetUpAndVerify()
	{
		UnscopedRefDelegate sut = UnscopedRefDelegate.CreateMock();
		sut.Mock.Setup(It.IsAnyRef<int>()).Returns(new Span<int>([9,]));
		int value = 1;

		int[] result = sut(ref value).ToArray();

		await That(result).IsEqualTo([9,]);
		await That(sut.Mock.Verify(It.IsRef<int>())).Once();
	}

	private sealed class UnscopedRefParameters : IUnscopedRefParameters
	{
		public Span<int> Get([UnscopedRef] ref int value) => new(ref value);

		public ref int Select([UnscopedRef] ref int value) => ref value;
	}
}
#endif

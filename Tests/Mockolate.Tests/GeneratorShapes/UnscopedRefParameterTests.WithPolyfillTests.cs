using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class UnscopedRefParameterTests
{
	public sealed class WithPolyfillTests
	{
		[Test]
		public async Task RefReturningMethod_ShouldSetUpAndVerify()
		{
			IUnscopedRefPolyfillParameters sut = IUnscopedRefPolyfillParameters.CreateMock();
			sut.Mock.Setup.Select(It.IsAnyRef<int>()).Returns(5);
			int value = 1;

			int result = sut.Select(ref value);

			await That(result).IsEqualTo(5);
			await That(sut.Mock.Verify.Select(It.IsRef<int>())).Once();
		}

		[Test]
		public async Task RefReturningMethod_WhenWrapping_ShouldReturnTheValueOfTheWrappedInstance()
		{
			IUnscopedRefPolyfillParameters sut = IUnscopedRefPolyfillParameters.CreateMock()
				.Wrapping(new UnscopedRefPolyfillParameters());
			int value = 3;

			int result = sut.Select(ref value);

			await That(result).IsEqualTo(3);
		}
	}
}

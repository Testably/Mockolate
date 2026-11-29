#if NET9_0_OR_GREATER
using Mockolate.Parameters;

namespace Mockolate.Tests.Parameters;

public sealed partial class IParameterTests
{
	[Test]
	public async Task WithRefStructTypeArgument_ShouldMatchTheTypedValue()
	{
		IParameter<ChocolateChip> parameter = new AnyRefStructMatch();
		IParameterMatch<ChocolateChip> match = (IParameterMatch<ChocolateChip>)parameter;

		ChocolateChip value = new(42);
		bool result = match.Matches(value);

		await That(result).IsTrue();
	}

	private ref struct ChocolateChip(int id)
	{
		public int Id => id;
	}

	private sealed class AnyRefStructMatch : IParameter<ChocolateChip>, IParameterMatch<ChocolateChip>
	{
		public bool Matches(object? value) => false;
		public bool Matches(ChocolateChip value) => true;
		public void InvokeCallbacks(object? value) { }
		public void InvokeCallbacks(ChocolateChip value) { }
	}
}
#endif

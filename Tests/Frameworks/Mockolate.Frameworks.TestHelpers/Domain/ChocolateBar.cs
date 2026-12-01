using System.Threading;

namespace Mockolate.Frameworks.TestHelpers.Domain;

public sealed class ChocolateBar(string flavor)
{
	private static int _toStringCalls;

	public static int ToStringCalls => _toStringCalls;

	public string Flavor { get; } = flavor;

	public override string ToString()
	{
		Interlocked.Increment(ref _toStringCalls);
		return Flavor;
	}
}

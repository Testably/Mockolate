using Mockolate.Frameworks.TestHelpers.Domain;

namespace Mockolate.NUnit.Tests;

/// <summary>
///     Methods without an attribute, so that NUnit does not discover them, for which the tests build test cases.
/// </summary>
public static class BuildTargets
{
	public static void OneParameter(int id)
	{
	}

	public static void WithClassUnderTest(int id, OrderService sut)
	{
	}

	public static void WithFailingService(FailingService sut)
	{
	}

	public static int Double(int value, IOrderRepository repository)
		=> value * 2;
}

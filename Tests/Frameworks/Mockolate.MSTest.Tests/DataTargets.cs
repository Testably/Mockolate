using Mockolate.Frameworks.TestHelpers.Domain;

namespace Mockolate.MSTest.Tests;

/// <summary>
///     Methods without a data source, so that MSTest does not run them, for which the tests create the arguments.
/// </summary>
public static class DataTargets
{
	public static void OneParameter(int id)
	{
	}

	public static void WithEqualElements([OneOf(2, 2, 3)] int retries)
	{
	}

	public static void OneValue(object? value)
	{
	}
}

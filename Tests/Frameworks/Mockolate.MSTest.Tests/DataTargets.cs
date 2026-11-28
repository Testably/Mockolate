namespace Mockolate.MSTest.Tests;

/// <summary>
///     Methods without a data source, so that MSTest does not run them, for which the tests create the arguments.
/// </summary>
public static class DataTargets
{
	public static void OneParameter(int id)
	{
	}
}

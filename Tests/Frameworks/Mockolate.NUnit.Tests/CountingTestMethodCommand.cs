using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Commands;

namespace Mockolate.NUnit.Tests;

/// <summary>
///     The command of the test method as another attribute could replace it, which counts its executions.
/// </summary>
internal sealed class CountingTestMethodCommand(TestMethod testMethod) : TestMethodCommand(testMethod)
{
	public int Executions { get; private set; }

	public override TestResult Execute(TestExecutionContext context)
	{
		Executions++;
		return base.Execute(context);
	}
}

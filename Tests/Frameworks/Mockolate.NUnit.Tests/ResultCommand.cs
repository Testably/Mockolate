using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Commands;

namespace Mockolate.NUnit.Tests;

/// <summary>
///     The innermost command of a test, which only returns a result.
/// </summary>
internal sealed class ResultCommand(Test test) : TestCommand(test)
{
	public override TestResult Execute(TestExecutionContext context)
		=> Test.MakeTestResult();
}

using NUnit.Framework;
using NUnit.Framework.Internal.ExecutionHooks;

namespace Mockolate.NUnit.Tests;

/// <summary>
///     An execution hook of NUnit 4.5 or later, which only accepts the command of the test method.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RecordingHookAttribute : ExecutionHookAttribute
{
	[ThreadStatic] internal static string? LastTest;

	public override void BeforeTestHook(HookData hookData)
		=> LastTest = TestContext.CurrentContext.Test.Name;
}

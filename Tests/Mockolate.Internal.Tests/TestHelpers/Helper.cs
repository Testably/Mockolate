using System.Reflection;

namespace Mockolate.Internal.Tests.TestHelpers;

internal static class Helper
{
	public static MethodInfo GetMethodInfo()
		=> typeof(Helper).GetMethod(nameof(GetMethodInfo), BindingFlags.Static | BindingFlags.Public)!;
}

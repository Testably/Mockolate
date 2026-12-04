#pragma warning disable MockolateExp001 // The value providers are experimental
using System.Reflection;

namespace Mockolate.Tests.DataSources;

public sealed partial class ParameterValueContextTests
{
	[Test]
	public async Task Parameter_ShouldBeTheGivenParameter()
	{
		ParameterInfo parameter = typeof(ParameterValueContextTests).GetMethod(nameof(Target), BindingFlags.NonPublic | BindingFlags.Static)!.GetParameters()[0];

		ParameterValueContext context = new(parameter);

		await That(context.Parameter).IsSameAs(parameter);
	}

	private static void Target(int amount)
	{
	}
}

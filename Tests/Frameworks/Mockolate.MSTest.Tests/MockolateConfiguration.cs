using System.Runtime.CompilerServices;
using Mockolate.Frameworks.TestHelpers.Domain;
using Mockolate.Integrations.MSTest;

namespace Mockolate.MSTest.Tests;

/// <summary>
///     Configures the arguments like the documentation recommends, in a module initializer of its own.
/// </summary>
internal static class MockolateConfiguration
{
	[ModuleInitializer]
	internal static void Configure()
		=> AutoMockArgumentsAttribute.DefaultBehavior =
			() => MockBehavior.Default.WithDefaultValueFor(() => new AutoMockArgumentsTests.ConfiguredValue(42))
				.WithDefaultValueFor<IChocolateWrapper>(() => new FakeChocolateWrapper());
}

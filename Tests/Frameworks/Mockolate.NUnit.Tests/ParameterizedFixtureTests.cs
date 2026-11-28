using Mockolate.Frameworks.TestHelpers.Domain;
using Mockolate.Integrations.NUnit;
using NUnit.Framework;

namespace Mockolate.NUnit.Tests;

[TestFixture("Dark")]
public sealed partial class ParameterizedFixtureTests(string type)
{
	[AutoMockArguments]
	public async Task AutoMockArguments_ShouldGetTheArguments(IOrderRepository repository)
	{
		repository.Find(1);

		await That(type).IsEqualTo("Dark");
		await That(repository.Mock.Verify.Find(1)).Once();
		await That(TestContext.CurrentContext.Test.FullName).IsEqualTo(
			"Mockolate.NUnit.Tests.ParameterizedFixtureTests(\"Dark\").AutoMockArguments_ShouldGetTheArguments");
	}
}

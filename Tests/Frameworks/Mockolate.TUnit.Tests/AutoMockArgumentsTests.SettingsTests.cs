using Mockolate.Frameworks.TestHelpers.Domain;
using Mockolate.Integrations.TUnit;

namespace Mockolate.TUnit.Tests;

public sealed partial class AutoMockArgumentsTests
{
	public sealed class SettingsTests
	{
		[Test]
		[AutoMockArguments(Skip = "The attribute skips it.")]
		public void Skip_ShouldSkipTheTestCase(IChocolateStock stock)
			=> throw new InvalidOperationException($"A skipped test case ran with {stock}.");

		[Test]
		[AutoMockArguments(1)]
		[AutoMockArguments(2, Skip = "The attribute skips it.")]
		public async Task Skip_WithSeveralAttributes_ShouldOnlySkipItsOwnTestCase(int id, IChocolateStock stock)
			=> await That(id).IsEqualTo(1).Because("the second test case is skipped");

		[Test]
		[AutoMockArguments(2, Skip = "The attribute skips it.")]
		[AutoMockArguments(1)]
		public async Task Skip_WhenTheSkippedAttributeComesFirst_ShouldOnlySkipItsOwnTestCase(int id, IChocolateStock stock)
			=> await That(id).IsEqualTo(1).Because("the first test case is skipped");

		[Test]
		[AutoMockArguments(Skip = "The attribute skips it.")]
		public void Skip_WithCollection_ShouldSkipEachTestCase([ValueFrom(nameof(Percentages))] int percentage)
			=> throw new InvalidOperationException($"A skipped test case ran with {percentage}.");

		[Test]
		[AutoMockArguments("Dark", DisplayName = "Buys $type with $arg1")]
		public async Task DisplayName_ShouldReplaceTheArgumentsOfThePlaceholders(string type, IChocolateStock stock)
			=> await That(TestContext.Current!.Metadata.DisplayName).IsEqualTo("Buys Dark with Dark");

		[Test]
		[AutoMockArguments("Dark", "Milk", DisplayName = "$arg2 $type $typeName $unknown")]
		public async Task DisplayName_ShouldOnlyReplaceWholePlaceholders(string type, string typeName, IChocolateStock stock)
			=> await That(TestContext.Current!.Metadata.DisplayName).IsEqualTo("Milk Dark Milk $unknown")
				.Because("$type must not replace the start of $typeName, and an unknown placeholder stays as it is");

		[Test]
		[AutoMockArguments(1, DisplayName = "First")]
		[AutoMockArguments(2, DisplayName = "Second")]
		public async Task DisplayName_WithSeveralAttributes_ShouldNameEachTestCase(int id, IChocolateStock stock)
			=> await That(TestContext.Current!.Metadata.DisplayName).IsEqualTo(id == 1 ? "First" : "Second");

		[Test]
		[AutoMockArguments(DisplayName = "Each percentage")]
		public async Task DisplayName_WithCollection_ShouldEndWithTheIndexOfTheElement(
			[ValueFrom(nameof(Percentages))] int percentage)
			=> await That(TestContext.Current!.Metadata.DisplayName)
				.IsEqualTo($"Each percentage(percentage: Percentages[{(percentage == 1 ? 0 : 1)}])")
				.Because("the test cases of the elements must have unique names");

		[Test]
		[AutoMockArguments(1, Categories = ["Fast", "Mockolate",])]
		[AutoMockArguments(2)]
		public async Task Categories_ShouldOnlyApplyToTheTestCaseOfTheAttribute(int id, IChocolateStock stock)
		{
			if (id == 1)
			{
				await That(TestContext.Current!.Metadata.TestDetails.Categories).Contains("Fast").And.Contains("Mockolate");
			}
			else
			{
				await That(TestContext.Current!.Metadata.TestDetails.Categories).DoesNotContain("Fast");
			}
		}

		private static int[] Percentages => [1, 3,];

		[Arguments("Dark")]
		[Arguments("Milk")]
		public sealed class WithClassArgumentsTests(string flavor)
		{
			[Test]
			[AutoMockArguments(2, Skip = "The attribute skips it.", Categories = ["Skipped",])]
			[AutoMockArguments(1, DisplayName = "First $id")]
			public async Task Settings_ShouldOnlyApplyToTheTestCasesOfTheirAttribute(int id, IChocolateStock stock)
			{
				await That(id).IsEqualTo(1).Because("the test cases of the second attribute are skipped");
				await That(TestContext.Current!.Metadata.DisplayName).IsEqualTo("First 1");
				await That(TestContext.Current!.Metadata.TestDetails.Categories).DoesNotContain("Skipped");
				await That(flavor).IsOneOf("Dark", "Milk");
			}
		}
	}
}

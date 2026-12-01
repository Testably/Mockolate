using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mockolate.Frameworks.TestHelpers.Domain;
using Mockolate.Integrations.MSTest;

namespace Mockolate.MSTest.Tests;

public sealed partial class AutoMockArgumentsTests
{
	[TestClass]
	public sealed class SettingsTests
	{
		public TestContext TestContext { get; set; } = null!;

		[TestMethod]
		[AutoMockArguments(4, DisplayName = "Ships an order")]
		public async Task DisplayName_ShouldNameTheTestCase(int amount, OrderService sut)
			=> await That(TestContext.TestDisplayName).IsEqualTo("Ships an order");

		[TestMethod]
		[AutoMockArguments(DisplayName = "Each percentage")]
		public async Task DisplayName_WithCollection_ShouldEndWithTheIndexOfTheElement(
			[ValueFrom(nameof(Percentages))] int percentage)
			=> await That(TestContext.TestDisplayName)
				.IsEqualTo($"Each percentage(percentage: Percentages[{(percentage == 1 ? 0 : 1)}])")
				.Because("the test cases of the elements must have unique names");

		[TestMethod]
		[AutoMockArguments(4, ArgumentsDisplayName = "four")]
		public async Task ArgumentsDisplayName_ShouldReplaceTheGivenArguments(int amount, OrderService sut)
			=> await That(TestContext.TestDisplayName)
				.IsEqualTo($"{nameof(ArgumentsDisplayName_ShouldReplaceTheGivenArguments)}(four)");

		[TestMethod]
		[AutoMockArguments(4, DisplayName = "Ships an order", ArgumentsDisplayName = "four")]
		public async Task DisplayName_WithArgumentsDisplayName_ShouldTakePrecedence(int amount, OrderService sut)
			=> await That(TestContext.TestDisplayName).IsEqualTo("Ships an order");

		[TestMethod]
		[AutoMockArguments(IgnoreMessage = "The test case is ignored.")]
		public void IgnoreMessage_ShouldNotRunTheTestCase(OrderService sut)
			=> Assert.Fail("An ignored test case must not run.");

		[TestMethod]
		public async Task GetDisplayName_WithWhitespaceDisplayName_ShouldUseTheDefaultName()
		{
			AutoMockArgumentsAttribute attribute = new(4) { DisplayName = " ", ArgumentsDisplayName = " ", };
			MethodInfo method = typeof(DataTargets).GetMethod(nameof(DataTargets.OneParameter))!;

			string? name = attribute.GetDisplayName(method, [4,]);

			await That(name).IsEqualTo($"{nameof(DataTargets.OneParameter)}(4)")
				.Because("MSTest ignores a display name that is empty or whitespace");
		}

		private static int[] Percentages => [1, 3,];
	}
}

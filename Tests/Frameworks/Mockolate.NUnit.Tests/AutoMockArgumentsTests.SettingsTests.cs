using System.Linq;
using Mockolate.Frameworks.TestHelpers.Domain;
using Mockolate.Integrations.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Commands;

namespace Mockolate.NUnit.Tests;

public sealed partial class AutoMockArgumentsTests
{
	public sealed class SettingsTests
	{
		[AutoMockArguments(TestName = "Ships an order")]
		public async Task TestName_ShouldNameTheTestCase(OrderService sut)
			=> await That(TestContext.CurrentContext.Test.Name).IsEqualTo("Ships an order");

		[AutoMockArguments("Dark", 4, TestName = "{m}: {a}")]
		public async Task TestName_WithPattern_ShouldReplaceThePatternsOfNUnit(string type, int amount, OrderService sut)
			=> await That(TestContext.CurrentContext.Test.Name)
				.IsEqualTo($"{nameof(TestName_WithPattern_ShouldReplaceThePatternsOfNUnit)}: (\"Dark\",4)");

		[AutoMockArguments(TestName = "Each percentage")]
		public async Task TestName_WithCollection_ShouldEndWithTheIndexOfTheElement(
			[ValueFrom(nameof(Percentages))] int percentage)
			=> await That(TestContext.CurrentContext.Test.Name)
				.IsEqualTo($"Each percentage(percentage: Percentages[{(percentage == 1 ? 0 : 1)}])")
				.Because("the test cases of the elements must have unique names");

		[AutoMockArguments(Category = "Fast,Mockolate")]
		public async Task Category_ShouldAddEachCategory(OrderService sut)
			=> await That(TestContext.CurrentContext.Test.Properties[PropertyNames.Category].Cast<string>())
				.IsEqualTo(["Fast", "Mockolate",]).InAnyOrder();

		[AutoMockArguments(Description = "Ships an order", Author = "Mockolate", TestOf = typeof(OrderService))]
		public async Task DescriptionAuthorAndTestOf_ShouldBeProperties(OrderService sut)
		{
			TestContext.PropertyBagAdapter properties = TestContext.CurrentContext.Test.Properties;

			await That(properties.Get(PropertyNames.Description)).IsEqualTo("Ships an order");
			await That(properties.Get(PropertyNames.Author)).IsEqualTo("Mockolate");
			await That(properties.Get(PropertyNames.TestOf)).IsEqualTo(typeof(OrderService).FullName);
		}

		[AutoMockArguments(Ignore = "The test case is ignored.")]
		public void Ignore_ShouldNotRunTheTestCase(OrderService sut)
			=> Assert.Fail("An ignored test case must not run.");

		[AutoMockArguments(3, ExpectedResult = 6)]
		public int ExpectedResult_ShouldCompareTheReturnedValue(int value, IOrderRepository repository)
			=> value * 2;

		[Test]
		public async Task ExpectedResult_WhenTheReturnedValueDiffers_ShouldFail()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { ExpectedResult = 7, }, nameof(BuildTargets.Double));

			TestCommand command = new AutoMockArgumentsAttribute().Wrap(new TestMethodCommand(test));

			AssertionException? exception = null;
			using (new TestExecutionContext.IsolatedContext())
			{
				try
				{
					command.Execute(CreateContext(test));
				}
				catch (AssertionException assertionException)
				{
					exception = assertionException;
				}
			}

			await That(exception?.Message).Contains("Expected: 7");
		}

		[Test]
		public async Task Ignore_ShouldIgnoreTheTestCaseWithTheReason()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { Ignore = "Not yet", });

			await That(test.RunState).IsEqualTo(RunState.Ignored);
			await That(test.Properties.Get(PropertyNames.SkipReason)).IsEqualTo("Not yet");
		}

		[Test]
		public async Task Until_WhenTheDateIsInTheFuture_ShouldIgnoreTheTestCaseUntilThen()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { IgnoreReason = "Not yet", Until = "2999-12-31", });

			await That(test.RunState).IsEqualTo(RunState.Ignored);
			await That(test.Properties.Get(PropertyNames.SkipReason)).IsEqualTo("Ignoring until 2999-12-31 00:00:00Z. Not yet");
			await That(test.Properties.Get(PropertyNames.IgnoreUntilDate)).IsEqualTo("2999-12-31 00:00:00Z");
		}

		[Test]
		public async Task Until_WhenTheDateHasPassed_ShouldRunTheTestCase()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { Ignore = "Not yet", Until = "2000-01-01", });

			await That(test.RunState).IsEqualTo(RunState.Runnable);
		}

		[Test]
		public async Task Until_WithReason_ShouldIgnoreTheTestCaseUntilThenLikeTestCase()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { Reason = "Not yet", Until = "2999-12-31", });

			await That(test.RunState).IsEqualTo(RunState.Ignored)
				.Because("the IgnoreReason of [TestCase] is the reason that Reason also sets");
			await That(test.Properties.Get(PropertyNames.SkipReason)).IsEqualTo("Ignoring until 2999-12-31 00:00:00Z. Not yet");
		}

		[Test]
		public async Task Until_WithoutIgnore_ShouldNotBeRunnable()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { Until = "2999-12-31", });

			await That(test.RunState).IsEqualTo(RunState.NotRunnable);
		}

		[Test]
		public async Task Explicit_ShouldRunTheTestCaseOnlyWhenSelected()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { Explicit = true, Reason = "Slow", });

			await That(test.RunState).IsEqualTo(RunState.Explicit);
			await That(test.Properties.Get(PropertyNames.SkipReason)).IsEqualTo("Slow");
		}

		[Test]
		public async Task Explicit_WhenSetAfterIgnore_ShouldWinLikeWithTestCase()
		{
			TestMethod test = Build(new AutoMockArgumentsAttribute(3) { Ignore = "Not yet", Explicit = true, });

			await That(test.RunState).IsEqualTo(RunState.Explicit)
				.Because("NUnit applies the settings of [TestCase] in the order in which they are written");
		}

		private static TestMethod Build(AutoMockArgumentsAttribute attribute, string method = nameof(BuildTargets.OneParameter))
			=> attribute.BuildFrom(new MethodWrapper(typeof(BuildTargets), method), null).Single();

		private static int[] Percentages => [1, 3,];
	}
}

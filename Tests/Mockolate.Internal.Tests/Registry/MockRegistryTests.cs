using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Mockolate.Exceptions;
using Mockolate.Interactions;
using Mockolate.Internal.Tests.TestHelpers;
using Mockolate.Parameters;
using Mockolate.Setup;
using Mockolate.TestHelpers;
using Mockolate.Verify;

namespace Mockolate.Internal.Tests.Registry;

public sealed partial class MockRegistryTests
{
	private static MethodInfo GetMethodInfo()
		=> typeof(MockRegistryTests).GetMethod(nameof(GetMethodInfo),
			BindingFlags.Static | BindingFlags.NonPublic)!;

	[Test]
	public async Task GetUnusedSetups_WithIndexerSetup_ShouldHaveCorrectString()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Mock.Setup["Dark"].Returns(5);
		MockRegistry registry = ((IMock)sut).MockRegistry;

		IReadOnlyCollection<ISetup> result = registry.GetUnusedSetups(new MockInteractions(0));

		ISetup setup = await That(result).HasSingle();
		await That(setup.ToString()).IsEqualTo("int this[\"Dark\"]");
	}

	[Test]
	public async Task GetUnusedSetups_WithMethodSetup_ShouldHaveCorrectString()
	{
		IMyService sut = IMyService.CreateMock();
		sut.Mock.Setup.DoSomething(null, 3.5, It.IsAny<string>()).DoesNotThrow();
		MockRegistry registry = ((IMock)sut).MockRegistry;

		IReadOnlyCollection<ISetup> result = registry.GetUnusedSetups(new MockInteractions(0));

		ISetup setup = await That(result).HasSingle();
		await That(setup.ToString()).IsEqualTo("void DoSomething(null, 3.5, It.IsAny<string>())");
	}

	[Test]
	public async Task GetUnusedSetups_WithPropertySetup_ShouldHaveCorrectString()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();
		sut.Mock.Setup.TotalDispensed.InitializeWith(4);
		MockRegistry registry = ((IMock)sut).MockRegistry;

		IReadOnlyCollection<ISetup> result = registry.GetUnusedSetups(new MockInteractions(0));

		ISetup setup = await That(result).HasSingle();
		await That(setup.ToString()).IsEqualTo("int TotalDispensed");
	}

	[Test]
	public async Task GetUnusedSetups_WithNullableDouble_ShouldHaveCorrectString()
	{
		IMyService sut = IMyService.CreateMock();
		sut.Mock.Setup.DoSomething(new DateTime(2026, 4, 1, 12, 0, 0), 3.5).DoesNotThrow();
		MockRegistry registry = ((IMock)sut).MockRegistry;

		IReadOnlyCollection<ISetup> result = registry.GetUnusedSetups(new MockInteractions(0));

		ISetup setup = await That(result).HasSingle();
		await That(setup.ToString()).IsEqualTo("void DoSomething(04/01/2026 12:00:00, 3.5)");
	}

	public sealed class AreAllInteractionsVerifiedTests
	{
		[Test]
		public async Task WhenOnlyIgnoredCallsAreUnverified_ShouldReturnTrue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.RegisterInteraction(new MethodInvocation("Logger.IsEnabled"));
			registry.RegisterInteraction(new MethodInvocation("Logger.BeginScope<string>"));

			bool result = registry.AreAllInteractionsVerified("Logger.IsEnabled", "Logger.BeginScope<");

			await That(result).IsTrue()
				.Because("the name is ignored exactly, and a name ending with '<' ignores every type argument");
		}

		[Test]
		public async Task WhenOtherCallIsUnverified_ShouldReturnFalse()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.RegisterInteraction(new MethodInvocation("Logger.IsEnabledForAll"));

			bool result = registry.AreAllInteractionsVerified("Logger.IsEnabled", "Logger.BeginScope<");

			await That(result).IsFalse()
				.Because("only a name ending with '<' is a prefix");
		}

		[Test]
		public async Task WhenPropertyAccessIsUnverified_ShouldReturnFalse()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.GetProperty<string>("Logger.Name", () => "", null);

			bool result = registry.AreAllInteractionsVerified("Logger.Name");

			await That(result).IsFalse()
				.Because("the ignored names only apply to method calls");
		}
	}

	public sealed class WithoutMemberIdTests
	{
		[Test]
		public async Task AddEvent_WithMatchingSetup_ShouldInvokeSubscribedCallback()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			int subscribed = 0;
			EventSetup setup = new(registry, "OnFoo");
			setup.OnSubscribed.Do(() => subscribed++);
			registry.SetupEvent(setup);

			registry.AddEvent("OnFoo", this, GetMethodInfo());

			await That(subscribed).IsEqualTo(1);
		}

		[Test]
		public async Task GetProperty_WhenBaseValueAccessorThrows_ShouldRethrowException()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			InvalidOperationException expected = new("base failed");

			void Act()
			{
				registry.GetProperty("Foo", () => 0, () => throw expected);
			}

			await That(Act).Throws<InvalidOperationException>().WithMessage("base failed");
		}

		[Test]
		public async Task GetProperty_ShouldRegisterInteractionsThreadSafe()
		{
			MockRegistry sut = new(MockBehavior.Default, new MockInteractions(0));
			Task[] tasks = new Task[50];
			for (int i = 0; i < 50; i++)
			{
				tasks[i] = Task.Run(async () =>
				{
					for (int j = 0; j < 20; j++)
					{
						sut.GetProperty<string>("foo", () => "", null);
						await Task.Delay(1);
					}
				}, CancellationToken.None);
			}

			await Task.WhenAll(tasks);

			await That(sut.Interactions.Count).IsEqualTo(1000);
		}

		[Test]
		public async Task RemoveEvent_WithMatchingSetup_ShouldInvokeUnsubscribedCallback()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			int unsubscribed = 0;
			EventSetup setup = new(registry, "OnFoo");
			setup.OnUnsubscribed.Do(() => unsubscribed++);
			registry.SetupEvent(setup);

			registry.RemoveEvent("OnFoo", this, GetMethodInfo());

			await That(unsubscribed).IsEqualTo(1);
		}

		[Test]
		public async Task SetProperty_WithMemberIdAndNoRecords_ShouldRecordTheAccess()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			bool result = registry.SetProperty(7, "Foo", 42);

			await That(result).IsFalse();
			await That(registry.Interactions.Count).IsEqualTo(1);
		}
	}

	public sealed class StringKeyedPropertyTests
	{
		[Test]
		public async Task Register_WhenCalledAfterInvocation_ShouldBeAppliedForFutureUse()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;

			int result0 = registry.GetProperty("my.other.property", () => 0, null);
			PropertySetup<int> setup = new(registry, "my.property");
			((IInteractivePropertySetup)setup).InitializeWith(42);
			registry.SetupProperty(setup);
			int result1 = registry.GetProperty("my.property", () => 0, null);

			await That(result0).IsEqualTo(0);
			await That(result1).IsEqualTo(42);
		}

		[Test]
		public async Task SetProperty_ShouldNotReinitializeSetupOnRepeatedCalls()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;
			InitializeValueCountingPropertySetup<int> setup = new("my.property");
			registry.SetupProperty(setup);

			registry.SetProperty("my.property", 1);
			registry.SetProperty("my.property", 2);
			registry.SetProperty("my.property", 3);

			await That(setup.InitializeValueCallCount).IsEqualTo(1);
		}

		[Test]
		public async Task ShouldStoreLastValue()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;

			string result0 = registry.GetProperty<string>("my.property", () => "", null);
			registry.SetProperty("my.property", "foo");
			string result1 = registry.GetProperty<string>("my.property", () => "", null);
			string result2 = registry.GetProperty<string>("my.other.property", () => "", null);

			await That(result0).IsEmpty();
			await That(result1).IsEqualTo("foo");
			await That(result2).IsEmpty();
		}

		public interface IPropertyService
		{
			int MyProperty { get; set; }
		}

		private sealed class InitializeValueCountingPropertySetup<T>(string name)
			: PropertySetup<T>(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), name)
		{
			public int InitializeValueCallCount { get; private set; }

			protected override void InitializeValue(object? value)
			{
				InitializeValueCallCount++;
				base.InitializeValue(value);
			}
		}
	}

	public sealed class StringKeyedIndexerTests
	{
		[Test]
		public async Task ApplyIndexerGetter_WithBaseValueAndNegativeSignatureIndex_ShouldThrow()
		{
			IIndexerService sut = IIndexerService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;
			IndexerGetterAccess<int> access = new(1);

			void Act()
			{
				registry.ApplyIndexerGetter<string>(access, null, "base", -1);
			}

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("signatureIndex");
		}

		[Test]
		public async Task ApplyIndexerGetter_WithGeneratorAndNegativeSignatureIndex_ShouldThrow()
		{
			IIndexerService sut = IIndexerService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;
			IndexerGetterAccess<int> access = new(1);

			void Act()
			{
				registry.ApplyIndexerGetter<string>(access, null, () => "base", -1);
			}

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("signatureIndex");
		}

		[Test]
		public async Task ApplyIndexerSetter_WithNegativeSignatureIndex_ShouldThrow()
		{
			IIndexerService sut = IIndexerService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;
			IndexerSetterAccess<int, string> access = new(1, "foo");

			void Act()
			{
				registry.ApplyIndexerSetter<string>(access, null, "foo", -1);
			}

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("signatureIndex");
		}

		[Test]
		public async Task ApplyIndexerSetup_WithNegativeSignatureIndex_ShouldThrow()
		{
			IIndexerService sut = IIndexerService.CreateMock();
			sut.Mock.Setup[It.IsAny<int>()].Returns("foo");
			MockRegistry registry = ((IMock)sut).MockRegistry;
			IndexerSetup setup = registry.GetIndexerSetup<IndexerSetup>(s => true)!;
			IndexerGetterAccess<int> access = new(1);

			void Act()
			{
				registry.ApplyIndexerSetup<string>(access, setup, static _ => "", -1);
			}

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("signatureIndex");
		}

		[Test]
		public async Task GetIndexerFallback_WithNegativeSignatureIndex_ShouldThrow()
		{
			IIndexerService sut = IIndexerService.CreateMock();
			MockRegistry registry = ((IMock)sut).MockRegistry;
			IndexerGetterAccess<int> access = new(1);

			void Act()
			{
				registry.GetIndexerFallback<string>(access, static _ => "", -1);
			}

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("signatureIndex");
		}

		[Test]
		public async Task WhenTypeOfGetIndexerDoesNotMatch_ShouldReturnDefaultValue()
		{
			IIndexerService sut = IIndexerService.CreateMock();
			sut.Mock.Setup[It.IsAny<int>()].Returns("foo");
			MockRegistry registry = ((IMock)sut).MockRegistry;

			IndexerSetup? stringSetup = registry.GetIndexerSetup<IndexerSetup>(s => true);
			IndexerGetterAccess<int> access1 = new(1);
			IndexerGetterAccess<int> access2 = new(1);
			string result1 = registry.ApplyIndexerGetter<string>(access1, stringSetup, () => "", 0);
			int result2 = registry.ApplyIndexerGetter(access2, stringSetup, () => 0, 100);

			await That(result1).IsEqualTo("foo");
			await That(result2).IsEqualTo(0)
				.Because("each signature storage slot is bound to a single value type on first access, so the int access uses a different signature index than the string access");
		}

		public interface IIndexerService
		{
			string this[int index] { get; set; }
		}
	}

	public sealed class ConstructorSkipFlagAgreementTests
	{
		[Test]
		public async Task BehaviorAndInteractions_WhenRecordingBehaviorMeetsSkippingInteractions_ShouldThrow()
		{
			MockBehavior recordingBehavior = MockBehavior.Default;
			MockInteractions skippingInteractions = new(0, true);

			void Act()
			{
				_ = new MockRegistry(recordingBehavior, skippingInteractions);
			}

			await That(Act).Throws<ArgumentException>()
				.WithMessage("*SkipInteractionRecording*").AsWildcard();
		}

		[Test]
		public async Task BehaviorAndInteractions_WhenSkippingBehaviorMeetsRecordingInteractions_ShouldThrow()
		{
			MockBehavior skippingBehavior = MockBehavior.Default.SkippingInteractionRecording();
			MockInteractions recordingInteractions = new(0);

			void Act()
			{
				_ = new MockRegistry(skippingBehavior, recordingInteractions);
			}

			await That(Act).Throws<ArgumentException>()
				.WithMessage("*SkipInteractionRecording*").AsWildcard();
		}

		[Test]
		public async Task RegistryAndInteractions_WhenRecordingRegistryMeetsSkippingInteractions_ShouldThrow()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			MockInteractions skippingInteractions = new(0, true);

			void Act()
			{
				_ = new MockRegistry(registry, skippingInteractions);
			}

			await That(Act).Throws<ArgumentException>()
				.WithMessage("*SkipInteractionRecording*").AsWildcard();
		}

		[Test]
		public async Task RegistryAndInteractions_WhenSkippingRegistryMeetsRecordingInteractions_ShouldThrow()
		{
			MockBehavior skippingBehavior = MockBehavior.Default.SkippingInteractionRecording();
			MockRegistry registry = new(skippingBehavior, new MockInteractions(0, true));
			MockInteractions recordingInteractions = new(0);

			void Act()
			{
				_ = new MockRegistry(registry, recordingInteractions);
			}

			await That(Act).Throws<ArgumentException>()
				.WithMessage("*SkipInteractionRecording*").AsWildcard();
		}
	}

	public sealed class GetIndexerSetupScenarioScopingTests
	{
		[Test]
		public async Task WithActiveScenario_ShouldReturnScopedSetupOverGlobalSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup globalSetup = new(true);
			FakeIndexerSetup scopedSetup = new(true);
			registry.Setup.Indexers.Add(globalSetup);
			registry.Setup.GetOrCreateScenario("a").Indexers.Add(scopedSetup);

			registry.TransitionTo("a");
			IndexerSetup? result = registry.GetIndexerSetup<IndexerSetup>(_ => true);

			await That(result).IsSameAs(scopedSetup);
		}

		[Test]
		public async Task WithoutActiveScenario_ShouldFallBackToGlobalSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup globalSetup = new(true);
			FakeIndexerSetup scopedSetup = new(true);
			registry.Setup.Indexers.Add(globalSetup);
			registry.Setup.GetOrCreateScenario("a").Indexers.Add(scopedSetup);

			IndexerSetup? result = registry.GetIndexerSetup<IndexerSetup>(_ => true);

			await That(result).IsSameAs(globalSetup);
		}
	}

	public sealed class IndexerFallbackStoresValueTests
	{
		[Test]
		public async Task ApplyIndexerGetter_WithNullSetup_ShouldStoreBaseValueForLaterLookup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			IndexerGetterAccess<int> access1 = new(1);
			IndexerGetterAccess<int> access2 = new(1);

			int first = registry.ApplyIndexerGetter(access1, null, 42, 0);
			int second = registry.ApplyIndexerGetter(access2, null, 99, 0);

			await That(first).IsEqualTo(42);
			await That(second).IsEqualTo(42);
		}

		[Test]
		public async Task GetIndexerFallback_ShouldStoreDefaultForLaterLookup()
		{
			int counter = 0;
			MockBehavior behavior = MockBehavior.Default.WithDefaultValueFor(() => ++counter);
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));
			IndexerGetterAccess<int> access1 = new(1);
			IndexerGetterAccess<int> access2 = new(1);

			int first = registry.GetIndexerFallback<int>(access1, static b => b.DefaultValue.Generate(0), 0);
			int second = registry.GetIndexerFallback<int>(access2, static b => b.DefaultValue.Generate(0), 0);

			await That(first).IsEqualTo(1);
			await That(second).IsEqualTo(1);
		}
	}

	public sealed class ApplyIndexerGetterLazyGeneratorTests
	{
		[Test]
		public async Task WithNullSetupInLooseMode_WhenNothingIsStored_ShouldInvokeTheGeneratorAndStoreTheValue()
		{
			int callCount = 0;
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			IndexerGetterAccess<int> first = new(1);
			IndexerGetterAccess<int> second = new(1);

			int firstResult = registry.ApplyIndexerGetter(first, null, () => ++callCount, 0);
			int secondResult = registry.ApplyIndexerGetter(second, null, () => ++callCount, 0);

			await That(firstResult).IsEqualTo(1);
			await That(secondResult).IsEqualTo(1);
			await That(callCount).IsEqualTo(1);
		}

		[Test]
		public async Task WithNullSetupInStrictMode_WhenNothingIsStored_ShouldThrow()
		{
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));
			IndexerGetterAccess<int> access = new(1);

			void Act()
			{
				registry.ApplyIndexerGetter(access, null, () => 99, 0);
			}

			await That(Act).Throws<MockNotSetupException>()
				.WithMessage("*was accessed without prior setup*").AsWildcard();
		}

		[Test]
		public async Task WithNullSetupInStrictMode_WhenAValueIsStored_ShouldReturnIt()
		{
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));
			IndexerSetterAccess<int, int> setterAccess = new(1, 7);
			IndexerGetterAccess<int> getterAccess = new(1);

			registry.ApplyIndexerSetter(setterAccess, null, 7, 0);
			int result = registry.ApplyIndexerGetter(getterAccess, null, () => 99, 0);

			await That(result).IsEqualTo(7);
		}
	}

	public sealed class GetIndexerFallbackTests
	{
		[Test]
		public async Task WithStrictMode_WhenNothingIsStored_ShouldThrow()
		{
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));
			IndexerGetterAccess<int> access = new(1);

			void Act()
			{
				registry.GetIndexerFallback<int>(access, static b => b.DefaultValue.Generate(0), 0);
			}

			await That(Act).Throws<MockNotSetupException>()
				.WithMessage("*was accessed without prior setup*").AsWildcard();
		}

		[Test]
		public async Task WhenValueWasPreviouslyStored_ShouldReturnStoredWithoutGeneratingDefault()
		{
			int counter = 0;
			MockBehavior behavior = MockBehavior.Default.WithDefaultValueFor(() => ++counter);
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));
			IndexerSetterAccess<int, int> setterAccess = new(1, 42);
			IndexerGetterAccess<int> getterAccess = new(1);

			registry.ApplyIndexerSetter(setterAccess, null, 42, 0);
			int result = registry.GetIndexerFallback<int>(getterAccess, static b => b.DefaultValue.Generate(0), 0);

			await That(result).IsEqualTo(42);
			await That(counter).IsEqualTo(0);
		}
	}

	public sealed class WrapConstructorTests
	{
		[Test]
		public async Task WhenBehaviorSkipsInteractionRecording_ShouldAlsoSkipRecordingInTheWrappingRegistry()
		{
			MockBehavior behavior = MockBehavior.Default.SkippingInteractionRecording();
			MockRegistry original = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));
			object wrapped = new();

			MockRegistry wrappingRegistry = new(original, wrapped);

			MethodInvocation interaction = new("test");
			wrappingRegistry.Interactions.RegisterInteraction(interaction);

			await That(wrappingRegistry.Interactions.Count).IsEqualTo(0);
		}
	}

	public sealed class VerifyPropertyStringKeyedTests
	{
		[Test]
		public async Task WithGetter_WhenNameDoesNotMatch_ShouldReturnNever()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.GetProperty("foo.bar", () => 0, null);

			VerificationResult<object> result = registry.VerifyProperty<object>(this, "baz.bar");

			await That(result).Never();
		}

		[Test]
		public async Task WithGetter_WhenNameMatches_ShouldReturnOnce()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.GetProperty("foo.bar", () => 0, null);

			VerificationResult<object> result = registry.VerifyProperty<object>(this, "foo.bar");

			await That(result).Once();
		}

		[Test]
		public async Task WithGetter_WhenNothingWasRecorded_ShouldReturnNeverWithTheExpectation()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			VerificationResult<object> result = registry.VerifyProperty<object>(this, "foo.bar");

			await That(result).Never();
			await That(((IVerificationResult)result).Expectation).IsEqualTo("got property bar");
		}

		[Test]
		public async Task WithSetter_WhenNameAndValueMatch_ShouldReturnOnce()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.SetProperty("foo.bar", 4);

			VerificationResult<object> result =
				registry.VerifyProperty<object, int>(this, "foo.bar", (IParameterMatch<int>)It.IsAny<int>());

			await That(result).Once();
		}

		[Test]
		public async Task WithSetter_WhenOnlyNameMatches_ShouldReturnNever()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.SetProperty("foo.bar", 4);

			VerificationResult<object> result =
				registry.VerifyProperty<object, string>(this, "foo.bar", (IParameterMatch<string>)It.IsAny<string>());

			await That(result).Never();
		}

		[Test]
		public async Task WithSetter_WhenOnlyValueMatches_ShouldReturnNever()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.SetProperty("foo.bar", 4);

			VerificationResult<object> result =
				registry.VerifyProperty<object, int>(this, "baz.bar", (IParameterMatch<int>)It.IsAny<int>());

			await That(result).Never();
		}

		[Test]
		public async Task WithSetter_WhenNothingWasRecorded_ShouldReturnNeverWithTheExpectation()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			VerificationResult<object> result =
				registry.VerifyProperty<object, int>(this, "foo.bar", (IParameterMatch<int>)It.IsAny<int>());

			await That(result).Never();
			await That(((IVerificationResult)result).Expectation).IsEqualTo("set property bar to It.IsAny<int>()");
		}

		[Test]
		public async Task WhenNameContainsNoDot_ShouldIncludeFullNameInExpectation()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			VerificationResult<int> result = registry.VerifyProperty(0, "SomeNameWithoutADot");

			result.Never();
			await That(((IVerificationResult)result).Expectation).IsEqualTo("got property SomeNameWithoutADot");
		}

		[Test]
		public async Task WhenNameStartsWithDot_ShouldOmitDotInExpectation()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			VerificationResult<int> result = registry.VerifyProperty(0, ".bar");

			result.Never();
			await That(((IVerificationResult)result).Expectation).IsEqualTo("got property bar");
		}
	}

	public sealed class SubscribedToStringKeyedTests
	{
		[Test]
		public async Task WhenNameDoesNotMatch_ShouldReturnNever()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.AddEvent("foo.bar", this, GetMethodInfo());

			VerificationResult<object> result = registry.SubscribedTo<object>(this, "baz.bar");

			await That(result).Never();
		}

		[Test]
		public async Task WhenNameMatches_ShouldReturnOnce()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.AddEvent("foo.bar", this, GetMethodInfo());

			VerificationResult<object> result = registry.SubscribedTo<object>(this, "foo.bar");

			await That(result).Once();
		}

		[Test]
		public async Task WhenNothingWasRecorded_ShouldReturnNeverWithTheExpectation()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			VerificationResult<object> result = registry.SubscribedTo<object>(this, "baz.bar");

			await That(result).Never();
			await That(((IVerificationResult)result).Expectation).IsEqualTo("subscribed to event bar");
		}
	}

	public sealed class UnsubscribedFromStringKeyedTests
	{
		[Test]
		public async Task WhenNameDoesNotMatch_ShouldReturnNever()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.RemoveEvent("foo.bar", this, GetMethodInfo());

			VerificationResult<object> result = registry.UnsubscribedFrom<object>(this, "baz.bar");

			await That(result).Never();
		}

		[Test]
		public async Task WhenNameMatches_ShouldReturnOnce()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.RemoveEvent("foo.bar", this, GetMethodInfo());

			VerificationResult<object> result = registry.UnsubscribedFrom<object>(this, "foo.bar");

			await That(result).Once();
		}

		[Test]
		public async Task WhenNothingWasRecorded_ShouldReturnNeverWithTheExpectation()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			VerificationResult<object> result = registry.UnsubscribedFrom<object>(this, "baz.bar");

			await That(result).Never();
			await That(((IVerificationResult)result).Expectation).IsEqualTo("unsubscribed from event bar");
		}
	}

	public sealed class GetMethodSetupSnapshotTests
	{
		[Test]
		public async Task WithEmptyTable_ShouldReturnNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			MethodSetup[]? result = registry.GetMethodSetupSnapshot(0);

			await That(result).IsNull();
		}

		[Test]
		public async Task WithMemberIdAtBoundary_ShouldReturnTheBucket()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			ReturnMethodSetup<int>.WithParameterCollection setup =
				new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Method");
			registry.SetupMethod(5, setup);

			MethodSetup[]? result = registry.GetMethodSetupSnapshot(5);

			await That(result).IsNotNull();
			await That(result!).Contains(setup);
		}

		[Test]
		public async Task WithMemberIdBeyondTable_ShouldReturnNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			ReturnMethodSetup<int>.WithParameterCollection setup =
				new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Method");
			registry.SetupMethod(0, setup);

			MethodSetup[]? result = registry.GetMethodSetupSnapshot(5);

			await That(result).IsNull();
		}
	}

	public sealed class GetIndexerSetupSnapshotTests
	{
		[Test]
		public async Task WithEmptyTable_ShouldReturnNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			IndexerSetup[]? result = registry.GetIndexerSetupSnapshot(0);

			await That(result).IsNull();
		}

		[Test]
		public async Task WithMemberIdAtBoundary_ShouldReturnTheBucket()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			IndexerSetup<string, int> setup = new(registry, (IParameterMatch<int>)It.IsAny<int>());
			registry.SetupIndexer(5, setup);

			IndexerSetup[]? result = registry.GetIndexerSetupSnapshot(5);

			await That(result).IsNotNull();
			await That(result!).Contains(setup);
		}

		[Test]
		public async Task WithMemberIdBeyondTable_ShouldReturnNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			IndexerSetup<string, int> setup = new(registry, (IParameterMatch<int>)It.IsAny<int>());
			registry.SetupIndexer(0, setup);

			IndexerSetup[]? result = registry.GetIndexerSetupSnapshot(5);

			await That(result).IsNull();
		}
	}

	public sealed class GetEventSetupSnapshotTests
	{
		[Test]
		public async Task WithEmptyTable_ShouldReturnNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			EventSetup[]? result = registry.GetEventSetupSnapshot(0);

			await That(result).IsNull();
		}

		[Test]
		public async Task WithMemberIdAtBoundary_ShouldReturnTheBucket()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			EventSetup setup = new(registry, "OnEvent");
			registry.SetupEvent(5, setup);

			EventSetup[]? result = registry.GetEventSetupSnapshot(5);

			await That(result).IsNotNull();
			await That(result!).Contains(setup);
		}

		[Test]
		public async Task WithMemberIdBeyondTable_ShouldReturnNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			EventSetup setup = new(registry, "OnEvent");
			registry.SetupEvent(0, setup);

			EventSetup[]? result = registry.GetEventSetupSnapshot(5);

			await That(result).IsNull();
		}
	}

	public sealed class GetPropertyTests
	{
		[Test]
		public async Task WithActiveScenario_ShouldReturnTheScenarioSetupValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> defaultSetup = new(registry, "P");
			defaultSetup.InitializeWith(10);
			registry.SetupProperty(2, defaultSetup);

			PropertySetup<int> scenarioSetup = new(registry, "P");
			scenarioSetup.InitializeWith(99);
			registry.SetupProperty(2, "myScenario", scenarioSetup);

			registry.TransitionTo("myScenario");
			int result = registry.GetProperty(2, new PropertyGetterAccess("P"), _ => 0);

			await That(result).IsEqualTo(99);
		}

		[Test]
		public async Task WithBaseValueAccessor_ShouldReturnTheBaseValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> snapshot = new(registry, "P");
			registry.SetupProperty(2, snapshot);

			int baseInvocations = 0;

			int Base()
			{
				baseInvocations++;
				return 99;
			}

			int result = registry.GetProperty(2, new PropertyGetterAccess("P"), _ => 7, Base);

			await That(baseInvocations).IsEqualTo(1);
			await That(result).IsEqualTo(99);
		}

		[Test]
		public async Task WithNullSnapshotAtMemberIdSlot_ShouldReturnTheDefaultValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> unrelatedSetup = new(registry, "Q");
			unrelatedSetup.InitializeWith(99);
			registry.SetupProperty(5, unrelatedSetup);

			int result = registry.GetProperty(0, new PropertyGetterAccess("P"), _ => 7);

			await That(result).IsEqualTo(7)
				.Because(
					"registering at index 5 sizes the member-id table to 6 and leaves indices 0..4 null, and reading such a slot must fall through to the cold path rather than dereference the null PropertySetup");
		}

		[Test]
		public async Task WithoutSnapshotSetup_ShouldReturnTheDefaultValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			int result = registry.GetProperty(0, new PropertyGetterAccess("P"), _ => 7);

			await That(result).IsEqualTo(7);
		}

		[Test]
		public async Task WithSnapshotSetup_ShouldReturnTheSetupValueWithoutGeneratingADefault()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> snapshot = new(registry, "P");
			snapshot.InitializeWith(42);
			registry.SetupProperty(2, snapshot);

			int generatorInvocations = 0;

			int Generator(MockBehavior _)
			{
				generatorInvocations++;
				return -1;
			}

			int first = registry.GetProperty(2, new PropertyGetterAccess("P"), Generator);
			int second = registry.GetProperty(2, new PropertyGetterAccess("P"), Generator);

			await That(first).IsEqualTo(42);
			await That(second).IsEqualTo(42);
			await That(generatorInvocations).IsEqualTo(0);
		}
	}

	public sealed class SetPropertyTests
	{
		[Test]
		public async Task WhenMemberIdSetupDiffersFromDictSetup_ShouldUseMemberIdSetupInDefaultScope()
		{
			// Pins the member-id-table lookup block inside SetProperty. The first registration goes
			// into both the member-id table[2] and the Properties dictionary; the second (without a
			// memberId) replaces only the dictionary entry. With both entries in place but distinct
			// SkippingBaseClass overrides, the hot path must surface the snapshot setup, not the dict.
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			PropertySetup<int> snapshotSetup = new(registry, "P");
			snapshotSetup.InitializeWith(0);
			((IPropertySetup<int>)snapshotSetup).SkippingBaseClass();
			registry.SetupProperty(2, snapshotSetup);

			PropertySetup<int> dictSetup = new(registry, "P");
			dictSetup.InitializeWith(0);
			((IPropertySetup<int>)dictSetup).SkippingBaseClass(false);
			registry.SetupProperty(dictSetup);

			bool skipBase = registry.SetProperty(2, 3, "P", 42);

			await That(skipBase).IsTrue();
		}

		[Test]
		public async Task WithActiveScenario_ShouldUseTheScenarioSetup()
		{
			// Pins the IsNullOrEmpty(Scenario) guard at the top of SetProperty: when a scenario is
			// active, the member-id table (which only ever holds default-scope setups) must NOT be
			// consulted. The scenario-scoped setup overrides via SkippingBaseClass(true) so we can tell
			// which setup was invoked.
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			PropertySetup<int> defaultSetup = new(registry, "P");
			defaultSetup.InitializeWith(0);
			((IPropertySetup<int>)defaultSetup).SkippingBaseClass(false);
			registry.SetupProperty(2, defaultSetup);

			PropertySetup<int> scenarioSetup = new(registry, "P");
			scenarioSetup.InitializeWith(0);
			((IPropertySetup<int>)scenarioSetup).SkippingBaseClass();
			registry.SetupProperty(2, "myScenario", scenarioSetup);

			registry.TransitionTo("myScenario");
			bool skipBase = registry.SetProperty(2, 3, "P", 42);

			await That(skipBase).IsTrue();
		}

		[Test]
		public async Task WithoutSnapshotSetup_ShouldUseTheSetupRegisteredByName()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> setup = new(registry, "P");
			setup.InitializeWith(10);
			registry.SetupProperty(setup);

			bool skipBase = registry.SetProperty(2, 3, "P", 42);

			await That(skipBase).IsFalse();
			int after = registry.GetProperty("P", () => -1, null);
			await That(after).IsEqualTo(42);
		}

		[Test]
		public async Task WithSnapshotSetup_ShouldInvokeSetterAndStoreValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> snapshot = new(registry, "P");
			snapshot.InitializeWith(0);
			registry.SetupProperty(2, snapshot);

			bool skipBase = registry.SetProperty(2, 3, "P", 42);

			await That(skipBase).IsFalse();
			int after = registry.GetProperty(2, new PropertyGetterAccess("P"), _ => -1);
			await That(after).IsEqualTo(42);
		}
	}

	public sealed class AddEventMemberIdTests
	{
		[Test]
		public async Task ShouldRecordAnEventSubscription()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			registry.AddEvent(0, "OnFoo", this, GetMethodInfo());

			IInteraction recorded = registry.Interactions.Single();
			await That(recorded).IsExactly<EventSubscription>();
		}

		[Test]
		public async Task WithMatchingSnapshot_ShouldInvokeSubscribedCallback()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			int subscribedCount = 0;
			EventSetup setup = new(registry, "OnFoo");
			setup.OnSubscribed.Do(() => subscribedCount++);
			registry.SetupEvent(7, setup);

			registry.AddEvent(7, "OnFoo", this, GetMethodInfo());

			await That(subscribedCount).IsEqualTo(1);
		}

		[Test]
		public async Task WithNullMethod_ShouldThrowMockException()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			void Act()
			{
				registry.AddEvent(0, "OnFoo", this, null);
			}

			await That(Act).Throws<MockException>();
		}
	}

	public sealed class RemoveEventMemberIdTests
	{
		[Test]
		public async Task ShouldRecordAnEventUnsubscription()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			registry.RemoveEvent(0, "OnFoo", this, GetMethodInfo());

			IInteraction recorded = registry.Interactions.Single();
			await That(recorded).IsExactly<EventUnsubscription>();
		}

		[Test]
		public async Task WithMatchingSnapshot_ShouldInvokeUnsubscribedCallback()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			int unsubscribedCount = 0;
			EventSetup setup = new(registry, "OnFoo");
			setup.OnUnsubscribed.Do(() => unsubscribedCount++);
			registry.SetupEvent(7, setup);

			registry.RemoveEvent(7, "OnFoo", this, GetMethodInfo());

			await That(unsubscribedCount).IsEqualTo(1);
		}

		[Test]
		public async Task WithNullMethod_ShouldThrowMockException()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			void Act()
			{
				registry.RemoveEvent(0, "OnFoo", this, null);
			}

			await That(Act).Throws<MockException>();
		}
	}

	public sealed class SetPropertyFallbackBehaviorTests
	{
		[Test]
		public async Task WithoutSnapshot_WhenBehaviorSkipsBaseClass_ShouldReturnTrue()
		{
			MockBehavior behavior = MockBehavior.Default.SkippingBaseClass();
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));

			bool result = registry.SetProperty("P", 42);

			await That(result).IsTrue();
		}

		[Test]
		public async Task WithoutSnapshot_WhenBehaviorDoesNotSkipBaseClass_ShouldReturnFalse()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			bool result = registry.SetProperty("P", 42);

			await That(result).IsFalse();
		}
	}

	public sealed class ShareVerifiedInteractionsTests
	{
		[Test]
		public async Task WithMockInteractions_ShouldShareVerificationsInBothDirections()
		{
			MockRegistry first = new(MockBehavior.Default, new MockInteractions(0));
			MockRegistry second = new(MockBehavior.Default, new MockInteractions(0));
			MethodInvocation sharedFromFirst = new("foo");
			MethodInvocation sharedFromSecond = new("bar");
			MethodInvocation secondOnly = new("baz");
			first.RegisterInteraction(sharedFromFirst);
			first.RegisterInteraction(sharedFromSecond);
			second.RegisterInteraction(sharedFromFirst);
			second.RegisterInteraction(sharedFromSecond);
			second.RegisterInteraction(secondOnly);

			first.ShareVerifiedInteractions(second);
			first.Interactions.Verified([sharedFromFirst,]);
			second.Interactions.Verified([sharedFromSecond,]);

			await That(first.Interactions.GetUnverifiedInteractions()).IsEmpty();
			await That(second.Interactions.GetUnverifiedInteractions()).IsEqualTo([secondOnly,]);
		}

		[Test]
		public async Task WithCustomInteractions_ShouldBeIgnored()
		{
			MockRegistry first = new(MockBehavior.Default, new MockInteractions(0));
			MockRegistry second = new(MockBehavior.Default, new TryGetRecordsTests.CustomInteractions());
			MethodInvocation interaction = new("foo");
			first.RegisterInteraction(interaction);

			void Act()
			{
				first.ShareVerifiedInteractions(second);
				first.Interactions.Verified([interaction,]);
			}

			await That(Act).DoesNotThrow();
			await That(first.Interactions.GetUnverifiedInteractions()).IsEmpty();
		}
	}

	public sealed class TrackCallOrderTests
	{
		[Test]
		public async Task WithCustomInteractions_ShouldThrowMockException()
		{
			StringKeyedPropertyTests.IPropertyService sut = StringKeyedPropertyTests.IPropertyService.CreateMock();
			StringKeyedPropertyTests.IPropertyService other = StringKeyedPropertyTests.IPropertyService.CreateMock();
			MockRegistry registry = new(MockBehavior.Default, new TryGetRecordsTests.CustomInteractions());

			void Act()
			{
				registry.TrackCallOrder((IMock)sut, (IMock)other, []);
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The call order of the * mock cannot be tracked, because it records its interactions in a *CustomInteractions.").AsWildcard();
		}
	}

	public sealed class TryGetRecordsTests
	{
		[Test]
		public async Task VerifyMethod_WithCustomInteractions_ShouldNotThrow()
		{
			// Pins the `Interactions is MockInteractions` type-pattern guard at the top of
			// TryGetRecords. With a non-fast IMockInteractions implementation, the fast-path branch
			// must short-circuit and the verification must succeed via the slow path. (Lives in the
			// internal test project because the custom IMockInteractions implementation needs to
			// satisfy the internal `Verified` contract.)
			CustomInteractions store = new();
			MockRegistry registry = new(MockBehavior.Default, store);

			void Act()
			{
				registry.VerifyMethod(new object(), 0, "Foo", () => "Foo()").Never();
			}

			await That(Act).DoesNotThrow();
		}

		internal sealed class CustomInteractions : IMockInteractions
		{
			private readonly List<IInteraction> _items = new();

			public bool SkipInteractionRecording => false;

			public int Count => _items.Count;

			public event EventHandler? InteractionAdded
			{
				add { }
				remove { }
			}

			public event EventHandler? OnClearing
			{
				add { }
				remove { }
			}

			public TInteraction RegisterInteraction<TInteraction>(TInteraction interaction)
				where TInteraction : IInteraction
			{
				_items.Add(interaction);
				return interaction;
			}

			public IReadOnlyCollection<IInteraction> GetUnverifiedInteractions()
				=> _items;

			void IMockInteractions.Verified(IEnumerable<IInteraction> interactions) { }

			public void Clear() => _items.Clear();

			public IEnumerator<IInteraction> GetEnumerator() => _items.GetEnumerator();

			IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();
		}
	}

	public sealed class GetIndexerSetupSnapshotBoundaryTests
	{
		[Test]
		public async Task WithMemberIdEqualToTheTableLength_ShouldReturnNullWithoutThrowing()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			IndexerSetup<string, int> setup = new(registry, (IParameterMatch<int>)It.IsAny<int>());
			registry.SetupIndexer(0, setup);

			IndexerSetup[]? result = registry.GetIndexerSetupSnapshot(1);

			await That(result).IsNull();
		}
	}

	public sealed class GetPropertySnapshotNullSlotTests
	{
		[Test]
		public async Task ShouldReturnTheDefaultValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> snapshotAtFive = new(registry, "P5");
			snapshotAtFive.InitializeWith(50);
			registry.SetupProperty(5, snapshotAtFive);

			int result = registry.GetProperty(2, new PropertyGetterAccess("P"), _ => 7);

			await That(result).IsEqualTo(7)
				.Because(
					"the snapshot table is long enough for the queried memberId but holds null there, so the `if (snapshot is not null)` guard inside ResolveProperty must skip the body instead of dereferencing it");
		}
	}

	public sealed class SetPropertyScenarioRoutingTests
	{
		[Test]
		public async Task ShouldWriteToTheActiveScenarioSetup()
		{
			// Pins the `string.IsNullOrEmpty(Scenario)` scenario guard around the int-keyed
			// snapshot lookup in SetProperty. Negation, `Scenario != null`, and
			// `Scenario != ""` mutations all flip whether the hot path runs when a scenario
			// is active, and would write to the wrong (default-scope) PropertySetup. Verified
			// by reading the value back through GetProperty (which routes to the scenario
			// setup via its cold path) and asserting the new value made it.
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> defaultSetup = new(registry, "P");
			defaultSetup.InitializeWith(100);
			registry.SetupProperty(2, defaultSetup);

			PropertySetup<int> scenarioSetup = new(registry, "P");
			scenarioSetup.InitializeWith(999);
			registry.SetupProperty(2, "myScenario", scenarioSetup);

			registry.TransitionTo("myScenario");
			registry.SetProperty(2, 3, "P", 42);

			int result = registry.GetProperty(2, new PropertyGetterAccess("P"), _ => -1);

			await That(result).IsEqualTo(42);
		}
	}

	public sealed class SetPropertySnapshotInTableOnlyTests
	{
		[Test]
		public async Task ShouldUseTheSnapshotSetup()
		{
			// Pins the `matchingSetup = table[memberId];` assignment inside SetProperty's
			// hot-path block. With the block emptied, matchingSetup stays null and the cold
			// path runs ResolvePropertySetup, which only consults Setup.Properties. Force the
			// snapshot into the int-keyed table without registering it in Setup.Properties via
			// reflection, then prove the hot path was used: ThrowWhenNotSetup behavior makes
			// the cold path throw, so the test passing means we stayed on the hot path.
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();
			MockRegistry registry = new(behavior, new MockInteractions(0, behavior.SkipInteractionRecording));

			PropertySetup<int> snapshot = new(registry, "P");
			snapshot.InitializeWith(0);

			PropertySetup?[] table = new PropertySetup?[6];
			table[5] = snapshot;
			typeof(MockRegistry).GetField(
					"_propertySetupsByMemberId", BindingFlags.NonPublic | BindingFlags.Instance)!
				.SetValue(registry, table);

			void Act()
			{
				registry.SetProperty(5, 6, "P", 42);
			}

			await That(Act).DoesNotThrow();
		}
	}

	public sealed class GetPropertyInteractionRecordingTests
	{
		[Test]
		public async Task WithSharedAccessSingletonAndMatchingRecords_ShouldAppendToTheBuffer()
		{
			MockInteractions store = new(1);
			PropertyGetterAccess access = new("P");
			PropertyGetterRecords buffer = new(store, 0);
			MockRegistry registry = new(MockBehavior.Default, store);

			int result = registry.GetProperty(0, access, _ => 7);

			await That(buffer.Count).IsEqualTo(1);
			await That(result).IsEqualTo(7);
		}

		[Test]
		public async Task WithSharedAccessSingletonAndNoMatchingBuffer_ShouldRegisterTheSingleton()
		{
			MockInteractions store = new(0);
			MockRegistry registry = new(MockBehavior.Default, store);
			PropertyGetterAccess access = new("P");

			registry.GetProperty(0, access, _ => 7);

			IInteraction recorded = registry.Interactions.Single();
			await That(recorded).IsSameAs(access);
		}

		[Test]
		public async Task WithMatchingRecords_ShouldAppendToTheBuffer()
		{
			MockInteractions store = new(1);
			PropertyGetterAccess access = new("P");
			PropertyGetterRecords buffer = new(store, 0);
			MockRegistry registry = new(MockBehavior.Default, store);

			int result = registry.GetProperty(0, access, _ => 7);

			await That(buffer.Count).IsEqualTo(1);
			await That(result).IsEqualTo(7);
		}

		[Test]
		public async Task WithMemberIdEqualToTheMemberCount_ShouldReturnTheDefaultAndRecordTheAccess()
		{
			MockInteractions store = new(1);
			MockRegistry registry = new(MockBehavior.Default, store);

			int result = registry.GetProperty(1, new PropertyGetterAccess("P"), _ => 7);

			await That(result).IsEqualTo(7);
			await That(registry.Interactions.Count).IsEqualTo(1);
		}

		[Test]
		public async Task WithMemberIdEqualToTheTableLength_ShouldReturnTheDefaultValue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> snapshot = new(registry, "P");
			snapshot.InitializeWith(42);
			registry.SetupProperty(0, snapshot);

			int result = registry.GetProperty(1, new PropertyGetterAccess("Q"), _ => 7);

			await That(result).IsEqualTo(7);
		}

		[Test]
		public async Task WhenBehaviorSkipsInteractionRecording_ShouldNotRecord()
		{
			MockBehavior behavior = MockBehavior.Default.SkippingInteractionRecording();
			MockInteractions store = new(1, behavior.SkipInteractionRecording);
			PropertyGetterAccess access = new("P");
			PropertyGetterRecords buffer = new(store, 0);
			MockRegistry registry = new(behavior, store);

			registry.GetProperty(0, access, _ => 7);

			await That(buffer.Count).IsEqualTo(0);
			await That(registry.Interactions.Count).IsEqualTo(0);
		}

		[Test]
		public async Task WithoutMatchingBuffer_ShouldRecordAPropertyGetterAccess()
		{
			MockInteractions store = new(0);
			MockRegistry registry = new(MockBehavior.Default, store);

			registry.GetProperty(0, new PropertyGetterAccess("P"), _ => 7);

			IInteraction recorded = registry.Interactions.Single();
			await That(recorded).IsExactly<PropertyGetterAccess>()
				.Whose(x => x.Name, x => x.IsEqualTo("P"));
		}
	}

	public sealed class SetPropertyMemberIdTests
	{
		[Test]
		public async Task WithSetupSkippingTheBaseClass_ShouldReturnTrue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> setup = new(registry, "P");
			setup.InitializeWith(0);
			((IPropertySetup<int>)setup).SkippingBaseClass();
			registry.SetupProperty(setup);

			bool skipBase = registry.SetProperty(7, "P", 42);

			await That(skipBase).IsTrue();
		}

		[Test]
		public async Task WithMemberIdEqualToTheMemberCount_ShouldRecordAPropertySetterAccess()
		{
			MockInteractions store = new(1);
			MockRegistry registry = new(MockBehavior.Default, store);
			PropertySetup<int> setup = new(registry, "P");
			setup.InitializeWith(0);
			registry.SetupProperty(setup);

			registry.SetProperty(1, "P", 42);

			IInteraction recorded = registry.Interactions.Single();
			await That(recorded).IsExactly<PropertySetterAccess<int>>();
		}

		[Test]
		public async Task ShouldStoreTheValueInTheSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> setup = new(registry, "P");
			setup.InitializeWith(0);
			registry.SetupProperty(setup);

			registry.SetProperty(7, "P", 42);

			int after = registry.GetProperty("P", () => -1, null);
			await That(after).IsEqualTo(42);
		}

		[Test]
		public async Task SetPropertyByName_WithSetupSkippingTheBaseClass_ShouldReturnTrue()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> setup = new(registry, "P");
			setup.InitializeWith(0);
			((IPropertySetup<int>)setup).SkippingBaseClass();
			registry.SetupProperty(setup);

			bool skipBase = registry.SetProperty("P", 42);

			await That(skipBase).IsTrue();
		}
	}

	public sealed class SetPropertyTableBoundaryTests
	{
		[Test]
		public async Task ShouldReturnFalse()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			PropertySetup<int> snapshot = new(registry, "P");
			snapshot.InitializeWith(0);
			registry.SetupProperty(0, snapshot);

			bool skipBase = registry.SetProperty(1, 2, "P", 42);

			await That(skipBase).IsFalse();
		}
	}

	public sealed class AddRemoveEventErrorMessageTests
	{
		[Test]
		public async Task AddEvent_WithMemberIdAndNullMethod_ShouldThrowSubscriptionMessage()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			void Act()
			{
				registry.AddEvent(0, "OnFoo", this, null);
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The method of an event subscription may not be null.");
		}

		[Test]
		public async Task AddEvent_WithStringNameAndNullMethod_ShouldThrowSubscriptionMessage()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			void Act()
			{
				registry.AddEvent("OnFoo", this, null);
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The method of an event subscription may not be null.");
		}

		[Test]
		public async Task RemoveEvent_WithMemberIdAndNullMethod_ShouldThrowUnsubscriptionMessage()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			void Act()
			{
				registry.RemoveEvent(0, "OnFoo", this, null);
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The method of an event unsubscription may not be null.");
		}

		[Test]
		public async Task RemoveEvent_WithStringNameAndNullMethod_ShouldThrowUnsubscriptionMessage()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			void Act()
			{
				registry.RemoveEvent("OnFoo", this, null);
			}

			await That(Act).Throws<MockException>()
				.WithMessage("The method of an event unsubscription may not be null.");
		}
	}

	public sealed class EventScenarioRoutingTests
	{
		[Test]
		public async Task AddEvent_WithMemberId_ShouldUseTheScenarioSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			EventSetup defaultSetup = new(registry, "OnFoo");
			registry.SetupEvent(7, defaultSetup);

			int scenarioCallbackCount = 0;
			EventSetup scenarioSetup = new(registry, "OnFoo");
			scenarioSetup.OnSubscribed.Do(() => scenarioCallbackCount++);
			registry.SetupEvent(7, "myScenario", scenarioSetup);

			registry.TransitionTo("myScenario");
			registry.AddEvent(7, "OnFoo", this, GetMethodInfo());

			await That(scenarioCallbackCount).IsEqualTo(1);
		}

		[Test]
		public async Task RemoveEvent_WithMemberId_ShouldUseTheScenarioSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			EventSetup defaultSetup = new(registry, "OnFoo");
			registry.SetupEvent(7, defaultSetup);

			int scenarioCallbackCount = 0;
			EventSetup scenarioSetup = new(registry, "OnFoo");
			scenarioSetup.OnUnsubscribed.Do(() => scenarioCallbackCount++);
			registry.SetupEvent(7, "myScenario", scenarioSetup);

			registry.TransitionTo("myScenario");
			registry.RemoveEvent(7, "OnFoo", this, GetMethodInfo());

			await That(scenarioCallbackCount).IsEqualTo(1);
		}
	}
}

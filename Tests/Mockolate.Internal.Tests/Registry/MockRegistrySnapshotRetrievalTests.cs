using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mockolate.Interactions;
using Mockolate.Internal.Tests.TestHelpers;
using Mockolate.Setup;

namespace Mockolate.Internal.Tests.Registry;

public sealed partial class MockRegistrySnapshotRetrievalTests
{
	private static MethodInfo GetMethodInfo()
		=> typeof(MockRegistrySnapshotRetrievalTests).GetMethod(nameof(GetMethodInfo),
			BindingFlags.Static | BindingFlags.NonPublic)!;

	public sealed class GetMethodSetupsTests
	{
		[Test]
		public async Task WithActiveScenarioAndScopedSetup_ShouldYieldTheScopedSetupsBeforeTheSnapshot()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup snapshotSetup = new();
			FakeMethodSetup scopedSetup = new();
			registry.SetupMethod(2, snapshotSetup);
			registry.Setup.GetOrCreateScenario("a").Methods.Add(scopedSetup);

			registry.TransitionTo("a");

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo").ToList();

			await That(setups).HasCount(2);
			await That(setups[0]).IsSameAs(scopedSetup);
			await That(setups[1]).IsSameAs(snapshotSetup);
		}

		[Test]
		public async Task WithActiveScenarioWithoutScopedSetups_ShouldFallBackToTheSnapshot()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup snapshotSetup = new();

			registry.SetupMethod(2, snapshotSetup);
			registry.TransitionTo("never-registered");

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo").ToList();

			await That(setups).HasCount(1);
			await That(setups[0]).IsSameAs(snapshotSetup);
		}

		[Test]
		public async Task WithSnapshotAndGlobalDictSetups_ShouldYieldTheSnapshotBeforeTheGlobalDict()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup snapshotSetup = new();
			FakeMethodSetup globalDictSetup = new();

			registry.SetupMethod(2, snapshotSetup);
			registry.Setup.Methods.Add(globalDictSetup);

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo").ToList();

			await That(setups).HasCount(2);
			await That(setups[0]).IsSameAs(snapshotSetup);
			await That(setups[1]).IsSameAs(globalDictSetup);
		}

		[Test]
		public async Task WithAlternativeName_ShouldYieldSetupsOfBothNames()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup fooSetup = new("foo");
			FakeMethodSetup barSetup = new("bar");
			registry.SetupMethod(1, fooSetup);
			registry.SetupMethod(2, barSetup);
			registry.SetupMethod(3, new FakeMethodSetup("baz"));

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo", "bar").ToList();

			await That(setups).IsEqualTo([fooSetup, barSetup,]).InAnyOrder();
		}

		[Test]
		public async Task WithAlternativeNameAndOnlyGlobalDictSetups_ShouldYieldSetupsOfBothNames()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup fooSetup = new("foo");
			FakeMethodSetup barSetup = new("bar");
			registry.Setup.Methods.Add(fooSetup);
			registry.Setup.Methods.Add(barSetup);
			registry.Setup.Methods.Add(new FakeMethodSetup("baz"));

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo", "bar").ToList();

			await That(setups).IsEqualTo([fooSetup, barSetup,]).InAnyOrder();
		}

		[Test]
		public async Task WithAlternativeNameAndActiveScenario_ShouldYieldScopedSetupsOfBothNamesFirst()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup globalSetup = new("foo");
			FakeMethodSetup scopedSetup = new("bar");
			registry.SetupMethod(1, globalSetup);
			registry.Setup.GetOrCreateScenario("a").Methods.Add(scopedSetup);
			registry.Setup.GetOrCreateScenario("a").Methods.Add(new FakeMethodSetup("baz"));
			registry.TransitionTo("a");

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo", "bar").ToList();

			await That(setups).IsEqualTo([scopedSetup, globalSetup,]);
		}

		[Test]
		public async Task WithMemberId_ShouldYieldItsBucketBeforeOtherBuckets()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup otherSetup = new("foo");
			FakeMethodSetup olderSetup = new("foo");
			FakeMethodSetup newerSetup = new("bar");
			registry.SetupMethod(1, otherSetup);
			registry.SetupMethod(2, olderSetup);
			registry.SetupMethod(2, newerSetup);
			registry.SetupMethod(3, new FakeMethodSetup("baz"));

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>(2, "foo", "bar").ToList();

			await That(setups).IsEqualTo([newerSetup, olderSetup, otherSetup,]);
		}

		[Test]
		public async Task WithMemberIdAndActiveScenario_ShouldYieldScopedSetupsThenItsBucketThenOtherBuckets()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup otherSetup = new("foo");
			FakeMethodSetup memberSetup = new("foo");
			FakeMethodSetup scopedSetup = new("foo");
			registry.SetupMethod(1, otherSetup);
			registry.SetupMethod(2, memberSetup);
			registry.Setup.GetOrCreateScenario("a").Methods.Add(scopedSetup);
			registry.TransitionTo("a");

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>(2, "foo", null).ToList();

			await That(setups).IsEqualTo([scopedSetup, memberSetup, otherSetup,]);
		}

		[Test]
		public async Task WithMemberIdOutsideTheSnapshot_ShouldYieldTheOtherBuckets()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup setup = new("foo");
			registry.SetupMethod(1, setup);

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>(1000, "foo", null).ToList();

			await That(setups).IsEqualTo([setup,]);
		}

		[Test]
		public async Task WithMemberIdAndNoSnapshot_ShouldYieldTheGlobalDictSetups()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup setup = new("foo");
			registry.Setup.Methods.Add(setup);

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>(2, "foo", null).ToList();

			await That(setups).IsEqualTo([setup,]);
		}

		[Test]
		public async Task WithSnapshotSetupOnly_ShouldYieldTheSnapshotSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup setup = new();

			registry.SetupMethod(2, setup);

			List<MethodSetup> setups = registry.GetMethodSetups<MethodSetup>("foo").ToList();

			await That(setups).HasCount(1);
			await That(setups[0]).IsSameAs(setup);
		}
	}

	public sealed class GetFallbackMethodSetupsTests
	{
		[Test]
		public async Task WithActiveScenario_ShouldIgnoreScenarioSetups()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.Setup.GetOrCreateScenario("a").Methods.Add(new FakeMethodSetup());
			registry.TransitionTo("a");

			IEnumerable<MethodSetup>? setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo");

			await That(setups).IsNull()
				.Because("generated dispatch calls GetMethodSetups instead while a scenario is active");
		}

		[Test]
		public async Task WithGlobalDictSetup_ShouldYieldOnlyGlobalDictSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup snapshotSetup = new();
			FakeMethodSetup globalDictSetup = new();
			registry.SetupMethod(2, snapshotSetup);
			registry.Setup.Methods.Add(globalDictSetup);

			List<MethodSetup> setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo")!.ToList();

			await That(setups).HasCount(1);
			await That(setups[0]).IsSameAs(globalDictSetup);
		}

		[Test]
		public async Task WithoutSetups_ShouldBeNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));

			IEnumerable<MethodSetup>? setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo");

			await That(setups).IsNull();
		}

		[Test]
		public async Task WithSameNameInOtherBuckets_ShouldYieldOtherBucketsThenGlobalDict()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup firstBucketSetup = new();
			FakeMethodSetup thirdBucketSetup = new();
			FakeMethodSetup globalDictSetup = new();
			registry.SetupMethod(1, firstBucketSetup);
			registry.SetupMethod(2, new FakeMethodSetup());
			registry.SetupMethod(3, thirdBucketSetup);
			registry.Setup.Methods.Add(globalDictSetup);

			List<MethodSetup> setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo")!.ToList();

			await That(setups).HasCount(3);
			await That(setups[0]).IsSameAs(firstBucketSetup);
			await That(setups[1]).IsSameAs(thirdBucketSetup);
			await That(setups[2]).IsSameAs(globalDictSetup);
		}

		[Test]
		public async Task WithAlternativeNameInOtherBucket_ShouldYieldIt()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup alternativeSetup = new("bar");
			registry.SetupMethod(1, alternativeSetup);
			registry.SetupMethod(2, new FakeMethodSetup());

			List<MethodSetup> setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo", "bar")!.ToList();

			await That(setups).IsEqualTo([alternativeSetup,]);
		}

		[Test]
		public async Task WithOtherNameInOtherBucket_ShouldBeNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.SetupMethod(1, new FakeMethodSetup("bar"));
			registry.SetupMethod(2, new FakeMethodSetup());

			IEnumerable<MethodSetup>? setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo");

			await That(setups).IsNull();
		}

		[Test]
		public async Task WithOtherSetupTypeInOtherBucket_ShouldBeNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.SetupMethod(1, new FakeMethodSetup());

			IEnumerable<VoidMethodSetup>? setups = registry.GetFallbackMethodSetups<VoidMethodSetup>(2, "foo");

			await That(setups).IsNull();
		}

		[Test]
		public async Task WithOnlyOwnBucket_ShouldBeNull()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			registry.SetupMethod(2, new FakeMethodSetup());

			IEnumerable<MethodSetup>? setups = registry.GetFallbackMethodSetups<MethodSetup>(2, "foo");

			await That(setups).IsNull();
		}
	}

	public sealed class GetIndexerSetupTests
	{
		[Test]
		public async Task ByAccess_WithActiveScenario_WhenTheScopedSetupDoesNotMatch_ShouldFallBackToTheSnapshot()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup snapshotSetup = new(true);
			FakeIndexerSetup scopedNonMatching = new(false);
			registry.SetupIndexer(0, snapshotSetup);
			registry.Setup.GetOrCreateScenario("a").Indexers.Add(scopedNonMatching);

			registry.TransitionTo("a");

			IndexerSetup? result = registry.GetIndexerSetup<IndexerSetup>(new IndexerGetterAccess<int>(1));

			await That(result).IsSameAs(snapshotSetup);
		}

		[Test]
		public async Task ByAccess_WithSnapshotSetupOnly_ShouldReturnTheSnapshotSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup setup = new(true);

			registry.SetupIndexer(0, setup);

			IndexerSetup? result = registry.GetIndexerSetup<IndexerSetup>(new IndexerGetterAccess<int>(1));

			await That(result).IsSameAs(setup);
		}

		[Test]
		public async Task ByPredicate_WithActiveScenario_WhenThePredicateRejectsTheScopedSetup_ShouldFallBackToTheSnapshot()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup snapshotSetup = new(true);
			FakeIndexerSetup scopedSetup = new(true);
			registry.SetupIndexer(0, snapshotSetup);
			registry.Setup.GetOrCreateScenario("a").Indexers.Add(scopedSetup);

			registry.TransitionTo("a");

			IndexerSetup? result = registry.GetIndexerSetup<IndexerSetup>(s => ReferenceEquals(s, snapshotSetup));

			await That(result).IsSameAs(snapshotSetup);
		}

		[Test]
		public async Task ByPredicate_WithSnapshotSetupOnly_ShouldReturnTheSnapshotSetup()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup setup = new(true);

			registry.SetupIndexer(0, setup);

			IndexerSetup? result = registry.GetIndexerSetup<IndexerSetup>(_ => true);

			await That(result).IsSameAs(setup);
		}
	}

	public sealed class RemoveEventSnapshotByNameTests
	{
		[Test]
		public async Task WhenUnsubscribeMemberIdDiffersFromSubscribe_ShouldInvokeTheUnsubscribedCallback()
		{
			// The source generator mints separate subscribe and unsubscribe member ids and registers the
			// event setup under the subscribe id only. The unsubscribe path therefore always misses the
			// snapshot lookup-by-id and must fall through to the name-based snapshot scan inside
			// EnumerateDefaultScopeEventSetupsByName for unsubscribed callbacks to fire.
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			int unsubscribedCount = 0;
			EventSetup setup = new(registry, "OnFoo");
			setup.OnUnsubscribed.Do(() => unsubscribedCount++);

			const int subscribeMemberId = 5;
			const int unsubscribeMemberId = 6;
			registry.SetupEvent(subscribeMemberId, setup);

			registry.RemoveEvent(unsubscribeMemberId, "OnFoo", this, GetMethodInfo());

			await That(unsubscribedCount).IsEqualTo(1);
		}
	}

	public sealed class GetUnusedSetupsTests
	{
		[Test]
		public async Task WithIndexerSnapshotSetup_WhenNoInteractionMatches_ShouldIncludeIt()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeIndexerSetup setup = new(false);

			registry.SetupIndexer(2, setup);

			IReadOnlyCollection<ISetup> unused = registry.GetUnusedSetups(registry.Interactions);

			await That(unused).Contains(setup);
		}

		[Test]
		public async Task WithMethodSnapshotSetup_WhenNoInteractionMatches_ShouldIncludeIt()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup setup = new();

			registry.SetupMethod(2, setup);

			IReadOnlyCollection<ISetup> unused = registry.GetUnusedSetups(registry.Interactions);

			await That(unused).Contains(setup);
		}

		[Test]
		public async Task WithMethodSnapshotSetupForSeveralMembers_ShouldIncludeItOnce()
		{
			MockRegistry registry = new(MockBehavior.Default, new MockInteractions(0));
			FakeMethodSetup setup = new();

			registry.SetupMethod(1, setup);
			registry.SetupMethod(2, setup);

			IReadOnlyCollection<ISetup> unused = registry.GetUnusedSetups(registry.Interactions);

			await That(unused).IsEqualTo([setup,])
				.Because("a setup for any type argument is registered for every overload whose calls it matches");
		}
	}
}

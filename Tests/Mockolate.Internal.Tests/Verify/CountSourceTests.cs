using System.Reflection;
using Mockolate.Interactions;
using Mockolate.Parameters;
using Mockolate.Verify;

namespace Mockolate.Internal.Tests.Verify;

public sealed partial class CountSourceTests
{
	[Test]
	public async Task Event_WithSubscriptions_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		EventRecords buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		MethodInfo m = typeof(CountSourceTests).GetMethod(
			nameof(Event_WithSubscriptions_ShouldCountMatchingInteractions))!;
		buffer.AppendSubscription("OnFoo", null, m);
		buffer.AppendSubscription("OnFoo", null, m);

		await That(() => registry.SubscribedToTyped(new object(), 0, "OnFoo").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task Event_WithUnsubscriptions_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		EventRecords buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		MethodInfo m = typeof(CountSourceTests).GetMethod(
			nameof(Event_WithUnsubscriptions_ShouldCountMatchingInteractions))!;
		buffer.AppendUnsubscription("OnFoo", null, m);
		buffer.AppendUnsubscription("OnFoo", null, m);
		buffer.AppendUnsubscription("OnFoo", null, m);

		await That(() => registry.UnsubscribedFromTyped(new object(), 0, "OnFoo").Exactly(3)).DoesNotThrow();
	}

	[Test]
	public async Task IndexerGetter1_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerGetterRecords<int> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5);
		buffer.Append(6);
		buffer.Append(5);

		await That(() => registry.IndexerGotTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5), () => "(5)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerGetter2_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerGetterRecords<int, string> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "a");
		buffer.Append(6, "b");
		buffer.Append(5, "a");

		await That(() => registry.IndexerGotTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("a"),
			() => "(5, a)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerGetter3_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerGetterRecords<int, string, bool> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "a", true);
		buffer.Append(6, "b", false);
		buffer.Append(5, "a", true);

		await That(() => registry.IndexerGotTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<bool>)It.Is(true),
			() => "(5, a, true)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerGetter4_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerGetterRecords<int, string, bool, double> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "a", true, 1.5);
		buffer.Append(6, "b", false, 2.5);
		buffer.Append(5, "a", true, 1.5);

		await That(() => registry.IndexerGotTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<bool>)It.Is(true),
			(IParameterMatch<double>)It.Is(1.5),
			() => "(5, a, true, 1.5)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerSetter1_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerSetterRecords<int, string> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "v");
		buffer.Append(6, "w");
		buffer.Append(5, "v");

		await That(() => registry.IndexerSetTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("v"),
			() => "(5)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerSetter2_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerSetterRecords<int, string, double> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "a", 1.5);
		buffer.Append(6, "b", 2.5);
		buffer.Append(5, "a", 1.5);

		await That(() => registry.IndexerSetTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<double>)It.Is(1.5),
			() => "(5, a)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerSetter3_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerSetterRecords<int, string, bool, double> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "a", true, 1.5);
		buffer.Append(6, "b", false, 2.5);
		buffer.Append(5, "a", true, 1.5);

		await That(() => registry.IndexerSetTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<bool>)It.Is(true),
			(IParameterMatch<double>)It.Is(1.5),
			() => "(5, a, true)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task IndexerSetter4_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		IndexerSetterRecords<int, string, bool, double, long> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append(5, "a", true, 1.5, 100L);
		buffer.Append(6, "b", false, 2.5, 200L);
		buffer.Append(5, "a", true, 1.5, 100L);

		await That(() => registry.IndexerSetTyped(new object(), 0,
			(IParameterMatch<int>)It.Is(5),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<bool>)It.Is(true),
			(IParameterMatch<double>)It.Is(1.5),
			(IParameterMatch<long>)It.Is(100L),
			() => "(5, a, true, 1.5)").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task Method0_ShouldCountMatchingAndAllInteractions()
	{
		MockInteractions store = new(1);
		MethodRecords buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append("Foo");
		buffer.Append("Foo");
		buffer.Append("Foo");

		await That(() => registry.VerifyMethod(new object(), 0, "Foo", () => "Foo()").Exactly(3)).DoesNotThrow();
		await That(() => registry.VerifyMethod(new object(), 0, "Foo", () => "Foo()").AnyParameters().Exactly(3))
			.DoesNotThrow();
	}

	[Test]
	public async Task Method1_ShouldCountMatchingAndAllInteractions()
	{
		MockInteractions store = new(1);
		MethodRecords<int> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append("Foo", 1);
		buffer.Append("Foo", 2);

		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(1), () => "Foo(1)").Once()).DoesNotThrow();
		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(99), () => "Foo(99)").AnyParameters().Exactly(2)).DoesNotThrow();
	}

	[Test]
	public async Task Method2_ShouldCountMatchingAndAllInteractions()
	{
		MockInteractions store = new(1);
		MethodRecords<int, string> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append("Foo", 1, "a");
		buffer.Append("Foo", 2, "b");

		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(1),
			(IParameterMatch<string>)It.Is<string>("a"), () => "Foo(1, a)").Once()).DoesNotThrow();
		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(99),
			(IParameterMatch<string>)It.Is<string>("z"), () => "Foo(99, z)").AnyParameters().Exactly(2))
			.DoesNotThrow();
	}

	[Test]
	public async Task Method3_ShouldCountMatchingAndAllInteractions()
	{
		MockInteractions store = new(1);
		MethodRecords<int, string, bool> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append("Foo", 1, "a", true);
		buffer.Append("Foo", 2, "b", false);
		buffer.Append("Foo", 1, "a", true);

		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(1),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<bool>)It.Is(true),
			() => "Foo(1, a, true)").Twice()).DoesNotThrow();
		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(99),
			(IParameterMatch<string>)It.Is<string>("z"),
			(IParameterMatch<bool>)It.Is(false),
			() => "Foo(99, z, false)").AnyParameters().Exactly(3)).DoesNotThrow();
	}

	[Test]
	public async Task Method4_ShouldCountMatchingAndAllInteractions()
	{
		MockInteractions store = new(1);
		MethodRecords<int, string, bool, double> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append("Foo", 1, "a", true, 1.5);
		buffer.Append("Foo", 2, "b", false, 2.5);

		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(1),
			(IParameterMatch<string>)It.Is<string>("a"),
			(IParameterMatch<bool>)It.Is(true),
			(IParameterMatch<double>)It.Is(1.5),
			() => "Foo(1, a, true, 1.5)").Once()).DoesNotThrow();
		await That(() => registry.VerifyMethod(new object(), 0, "Foo",
			(IParameterMatch<int>)It.Is(99),
			(IParameterMatch<string>)It.Is<string>("z"),
			(IParameterMatch<bool>)It.Is(false),
			(IParameterMatch<double>)It.Is(0.0),
			() => "Foo(99, z, false, 0.0)").AnyParameters().Exactly(2)).DoesNotThrow();
	}

	[Test]
	public async Task PropertyGetter_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		PropertyGetterRecords buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append();
		buffer.Append();

		await That(() => registry.VerifyPropertyTyped(new object(), 0, "P").Twice()).DoesNotThrow();
	}

	[Test]
	public async Task PropertySetter_ShouldCountMatchingInteractions()
	{
		MockInteractions store = new(1);
		PropertySetterRecords<int> buffer = new(store, 0);
		MockRegistry registry = new(MockBehavior.Default, store);

		buffer.Append("P", 1);
		buffer.Append("P", 2);
		buffer.Append("P", 1);

		await That(() => registry.VerifyPropertyTyped(new object(), 0, "P", (IParameterMatch<int>)It.Is(1)).Twice())
			.DoesNotThrow();
	}
}

using Mockolate.Internal.Tests.TestHelpers;
using Mockolate.Setup;

namespace Mockolate.Internal.Tests.Setup;

public sealed partial class MockSetupsTests
{
	public sealed class PropertiesTests
	{
		[Test]
		public async Task Add_WithDefaultAfterUserSetup_ShouldNotOverwriteUserSetup()
		{
			MockSetups.PropertySetups setups = new();
			FakePropertySetup userSetup = new("p");
			PropertySetup defaultSetup = new PropertySetup.Default<int>("p", 0);

			setups.Add(userSetup);
			setups.Add(defaultSetup);

			setups.TryGetValue("p", out PropertySetup? found);
			await That(found).IsSameAs(userSetup);
			await That(setups.Count).IsEqualTo(1);
		}

		[Test]
		public async Task Add_WithDefaultAfterDefault_ShouldKeepFirstDefaultEntry()
		{
			MockSetups.PropertySetups setups = new();
			PropertySetup firstDefault = new PropertySetup.Default<int>("p", 0);
			PropertySetup secondDefault = new PropertySetup.Default<int>("p", 0);

			setups.Add(firstDefault);
			PropertySetup registered = setups.Add(secondDefault);

			setups.TryGetValue("p", out PropertySetup? found);
			await That(found).IsSameAs(firstDefault)
				.Because("concurrent first reads of a property must all return the first default value");
			await That(registered).IsSameAs(firstDefault);
			await That(setups.Count).IsEqualTo(0);
		}

		[Test]
		public async Task Add_WithUserSetupAfterDefault_ShouldIncrementCountByOne()
		{
			MockSetups.PropertySetups setups = new();
			PropertySetup defaultSetup = new PropertySetup.Default<int>("p", 0);
			FakePropertySetup userSetup = new("p");

			setups.Add(defaultSetup);
			await That(setups.Count).IsEqualTo(0);

			setups.Add(userSetup);

			await That(setups.Count).IsEqualTo(1);
			setups.TryGetValue("p", out PropertySetup? found);
			await That(found).IsSameAs(userSetup);
		}

		[Test]
		public async Task Add_WithSameName_ShouldReplaceTheSetup()
		{
			MockSetups.PropertySetups setups = new();
			FakePropertySetup setup1 = new("foo");
			FakePropertySetup setup2 = new("foo");

			setups.Add(setup1);
			setups.Add(setup2);

			await That(setups.Count).IsEqualTo(1);

			setups.TryGetValue("foo", out PropertySetup? found);

			await That(found).IsEqualTo(setup2);
		}

		[Test]
		public async Task Add_WhenCalledInRepeatedParallelBatches_ShouldKeepOneSetupPerName()
		{
			MockSetups.PropertySetups setups = new();

			for (int r = 0; r < 10; r++)
			{
				Parallel.For(0, 100, i => setups.Add(new FakePropertySetup($"p{i}")));
			}

			await That(setups.Count).IsEqualTo(100);
		}

		[Test]
		public async Task Add_WithSameName_WhenCalledInParallel_ShouldKeepASingleSetup()
		{
			MockSetups.PropertySetups setups = new();
			Parallel.For(0, 200, _ => setups.Add(new FakePropertySetup("same")));

			await That(setups.Count).IsEqualTo(1);

			bool found = setups.TryGetValue("same", out PropertySetup? setup);

			await That(found).IsTrue();
			await That(setup).IsNotNull();
		}

		[Test]
		public async Task Add_WhenCalledInParallel_ShouldCountEverySetup()
		{
			MockSetups.PropertySetups setups = new();

			Parallel.For(0, 200, i => setups.Add(new FakePropertySetup($"p{i}")));

			await That(setups.Count).IsEqualTo(200);
		}

		[Test]
		public async Task TryGetValue_WhenNameIsUnknown_ShouldReturnFalse()
		{
			MockSetups.PropertySetups setups = new();

			bool result = setups.TryGetValue("bar", out PropertySetup? found);

			await That(result).IsFalse();
			await That(found).IsNull();
		}
	}
}

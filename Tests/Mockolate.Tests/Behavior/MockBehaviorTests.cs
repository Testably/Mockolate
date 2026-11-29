using Mockolate.TestHelpers;

namespace Mockolate.Tests.Behavior;

public sealed partial class MockBehaviorTests
{
	[Test]
	public async Task Default_ShouldNotSkipTheBaseClassOrThrowWhenNotSetup()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockBehavior behavior = ((IMock)sut).MockRegistry.Behavior;

		await That(behavior.SkipBaseClass).IsFalse();
		await That(behavior.ThrowWhenNotSetup).IsFalse();
		await That(behavior.DefaultValue).IsNotNull();
	}

	[Test]
	public async Task ShouldSupportCustomDefaultValueGenerator()
	{
		MockBehavior sut = new(new MyDefaultValueGenerator());

		await That(sut.SkipBaseClass).IsFalse();
		await That(sut.ThrowWhenNotSetup).IsFalse();
		await That(sut.DefaultValue.Generate("")).IsEqualTo("foo");
		await That(sut.DefaultValue.Generate(0)).IsEqualTo(0);
	}

	[Test]
	public async Task ShouldSupportWithSyntax()
	{
		MockBehavior sut = MockBehavior.Default with
		{
			SkipBaseClass = true,
			ThrowWhenNotSetup = true,
			SkipInteractionRecording = true,
		};

		await That(sut.SkipBaseClass).IsTrue();
		await That(sut.ThrowWhenNotSetup).IsTrue();
		await That(sut.SkipInteractionRecording).IsTrue();
	}

	[Test]
	public async Task WithDefaultValueGenerator_ShouldReplaceGenerator()
	{
		MockBehavior sut = MockBehavior.Default.WithDefaultValueGenerator(new MyDefaultValueGenerator());

		await That(sut.DefaultValue.Generate("")).IsEqualTo("foo");
		await That(sut.DefaultValue.Generate(0)).IsEqualTo(0);
	}

	[Test]
	public async Task WithDefaultValueGenerator_WhenCalledAfterWithDefaultValueFor_ShouldKeepFactories()
	{
		MockBehavior sut = MockBehavior.Default
			.WithDefaultValueFor(() => 42)
			.WithDefaultValueGenerator(new MyDefaultValueGenerator());

		await That(sut.DefaultValue.Generate("")).IsEqualTo("foo");
		await That(sut.DefaultValue.Generate(0)).IsEqualTo(42)
			.Because("replacing the generator must not drop the factories registered before");
	}

	[Test]
	public async Task WithDefaultValueGenerator_WhenCalledBeforeWithDefaultValueFor_ShouldUseFactoriesAndGenerator()
	{
		MockBehavior sut = MockBehavior.Default
			.WithDefaultValueGenerator(new MyDefaultValueGenerator())
			.WithDefaultValueFor(() => 42);

		await That(sut.DefaultValue.Generate("")).IsEqualTo("foo");
		await That(sut.DefaultValue.Generate(0)).IsEqualTo(42);
	}

	[Test]
	public async Task WithDefaultValueGenerator_ShouldNotChangeOriginalBehavior()
	{
		MockBehavior original = MockBehavior.Default.WithDefaultValueFor(() => 42);

		_ = original.WithDefaultValueGenerator(new MyDefaultValueGenerator());

		await That(original.DefaultValue.Generate("")).IsEqualTo("");
		await That(original.DefaultValue.Generate(0)).IsEqualTo(42);
	}

	[Test]
	public async Task ToString_WithDefaultBehavior_ShouldReturnDefault()
	{
		MockBehavior sut = MockBehavior.Default;

		string result = sut.ToString();

		await That(result).IsEqualTo("Default");
	}

	[Test]
	public async Task ToString_WithSkippingBaseClass_ShouldNameTheFlag()
	{
		MockBehavior sut = MockBehavior.Default.SkippingBaseClass();

		string result = sut.ToString();

		await That(result).IsEqualTo("SkippingBaseClass");
	}

	[Test]
	public async Task ToString_WithSkippingBaseClassAndThrowingWhenNotSetup_ShouldNameBothFlags()
	{
		MockBehavior sut = MockBehavior.Default with
		{
			SkipBaseClass = true,
			ThrowWhenNotSetup = true,
		};

		string result = sut.ToString();

		await That(result).IsEqualTo("ThrowingWhenNotSetup and SkippingBaseClass");
	}

	[Test]
	public async Task ToString_WithThrowingWhenNotSetup_ShouldNameTheFlag()
	{
		MockBehavior sut = MockBehavior.Default.ThrowingWhenNotSetup();

		string result = sut.ToString();

		await That(result).IsEqualTo("ThrowingWhenNotSetup");
	}

	[Test]
	public async Task ToString_WithInitializeAndConstructorParameters_ShouldCountTheRegistrations()
	{
		MockBehavior sut = MockBehavior.Default.SkippingBaseClass()
			.UseConstructorParametersFor<ChocolateShopBase>(1)
			.UseConstructorParametersFor<IChocolateDispenser>("foo", "bar")
			.Initialize<IChocolateDispenser>(_ => { });

		string result = sut.ToString();

		await That(result).IsEqualTo("SkippingBaseClass with 2 constructor parameter registrations with 1 setup registrations");
	}

	[Test]
	public async Task ToString_WithUseConstructorParametersFor_ShouldCountTheRegistrations()
	{
		MockBehavior sut = MockBehavior.Default
			.UseConstructorParametersFor<ChocolateShopBase>(1)
			.UseConstructorParametersFor<IChocolateDispenser>("foo", "bar");

		string result = sut.ToString();

		await That(result).IsEqualTo("Default with 2 constructor parameter registrations");
	}

	[Test]
	public async Task ToString_WithMultipleFlags_ShouldNameAllFlags()
	{
		MockBehavior behavior = MockBehavior.Default
			.ThrowingWhenNotSetup()
			.SkippingBaseClass()
			.SkippingInteractionRecording()
			.SkippingAutoMocking();

		string result = behavior.ToString();

		await That(result).Contains("ThrowingWhenNotSetup");
		await That(result).Contains("SkippingBaseClass");
		await That(result).Contains("SkippingInteractionRecording");
		await That(result).Contains("SkippingAutoMocking");
	}

	private sealed class MyDefaultValueGenerator : IDefaultValueGenerator
	{
		/// <inheritdoc cref="IDefaultValueGenerator.GenerateValue(Type, object?[])" />
		public object? GenerateValue(Type type, params object?[] parameters)
		{
			if (type == typeof(string))
			{
				return "foo";
			}

			return null;
		}
	}
}

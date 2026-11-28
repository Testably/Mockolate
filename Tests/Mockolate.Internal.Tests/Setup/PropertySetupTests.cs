using Mockolate.Exceptions;
using Mockolate.Interactions;
using Mockolate.Internal.Tests.TestHelpers;
using Mockolate.Setup;

namespace Mockolate.Internal.Tests.Setup;

public sealed partial class PropertySetupTests
{
	[Test]
	public async Task AutoInitializeWith_WhenAlreadyInitialized_ShouldNotOverwriteValue()
	{
		FakePropertySetup setup = new("p");
		IInteractivePropertySetup interactive = setup;

		interactive.InitializeWith(5);
		interactive.InitializeWith(10);

		int value = interactive.InvokeGetter(null, MockBehavior.Default, () => -1);
		await That(value).IsEqualTo(5);
	}

	[Test]
	public async Task DefaultInvokeGetter_WhenRequestedTypeDiffersFromBackingType_ShouldFallBackToGenerator()
	{
		PropertySetup.Default<int> setup = new("p", 0x40400000);
		IInteractivePropertySetup interactive = setup;

		float value = interactive.InvokeGetter(null, MockBehavior.Default, () => 99f);

		await That(value).IsEqualTo(99f)
			.Because(
				"the typeof-equality branch must fall through to the defaultValueGenerator; reinterpreting 0x40400000 via Unsafe.As<int, float> would yield 3.0f instead");
	}

	[Test]
	public async Task DefaultInvokeGetter_WhenRequestedTypeIsBoxedSuperType_ShouldReturnTheStoredValue()
	{
		PropertySetup.Default<int> setup = new("p", 42);
		IInteractivePropertySetup interactive = setup;

		object value = interactive.InvokeGetter<object>(null, MockBehavior.Default, () => 99);

		await That(value).IsEqualTo(42);
	}

	[Test]
	public async Task DefaultInvokeGetter_WithBehaviorBasedGenerator_WhenRequestedTypeIsBoxedSuperType_ShouldReturnTheStoredValue()
	{
		PropertySetup.Default<int> setup = new("p", 42);

		object value = setup.InvokeGetter<object>(MockBehavior.Default, _ => 99);

		await That(value).IsEqualTo(42);
	}

	[Test]
	public async Task DefaultInvokeGetter_WithBehaviorBasedGenerator_WhenStoredValueIsNullReference_ShouldReturnNull()
	{
		PropertySetup.Default<string> setup = new("p", null!);

		string value = setup.InvokeGetter<string>(MockBehavior.Default, _ => "fallback");

		await That(value).IsNull();
	}

	[Test]
	public async Task DefaultInvokeSetter_WhenValueIsNullAndUnderlyingTypeIsNullable_ShouldStoreDefault()
	{
		PropertySetup.Default<int?> setup = new("p", 5);
		IInteractivePropertySetup interactive = setup;

		interactive.InvokeSetter<object?>(null, null, MockBehavior.Default);

		int? value = interactive.InvokeGetter<int?>(null, MockBehavior.Default, () => 42);
		await That(value).IsNull();
	}

	[Test]
	public async Task DefaultInvokeSetter_WhenValueIsNullButUnderlyingTypeIsNonNullable_ShouldThrow()
	{
		PropertySetup.Default<int> setup = new("p", 5);
		IInteractivePropertySetup interactive = setup;

		void Act()
		{
			interactive.InvokeSetter<object?>(null, null, MockBehavior.Default);
		}

		await That(Act).Throws<MockException>()
			.WithMessage("*int*").AsWildcard();
	}

	[Test]
	public async Task DefaultInvokeSetter_WhenValueTypeMismatch_ShouldThrowWithFormattedMessage()
	{
		PropertySetup.Default<int> setup = new("p", 5);
		IInteractivePropertySetup interactive = setup;

		void Act()
		{
			interactive.InvokeSetter<string>(null, "string-value", MockBehavior.Default);
		}

		await That(Act).Throws<MockException>()
			.WithMessage("*'int'*'string'*").AsWildcard();
	}

	[Test]
	public async Task InvokeGetter_WithDifferentType_ShouldFallBackToDefaultValueGenerator()
	{
		MyPropertySetup<int> setup = new();

		string? result = setup.InvokeGetter<string?>(() => "fallback");

		await That(result).IsEqualTo("fallback");
	}

	[Test]
	public async Task InvokeSetter_WithDifferentType_ShouldThrowMockException()
	{
		MyPropertySetup<int> setup = new();

		void Act()
		{
			setup.InvokeSetter<string>("foo");
		}

		await That(Act).Throws<MockException>()
			.WithMessage("""
			             The property value only supports 'int', but is 'string'.
			             """);
	}

	[Test]
	public async Task PropertySetupInvokeGetter_WhenRequestedTypeIsBoxedSuperType_ShouldReturnTheStoredValue()
	{
		PropertySetup<int> setup = new(
			new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "p");
		setup.InitializeWith(42);
		IInteractivePropertySetup interactive = setup;

		object value = interactive.InvokeGetter<object>(null, MockBehavior.Default, () => 99);

		await That(value).IsEqualTo(42);
	}

	[Test]
	public async Task PropertySetupInvokeGetter_WhenStoredValueIsNullReference_ShouldReturnNull()
	{
		PropertySetup<string> setup = new(
			new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "p");
		IInteractivePropertySetup interactive = setup;

		string value = interactive.InvokeGetter<string>(null, MockBehavior.Default, () => "fallback");

		await That(value).IsNull();
	}

	[Test]
	public async Task PropertySetupInvokeGetter_WithBehaviorBasedGenerator_WhenRequestedTypeIsBoxedSuperType_ShouldReturnTheStoredValue()
	{
		PropertySetup<int> setup = new(
			new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "p");
		setup.InitializeWith(42);

		object value = setup.InvokeGetter<object>(MockBehavior.Default, _ => 99);

		await That(value).IsEqualTo(42);
	}

	[Test]
	public async Task ToString_ShouldReturnTypeAndName()
	{
		PropertySetup<int> setup = new(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "Foo");

		string result = setup.ToString();

		await That(result).IsEqualTo("int Foo");
	}

	[Test]
	public async Task UserInitializeWith_WhenCalledTwice_ShouldNotOverwriteValue()
	{
		FakePropertySetup setup = new("p");
		IPropertySetup<int> userFacing = setup;

		userFacing.InitializeWith(5);
		userFacing.InitializeWith(10);

		int value = ((IInteractivePropertySetup)setup).InvokeGetter(null, MockBehavior.Default, () => -1);
		await That(value).IsEqualTo(5);
	}

	private sealed class MyPropertySetup<T>()
		: PropertySetup<T>(new MockRegistry(MockBehavior.Default, new MockInteractions(0)), "My.Property")
	{
		public void InvokeSetter<TValue>(TValue value)
			=> InvokeSetter(value, MockBehavior.Default);

		public TResult InvokeGetter<TResult>()
			=> InvokeGetter<TResult>(MockBehavior.Default, () => default!);

		public TResult InvokeGetter<TResult>(Func<TResult> defaultValueGenerator)
			=> InvokeGetter(MockBehavior.Default, defaultValueGenerator);

		public void MyInitializeValue(object? value)
			=> InitializeValue(value);
	}
}

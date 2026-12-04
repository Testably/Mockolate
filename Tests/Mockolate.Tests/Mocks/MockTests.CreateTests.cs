using Mockolate.Exceptions;
using Mockolate.TestHelpers;
using Mockolate.Tests.GeneratorCoverage;
#if NET10_0_OR_GREATER
using System.Net.Http;
#endif

namespace Mockolate.Tests.Mocks;

public sealed partial class MockTests
{
	public sealed class CreateTests
	{
		[Test]
		public async Task WithDecimalDefaultParameter_WhenPassingTypedArguments_ShouldForwardTheGivenValue()
		{
			// This test exercises the generator's default-value emission end-to-end: if the
			// generator dropped the 'm' suffix ("decimal price = 19.95"), the generated source
			// would fail to compile, taking the whole test project down with it.
			ChocolateMachineWithDecimalDefault sut = ChocolateMachineWithDecimalDefault.CreateMock(42.50m);

			await That(sut.Price).IsEqualTo(42.50m);
		}

		[Test]
		public async Task WithDefaultValueParameter_WhenPassingTypedArguments_ShouldApplyTheDefault()
		{
			ChocolateMachineWithMultipleConstructors sut = ChocolateMachineWithMultipleConstructors.CreateMock(42);

			await That(sut.Text).IsEqualTo("default");
			await That(sut.Number).IsEqualTo(42);
		}

		[Test]
		public async Task WithSeveralConstructors_WhenPassingTypedArguments_ShouldCallTheMatchingConstructor()
		{
			ChocolateMachineWithMultipleConstructors sutFromString =
				ChocolateMachineWithMultipleConstructors.CreateMock("foo");
			ChocolateMachineWithMultipleConstructors sutFromIntAndString =
				ChocolateMachineWithMultipleConstructors.CreateMock(42, "bar");

			await That(sutFromString.Text).IsEqualTo("foo");
			await That(sutFromString.Number).IsEqualTo(0);
			await That(sutFromIntAndString.Text).IsEqualTo("bar");
			await That(sutFromIntAndString.Number).IsEqualTo(42);
		}

		[Test]
		public async Task WithTypedArguments_ShouldForwardThemToTheBaseClass()
		{
			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock("foo");

			await That(sut.Text).IsEqualTo("foo");
		}

		[Test]
		public async Task WithTypedArgumentsAndMockBehavior_ShouldUseTheBehavior()
		{
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();

			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock(behavior, "foo");

			await That(((IMock)sut).MockRegistry.Behavior).IsSameAs(behavior);
			await That(sut.Text).IsEqualTo("foo");
		}

		[Test]
		public async Task WithTypedArgumentsMockBehaviorAndSetup_ShouldApplyBoth()
		{
			MockBehavior behavior = MockBehavior.Default;

			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock(
				behavior,
				setup => setup.VirtualMethod().Returns("bar"),
				"foo");

			await That(((IMock)sut).MockRegistry.Behavior).IsSameAs(behavior);
			await That(sut.VirtualMethod()).IsEqualTo("bar");
		}

		[Test]
		public async Task WithTypedArgumentsAndSetup_ShouldApplyTheSetup()
		{
			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock(
				setup => setup.VirtualMethod().Returns("bar"),
				"foo");

			await That(sut.VirtualMethod()).IsEqualTo("bar");
		}

		[Test]
		public async Task WithMockBehavior_WhenImplementingAdditionalInterface_ShouldUseTheBehavior()
		{
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();

			ChocolateShopBase sut = ChocolateShopBase.CreateMock(behavior).Implementing<IChocolateRegister>();

			await That(((IMock)sut).MockRegistry.Behavior).IsSameAs(behavior);
		}

		[Test]
		public async Task WithConstructorParametersAndSetups_WhenImplementingAdditionalInterface_ShouldApplySetups()
		{
			ChocolateMachineWithConstructor mock = ChocolateMachineWithConstructor.CreateMock(
				setup => setup.VirtualMethod().Returns("bar"),
				["foo",]).Implementing<IChocolateRegister>();

			string result = mock.VirtualMethod();

			await That(result).IsEqualTo("bar");
		}

		[Test]
		public async Task WithConstructorParametersMockBehaviorAndSetups_WhenImplementingAdditionalInterface_ShouldApplySetups()
		{
			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock(
					MockBehavior.Default,
					setup => setup.VirtualMethod().Returns("bar"),
					["foo",])
				.Implementing<IChocolateRegister>();

			string result = sut.VirtualMethod();

			await That(result).IsEqualTo("bar");
		}

		[Test]
		public async Task WithSetups_ShouldApplySetups()
		{
			IChocolateRegister sut = IChocolateRegister.CreateMock(setup =>
			{
				setup.Charge(It.Is(1), It.IsAny<int?>()).Returns(2);
				setup.Charge(It.Is(2), It.IsAny<int?>()).Returns(4);
				setup.Charge(It.Is(3), It.IsAny<int?>()).Returns(8);
			});

			int result1 = sut.Charge(1, null);
			int result2 = sut.Charge(2, null);
			int result3 = sut.Charge(3, null);

			await That(result1).IsEqualTo(2);
			await That(result2).IsEqualTo(4);
			await That(result3).IsEqualTo(8);
		}

		[Test]
		public async Task WithSameNamedAdditionalInterfacesFromDifferentNamespaces_ShouldKeepThemApart()
		{
			int invocationCount1 = 0;
			int invocationCount2 = 0;
			IChocolateDispenser sut1 = IChocolateDispenser.CreateMock().Implementing<Mockolate.TestHelpers.IChocolateShop>();
			IChocolateDispenser sut2 = IChocolateDispenser.CreateMock().Implementing<Mockolate.TestHelpers.Other.IChocolateShop>();

			sut1.Mock.As<Mockolate.TestHelpers.IChocolateShop>().Setup
				.Order(It.IsAny<int>())
				.Do(() => invocationCount1++);
			sut2.Mock.As<Mockolate.TestHelpers.Other.IChocolateShop>().Setup
				.Order(It.IsAny<int>())
				.Do(() => invocationCount2++);

			((Mockolate.TestHelpers.IChocolateShop)sut1).Order(1);
			((Mockolate.TestHelpers.IChocolateShop)sut1).Order(2);
			((Mockolate.TestHelpers.Other.IChocolateShop)sut2).Order(1);
			((Mockolate.TestHelpers.Other.IChocolateShop)sut2).Order(2);
			((Mockolate.TestHelpers.Other.IChocolateShop)sut2).Order(3);

			await That(invocationCount1).IsEqualTo(2);
			await That(invocationCount2).IsEqualTo(3);
			await That(sut1.Mock.As<Mockolate.TestHelpers.IChocolateShop>().Verify
				.Order(It.IsAny<int>())).Exactly(2);
			await That(() => sut1.Mock.As<Mockolate.TestHelpers.Other.IChocolateShop>())
				.Throws<MockException>().WithMessage("The subject does not support type Mockolate.TestHelpers.Other.IChocolateShop.");
			await That(() => sut2.Mock.As<Mockolate.TestHelpers.IChocolateShop>())
				.Throws<MockException>().WithMessage("The subject does not support type Mockolate.TestHelpers.IChocolateShop.");
			await That(sut2.Mock.As<Mockolate.TestHelpers.Other.IChocolateShop>().Verify
				.Order(It.IsAny<int>())).Exactly(3);
		}

		[Test]
		public async Task WithSeveralConstructors_WhenPassingConstructorParameters_ShouldNotThrow()
		{
			void Act()
			{
				_ = ChocolateMixerWithMultipleConstructors.CreateMock([5,]);
			}

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WithoutAccessibleConstructor_ShouldThrowMockException()
		{
			void Act()
			{
				_ = ChocolateMachineWithoutConstructor.CreateMock();
			}

			await That(Act).Throws<MockException>()
				.WithMessage("This method should not be called directly. Either 'Mockolate.Tests.Mocks.MockTests+ChocolateMachineWithoutConstructor' is not mockable or the source generator did not run correctly.");
		}

		[Test]
		public async Task WithVirtualCallsInConstructor_WhenPassingSetups_ShouldApplyThemInTheConstructor()
		{
			ChocolateMixerWithVirtualCallsInConstructor sut =
				ChocolateMixerWithVirtualCallsInConstructor.CreateMock(setup => setup.VirtualMethod().Returns([5, 6,]));

			int value = sut.VirtualProperty;

			await That(sut.Mock.Verify.VirtualMethod()).Once();
			await That(value).IsEqualTo(5);
		}

		[Test]
		public async Task
			WithVirtualCallsInConstructor_ShouldUseBaseClassValuesInConstructor()
		{
			ChocolateMixerWithVirtualCallsInConstructor sut = ChocolateMixerWithVirtualCallsInConstructor.CreateMock();

			int value = sut.VirtualProperty;

			await That(sut.Mock.Verify.VirtualMethod()).Once();
			await That(value).IsEqualTo(1);
		}

		[Test]
		public async Task WithSealedClass_WhenImplementingAdditionalInterface_ShouldThrowMockException()
		{
			void Act()
			{
#pragma warning disable Mockolate0002
				_ = SealedChocolateBar.CreateMock().Implementing<IChocolateRegister>();
#pragma warning restore Mockolate0002
			}

			await That(Act).Throws<MockException>()
				.WithMessage(
					"This method should not be called directly. Either 'Mockolate.Tests.Mocks.MockTests+SealedChocolateBar' is not mockable or the source generator did not run correctly.");
		}

		[Test]
		public async Task WithSealedClass_ShouldThrowMockException()
		{
			void Act()
			{
#pragma warning disable Mockolate0002
				_ = SealedChocolateBar.CreateMock();
#pragma warning restore Mockolate0002
			}

			await That(Act).Throws<MockException>()
				.WithMessage(
					"This method should not be called directly. Either 'Mockolate.Tests.Mocks.MockTests+SealedChocolateBar' is not mockable or the source generator did not run correctly.");
		}

		[Test]
		public async Task WithSealedClass_WhenPassingConstructorParameters_ShouldThrowMockException()
		{
			void Act()
			{
#pragma warning disable Mockolate0002
				_ = SealedChocolateBar.CreateMock([]);
#pragma warning restore Mockolate0002
			}

			await That(Act).Throws<MockException>()
				.WithMessage(
					"This method should not be called directly. Either 'Mockolate.Tests.Mocks.MockTests+SealedChocolateBar' is not mockable or the source generator did not run correctly.");
		}

		[Test]
		public async Task WithConstructorParametersAndSetups_ShouldApplySetups()
		{
			ChocolateMachineWithConstructor mock = ChocolateMachineWithConstructor.CreateMock(
				setup => setup.VirtualMethod().Returns("bar"),
				["foo",]);

			string result = mock.VirtualMethod();

			await That(result).IsEqualTo("bar");
		}

		[Test]
		public async Task WithConstructorParametersMockBehaviorAndSetups_ShouldApplySetups()
		{
			ChocolateMachineWithConstructor mock = ChocolateMachineWithConstructor.CreateMock(
				MockBehavior.Default,
				setup => setup.VirtualMethod().Returns("bar"),
				["foo",]);

			string result = mock.VirtualMethod();

			await That(result).IsEqualTo("bar");
		}

		[Test]
		public async Task WithMatchingParameters_ShouldCreateMock()
		{
			ChocolateMachineWithConstructor Act()
			{
				return _ = ChocolateMachineWithConstructor.CreateMock(["foo",]);
			}

			await That(Act).DoesNotThrow().WhoseResult.IsNotNull();
		}

		[Test]
		public async Task WithSealedClass_WhenPassingMockBehavior_ShouldThrowMockException()
		{
			void Act()
			{
#pragma warning disable Mockolate0002
				_ = SealedChocolateBar.CreateMock(MockBehavior.Default);
#pragma warning restore Mockolate0002
			}

			await That(Act).Throws<MockException>()
				.WithMessage(
					"This method should not be called directly. Either 'Mockolate.Tests.Mocks.MockTests+SealedChocolateBar' is not mockable or the source generator did not run correctly.");
		}

		[Test]
		public async Task WithOnlyOptionalConstructorParameters_ShouldUseDeclaredDefaults()
		{
			OptionalConstructorBase sut = OptionalConstructorBase.CreateMock();

			await That(sut.Text).IsNull();
			await That(sut.Number).IsEqualTo(1);
		}

		[Test]
		public async Task WithOnlyOptionalConstructorParameters_WhenPassingEmptyParameters_ShouldUseDeclaredDefaults()
		{
			OptionalConstructorBase sut = OptionalConstructorBase.CreateMock([]);

			await That(sut.Text).IsNull();
			await That(sut.Number).IsEqualTo(1);
		}

		[Test]
		public async Task WithOnlyOptionalConstructorParameters_WhenPassingMockBehavior_ShouldUseDeclaredDefaults()
		{
			MockBehavior behavior = MockBehavior.Default.ThrowingWhenNotSetup();

			OptionalConstructorBase sut = OptionalConstructorBase.CreateMock(behavior);

			await That(((IMock)sut).MockRegistry.Behavior).IsSameAs(behavior);
			await That(sut.Number).IsEqualTo(1);
		}

		[Test]
		public async Task WithOnlyOptionalConstructorParameters_WhenTheBehaviorProvidesConstructorParameters_ShouldUseThem()
		{
			MockBehavior behavior = MockBehavior.Default.UseConstructorParametersFor<OptionalConstructorBase>("foo", 2);

			OptionalConstructorBase sut = OptionalConstructorBase.CreateMock(behavior);

			await That(sut.Text).IsEqualTo("foo");
			await That(sut.Number).IsEqualTo(2);
		}

		[Test]
		public async Task WithOnlyOptionalConstructorParameters_WhenImplementingAdditionalInterface_ShouldUseDeclaredDefaults()
		{
			OptionalConstructorBase sut = OptionalConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut).Is<IChocolateRegister>();
			await That(sut.Text).IsNull();
			await That(sut.Number).IsEqualTo(1);
		}

		[Test]
		public async Task WithParameterlessOptionalAndParamsConstructor_ShouldUseParameterlessConstructor()
		{
			OptionalAndParameterlessConstructorBase sut = OptionalAndParameterlessConstructorBase.CreateMock();
			OptionalAndParameterlessConstructorBase combined = OptionalAndParameterlessConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.CalledConstructor).IsEqualTo("parameterless")
				.Because("C# prefers the parameterless constructor for new T() over all-optional and params constructors, even when it is declared later");
			await That(combined.CalledConstructor).IsEqualTo("parameterless");
		}

		[Test]
		public async Task WithSeveralOptionalConstructors_ShouldUseFirstDeclaredConstructor()
		{
			SeveralOptionalConstructorsBase sut = SeveralOptionalConstructorsBase.CreateMock();
			SeveralOptionalConstructorsBase combined = SeveralOptionalConstructorsBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.CalledConstructor).IsEqualTo("int(1)")
				.Because("C# reports new T() as ambiguous, so Mockolate deterministically picks the first declared constructor");
			await That(combined.CalledConstructor).IsEqualTo("int(1)");
		}

		[Test]
		public async Task WithParamsConstructor_ShouldPassAnEmptyArray()
		{
			ParamsConstructorBase sut = ParamsConstructorBase.CreateMock();
			ParamsConstructorBase combined = ParamsConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.Numbers).IsEmpty();
			await That(combined.Numbers).IsEmpty();
		}

		[Test]
		public async Task WithParamsConstructor_WhenPassingConstructorParameters_ShouldForwardTheArray()
		{
			ParamsConstructorBase sut = ParamsConstructorBase.CreateMock([new[] { 1, 2, },]);
			ParamsConstructorBase combined = ParamsConstructorBase.CreateMock([new[] { 1, 2, },]).Implementing<IChocolateRegister>();

			await That(sut.Numbers).IsEqualTo([1, 2,]);
			await That(combined.Numbers).IsEqualTo([1, 2,]);
		}

		[Test]
		public async Task WithOptionalAndParamsConstructor_ShouldUseDeclaredDefaultsAndAnEmptyArray()
		{
			OptionalAndParamsConstructorBase sut = OptionalAndParamsConstructorBase.CreateMock();
			OptionalAndParamsConstructorBase combined = OptionalAndParamsConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.Number).IsEqualTo(1);
			await That(sut.Texts).IsEmpty();
			await That(combined.Number).IsEqualTo(1);
			await That(combined.Texts).IsEmpty();
		}

		[Test]
		public async Task WithOptionalAndParamsConstructor_WhenPassingConstructorParameters_ShouldForwardThem()
		{
			OptionalAndParamsConstructorBase sut = OptionalAndParamsConstructorBase.CreateMock([2, new[] { "a", },]);

			await That(sut.Number).IsEqualTo(2);
			await That(sut.Texts).IsEqualTo(["a",]);
		}

		[Test]
		public async Task WithSeveralParamsConstructors_ShouldPreferTheMoreSpecificConstructorWithoutDefaults()
		{
			ParamsConstructorSelectionBase sut = ParamsConstructorSelectionBase.CreateMock();
			ParamsConstructorSelectionBase combined = ParamsConstructorSelectionBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.CalledConstructor).IsEqualTo("params string[]")
				.Because("C# prefers a params constructor without default values, and then the more specific params array type");
			await That(combined.CalledConstructor).IsEqualTo("params string[]");
		}

		[Test]
		public async Task WithOptionalConstructorAndParamsConstructor_ShouldPreferTheOptionalConstructor()
		{
			OptionalOverParamsConstructorBase sut = OptionalOverParamsConstructorBase.CreateMock();
			OptionalOverParamsConstructorBase combined = OptionalOverParamsConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.CalledConstructor).IsEqualTo("optional(1)")
				.Because("C# prefers a constructor that is applicable without expanding a params array");
			await That(combined.CalledConstructor).IsEqualTo("optional(1)");
		}

		[Test]
		public async Task WithParamsCollectionConstructors_ShouldPreferTheCollectionThatConvertsToTheOther()
		{
			ParamsCollectionConstructorBase sut = ParamsCollectionConstructorBase.CreateMock();
			ParamsCollectionConstructorBase combined = ParamsCollectionConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.CalledConstructor).IsEqualTo("List<int>(0)")
				.Because("C# passes an empty List<int>, which converts to IEnumerable<int>, for new T()");
			await That(combined.CalledConstructor).IsEqualTo("List<int>(0)");
		}

#if NET10_0_OR_GREATER
		[Test]
		public async Task WithParamsSpanAndArrayConstructors_ShouldPreferTheSpan()
		{
			ParamsSpanConstructorBase sut = ParamsSpanConstructorBase.CreateMock();
			ParamsSpanConstructorBase combined = ParamsSpanConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.CalledConstructor).IsEqualTo("ReadOnlySpan<int>(0)")
				.Because("C# prefers a params span over a params array of the same element type for new T()");
			await That(combined.CalledConstructor).IsEqualTo("ReadOnlySpan<int>(0)");
		}

		[Test]
		public async Task WithOnlyParamsSpanConstructor_ShouldUseDeclaredDefaultsAndAnEmptySpan()
		{
			OnlyParamsSpanConstructorBase sut = OnlyParamsSpanConstructorBase.CreateMock();
			OnlyParamsSpanConstructorBase combined = OnlyParamsSpanConstructorBase.CreateMock().Implementing<IChocolateRegister>();

			await That(sut.Number).IsEqualTo(1);
			await That(sut.TextCount).IsEqualTo(0);
			await That(combined.Number).IsEqualTo(1);
			await That(combined.TextCount).IsEqualTo(0);
		}
#endif

		[Test]
		public async Task WithRequiredParameters_WhenPassingEmptyParameters_ShouldUseTheDefaultValues()
		{
			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock([]);

			await That(sut.Text).IsEqualTo("");
		}

		[Test]
		public async Task WithRequiredParameters_WhenPassingNoParameters_ShouldUseTheDefaultValues()
		{
			ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock();

			await That(sut.Text).IsEqualTo("");
		}

		[Test]
		public async Task WithSetups_ShouldAllowChangingTheSetupSubjectInCallback()
		{
			IChocolateDispenser mock = IChocolateDispenser.CreateMock(setup => setup.Dispense(It.IsAny<string>(), It.IsAny<int>())
				.Do((s, i) => ((IChocolateDispenser)setup)[s] -= i));

			mock["Dark"] = 10;
			mock.Dispense("Dark", 3);
			int remaining = mock["Dark"];

			await That(remaining).IsEqualTo(7);
		}

		[Test]
		public async Task WithTooManyParameters_ShouldThrowMockException()
		{
			void Act()
			{
				_ = ChocolateMachineWithConstructor.CreateMock(["foo", 1, 2,]);
			}

			await That(Act).Throws<MockException>()
				.WithMessage(
					"Could not find any constructor for 'Mockolate.Tests.Mocks.MockTests.ChocolateMachineWithConstructor' that matches the 3 given parameters (foo, 1, 2).");
		}
	}

#if NET10_0_OR_GREATER
	/// <summary>
	///     Compile-and-create coverage for every special case in
	///     <c>Source/Mockolate.SourceGenerators</c>. The example types in this folder
	///     are designed so that this project compiling is itself the primary regression
	///     gate (the source generator must successfully process every shape) and each
	///     fact below additionally proves that <c>CreateMock</c> doesn't throw at runtime.
	/// </summary>
	public sealed class CreateSnapshotTests
	{
		[Test]
		public async Task AsyncEnumerableDefaultValues_CanBeCreated()
		{
			IAsyncEnumerableDefaultValues sut = IAsyncEnumerableDefaultValues.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task AutoMock_CanBeCreated()
		{
			IAutoMockRoot sut1 = IAutoMockRoot.CreateMock();
			AutoMockChildFactory sut2 = AutoMockChildFactory.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
		}

		[Test]
		public async Task BaseClass_WithMultipleAdditionalInterfaces_CanBeCreated()
		{
			ComprehensiveAbstractClass sut = ComprehensiveAbstractClass.CreateMock()
				.Implementing<ICombinationMockA>()
				.Implementing<ICombinationMockB>();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task ClosedGeneric_CanBeCreated()
		{
			IClosedGeneric<int> sut1 = IClosedGeneric<int>.CreateMock();
			ClosedGenericBase<string> sut2 = ClosedGenericBase<string>.CreateMock();
			ClosedGenericDelegate<int, string> sut3 = ClosedGenericDelegate<int, string>.CreateMock();
			IClosedGeneric<int> sut4 = IClosedGeneric<int>.CreateMock().Implementing<IClosedGeneric<string>>();
			IClosedGenericDerived sut5 = IClosedGenericDerived.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
		}

		[Test]
		public async Task ComprehensiveAbstractClass_CanBeCreated()
		{
			ComprehensiveAbstractClass sut = ComprehensiveAbstractClass.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task ComprehensiveDelegate_CanBeCreated()
		{
			ComprehensiveDelegate sut = ComprehensiveDelegate.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task ComprehensiveInterface_CanBeCreated()
		{
#pragma warning disable Mockolate0003 // Ref-struct usage is not supported on this compilation
			IComprehensiveInterface sut = IComprehensiveInterface.CreateMock();
#pragma warning restore Mockolate0003
			// Casts to object instead of `await That(sut)` because CS8920 forbids interfaces
			// with unimplemented static abstract members as generic type arguments.
			await That((object)sut).IsNotNull();
		}

		[Test]
		public async Task EnumDefaultValues_CanBeCreated()
		{
			IEnumDefaultValues sut1 = IEnumDefaultValues.CreateMock();
			EnumDefaultValuesDelegate sut2 = EnumDefaultValuesDelegate.CreateMock();
			EnumDefaultValuesBase sut3 = EnumDefaultValuesBase.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
		}

		[Test]
		public async Task EqualsMembers_CanBeCreated()
		{
			IEqualsOnly sut1 = IEqualsOnly.CreateMock();
			IEqualsOnlyDerived sut2 = IEqualsOnlyDerived.CreateMock();
			IEqualsNotNull sut3 = IEqualsNotNull.CreateMock();
			IEqualsAndGetHashCode sut4 = IEqualsAndGetHashCode.CreateMock();
			EqualsOnlyBase sut5 = EqualsOnlyBase.CreateMock();
			IEqualsOnly sut6 = IEqualsOnly.CreateMock().Implementing<IEqualsAndGetHashCode>();
			HiddenGetHashCodeBase sut7 = HiddenGetHashCodeBase.CreateMock();
			HiddenGetHashCodeBase sut8 = HiddenGetHashCodeBase.CreateMock().Implementing<IEqualsAndGetHashCode>();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
			await That(sut6).IsNotNull();
			await That(sut7).IsNotNull();
			await That(sut8).IsNotNull();
		}

		[Test]
		public async Task GeneratedNameClashes_CanBeCreated()
		{
			IGeneratedNameClashes sut1 = IGeneratedNameClashes.CreateMock();
			GeneratedNameClashes sut2 = GeneratedNameClashes.CreateMock();
			GeneratedNameClashes sut3 = GeneratedNameClashes.CreateMock().Implementing<IGeneratedNameClashes>();
			IGeneratedNameClashRoot sut4 = IGeneratedNameClashRoot.CreateMock();
			Parent sut5 = Parent.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
#if NET10_0_OR_GREATER
			IStaticGeneratedNameClashes sut6 = IStaticGeneratedNameClashes.CreateMock();
			// Casts to object instead of `await That(sut6)` because CS8920 forbids interfaces
			// with unimplemented static abstract members as generic type arguments.
			await That((object)sut6).IsNotNull();
#endif
		}

		[Test]
		public async Task GenericMethodClosedOverObject_CanBeCreated()
		{
			IGenericMethodClosedOverObject sut = IGenericMethodClosedOverObject.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task GenericParameterDefaultValues_CanBeCreated()
		{
			IGenericParameterDefaultValues sut1 = IGenericParameterDefaultValues.CreateMock();
			GenericParameterDefaultValuesBase sut2 = GenericParameterDefaultValuesBase.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
		}

		[Test]
		public async Task GenericRefReturns_CanBeCreated()
		{
			IGenericRefReturns sut1 = IGenericRefReturns.CreateMock();
			IGenericRefReturns<int> sut2 = IGenericRefReturns<int>.CreateMock();
			GenericRefReturnsBase sut3 = GenericRefReturnsBase.CreateMock();
			GenericRefReturnsBase<string> sut4 = GenericRefReturnsBase<string>.CreateMock();
			IGenericRefReturnsSibling sut5 = IGenericRefReturnsSibling.CreateMock().Implementing<IGenericRefReturns>();
			GenericRefReturnsBase sut6 = GenericRefReturnsBase.CreateMock().Implementing<IGenericRefReturns>();
			IStaticGenericRefReturns sut7 = IStaticGenericRefReturns.CreateMock();
			IGenericRefReturnsWithRefStructParameter sut8 = IGenericRefReturnsWithRefStructParameter.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
			await That(sut6).IsNotNull();
			// Casts to object instead of `await That(sut7)` because CS8920 forbids interfaces
			// with unimplemented static abstract members as generic type arguments.
			await That((object)sut7).IsNotNull();
			await That(sut8).IsNotNull();
		}

		[Test]
		public async Task HttpClient_CanBeCreated()
		{
			HttpClient sut = HttpClient.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task KeywordEdgeCases_CanBeCreated()
		{
			IKeywordEdgeCases sut1 = IKeywordEdgeCases.CreateMock();
			KeywordEdgeCasesBase sut2 = KeywordEdgeCasesBase.CreateMock("class", 1);
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
		}

		[Test]
		public async Task MembersHidingOtherKind_CanBeCreated()
		{
			IMembersHidingOtherKind sut1 = IMembersHidingOtherKind.CreateMock();
			MembersHidingOtherKindBase sut2 = MembersHidingOtherKindBase.CreateMock();
			IMembersOfOtherKindSiblings sut3 = IMembersOfOtherKindSiblings.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
		}

		[Test]
		public async Task MethodConstrainedToTypeArgument_CanBeCreated()
		{
			IMethodConstrainedToTypeArgument<int> sut1 = IMethodConstrainedToTypeArgument<int>.CreateMock();
			IMethodConstrainedToTypeArgument<string> sut2 = IMethodConstrainedToTypeArgument<string>.CreateMock();
			MethodConstrainedToTypeArgumentBase<string> sut3 = MethodConstrainedToTypeArgumentBase<string>.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
		}

		[Test]
		public async Task MethodConstrainedToClassTypeArgument_CanBeCreated()
		{
			IMethodConstrainedToClassTypeArgument<Exception> sut1 = IMethodConstrainedToClassTypeArgument<Exception>.CreateMock();
			IMethodConstrainedToClassTypeArgument<IComparable> sut2 = IMethodConstrainedToClassTypeArgument<IComparable>.CreateMock();
			MethodConstrainedToClassTypeArgumentBase<Exception> sut3 = MethodConstrainedToClassTypeArgumentBase<Exception>.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
		}

		[Test]
		public async Task NullableMethodTypeParameter_CanBeCreated()
		{
			INullableMethodTypeParameter sut = INullableMethodTypeParameter.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task NullableTypeParameter_CanBeCreated()
		{
			INullableTypeParameter<int> sut1 = INullableTypeParameter<int>.CreateMock();
			INullableTypeParameter<string> sut2 = INullableTypeParameter<string>.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
		}

		[Test]
		public async Task ObjectLookAlikes_CanBeCreated()
		{
			IObjectLookAlikes sut1 = IObjectLookAlikes.CreateMock();
			IObjectLookAlikesDerived sut2 = IObjectLookAlikesDerived.CreateMock();
			IVoidObjectLookAlikes sut3 = IVoidObjectLookAlikes.CreateMock();
			IRefObjectLookAlikes sut4 = IRefObjectLookAlikes.CreateMock();
			IObjectLookAlikeProperties sut5 = IObjectLookAlikeProperties.CreateMock();
			IStaticObjectLookAlikes sut6 = IStaticObjectLookAlikes.CreateMock();
			IVoidObjectLookAlikes sut7 = IVoidObjectLookAlikes.CreateMock().Implementing<IObjectLookAlikes>();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
			// Casts to object instead of `await That(sut6)` because CS8920 forbids interfaces
			// with unimplemented static abstract members as generic type arguments.
			await That((object)sut6).IsNotNull();
			await That(sut7).IsNotNull();
		}

		[Test]
		public async Task OptionalConstructorParameters_CanBeCreated()
		{
			OptionalConstructorBase sut1 = OptionalConstructorBase.CreateMock();
			OptionalAndParameterlessConstructorBase sut2 = OptionalAndParameterlessConstructorBase.CreateMock();
			SeveralOptionalConstructorsBase sut3 = SeveralOptionalConstructorsBase.CreateMock();
			OptionalConstructorBase sut4 = OptionalConstructorBase.CreateMock().Implementing<ICombinationMockA>();
			ParamsConstructorBase sut5 = ParamsConstructorBase.CreateMock();
			OptionalAndParamsConstructorBase sut6 = OptionalAndParamsConstructorBase.CreateMock();
			ParamsConstructorSelectionBase sut7 = ParamsConstructorSelectionBase.CreateMock();
			OptionalOverParamsConstructorBase sut8 = OptionalOverParamsConstructorBase.CreateMock();
			OptionalAndParamsConstructorBase sut9 = OptionalAndParamsConstructorBase.CreateMock().Implementing<ICombinationMockA>();
			ParamsCollectionConstructorBase sut10 = ParamsCollectionConstructorBase.CreateMock();
			ParamsSpanConstructorBase sut11 = ParamsSpanConstructorBase.CreateMock();
			OnlyParamsSpanConstructorBase sut12 = OnlyParamsSpanConstructorBase.CreateMock().Implementing<ICombinationMockA>();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
			await That(sut6).IsNotNull();
			await That(sut7).IsNotNull();
			await That(sut8).IsNotNull();
			await That(sut9).IsNotNull();
			await That(sut10).IsNotNull();
			await That(sut11).IsNotNull();
			await That(sut12).IsNotNull();
		}

		[Test]
		public async Task OptionalMethodParameters_CanBeCreated()
		{
			IOptionalMethodParameters sut1 = IOptionalMethodParameters.CreateMock();
			OptionalParametersDelegate sut2 = OptionalParametersDelegate.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
		}

		[Test]
		public async Task OptionalIndexerKeys_CanBeCreated()
		{
			IOptionalIndexerKeys sut1 = IOptionalIndexerKeys.CreateMock();
			IOptionalIndexerKeysGetterOnly sut2 = IOptionalIndexerKeysGetterOnly.CreateMock();
			IOptionalIndexerKeysSetterOnly sut3 = IOptionalIndexerKeysSetterOnly.CreateMock();
			IOptionalIndexerKeysWithSixKeys sut4 = IOptionalIndexerKeysWithSixKeys.CreateMock();
			IOptionalIndexerKeysWithSibling sut5 = IOptionalIndexerKeysWithSibling.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
			await That(sut5).IsNotNull();
		}

		[Test]
		public async Task ParameterNameCollisions_CanBeCreated()
		{
			IParameterNameCollisions sut1 = IParameterNameCollisions.CreateMock();
			ParameterNameCollisionsBase sut2 = ParameterNameCollisionsBase.CreateMock();
			ParameterNameCollisionsDelegate sut3 = ParameterNameCollisionsDelegate.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
		}

		[Test]
		public async Task ParamsObjectArray_CanBeCreated()
		{
			IParamsObjectArray sut1 = IParamsObjectArray.CreateMock();
			ParamsObjectArrayDelegate sut2 = ParamsObjectArrayDelegate.CreateMock();
			ParamsObjectArrayOnlyDelegate sut3 = ParamsObjectArrayOnlyDelegate.CreateMock();
			ParamsArrayDelegate sut4 = ParamsArrayDelegate.CreateMock();
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
		}

		[Test]
		public async Task RefStructConsumer_CanBeCreated()
		{
			IRefStructConsumer sut = IRefStructConsumer.CreateMock();
			await That(sut).IsNotNull();
		}

		[Test]
		public async Task RefStructRefReturns_CanBeCreated()
		{
#pragma warning disable Mockolate0003 // Ref-struct usage is not supported on this compilation
			IRefStructRefReturns sut1 = IRefStructRefReturns.CreateMock();
			RefStructRefReturnsBase sut2 = RefStructRefReturnsBase.CreateMock();
			RefStructRefReturnDelegate sut3 = RefStructRefReturnDelegate.CreateMock();
			RefStructRefReturnDelegate<string> sut4 = RefStructRefReturnDelegate<string>.CreateMock();
#pragma warning restore Mockolate0003
			await That(sut1).IsNotNull();
			await That(sut2).IsNotNull();
			await That(sut3).IsNotNull();
			await That(sut4).IsNotNull();
		}

		[Test]
		public async Task StaticAbstractMembers_CanBeCreated()
		{
			IStaticAbstractMembers sut = IStaticAbstractMembers.CreateMock();
			// Casts to object instead of `await That(sut)` because CS8920 forbids interfaces
			// with unimplemented static abstract members as generic type arguments.
			await That((object)sut).IsNotNull();
		}
	}
#endif
}

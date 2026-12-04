using System.Collections.Generic;
using Mockolate.Tests.GeneratorCoverage;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Behavior;

public sealed partial class MockBehaviorTests
{
	public sealed class InitializeTests
	{
		[Test]
		public async Task WithSetupOnCreateMock_ShouldTakePrecedence()
		{
			MockBehavior behavior = MockBehavior.Default.Initialize<IChocolateDispenser>(setup
				=> setup[It.Satisfies((string s) => s.StartsWith("da"))].InitializeWith(5));

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(behavior,
				setup => setup[It.Satisfies<string>(s => s.EndsWith("rk"))].InitializeWith(16));

			int bothMatchResult = sut["dark"];
			int directMatchResult = sut["--rk"];
			int behaviorMatchResult = sut["da--"];
			int noneMatchResult = sut["foo"];

			await That(bothMatchResult).IsEqualTo(16);
			await That(directMatchResult).IsEqualTo(16);
			await That(behaviorMatchResult).IsEqualTo(5);
			await That(noneMatchResult).IsEqualTo(0);
		}

		[Test]
		public async Task WithMultipleInitializationsForSameTypeFollowedByOtherType_ShouldLetTheLatestWin()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Dark")].InitializeWith(1))
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Dark")].InitializeWith(2))
				.Initialize<IChocolateShop>((Mock.IMockSetupForIChocolateShop _) => { });

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(behavior);

			await That(sut["Dark"]).IsEqualTo(2)
				.Because("a later initialization for another type must not change which initialization for the same type wins");
		}

		[Test]
		public async Task WithMultipleInitializationsForSameType_ShouldApplyAll()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Dark")].InitializeWith(1))
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup.TotalDispensed.InitializeWith(2));

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(behavior);

			await That(sut["Dark"]).IsEqualTo(1);
			await That(sut.TotalDispensed).IsEqualTo(2);
		}

		[Test]
		public async Task WithMultipleInitializationsForSameType_ShouldRunThemInRegistrationOrder()
		{
			List<int> calls = [];
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser _) => calls.Add(1))
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser _) => calls.Add(2))
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser _) => calls.Add(3));

			_ = IChocolateDispenser.CreateMock(behavior, _ => calls.Add(4));

			await That(calls).IsEqualTo([1, 2, 3, 4,]);
		}

		[Test]
		public async Task WithMultipleInitializationsForSameMember_ShouldLetTheLatestWin()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup.Dispense(It.IsAny<string>(), It.IsAny<int>()).Returns(true))
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup.Dispense(It.Is("Dark"), It.IsAny<int>()).Returns(false));

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(behavior);

			await That(sut.Dispense("Dark", 1)).IsFalse();
			await That(sut.Dispense("Light", 1)).IsTrue();
		}

		[Test]
		public async Task WithMultipleInitializations_ShouldNotChangeTheOriginalBehavior()
		{
			MockBehavior shared = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Dark")].InitializeWith(1));
			_ = shared.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup.TotalDispensed.InitializeWith(2));

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(shared);

			await That(sut["Dark"]).IsEqualTo(1);
			await That(sut.TotalDispensed).IsEqualTo(0);
		}

		[Test]
		public async Task WithInitializationsOnBranchesOfSharedBehavior_ShouldNotAffectEachOther()
		{
			MockBehavior shared = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Dark")].InitializeWith(1));
			MockBehavior first = shared.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Light")].InitializeWith(2));
			MockBehavior second = shared.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup.TotalDispensed.InitializeWith(3));

			IChocolateDispenser firstMock = IChocolateDispenser.CreateMock(first);
			IChocolateDispenser secondMock = IChocolateDispenser.CreateMock(second);

			await That(firstMock["Dark"]).IsEqualTo(1);
			await That(firstMock["Light"]).IsEqualTo(2);
			await That(firstMock.TotalDispensed).IsEqualTo(0);
			await That(secondMock["Dark"]).IsEqualTo(1);
			await That(secondMock["Light"]).IsEqualTo(0);
			await That(secondMock.TotalDispensed).IsEqualTo(3);
		}

		[Test]
		public async Task WithMultipleInitializationsAndSetupOnCreateMock_ShouldApplyAllAndLetTheSetupOnCreateMockWin()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Dark")].InitializeWith(1))
				.Initialize<IChocolateDispenser>((Mock.IMockSetupForIChocolateDispenser setup) => setup[It.Is("Light")].InitializeWith(2));

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(behavior,
				setup => setup[It.Is("Light")].InitializeWith(3));

			await That(sut["Dark"]).IsEqualTo(1);
			await That(sut["Light"]).IsEqualTo(3);
		}

		[Test]
		public async Task WithMultipleInitializationsForClass_ShouldApplyAll()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<ChocolateShopBase>((Mock.IMockSetupForChocolateShopBase setup) => setup.Order(It.Is(1), It.IsAny<bool>()).Returns(10))
				.Initialize<ChocolateShopBase>((Mock.IMockSetupForChocolateShopBase setup) => setup.Order(It.Is(2), It.IsAny<bool>()).Returns(20));

			ChocolateShopBase sut = ChocolateShopBase.CreateMock(behavior);

			await That(sut.Order(1, false)).IsEqualTo(10);
			await That(sut.Order(2, false)).IsEqualTo(20);
			await That(sut.Order(3, false)).IsEqualTo(2);
		}

		[Test]
		public async Task WithMultipleInitializationsForAdditionalInterface_ShouldApplyAllWhenImplementing()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IChocolateRegister>((Mock.IMockSetupForIChocolateRegister setup) => setup.Balance.InitializeWith(5))
				.Initialize<IChocolateRegister>((Mock.IMockSetupForIChocolateRegister setup) => setup.Charge(It.IsAny<int>(), It.IsAny<int?>()).Returns(7));

			ChocolateShopBase sut = ChocolateShopBase.CreateMock(behavior)
				.Implementing<IChocolateRegister>(setup => setup.Balance.InitializeWith(6));
			IChocolateRegister register = (IChocolateRegister)sut;

			await That(register.Balance).IsEqualTo(6)
				.Because("the setup passed to Implementing runs after the initializations of the behavior");
			await That(register.Charge(1, null)).IsEqualTo(7);
		}

		[Test]
		public async Task WithMultipleInitializationsForConstructorDependency_ShouldApplyAllToTheDependencyOfASealedClass()
		{
			MockBehavior behavior = MockBehavior.Default
				.Initialize<IConstructorDependency>((Mock.IMockSetupForIConstructorDependency setup) => setup.GetValue().Returns(1))
				.Initialize<IConstructorOtherDependency>((Mock.IMockSetupForIConstructorOtherDependency setup) => setup.GetName().Returns("a"))
				.Initialize<IConstructorDependency>((Mock.IMockSetupForIConstructorDependency setup) => setup.GetValue().Returns(2));

			ConstructorDependencySealed sut = ConstructorDependencySealed.CreateMock(out _, behavior);

			await That(sut.Dependency.GetValue()).IsEqualTo(2);
			await That(sut.Other.GetName()).IsEqualTo("a");
		}

		[Test]
		public async Task WithOtherType_ShouldIgnoreInitializations()
		{
			MockBehavior behavior =
				MockBehavior.Default.Initialize<IChocolateDispenser>(setup
					=> setup[It.Is("Dark")].InitializeWith(15));

			void Act()
			{
				_ = IChocolateShop.CreateMock(behavior);
			}

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task ShouldApplySetupToCreatedMock()
		{
			MockBehavior behavior =
				MockBehavior.Default.Initialize<IChocolateDispenser>(setup
					=> setup[It.Is("Dark")].InitializeWith(15));

			IChocolateDispenser sut = IChocolateDispenser.CreateMock(behavior);

			int setupResult = sut["Dark"];
			int otherResult = sut["Light"];

			await That(setupResult).IsEqualTo(15);
			await That(otherResult).IsEqualTo(0);
		}
	}
}

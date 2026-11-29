using Mockolate.TestHelpers;

namespace Mockolate.Tests.Mocks;

public sealed partial class MockTests
{
	[Test]
	public async Task WithDoubleNestedInterface_ShouldApplySetups()
	{
		Nested.Nested2.IDoubleNestedChocolateShop sut = Nested.Nested2.IDoubleNestedChocolateShop.CreateMock();
		sut.Mock.Setup.IsOpen.InitializeWith(true);

		bool result = sut.IsOpen;

		await That(result).IsTrue();
	}

	[Test]
	public async Task GenericMethodWithWhereClause_ShouldSupportSetupAndVerification()
	{
		IChocolateSupplierWithWhereClause sut = IChocolateSupplierWithWhereClause.CreateMock();

		sut.Mock.Setup.Supply<IChocolateDispenser>(It.IsTrue()).Returns(3);

		int result = sut.Supply<IChocolateDispenser>(true);

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.Supply<IChocolateDispenser>(It.IsTrue())).Once();
	}

	[Test]
	public async Task GenericMethodWithWhereClause_WhenImplementingAdditionalInterface_ShouldSupportSetupAndVerification()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock()
			.Implementing<IChocolateSupplierWithWhereClause>();
		IChocolateSupplierWithWhereClause service = (IChocolateSupplierWithWhereClause)sut;

		sut.Mock.As<IChocolateSupplierWithWhereClause>().Setup.Supply<IChocolateDispenser>(It.IsTrue()).Returns(3);

		int result = service.Supply<IChocolateDispenser>(true);

		await That(result).IsEqualTo(3);
		await That(sut.Mock.As<IChocolateSupplierWithWhereClause>().Verify.Supply<IChocolateDispenser>(It.IsTrue())).Once();
	}

	[Test]
	public async Task ToString_ShouldReturnImplementedType()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		string result = ((IMock)sut).ToString();

		await That(result).IsEqualTo("Mockolate.TestHelpers.IChocolateDispenser mock");
	}

	[Test]
	public async Task ToString_WithAdditionalInterface_ShouldAlsoNameTheAdditionalInterface()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock().Implementing<Nested.Nested2.IDoubleNestedChocolateShop>();

		string result = ((IMock)sut).ToString();

		await That(result).IsEqualTo("Mockolate.TestHelpers.IChocolateDispenser mock that also implements Mockolate.Tests.Mocks.MockTests.Nested.Nested2.IDoubleNestedChocolateShop");
	}

	[Test]
	public async Task WithMembersNamedLikeTheMockRegistry_ShouldStillApplySetups()
	{
		IServiceWithMockRegistryMembers sut = IServiceWithMockRegistryMembers.CreateMock();
		sut.Mock.Setup.MockRegistry_1.Returns("foo");

		string result = sut.MockRegistry_1;

		await That(result).IsEqualTo("foo");
	}

	[Test]
	public async Task WithPropertiesNamedMockAndMockolate_Mock_ShouldAppendNumbers()
	{
		IChocolateMachineWithMockAndMockolate_MockProperty sut = IChocolateMachineWithMockAndMockolate_MockProperty.CreateMock();

		sut.Mockolate_Mock__2.Setup.Mock.Returns(4);
		sut.Mockolate_Mock__2.Setup.Mockolate_Mock.Returns(true);
		sut.Mockolate_Mock__2.Setup.Mockolate_Mock__1.Returns("foo");

		await That(sut.Mock).IsEqualTo(4);
		await That(sut.Mockolate_Mock).IsTrue();
		await That(sut.Mockolate_Mock__1).IsEqualTo("foo");
	}

	[Test]
	public async Task WithPropertyNamedMock_ShouldUseMockolate_MockInstead()
	{
		IChocolateMachine sut = IChocolateMachine.CreateMock();

		sut.Mockolate_Mock.Setup.Mock.Returns(4);

		int result = sut.Mock;

		await That(result).IsEqualTo(4);
	}

	[Test]
	public async Task WithConstructorParameters_ShouldBeAccessibleViaMock()
	{
		ChocolateMachineWithConstructor sut = ChocolateMachineWithConstructor.CreateMock(["foo",]);

		IMock mock = (IMock)sut;

		await That(mock.MockRegistry.ConstructorParameters).HasCount(1).And.Contains("foo");
	}

	[Test]
	public async Task WithoutConstructorParameters_ShouldHaveNoConstructorParameters()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock();

		IMock mock = (IMock)sut;

		await That(mock.MockRegistry.ConstructorParameters).IsNull();
	}

	public interface IChocolateMachine
	{
		int Mock { get; }
	}

	public interface IChocolateMachineWithMockAndMockolate_MockProperty
	{
		int Mock { get; }
		bool Mockolate_Mock { get; }
		string Mockolate_Mock__1 { get; }
	}

	public class ChocolateMixerWithVirtualCallsInConstructor
	{
		// ReSharper disable VirtualMemberCallInConstructor
		public ChocolateMixerWithVirtualCallsInConstructor()
		{
			int[] values = VirtualMethod();
			VirtualProperty = values[0];
		}
		// ReSharper restore VirtualMemberCallInConstructor

		public virtual int VirtualProperty { get; set; }

		public virtual int[] VirtualMethod() => [1, 2,];
	}

	public class ChocolateMixerWithMultipleConstructors
	{
		// ReSharper disable once UnusedParameter.Local
		public ChocolateMixerWithMultipleConstructors(int initialValue)
		{
		}

		// ReSharper disable once UnusedParameter.Local
		public ChocolateMixerWithMultipleConstructors(DateTime initialValue)
		{
		}
	}

	public class ChocolateMachineWithConstructor
	{
		public ChocolateMachineWithConstructor(string text)
		{
			Text = text;
		}

		// ReSharper disable once UnassignedGetOnlyAutoProperty
		public int Number { get; }
		public string Text { get; }
		public virtual string VirtualMethod() => Text;
	}

	public class ChocolateMachineWithoutConstructor
	{
		private ChocolateMachineWithoutConstructor()
		{
		}

		// ReSharper disable once UnassignedGetOnlyAutoProperty
		public int Number { get; }
	}

	public class ChocolateMachineWithMultipleConstructors
	{
		public ChocolateMachineWithMultipleConstructors(string text)
		{
			Text = text;
		}

		public ChocolateMachineWithMultipleConstructors(int number, string text = "default")
		{
			Number = number;
			Text = text;
		}

		public int Number { get; }
		public string Text { get; }
		public virtual string VirtualMethod() => Text;
	}

	public class ChocolateMachineWithDecimalDefault
	{
		public ChocolateMachineWithDecimalDefault(decimal price = 19.95m)
		{
			Price = price;
		}

		public decimal Price { get; }
	}

	public interface IChocolateSupplierWithWhereClause
	{
		int Supply<T>(bool express) where T : IChocolateDispenser;
	}

	public interface IServiceWithMockRegistryMembers
	{
		// ReSharper disable once InconsistentNaming
		string MockRegistry_1 { get; }
		event EventHandler MockRegistry;
		int MockolateMockRegistry(bool value);
	}

	public sealed class Nested
	{
		public sealed class Nested2
		{
			public interface IDoubleNestedChocolateShop
			{
				bool IsOpen { get; }
			}
		}
	}

	public sealed class SealedChocolateBar
	{
	}
}

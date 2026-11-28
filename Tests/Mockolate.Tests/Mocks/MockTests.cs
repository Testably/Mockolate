using Mockolate.TestHelpers;

namespace Mockolate.Tests.Mocks;

public sealed partial class MockTests
{
	[Test]
	public async Task Create_WithSetups_ShouldApplySetups()
	{
		IMyService mock = IMyService.CreateMock(setup =>
		{
			setup.Multiply(It.Is(1), It.IsAny<int?>()).Returns(2);
			setup.Multiply(It.Is(2), It.IsAny<int?>()).Returns(4);
			setup.Multiply(It.Is(3), It.IsAny<int?>()).Returns(8);
		});

		int result1 = mock.Multiply(1, null);
		int result2 = mock.Multiply(2, null);
		int result3 = mock.Multiply(3, null);

		await That(result1).IsEqualTo(2);
		await That(result2).IsEqualTo(4);
		await That(result3).IsEqualTo(8);
	}

	[Test]
	public async Task WithDoubleNestedInterface_ShouldApplySetups()
	{
		Nested.Nested2.IMyDoubleNestedService sut = Nested.Nested2.IMyDoubleNestedService.CreateMock();
		sut.Mock.Setup.IsValid.InitializeWith(true);

		bool result = sut.IsValid;

		await That(result).IsTrue();
	}

	[Test]
	public async Task GenericMethodWithWhereClause_ShouldSupportSetupAndVerification()
	{
		IMyServiceWithGenericMethodsWithWhereClause sut = IMyServiceWithGenericMethodsWithWhereClause.CreateMock();

		sut.Mock.Setup.MyMethod<IChocolateDispenser>(It.IsTrue()).Returns(3);

		int result = sut.MyMethod<IChocolateDispenser>(true);

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.MyMethod<IChocolateDispenser>(It.IsTrue())).Once();
	}

	[Test]
	public async Task GenericMethodWithWhereClause_WhenImplementingAdditionalInterface_ShouldSupportSetupAndVerification()
	{
		IChocolateDispenser sut = IChocolateDispenser.CreateMock()
			.Implementing<IMyServiceWithGenericMethodsWithWhereClause>();
		IMyServiceWithGenericMethodsWithWhereClause service = (IMyServiceWithGenericMethodsWithWhereClause)sut;

		sut.Mock.As<IMyServiceWithGenericMethodsWithWhereClause>().Setup.MyMethod<IChocolateDispenser>(It.IsTrue()).Returns(3);

		int result = service.MyMethod<IChocolateDispenser>(true);

		await That(result).IsEqualTo(3);
		await That(sut.Mock.As<IMyServiceWithGenericMethodsWithWhereClause>().Verify.MyMethod<IChocolateDispenser>(It.IsTrue())).Once();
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
		IChocolateDispenser sut = IChocolateDispenser.CreateMock().Implementing<IMyService>();

		string result = ((IMock)sut).ToString();

		await That(result).IsEqualTo("Mockolate.TestHelpers.IChocolateDispenser mock that also implements Mockolate.Tests.Mocks.MockTests.IMyService");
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
		MyInterfaceWithMockAndMockolate_MockProperty sut = MyInterfaceWithMockAndMockolate_MockProperty.CreateMock();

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
		MyInterfaceWithMockProperty sut = MyInterfaceWithMockProperty.CreateMock();

		sut.Mockolate_Mock.Setup.Mock.Returns(4);

		int result = sut.Mock;

		await That(result).IsEqualTo(4);
	}

	[Test]
	public async Task WithConstructorParameters_ShouldBeAccessibleViaMock()
	{
		MyBaseClassWithConstructor sut = MyBaseClassWithConstructor.CreateMock(["foo",]);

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

	public interface MyInterfaceWithMockProperty
	{
		int Mock { get; }
	}

	public interface MyInterfaceWithMockAndMockolate_MockProperty
	{
		int Mock { get; }
		bool Mockolate_Mock { get; }
		string Mockolate_Mock__1 { get; }
	}

	public class MyServiceBaseWithVirtualCallsInConstructor
	{
		// ReSharper disable VirtualMemberCallInConstructor
		public MyServiceBaseWithVirtualCallsInConstructor()
		{
			int[] values = VirtualMethod();
			VirtualProperty = values[0];
		}
		// ReSharper restore VirtualMemberCallInConstructor

		public virtual int VirtualProperty { get; set; }

		public virtual int[] VirtualMethod() => [1, 2,];
	}

	public class MyServiceBaseWithMultipleConstructors
	{
		// ReSharper disable once UnusedParameter.Local
		public MyServiceBaseWithMultipleConstructors(int initialValue)
		{
		}

		// ReSharper disable once UnusedParameter.Local
		public MyServiceBaseWithMultipleConstructors(DateTime initialValue)
		{
		}
	}

	public interface IMyService
	{
		bool? IsValid { get; set; }
		int Counter { get; set; }

		int Multiply(int value, int? multiplier);

		int Subtract(int minuend, int? subtrahend);

		int Subtract(int minuend, int? subtrahend, bool flag);

		void SetIsValid(bool isValid, Func<bool>? predicate);
	}

	public class MyBaseClassWithConstructor
	{
		public MyBaseClassWithConstructor(string text)
		{
			Text = text;
		}

		// ReSharper disable once UnassignedGetOnlyAutoProperty
		public int Number { get; }
		public string Text { get; }
		public virtual string VirtualMethod() => Text;
	}

	public class MyBaseClassWithoutConstructor
	{
		private MyBaseClassWithoutConstructor()
		{
		}

		// ReSharper disable once UnassignedGetOnlyAutoProperty
		public int Number { get; }
	}

	public class MyBaseClassWithMultipleConstructors
	{
		public MyBaseClassWithMultipleConstructors(string text)
		{
			Text = text;
		}

		public MyBaseClassWithMultipleConstructors(int number, string text = "default")
		{
			Number = number;
			Text = text;
		}

		public int Number { get; }
		public string Text { get; }
		public virtual string VirtualMethod() => Text;
	}

	public class MyBaseClassWithDecimalDefault
	{
		public MyBaseClassWithDecimalDefault(decimal price = 19.95m)
		{
			Price = price;
		}

		public decimal Price { get; }
	}

	public interface IMyServiceWithGenericMethodsWithWhereClause
	{
		int MyMethod<T>(bool flag) where T : IChocolateDispenser;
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
			public interface IMyDoubleNestedService
			{
				bool IsValid { get; }
			}
		}
	}

	public sealed class MySealedClass
	{
	}
}

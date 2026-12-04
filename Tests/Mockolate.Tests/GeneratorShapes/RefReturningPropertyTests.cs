using System;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class RefReturningPropertyTests
{
	[Test]
	public async Task WithInterface_ShouldSetUpAndVerifyTheGetter()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();
		sut.Mock.Setup.Value.Returns(1);
		sut.Mock.Setup.Name.Returns("foo");
		sut.Mock.Setup[It.Is(2)].Returns(3);
		sut.Mock.Setup[It.IsAny<string>(), It.Is(4)].Returns("bar");

		int value = sut.Value;
		string name = sut.Name;
		int indexed = sut[2];
		string named = sut["baz", 4];

		await That(value).IsEqualTo(1);
		await That(name).IsEqualTo("foo");
		await That(indexed).IsEqualTo(3);
		await That(named).IsEqualTo("bar");
		await That(sut.Mock.Verify.Value.Got()).Once();
		await That(sut.Mock.Verify.Name.Got()).Once();
		await That(sut.Mock.Verify[2].Got()).Once();
		await That(sut.Mock.Verify[3].Got()).Never();
		await That(sut.Mock.Verify["baz", 4].Got()).Once();
	}

	[Test]
	public async Task WithInterface_WhenNotSetUp_ShouldReturnTheDefaultValue()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();

		int value = sut.Value;
		string name = sut.Name;
		int indexed = sut[1];

		await That(value).IsEqualTo(0);
		await That(name).IsEqualTo("");
		await That(indexed).IsEqualTo(0);
	}

	[Test]
	public async Task WithInterface_WhenInitialized_ShouldReturnTheInitialValue()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();
		sut.Mock.Setup.Value.InitializeWith(5);

		int value = sut.Value;

		await That(value).IsEqualTo(5);
	}

	[Test]
	public async Task WithInterface_WhenThrowing_ShouldThrow()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();
		sut.Mock.Setup.Value.Throws<InvalidOperationException>();

		void Act() => _ = sut.Value;

		await That(Act).Throws<InvalidOperationException>();
	}

	[Test]
	public async Task WithInterface_ShouldReturnAReferenceToTheStoredValue()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();
		sut.Mock.Setup.Value.Returns(1).Returns(2);

		(int first, int afterSecondRead, int afterWrite) = Act(sut);

		await That(first).IsEqualTo(1);
		await That(afterSecondRead).IsEqualTo(2).Because("the next read overwrites the stored value");
		await That(afterWrite).IsEqualTo(42).Because("both references point at the same location");

		static (int, int, int) Act(IRefReturningProperties sut)
		{
			ref int firstReference = ref sut.Value;
			int first = firstReference;
			ref int secondReference = ref sut.Value;
			int afterSecondRead = firstReference;
			secondReference = 42;
			return (first, afterSecondRead, firstReference);
		}
	}

	[Test]
	public async Task WithInterface_ShouldNotSeeAWriteThroughTheReferenceInTheNextRead()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();
		sut.Mock.Setup.Value.InitializeWith(1);

		int result = Act(sut);

		await That(result).IsEqualTo(1).Because("each read stores the value of the setup again");

		static int Act(IRefReturningProperties sut)
		{
			sut.Value = 42;
			return sut.Value;
		}
	}

	[Test]
	public async Task WithInterface_ShouldStoreTheValuePerMemberAndMock()
	{
		IRefReturningProperties sut1 = IRefReturningProperties.CreateMock();
		IRefReturningProperties sut2 = IRefReturningProperties.CreateMock();
		sut1.Mock.Setup.Value.Returns(1);
		sut1.Mock.Setup[It.IsAny<int>()].Returns(2);
		sut2.Mock.Setup.Value.Returns(3);

		(int value1, int indexed1, int value2) = Act(sut1, sut2);

		await That(value1).IsEqualTo(1);
		await That(indexed1).IsEqualTo(2);
		await That(value2).IsEqualTo(3);

		static (int, int, int) Act(IRefReturningProperties sut1, IRefReturningProperties sut2)
		{
			ref int value1 = ref sut1.Value;
			ref int indexed1 = ref sut1[0];
			ref int value2 = ref sut2.Value;
			return (value1, indexed1, value2);
		}
	}

	[Test]
	public async Task WithIndexer_ShouldShareOneLocationForAllKeys()
	{
		IRefReturningProperties sut = IRefReturningProperties.CreateMock();
		sut.Mock.Setup[It.Is(1)].Returns(10);
		sut.Mock.Setup[It.Is(2)].Returns(20);

		(int first, int second) = Act(sut);

		await That(first).IsEqualTo(20).Because("the read with the second key overwrites the stored value");
		await That(second).IsEqualTo(20);

		static (int, int) Act(IRefReturningProperties sut)
		{
			ref int first = ref sut[1];
			ref int second = ref sut[2];
			return (first, second);
		}
	}

	[Test]
	public async Task WithGenericInterface_ShouldSetUpAndVerifyTheGetter()
	{
		IRefReturningProperties<string> sut = IRefReturningProperties<string>.CreateMock();
		sut.Mock.Setup.Value.Returns("foo");
		sut.Mock.Setup[It.IsAny<int>()].Returns("bar");

		string value = sut.Value;
		string indexed = sut[1];

		await That(value).IsEqualTo("foo");
		await That(indexed).IsEqualTo("bar");
		await That(sut.Mock.Verify.Value.Got()).Once();
		await That(sut.Mock.Verify[1].Got()).Once();
	}

	[Test]
	public async Task WithClass_ShouldSetUpAndVerifyTheGetter()
	{
		RefReturningPropertiesBase sut = RefReturningPropertiesBase.CreateMock();
		sut.Mock.Setup.Value.Returns(1);
		sut.Mock.Setup.Name.Returns("foo");
		sut.Mock.Setup[It.IsAny<int>()].Returns(2);
		sut.Mock.SetupProtected.ProtectedValue.Returns(3);
		sut.Mock.SetupProtected[It.IsAny<long>()].Returns(4);

		int value = sut.Value;
		string name = sut.Name;
		int indexed = sut[1];
		int protectedValue = sut.CallProtectedValue();
		int protectedIndexed = sut.CallProtectedIndexer(5L);

		await That(value).IsEqualTo(1);
		await That(name).IsEqualTo("foo");
		await That(indexed).IsEqualTo(2);
		await That(protectedValue).IsEqualTo(3);
		await That(protectedIndexed).IsEqualTo(4);
		await That(sut.Mock.Verify.Value.Got()).Once();
		await That(sut.Mock.Verify.Name.Got()).Once();
		await That(sut.Mock.Verify[1].Got()).Once();
		await That(sut.Mock.VerifyProtected.ProtectedValue.Got()).Once();
		await That(sut.Mock.VerifyProtected[5L].Got()).Once();
	}

	[Test]
	public async Task WithClass_WhenNotSetUp_ShouldReturnACopyOfTheValueOfTheBaseClass()
	{
		RefReturningPropertiesBase sut = RefReturningPropertiesBase.CreateMock();

		(int value, string name, int indexed, int baseValue) = Act(sut);

		await That(value).IsEqualTo(7);
		await That(name).IsEqualTo("base");
		await That(indexed).IsEqualTo(7);
		await That(baseValue).IsEqualTo(7).Because("the mock returns a reference to its own location");

		static (int, string, int, int) Act(RefReturningPropertiesBase sut)
		{
			ref int reference = ref sut.VirtualValue;
			int value = reference;
			string name = sut.VirtualName;
			int indexed = sut["foo"];
			reference = 42;
			return (value, name, indexed, sut.BaseValue);
		}
	}

	[Test]
	public async Task WithClass_WhenSetUp_ShouldReturnTheSetupValueInsteadOfTheValueOfTheBaseClass()
	{
		RefReturningPropertiesBase sut = RefReturningPropertiesBase.CreateMock();
		sut.Mock.Setup.VirtualValue.Returns(1);
		sut.Mock.Setup.VirtualName.Returns("foo");
		sut.Mock.Setup[It.IsAny<string>()].Returns(2);

		int value = sut.VirtualValue;
		string name = sut.VirtualName;
		int indexed = sut["bar"];

		await That(value).IsEqualTo(1);
		await That(name).IsEqualTo("foo");
		await That(indexed).IsEqualTo(2);
		await That(sut.Mock.Verify.VirtualValue.Got()).Once();
		await That(sut.Mock.Verify["bar"].Got()).Once();
	}

	[Test]
	public async Task WithClass_WhenWrapping_ShouldReturnACopyOfTheValueOfTheWrappedInstance()
	{
		RefReturningPropertiesBase wrapped = RefReturningPropertiesBase.CreateMock();
		wrapped.Mock.Setup.VirtualValue.Returns(1);
		RefReturningPropertiesBase sut = RefReturningPropertiesBase.CreateMock().Wrapping(wrapped);

		int value = sut.VirtualValue;

		await That(value).IsEqualTo(1);
		await That(sut.Mock.Verify.VirtualValue.Got()).Once();
	}

	[Test]
	public async Task WithAdditionalInterface_ShouldStoreTheValuePerInterface()
	{
		IRefReturningPropertiesSibling sut = IRefReturningPropertiesSibling.CreateMock()
			.Implementing<IRefReturningProperties>();
		sut.Mock.Setup.Value.Returns(1);
		sut.Mock.As<IRefReturningProperties>().Setup.Value.Returns(2);
		sut.Mock.Setup[It.IsAny<int>()].Returns("foo");

		(int sibling, int additional) = Act(sut);
		string indexed = sut[1];

		await That(sibling).IsEqualTo(1);
		await That(additional).IsEqualTo(2);
		await That(indexed).IsEqualTo("foo");
		await That(sut.Mock.Verify.Value.Got()).Once();
		await That(sut.Mock.As<IRefReturningProperties>().Verify.Value.Got()).Once();

		static (int, int) Act(IRefReturningPropertiesSibling sut)
		{
			ref int sibling = ref sut.Value;
			ref int additional = ref ((IRefReturningProperties)sut).Value;
			return (sibling, additional);
		}
	}

	[Test]
	public async Task WithClassAndAdditionalInterface_ShouldStoreTheValuePerType()
	{
		RefReturningPropertiesBase sut = RefReturningPropertiesBase.CreateMock()
			.Implementing<IRefReturningProperties>();
		sut.Mock.Setup.Value.Returns(1);
		sut.Mock.As<IRefReturningProperties>().Setup.Value.Returns(2);

		(int fromClass, int fromInterface) = Act(sut);

		await That(fromClass).IsEqualTo(1);
		await That(fromInterface).IsEqualTo(2);

		static (int, int) Act(RefReturningPropertiesBase sut)
		{
			ref int fromClass = ref sut.Value;
			ref int fromInterface = ref ((IRefReturningProperties)sut).Value;
			return (fromClass, fromInterface);
		}
	}

	[Test]
	public async Task WithClashingNames_ShouldStoreTheValuePerMember()
	{
		IRefReturningPropertyNameClashes sut = IRefReturningPropertyNameClashes.CreateMock();
		sut.Mock.Setup[It.IsAny<int>()].Returns(1);
		sut.Mock.Setup[It.IsAny<string>()].Returns("foo");
		sut.Mock.Setup.Value.Returns(2);
		sut.Mock.Setup._refReturnStorage_global__Mockolate_Tests_GeneratorCoverage_IRefReturningPropertyNameClashes_Value
			.Returns(3);

		(int indexed, string named, int value) = Act(sut);
		int clash = sut._refReturnStorage_global__Mockolate_Tests_GeneratorCoverage_IRefReturningPropertyNameClashes_Value;

		await That(indexed).IsEqualTo(1);
		await That(named).IsEqualTo("foo");
		await That(value).IsEqualTo(2);
		await That(clash).IsEqualTo(3);

		static (int, string, int) Act(IRefReturningPropertyNameClashes sut)
		{
			ref int indexed = ref sut[1];
			ref string named = ref sut["bar"];
			ref int value = ref sut.Value;
			return (indexed, named, value);
		}
	}

#pragma warning disable Mockolate0003 // Ref-struct usage is not supported on this compilation
	[Test]
	public async Task WithRefStruct_ShouldThrowNotSupported()
	{
		IRefStructRefReturningProperties sut = IRefStructRefReturningProperties.CreateMock();

		void ActBuffer() => _ = sut.Buffer;
		void ActText() => _ = sut.Text;
		void ActIndexer() => _ = sut[1];

		await That(ActBuffer).Throws<NotSupportedException>()
			.WithMessage("*properties returning a ref struct by reference are not supported*").AsWildcard();
		await That(ActText).Throws<NotSupportedException>()
			.WithMessage("*properties returning a ref struct by reference are not supported*").AsWildcard();
		await That(ActIndexer).Throws<NotSupportedException>()
			.WithMessage("*indexers returning a ref struct by reference are not supported*").AsWildcard();
	}

	[Test]
	public async Task WithRefStruct_ShouldStillSetUpAndVerifyTheOtherMembers()
	{
		IRefStructRefReturningProperties sut = IRefStructRefReturningProperties.CreateMock();
		sut.Mock.Setup.Count.Returns(3);

		int result = sut.Count;

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.Count.Got()).Once();
	}
#pragma warning restore Mockolate0003

#if NET10_0_OR_GREATER
	[Test]
	public async Task WithStaticAbstractProperty_ShouldSetUpAndVerifyTheGetter()
	{
		IStaticRefReturningProperties sut = IStaticRefReturningProperties.CreateMock();
		sut.Mock.SetupStatic.Value.Returns(1);
		sut.Mock.SetupStatic.Name.Returns("foo");

		(int value, string name, int afterWrite) = Act<Mock.IStaticRefReturningProperties>();

		await That(value).IsEqualTo(1);
		await That(name).IsEqualTo("foo");
		await That(afterWrite).IsEqualTo(42);
		await That(sut.Mock.VerifyStatic.Value.Got()).Once();
		await That(sut.Mock.VerifyStatic.Name.Got()).Once();

		static (int, string, int) Act<T>()
			where T : IStaticRefReturningProperties
		{
			ref int value = ref T.Value;
			int result = value;
			string name = T.Name;
			value = 42;
			return (result, name, value);
		}
	}

	[Test]
	public async Task WithRefStructKey_ShouldSetUpTheGetterAndReturnAReference()
	{
		IRefReturningPropertiesWithRefStructKey sut = IRefReturningPropertiesWithRefStructKey.CreateMock();
		sut.Mock.Setup[It.IsAnyRefStruct<Packet>()].Returns(1);
		sut.Mock.Setup[It.IsAnyRefStruct<Packet>(), It.IsAny<int>()].Returns("foo");

		(int value, string name, int afterWrite) = Act(sut);

		await That(value).IsEqualTo(1);
		await That(name).IsEqualTo("foo");
		await That(afterWrite).IsEqualTo(42);

		static (int, string, int) Act(IRefReturningPropertiesWithRefStructKey sut)
		{
			ref int value = ref sut[new Packet(1)];
			int result = value;
			string name = sut[new Packet(2), 3];
			value = 42;
			return (result, name, value);
		}
	}
#endif
}

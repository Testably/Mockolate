using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class GenericRefReturnTests
{
	[Test]
	public async Task WithInterface_ShouldSetUpAndVerifyEachTypeArgumentSeparately()
	{
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.Setup.Get<string>().Returns("foo");

		int number = sut.Get<int>();
		string text = sut.Get<string>();
		long unset = sut.Get<long>();

		await That(number).IsEqualTo(1);
		await That(text).IsEqualTo("foo");
		await That(unset).IsEqualTo(0L);
		await That(sut.Mock.Verify.Get<int>()).Once();
		await That(sut.Mock.Verify.Get<string>()).Once();
		await That(sut.Mock.Verify.Get<long>()).Once();
		await That(sut.Mock.Verify.Get<double>()).Never();
	}

	[Test]
	public async Task WithInterface_ShouldReturnAReferenceToTheStoredValue()
	{
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.Get<int>().Returns(1).Returns(2);

		(int first, int afterSecondCall, int afterWrite) = Act(sut);

		await That(first).IsEqualTo(1);
		await That(afterSecondCall).IsEqualTo(2).Because("the next call overwrites the stored value");
		await That(afterWrite).IsEqualTo(42).Because("both references point at the same location");

		static (int, int, int) Act(IGenericRefReturns sut)
		{
			ref int firstReference = ref sut.Get<int>();
			int first = firstReference;
			ref int secondReference = ref sut.Get<int>();
			int afterSecondCall = firstReference;
			secondReference = 42;
			return (first, afterSecondCall, firstReference);
		}
	}

	[Test]
	public async Task WithInterface_ShouldStoreTheValuePerTypeArgument()
	{
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.Setup.Get<long>().Returns(2L);
		sut.Mock.Setup.Get<string>().Returns("foo");

		(int number, string text, int numberAfterWrite) = Act(sut);

		await That(number).IsEqualTo(1);
		await That(text).IsEqualTo("foo");
		await That(numberAfterWrite).IsEqualTo(42)
			.Because("the calls with other type arguments in between keep the location of this type argument");

		static (int, string, int) Act(IGenericRefReturns sut)
		{
			ref int numberReference = ref sut.Get<int>();
			ref string text = ref sut.Get<string>();
			sut.Get<long>() = 3L;
			int number = numberReference;
			sut.Get<int>() = 42;
			return (number, text, numberReference);
		}
	}

	[Test]
	public async Task WithInterface_ShouldStoreTheValuePerMock()
	{
		IGenericRefReturns sut1 = IGenericRefReturns.CreateMock();
		IGenericRefReturns sut2 = IGenericRefReturns.CreateMock();
		sut1.Mock.Setup.Get<int>().Returns(1);
		sut2.Mock.Setup.Get<int>().Returns(2);

		(int first, int second) = Act(sut1, sut2);

		await That(first).IsEqualTo(1);
		await That(second).IsEqualTo(2);

		static (int, int) Act(IGenericRefReturns sut1, IGenericRefReturns sut2)
		{
			ref int first = ref sut1.Get<int>();
			ref int second = ref sut2.Get<int>();
			return (first, second);
		}
	}

	[Test]
	public async Task WithInterface_ShouldStoreTheValuePerMethod()
	{
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.Setup.Get<int>(It.IsAny<int>()).Returns(2);
		sut.Mock.Setup.Get<string, int>(It.IsAny<string>()).Returns(3);
		sut.Mock.Setup.Peek<int>().Returns(4);
		sut.Mock.Setup.GetStruct<int>().Returns(5);

		int[] result = Act(sut);

		await That(result).IsEqualTo([1, 2, 3, 4, 5,]);
		await That(sut.Mock.Verify.Get<int>(10)).Once();
		await That(sut.Mock.Verify.Get<string, int>("foo")).Once();
		await That(sut.Mock.Verify.Peek<int>()).Once();

		static int[] Act(IGenericRefReturns sut)
		{
			ref int first = ref sut.Get<int>();
			ref int second = ref sut.Get<int>(10);
			ref int third = ref sut.Get<string, int>("foo");
			ref readonly int fourth = ref sut.Peek<int>();
			ref int fifth = ref sut.GetStruct<int>();
			return [first, second, third, fourth, fifth,];
		}
	}

	[Test]
	public async Task WithInterface_ShouldReturnConstructedTypes()
	{
		List<int> list = [1, 2,];
		int[] array = [3, 4,];
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.GetList<int>().Returns(list);
		sut.Mock.Setup.GetArray<int>().Returns(array);
		sut.Mock.Setup.GetNullableStruct<int>().Returns(5);
		sut.Mock.Setup.GetOrDefault<int>().Returns(6);

		List<int> listResult = sut.GetList<int>();
		int[] arrayResult = sut.GetArray<int>();
		int? nullableResult = sut.GetNullableStruct<int>();
		int defaultResult = sut.GetOrDefault<int>();

		await That(listResult).IsSameAs(list);
		await That(arrayResult).IsSameAs(array);
		await That(nullableResult).IsEqualTo(5);
		await That(defaultResult).IsEqualTo(6);
	}

	[Test]
	public async Task WithInterface_WhenTheTypeParameterIsConstrained_ShouldReturnTheSetupValue()
	{
		InvalidOperationException exception = new("foo");
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.GetStruct<int>().Returns(1);
		sut.Mock.Setup.GetClass<string>().Returns("class");
		sut.Mock.Setup.GetNullableClass<string>().Returns("nullable");
		sut.Mock.Setup.GetUnmanaged<long>().Returns(2L);
		sut.Mock.Setup.GetNotNull<string>().Returns("notnull");
		sut.Mock.Setup.GetNew<DateTime>().Returns(DateTime.MaxValue);
		sut.Mock.Setup.GetException<InvalidOperationException>().Returns(exception);
		sut.Mock.Setup.GetComparable<int>().Returns(3);

		int structResult = sut.GetStruct<int>();
		string classResult = sut.GetClass<string>();
		string? nullableClassResult = sut.GetNullableClass<string>();
		long unmanagedResult = sut.GetUnmanaged<long>();
		string notNullResult = sut.GetNotNull<string>();
		DateTime newResult = sut.GetNew<DateTime>();
		InvalidOperationException exceptionResult = sut.GetException<InvalidOperationException>();
		int comparableResult = sut.GetComparable<int>();

		await That(structResult).IsEqualTo(1);
		await That(classResult).IsEqualTo("class");
		await That(nullableClassResult).IsEqualTo("nullable");
		await That(unmanagedResult).IsEqualTo(2L);
		await That(notNullResult).IsEqualTo("notnull");
		await That(newResult).IsEqualTo(DateTime.MaxValue);
		await That(exceptionResult).IsSameAs(exception);
		await That(comparableResult).IsEqualTo(3);
	}

	[Test]
	public async Task WithInterface_WhenTheMethodIsNotGeneric_ShouldStillReturnAReferenceToTheStoredValue()
	{
		IGenericRefReturns sut = IGenericRefReturns.CreateMock();
		sut.Mock.Setup.GetCount().Returns(1);

		int result = Act(sut);

		await That(result).IsEqualTo(42);

		static int Act(IGenericRefReturns sut)
		{
			ref int reference = ref sut.GetCount();
			sut.GetCount() = 42;
			return reference;
		}
	}

	[Test]
	public async Task WithInterface_ShouldNotKeepTheMockAlive()
	{
		WeakReference reference = CreateAndUse();

		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();

		await That(reference.IsAlive).IsFalse();

		[MethodImpl(MethodImplOptions.NoInlining)]
		static WeakReference CreateAndUse()
		{
			IGenericRefReturns sut = IGenericRefReturns.CreateMock();
			// The stored value references the mock, which must not keep the mock alive either.
			sut.Mock.Setup.Get<IGenericRefReturns>().Returns(sut);
			_ = sut.Get<IGenericRefReturns>();
			return new WeakReference(sut);
		}
	}

	[Test]
	public async Task WithInterface_WhenWrapping_ShouldReturnACopyOfTheValueOfTheWrappedInstance()
	{
		IGenericRefReturnsSibling sut = IGenericRefReturnsSibling.CreateMock().Wrapping(new WrappedSibling());

		(int result, int peeked, int wrappedValue) = Act(sut);

		await That(result).IsEqualTo(7);
		await That(peeked).IsEqualTo(7);
		await That(wrappedValue).IsEqualTo(7).Because("the mock returns a reference to its own location");
		await That(sut.Mock.Verify.Get<int>()).Once();

		static (int, int, int) Act(IGenericRefReturnsSibling sut)
		{
			GenericRefReturnsBase.Storage<int>.Value = 7;
			ref int reference = ref sut.Get<int>();
			int result = reference;
			int peeked = sut.PeekSibling<int>();
			reference = 42;
			return (result, peeked, GenericRefReturnsBase.Storage<int>.Value);
		}
	}

	[Test]
	public async Task WithGenericInterface_ShouldCombineTheTypeParametersOfTheTypeAndTheMethod()
	{
		KeyValuePair<int, string> pair = new(1, "foo");
		IGenericRefReturns<int> sut = IGenericRefReturns<int>.CreateMock();
		sut.Mock.Setup.Get().Returns(1);
		sut.Mock.Setup.Get<string>().Returns("foo");
		sut.Mock.Setup.GetPair<string>().Returns(pair);
		sut.Mock.Setup.GetShadowed<string>().Returns("shadowed");

		int typeResult = sut.Get();
		string methodResult = sut.Get<string>();
		KeyValuePair<int, string> pairResult = sut.GetPair<string>();
		string shadowedResult = sut.GetShadowed<string>();

		await That(typeResult).IsEqualTo(1);
		await That(methodResult).IsEqualTo("foo");
		await That(pairResult).IsEqualTo(pair);
		await That(shadowedResult).IsEqualTo("shadowed");
		await That(sut.Mock.Verify.Get()).Once();
		await That(sut.Mock.Verify.Get<string>()).Once();
		await That(sut.Mock.Verify.GetPair<string>()).Once();
		await That(sut.Mock.Verify.GetShadowed<string>()).Once();
	}

	[Test]
	public async Task WithClass_ShouldSetUpAndVerifyEachTypeArgumentSeparately()
	{
		GenericRefReturnsBase sut = GenericRefReturnsBase.CreateMock();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.Setup.Get<string>().Returns("foo");
		sut.Mock.Setup.Peek<int>().Returns(2);
		sut.Mock.SetupProtected.GetProtected<int>().Returns(3);

		int number = sut.Get<int>();
		string text = sut.Get<string>();
		int peeked = sut.Peek<int>();
		int protectedResult = sut.CallGetProtected<int>();

		await That(number).IsEqualTo(1);
		await That(text).IsEqualTo("foo");
		await That(peeked).IsEqualTo(2);
		await That(protectedResult).IsEqualTo(3);
		await That(sut.Mock.Verify.Get<int>()).Once();
		await That(sut.Mock.Verify.Get<string>()).Once();
		await That(sut.Mock.Verify.Peek<int>()).Once();
		await That(sut.Mock.VerifyProtected.GetProtected<int>()).Once();
	}

	[Test]
	public async Task WithClass_WhenNotSetUp_ShouldReturnACopyOfTheValueOfTheBaseClass()
	{
		GenericRefReturnsBase sut = GenericRefReturnsBase.CreateMock();

		(int result, int peeked, int baseValue) = Act(sut);

		await That(result).IsEqualTo(7);
		await That(peeked).IsEqualTo(7);
		await That(baseValue).IsEqualTo(7).Because("the mock returns a reference to its own location");

		static (int, int, int) Act(GenericRefReturnsBase sut)
		{
			GenericRefReturnsBase.Storage<int>.Value = 7;
			ref int reference = ref sut.GetVirtual<int>();
			int result = reference;
			int peeked = sut.PeekVirtual<int>();
			reference = 42;
			return (result, peeked, GenericRefReturnsBase.Storage<int>.Value);
		}
	}

	[Test]
	public async Task WithClass_WhenSetUp_ShouldReturnTheSetupValueInsteadOfTheValueOfTheBaseClass()
	{
		GenericRefReturnsBase sut = GenericRefReturnsBase.CreateMock();
		sut.Mock.Setup.GetVirtual<int>().Returns(1);
		sut.Mock.Setup.PeekVirtual<int>().Returns(2);

		int result = sut.GetVirtual<int>();
		int peeked = sut.PeekVirtual<int>();

		await That(result).IsEqualTo(1);
		await That(peeked).IsEqualTo(2);
	}

	[Test]
	public async Task WithGenericClass_ShouldCombineTheTypeParametersOfTheTypeAndTheMethod()
	{
		Dictionary<string, int> lookup = new() { ["foo"] = 1, };
		GenericRefReturnsBase<string> sut = GenericRefReturnsBase<string>.CreateMock();
		sut.Mock.Setup.Get().Returns("type");
		sut.Mock.Setup.Get<int>().Returns(2);
		sut.Mock.Setup.GetLookup<int>().Returns(lookup);

		string typeResult = sut.Get();
		int methodResult = sut.Get<int>();
		Dictionary<string, int> lookupResult = sut.GetLookup<int>();

		await That(typeResult).IsEqualTo("type");
		await That(methodResult).IsEqualTo(2);
		await That(lookupResult).IsSameAs(lookup);
	}

	[Test]
	public async Task WithAdditionalInterface_ShouldStoreTheValuePerInterface()
	{
		IGenericRefReturnsSibling sut = IGenericRefReturnsSibling.CreateMock().Implementing<IGenericRefReturns>();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.As<IGenericRefReturns>().Setup.Get<int>().Returns(2);

		(int sibling, int additional) = Act(sut);

		await That(sibling).IsEqualTo(1);
		await That(additional).IsEqualTo(2);
		await That(sut.Mock.Verify.Get<int>()).Once();
		await That(sut.Mock.As<IGenericRefReturns>().Verify.Get<int>()).Once();

		static (int, int) Act(IGenericRefReturnsSibling sut)
		{
			ref int sibling = ref sut.Get<int>();
			ref int additional = ref ((IGenericRefReturns)sut).Get<int>();
			return (sibling, additional);
		}
	}

	[Test]
	public async Task WithClassAndAdditionalInterface_ShouldStoreTheValuePerType()
	{
		GenericRefReturnsBase sut = GenericRefReturnsBase.CreateMock().Implementing<IGenericRefReturns>();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.As<IGenericRefReturns>().Setup.Get<int>(It.IsAny<int>()).Returns(2);
		sut.Mock.As<IGenericRefReturns>().Setup.GetList<int>().Returns([3,]);

		(int fromClass, int fromInterface) = Act(sut);
		List<int> list = ((IGenericRefReturns)sut).GetList<int>();

		await That(fromClass).IsEqualTo(1);
		await That(fromInterface).IsEqualTo(2);
		await That(list).IsEqualTo([3,]);

		static (int, int) Act(GenericRefReturnsBase sut)
		{
			ref int fromClass = ref sut.Get<int>();
			ref int fromInterface = ref ((IGenericRefReturns)sut).Get<int>(0);
			return (fromClass, fromInterface);
		}
	}

#if NET10_0_OR_GREATER
	[Test]
	public async Task WithStaticAbstractMethod_ShouldSetUpAndVerifyEachTypeArgumentSeparately()
	{
		IStaticGenericRefReturns sut = IStaticGenericRefReturns.CreateMock();
		sut.Mock.SetupStatic.Get<int>().Returns(1);
		sut.Mock.SetupStatic.Get<string>().Returns("foo");
		sut.Mock.SetupStatic.Get<int>(It.IsAny<int>()).Returns(2);
		sut.Mock.SetupStatic.Peek<int>().Returns(3);

		(int number, string text, int indexed, int peeked) = Act<Mock.IStaticGenericRefReturns>();

		await That(number).IsEqualTo(1);
		await That(text).IsEqualTo("foo");
		await That(indexed).IsEqualTo(2);
		await That(peeked).IsEqualTo(3);
		await That(sut.Mock.VerifyStatic.Get<int>()).Once();
		await That(sut.Mock.VerifyStatic.Get<string>()).Once();
		await That(sut.Mock.VerifyStatic.Get<int>(5)).Once();
		await That(sut.Mock.VerifyStatic.Peek<int>()).Once();

		static (int, string, int, int) Act<T>()
			where T : IStaticGenericRefReturns
		{
			ref int number = ref T.Get<int>();
			ref string text = ref T.Get<string>();
			ref int indexed = ref T.Get<int>(5);
			ref readonly int peeked = ref T.Peek<int>();
			return (number, text, indexed, peeked);
		}
	}

	[Test]
	public async Task WithStaticAbstractMethod_ShouldReturnAReferenceToTheStoredValue()
	{
		IStaticGenericRefReturns sut = IStaticGenericRefReturns.CreateMock();
		sut.Mock.SetupStatic.Get<int>().Returns(1).Returns(2);

		(int first, int afterSecondCall, int afterWrite) = Act<Mock.IStaticGenericRefReturns>();

		await That(first).IsEqualTo(1);
		await That(afterSecondCall).IsEqualTo(2);
		await That(afterWrite).IsEqualTo(42);

		static (int, int, int) Act<T>()
			where T : IStaticGenericRefReturns
		{
			ref int firstReference = ref T.Get<int>();
			int first = firstReference;
			ref int secondReference = ref T.Get<int>();
			int afterSecondCall = firstReference;
			secondReference = 42;
			return (first, afterSecondCall, firstReference);
		}
	}

	[Test]
	public async Task WithRefStructParameter_ShouldReturnAReferenceToTheStoredValue()
	{
		IGenericRefReturnsWithRefStructParameter sut = IGenericRefReturnsWithRefStructParameter.CreateMock();
		sut.Mock.Setup.Get<int>(It.IsRefStruct<Packet>(packet => packet.Id == 1)).Returns(1);
		sut.Mock.Setup.Get<string>(It.IsAnyRefStruct<Packet>()).Returns("foo");
		sut.Mock.Setup.Peek<int>(It.IsAnyRefStruct<Packet>()).Returns(3);

		(int first, int afterWrite, int unmatched, string text, int peeked) = Act(sut);

		await That(first).IsEqualTo(1);
		await That(afterWrite).IsEqualTo(42).Because("both references point at the same location");
		await That(unmatched).IsEqualTo(0);
		await That(text).IsEqualTo("foo");
		await That(peeked).IsEqualTo(3);

		static (int, int, int, string, int) Act(IGenericRefReturnsWithRefStructParameter sut)
		{
			ref int firstReference = ref sut.Get<int>(new Packet(1));
			int first = firstReference;
			ref string text = ref sut.Get<string>(new Packet(1));
			sut.Get<int>(new Packet(1)) = 42;
			int afterWrite = firstReference;
			int unmatched = sut.Get<int>(new Packet(2));
			return (first, afterWrite, unmatched, text, sut.Peek<int>(new Packet(1)));
		}
	}

	[Test]
	public async Task WithRefStructParameter_WhenTheMethodIsNotGeneric_ShouldReturnAReferenceToTheStoredValue()
	{
		IGenericRefReturnsWithRefStructParameter sut = IGenericRefReturnsWithRefStructParameter.CreateMock();
		sut.Mock.Setup.GetCount(It.IsRefStruct<Packet>(packet => packet.Id == 1)).Returns(1);
		sut.Mock.Setup.PeekName(It.IsAnyRefStruct<Packet>()).Returns("foo");

		(int first, int afterWrite, int unmatched, string name) = Act(sut);

		await That(first).IsEqualTo(1);
		await That(afterWrite).IsEqualTo(42).Because("both references point at the same location");
		await That(unmatched).IsEqualTo(0);
		await That(name).IsEqualTo("foo");

		static (int, int, int, string) Act(IGenericRefReturnsWithRefStructParameter sut)
		{
			ref int firstReference = ref sut.GetCount(new Packet(1));
			int first = firstReference;
			sut.GetCount(new Packet(1)) = 42;
			int afterWrite = firstReference;
			int unmatched = sut.GetCount(new Packet(2));
			return (first, afterWrite, unmatched, sut.PeekName(new Packet(1)));
		}
	}
#endif

	private sealed class WrappedSibling : IGenericRefReturnsSibling
	{
		public ref T Get<T>() => ref GenericRefReturnsBase.Storage<T>.Value;

		public ref readonly T PeekSibling<T>() => ref GenericRefReturnsBase.Storage<T>.Value;
	}
}

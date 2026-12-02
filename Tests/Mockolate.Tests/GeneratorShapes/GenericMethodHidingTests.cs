using System.Collections.Generic;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class GenericMethodHidingTests
{
	[Test]
	public async Task WithInterface_ShouldSetUpAndVerifyTheHiddenMethodSeparately()
	{
		IGenericMethodHidingDerived sut = IGenericMethodHidingDerived.CreateMock();
		sut.Mock.Setup.Hidden<int>(It.IsAny<int>()).Returns("derived");
		sut.Mock.As<IGenericMethodHidingBase>().Setup.Hidden<int>(It.IsAny<int>()).Returns("base");

		string hiding = sut.Hidden(1);
		string hidden = ((IGenericMethodHidingBase)sut).Hidden(2);

		await That(hiding).IsEqualTo("derived");
		await That(hidden).IsEqualTo("base");
		await That(sut.Mock.Verify.Hidden(1)).Once();
		await That(sut.Mock.As<IGenericMethodHidingBase>().Verify.Hidden(2)).Once();
	}

	[Test]
	public async Task WithInterface_WhenTypeParametersAreRenamed_ShouldSetUpAndVerifyTheHiddenMethodSeparately()
	{
		IGenericMethodRenamedHidingDerived sut = IGenericMethodRenamedHidingDerived.CreateMock();
		sut.Mock.Setup.Hidden<int>(It.IsAny<int>()).Returns("derived");
		sut.Mock.As<IGenericMethodRenamedHidingBase>().Setup.Hidden<int>(It.IsAny<int>()).Returns("base");

		string hiding = sut.Hidden(1);
		string hidden = ((IGenericMethodRenamedHidingBase)sut).Hidden(2);

		await That(hiding).IsEqualTo("derived");
		await That(hidden).IsEqualTo("base");
		await That(sut.Mock.Verify.Hidden(1)).Once();
		await That(sut.Mock.As<IGenericMethodRenamedHidingBase>().Verify.Hidden(2)).Once();
	}

	[Test]
	public async Task WithSiblingInterfaces_WhenTypeParametersAreNamedDifferently_ShouldSetUpAndVerifyEachInterfaceSeparately()
	{
		IGenericMethodSiblings sut = IGenericMethodSiblings.CreateMock();
		sut.Mock.Setup.Get<int>().Returns(1);
		sut.Mock.As<IGenericMethodSiblingB>().Setup.Get<int>().Returns(2);
		sut.Mock.Setup.Format<int>(It.IsAny<List<int>>()).Returns("a");
		sut.Mock.As<IGenericMethodSiblingB>().Setup.Format<int>(It.IsAny<List<int>>()).Returns("b");

		int first = ((IGenericMethodSiblingA)sut).Get<int>();
		int second = ((IGenericMethodSiblingB)sut).Get<int>();
		string firstFormat = ((IGenericMethodSiblingA)sut).Format(new List<int>());
		string secondFormat = ((IGenericMethodSiblingB)sut).Format(new List<int>());

		await That(first).IsEqualTo(1);
		await That(second).IsEqualTo(2);
		await That(firstFormat).IsEqualTo("a");
		await That(secondFormat).IsEqualTo("b");
		await That(sut.Mock.Verify.Get<int>()).Once();
		await That(sut.Mock.As<IGenericMethodSiblingB>().Verify.Get<int>()).Once();
		await That(sut.Mock.Verify.Format<int>(It.IsAny<List<int>>())).Once();
		await That(sut.Mock.As<IGenericMethodSiblingB>().Verify.Format<int>(It.IsAny<List<int>>())).Once();
	}

	[Test]
	public async Task NewVirtualMethod_WhenTypeParametersAreRenamed_ShouldMockHidingMethodOnly()
	{
		GenericMethodHidingDerived sut = GenericMethodHidingDerived.CreateMock();
		sut.Mock.Setup.HiddenRenamed<int>(It.IsAny<int>()).Returns("mocked");

		string hiding = sut.HiddenRenamed(1);
		string hidden = ((GenericMethodHidingBase)sut).HiddenRenamed(2);

		await That(hiding).IsEqualTo("mocked");
		await That(hidden).IsEqualTo("base")
			.Because("the hidden base method cannot be overridden by the mock");
		await That(sut.Mock.Verify.HiddenRenamed<int>(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task NewMethod_ShouldNotOverrideHiddenBaseMethod()
	{
		GenericMethodHidingDerived sut = GenericMethodHidingDerived.CreateMock();

		string hiding = sut.Hidden(1);
		string hidden = ((GenericMethodHidingBase)sut).Hidden(1);

		await That(hiding).IsEqualTo("derived");
		await That(hidden).IsEqualTo("base")
			.Because("the hidden base method cannot be overridden by the mock");
	}

	[Test]
	public async Task NewVirtualMethod_ShouldMockHidingMethodOnly()
	{
		GenericMethodHidingDerived sut = GenericMethodHidingDerived.CreateMock();
		sut.Mock.Setup.HiddenVirtual<int>(It.IsAny<int>()).Returns("mocked");

		string hiding = sut.HiddenVirtual(1);
		string hidden = ((GenericMethodHidingBase)sut).HiddenVirtual(2);

		await That(hiding).IsEqualTo("mocked");
		await That(hidden).IsEqualTo("base")
			.Because("the hidden base method cannot be overridden by the mock");
		await That(sut.Mock.Verify.HiddenVirtual<int>(It.IsAny<int>())).Once();
	}

	[Test]
	public async Task NewVirtualMethod_WithGenericClass_ShouldMockHidingMethodOnly()
	{
		GenericMethodHidingDerived<int> sut = GenericMethodHidingDerived<int>.CreateMock();
		sut.Mock.Setup.Hidden<string>(It.IsAny<int>(), It.IsAny<string>()).Returns("mocked");

		string hiding = sut.Hidden(1, "a");
		string hidden = ((GenericMethodHidingBase<int>)sut).Hidden(2, "b");

		await That(hiding).IsEqualTo("mocked");
		await That(hidden).IsEqualTo("base")
			.Because("the hidden base method cannot be overridden by the mock");
		await That(sut.Mock.Verify.Hidden<string>(It.IsAny<int>(), It.IsAny<string>())).Once();
	}

	[Test]
	public async Task NewVirtualMethod_WithNestedTypeParameter_ShouldMockHidingMethodOnly()
	{
		GenericMethodHidingDerived sut = GenericMethodHidingDerived.CreateMock();
		sut.Mock.Setup.HiddenNested<int>(It.IsAny<List<int>>()).Returns("mocked");

		string hiding = sut.HiddenNested(new List<int>());
		string hidden = ((GenericMethodHidingBase)sut).HiddenNested(new List<int>());

		await That(hiding).IsEqualTo("mocked");
		await That(hidden).IsEqualTo("base")
			.Because("the hidden base method cannot be overridden by the mock");
		await That(sut.Mock.Verify.HiddenNested<int>(It.IsAny<List<int>>())).Once();
	}

	[Test]
	public async Task WithOverloadsThatDoNotHide_ShouldMockBothMethods()
	{
		GenericMethodHidingDerived sut = GenericMethodHidingDerived.CreateMock();
		sut.Mock.Setup.Arity<int>(It.IsAny<int>()).Returns("base arity");
		sut.Mock.Setup.Arity<int, string>(It.IsAny<int>()).Returns("derived arity");
		sut.Mock.Setup.Array<int>(It.IsAny<int[]>()).Returns("base array");
		sut.Mock.Setup.Array<int>(It.IsAny<int>()).Returns("derived array");

		string[] results =
		[
			sut.Arity<int>(1),
			sut.Arity<int, string>(1),
			sut.Array<int>(new[] { 1, }),
			sut.Array<int>(1),
		];

		await That(results).IsEqualTo(["base arity", "derived arity", "base array", "derived array",])
			.Because("a different number of type parameters or a different parameter type is an overload and not a hiding member");
	}
}

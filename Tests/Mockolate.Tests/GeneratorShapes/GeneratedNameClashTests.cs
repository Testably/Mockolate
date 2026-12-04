using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class GeneratedNameClashTests
{
	[Test]
	public async Task Class_WithInheritedMembersNamedLikeGeneratedMembers_ShouldKeepTheInheritedMembers()
	{
		GeneratedNameClashes sut = GeneratedNameClashes.CreateMock();

		await That(sut.MemberCount).IsEqualTo(1);
		await That(sut.MockRegistry).IsEqualTo(2);
		await That(GeneratedNameClashesBase.MockRegistryProvider).IsEqualTo(3);
		await That(sut.Mock).IsEqualTo(4);
		await That(sut.CreateInteractions()).IsEqualTo(5);
	}

	[Test]
	public async Task Class_WithMemberNamedProtected_ShouldSetUpProtectedMembersInTheSetupCallback()
	{
		GeneratedNameClashes sut = GeneratedNameClashes.CreateMock(setup => setup.SetupProtected.GetProtected().Returns(7));

		int result = sut.Protected;

		await That(result).IsEqualTo(7);
		await That(sut.Mockolate_Mock.Verify.Protected.Got()).Once();
		await That(sut.Mockolate_Mock.VerifyProtected.GetProtected()).Once();
	}

	[Test]
	public async Task Class_WithMemberNamedProtected_ShouldSetUpTheMember()
	{
		GeneratedNameClashes sut = GeneratedNameClashes.CreateMock(setup => setup.Protected.InitializeWith(8));

		int result = sut.Protected;

		await That(result).IsEqualTo(8);
	}

	[Test]
	public async Task Class_WithInheritedMembersNamedLikeGeneratedMembers_WhenImplementingAnInterface_ShouldSetUpItsMembers()
	{
		GeneratedNameClashes sut = GeneratedNameClashes.CreateMock().Implementing<IGeneratedNameClashes>();
		sut.Mockolate_Mock.As<IGeneratedNameClashes>().Setup.MemberCount.InitializeWith(9);
		sut.Mockolate_Mock.As<IGeneratedNameClashes>().Setup.Overloaded_2().Returns(8);

		int memberCount = ((IGeneratedNameClashes)sut).MemberCount;
		int overloaded = ((IGeneratedNameClashes)sut).Overloaded_2();

		await That(memberCount).IsEqualTo(9);
		await That(overloaded).IsEqualTo(8);
		await That(sut.MemberCount).IsEqualTo(1).Because("the field of the class is another member");
		await That(sut.Mockolate_Mock.As<IGeneratedNameClashes>().Verify.Overloaded_2()).Once();
	}

	[Test]
	public async Task Class_WithMemberOfItsName_ShouldBeSetupAndVerifiable()
	{
		Node node = new();
		Parent sut = Parent.CreateMock();
		sut.Mock.Setup.Parent.InitializeWith(node);

		Node? result = sut.Parent;

		await That(result).IsSameAs(node);
		await That(sut.Mock.Verify.Parent.Got()).Once();
	}

	[Test]
	public async Task Interface_WithMemberOfItsName_WhenAutoMocked_ShouldBeSetupAndVerifiable()
	{
		IGeneratedNameClashRoot root = IGeneratedNameClashRoot.CreateMock();
		Child sut = root.GetChild();
		sut.Mock.Setup.Child().Returns(3);

		int result = sut.Child();

		await That(result).IsEqualTo(3);
		await That(sut.Mock.Verify.Child()).Once();
	}

	[Test]
	public async Task WithMethodNamedMock_ShouldBeSetupAndVerifiableThroughMockolate_Mock()
	{
		IGeneratedNameClashes sut = IGeneratedNameClashes.CreateMock();
		sut.Mockolate_Mock.Setup.Mock<int>().Returns(5);

		int result = sut.Mock<int>();

		await That(result).IsEqualTo(5);
		await That(sut.Mockolate_Mock.Verify.Mock<int>()).Once();
	}

	[Test]
	public async Task Methods_WithNameOfTheIdOfAnOverload_ShouldBeSetupAndVerifiableSeparately()
	{
		IGeneratedNameClashes sut = IGeneratedNameClashes.CreateMock();
		sut.Mockolate_Mock.Setup.Overloaded(It.IsAny<int>()).Returns(1);
		sut.Mockolate_Mock.Setup.Overloaded(It.IsAny<string>()).Returns(2);
		sut.Mockolate_Mock.Setup.Overloaded_2().Returns(3);

		int[] results = [sut.Overloaded(0), sut.Overloaded("a"), sut.Overloaded("b"), sut.Overloaded_2(),];

		await That(results).IsEqualTo([1, 2, 2, 3,]);
		await That(sut.Mockolate_Mock.Verify.Overloaded(It.IsAny<int>())).Once();
		await That(sut.Mockolate_Mock.Verify.Overloaded(It.IsAny<string>())).Twice();
		await That(sut.Mockolate_Mock.Verify.Overloaded_2()).Once();
	}

	[Test]
	public async Task WithPropertiesNamedLikeGeneratedMembers_ShouldBeSetupAndVerifiable()
	{
		IGeneratedNameClashes sut = IGeneratedNameClashes.CreateMock();
		sut.Mockolate_Mock.Setup.MemberCount.InitializeWith(1);
		sut.Mockolate_Mock.Setup.CreateInteractions.InitializeWith(2);
		sut.Mockolate_Mock.Setup.MockRegistry.InitializeWith(3);
		sut.Mockolate_Mock.Setup.MockolateCreateRegistryFromBehavior.InitializeWith(4);
		sut.Mockolate_Mock.Setup.MemberId_Overloaded.InitializeWith(5);
		sut.Mockolate_Mock.Setup.PropertyAccess_MemberCount_Get.InitializeWith(6);

		int[] results =
		[
			sut.MemberCount, sut.CreateInteractions, sut.MockRegistry, sut.MockolateCreateRegistryFromBehavior,
			sut.MemberId_Overloaded, sut.PropertyAccess_MemberCount_Get,
		];

		await That(results).IsEqualTo([1, 2, 3, 4, 5, 6,]);
		await That(sut.Mockolate_Mock.Verify.MemberCount.Got()).Once();
		await That(sut.Mockolate_Mock.Verify.CreateInteractions.Got()).Once();
		await That(sut.Mockolate_Mock.Verify.MockRegistry.Got()).Once();
		await That(sut.Mockolate_Mock.Verify.MockolateCreateRegistryFromBehavior.Got()).Once();
		await That(sut.Mockolate_Mock.Verify.MemberId_Overloaded.Got()).Once();
		await That(sut.Mockolate_Mock.Verify.PropertyAccess_MemberCount_Get.Got()).Once();
	}

	[Test]
	public async Task RefReturningOverloads_ShouldBeSetupAndVerifiableSeparately()
	{
		IGeneratedNameClashes sut = IGeneratedNameClashes.CreateMock();
		sut.Mockolate_Mock.Setup.GetByRef(It.IsAny<int>()).Returns(1);
		sut.Mockolate_Mock.Setup.GetByRef(It.IsAny<string>()).Returns(2);

		int byInt = sut.GetByRef(0);
		int byString = sut.GetByRef("a");

		await That(byInt).IsEqualTo(1);
		await That(byString).IsEqualTo(2);
		await That(sut.Mockolate_Mock.Verify.GetByRef(It.IsAny<int>())).Once();
		await That(sut.Mockolate_Mock.Verify.GetByRef(It.IsAny<string>())).Once();
	}

#if NET10_0_OR_GREATER
	[Test]
	public async Task WithStaticPropertyNamedMockRegistryProvider_ShouldBeSetupAndVerifiable()
	{
		IStaticGeneratedNameClashes sut = IStaticGeneratedNameClashes.CreateMock();
		sut.Mock.SetupStatic.MockRegistryProvider.InitializeWith(5);

		int result = Call<Mock.IStaticGeneratedNameClashes>();

		await That(result).IsEqualTo(5);
		await That(sut.Mock.VerifyStatic.MockRegistryProvider.Got()).Once();

		static int Call<T>() where T : IStaticGeneratedNameClashes
			=> T.MockRegistryProvider;
	}

	[Test]
	public async Task StaticRefReturningMethod_ShouldBeSetupAndVerifiable()
	{
		IStaticAbstractMembers sut = IStaticAbstractMembers.CreateMock();
		sut.Mock.SetupStatic.AbstractStaticRefMethod().Returns(3);

		int result = Call<Mock.IStaticAbstractMembers>();

		await That(result).IsEqualTo(3);
		await That(sut.Mock.VerifyStatic.AbstractStaticRefMethod()).Once();

		static int Call<T>() where T : IStaticAbstractMembers
			=> T.AbstractStaticRefMethod();
	}
#endif
}

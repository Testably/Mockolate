using Mockolate.Exceptions;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.Mocks;

public sealed partial class MockTests
{
	public sealed class ConstructorArgumentTests
	{
		[Test]
		public async Task WithExplicitArguments_ShouldReturnThem()
		{
			IConstructorOtherDependency other = IConstructorOtherDependency.CreateMock();

			ConstructorDependencyOverloads sut = ConstructorDependencyOverloads.CreateMock([other,]);

			await That(sut.Dependency).IsNull();
			await That(sut.Mock.ConstructorArgument<IConstructorOtherDependency>()).IsSameAs(other);
		}

		[Test]
		public async Task WithoutArgumentOfTheType_ShouldThrowMockException()
		{
			ConstructorDependencyOverloads sut = ConstructorDependencyOverloads.CreateMock([
				IConstructorOtherDependency.CreateMock(),
			]);

			void Act()
				=> sut.Mock.ConstructorArgument<IConstructorDependency>();

			await That(Act).Throws<MockException>()
				.WithMessage("The constructor *ConstructorDependencyOverloads(IConstructorOtherDependency) received no argument of type *IConstructorDependency.").AsWildcard();
		}

		[Test]
		public async Task WithSeveralArgumentsOfTheType_ShouldThrowMockException()
		{
			ConstructorDependencyTwice sut = ConstructorDependencyTwice.CreateMock();

			void Act()
				=> sut.Mock.ConstructorArgument<IConstructorDependency>();

			await That(Act).Throws<MockException>()
				.WithMessage("The constructor *ConstructorDependencyTwice(IConstructorDependency, IConstructorDependency) received several arguments of type *IConstructorDependency ('first', 'second'). Pass the name of the parameter.").AsWildcard();
		}

		[Test]
		public async Task WithParameterName_ShouldReturnThatArgument()
		{
			ConstructorDependencyTwice sut = ConstructorDependencyTwice.CreateMock();

			await That(sut.Mock.ConstructorArgument<IConstructorDependency>("first")).IsSameAs(sut.First);
			await That(sut.Mock.ConstructorArgument<IConstructorDependency>("second")).IsSameAs(sut.Second);
		}

		[Test]
		public async Task WithUnknownParameterName_ShouldThrowMockException()
		{
			ConstructorDependencyTwice sut = ConstructorDependencyTwice.CreateMock();

			void Act()
				=> sut.Mock.ConstructorArgument<IConstructorDependency>("third");

			await That(Act).Throws<MockException>()
				.WithMessage("The constructor *ConstructorDependencyTwice(IConstructorDependency, IConstructorDependency) has no parameter 'third'.").AsWildcard();
		}

		[Test]
		public async Task WithOtherTypeThanTheArgument_ShouldThrowMockException()
		{
			ConstructorDependencyService sut = ConstructorDependencyService.CreateMock();

			void Act()
				=> sut.Mock.ConstructorArgument<string>("retries");

			await That(Act).Throws<MockException>()
				.WithMessage("The argument of the parameter 'retries' of the constructor *ConstructorDependencyService(*) is of type int, but must be of type string.").AsWildcard();
		}

		[Test]
		public async Task WithNullArgument_ShouldReturnNull()
		{
			ConstructorDependencyService sut = ConstructorDependencyService.CreateMock();

			void Act()
				=> sut.Mock.ConstructorArgument<int>("name");

			await That(sut.Mock.ConstructorArgument<string?>("name")).IsNull();
			await That(Act).Throws<MockException>()
				.WithMessage("The argument of the parameter 'name' of the constructor *ConstructorDependencyService(*) is null, but must be of type int.").AsWildcard();
		}

		[Test]
		public async Task ShouldPreferTheDeclaredTypeOverAConvertibleArgument()
		{
			ConstructorDependencyHierarchy sut = ConstructorDependencyHierarchy.CreateMock();

			await That(sut.Mock.ConstructorArgument<IConstructorBaseDependency>()).IsSameAs(sut.Base);
			await That(sut.Mock.ConstructorArgument<IConstructorDerivedDependency>()).IsSameAs(sut.Derived);
		}
	}
}

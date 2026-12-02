using Mockolate.Exceptions;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class ByReferenceConstructorParameterTests
{
	[Test]
	public async Task CreateMock_WithRefParameter_ShouldPassACopyToTheBaseConstructor()
	{
		IByReferenceConstructorDependency dependency = IByReferenceConstructorDependency.CreateMock();
		int count = 5;

		RefConstructorParameter sut = RefConstructorParameter.CreateMock([dependency, count,]);

		await That(sut.Dependency).IsSameAs(dependency);
		await That(sut.ReceivedCount).IsEqualTo(5);
		await That(count).IsEqualTo(5).Because("the array of constructor parameters holds a copy");
		await That(sut.Mock.ConstructorArgument<int>("count")).IsEqualTo(6)
			.Because("the argument is recorded with the value that the constructor assigned");
	}

	[Test]
	public async Task CreateMock_WithRefParameter_ShouldSupportSetups()
	{
		IByReferenceConstructorDependency dependency = IByReferenceConstructorDependency.CreateMock();
		dependency.Mock.Setup.GetValue().Returns(3);
		RefConstructorParameter sut = RefConstructorParameter.CreateMock([dependency, 5,]);

		int calculated = sut.Calculate();
		sut.Mock.Setup.Calculate().Returns(42);

		await That(calculated).IsEqualTo(15).Because("the class mock calls the base implementation by default");
		await That(sut.Calculate()).IsEqualTo(42);
		await That(sut.Mock.Verify.Calculate()).Twice();
	}

	[Test]
	[Arguments(null)]
	[Arguments("ignored")]
	public async Task CreateMock_WithOutParameter_ShouldIgnoreTheValueOfItsArgument(string? placeholder)
	{
		OutConstructorParameter sut = OutConstructorParameter.CreateMock([4, placeholder,]);
		sut.Mock.Setup.Calculate().Returns(42);

		await That(sut.Seed).IsEqualTo(4);
		await That(sut.Mock.ConstructorArgument<string>("result")).IsEqualTo("seed 4")
			.Because("the argument is recorded with the value that the constructor assigned");
		await That(sut.Calculate()).IsEqualTo(42);
	}

	[Test]
	public async Task CreateMock_WithRefReadOnlyParameter_ShouldPassTheValueToTheBaseConstructor()
	{
		RefReadOnlyConstructorParameter sut = RefReadOnlyConstructorParameter.CreateMock([7,]);
		RefReadOnlyConstructorParameter named = RefReadOnlyConstructorParameter.CreateMock([8, "named",]);
		sut.Mock.Setup.Calculate().Returns(42);

		await That(sut.ReceivedCount).IsEqualTo(7);
		await That(sut.Name).IsEqualTo("default");
		await That(named.ReceivedCount).IsEqualTo(8);
		await That(named.Name).IsEqualTo("named");
		await That(sut.Mock.ConstructorArgument<int>()).IsEqualTo(7);
		await That(sut.Calculate()).IsEqualTo(42);
	}

	[Test]
	public async Task CreateMock_WithInParameter_ShouldPassTheValueToTheBaseConstructor()
	{
		IByReferenceConstructorDependency dependency = IByReferenceConstructorDependency.CreateMock();
		dependency.Mock.Setup.GetValue().Returns(3);

		InConstructorParameter sut = InConstructorParameter.CreateMock([dependency, 9,]);

		await That(sut.CalledConstructor).IsEqualTo("dependency, in int(9)");
		await That(sut.Calculate()).IsEqualTo(3);
	}

	[Test]
	public async Task CreateMock_WithInParameter_WhenAnOverloadTakesItByValue_ShouldCallThatOverload()
	{
		InConstructorParameter sut = InConstructorParameter.CreateMock([9,]);
		InConstructorParameter typed = InConstructorParameter.CreateMock(8);
		InConstructorParameter combined = InConstructorParameter.CreateMock([7,])
			.Implementing<IByReferenceConstructorDependency>();

		await That(sut.CalledConstructor).IsEqualTo("int(9)")
			.Because("C# also prefers the parameter by value for an argument without modifier");
		await That(typed.CalledConstructor).IsEqualTo("int(8)");
		await That(combined.CalledConstructor).IsEqualTo("int(7)");
	}

	[Test]
	public async Task CreateMock_WithOutParameter_WhenItsArgumentHasAnotherType_ShouldThrow()
	{
		void Act()
			=> OutConstructorParameter.CreateMock([4, 5,]);

		await That(Act).Throws<MockException>()
			.WithMessage("Could not find any constructor for 'Mockolate.Tests.GeneratorCoverage.OutConstructorParameter' that matches the 2 given parameters (4, 5).");
	}

	[Test]
	public async Task Wrapping_ShouldPassTheSameArgumentsAgain()
	{
		IByReferenceConstructorDependency dependency = IByReferenceConstructorDependency.CreateMock();
		dependency.Mock.Setup.GetValue().Returns(3);
		int count = 2;
		RefConstructorParameter wrapped = new(dependency, ref count);

		RefConstructorParameter sut = RefConstructorParameter.CreateMock([dependency, 5,]).Wrapping(wrapped);

		await That(sut.ReceivedCount).IsEqualTo(5);
		await That(sut.Calculate()).IsEqualTo(6).Because("the call is forwarded to the wrapped instance");
	}

	[Test]
	public async Task CreateMock_WithInParameters_WhenWithoutArguments_ShouldFillThemWithDependencies()
	{
		InConstructorParameter sut = InConstructorParameter.CreateMock(MockBehavior.Default
			.WithDefaultValueFor<int>(() => 2));
		sut.Mock.ConstructorArgument<IByReferenceConstructorDependency>().Mock.Setup.GetValue().Returns(3);

		await That(sut.CalledConstructor).IsEqualTo("dependency, in int(2)");
		await That(sut.Calculate()).IsEqualTo(3);
	}

	[Test]
	public async Task CreateMock_WithOptionalInParameter_ShouldUseTheDeclaredDefault()
	{
		OptionalInConstructorParameter sut = OptionalInConstructorParameter.CreateMock();
		OptionalInConstructorParameter explicitValue = OptionalInConstructorParameter.CreateMock([4,]);

		await That(sut.ReceivedCount).IsEqualTo(3);
		await That(explicitValue.ReceivedCount).IsEqualTo(4);
	}

	[Test]
	public async Task Implementing_ShouldPassTheSameArgumentsAgain()
	{
		IByReferenceConstructorDependency dependency = IByReferenceConstructorDependency.CreateMock();

		RefConstructorParameter refSut = RefConstructorParameter.CreateMock([dependency, 5,])
			.Implementing<IByReferenceConstructorDependency>();
		OutConstructorParameter outSut = OutConstructorParameter.CreateMock([4, null,])
			.Implementing<IByReferenceConstructorDependency>();
		RefReadOnlyConstructorParameter refReadOnlySut = RefReadOnlyConstructorParameter.CreateMock([7,])
			.Implementing<IByReferenceConstructorDependency>();
		InConstructorParameter inSut = InConstructorParameter.CreateMock([dependency, 9,])
			.Implementing<IByReferenceConstructorDependency>();
		OptionalInConstructorParameter optionalSut = OptionalInConstructorParameter.CreateMock()
			.Implementing<IByReferenceConstructorDependency>();

		await That(refSut.ReceivedCount).IsEqualTo(5);
		await That(refSut.Mock.ConstructorArgument<int>("count")).IsEqualTo(6);
		await That(refSut.Dependency).IsSameAs(dependency);
		await That(outSut.Seed).IsEqualTo(4);
		await That(outSut.Mock.ConstructorArgument<string>("result")).IsEqualTo("seed 4");
		await That(refReadOnlySut.ReceivedCount).IsEqualTo(7);
		await That(inSut.CalledConstructor).IsEqualTo("dependency, in int(9)");
		await That(optionalSut.ReceivedCount).IsEqualTo(3);
		await That(refSut is IByReferenceConstructorDependency).IsTrue();
	}
}

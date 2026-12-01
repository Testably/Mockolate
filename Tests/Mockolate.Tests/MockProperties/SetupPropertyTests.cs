using Mockolate.Exceptions;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.MockProperties;

public sealed partial class SetupPropertyTests
{
	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task Getter_WhenNotSetup_ShouldThrowMockNotSetupExceptionOnlyIfConfigured(bool throwWhenNotSetup)
	{
		IChocolateRegister sut = IChocolateRegister.CreateMock(MockBehavior.Default with
		{
			ThrowWhenNotSetup = throwWhenNotSetup,
		});

		void Act()
		{
			_ = sut.IsOpen;
		}

		await That(Act).Throws<MockNotSetupException>().OnlyIf(throwWhenNotSetup)
			.WithMessage("""
			             The property 'global::Mockolate.TestHelpers.IChocolateRegister.IsOpen' was accessed without prior setup.
			             """);
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task Setter_WhenNotSetup_ShouldThrowMockNotSetupExceptionOnlyIfConfigured(bool throwWhenNotSetup)
	{
		IChocolateRegister sut = IChocolateRegister.CreateMock(MockBehavior.Default with
		{
			ThrowWhenNotSetup = throwWhenNotSetup,
		});

		void Act()
		{
			sut.IsOpen = true;
		}

		await That(Act).Throws<MockNotSetupException>().OnlyIf(throwWhenNotSetup)
			.WithMessage("""
			             The property 'global::Mockolate.TestHelpers.IChocolateRegister.IsOpen' was accessed without prior setup.
			             """);
	}

	[Test]
	public async Task WithoutSetup_WhenSettingMultipleProperties_ShouldStoreEachValueSeparately()
	{
		IPropertyService sut = IPropertyService.CreateMock();

		sut.Stock = 1;
		sut.Reserved = 2;

		int stockResult1 = sut.Stock;
		int reservedResult1 = sut.Reserved;

		sut.Stock = 10;
		sut.Reserved = 20;

		int stockResult2 = sut.Stock;
		int reservedResult2 = sut.Reserved;

		await That(stockResult1).IsEqualTo(1);
		await That(reservedResult1).IsEqualTo(2);
		await That(stockResult2).IsEqualTo(10);
		await That(reservedResult2).IsEqualTo(20);
	}

	[Test]
	public async Task WithRepeatedSetup_ShouldUseLatestSetup()
	{
		IPropertyService sut = IPropertyService.CreateMock();
		sut.Mock.Setup.Stock.InitializeWith(4);

		int result1 = sut.Stock;
		sut.Stock = 5;
		int result2 = sut.Stock;

		sut.Mock.Setup.Stock.Returns(6);

		int result3 = sut.Stock;
		sut.Stock = 7;
		int result4 = sut.Stock;

		await That(result1).IsEqualTo(4);
		await That(result2).IsEqualTo(5);
		await That(result3).IsEqualTo(6);
		await That(result4).IsEqualTo(6);
	}

	[Test]
	public async Task WhenMockInheritsPropertyMultipleTimes_ShouldSetUpAndVerifyTheMostDerivedProperty()
	{
		IChocolateLabel sut = IChocolateLabel.CreateMock().Implementing<IChocolateLabelBase>();
		sut.Mock.Setup.Value.InitializeWith("Hello");

		string result = sut.Value;

		await That(sut.Mock.Verify.Value.Got()).Once();
		await That(result).IsEqualTo("Hello");
	}

	public interface IChocolateLabel : IChocolateLabelBase
	{
		new string Value { get; set; }
	}

	public interface IChocolateLabelBase
	{
		int Value { get; set; }
	}

	public interface IPropertyService
	{
		int Stock { get; set; }
		int Reserved { get; set; }
		string? Label { get; set; }
	}
}

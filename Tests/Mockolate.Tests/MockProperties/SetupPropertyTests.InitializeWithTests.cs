using System.Collections.Generic;

namespace Mockolate.Tests.MockProperties;

public sealed partial class SetupPropertyTests
{
	public sealed class InitializeWithTests
	{
		[Test]
		public async Task Returns_WhenPredicateIsFalse_ShouldReturnTheCurrentValue()
		{
			List<int> results = [];
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.InitializeWith(2)
				.Returns(() => 4).When(i => i > 3);

			results.Add(sut.Stock);
			results.Add(sut.Stock);
			sut.Stock = -3;
			results.Add(sut.Stock);
			results.Add(sut.Stock);
			results.Add(sut.Stock);
			results.Add(sut.Stock);
			results.Add(sut.Stock);

			await That(results).IsEqualTo([2, 2, -3, -3, 4, 4, 4,]);
		}

		[Test]
		public async Task WhenRead_ShouldReturnInitializedValue()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			sut.Mock.Setup.Stock.InitializeWith(42);

			int result = sut.Stock;

			await That(result).IsEqualTo(42);
		}

		[Test]
		public async Task WhenSet_ShouldReturnTheSetValueInsteadOfTheInitializedValue()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			sut.Mock.Setup.Stock.InitializeWith(42);

			int result1 = sut.Stock;
			sut.Stock = 100;
			int result2 = sut.Stock;

			await That(result1).IsEqualTo(42);
			await That(result2).IsEqualTo(100);
		}

		[Test]
		public async Task WithNull_ShouldReturnNull()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			sut.Mock.Setup.Label.InitializeWith(null!);

			string? result = sut.Label;

			await That(result).IsNull();
		}
	}
}

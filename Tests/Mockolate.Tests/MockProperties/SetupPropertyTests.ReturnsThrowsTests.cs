using System.Collections.Generic;
using Mockolate.Setup;
using Mockolate.Tests.TestHelpers;

namespace Mockolate.Tests.MockProperties;

public sealed partial class SetupPropertyTests
{
	public sealed class ReturnsThrowsTests
	{
		[Test]
		public async Task WithReturnsAndThrows_ShouldIterateThroughBoth()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(4)
				.Throws(new Exception("foo"))
				.Returns(() => 2);

			int result1 = sut.Stock;
			Exception? result2 = Catch.Exception(() => _ = sut.Stock);
			int result3 = sut.Stock;

			await That(result1).IsEqualTo(4);
			await That(result2).HasMessage("foo");
			await That(result3).IsEqualTo(2);
		}

		[Test]
		public async Task Returns_WithMultipleValues_ShouldIterateThroughAllRegisteredValues()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(4)
				.Returns(() => 3)
				.Returns(v => 10 * v);

			int[] result = new int[10];
			for (int i = 0; i < 10; i++)
			{
				result[i] = sut.Stock;
			}

			await That(result).IsEqualTo([4, 3, 30, 4, 3, 30, 4, 3, 30, 4,]);
		}

		[Test]
		public async Task Returns_WithCallback_ShouldReturnTheCallbackResult()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(() => 4);

			int result = sut.Stock;

			await That(result).IsEqualTo(4);
		}

		[Test]
		public async Task Returns_WithCallback_ShouldPassTheCurrentValueToTheCallback()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.InitializeWith(3)
				.Returns(x => 4 * x);

			int result = sut.Stock;

			await That(result).IsEqualTo(12);
		}

		[Test]
		public async Task Returns_WithCallbackAndWhen_ShouldReturnDefaultValueWhenPredicateIsFalse()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(() => 4).When(i => i > 0);

			int result1 = sut.Stock;
			int result2 = sut.Stock;

			await That(result1).IsEqualTo(0);
			await That(result2).IsEqualTo(4);
		}

		[Test]
		public async Task For_WithOnlyOnce_ShouldLimitUsageToTheSpecifiedNumber()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Label
				.Returns("foo").For(2).OnlyOnce()
				.Returns("bar").For(3).OnlyOnce();

			List<string?> values = [];
			for (int i = 0; i < 11; i++)
			{
				sut.Label = "-";
				values.Add(sut.Label);
			}

			await That(values).IsEqualTo(["foo", "foo", "bar", "bar", "bar", "-", "-", "-", "-", "-", "-",]);
		}

		[Test]
		public async Task For_ShouldRepeatEachValueTheSpecifiedNumberOfTimes()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Label
				.Returns("foo").For(2)
				.Returns("bar").For(3);

			List<string?> values = [];
			for (int i = 0; i < 11; i++)
			{
				sut.Label = "-";
				values.Add(sut.Label);
			}

			await That(values)
				.IsEqualTo(["foo", "foo", "bar", "bar", "bar", "foo", "foo", "bar", "bar", "bar", "foo",]);
		}

		[Test]
		public async Task Forever_ShouldUseTheLastValueForever()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(2)
				.Returns(3)
				.Returns(4).Forever();

			int[] result = new int[10];
			for (int i = 0; i < 10; i++)
			{
				result[i] = sut.Stock;
			}

			await That(result).IsEqualTo([2, 3, 4, 4, 4, 4, 4, 4, 4, 4,]);
		}

		[Test]
		public async Task OnlyOnce_ShouldKeepLastUsedValue()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			sut.Mock.Setup.Stock.Returns(1).OnlyOnce();

			int[] values = new int[10];
			for (int i = 0; i < 10; i++)
			{
				values[i] = sut.Stock;
				if (i == 4)
				{
					sut.Stock = 10;
				}
			}

			await That(values).IsEqualTo([1, 1, 1, 1, 1, 10, 10, 10, 10, 10,]);
		}

		[Test]
		public async Task OnlyOnce_ShouldUseReturnValueOnlyOnce()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			sut.Mock.Setup.Stock.Returns(1).OnlyOnce();

			int[] values = new int[10];
			for (int i = 0; i < 10; i++)
			{
				sut.Stock = 0;
				values[i] = sut.Stock;
			}

			await That(values).IsEqualTo([1, 0, 0, 0, 0, 0, 0, 0, 0, 0,]);
		}

		[Test]
		public async Task Returns_WhenPredicateIsFalse_ShouldReturnTheCurrentValue()
		{
			List<int> results = [];
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(() => 4).When(i => i is > 3 and < 6);

			results.Add(sut.Stock);
			results.Add(sut.Stock);
			sut.Stock = -3;
			results.Add(sut.Stock);
			results.Add(sut.Stock);
			results.Add(sut.Stock);
			results.Add(sut.Stock);
			results.Add(sut.Stock);

			await That(results).IsEqualTo([0, 0, -3, -3, 4, 4, 4,]);
		}

		[Test]
		public async Task Returns_ShouldReturnTheConfiguredValue()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Returns(4);

			int result = sut.Stock;

			await That(result).IsEqualTo(4);
		}

		[Test]
		public async Task When_ShouldOnlyUseValueWhenPredicateIsTrue()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Label
				.Returns("foo").When(i => i > 0);

			string? result1 = sut.Label;
			string? result2 = sut.Label;
			string? result3 = sut.Label;

			await That(result1).IsEqualTo("");
			await That(result2).IsEqualTo("foo");
			await That(result3).IsEqualTo("foo");
		}

		[Test]
		public async Task For_WithWhen_ShouldLimitUsageToTheSpecifiedNumber()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Label
				.Returns("foo").When(i => i > 0).For(2)
				.Returns("baz")
				.Returns("bar").For(3).OnlyOnce();

			List<string?> values = [];
			for (int i = 0; i < 14; i++)
			{
				values.Add(sut.Label);
			}

			await That(values).IsEqualTo([
				"baz", "bar", "bar", "bar", "foo", "foo", "baz", "foo", "foo", "baz", "foo", "foo", "baz", "foo",
			]);
		}

		[Test]
		public async Task WithoutSetup_ShouldReturnDefault()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			int result = sut.Stock;

			await That(result).IsEqualTo(0);
		}

		[Test]
		public async Task Throws_WithCallback_ShouldThrowTheCallbackException()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Throws(() => new Exception("foo"));

			void Act()
			{
				_ = sut.Stock;
			}

			await That(Act).Throws().WithMessage("foo");
		}

		[Test]
		public async Task Throws_WithCallback_ShouldPassTheCurrentValueToTheCallback()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.InitializeWith(42)
				.Throws(v => new Exception($"foo-{v}"));

			void Act()
			{
				_ = sut.Stock;
			}

			await That(Act).Throws().WithMessage("foo-42");
		}

		[Test]
		public async Task Throws_WithTypeArgument_ShouldThrowException()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Throws<ArgumentNullException>();

			void Act()
			{
				_ = sut.Stock;
			}

			await That(Act).ThrowsExactly<ArgumentNullException>();
		}

		[Test]
		public async Task Throws_ShouldThrowException()
		{
			IPropertyService sut = IPropertyService.CreateMock();

			sut.Mock.Setup.Stock
				.Throws(new Exception("foo"));

			void Act()
			{
				_ = sut.Stock;
			}

			await That(Act).Throws().WithMessage("foo");
		}

		[Test]
		public async Task WithoutCallback_WhenCallingWhenOrFor_ShouldNotThrow()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			IPropertySetupReturnBuilder<int> setup =
				sut.Mock.Setup.Stock;

			void ActWhen()
			{
				setup.When(_ => true);
			}

			void ActFor()
			{
				setup.For(2);
			}

			await That(ActWhen).DoesNotThrow();
			await That(ActFor).DoesNotThrow();
		}

		[Test]
		public async Task WithoutCallback_WhenCallingForOrOnly_ShouldNotThrow()
		{
			IPropertyService sut = IPropertyService.CreateMock();
			IPropertySetupReturnWhenBuilder<int> setup =
				sut.Mock.Setup.Stock;

			void ActFor()
			{
				setup.For(2);
			}

			void ActOnly()
			{
				setup.Only(2);
			}

			await That(ActFor).DoesNotThrow();
			await That(ActOnly).DoesNotThrow();
		}
	}
}

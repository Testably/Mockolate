namespace Mockolate.Tests.Behavior;

public sealed partial class MockBehaviorTests
{
	public sealed class UseConstructorParametersForTests
	{
		[Test]
		public async Task TryGetConstructorParameters_WithFactory_ShouldInvokeItOnEachCall()
		{
			int invocationCount = 0;
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(() =>
				{
					invocationCount++;
					return [invocationCount,];
				});
			object?[] expectedFirst = [1,];
			object?[] expectedSecond = [2,];

			sut.TryGetConstructorParameters<ChocolateBoxWithConstructors>(out object?[]? first);
			sut.TryGetConstructorParameters<ChocolateBoxWithConstructors>(out object?[]? second);

			await That(first).IsEqualTo(expectedFirst);
			await That(second).IsEqualTo(expectedSecond);
		}

		[Test]
		public async Task TryGetConstructorParameters_WhenNoneRegistered_ShouldReturnFalse()
		{
			IMockBehaviorAccess sut = MockBehavior.Default;

			bool result = sut.TryGetConstructorParameters<ChocolateBoxWithConstructors>(out object?[]? parameters);

			await That(result).IsFalse();
			await That(parameters).IsNull();
		}

		[Test]
		public async Task TryGetConstructorParameters_WhenRegisteredForBaseType_ShouldNotMatchDerivedType()
		{
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateStore>(1);

			bool result = sut.TryGetConstructorParameters<ChocolateBoutique>(out object?[]? parameters);

			await That(result).IsFalse();
			await That(parameters).IsNull();
		}

		[Test]
		public async Task TryGetConstructorParameters_WhenRegisteredForDerivedType_ShouldNotMatchBaseType()
		{
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoutique>(1);

			bool result = sut.TryGetConstructorParameters<ChocolateStore>(out object?[]? parameters);

			await That(result).IsFalse();
			await That(parameters).IsNull();
		}

		[Test]
		public async Task TryGetConstructorParameters_WhenRegisteredForDifferentType_ShouldReturnFalse()
		{
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(5);

			bool result = sut.TryGetConstructorParameters<ChocolateTemperer>(out object?[]? parameters);

			await That(result).IsFalse();
			await That(parameters).IsNull();
		}

		[Test]
		public async Task TryGetConstructorParameters_WithMultipleFactoriesForSameType_ShouldReturnLatest()
		{
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(() => [1,])
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(() => [2,]);
			object?[] expected = [2,];

			bool result = sut.TryGetConstructorParameters<ChocolateBoxWithConstructors>(out object?[]? parameters);

			await That(result).IsTrue();
			await That(parameters).IsEqualTo(expected);
		}

		[Test]
		public async Task TryGetConstructorParameters_WithMultipleRegistrationsForSameType_ShouldReturnLatest()
		{
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(1)
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(2);
			object?[] expected = [2,];

			bool result = sut.TryGetConstructorParameters<ChocolateBoxWithConstructors>(out object?[]? parameters);

			await That(result).IsTrue();
			await That(parameters).IsEqualTo(expected);
		}

		[Test]
		public async Task WithMultipleRegistrationsForSameType_ShouldUseTheLatestWhenCreatingAMock()
		{
			MockBehavior behavior = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(1)
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(2);

			ChocolateBoxWithConstructors mock = ChocolateBoxWithConstructors.CreateMock(behavior);

			await That(mock.Capacity).IsEqualTo(2);
		}

		[Test]
		public async Task WithMultipleRegistrationsForSameTypeFollowedByOtherType_ShouldUseTheLatestWhenCreatingAMock()
		{
			MockBehavior behavior = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(1)
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(2)
				.UseConstructorParametersFor<ChocolateTemperer>();

			ChocolateBoxWithConstructors mock = ChocolateBoxWithConstructors.CreateMock(behavior);

			await That(mock.Capacity).IsEqualTo(2)
				.Because("a later registration for another type must not change which registration for the same type wins");
		}

		[Test]
		public async Task TryGetConstructorParameters_WithRegistrationsForDifferentTypes_ShouldReturnTheParametersOfEachType()
		{
			IMockBehaviorAccess sut = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(1)
				.UseConstructorParametersFor<ChocolateTemperer>("foo");
			object?[] expectedForBox = [1,];
			object?[] expectedForTemperer = ["foo",];

			bool resultForBox = sut.TryGetConstructorParameters<ChocolateBoxWithConstructors>(out object?[]? boxParameters);
			bool resultForTemperer = sut.TryGetConstructorParameters<ChocolateTemperer>(out object?[]? tempererParameters);

			await That(resultForBox).IsTrue();
			await That(boxParameters).IsEqualTo(expectedForBox);
			await That(resultForTemperer).IsTrue();
			await That(tempererParameters).IsEqualTo(expectedForTemperer);
		}

		[Test]
		public async Task WithExplicitConstructorParameters_ShouldIgnoreConstructorParametersFromBehavior()
		{
			MockBehavior behavior = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(() => [5,]);

			ChocolateBoxWithConstructors mock = ChocolateBoxWithConstructors.CreateMock(behavior, [7,]);

			int capacity = mock.Capacity;

			await That(capacity).IsEqualTo(7);
		}

		[Test]
		public async Task
			WithParameterValues_ShouldUseConstructorParametersFromBehavior()
		{
			MockBehavior behavior = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(5);

			ChocolateBoxWithConstructors mockWithDefaultBehavior
				= ChocolateBoxWithConstructors.CreateMock();
			ChocolateBoxWithConstructors mockWithCustomBehavior
				= ChocolateBoxWithConstructors.CreateMock(behavior);

			int capacityWithDefaultBehavior = mockWithDefaultBehavior.Capacity;
			int capacityWithCustomBehavior = mockWithCustomBehavior.Capacity;

			await That(capacityWithDefaultBehavior).IsEqualTo(0);
			await That(capacityWithCustomBehavior).IsEqualTo(5);
		}

		[Test]
		public async Task WithFactory_ShouldUseConstructorParametersFromBehavior()
		{
			MockBehavior behavior = MockBehavior.Default
				.UseConstructorParametersFor<ChocolateBoxWithConstructors>(() => [5,]);

			ChocolateBoxWithConstructors mockWithDefaultBehavior
				= ChocolateBoxWithConstructors.CreateMock();
			ChocolateBoxWithConstructors mockWithCustomBehavior
				= ChocolateBoxWithConstructors.CreateMock(behavior);

			int capacityWithDefaultBehavior = mockWithDefaultBehavior.Capacity;
			int capacityWithCustomBehavior = mockWithCustomBehavior.Capacity;

			await That(capacityWithDefaultBehavior).IsEqualTo(0);
			await That(capacityWithCustomBehavior).IsEqualTo(5);
		}

		internal class ChocolateTemperer;

		internal class ChocolateStore;

		internal class ChocolateBoutique : ChocolateStore;

		internal class ChocolateBoxWithConstructors
		{
			public ChocolateBoxWithConstructors()
			{
				Capacity = 0;
			}

			public ChocolateBoxWithConstructors(int capacity)
			{
				Capacity = capacity;
			}

			public int Capacity { get; }
		}
	}
}

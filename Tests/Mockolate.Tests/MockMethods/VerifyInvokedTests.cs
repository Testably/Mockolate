using Mockolate.Exceptions;
using Mockolate.Setup;
using Mockolate.Tests.Mocks;
using static Mockolate.Tests.MockMethods.SetupMethodTests;

namespace Mockolate.Tests.MockMethods;

public sealed partial class VerifyInvokedTests
{
	[Test]
	public async Task Equals_ShouldCountTheInvocation()
	{
		object obj = new();
		IMethodService sut = IMethodService.CreateMock();

		_ = sut.Equals(obj);

		await That(sut.Mock.Verify.Equals(It.Is(obj))).Once();
	}

	[Test]
	public async Task Equals_WithNull_ShouldCountTheInvocation()
	{
		object? obj = null;
		IMethodService sut = IMethodService.CreateMock();

		_ = sut.Equals(null);

		await That(sut.Mock.Verify.Equals(It.Is(obj))).Once();
	}

	[Test]
	public async Task Equals_WithDifferentArgument_ShouldNotCountTheInvocation()
	{
		object obj = new();
		IMethodService sut = IMethodService.CreateMock();

		_ = sut.Equals(3);

		await That(sut.Mock.Verify.Equals(It.Is(obj))).Never();
	}

	[Test]
	public async Task GetHashCode_ShouldCountTheInvocation()
	{
		IMethodService sut = IMethodService.CreateMock();

		_ = sut.GetHashCode();

		await That(sut.Mock.Verify.GetHashCode()).Once();
	}

	[Test]
	[Arguments(-1, 0)]
	[Arguments(1, 1)]
	public async Task VerifySetup_ShouldCountMatchingInvocations(int firstParameter, int expectedCallCount)
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();
		IMethodSetup setup = sut.Mock.Setup.Subtract(
			It.Satisfies<int>(x => x > 0),
			It.IsAny<int?>()).Returns(1);

		sut.Subtract(firstParameter, 4);

		await That(sut.Mock.VerifySetup(setup)).Exactly(expectedCallCount);
	}

	[Test]
	public async Task WithDifferentMethodName_ShouldNotMatch()
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();

		sut.Multiply(1, 4);
		sut.Multiply(2, 4);

		await That(sut.Mock.Verify.Subtract(It.IsAny<int>(), It.IsAny<int?>())).Never();
	}

	[Test]
	public async Task WithDifferentMethodNameAndAnyParameters_ShouldNotMatch()
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();

		sut.Subtract(1, 4);
		sut.Subtract(2, 4);

		await That(sut.Mock.Verify.Multiply(Match.AnyParameters())).Never();
	}

	[Test]
	public async Task WithDifferentOverload_ShouldNotMatch()
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();

		sut.Subtract(1, 4, false);
		sut.Subtract(2, 4, true);

		await That(sut.Mock.Verify.Subtract(It.IsAny<int>(), It.IsAny<int?>())).Never();
	}

	[Test]
	[Arguments(2)]
	[Arguments(42)]
	public async Task ReturnMethod_ShouldCountEveryInvocation(int numberOfInvocations)
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();
		sut.Mock.Setup.Multiply(It.IsAny<int>(), It.IsAny<int?>()).Returns(1);

		for (int i = 0; i < numberOfInvocations; i++)
		{
			sut.Multiply(i, 4);
		}

		await That(sut.Mock.Verify.Multiply(It.IsAny<int>(), It.IsAny<int?>())).Exactly(numberOfInvocations);
	}

	[Test]
	public async Task ToString_ShouldCountTheInvocation()
	{
		IMethodService sut = IMethodService.CreateMock();

		_ = sut.ToString();

		await That(sut.Mock.Verify.ToString()).Once();
	}

	[Test]
	[Arguments(2)]
	[Arguments(42)]
	public async Task VoidMethod_ShouldCountEveryInvocation(int numberOfInvocations)
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();
		sut.Mock.Setup.SetIsValid(It.IsAny<bool>(), It.IsAny<Func<bool>?>());

		for (int i = 0; i < numberOfInvocations; i++)
		{
			sut.SetIsValid(i % 2 == 0, () => true);
		}

		await That(sut.Mock.Verify.SetIsValid(It.IsAny<bool>(), It.IsAny<Func<bool>?>()))
			.Exactly(numberOfInvocations);
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task VoidMethod_WhenNotSetup_ShouldThrowMockNotSetupExceptionOnlyIfConfigured(
		bool throwWhenNotSetup)
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock(MockBehavior.Default with
		{
			ThrowWhenNotSetup = throwWhenNotSetup,
		});

		void Act()
		{
			sut.SetIsValid(true, null);
		}

		await That(Act).Throws<MockNotSetupException>().OnlyIf(throwWhenNotSetup)
			.WithMessage("""
			             The method 'global::Mockolate.Tests.Mocks.MockTests.IMyService.SetIsValid(bool, Func<bool>?)' was invoked without prior setup.
			             """);
	}

	[Test]
	public async Task WithThrowWhenNotSetup_WhenNotSetup_ShouldThrowMockNotSetupException()
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock(MockBehavior.Default with
		{
			ThrowWhenNotSetup = true,
		});

		void Act()
		{
			sut.Multiply(3, null);
		}

		await That(Act).Throws<MockNotSetupException>()
			.WithMessage("""
			             The method 'global::Mockolate.Tests.Mocks.MockTests.IMyService.Multiply(int, int?)' was invoked without prior setup.
			             """);
	}

	[Test]
	public async Task WhenNotSetup_ShouldReturnDefaultValue()
	{
		MockTests.IMyService sut = MockTests.IMyService.CreateMock();

		int result = sut.Multiply(3, 4);

		await That(result).IsEqualTo(default(int));
	}

	[Test]
	public async Task WhenParameterIsNamedLikeTheInvocationLambdaParameter_ShouldMatchTheArgument()
	{
		IMethodWithInvocationLikeParameterName sut = IMethodWithInvocationLikeParameterName.CreateMock();
		int value = 1;

		sut.Method(ref value, 2);

		await That(sut.Mock.Verify.Method(It.IsRef<int>(), It.Is(2))).Once()
			.Because("the parameter __i must not be shadowed by the generated verification lambda");
	}

	[Test]
	public async Task WithOptionalParameters_ShouldUseOptionalValueWhenNotSet()
	{
		Mockolate.TestHelpers.IMyService sut = Mockolate.TestHelpers.IMyService.CreateMock();

		sut.MyMethodWithOptionalParameters(5);
		sut.MyMethodWithOptionalParameters(5, 1);
		sut.MyMethodWithOptionalParameters(5, c: "bar");

		await That(sut.Mock.Verify.MyMethodWithOptionalParameters(It.IsAny<int>())).Once()
			.Because("an omitted optional parameter stands for its declared default value, like in the setup");
		await That(sut.Mock.Verify.MyMethodWithOptionalParameters(5)).Once();
	}

	public sealed class ReturnMethodWith1ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method1(1);
			sut.Method1(2);
			sut.Method2(1, 2);

			await That(sut.Mock.Verify.Method1(1).AnyParameters()).Twice();
		}

		[Test]
		public async Task WithExplicitParameter_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method1(1);

			await That(sut.Mock.Verify.Method1(1)).Once();
			await That(sut.Mock.Verify.Method1(2)).Never();
		}

		[Test]
		public async Task WithMatcher_ShouldOnlyCountMatchingInvocations()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method1(5);

			await That(sut.Mock.Verify.Method1(It.Satisfies<int>(x => x > 0))).Once();
			await That(sut.Mock.Verify.Method1(It.Satisfies<int>(x => x > 10))).Never();
		}
	}

	public sealed class ReturnMethodWith2ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method2(1, 2);
			sut.Method2(3, 4);

			await That(sut.Mock.Verify.Method2(1, 2).AnyParameters()).Twice();
		}

		[Test]
		public async Task WithExplicitParameter1_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method2(1, 10);

			await That(sut.Mock.Verify.Method2(1, It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Method2(2, It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter2_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method2(10, 1);

			await That(sut.Mock.Verify.Method2(It.IsAny<int>(), 1)).Once();
			await That(sut.Mock.Verify.Method2(It.IsAny<int>(), 2)).Never();
		}

		[Test]
		public async Task WithExplicitParameters_ShouldOnlyCountTheExplicitValues()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method2(1, 2);

			await That(sut.Mock.Verify.Method2(1, 2)).Once();
			await That(sut.Mock.Verify.Method2(1, 10)).Never();
			await That(sut.Mock.Verify.Method2(10, 2)).Never();
		}
	}

	public sealed class ReturnMethodWith3ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method3(1, 2, 3);
			sut.Method3(4, 5, 6);

			await That(sut.Mock.Verify.Method3(1, 2, 3).AnyParameters()).Twice();
		}

		[Test]
		public async Task WithExplicitParameter1_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method3(1, 10, 20);

			await That(sut.Mock.Verify.Method3(1, It.IsAny<int>(), It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Method3(2, It.IsAny<int>(), It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter2_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method3(10, 1, 20);

			await That(sut.Mock.Verify.Method3(It.IsAny<int>(), 1, It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Method3(It.IsAny<int>(), 2, It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter3_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method3(10, 20, 1);

			await That(sut.Mock.Verify.Method3(It.IsAny<int>(), It.IsAny<int>(), 1)).Once();
			await That(sut.Mock.Verify.Method3(It.IsAny<int>(), It.IsAny<int>(), 2)).Never();
		}

		[Test]
		public async Task WithExplicitParameters_ShouldOnlyCountTheExplicitValues()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method3(1, 2, 3);

			await That(sut.Mock.Verify.Method3(1, 2, 3)).Once();
			await That(sut.Mock.Verify.Method3(1, 10, 20)).Never();
			await That(sut.Mock.Verify.Method3(10, 2, 20)).Never();
			await That(sut.Mock.Verify.Method3(10, 20, 3)).Never();
		}
	}

	public sealed class ReturnMethodWith5ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method5(1, 2, 3, 4, 5);
			sut.Method5(6, 7, 8, 9, 10);

			await That(sut.Mock.Verify.Method5(1, 2, 3, 4, 5).AnyParameters()).Twice();
		}

		[Test]
		public async Task WithExplicitParameters_ShouldOnlyCountTheExplicitValues()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method5(1, 2, 3, 4, 5);

			await That(sut.Mock.Verify.Method5(1, 2, 3, 4, 5)).Once();
			await That(sut.Mock.Verify.Method5(10, 2, 3, 4, 5)).Never();
			await That(sut.Mock.Verify.Method5(1, 20, 3, 4, 5)).Never();
			await That(sut.Mock.Verify.Method5(1, 2, 30, 4, 5)).Never();
			await That(sut.Mock.Verify.Method5(1, 2, 3, 40, 5)).Never();
			await That(sut.Mock.Verify.Method5(1, 2, 3, 4, 50)).Never();
		}
	}

	public sealed class ReturnMethodWith4ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method4(1, 2, 3, 4);
			sut.Method4(5, 6, 7, 8);

			await That(sut.Mock.Verify.Method4(1, 2, 3, 4).AnyParameters()).Twice();
		}

		[Test]
		public async Task WithExplicitParameter1_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method4(1, 10, 20, 30);

			await That(sut.Mock.Verify.Method4(1, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Method4(2, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter2_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method4(10, 1, 20, 30);

			await That(sut.Mock.Verify.Method4(It.IsAny<int>(), 1, It.IsAny<int>(), It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Method4(It.IsAny<int>(), 2, It.IsAny<int>(), It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter3_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method4(10, 20, 1, 30);

			await That(sut.Mock.Verify.Method4(It.IsAny<int>(), It.IsAny<int>(), 1, It.IsAny<int>())).Once();
			await That(sut.Mock.Verify.Method4(It.IsAny<int>(), It.IsAny<int>(), 2, It.IsAny<int>())).Never();
		}

		[Test]
		public async Task WithExplicitParameter4_ShouldOnlyCountTheExplicitValue()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method4(10, 20, 30, 1);

			await That(sut.Mock.Verify.Method4(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), 1)).Once();
			await That(sut.Mock.Verify.Method4(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), 2)).Never();
		}

		[Test]
		public async Task WithExplicitParameters_ShouldOnlyCountTheExplicitValues()
		{
			IReturnMethodSetupTest sut = IReturnMethodSetupTest.CreateMock();

			sut.Method4(1, 2, 3, 4);

			await That(sut.Mock.Verify.Method4(1, 2, 3, 4)).Once();
			await That(sut.Mock.Verify.Method4(1, 10, 20, 30)).Never();
			await That(sut.Mock.Verify.Method4(10, 2, 20, 30)).Never();
			await That(sut.Mock.Verify.Method4(10, 20, 3, 30)).Never();
			await That(sut.Mock.Verify.Method4(10, 20, 30, 4)).Never();
		}
	}

	public sealed class VoidMethodWith1ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IVoidMethodSetupTest sut = IVoidMethodSetupTest.CreateMock();

			sut.Method1(1);
			sut.Method1(2);

			await That(sut.Mock.Verify.Method1(1).AnyParameters()).Twice();
		}
	}

	public sealed class VoidMethodWith2ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IVoidMethodSetupTest sut = IVoidMethodSetupTest.CreateMock();

			sut.Method2(1, 2);
			sut.Method2(3, 4);

			await That(sut.Mock.Verify.Method2(1, 2).AnyParameters()).Twice();
		}
	}

	public sealed class VoidMethodWith3ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IVoidMethodSetupTest sut = IVoidMethodSetupTest.CreateMock();

			sut.Method3(1, 2, 3);
			sut.Method3(4, 5, 6);

			await That(sut.Mock.Verify.Method3(1, 2, 3).AnyParameters()).Twice();
		}
	}

	public sealed class VoidMethodWith4ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IVoidMethodSetupTest sut = IVoidMethodSetupTest.CreateMock();

			sut.Method4(1, 2, 3, 4);
			sut.Method4(5, 6, 7, 8);

			await That(sut.Mock.Verify.Method4(1, 2, 3, 4).AnyParameters()).Twice();
		}
	}

	public sealed class VoidMethodWith5ParametersTests
	{
		[Test]
		public async Task AnyParameters_ShouldIgnoreExplicitParameters()
		{
			IVoidMethodSetupTest sut = IVoidMethodSetupTest.CreateMock();

			sut.Method5(1, 2, 3, 4, 5);
			sut.Method5(6, 7, 8, 9, 10);

			await That(sut.Mock.Verify.Method5(1, 2, 3, 4, 5).AnyParameters()).Twice();
		}
	}

	public interface IMethodWithInvocationLikeParameterName
	{
		void Method(ref int __i, int other);
	}
}

using Mockolate.Exceptions;
using Mockolate.Monitor;
using Mockolate.TestHelpers;

namespace Mockolate.Tests.Monitor;

public sealed partial class MockMonitorTests
{
	[Test]
	public async Task ClearAllInteractions_WhenMonitorIsRunning_ShouldClearTheMonitorInteractions()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		sut.IsInStock(1);
		using IDisposable disposable = monitor.Run();
		sut.IsInStock(1);
		await That(monitor.Verify.IsInStock(It.Is(1))).Once();
		sut.Mock.ClearAllInteractions();
		await That(monitor.Verify.IsInStock(It.Is(1))).Never();
	}

	[Test]
	public async Task Run_WhenDisposedTwice_ShouldNotIncludeMoreInvocations()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		sut.IsInStock(1);
		sut.IsInStock(2);
		IDisposable disposable = monitor.Run();
		sut.IsInStock(3);
		sut.IsInStock(4);
		disposable.Dispose();
		sut.IsInStock(5);
		sut.IsInStock(6);
		disposable.Dispose();
		sut.IsInStock(7);
		sut.IsInStock(8);

		await That(monitor.Verify.IsInStock(It.Is(1))).Never();
		await That(monitor.Verify.IsInStock(It.Is(2))).Never();
		await That(monitor.Verify.IsInStock(It.Is(3))).Once();
		await That(monitor.Verify.IsInStock(It.Is(4))).Once();
		await That(monitor.Verify.IsInStock(It.Is(5))).Never();
		await That(monitor.Verify.IsInStock(It.Is(6))).Never();
		await That(monitor.Verify.IsInStock(It.Is(7))).Never();
		await That(monitor.Verify.IsInStock(It.Is(8))).Never();
	}

	[Test]
	public async Task Run_WhenCalledSeveralTimes_ShouldMonitorInvocationsDuringEachRun()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		sut.IsInStock(1);
		sut.IsInStock(2);
		using (monitor.Run())
		{
			sut.IsInStock(3);
			sut.IsInStock(4);
		}

		sut.IsInStock(5);
		sut.IsInStock(6);
		using (monitor.Run())
		{
			sut.IsInStock(7);
			sut.IsInStock(8);
		}

		sut.IsInStock(9);
		sut.IsInStock(10);

		await That(monitor.Verify.IsInStock(It.Is(1))).Never();
		await That(monitor.Verify.IsInStock(It.Is(2))).Never();
		await That(monitor.Verify.IsInStock(It.Is(3))).Once();
		await That(monitor.Verify.IsInStock(It.Is(4))).Once();
		await That(monitor.Verify.IsInStock(It.Is(5))).Never();
		await That(monitor.Verify.IsInStock(It.Is(6))).Never();
		await That(monitor.Verify.IsInStock(It.Is(7))).Once();
		await That(monitor.Verify.IsInStock(It.Is(8))).Once();
		await That(monitor.Verify.IsInStock(It.Is(9))).Never();
		await That(monitor.Verify.IsInStock(It.Is(10))).Never();
	}

	[Test]
	public async Task Run_WhenAlreadyRunning_ShouldThrowInvalidOperationException()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		void Act()
		{
			monitor.Run();
		}

		IDisposable outerRun = monitor.Run();

		await That(Act).Throws<InvalidOperationException>()
			.WithMessage("Monitoring is already running. Dispose the previous scope before starting a new one.");

		outerRun.Dispose();

		await That(Act).DoesNotThrow();
	}

	[Test]
	public async Task Run_ShouldIncludeAllInvocations()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		using (monitor.Run())
		{
			sut.IsInStock(1);
			sut.IsInStock(2);
			sut.IsInStock(3);
			sut.IsInStock(4);
		}

		await That(monitor.Verify.IsInStock(It.Is(1))).Once();
		await That(monitor.Verify.IsInStock(It.Is(2))).Once();
		await That(monitor.Verify.IsInStock(It.Is(3))).Once();
		await That(monitor.Verify.IsInStock(It.Is(4))).Once();
	}

	[Test]
	public async Task Run_ShouldMonitorInvocationsDuringTheRun()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		sut.IsInStock(1);
		sut.IsInStock(2);
		using (monitor.Run())
		{
			sut.IsInStock(3);
			sut.IsInStock(4);
		}

		sut.IsInStock(5);

		await That(monitor.Verify.IsInStock(It.Is(1))).Never();
		await That(monitor.Verify.IsInStock(It.Is(2))).Never();
		await That(monitor.Verify.IsInStock(It.Is(3))).Once();
		await That(monitor.Verify.IsInStock(It.Is(4))).Once();
		await That(monitor.Verify.IsInStock(It.Is(5))).Never();
		await That(sut.Mock.Verify.IsInStock(It.Is(1))).Once();
		await That(sut.Mock.Verify.IsInStock(It.Is(2))).Once();
		await That(sut.Mock.Verify.IsInStock(It.Is(3))).Once();
		await That(sut.Mock.Verify.IsInStock(It.Is(4))).Once();
		await That(sut.Mock.Verify.IsInStock(It.Is(5))).Once();
	}

	[Test]
	public async Task Verify_WhenMonitorIsRunning_ShouldBeUpToDate()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		using (monitor.Run())
		{
			sut.IsInStock(1);
			await That(monitor.Verify.IsInStock(It.Is(1))).Once();
			await That(monitor.Verify.IsInStock(It.Is(2))).Never();
			await That(monitor.Verify.IsInStock(It.Is(3))).Never();
			await That(monitor.Verify.IsInStock(It.Is(4))).Never();

			sut.IsInStock(2);
			await That(monitor.Verify.IsInStock(It.Is(1))).Once();
			await That(monitor.Verify.IsInStock(It.Is(2))).Once();
			await That(monitor.Verify.IsInStock(It.Is(3))).Never();
			await That(monitor.Verify.IsInStock(It.Is(4))).Never();

			sut.IsInStock(3);
			await That(monitor.Verify.IsInStock(It.Is(1))).Once();
			await That(monitor.Verify.IsInStock(It.Is(2))).Once();
			await That(monitor.Verify.IsInStock(It.Is(3))).Once();
			await That(monitor.Verify.IsInStock(It.Is(4))).Never();
		}
	}

	[Test]
	public async Task WhenMonitorIsNotDisposed_ShouldStillVerify()
	{
		IChocolateShop sut = IChocolateShop.CreateMock();
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		sut.IsInStock(1);
		sut.IsInStock(2);
		using IDisposable disposable = monitor.Run();
		sut.IsInStock(3);
		sut.IsInStock(4);

		await That(monitor.Verify.IsInStock(It.Is(1))).Never();
		await That(monitor.Verify.IsInStock(It.Is(2))).Never();
		await That(monitor.Verify.IsInStock(It.Is(3))).Once();
		sut.IsInStock(5);
		await That(monitor.Verify.IsInStock(It.Is(4))).Once();
		await That(monitor.Verify.IsInStock(It.Is(5))).Once();
		await That(monitor.Verify.IsInStock(It.Is(6))).Never();
	}

	[Test]
	public async Task Verify_WhenSkippingInteractionRecording_ShouldThrow()
	{
		IChocolateShop sut = IChocolateShop.CreateMock(MockBehavior.Default.SkippingInteractionRecording());
		MockMonitor<Mock.IMockVerifyForIChocolateShop> monitor = sut.Mock.Monitor();

		using IDisposable _ = monitor.Run();
		sut.IsInStock(1);

		await That(async () => await That(monitor.Verify.IsInStock(It.Is(1))).Once())
			.Throws<MockException>()
			.WithMessage("*SkipInteractionRecording*").AsWildcard();
	}
}

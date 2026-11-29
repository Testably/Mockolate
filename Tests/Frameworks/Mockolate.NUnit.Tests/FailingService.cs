using Mockolate.Frameworks.TestHelpers.Domain;

namespace Mockolate.NUnit.Tests;

public sealed class FailingService
{
	[ThreadStatic] internal static bool FailOnThisThread;

	public FailingService(IOrderRepository repository)
	{
		Repository = repository;
		if (FailOnThisThread)
		{
			FailOnThisThread = false;
			throw new InvalidOperationException("The first creation fails.");
		}
	}

	public IOrderRepository Repository { get; }
}

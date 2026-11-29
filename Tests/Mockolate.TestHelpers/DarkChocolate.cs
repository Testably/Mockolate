namespace Mockolate.TestHelpers;

public sealed class DarkChocolate : IChocolate
{
	public int BitesTaken { get; private set; }

	public int Bite()
	{
		BitesTaken++;
		return BitesTaken;
	}
}

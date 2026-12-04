namespace Mockolate.Frameworks.TestHelpers.Domain;

/// <summary>
///     The test projects register a <see cref="FakeChocolateWrapper" /> as the default value of this interface.
/// </summary>
public interface IChocolateWrapper
{
	string Wrap(string type);
}

public sealed class FakeChocolateWrapper : IChocolateWrapper
{
	public string Wrap(string type)
		=> $"wrapped {type}";
}

public sealed class WrappingStation(IChocolateWrapper wrapper)
{
	public IChocolateWrapper Wrapper { get; } = wrapper;
}

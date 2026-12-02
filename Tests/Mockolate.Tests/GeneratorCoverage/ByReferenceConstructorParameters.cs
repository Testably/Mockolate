namespace Mockolate.Tests.GeneratorCoverage;

public interface IByReferenceConstructorDependency
{
	int GetValue();
}

/// <summary>
///     A <see langword="ref" /> constructor parameter, which the mock passes on by reference to the base constructor.
/// </summary>
public class RefConstructorParameter
{
	public RefConstructorParameter(IByReferenceConstructorDependency dependency, ref int count)
	{
		Dependency = dependency;
		ReceivedCount = count;
		count++;
	}

	public IByReferenceConstructorDependency Dependency { get; }
	public int ReceivedCount { get; }

	public virtual int Calculate()
		=> Dependency.GetValue() * ReceivedCount;
}

/// <summary>
///     An <see langword="out" /> constructor parameter, whose argument only reserves the position.
/// </summary>
public class OutConstructorParameter
{
	public OutConstructorParameter(int seed, out string result)
	{
		Seed = seed;
		result = $"seed {seed}";
	}

	public int Seed { get; }

	public virtual int Calculate()
		=> Seed * 2;
}

/// <summary>
///     A <see langword="ref readonly" /> constructor parameter, which warns (CS9192) when it gets an argument without
///     modifier.
/// </summary>
public abstract class RefReadOnlyConstructorParameter
{
	protected RefReadOnlyConstructorParameter(ref readonly int count, string name = "default")
	{
		ReceivedCount = count;
		Name = name;
	}

	public string Name { get; }
	public int ReceivedCount { get; }

	public abstract int Calculate();
}

/// <summary>
///     Constructors that only differ in the <see langword="in" /> modifier, so the mock must declare it too and the
///     constructor parameters reach the one that takes them by value, and an <see langword="in" /> constructor that
///     <c>CreateMock()</c> fills with dependencies.
/// </summary>
public class InConstructorParameter
{
	public InConstructorParameter(in int count)
	{
		CalledConstructor = $"in int({count})";
	}

	public InConstructorParameter(int count)
	{
		CalledConstructor = $"int({count})";
	}

	public InConstructorParameter(in IByReferenceConstructorDependency dependency, in int count)
	{
		Dependency = dependency;
		CalledConstructor = $"dependency, in int({count})";
	}

	public string CalledConstructor { get; }
	public IByReferenceConstructorDependency? Dependency { get; }

	public virtual int Calculate()
		=> Dependency?.GetValue() ?? -1;
}

/// <summary>
///     An optional <see langword="in" /> parameter, which <c>CreateMock()</c> passes with its default value.
/// </summary>
public abstract class OptionalInConstructorParameter
{
	protected OptionalInConstructorParameter(in int count = 3)
	{
		ReceivedCount = count;
	}

	public int ReceivedCount { get; }
}

namespace Mockolate.Tests.GeneratorCoverage;

public interface IRepository<T>
{
	T Get(T key);
}

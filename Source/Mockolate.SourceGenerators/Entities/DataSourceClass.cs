namespace Mockolate.SourceGenerators.Entities;

/// <summary>
///     A class that a <c>IMockDataSource</c> creates with mocked constructor dependencies, either for a parameter or as
///     the constructor dependency of another such class.
/// </summary>
/// <param name="ClassFullName">The fully qualified name of the class.</param>
/// <param name="Parameters">The parameters of the constructor that creates the class.</param>
/// <param name="IsMock">Whether the class is created as a class mock instead of with its constructor.</param>
/// <param name="IsAbstract">
///     Whether the class is abstract, so that a parameter of it gets a value from the default values of the behavior
///     before its mock.
/// </param>
internal sealed record DataSourceClass(
	string ClassFullName,
	EquatableArray<DataSourceParameter> Parameters,
	bool IsMock,
	bool IsAbstract = false);

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Methods and indexers with optional parameters, for which a left-out argument and an explicit
///     <see langword="null" /> both stand for the declared default value: a value type, a nullable reference type and a
///     nullable value type with non-default defaults, a nullable reference type whose default is <see langword="null" />,
///     a method whose only parameter is optional, one whose kept <see langword="object" /> value must not capture
///     matchers, a void method, a generic method, which keeps the classic overloads in union mode, and a method with six
///     parameters. Several optional parameters keep their <c>= null</c> defaults in classic mode, so that a call can skip
///     one by name. <c>WithSibling</c> has an optional parameter next to a same-named overload with fewer parameters, so
///     setups and verifications cannot leave out its parameter.
/// </summary>
public interface IOptionalMethodParameters
{
	int Count(int key, int count = 5);
	int Name(int key, string? name = "x");
	int NullableCount(int key, int? count = 5);
	int NullName(int key, string? name = null);
	int AllOptional(int count = 5);
	int WithObject(object? value, int count = 5);
	void VoidMethod(int key, int count = 5);
	int Generic<T>(T value, int count = 5);
	int Six(int a, int b, int c, int d, int e, string? f = "f");
	int SeveralOptional(int key, int count = 5, string? name = "x");
	int WithSibling(int key);
	int WithSibling(int key, int count = 5);
	int this[int key, int row = 5] { get; set; }
	string this[string type, string? flavor = "dark", int row = 1] { get; }
}

/// <summary>
///     A delegate with a trailing optional parameter.
/// </summary>
public delegate int OptionalParametersDelegate(int key, string? name = "x");

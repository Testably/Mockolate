namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Inherits methods that differ only in whether a parameter is passed by value or with <see langword="in" /> or
///     <c>ref readonly</c>. A type can declare them side by side, but the mock would give them the same setup or verify
///     members, so the generated mock implements all but the first one explicitly.
/// </summary>
public interface IMembersDifferingInPassingMode : IReadByValue, IReadByInReference, IReadByRefReadOnly
{
}

public interface IReadByValue
{
	string Read(int value);
}

public interface IReadByInReference
{
	string Read(in int value);
}

public interface IReadByRefReadOnly
{
	string Read(ref readonly int value);
}

/// <summary>
///     Declares overloads that differ only in whether a parameter is passed by value or with <see langword="in" /> or
///     <c>ref readonly</c>, which share the setup and verification of the first one, also when it returns another type.
/// </summary>
public interface IOverloadsDifferingInPassingMode
{
	string Read(int value);
	string Read(in int value);
	int Count(int value);
	string Count(in int value);
	string Write(ref readonly int value);
	string Write(int value);
}

/// <summary>
///     A class mock overrides both overloads of one class, which share one setup and verification as well. Of overloads
///     that a class and its base class declare, it only overrides the one of the derived class.
/// </summary>
public class OverloadsDifferingInPassingModeBase
{
	public virtual string Write(int value) => "value";
}

public class OverloadsDifferingInPassingModeDerived : OverloadsDifferingInPassingModeBase
{
	public virtual string Read(int value) => "value";
	public virtual string Read(ref readonly int value) => "ref readonly";
	public virtual string Write(in int value) => "in";
}

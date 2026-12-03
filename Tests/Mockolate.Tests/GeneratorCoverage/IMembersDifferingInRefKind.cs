namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Inherits methods that differ only in which of <see langword="in" />, <see langword="ref" /> and
///     <see langword="out" /> a parameter uses. They are different methods, but a type cannot declare them side by side
///     (CS0663), so the generated mock implements all but the first one explicitly.
/// </summary>
public interface IMembersDifferingInRefKind : IReadByIn, IReadByRef, IReadByOut
{
}

public interface IReadByIn
{
	string Read(in int value);
}

public interface IReadByRef
{
	string Read(ref int value);
}

public interface IReadByOut
{
	string Read(out int value);
}

/// <summary>
///     Declares a method next to the inherited one that differs only in <see langword="ref" /> instead of
///     <see langword="in" />, which does not hide it.
/// </summary>
public interface IReadByRefAndInherited : IReadByIn
{
	string Read(ref int value);
}

public class MembersDifferingInRefKindBase
{
	public virtual string Read(in int value) => "in";
	public virtual string Write(in int value) => "in";
}

/// <summary>
///     A class can override only one of two methods that differ in <see langword="ref" /> and <see langword="in" />:
///     the one of the most derived class when it is overridable, otherwise the inherited one.
/// </summary>
public class MembersDifferingInRefKindDerived : MembersDifferingInRefKindBase
{
	public virtual string Read(ref int value) => "ref";
#pragma warning disable CA1822 // Mark members as static
	public string Write(ref int value) => "ref";
#pragma warning restore CA1822
}

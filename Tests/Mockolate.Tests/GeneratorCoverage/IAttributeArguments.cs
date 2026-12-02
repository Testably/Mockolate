using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Members with attributes whose arguments need escaping, a suffix, a cast or parentheses when the generated code
///     repeats them.
/// </summary>
public interface IAttributeArguments
{
	[Argument(@"\d+")]
	[Argument(@"C:\temp\new")]
	[Argument("a\nb\r\tc\0d")]
	[Argument("a\"b'c")]
	[Argument("{0} \u2028 \U0001F36B")]
	[Argument("")]
	void Strings();

	[Argument('\'')]
	[Argument('"')]
	[Argument('\\')]
	[Argument('\n')]
	[Argument('\0')]
	[Argument(char.MaxValue)]
	void Characters();

	[Argument(double.NaN)]
	[Argument(double.PositiveInfinity)]
	[Argument(double.NegativeInfinity)]
	[Argument(double.MinValue)]
	[Argument(double.MaxValue)]
	[Argument(double.Epsilon)]
	[Argument(1D)]
	[Argument(-0D)]
	[Argument(-1.5)]
	[Argument(0.84551240822557006)]
	[Argument(float.NaN)]
	[Argument(float.PositiveInfinity)]
	[Argument(float.NegativeInfinity)]
	[Argument(float.MinValue)]
	[Argument(float.MaxValue)]
	[Argument(1F)]
	[Argument(-0.1F)]
	void FloatingPoints();

	[Argument(true)]
	[Argument(byte.MaxValue)]
	[Argument(sbyte.MinValue)]
	[Argument(short.MinValue)]
	[Argument(ushort.MaxValue)]
	[Argument(int.MinValue)]
	[Argument(int.MaxValue)]
	[Argument(uint.MaxValue)]
	[Argument(long.MinValue)]
	[Argument(long.MaxValue)]
	[Argument(ulong.MaxValue)]
	void Integers();

	[Argument(ArgumentLevel.Negative)]
	[Argument(ArgumentLevel.None)]
	[Argument((ArgumentLevel)42)]
	[Argument(ArgumentFlags.First | ArgumentFlags.Third)]
	[Argument((ArgumentFlags)0)]
	[Argument(LongArgumentLevel.Lowest)]
	[Argument(ULongArgumentLevel.Highest)]
	[Argument(SByteArgumentLevel.Lowest)]
	[Argument(ArgumentAttribute.NestedLevel.Negative)]
	void Enums();

	[Argument(typeof(int))]
	[Argument(typeof(int?))]
	[Argument(typeof(Nullable<>))]
	[Argument(typeof(string[]))]
	[Argument(typeof(int[,][]))]
	[Argument(typeof(List<>))]
	[Argument(typeof(Dictionary<,>))]
	[Argument(typeof(Dictionary<string, List<int?>>))]
	[Argument(typeof(ArgumentContainer<>.Nested))]
	[Argument(typeof(ArgumentContainer<>.Nested<>))]
	[Argument(typeof(ArgumentContainer<string>.Nested<int[]>))]
	[Argument(typeof(ArgumentAttribute.NestedLevel))]
	[Argument(typeof(void))]
	void Types();

	[Argument(Named = new[] { 1, -2, })]
	[Argument(Named = new object?[] { 1, (short)-2, 3L, 4D, "a\\b", '\'', null, typeof(List<>), ArgumentLevel.Negative, new[] { "\t", }, })]
	[Argument(Named = new object[0])]
	[Argument(Types = new[] { typeof(List<>), typeof(int), })]
	[Argument(Types = new Type[0])]
	[Argument(Levels = new[] { ArgumentLevel.Negative, (ArgumentLevel)42, })]
	[Argument(Texts = new[] { @"\d+", null, })]
	[ParamsArgument(1, 2D, "a\"b", null)]
	[ParamsArgument]
	void Arrays();

	[Argument((string?)null)]
	[Argument((Type?)null)]
	[Argument((object?)null)]
	[Argument((object)"a")]
	[Argument((object)typeof(int))]
	[ParamsArgument(null)]
	[Argument(Types = null, Texts = null, Text = null)]
	void Nulls();

	[Argument("a", Named = -1, Text = @"\d+")]
	[Argument(Named = 'x', Text = "a\nb")]
	[Argument(Named = ArgumentLevel.Negative)]
	[Argument(Named = typeof(Dictionary<,>))]
	[Argument(Named = double.NaN)]
	void NamedArguments();

	[Description("a\"b")]
	[DefaultValue(-1)]
	[Argument(@"\d+")]
	string Property { get; set; }

	[Description(@"C:\temp")]
	[Argument(ArgumentLevel.Negative)]
	event EventHandler Event;

	[Argument(@"\d+")]
	[DefaultValue(typeof(TimeSpan), "00:00:01")]
	string this[int index] { get; }
}

public abstract class AttributeArgumentsBase
{
	[Argument(@"\d+", Named = ArgumentLevel.Negative)]
	[Description("a\"b")]
	public virtual int VirtualMethod() => 0;

	[Argument('\'', Text = "a\nb")]
	[DefaultValue(-1)]
	public abstract int AbstractProperty { get; set; }

	[Argument(double.NaN, Types = new[] { typeof(List<>), })]
	public abstract event EventHandler? AbstractEvent;

	[Argument((short)-1)]
	[Argument(ProtectedLevel.Negative, Named = typeof(ProtectedLevel))]
	protected abstract void ProtectedMethod();

	protected enum ProtectedLevel { Negative = -1, }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public sealed class ArgumentAttribute : Attribute
{
	public enum NestedLevel { Negative = -1, }

	public ArgumentAttribute()
	{
	}

	public ArgumentAttribute(object? value)
	{
	}

	public ArgumentAttribute(string? text)
	{
	}

	public ArgumentAttribute(Type? type)
	{
	}

	public object? Named { get; set; }
	public string? Text { get; set; }
	public Type[]? Types { get; set; }
	public ArgumentLevel[]? Levels { get; set; }
	public string?[]? Texts { get; set; }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public sealed class ParamsArgumentAttribute : Attribute
{
	public ParamsArgumentAttribute(params object?[]? values)
	{
	}
}

public enum ArgumentLevel { Negative = -5, None = 0, }

[Flags]
public enum ArgumentFlags { First = 1, Second = 2, Third = 4, }

public enum LongArgumentLevel : long { Lowest = long.MinValue, }

public enum ULongArgumentLevel : ulong { Highest = ulong.MaxValue, }

public enum SByteArgumentLevel : sbyte { Lowest = sbyte.MinValue, }

public class ArgumentContainer<T>
{
	public class Nested
	{
	}

	public class Nested<TNested>
	{
	}
}

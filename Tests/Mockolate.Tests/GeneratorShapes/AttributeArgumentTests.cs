using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Mockolate.Tests.GeneratorCoverage;

namespace Mockolate.Tests.GeneratorShapes;

public sealed partial class AttributeArgumentTests
{
	private const BindingFlags DeclaredMembers =
		BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

	[Test]
	[Arguments(nameof(IAttributeArguments.Strings), 6)]
	[Arguments(nameof(IAttributeArguments.Characters), 6)]
	[Arguments(nameof(IAttributeArguments.FloatingPoints), 17)]
	[Arguments(nameof(IAttributeArguments.Integers), 11)]
	[Arguments(nameof(IAttributeArguments.Enums), 9)]
	[Arguments(nameof(IAttributeArguments.Types), 13)]
	[Arguments(nameof(IAttributeArguments.Arrays), 9)]
	[Arguments(nameof(IAttributeArguments.Nulls), 7)]
	[Arguments(nameof(IAttributeArguments.NamedArguments), 5)]
	[Arguments(nameof(IAttributeArguments.Property), 3)]
	[Arguments(nameof(IAttributeArguments.Event), 2)]
	[Arguments("Item", 2)]
	public async Task InterfaceMember_ShouldRepeatTheAttributesWithEqualArguments(string memberName, int expectedCount)
	{
		IAttributeArguments sut = IAttributeArguments.CreateMock();

		string[] expected = DescribeAttributes(typeof(IAttributeArguments), memberName);
		string[] actual = DescribeAttributes(sut.GetType(), memberName);

		await That(expected).HasCount(expectedCount);
		await That(actual).IsEqualTo(expected);
	}

	[Test]
	[Arguments(nameof(AttributeArgumentsBase.VirtualMethod), 2)]
	[Arguments(nameof(AttributeArgumentsBase.AbstractProperty), 2)]
	[Arguments(nameof(AttributeArgumentsBase.AbstractEvent), 1)]
	[Arguments("ProtectedMethod", 2)]
	public async Task ClassMember_ShouldRepeatTheAttributesWithEqualArguments(string memberName, int expectedCount)
	{
		AttributeArgumentsBase sut = AttributeArgumentsBase.CreateMock();

		string[] expected = DescribeAttributes(typeof(AttributeArgumentsBase), memberName);
		string[] actual = DescribeAttributes(sut.GetType(), memberName);

		await That(expected).HasCount(expectedCount);
		await That(actual).IsEqualTo(expected);
	}

	private static string[] DescribeAttributes(Type type, string memberName)
		=> type.GetMember(memberName, DeclaredMembers).Single()
			.GetCustomAttributesData()
			// The compiler adds its nullability attributes where the annotations differ from those of the context.
			.Where(attribute => attribute.AttributeType.Namespace != "System.Runtime.CompilerServices")
			.Select(attribute => string.Join(", ",
			[
				attribute.Constructor.ToString(),
				..attribute.ConstructorArguments.Select(Describe),
				..attribute.NamedArguments.Select(argument => $"{argument.MemberName} = {Describe(argument.TypedValue)}"),
			]))
			.ToArray();

	/// <summary>
	///     Describes the type and the exact value, so that also an escaped character, a negative zero or a value boxed
	///     as another type make a difference.
	/// </summary>
	private static string Describe(CustomAttributeTypedArgument argument)
		=> $"({argument.ArgumentType}) " + argument.Value switch
		{
			null => "null",
			IReadOnlyCollection<CustomAttributeTypedArgument> values => $"[{string.Join(", ", values.Select(Describe))}]",
			string text => string.Join(" ", text.Select(character => ((int)character).ToString("X4"))),
			char character => ((int)character).ToString("X4"),
			double number => BitConverter.ToString(BitConverter.GetBytes(number)),
			float number => BitConverter.ToString(BitConverter.GetBytes(number)),
			IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
			_ => argument.Value.ToString(),
		};
}

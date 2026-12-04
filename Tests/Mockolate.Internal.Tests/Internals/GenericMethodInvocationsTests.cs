using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Mockolate.Interactions;
using Mockolate.Parameters;

namespace Mockolate.Internal.Tests.Internals;

public sealed partial class GenericMethodInvocationsTests
{
	[Test]
	public async Task TryGetInvocation_ShouldRequireTheNameAndTheParameterCount()
	{
		MethodInvocation<int, string> invocation = new("Ns.IFoo.Send<System.Int32>", [typeof(int),], 1, "a");

		bool matching = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Send<>", 2, null,
			out IMethodInvocationParameters result);
		bool otherName = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Get<>", 2, null, out _);
		bool otherCount = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Send<>", 1, null, out _);
		bool noMethod = GenericMethodInvocations.TryGetInvocation(new PropertyGetterAccess("Ns.IFoo.Send<>"),
			"Ns.IFoo.Send<>", 0, null, out _);

		await That(matching).IsTrue();
		await That(result).IsSameAs(invocation);
		await That(otherName).IsFalse();
		await That(otherCount).IsFalse();
		await That(noMethod).IsFalse();
	}

	[Test]
	[MethodDataSource(nameof(ProvideCalls))]
	public async Task TryGetInvocation_ShouldCountTheTypeArgumentsOfTheMethod(string name, Type[] typeArguments,
		string genericMethodName, bool expected)
	{
		MethodInvocation<int> invocation = new(name, typeArguments, 1);

		bool result = GenericMethodInvocations.TryGetInvocation(invocation, genericMethodName, 1, null, out _);

		await That(result).IsEqualTo(expected);
	}

	public static IEnumerable<Func<(string, Type[], string, bool)>> ProvideCalls()
	{
		yield return () => ("Ns.IFoo.Send<System.Int32>", [typeof(int),], "Ns.IFoo.Send<>", true);
		yield return () => ("Ns.IFoo.Send<System.Int32, System.String>", [typeof(int), typeof(string),], "Ns.IFoo.Send<>", false);
		yield return () => ("Ns.IFoo.Send<System.Int32, System.String>", [typeof(int), typeof(string),], "Ns.IFoo.Send<,>", true);
		yield return () => ("Ns.IFoo.Send<System.Collections.Generic.Dictionary`2[System.Int32,System.String]>",
			[typeof(Dictionary<int, string>),], "Ns.IFoo.Send<>", true);
		yield return () => ("Ns.IFoo<System.Int32, System.String>.Send<System.Int32>", [typeof(int),],
			"Ns.IFoo<System.Int32, System.String>.Send<>", true);
		yield return () => ("Ns.IFoo.Get<System.Int32>", [typeof(int),], "Ns.IFoo.Send<>", false);
		yield return () => ("Ns.IFoo.Send", [], "Ns.IFoo.Send<>", false);
		yield return () => ("Ns.IFoo.Send<System.Int32>", [], "Ns.IFoo.Send<>", false);
	}

	[Test]
	public async Task TryGetInvocation_ShouldCountTheRecordedTypeArgumentsAndNotTheCommasInTheName()
	{
		MethodInvocation<int> invocation = new("Ns.IFoo.Send<Some, Name>", [typeof(int),], 1);

		bool ofOneTypeParameter = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Send<>", 1, null, out _);
		bool ofTwoTypeParameters = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Send<,>", 1, null, out _);

		await That(ofOneTypeParameter).IsTrue();
		await That(ofTwoTypeParameters).IsFalse();
	}

	[Test]
	public async Task TryGetInvocation_ShouldRequireTheCallToBeOfTheOverload()
	{
		MethodInvocation<int> invocation = new("Ns.IFoo.Send<System.String>", [typeof(string),], 1);

		bool ofOverload = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Send<>", 1,
			parameters => parameters.GetParameterTypeAt(0) == typeof(int), out _);
		bool ofOtherOverload = GenericMethodInvocations.TryGetInvocation(invocation, "Ns.IFoo.Send<>", 1,
			parameters => parameters.GetParameterTypeAt(0) == typeof(int?), out _);

		await That(ofOverload).IsTrue();
		await That(ofOtherOverload).IsFalse();
	}

	[Test]
	[MethodDataSource(nameof(ProvideTypeArguments))]
	public async Task IsTypeArgument_ShouldCompareTheParameterTypeWithTheTypeArgument(Type[] typeArguments,
		int typeArgumentIndex, bool expected)
	{
		MethodInvocation<int> invocation = new("Ns.IFoo.Send<T>", typeArguments, 1);

		bool result = GenericMethodInvocations.IsTypeArgument(invocation, 0, typeArgumentIndex);

		await That(result).IsEqualTo(expected);
	}

	public static IEnumerable<Func<(Type[], int, bool)>> ProvideTypeArguments()
	{
		yield return () => ([typeof(int),], 0, true);
		yield return () => ([typeof(string),], 0, false);
		yield return () => ([typeof(string), typeof(int),], 0, false);
		yield return () => ([typeof(string), typeof(int),], 1, true);
		yield return () => ([typeof(int), typeof(string),], 0, true);
		yield return () => ([typeof(int), typeof(string),], 1, false);
		yield return () => ([typeof(int), typeof(string),], 2, false);
		yield return () => ([typeof(int), typeof(string),], -1, false);
		yield return () => ([typeof(int[]),], 0, false);
		yield return () => ([typeof(int?),], 0, false);
		yield return () => ([new { Value = 1, }.GetType(), typeof(int),], 1, true);
		yield return () => ([], 0, false);
	}

	[Test]
	public async Task IsTypeArgument_WithATypeOfTheSameNameFromAnotherAssembly_ShouldReturnFalse()
	{
		Type otherInt32 = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Other"), AssemblyBuilderAccess.Run)
			.DefineDynamicModule("Other").DefineType("System.Int32", TypeAttributes.Public).CreateTypeInfo()!;
		MethodInvocation<int> invocation = new("Ns.IFoo.Send<System.Int32>", [otherInt32,], 1);

		bool result = GenericMethodInvocations.IsTypeArgument(invocation, 0, 0);

		await That(otherInt32.ToString()).IsEqualTo(typeof(int).ToString());
		await That(result).IsFalse().Because("the types are compared, not their names");
	}

	[Test]
	public async Task IsTypeArgument_WhenNullable_ShouldCompareTheUnderlyingType()
	{
		MethodInvocation<int?, int> invocation = new("Ns.IFoo.Send<System.Int32>", [typeof(int),], 1, 2);

		bool ofNullable = GenericMethodInvocations.IsTypeArgument(invocation, 0, 0, true);
		bool ofNullableAsPlain = GenericMethodInvocations.IsTypeArgument(invocation, 0, 0);
		bool ofPlainAsNullable = GenericMethodInvocations.IsTypeArgument(invocation, 1, 0, true);

		await That(ofNullable).IsTrue();
		await That(ofNullableAsPlain).IsFalse();
		await That(ofPlainAsNullable).IsFalse();
	}

	[Test]
	public async Task IsTypeArgument_WithoutAParameterAtTheIndex_ShouldReturnFalse()
	{
		MethodInvocation<int> invocation = new("Ns.IFoo.Send<System.Int32>", [typeof(int),], 1);

		bool result = GenericMethodInvocations.IsTypeArgument(invocation, 1, 0);

		await That(result).IsFalse();
	}

	[Test]
	public async Task TryGetValue_ShouldCastTheArgument()
	{
		MethodInvocation<object?, object?> invocation = new("M<T>", "a", null);

		bool asString = GenericMethodInvocations.TryGetValue(invocation, 0, out string? text);
		bool asInt = GenericMethodInvocations.TryGetValue(invocation, 0, out int _);
		bool nullAsString = GenericMethodInvocations.TryGetValue(invocation, 1, out string? nullText);
		bool nullAsInt = GenericMethodInvocations.TryGetValue(invocation, 1, out int _);

		await That(asString).IsTrue();
		await That(text).IsEqualTo("a");
		await That(asInt).IsFalse();
		await That(nullAsString).IsTrue();
		await That(nullText).IsNull();
		await That(nullAsInt).IsFalse().Because("a value type cannot be null");
	}

	[Test]
	public async Task Matches_WithIParametersMatch_ShouldForwardTheArguments()
	{
		RecordingParametersMatch matcher = new(true);
		MethodInvocation<int, string> invocation = new("M<T>", 1, "a");

		bool result = GenericMethodInvocations.Matches(matcher, invocation, "p1", "p2");

		await That(result).IsTrue();
		await That(matcher.Received).HasCount(1);
		await That(matcher.Received[0]).IsEqualTo(new object?[] { 1, "a", });
	}

	[Test]
	public async Task Matches_WithINamedParametersMatch_ShouldForwardTheNamedArguments()
	{
		RecordingNamedParametersMatch matcher = new(false);
		MethodInvocation<int, string> invocation = new("M<T>", 1, "a");

		bool result = GenericMethodInvocations.Matches(matcher, invocation, "p1", "p2");

		await That(result).IsFalse();
		await That(matcher.Received).HasCount(1);
		await That(matcher.Received[0]).IsEqualTo(new[] { ("p1", (object?)1), ("p2", (object?)"a"), });
	}

	[Test]
	public async Task Matches_WithUnknownIParameters_ShouldReturnTrue()
	{
		MethodInvocation<int> invocation = new("M<T>", 1);

		bool result = GenericMethodInvocations.Matches(Match.AnyParameters(), invocation, "p1");

		await That(result).IsTrue();
	}

	private sealed class RecordingParametersMatch(bool result) : IParameters, IParametersMatch
	{
		public List<object?[]> Received { get; } = new();

		public bool Matches(ReadOnlySpan<object?> values)
		{
			Received.Add(values.ToArray());
			return result;
		}
	}

	private sealed class RecordingNamedParametersMatch(bool result) : IParameters, INamedParametersMatch
	{
		public List<(string, object?)[]> Received { get; } = new();

		public bool Matches(ReadOnlySpan<(string, object?)> values)
		{
			Received.Add(values.ToArray());
			return result;
		}
	}
}

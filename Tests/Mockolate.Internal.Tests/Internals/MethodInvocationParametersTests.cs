using System.Collections.Generic;
using System.Linq;
using Mockolate.Interactions;

namespace Mockolate.Internal.Tests.Internals;

public sealed partial class MethodInvocationParametersTests
{
	[Test]
	[MethodDataSource(nameof(ProvideInvocations))]
	public async Task GetParameterValueAt_ShouldReturnTheArgumentsAndNullOutsideOfThem(
		IMethodInvocationParameters invocation, object?[] expectedValues)
	{
		object?[] values = new object?[invocation.ParameterCount + 1];
		for (int i = 0; i < values.Length; i++)
		{
			values[i] = invocation.GetParameterValueAt(i);
		}

		await That(invocation.ParameterCount).IsEqualTo(expectedValues.Length);
		await That(values).IsEqualTo([..expectedValues, null,])
			.Because("an index after the last parameter has no argument");
	}

	[Test]
	[MethodDataSource(nameof(ProvideInvocations))]
	public async Task GetParameterTypeAt_ShouldReturnTheParameterTypesAndNullOutsideOfThem(
		IMethodInvocationParameters invocation, object?[] expectedValues)
	{
		Type?[] expectedTypes = [typeof(int), typeof(string), typeof(bool), typeof(char),];
		Type?[] types = new Type?[invocation.ParameterCount + 1];
		for (int i = 0; i < types.Length; i++)
		{
			types[i] = invocation.GetParameterTypeAt(i);
		}

		await That(types).IsEqualTo([..expectedTypes.Take(expectedValues.Length), null,])
			.Because("an index after the last parameter has no type");
	}

	[Test]
	[MethodDataSource(nameof(ProvideInvocations))]
	public async Task GetTypeArguments_WithoutTypeArguments_ShouldBeEmpty(
		IMethodInvocationParameters invocation, object?[] expectedValues)
	{
		IReadOnlyList<Type> typeArguments = ((IMethodInteraction)invocation).GetTypeArguments();

		await That(typeArguments).IsEmpty();
	}

	[Test]
	[MethodDataSource(nameof(ProvideGenericInvocations))]
	public async Task GetTypeArguments_WithTypeArguments_ShouldReturnThem(
		IMethodInvocationParameters invocation, object?[] expectedValues)
	{
		IReadOnlyList<Type> typeArguments = ((IMethodInteraction)invocation).GetTypeArguments();

		await That(typeArguments).IsEqualTo([typeof(int), typeof(string),]);
		await That(invocation.ParameterCount).IsEqualTo(expectedValues.Length);
		for (int i = 0; i < expectedValues.Length; i++)
		{
			await That(invocation.GetParameterValueAt(i)).IsEqualTo(expectedValues[i]);
		}
	}

	[Test]
	public async Task Constructor_WithNullTypeArguments_ShouldThrowArgumentNullException()
	{
		void Act() => _ = new MethodInvocation<int>("M", null!, 1);

		await That(Act).Throws<ArgumentNullException>().WithParamName("typeArguments");
	}

	public static IEnumerable<Func<(IMethodInvocationParameters, object?[])>> ProvideGenericInvocations()
	{
		Type[] typeArguments = [typeof(int), typeof(string),];
		yield return () => (new MethodInvocation("M<,>", typeArguments), []);
		yield return () => (new MethodInvocation<int>("M<,>", typeArguments, 1), [1,]);
		yield return () => (new MethodInvocation<int, string>("M<,>", typeArguments, 1, "a"), [1, "a",]);
		yield return () => (new MethodInvocation<int, string, bool>("M<,>", typeArguments, 1, "a", true), [1, "a", true,]);
		yield return () => (new MethodInvocation<int, string, bool, char>("M<,>", typeArguments, 1, "a", true, 'c'), [1, "a", true, 'c',]);
	}

	public static IEnumerable<Func<(IMethodInvocationParameters, object?[])>> ProvideInvocations()
	{
		yield return () => (new MethodInvocation("M"), []);
		yield return () => (new MethodInvocation<int>("M", 1), [1,]);
		yield return () => (new MethodInvocation<int, string>("M", 1, "a"), [1, "a",]);
		yield return () => (new MethodInvocation<int, string, bool>("M", 1, "a", true), [1, "a", true,]);
		yield return () => (new MethodInvocation<int, string, bool, char>("M", 1, "a", true, 'c'), [1, "a", true, 'c',]);
	}
}

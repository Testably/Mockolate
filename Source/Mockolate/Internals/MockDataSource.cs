using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mockolate.Exceptions;

namespace Mockolate.Internals;

/// <summary>
///     Creates mocks and classes with mocked dependencies for test framework integrations, without reflection.
/// </summary>
/// <remarks>
///     Every assembly in which the Mockolate source generator discovered a member with an attribute that implements
///     <see cref="IMockDataSource" /> registers the code to create its parameter types from a module initializer. It is public only for the code that the source generator emits.
/// </remarks>
#if !DEBUG
[DebuggerNonUserCode]
#endif
[EditorBrowsable(EditorBrowsableState.Never)]
public static class MockDataSource
{
	/// <summary>
	///     Creates a value of <paramref name="type" /> with the code generated into the <paramref name="assembly" />.
	/// </summary>
	/// <param name="assembly">The assembly that declares the member whose parameter is created.</param>
	/// <param name="type">The type to create.</param>
	/// <param name="behavior">
	///     The behavior of the created mocks and of the default values, or <see langword="null" /> for
	///     <c>MockBehavior.Default</c>.
	/// </param>
	/// <param name="resolve">Supplies the constructor arguments that must not be new mocks.</param>
	/// <param name="value">The created value.</param>
	/// <returns>
	///     <see langword="true" /> when the generated code of the <paramref name="assembly" /> can create a value of
	///     <paramref name="type" />: a value from the default values of the <paramref name="behavior" /> or else a mock for
	///     an interface, delegate or abstract class, a class with mocked dependencies, or for the other types of
	///     parameters a value from the default values of the <paramref name="behavior" />, like an un-configured mock
	///     member returns.
	/// </returns>
	/// <exception cref="ArgumentNullException">
	///     The <paramref name="assembly" />, the <paramref name="type" /> or the <paramref name="resolve" /> is
	///     <see langword="null" />.
	/// </exception>
	/// <exception cref="MockException">
	///     Neither the <paramref name="resolve" /> nor the default values of the <paramref name="behavior" /> supply an
	///     argument for a constructor parameter that is neither mockable, creatable, nullable nor optional, or the
	///     <paramref name="resolve" /> supplies an argument that does not have the type of the parameter.
	/// </exception>
	public static bool TryCreate(Assembly assembly, Type type, MockBehavior? behavior, MockArgumentResolver resolve,
		out object? value)
	{
		if (assembly is null)
		{
			throw new ArgumentNullException(nameof(assembly));
		}

		if (type is null)
		{
			throw new ArgumentNullException(nameof(type));
		}

		if (resolve is null)
		{
			throw new ArgumentNullException(nameof(resolve));
		}

		return GetFactory(assembly)(type, behavior, resolve, out value);
	}

	/// <summary>
	///     Creates the delegate of a <c>[Deferred]</c> parameter of the <paramref name="delegateType" />, such as
	///     <c>Func&lt;T&gt;</c>, with the code generated into the <paramref name="assembly" />: each call of the delegate
	///     creates a new value of the type it returns, like <see cref="TryCreate" />.
	/// </summary>
	/// <param name="assembly">The assembly that declares the member whose parameter is created.</param>
	/// <param name="delegateType">The type of the delegate to create.</param>
	/// <param name="behavior">
	///     The behavior of the values that the delegate creates, or <see langword="null" /> for
	///     <c>MockBehavior.Default</c>.
	/// </param>
	/// <param name="resolve">Supplies the constructor arguments that must not be new mocks, when the delegate is called.</param>
	/// <param name="value">The created delegate.</param>
	/// <returns>
	///     <see langword="true" /> when the generated code of the <paramref name="assembly" /> can create a delegate of
	///     <paramref name="delegateType" />.
	/// </returns>
	/// <exception cref="ArgumentNullException">
	///     The <paramref name="assembly" />, the <paramref name="delegateType" /> or the <paramref name="resolve" /> is
	///     <see langword="null" />.
	/// </exception>
	public static bool TryCreateDeferred(Assembly assembly, Type delegateType, MockBehavior? behavior,
		MockArgumentResolver resolve, out object? value)
	{
		if (assembly is null)
		{
			throw new ArgumentNullException(nameof(assembly));
		}

		if (delegateType is null)
		{
			throw new ArgumentNullException(nameof(delegateType));
		}

		if (resolve is null)
		{
			throw new ArgumentNullException(nameof(resolve));
		}

		GetFactory(assembly);
		return MockDataSourceRegistry.GetDeferred(assembly)(delegateType, behavior, resolve, out value);
	}

	/// <summary>
	///     The value that the default values of the <paramref name="behavior" /> configure for a test parameter of
	///     type <typeparamref name="T" />, or else the value of the <paramref name="create" /> callback.
	/// </summary>
	/// <remarks>
	///     The default values are asked with the <see cref="ParameterRequest" />, so that an <c>[AsDefault]</c> parameter
	///     is not the value of another test parameter. A value that is
	///     <see langword="null" /> or not a <typeparamref name="T" /> counts as no value. The <paramref name="create" />
	///     callback receives the <paramref name="behavior" />, so that the generated code can pass a static lambda.
	/// </remarks>
	public static T GetParameterValue<T>(MockBehavior behavior, Func<MockBehavior, T> create)
		=> behavior.DefaultValue.GenerateValue(typeof(T), ParameterRequest) is T configured
			? configured
			: create(behavior);

	/// <summary>
	///     Whether the <paramref name="parameters" /> of a default value request are the
	///     <see cref="ParameterRequest" />.
	/// </summary>
	public static bool IsParameterRequest(object?[] parameters)
		=> ReferenceEquals(parameters, ParameterRequest);

	/// <summary>
	///     The empty parameters with which the default values are asked for the value of a test parameter, also by the
	///     typed <c>Generate</c> overloads. A new array, because the compiler passes the shared empty array for a call
	///     without parameters.
	/// </summary>
	/// <remarks>
	///     A default value factory that asks the default values for another type should not pass these parameters on,
	///     because the factory of an <c>[AsDefault]</c> parameter does not answer such a request.
	/// </remarks>
	public static object?[] ParameterRequest { get; } = CreateParameterRequest();

#pragma warning disable CA1825 // Avoid zero-length array allocations: the instance identifies the request
	private static object?[] CreateParameterRequest()
		=> new object?[0];
#pragma warning restore CA1825

	private static MockDataSourceFactory GetFactory(Assembly assembly)
	{
		if (!MockDataSourceRegistry.TryGet(assembly, out MockDataSourceFactory? factory))
		{
			// Test frameworks read the attributes from metadata, which does not run the module initializer.
			RuntimeHelpers.RunModuleConstructor(assembly.ManifestModule.ModuleHandle);
			factory = MockDataSourceRegistry.GetOrRegisterNone(assembly);
		}

		return factory;
	}
}

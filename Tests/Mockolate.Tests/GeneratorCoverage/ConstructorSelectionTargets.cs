using Microsoft.Extensions.DependencyInjection;

namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     An <see langword="internal" /> constructor is accessible to mocks created in the same assembly.
/// </summary>
public class ConstructorDependencyInternal
{
	internal ConstructorDependencyInternal(IConstructorDependency dependency)
	{
		Dependency = dependency;
	}

	public IConstructorDependency Dependency { get; }
}

/// <summary>
///     A <see langword="private" /> constructor is never called, even when it has more parameters.
/// </summary>
public class ConstructorDependencyPrivate
{
	public ConstructorDependencyPrivate(IConstructorDependency dependency)
	{
		Dependency = dependency;
	}

	// ReSharper disable once UnusedMember.Local
	private ConstructorDependencyPrivate(IConstructorDependency dependency, IConstructorOtherDependency other)
	{
		Dependency = dependency;
		Other = other;
	}

	public IConstructorDependency Dependency { get; }
	public IConstructorOtherDependency? Other { get; }
}

/// <summary>
///     The constructor marked with <c>[ActivatorUtilitiesConstructor]</c> is filled instead of the one with the most
///     parameters.
/// </summary>
public class ConstructorDependencyActivatorUtilities
{
	[ActivatorUtilitiesConstructor]
	public ConstructorDependencyActivatorUtilities(IConstructorDependency dependency)
	{
		Dependency = dependency;
	}

	public ConstructorDependencyActivatorUtilities(IConstructorDependency dependency,
		IConstructorOtherDependency other)
	{
		Dependency = dependency;
		Other = other;
	}

	public IConstructorDependency Dependency { get; }
	public IConstructorOtherDependency? Other { get; }
}

/// <summary>
///     <c>CreateMock(out ...)</c> calls the constructor marked with <c>[ActivatorUtilitiesConstructor]</c>.
/// </summary>
public sealed class ConstructorDependencySealedActivatorUtilities
{
	public ConstructorDependencySealedActivatorUtilities(IConstructorDependency dependency)
	{
		Dependency = dependency;
	}

	[ActivatorUtilitiesConstructor]
	public ConstructorDependencySealedActivatorUtilities(IConstructorOtherDependency other)
	{
		Other = other;
	}

	public IConstructorDependency? Dependency { get; }
	public IConstructorOtherDependency? Other { get; }
}

/// <summary>
///     The constructor marked with <c>[ActivatorUtilitiesConstructor]</c> wins even over a parameterless one.
/// </summary>
public class ConstructorDependencyActivatorUtilitiesOverParameterless
{
	public ConstructorDependencyActivatorUtilitiesOverParameterless()
	{
	}

	[ActivatorUtilitiesConstructor]
	public ConstructorDependencyActivatorUtilitiesOverParameterless(IConstructorDependency dependency)
	{
		Dependency = dependency;
	}

	public IConstructorDependency? Dependency { get; }
}

/// <summary>
///     An earlier constructor that accepts the same arguments as the marked one must not take over when the mock is
///     recreated from the filled arguments, e.g. by <c>Implementing&lt;T&gt;()</c>.
/// </summary>
public class ConstructorDependencyActivatorUtilitiesAfterObject
{
	public ConstructorDependencyActivatorUtilitiesAfterObject(object value)
	{
		Kind = "object";
	}

	[ActivatorUtilitiesConstructor]
	public ConstructorDependencyActivatorUtilitiesAfterObject(IConstructorDependency dependency)
	{
		Kind = "marked";
	}

	public string Kind { get; }
}

/// <summary>
///     An earlier constructor with an optional parameter that accepts the arguments of the marked one must not take over
///     when the mock is recreated from the filled arguments.
/// </summary>
public class ConstructorDependencyActivatorUtilitiesAfterOptional
{
	public ConstructorDependencyActivatorUtilitiesAfterOptional(IConstructorDependency dependency, int retries = 0)
	{
		Kind = "optional";
	}

	[ActivatorUtilitiesConstructor]
	public ConstructorDependencyActivatorUtilitiesAfterOptional(IConstructorDependency dependency)
	{
		Kind = "marked";
	}

	public string Kind { get; }
}

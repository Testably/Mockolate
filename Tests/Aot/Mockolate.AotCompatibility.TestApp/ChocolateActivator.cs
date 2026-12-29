using System.Diagnostics.CodeAnalysis;

namespace Mockolate.AotCompatibility.TestApp;

public abstract class ChocolateActivator : IChocolateActivator
{
	[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
	public virtual Type RecipeType { get; set; } = typeof(Calculate);

	public abstract T Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>();

	[return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
	public virtual Type Resolve([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
		=> type;

	public abstract int this[[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type type] { get; set; }
}

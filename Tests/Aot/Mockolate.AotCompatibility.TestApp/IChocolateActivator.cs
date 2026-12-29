using System.Diagnostics.CodeAnalysis;

namespace Mockolate.AotCompatibility.TestApp;

public interface IChocolateActivator
{
	[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
	Type RecipeType { get; set; }

	T Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>();

	[return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
	Type Resolve([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type);

	int this[[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type type] { get; set; }
}

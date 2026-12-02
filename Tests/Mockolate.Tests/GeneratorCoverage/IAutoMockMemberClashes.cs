namespace Mockolate.Tests.GeneratorCoverage;

/// <summary>
///     Returns interfaces whose inherited members clash in the mock, so that auto-mocking generates their mocks without a
///     <c>CreateMock</c> call.
/// </summary>
public interface IAutoMockMemberClashes
{
	IGenericMethodSiblings GenericMethodSiblings { get; }
	IGenericMethodRenamedHidingDerived GenericMethodRenamedHiding { get; }
	IMembersDifferingInRefKind MembersDifferingInRefKind { get; }
	IIndexerOverloads IndexerOverloads { get; }
	IPropertyNamedLikeIndexer PropertyNamedLikeIndexer { get; }
}

using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Entities;
using Type = Mockolate.SourceGenerators.Entities.Type;

namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     Per-compilation cache for symbol-keyed entity records. Roslyn returns canonical
///     <see cref="ITypeSymbol" /> instances for the same type within one compilation, so
///     deduplicating on symbol identity is sound and lets a generator build that touches the
///     same shared types (<see langword="string" />, <see langword="int" />, <see cref="System.Threading.Tasks.Task" />,
///     etc.) hundreds of times allocate the entity record only once.
/// </summary>
/// <remarks>
///     Caches MUST NOT cross compilation boundaries — the symbols won't survive. The
///     <see cref="ConditionalWeakTable{TKey,TValue}" /> guarantees the cache is collected when
///     the <see cref="Compilation" /> is. Cache lookup is exposed through
///     <see cref="EnterScope" /> so the existing entity constructors can stay parameter-stable.
/// </remarks>
internal sealed class EntityCache
{
	private static readonly ConditionalWeakTable<Compilation, EntityCache> _caches = new();

	private readonly ConcurrentDictionary<IParameterSymbol, MethodParameter> _parameters = new(SymbolEqualityComparer.IncludeNullability);

	// IncludeNullability is essential — Default would treat `string` and `string?` as the same
	// key, but the resulting Type/MethodParameter records carry different `CanBeNullable` /
	// `IsNullableAnnotated` flags and produce different generated code.
	private readonly ConcurrentDictionary<ITypeSymbol, Type> _types = new(SymbolEqualityComparer.IncludeNullability);

	private readonly ConcurrentDictionary<ITypeSymbol, MockClass> _discoveredMock = new(SymbolEqualityComparer.Default);

	private readonly ConcurrentDictionary<ITypeSymbol[], MockClass[]> _createdMocks = new(TypesComparer.Instance);

	private readonly Dictionary<IAssemblySymbol, string> _externAliases;

	private EntityCache(Compilation compilation)
	{
		_externAliases = GetExternAliases(compilation);
		CanNameUnscopedRefAttribute = CanNameCodeAnalysisAttribute("UnscopedRefAttribute", compilation, _externAliases);
		CanNameTrimAttributes =
			CanNameCodeAnalysisAttribute("DynamicallyAccessedMembersAttribute", compilation, _externAliases) &&
			CanNameCodeAnalysisAttribute("UnconditionalSuppressMessageAttribute", compilation, _externAliases);
	}

	/// <summary>
	///     Whether the generated code can name <c>System.Diagnostics.CodeAnalysis.UnscopedRefAttribute</c>: the
	///     compilation declares it, as a hand-written polyfill, or exactly one referenced assembly declares it accessibly
	///     without an extern alias. A polyfill of another source generator, such as PolySharp, is not visible here. A
	///     framework without the attribute, such as <c>netstandard2.0</c>, accepts a mock without it.
	/// </summary>
	public bool CanNameUnscopedRefAttribute { get; }

	/// <summary>
	///     Whether the generated code can name both <c>DynamicallyAccessedMembersAttribute</c> and
	///     <c>UnconditionalSuppressMessageAttribute</c>, under the same conditions as
	///     <see cref="CanNameUnscopedRefAttribute" />. A framework without them has no trim analysis.
	/// </summary>
	public bool CanNameTrimAttributes { get; }

	[field: ThreadStatic] public static EntityCache? Current { get; private set; }

	public static EntityCache GetOrCreate(Compilation compilation)
		=> _caches.GetValue(compilation, static c => new EntityCache(c));

	public static Scope EnterScope(EntityCache cache)
	{
		EntityCache? previous = Current;
		Current = cache;
		return new Scope(previous);
	}

	public Type GetOrAddType(ITypeSymbol symbol, Func<ITypeSymbol, Type> factory)
		=> _types.GetOrAdd(symbol, factory);

	/// <summary>
	///     The mock discovered for auto-mocking of <paramref name="symbol" />, shared by all mocks that return it.
	/// </summary>
	public MockClass GetOrAddDiscoveredMock(INamedTypeSymbol symbol, Func<INamedTypeSymbol, MockClass> factory)
		=> _discoveredMock.GetOrAdd(symbol, s => factory((INamedTypeSymbol)s));

	/// <summary>
	///     The mocks that a <c>CreateMock</c> call of the <paramref name="types" /> creates, shared by all calls of the same
	///     types, so that a type mocked in many places is modelled only once.
	/// </summary>
	public MockClass[] GetOrAddCreatedMocks(ITypeSymbol[] types, Func<ITypeSymbol[], MockClass[]> factory)
		=> _createdMocks.GetOrAdd(types, factory);

	public MethodParameter GetOrAddParameter(IParameterSymbol symbol, Func<IParameterSymbol, MethodParameter> factory)
		=> _parameters.GetOrAdd(symbol, factory);

	public bool HasExternAliases => _externAliases.Count > 0;

	/// <summary>
	///     Returns the extern alias through which types of <paramref name="assembly" /> must be qualified, or
	///     <see langword="null" /> when they are reachable through <c>global::</c>.
	/// </summary>
	public string? GetExternAlias(IAssemblySymbol assembly)
		=> _externAliases.TryGetValue(assembly, out string? alias) ? alias : null;

	private static Dictionary<IAssemblySymbol, string> GetExternAliases(Compilation compilation)
	{
		Dictionary<IAssemblySymbol, string> externAliases = new(SymbolEqualityComparer.Default);
		foreach (MetadataReference reference in compilation.References)
		{
			ImmutableArray<string> aliases = reference.Properties.Aliases;
			if (!aliases.IsEmpty && !aliases.Contains("global") &&
			    compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol assembly)
			{
				externAliases[assembly] = aliases[0];
			}
		}

		if (externAliases.Count > 0)
		{
			foreach (MetadataReference reference in compilation.References)
			{
				ImmutableArray<string> aliases = reference.Properties.Aliases;
				if ((aliases.IsEmpty || aliases.Contains("global")) &&
				    compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol assembly)
				{
					externAliases.Remove(assembly);
				}
			}
		}

		return externAliases;
	}

	private static bool CanNameCodeAnalysisAttribute(string name, Compilation compilation,
		Dictionary<IAssemblySymbol, string> externAliases)
	{
		ImmutableArray<INamedTypeSymbol> attributes =
			compilation.GetTypesByMetadataName("System.Diagnostics.CodeAnalysis." + name);
		return attributes.Any(attribute => SymbolEqualityComparer.Default.Equals(attribute.ContainingAssembly, compilation.Assembly)) ||
		       attributes.Where(attribute => !externAliases.ContainsKey(attribute.ContainingAssembly) &&
		                                     compilation.IsSymbolAccessibleWithin(attribute, compilation.Assembly))
			       .Take(2).Count() == 1;
	}

	private sealed class TypesComparer : IEqualityComparer<ITypeSymbol[]>
	{
		public static TypesComparer Instance { get; } = new();

		public bool Equals(ITypeSymbol[]? x, ITypeSymbol[]? y)
			=> x is not null && y is not null &&
			   x.SequenceEqual(y, SymbolEqualityComparer.IncludeNullability);

		public int GetHashCode(ITypeSymbol[] types)
		{
			int hashCode = types.Length;
			foreach (ITypeSymbol type in types)
			{
				hashCode = unchecked((hashCode * 17) + SymbolEqualityComparer.IncludeNullability.GetHashCode(type));
			}

			return hashCode;
		}
	}

	public readonly struct Scope : IDisposable
	{
		private static void ExitScope(EntityCache? previous) => Current = previous;

		private readonly EntityCache? _previous;

		internal Scope(EntityCache? previous)
		{
			_previous = previous;
		}

		public void Dispose() => ExitScope(_previous);
	}
}

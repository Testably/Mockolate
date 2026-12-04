using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     The explicit implementations of interface members that a mocked interface and the interfaces it inherits declare,
///     with or without a body, to decide which interface members the mock must implement.
/// </summary>
/// <remarks>
///     Linked into the analyzers, so that Mockolate0002 judges exactly the members the generator implements.
/// </remarks>
internal sealed class InterfaceImplementations
{
	private readonly ISymbol[] _implementations;

	public InterfaceImplementations(ITypeSymbol mockedInterface)
		: this(Enumerable.Repeat(mockedInterface, 1).Concat(mockedInterface.AllInterfaces))
	{
	}

	private InterfaceImplementations(IEnumerable<ITypeSymbol> interfaces)
	{
		_implementations = interfaces
			.SelectMany(@interface => @interface.GetMembers())
			.Where(IsExplicitImplementation)
			.ToArray();
	}

	/// <summary>
	///     The first interface member that a mock of all the <paramref name="types" /> together (<c>Implementing&lt;T&gt;()</c>)
	///     must implement, because a type re-abstracts it or adds a second default implementation, while each interface
	///     among the <paramref name="types" /> that inherits it would keep a default implementation on its own, and that
	///     <paramref name="cannotBeCombined" />. The mock of a combination only implements such a member when one of the
	///     interfaces requires it on its own.
	/// </summary>
	public static ISymbol? FindMemberRequiredByCombination(IReadOnlyList<ITypeSymbol> types,
		Func<ISymbol, bool> cannotBeCombined)
	{
		if (types.Count < 2)
		{
			return null;
		}

		ITypeSymbol[] interfaces = types
			.SelectMany(type => type.TypeKind == TypeKind.Interface
				? Enumerable.Repeat(type, 1).Concat(type.AllInterfaces)
				: type.AllInterfaces)
			.Distinct(SymbolEqualityComparer.Default)
			.Cast<ITypeSymbol>()
			.ToArray();
		InterfaceImplementations combined = new(interfaces);
		Dictionary<ITypeSymbol, InterfaceImplementations> single = new(SymbolEqualityComparer.Default);
		foreach ((ITypeSymbol @interface, ISymbol member) in interfaces.SelectMany(@interface =>
			         @interface.GetMembers().Select(member => (@interface, member))))
		{
			// The mock of an interface that keeps the default implementation of such a member leaves the member out.
			if (cannotBeCombined(member) && combined.IsRequired(member) && !IsImplementedByClass(types, member) &&
			    !IsRequiredByOneInterface(types, @interface, member, single))
			{
				return member;
			}
		}

		return null;
	}

	private static bool IsImplementedByClass(IReadOnlyList<ITypeSymbol> types, ISymbol member)
		=> types.Any(type => type.TypeKind != TypeKind.Interface &&
		                     type.FindImplementationForInterfaceMember(member)?.ContainingType.TypeKind ==
		                     TypeKind.Class);

	/// <summary>
	///     Whether one of the interfaces among the <paramref name="types" /> that inherits <paramref name="interface" />
	///     requires the <paramref name="member" /> on its own.
	/// </summary>
	private static bool IsRequiredByOneInterface(IReadOnlyList<ITypeSymbol> types, ITypeSymbol @interface,
		ISymbol member, Dictionary<ITypeSymbol, InterfaceImplementations> single)
	{
		foreach (ITypeSymbol type in types)
		{
			if (type.TypeKind != TypeKind.Interface || !Declares(type, @interface))
			{
				continue;
			}

			if (!single.TryGetValue(type, out InterfaceImplementations? implementations))
			{
				implementations = new InterfaceImplementations(type);
				single.Add(type, implementations);
			}

			if (implementations.IsRequired(member))
			{
				return true;
			}
		}

		return false;

		static bool Declares(ITypeSymbol type, ITypeSymbol @interface)
			=> SymbolEqualityComparer.Default.Equals(type, @interface) ||
			   type.AllInterfaces.Contains(@interface, SymbolEqualityComparer.Default);
	}

	/// <summary>
	///     Whether <paramref name="member" /> explicitly implements a member of another interface, with a body or
	///     abstract again (<c>abstract int IFoo.Get();</c>).
	/// </summary>
	public static bool IsExplicitImplementation(ISymbol member)
		=> GetImplementedMembers(member).Any();

	/// <summary>
	///     Whether the mock must implement the interface <paramref name="member" />, because its most specific
	///     implementation is abstract (CS0535) or not unique (CS8705). That is the case for an abstract member, for a
	///     member that a derived interface declares abstract again and for a member that two inherited interfaces
	///     implement independently of each other (a diamond).
	/// </summary>
	/// <remarks>
	///     The mock implements such a member without forwarding to a default implementation, as there is either none or
	///     more than one.
	/// </remarks>
	public bool IsRequired(ISymbol member)
	{
		if (member is not (IMethodSymbol { MethodKind: MethodKind.Ordinary, } or IPropertySymbol or IEventSymbol) ||
		    IsExplicitImplementation(member))
		{
			return false;
		}

		List<ISymbol> implementations = FindImplementations(member);
		ISymbol[] mostSpecific = implementations
			.Where(implementation => !implementations.Exists(other => other.ContainingType.AllInterfaces
				.Contains(implementation.ContainingType, SymbolEqualityComparer.Default)))
			.ToArray();
		return mostSpecific.Length != 1 || mostSpecific[0].IsAbstract;
	}

	private List<ISymbol> FindImplementations(ISymbol member)
	{
		List<ISymbol> implementations = new();
		if (!member.IsAbstract)
		{
			implementations.Add(member);
		}

		foreach (ISymbol implementation in _implementations)
		{
			if (GetImplementedMembers(implementation).Any(slot => SymbolEqualityComparer.Default.Equals(slot, member)))
			{
				implementations.Add(implementation);
			}
		}

		return implementations;
	}

	private static IEnumerable<ISymbol> GetImplementedMembers(ISymbol member)
		=> member switch
		{
			IMethodSymbol method => method.ExplicitInterfaceImplementations,
			IPropertySymbol property => property.ExplicitInterfaceImplementations,
			IEventSymbol @event => @event.ExplicitInterfaceImplementations,
			_ => [],
		};
}

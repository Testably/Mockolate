using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mockolate.SourceGenerators;

internal static partial class MockGeneratorHelpers
{
	private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<(SyntaxTree Tree, int TypeDeclaration, string Type), bool>>
		CreateMockProbes = new();

	/// <summary>
	///     Finds the types that the <c>T.CreateMock(...)</c> call or the <c>T.CreateMock(...).Implementing&lt;TInterface&gt;()</c>
	///     chain <paramref name="invocation" /> mocks without binding it: binding any expression in a member body binds and
	///     nullable-analyzes the whole member, so the cost would grow with every method that creates a mock instead of
	///     with the mocked types.
	/// </summary>
	/// <returns>
	///     <see langword="false" /> when the call has to be bound to decide, e.g. when its receiver is no plain type name
	///     or the call may not bind to the <c>CreateMock</c> of Mockolate.
	/// </returns>
	private static bool TryGetMockedTypesWithoutBinding(InvocationExpressionSyntax invocation,
		SemanticModel semanticModel, CancellationToken cancellationToken, out ITypeSymbol[] types)
	{
		types = [];
		List<TypeSyntax> interfaces = [];
		InvocationExpressionSyntax current = invocation;
		while (current is
		       {
			       ArgumentList.Arguments.Count: 0,
			       Expression: MemberAccessExpressionSyntax
			       {
				       Name: GenericNameSyntax { Identifier.ValueText: "Implementing", TypeArgumentList.Arguments.Count: 1, } implementing,
				       Expression: InvocationExpressionSyntax inner,
			       },
		       })
		{
			interfaces.Add(implementing.TypeArgumentList.Arguments[0]);
			current = inner;
		}

		if (current.Expression is not MemberAccessExpressionSyntax
		    {
			    RawKind: (int)SyntaxKind.SimpleMemberAccessExpression,
			    Name: IdentifierNameSyntax { Identifier.ValueText: "CreateMock", },
		    } createMock ||
		    ResolveReceiverAsType(semanticModel, createMock.Expression) is not { } receiver ||
		    !IsMockable(receiver) ||
		    HasAnyMemberNamedCreateMock(receiver) ||
		    !ProbeBindsToMockolateCreateMock(semanticModel, current, receiver, cancellationToken))
		{
			return false;
		}

		List<ITypeSymbol> mockedTypes = [receiver,];
		for (int i = interfaces.Count - 1; i >= 0; i--)
		{
			if (GetLookupPosition(interfaces[i], interfaces[i].DescendantNodesAndSelf().OfType<SimpleNameSyntax>())
				    is not { } position ||
			    semanticModel.GetSpeculativeTypeInfo(position, interfaces[i],
				    SpeculativeBindingOption.BindAsTypeOrNamespace).Type is not { TypeKind: not TypeKind.Error, } type)
			{
				return false;
			}

			mockedTypes.Add(type);
		}

		types = mockedTypes.ToArray();
		return true;
	}

	/// <summary>
	///     Looks the receiver of <c>T.CreateMock(...)</c> up as a type at its position, which does not bind the enclosing
	///     member. Returns <see langword="null" /> when it is no named type, or when a variable, parameter or member of
	///     the same name shadows the type, unless its type is that same type (the "Color Color" case).
	/// </summary>
	private static INamedTypeSymbol? ResolveReceiverAsType(SemanticModel semanticModel, ExpressionSyntax expression)
	{
		// In expression position Namespace.IFoo parses as a member access, which type-only binding rejects.
		if (AsTypeSyntax(expression) is not { } typeSyntax)
		{
			return null;
		}

		SimpleNameSyntax? leftmost = GetLeftmostName(typeSyntax);
		if (GetLookupPosition(expression, leftmost is null ? [] : [leftmost,]) is not { } position ||
		    semanticModel.GetSpeculativeSymbolInfo(position, typeSyntax, SpeculativeBindingOption.BindAsTypeOrNamespace)
			    .Symbol is not INamedTypeSymbol namedType)
		{
			return null;
		}

		if (leftmost is null)
		{
			return namedType;
		}

		ITypeSymbol? leftmostType = ReferenceEquals(leftmost, typeSyntax)
			? namedType
			: semanticModel.GetSpeculativeSymbolInfo(position, leftmost, SpeculativeBindingOption.BindAsTypeOrNamespace)
				.Symbol as ITypeSymbol;
		foreach (ISymbol symbol in semanticModel.LookupSymbols(position, name: leftmost.Identifier.ValueText))
		{
			if (symbol is ITypeSymbol or INamespaceSymbol or IAliasSymbol)
			{
				continue;
			}

			ITypeSymbol? valueType = symbol switch
			{
				ILocalSymbol local => local.Type,
				IParameterSymbol parameter => parameter.Type,
				IFieldSymbol field => field.Type,
				IPropertySymbol property => property.Type,
				IEventSymbol @event => @event.Type,
				_ => null,
			};
			if (valueType is null || leftmostType is null ||
			    !SymbolEqualityComparer.Default.Equals(valueType, leftmostType))
			{
				return null;
			}
		}

		return namedType;
	}

	/// <summary>
	///     Whether <c>CreateMock</c> on <paramref name="type" /> binds to the <c>CreateMock</c> of Mockolate in the scope of
	///     <paramref name="invocation" />. The probe <c>global::T.CreateMock()</c> is bound at the name of the enclosing type
	///     declaration, outside of any member body: extension members resolve through the usings, extern aliases and
	///     namespaces of the file, which are the same there, and a member body cannot declare any. Accessibility can
	///     depend on the type declaration, so the answer is memoized per compilation, file, type declaration and type.
	/// </summary>
	private static bool ProbeBindsToMockolateCreateMock(SemanticModel semanticModel,
		InvocationExpressionSyntax invocation, INamedTypeSymbol type, CancellationToken cancellationToken)
	{
		if (invocation.FirstAncestorOrSelf<BaseTypeDeclarationSyntax>() is not { } typeDeclaration)
		{
			return false;
		}

		string typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
		ConcurrentDictionary<(SyntaxTree, int, string), bool> probes =
			CreateMockProbes.GetValue(semanticModel.Compilation, static _ => new());
		(SyntaxTree, int, string) key = (invocation.SyntaxTree, typeDeclaration.SpanStart, typeName);
		if (probes.TryGetValue(key, out bool bindsToMockolate))
		{
			return bindsToMockolate;
		}

		cancellationToken.ThrowIfCancellationRequested();
		SymbolInfo probe = semanticModel.GetSpeculativeSymbolInfo(typeDeclaration.Identifier.SpanStart,
			SyntaxFactory.ParseExpression(typeName + ".CreateMock()"), SpeculativeBindingOption.BindAsExpression);
		bindsToMockolate = probe.Symbol is IMethodSymbol method && IsCreateMockMethod(method) &&
		                   SymbolEqualityComparer.Default.Equals(method.ContainingType.ExtensionParameter?.Type, type);
		return probes.GetOrAdd(key, bindsToMockolate);
	}

	/// <summary>
	///     Whether <paramref name="type" />, a base type or an interface declares a member named <c>CreateMock</c>, which
	///     could take the call instead of the extension.
	/// </summary>
	private static bool HasAnyMemberNamedCreateMock(INamedTypeSymbol type)
	{
		for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
		{
			if (!current.GetMembers("CreateMock").IsEmpty)
			{
				return true;
			}
		}

		return type.AllInterfaces.Any(@interface => !@interface.GetMembers("CreateMock").IsEmpty);
	}

	/// <summary>
	///     The position at which to look up the <paramref name="names" /> of <paramref name="node" /> without binding the
	///     enclosing member, or <see langword="null" /> when that position could see another declaration of them.
	/// </summary>
	/// <remarks>
	///     A position inside a lambda or query binds the enclosing member to find its scope, so the lookup happens just
	///     before the outermost one, where only the names it declares itself are missing.
	/// </remarks>
	private static int? GetLookupPosition(SyntaxNode node, IEnumerable<SimpleNameSyntax> names)
	{
		if (node.Ancestors().LastOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or QueryExpressionSyntax)
		    is not { } outermost)
		{
			return node.SpanStart;
		}

		if (names.Any(name => DeclaresName(outermost, name.Identifier.ValueText)))
		{
			return null;
		}

		return outermost.GetFirstToken().GetPreviousToken().SpanStart;
	}

	/// <summary>
	///     Whether <paramref name="scope" /> may declare <paramref name="name" />: an identifier that is not a reference to
	///     a name counts, e.g. a parameter, a local, a pattern or range variable or a type parameter.
	/// </summary>
	private static bool DeclaresName(SyntaxNode scope, string name)
		=> scope.DescendantTokens().Any(token => token.IsKind(SyntaxKind.IdentifierToken) &&
		                                         string.Equals(token.ValueText, name, StringComparison.Ordinal) &&
		                                         token.Parent is not SimpleNameSyntax);

	private static TypeSyntax? AsTypeSyntax(ExpressionSyntax expression)
		=> expression switch
		{
			TypeSyntax type => type,
			MemberAccessExpressionSyntax
			{
				RawKind: (int)SyntaxKind.SimpleMemberAccessExpression,
				Name: SimpleNameSyntax right,
			} memberAccess when AsTypeSyntax(memberAccess.Expression) is NameSyntax left
				=> SyntaxFactory.QualifiedName(left, right),
			_ => null,
		};

	private static SimpleNameSyntax? GetLeftmostName(TypeSyntax type)
	{
		while (true)
		{
			switch (type)
			{
				case QualifiedNameSyntax qualified:
					type = qualified.Left;
					break;
				case SimpleNameSyntax simple:
					return simple;
				default:
					// Alias-qualified (global::X), predefined and other forms cannot name a value.
					return null;
			}
		}
	}
}

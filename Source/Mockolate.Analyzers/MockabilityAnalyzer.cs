using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.Analyzers;

/// <summary>
///     Analyzer that ensures all types used with <c>CreateMock()</c> and <c>Implementing&lt;T&gt;()</c> are mockable.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MockabilityAnalyzer : DiagnosticAnalyzer
{
	private static readonly DiagnosticDescriptor s_refStructRule = new(
		"Mockolate0003",
		new LocalizableResourceString(nameof(Resources.Mockolate0003Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0003MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0003Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <inheritdoc cref="DiagnosticAnalyzer.SupportedDiagnostics" />
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
		=> ImmutableArray.Create(Rules.MockabilityRule, s_refStructRule, Rules.SingleSpellingRule);

	/// <inheritdoc cref="DiagnosticAnalyzer.Initialize(AnalysisContext)" />
	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
		context.EnableConcurrentExecution();

		context.RegisterCompilationStartAction(static startContext =>
		{
			ConcurrentBag<MockedSpelling> spellings = new();
			startContext.RegisterSyntaxNodeAction(
				nodeContext => AnalyzeInvocation(nodeContext, spellings), SyntaxKind.InvocationExpression);
			startContext.RegisterCompilationEndAction(
				endContext => ReportMultipleSpellings(endContext, spellings));
		});
	}

	private static void AnalyzeInvocation(SyntaxNodeAnalysisContext context, ConcurrentBag<MockedSpelling> spellings)
	{
		if (context.Node is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax memberAccess, } invocation)
		{
			return;
		}

		string methodName = memberAccess.Name.Identifier.ValueText;
		if (!string.Equals(methodName, "CreateMock", StringComparison.Ordinal) && !string.Equals(methodName, "Implementing", StringComparison.Ordinal))
		{
			return;
		}

		// Resolve the method if possible. When C# 14 extension member syntax is not fully
		// supported by the host Roslyn version, the call may be unresolved (null symbol).
		SymbolInfo invocationInfo = context.SemanticModel.GetSymbolInfo(invocation, cancellationToken: context.CancellationToken);
		IMethodSymbol? method = invocationInfo.Symbol as IMethodSymbol
		                        ?? invocationInfo.CandidateSymbols.OfType<IMethodSymbol>().FirstOrDefault();

		// Only the overload for sealed classes has an out parameter, which a named argument can pass at any position.
		ArgumentSyntax? outArgument = string.Equals(methodName, "CreateMock", StringComparison.Ordinal)
			? invocation.ArgumentList.Arguments.FirstOrDefault(argument =>
				argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword))
			: null;

		// A call that binds at run time compiles, and nothing tells whether it targets a dynamic member of the user.
		if (invocationInfo.CandidateReason == CandidateReason.LateBound)
		{
			return;
		}

		// Skip a call that resolves to something outside the Mockolate namespace, unless a member hides the overload for
		// sealed classes, which the generator then does not emit.
		if (method is not null && !AnalyzerHelpers.IsMockolateNamespace(method.ContainingNamespace))
		{
			if (outArgument is null ||
			    !IsHiddenSealedCreateMock(context, invocation, memberAccess, invocationInfo, outArgument))
			{
				return;
			}

			method = null;
		}

		if (outArgument is not null)
		{
			AnalyzeSealedCreateMock(context, memberAccess, method);
		}
		else if (string.Equals(methodName, "CreateMock", StringComparison.Ordinal))
		{
			AnalyzeCreateMock(context, memberAccess, method, spellings);
		}
		else
		{
			AnalyzeImplementing(context, invocation, memberAccess, method, spellings);
		}
	}

	/// <summary>
	///     A hiding member leaves the call unbound with that member as candidate. Such a call
	///     targets the overload of Mockolate only on a sealed class or a record, which would have it, and only with an
	///     out argument that is <c>ConstructorArguments</c> or whose type the call infers.
	/// </summary>
	private static bool IsHiddenSealedCreateMock(SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation,
		MemberAccessExpressionSyntax memberAccess, SymbolInfo invocationInfo, ArgumentSyntax outArgument)
		=> invocationInfo.Symbol is null &&
		   invocation.ArgumentList.Arguments.Where(argument => argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword)).Take(2).Count() == 1 &&
		   context.SemanticModel.GetSymbolInfo(memberAccess.Expression, cancellationToken: context.CancellationToken).Symbol is INamedTypeSymbol receiver &&
		   receiver is { TypeKind: TypeKind.Class, IsStatic: false, IsAbstract: false, } and
			   ({ IsSealed: true, } or { IsRecord: true, }) &&
		   ConstructorRules.HasMemberNamedCreateMock(receiver, context.Compilation.Assembly) &&
		   TargetsConstructorArguments(context.SemanticModel, outArgument.Expression);

	// The type that the call infers for 'out var' or 'out _' comes from the hiding member, so only the syntax tells.
	private static bool TargetsConstructorArguments(SemanticModel semanticModel, ExpressionSyntax expression)
	{
		if (expression is DeclarationExpressionSyntax declaration)
		{
			return declaration.Type.IsVar ||
			       IsConstructorArguments(semanticModel.GetTypeInfo(declaration.Type).Type);
		}

		if (expression is IdentifierNameSyntax { Identifier.ValueText: "_", } &&
		    semanticModel.GetSymbolInfo(expression).Symbol is IDiscardSymbol)
		{
			return true;
		}

		return IsConstructorArguments(semanticModel.GetTypeInfo(expression).Type);

		static bool IsConstructorArguments(ITypeSymbol? type)
			=> type is { Name: "ConstructorArguments", } &&
			   AnalyzerHelpers.IsMockolateNamespace(type.ContainingNamespace);
	}

	private static void AnalyzeCreateMock(SyntaxNodeAnalysisContext context,
		MemberAccessExpressionSyntax memberAccess,
		IMethodSymbol? method,
		ConcurrentBag<MockedSpelling> spellings)
	{
		// The receiver of CreateMock() is always a type name, not a value.
		// GetSymbolInfo on the receiver returns the type symbol directly.
		ITypeSymbol? receiverType = GetReceiverType(context, memberAccess, method);
		if (receiverType is null || receiverType is ITypeParameterSymbol || AnalyzerHelpers.IsOpenGeneric(receiverType))
		{
			return;
		}

		if (!IsMockable(receiverType, context.Compilation.Assembly, out string? reason))
		{
			if (receiverType is INamedTypeSymbol namedType &&
			    ConstructorRules.GetSealedClassReason(namedType, context.Compilation) is null)
			{
				reason += "; use CreateMock(out ConstructorArguments arguments) to create a real instance with mocked dependencies";
			}

			context.ReportDiagnostic(Diagnostic.Create(
				Rules.MockabilityRule,
				memberAccess.Expression.GetLocation(),
				receiverType.ToDisplayString(),
				reason));
			return;
		}

		spellings.Add(new MockedSpelling(receiverType, memberAccess.Expression.GetLocation()));
		ReportRefStructIssuesForType(context, receiverType, memberAccess.Expression.GetLocation());
	}

	private static void AnalyzeSealedCreateMock(SyntaxNodeAnalysisContext context,
		MemberAccessExpressionSyntax memberAccess, IMethodSymbol? method)
	{
		if (GetReceiverType(context, memberAccess, method) is INamedTypeSymbol receiverType &&
		    !AnalyzerHelpers.IsOpenGeneric(receiverType) &&
		    ConstructorRules.GetSealedClassReason(receiverType, context.Compilation) is { } reason)
		{
			context.ReportDiagnostic(Diagnostic.Create(
				Rules.MockabilityRule,
				memberAccess.Expression.GetLocation(),
				receiverType.ToDisplayString(),
				reason));
		}
	}

	/// <summary>
	///     Emits <see cref="s_refStructRule" /> for each method/indexer on
	///     <paramref name="type" /> (and its base interfaces or base classes) that the ref-struct generator
	///     pipeline cannot safely emit on the current compilation. Multiple issues are reported per
	///     <c>CreateMock</c> or <c>Implementing&lt;T&gt;()</c> site; users get a complete picture of what to fix.
	/// </summary>
	private static void ReportRefStructIssuesForType(SyntaxNodeAnalysisContext context, ITypeSymbol type,
		Location location, Func<ISymbol, bool>? isEmittedElsewhere = null)
	{
		string? pipelineUnsupportedReason = GetRefStructPipelineUnsupportedReason(context.Compilation);

		// For delegates only the synthesized Invoke matters — BeginInvoke/EndInvoke are legacy
		// helpers the generator does not emit overrides for, so we must not flag them.
		if (type.TypeKind == TypeKind.Delegate)
		{
			if (type is INamedTypeSymbol { DelegateInvokeMethod: { } invoke, } &&
			    TryGetRefStructIssue(invoke, pipelineUnsupportedReason, out string? delegateIssue, isDelegate: true))
			{
				context.ReportDiagnostic(Diagnostic.Create(
					s_refStructRule,
					location,
					type.ToDisplayString(),
					"Invoke",
					delegateIssue));
			}

			return;
		}

		foreach (ISymbol member in EnumerateAllMembers(type, isEmittedElsewhere))
		{
			switch (member)
			{
				case IMethodSymbol { MethodKind: MethodKind.Ordinary, } m
					when TryGetRefStructIssue(m, pipelineUnsupportedReason, out string? issue):
					context.ReportDiagnostic(Diagnostic.Create(
						s_refStructRule,
						location,
						type.ToDisplayString(),
						m.Name,
						issue));
					break;
				case IPropertySymbol { IsIndexer: true, } p
					when TryGetRefStructIssueForIndexer(p, pipelineUnsupportedReason, out string? issue):
					context.ReportDiagnostic(Diagnostic.Create(
						s_refStructRule,
						location,
						type.ToDisplayString(),
						"this[]",
						issue));
					break;
				case IPropertySymbol { IsIndexer: false, } p
					when NeedsRefStructPipeline(p.Type) && !ForwardsToBaseImplementation(p):
					context.ReportDiagnostic(Diagnostic.Create(
						s_refStructRule,
						location,
						type.ToDisplayString(),
						p.Name,
						"properties of a non-span ref struct type are not supported"));
					break;
				case IPropertySymbol { IsIndexer: false, RefKind: not RefKind.None, Type.IsRefLikeType: true, } p:
					context.ReportDiagnostic(Diagnostic.Create(
						s_refStructRule,
						location,
						type.ToDisplayString(),
						p.Name,
						"properties returning a ref struct by reference are not supported"));
					break;
			}
		}
	}

	/// <summary>
	///     Yields the members of <paramref name="type" /> that the generator will actually emit a mock
	///     override for. Mirrors <c>Source/Mockolate.SourceGenerators/Entities/Class.cs</c>: every
	///     abstract member and every public virtual member on an interface; every non-sealed
	///     <see langword="virtual" />/<see langword="abstract" /> member on a class (including its base hierarchy).
	///     Members are de-duplicated by signature so an
	///     override and its virtual base don't produce two diagnostics for the same logical method.
	///     Members for which <paramref name="isEmittedElsewhere" /> returns <see langword="true" /> are dropped
	///     before that, so they do not hide another member with the same signature.
	/// </summary>
	private static IEnumerable<ISymbol> EnumerateAllMembers(ITypeSymbol type, Func<ISymbol, bool>? isEmittedElsewhere)
	{
		bool isInterface = type.TypeKind == TypeKind.Interface;
		HashSet<string> seen = new(StringComparer.Ordinal);

		foreach ((ISymbol member, _) in GetCandidateMembers(type, isInterface)
			         .Where(c => IsOverriddenByGenerator(c.member, c.isInterface) &&
			                     isEmittedElsewhere?.Invoke(c.member) != true &&
			                     seen.Add(GetSignatureKey(c.member))))
		{
			yield return member;
		}
	}

	private static IEnumerable<(ISymbol member, bool isInterface)> GetCandidateMembers(ITypeSymbol type,
		bool isInterface)
	{
		foreach (ISymbol m in type.GetMembers())
		{
			yield return (m, isInterface);
		}

		// A class mock only overrides class members: the class itself implements its interfaces.
		if (isInterface)
		{
			foreach (INamedTypeSymbol iface in type.AllInterfaces)
			{
				foreach (ISymbol m in iface.GetMembers())
				{
					yield return (m, true);
				}
			}

			yield break;
		}

		for (ITypeSymbol? t = type.BaseType;
		     t is not null && t.SpecialType != SpecialType.System_Object;
		     t = t.BaseType)
		{
			foreach (ISymbol m in t.GetMembers())
			{
				yield return (m, false);
			}
		}
	}

	/// <summary>
	///     Matches the member filter in <c>Class.cs</c>: <c>!IsSealed</c> for all kinds, and the member must
	///     be abstract or virtual (since the generator can only override abstract/virtual members). An
	///     interface member with a default implementation must also be public in all its parts
	///     (<c>Helpers.HasNonPublicPart</c>), because the generator leaves a non-public one in place.
	/// </summary>
	private static bool IsOverriddenByGenerator(ISymbol member, bool isInterface)
	{
		if (member.IsSealed)
		{
			return false;
		}

		return member.IsAbstract ||
		       (member.IsVirtual && !(isInterface && HasNonPublicPart(member)));
	}

	private static bool HasNonPublicPart(ISymbol member)
		=> member.DeclaredAccessibility != Accessibility.Public ||
		   (member is IPropertySymbol property &&
		    (property.GetMethod is { DeclaredAccessibility: not Accessibility.Public, } ||
		     property.SetMethod is { DeclaredAccessibility: not Accessibility.Public, }));

	/// <summary>
	///     Produces a containing-type-independent signature key so members are de-duplicated across
	///     the type hierarchy. Covers methods (name + generic arity + parameter RefKind/type) and
	///     indexers (parameter RefKind/type). RefKind is part of C#'s overload signature
	///     (<c>M(int)</c> vs <c>M(ref int)</c> vs <c>M(in int)</c> vs <c>M(out int)</c> are
	///     distinct), so collapsing on type alone would hide ref-struct diagnostics on one of the
	///     overloads.
	/// </summary>
	private static string GetSignatureKey(ISymbol member)
	{
		switch (member)
		{
			case IMethodSymbol method:
				return "M:" + method.Name + "`" + method.Arity.ToString(CultureInfo.InvariantCulture) + "(" +
				       string.Join(",", method.Parameters.Select(FormatParameter)) + ")";
			case IPropertySymbol { IsIndexer: true, } indexer:
				return "I:(" +
				       string.Join(",", indexer.Parameters.Select(FormatParameter)) + ")";
			default:
				return member.Kind + ":" + member.Name;
		}
	}

	private static string FormatParameter(IParameterSymbol parameter)
		=> parameter.RefKind == RefKind.None
			? parameter.Type.ToDisplayString()
			: parameter.RefKind.ToString().ToLowerInvariant() + " " + parameter.Type.ToDisplayString();

	/// <summary>
	///     Mirrors <c>Helpers.NeedsRefStructPipeline</c> from the source generator: a type is
	///     ref-like AND it's not <c>Span&lt;T&gt;</c>/<c>ReadOnlySpan&lt;T&gt;</c> (which the
	///     generator handles via wrapper boxing). A type parameter that allows ref structs counts as
	///     ref-like, because it is as restricted as a ref struct is.
	/// </summary>
	private static bool NeedsRefStructPipeline(ITypeSymbol type)
	{
		if (type is ITypeParameterSymbol { AllowsRefLikeType: true, })
		{
			return true;
		}

		if (!type.IsRefLikeType)
		{
			return false;
		}

		return !(type.ContainingNamespace is { Name: "System", ContainingNamespace.IsGlobalNamespace: true, } &&
		         type.Name is "Span" or "ReadOnlySpan");
	}

	/// <summary>
	///     Mirrors the <c>MethodParameter</c> overload of <c>Helpers.NeedsRefStructPipeline</c>: on top of
	///     the type-level rule, a <c>ref readonly</c> <c>Span&lt;T&gt;</c>/<c>ReadOnlySpan&lt;T&gt;</c> has
	///     no wrapper-based emit branch on the interface and class pipelines and falls back to the generic
	///     ref-struct path, so it is as unsupported as a custom ref struct is. Deliberately a separate name
	///     rather than an overload of <see cref="NeedsRefStructPipeline(ITypeSymbol)" />: the two rules do
	///     not agree, and picking the wrong one silently is exactly the drift this guards against - every
	///     parameter position mirrors this one, the type-level rule covers returns and property values.
	/// </summary>
	private static bool ParameterNeedsRefStructPipeline(IParameterSymbol parameter)
		=> NeedsRefStructPipeline(parameter.Type) ||
		   (parameter.RefKind == RefKind.RefReadOnlyParameter && parameter.Type.IsRefLikeType);

	/// <summary>
	///     Whether the generator degrades <paramref name="member" /> to a passthrough rather than a
	///     <c>NotSupportedException</c> stub, in which case the mock keeps behaving like the real member
	///     and there is nothing for the user to act on. Mirrors <c>forwardsUnsupportedRefStructValue</c>
	///     and <c>AppendUnsupportedRefStructReturnBody</c> in <c>SourceTemplates.MockClass</c>: only a member
	///     with a real implementation behind it - a non-abstract member declared on a class - can
	///     forward to the wrapped instance or to <see langword="base" />. Static members need no handling here:
	///     <see cref="IsOverriddenByGenerator" /> already drops them, since a class member the
	///     generator overrides is necessarily <see langword="abstract" /> or <see langword="virtual" />.
	/// </summary>
	private static bool ForwardsToBaseImplementation(ISymbol member)
	{
		if (member.ContainingType.TypeKind is TypeKind.Interface or TypeKind.Delegate || member.IsAbstract)
		{
			return false;
		}

		return member switch
		{
			// `return base.M(...)` is not valid for a by-ref return, so those keep the stub.
			IMethodSymbol method => method.RefKind == RefKind.None,
			// An init-only accessor cannot assign through `wraps`, so it keeps the stub even though
			// the getter would forward. A by-ref return keeps the stub as for methods.
			IPropertySymbol property => property.RefKind == RefKind.None && property.SetMethod?.IsInitOnly != true,
			_ => false,
		};
	}

	/// <summary>
	///     Returns a human-readable reason when the current compilation cannot host the
	///     ref-struct pipeline, or <see langword="null" /> when it is supported. Both the target
	///     framework (Mockolate's ref-struct types are <c>#if NET9_0_OR_GREATER</c>-gated) and the
	///     effective C# language version (<c>allows ref struct</c> is a C# 13 feature) must admit
	///     the pipeline — a net9.0+ project with <c>&lt;LangVersion&gt;</c> pinned below 13 would
	///     otherwise silently slip past the type-presence check and then fail to compile generated
	///     output.
	/// </summary>
	private static string? GetRefStructPipelineUnsupportedReason(Compilation compilation)
	{
		if (compilation.GetTypeByMetadataName("Mockolate.Setup.IRefStructVoidMethodSetup`1") is null)
		{
			return ".NET 9 or later (the referenced Mockolate assembly does not ship the ref-struct pipeline)";
		}

		if (compilation is CSharpCompilation { LanguageVersion: < LanguageVersion.CSharp13, } cs)
		{
			return
				$"C# 13 or later (uses the 'allows ref struct' anti-constraint; current LangVersion is {cs.LanguageVersion.ToDisplayString()})";
		}

		return null;
	}

	private static bool TryGetRefStructIssue(IMethodSymbol method, string? pipelineUnsupportedReason,
		out string? issue, bool isDelegate = false)
	{
		// Reported ahead of the parameter checks below, mirroring the generator's branch order: a
		// ref-struct return is out of scope on every target, so naming it is more actionable than
		// telling the user to upgrade to .NET 9 for a parameter that would still not be enough.
		// Span/ReadOnlySpan returns go through the wrapper and are fine.
		if (NeedsRefStructPipeline(method.ReturnType))
		{
			// The generator takes the same branch first, so a forwarding method's ref-struct
			// parameters never reach the pipeline either and must not be reported below.
			if (ForwardsToBaseImplementation(method))
			{
				issue = null;
				return false;
			}

			issue = method.ReturnType is ITypeParameterSymbol
				? "methods returning a type parameter that allows ref structs are not supported"
				: "methods returning a non-span ref struct are not supported";
			return true;
		}

		// A ref struct returned by reference has no location that the reference could point to, also for a
		// span. The generator emits a stub that throws and never forwards a by-ref return to the base class.
		if (method.RefKind != RefKind.None && method.ReturnType.IsRefLikeType)
		{
			issue = "methods returning a ref struct by reference are not supported";
			return true;
		}

		bool hasRefStructParam = false;
		foreach (IParameterSymbol p in method.Parameters)
		{
			if (!ParameterNeedsRefStructPipeline(p))
			{
				continue;
			}

			hasRefStructParam = true;

			// Delegates don't go through the ref-struct setup pipeline at all, so any ref-struct
			// parameter (by-value or by-ref) is unsupported on delegate Invoke methods — the
			// emitted VoidMethodSetup<T> / ReturnMethodSetup<T> lacks an 'allows ref struct'
			// constraint. Interface/class methods route through the IOutRefStructParameter /
			// IRefRefStructParameter pipeline.
			if (isDelegate)
			{
				issue = "ref-struct parameters are not supported on delegate types";
				return true;
			}
		}

		if (hasRefStructParam && pipelineUnsupportedReason is not null)
		{
			issue = $"ref-struct parameter mocking requires {pipelineUnsupportedReason}";
			return true;
		}

		// Note: no arity ceiling for ref-struct methods. Arities 1-4 are hand-written types in
		// Source/Mockolate/Setup/; arity 5+ are emitted by the generator into
		// RefStructMethodSetups.g.cs.

		issue = null;
		return false;
	}

	private static bool TryGetRefStructIssueForIndexer(IPropertySymbol indexer, string? pipelineUnsupportedReason,
		out string? issue)
	{
		// The value type is out of scope regardless of the keys: IIndexerGetterOnlySetup<TValue, ...>
		// stores a Func<TValue>, so TValue carries no 'allows ref struct' anti-constraint.
		if (NeedsRefStructPipeline(indexer.Type))
		{
			// As for methods, a forwarding indexer never routes its keys through the pipeline.
			if (ForwardsToBaseImplementation(indexer))
			{
				issue = null;
				return false;
			}

			issue = "indexers returning a non-span ref struct are not supported";
			return true;
		}

		if (indexer.RefKind != RefKind.None && indexer.Type.IsRefLikeType)
		{
			issue = "indexers returning a ref struct by reference are not supported";
			return true;
		}

		if (!indexer.Parameters.Any(ParameterNeedsRefStructPipeline))
		{
			issue = null;
			return false;
		}

		if (pipelineUnsupportedReason is not null)
		{
			issue = $"ref-struct-keyed indexers require {pipelineUnsupportedReason}";
			return true;
		}

		// Ref-struct-keyed indexers (getter-only, setter-only, and get+set) are fully supported
		// via the ref-struct pipeline.
		issue = null;
		return false;
	}

	private static void AnalyzeImplementing(SyntaxNodeAnalysisContext context,
		InvocationExpressionSyntax invocation,
		MemberAccessExpressionSyntax memberAccess,
		IMethodSymbol? method,
		ConcurrentBag<MockedSpelling> spellings)
	{
		// Get the type argument — from the resolved method if available, otherwise from syntax.
		ITypeSymbol? typeArgument = method is not null
			? AnalyzerHelpers.GetSingleInvocationTypeArgumentOrNull(method)
			: GetTypeArgumentFromSyntax(context, memberAccess);

		if (typeArgument is null || typeArgument is ITypeParameterSymbol || AnalyzerHelpers.IsOpenGeneric(typeArgument))
		{
			return;
		}

		Location typeArgumentLocation = AnalyzerHelpers.GetTypeArgumentLocation(invocation, typeArgument) ??
		                                invocation.GetLocation();

		if (!IsMockable(typeArgument, context.Compilation.Assembly, out string? reason))
		{
			context.ReportDiagnostic(Diagnostic.Create(
				Rules.MockabilityRule,
				typeArgumentLocation,
				typeArgument.ToDisplayString(),
				reason));
			return;
		}

		if (typeArgument.TypeKind != TypeKind.Interface)
		{
			context.ReportDiagnostic(Diagnostic.Create(
				Rules.MockabilityRule,
				typeArgumentLocation,
				typeArgument.ToDisplayString(),
				"You can only implement additional interfaces"));
			return;
		}

		if (FindMemberRequiredByCombination(context.SemanticModel, memberAccess, typeArgument) is { } member)
		{
			context.ReportDiagnostic(Diagnostic.Create(
				Rules.MockabilityRule,
				typeArgumentLocation,
				typeArgument.ToDisplayString(),
				FindPointerType(member) is { } pointerType
					? $"together with the other mocked types, the member '{member.ToDisplayString()}' must be implemented, but its signature uses the type '{pointerType.ToDisplayString()}', and pointer types are not supported"
					: $"together with the other mocked types, the member '{member.ToDisplayString()}' must be implemented, but it is not public, and a mock of several types cannot implement it"));
			return;
		}

		spellings.Add(new MockedSpelling(typeArgument, typeArgumentLocation));

		if (GetImplementingChain(context, memberAccess) is { } chain)
		{
			HashSet<string> servedMembers = new(chain.EarlierInterfaces.Prepend(chain.MockedType)
				.SelectMany(type => GetCandidateMembers(type, type.TypeKind == TypeKind.Interface))
				.Where(candidate => IsOverriddenByGenerator(candidate.member, candidate.isInterface))
				.Select(candidate => GetMemberKey(candidate.member)), StringComparer.Ordinal);
			ReportRefStructIssuesForType(context, typeArgument, typeArgumentLocation,
				member => servedMembers.Contains(GetMemberKey(member)) ||
				          IsImplementedByClassOverride(chain.MockedType, member));
		}
	}

	/// <summary>
	///     The mocked type at the root of the <c>Implementing&lt;T&gt;()</c> chain and the interfaces that the
	///     calls before this one add. Mirrors <c>MockGeneratorHelpers.ExtractMockedTypes</c>.
	/// </summary>
	private static (ITypeSymbol MockedType, List<ITypeSymbol> EarlierInterfaces)? GetImplementingChain(
		SyntaxNodeAnalysisContext context, MemberAccessExpressionSyntax memberAccess)
	{
		List<ITypeSymbol> earlierInterfaces = [];
		ExpressionSyntax expression = memberAccess.Expression;
		while (expression is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax innerAccess, } inner)
		{
			if (innerAccess.Name is GenericNameSyntax { Identifier.ValueText: "Implementing", })
			{
				// As for the analyzed call, the host Roslyn version may leave the extension member unresolved.
				SymbolInfo innerInfo = context.SemanticModel.GetSymbolInfo(inner, context.CancellationToken);
				ITypeSymbol? earlierInterface = null;
				if ((innerInfo.Symbol ?? innerInfo.CandidateSymbols.FirstOrDefault()) is not IMethodSymbol innerMethod)
				{
					earlierInterface = GetTypeArgumentFromSyntax(context, innerAccess);
				}
				else if (AnalyzerHelpers.IsMockolateNamespace(innerMethod.ContainingNamespace))
				{
					earlierInterface = AnalyzerHelpers.GetSingleInvocationTypeArgumentOrNull(innerMethod);
				}

				if (earlierInterface is not null)
				{
					earlierInterfaces.Add(earlierInterface);
				}
			}

			expression = innerAccess.Expression;
		}

		ITypeSymbol? mockedType = context.SemanticModel.GetTypeInfo(expression, context.CancellationToken).Type ??
		                          context.SemanticModel.GetSymbolInfo(expression, context.CancellationToken).Symbol as
			                          ITypeSymbol;
		return mockedType is null or ITypeParameterSymbol ? null : (mockedType, earlierInterfaces);
	}

	/// <summary>
	///     A member of a combination mock is emitted once: an additional interface skips the members that the mocked
	///     type or an earlier additional interface already declares (<c>AppendMockSubject_ImplementClass</c>).
	/// </summary>
	private static string GetMemberKey(ISymbol member)
		=> member.ContainingType.ToDisplayString() + "." + GetSignatureKey(member);

	/// <summary>
	///     Whether a member of an additional interface is implemented by a member of the mocked class that the mock
	///     overrides, in which case the combination keeps that override (<c>Class.RebaseOnto</c>). A default interface
	///     implementation is no class member, so the combination implements the interface member again.
	/// </summary>
	private static bool IsImplementedByClassOverride(ITypeSymbol mockedType, ISymbol interfaceMember)
		=> mockedType.TypeKind == TypeKind.Class &&
		   mockedType.FindImplementationForInterfaceMember(interfaceMember) is
			   { ContainingType.TypeKind: not TypeKind.Interface, } implementation &&
		   IsOverriddenByGenerator(implementation, isInterface: false);

	/// <summary>
	///     The member that the mock of the types in the <c>Implementing&lt;T&gt;()</c> chain up to
	///     <paramref name="typeArgument" /> cannot implement, because only adding <paramref name="typeArgument" /> makes it
	///     required (see <c>InterfaceImplementations.FindMemberRequiredByCombination</c>), or <see langword="null" />.
	/// </summary>
	private static ISymbol? FindMemberRequiredByCombination(SemanticModel semanticModel,
		MemberAccessExpressionSyntax memberAccess, ITypeSymbol typeArgument)
	{
		List<ITypeSymbol> types = [typeArgument,];
		ExpressionSyntax receiver = memberAccess.Expression;
		while (receiver is InvocationExpressionSyntax
		       {
			       Expression: MemberAccessExpressionSyntax
			       {
				       Name: GenericNameSyntax { Identifier.ValueText: "Implementing", },
			       } innerAccess,
		       } innerInvocation)
		{
			if (semanticModel.GetSymbolInfo(innerInvocation).Symbol is not IMethodSymbol innerMethod ||
			    AnalyzerHelpers.GetSingleInvocationTypeArgumentOrNull(innerMethod) is not { } innerType)
			{
				return null;
			}

			types.Insert(0, innerType);
			receiver = innerAccess.Expression;
		}

		if (semanticModel.GetTypeInfo(memberAccess.Expression).Type is not { } mockedType)
		{
			return null;
		}

		types.Insert(0, mockedType);
		return InterfaceImplementations.FindMemberRequiredByCombination(types, CannotBeCombined) is { } member &&
		       InterfaceImplementations.FindMemberRequiredByCombination(types.GetRange(0, types.Count - 1),
			       CannotBeCombined) is null
			? member
			: null;

		static bool CannotBeCombined(ISymbol member)
			=> HasNonPublicPart(member) || FindPointerType(member) is not null;
	}

	/// <summary>
	///     Reports every mocked spelling of a type that is also mocked in another spelling, because the generator
	///     emits a mock per spelling and their extensions make each other ambiguous (CS0121).
	/// </summary>
	private static void ReportMultipleSpellings(CompilationAnalysisContext context,
		ConcurrentBag<MockedSpelling> spellings)
	{
		foreach (IGrouping<string, MockedSpelling> type in spellings.GroupBy(spelling => spelling.Type))
		{
			if (!type.Select(spelling => spelling.Spelling).Distinct().Skip(1).Any())
			{
				continue;
			}

			foreach (MockedSpelling spelling in type)
			{
				string otherSpellings = string.Join(", ", type
					.Where(other => !string.Equals(other.Spelling, spelling.Spelling, StringComparison.Ordinal))
					.Select(other => $"'{other.Display}'")
					.Distinct()
					.OrderBy(display => display, StringComparer.Ordinal));
				context.ReportDiagnostic(Diagnostic.Create(
					Rules.SingleSpellingRule,
					spelling.Location,
					spelling.Display,
					otherSpellings));
			}
		}
	}

	private static ITypeSymbol? GetReceiverType(SyntaxNodeAnalysisContext context,
		MemberAccessExpressionSyntax memberAccess,
		IMethodSymbol? method)
	{
		// For a static call on a type (e.g. IFoo.CreateMock()), the receiver is a type
		// expression. GetSymbolInfo returns the ITypeSymbol directly.
		SymbolInfo receiverInfo = context.SemanticModel.GetSymbolInfo(memberAccess.Expression, cancellationToken: context.CancellationToken);
		if (receiverInfo.Symbol is ITypeSymbol typeFromReceiver)
		{
			return typeFromReceiver;
		}

		// Fallback: derive from the C# 14 extension parameter on the resolved method.
		return method?.ContainingType.ExtensionParameter?.Type;
	}

	private static ITypeSymbol? GetTypeArgumentFromSyntax(SyntaxNodeAnalysisContext context,
		MemberAccessExpressionSyntax memberAccess)
	{
		if (memberAccess.Name is GenericNameSyntax { TypeArgumentList.Arguments: { Count: > 0, } args, })
		{
			return context.SemanticModel.GetTypeInfo(args[0], cancellationToken: context.CancellationToken).Type;
		}

		return null;
	}

	internal static bool IsMockable(ITypeSymbol typeSymbol, IAssemblySymbol sourceAssembly, out string? reason)
	{
		if (typeSymbol.TypeKind == TypeKind.Struct)
		{
			reason = "type is a struct";
			return false;
		}

		if (typeSymbol.TypeKind == TypeKind.Enum)
		{
			reason = "type is an enum";
			return false;
		}

		if (typeSymbol.IsRecord)
		{
			reason = "type is a record";
			return false;
		}

		if (typeSymbol.IsSealed && typeSymbol.TypeKind != TypeKind.Delegate)
		{
			reason = "type is sealed";
			return false;
		}

		if (typeSymbol.ContainingNamespace?.IsGlobalNamespace == true)
		{
			reason = "type is declared in the global namespace";
			return false;
		}

		if (typeSymbol.TypeKind != TypeKind.Interface &&
		    typeSymbol.TypeKind != TypeKind.Class &&
		    typeSymbol.TypeKind != TypeKind.Delegate)
		{
			reason = $"type kind '{typeSymbol.TypeKind}' is not supported";
			return false;
		}

		if (FindInaccessibleRequiredMember(typeSymbol, sourceAssembly) is { } inaccessible)
		{
			reason = inaccessible.InaccessibleType is { } inaccessibleType
				? $"the member '{inaccessible.Member.ToDisplayString()}' must be implemented, but its signature uses the type '{inaccessibleType.ToDisplayString()}', which is not accessible from this assembly"
				: $"the member '{inaccessible.Member.ToDisplayString()}' must be implemented, but it is not accessible from this assembly";
			return false;
		}

		if (FindUnsatisfiableRequiredMethod(typeSymbol) is { } unsatisfiable)
		{
			reason = $"the member '{unsatisfiable.Method.ToDisplayString()}' must be implemented, but its type parameter '{unsatisfiable.TypeParameter.Name}' has the conflicting constraints '{unsatisfiable.First}' and '{unsatisfiable.Second}'";
			return false;
		}

		reason = FindPointerReason(typeSymbol, sourceAssembly);
		return reason is null;
	}

	/// <summary>
	///     Why the mock of <paramref name="typeSymbol" /> would have to name a pointer type, or
	///     <see langword="null" /> when it does not.
	/// </summary>
	private static string? FindPointerReason(ITypeSymbol typeSymbol, IAssemblySymbol sourceAssembly)
	{
		if (FindImplementedTypeWithPointer(typeSymbol) is { } typeWithPointer)
		{
			return SymbolEqualityComparer.Default.Equals(typeWithPointer, typeSymbol)
				? "it has a pointer type as a type argument, and pointer types are not supported"
				: $"it inherits the interface '{typeWithPointer.ToDisplayString()}', which has a pointer type as a type argument, and pointer types are not supported";
		}

		if (FindRequiredPointerMember(typeSymbol) is { } pointerMember)
		{
			return typeSymbol.TypeKind == TypeKind.Delegate
				? $"its signature uses the type '{pointerMember.PointerType.ToDisplayString()}', and pointer types are not supported"
				: $"the member '{pointerMember.Member.ToDisplayString()}' must be implemented, but its signature uses the type '{pointerMember.PointerType.ToDisplayString()}', and pointer types are not supported";
		}

		if (HasOnlyConstructorsWithPointers(typeSymbol, sourceAssembly))
		{
			return "every constructor that the mock could call has a parameter of a pointer type, and pointer types are not supported";
		}

		return null;
	}

	/// <summary>
	///     The type itself or, for an interface, the first interface it inherits that has a pointer type as a type
	///     argument, as in <c>IFoo&lt;int*[]&gt;</c>. The mock names these types, which needs an unsafe context.
	///     Mirrors <c>Class.HasInaccessibleRequiredMember</c> in the source generator.
	/// </summary>
	private static ITypeSymbol? FindImplementedTypeWithPointer(ITypeSymbol type)
	{
		if (UsesPointerType(type))
		{
			return type;
		}

		return type.TypeKind == TypeKind.Interface ? type.AllInterfaces.FirstOrDefault(UsesPointerType) : null;
	}

	/// <summary>
	///     The first member that the mock must implement but whose signature names a pointer type, together with
	///     that type. For a delegate it is the <c>Invoke</c> method.
	/// </summary>
	/// <remarks>
	///     Mirrors the generator, which leaves such a member alone (<c>Class.ShouldIncludeMember</c>) and emits no
	///     mock when it would have to implement one (<c>MockGenerator.IsValidMockDeclaration</c>).
	/// </remarks>
	private static (ISymbol Member, ITypeSymbol PointerType)? FindRequiredPointerMember(ITypeSymbol type)
	{
		if (type is INamedTypeSymbol { TypeKind: TypeKind.Delegate, DelegateInvokeMethod: { } invoke, })
		{
			return FindPointerType(invoke) is { } delegatePointerType ? (invoke, delegatePointerType) : null;
		}

		HashSet<string>? filledSlots = null;
		InterfaceImplementations? interfaceImplementations = null;
		foreach (ISymbol member in EnumerateImplementedTypes(type).SelectMany(implementedType => implementedType.GetMembers()))
		{
			if (FindPointerType(member) is { } pointerType &&
			    IsRequired(member))
			{
				return (member, pointerType);
			}
		}

		return null;

		bool IsRequired(ISymbol member)
			=> type.TypeKind == TypeKind.Interface
				? (interfaceImplementations ??= new InterfaceImplementations(type)).IsRequired(member)
				: IsAbstractMember(member) && !IsFilled(member);

		static bool IsAbstractMember(ISymbol member)
			=> member.IsAbstract &&
			   member is IMethodSymbol { MethodKind: MethodKind.Ordinary, } or IPropertySymbol or IEventSymbol;

		// An override can implement a single accessor of a property, which leaves the other one to the mock.
		bool IsFilled(ISymbol member)
			=> member is IPropertySymbol property
				? IsFilledAccessor(property.GetMethod) && IsFilledAccessor(property.SetMethod)
				: IsFilledSlot(member);

		bool IsFilledAccessor(IMethodSymbol? accessor)
			=> accessor is null || IsFilledSlot(accessor);

		// Only collected for a member with a pointer type, which most types do not have.
		bool IsFilledSlot(ISymbol slot)
			=> (filledSlots ??= CollectFilledSlots(type)).Contains(GetSignatureKey(slot));
	}

	/// <summary>
	///     The first type in the signature of <paramref name="member" /> that is or composes a pointer or function
	///     pointer type, or <see langword="null" />. For an event that includes the signature of its delegate.
	///     Mirrors <c>Helpers.HasPointerInSignature</c> in the source generator; keep both in sync.
	/// </summary>
	internal static ITypeSymbol? FindPointerType(ISymbol member)
		=> member switch
		{
			IMethodSymbol method => FirstPointerType([
				method.ReturnType,
				..method.Parameters.Select(parameter => parameter.Type),
				..method.TypeParameters.SelectMany(typeParameter => typeParameter.ConstraintTypes),
			]),
			IPropertySymbol property => FirstPointerType([
				property.Type, ..property.Parameters.Select(parameter => parameter.Type),
			]),
			IEventSymbol @event => FirstPointerType([@event.Type,]) ??
			                       (@event.Type is INamedTypeSymbol { DelegateInvokeMethod: { } invoke, }
				                       ? FindPointerType(invoke)
				                       : null),
			_ => null,
		};

	private static ITypeSymbol? FirstPointerType(IEnumerable<ITypeSymbol> types)
		=> types.FirstOrDefault(UsesPointerType);

	/// <summary>
	///     Mirror of <c>Helpers.UsesPointerType</c> in the source generator.
	/// </summary>
	private static bool UsesPointerType(ITypeSymbol type)
		=> type switch
		{
			IPointerTypeSymbol or IFunctionPointerTypeSymbol => true,
			IArrayTypeSymbol array => UsesPointerType(array.ElementType),
			INamedTypeSymbol named => named.TypeArguments.Any(UsesPointerType) ||
			                          (named.ContainingType is { } containingType && UsesPointerType(containingType)),
			_ => false,
		};

	/// <summary>
	///     Whether a class has constructors that a mock could call, but each of them has a parameter of a pointer
	///     type. Mirrors <c>MockGeneratorHelpers.GetMockConstructors</c> in the source generator, which skips them.
	/// </summary>
	private static bool HasOnlyConstructorsWithPointers(ITypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		if (type is not INamedTypeSymbol { TypeKind: TypeKind.Class, } named)
		{
			return false;
		}

		IMethodSymbol[] constructors = named.InstanceConstructors
			.Where(constructor => MockConstructorSelector.IsCallableFromMock(constructor, sourceAssembly) &&
			                      constructor.Parameters.All(parameter =>
				                      IsTypeAccessibleFrom(parameter.Type, sourceAssembly)))
			.ToArray();
		return constructors.Length > 0 &&
		       constructors.All(constructor => constructor.Parameters.Any(parameter => UsesPointerType(parameter.Type)));
	}

	/// <summary>
	///     Mirror of <c>MockGeneratorHelpers.GetMockConstructors</c> in the source generator: the constructors of the
	///     class <paramref name="type" /> that a mock can call.
	/// </summary>
	internal static IMethodSymbol[] GetMockConstructors(INamedTypeSymbol type, IAssemblySymbol sourceAssembly)
		=> type.InstanceConstructors
			.Where(constructor => MockConstructorSelector.IsCallableFromMock(constructor, sourceAssembly) &&
			                      constructor.Parameters.All(parameter =>
				                      IsTypeAccessibleFrom(parameter.Type, sourceAssembly) &&
				                      !UsesPointerType(parameter.Type)))
			.ToArray();

	private static (IMethodSymbol Method, ITypeParameterSymbol TypeParameter, string First, string Second)?
		FindUnsatisfiableRequiredMethod(ITypeSymbol type)
	{
		Func<ISymbol, bool> isRequired = CreateIsRequired(type);
		foreach (ITypeSymbol implementedType in EnumerateImplementedTypes(type))
		{
			foreach (IMethodSymbol method in implementedType.GetMembers().OfType<IMethodSymbol>())
			{
				if (!isRequired(method))
				{
					continue;
				}

				foreach (ITypeParameterSymbol typeParameter in method.TypeParameters)
				{
					if (ConstraintConflicts.Find(typeParameter) is { } conflict)
					{
						return (method, typeParameter, conflict.First, conflict.Second);
					}
				}
			}
		}

		return null;
	}

	private static HashSet<string> CollectFilledSlots(ITypeSymbol type)
	{
		HashSet<string> filledSlots = new(StringComparer.Ordinal);
		foreach (ITypeSymbol implementedType in EnumerateImplementedTypes(type))
		{
			foreach (ISymbol member in implementedType.GetMembers())
			{
				foreach (ISymbol slot in EnumerateFilledSlots(member))
				{
					filledSlots.Add(GetSignatureKey(slot));
				}
			}
		}

		return filledSlots;
	}

	/// <summary>
	///     Whether the mock of <paramref name="type" /> must implement a member: an abstract member of a class that no
	///     override fills, or an interface member whose most specific implementation is abstract or not unique.
	///     Mirrors <c>IsRequired</c> in <c>Class.cs</c> in the source generator.
	/// </summary>
	private static Func<ISymbol, bool> CreateIsRequired(ITypeSymbol type)
	{
		if (type.TypeKind == TypeKind.Interface)
		{
			return new InterfaceImplementations(type).IsRequired;
		}

		HashSet<string> filledSlots = CollectFilledSlots(type);
		return member => member.IsAbstract && !filledSlots.Contains(GetSignatureKey(member));
	}

	private static (ISymbol Member, ITypeSymbol? InaccessibleType)? FindInaccessibleRequiredMember(ITypeSymbol type,
		IAssemblySymbol sourceAssembly)
	{
		Func<ISymbol, bool> isRequired = CreateIsRequired(type);
		foreach (ITypeSymbol implementedType in EnumerateImplementedTypes(type))
		{
			foreach (ISymbol member in implementedType.GetMembers())
			{
				if (isRequired(member) &&
				    FindInaccessibleMember(member, sourceAssembly) is { } inaccessibleMember)
				{
					return inaccessibleMember;
				}
			}
		}

		return null;
	}

	private static IEnumerable<ISymbol> EnumerateFilledSlots(ISymbol member)
	{
		if (member.IsAbstract)
		{
			yield break;
		}

		switch (member)
		{
			case IMethodSymbol method:
				if (method.OverriddenMethod is { } overriddenMethod)
				{
					yield return overriddenMethod;
				}

				foreach (IMethodSymbol implemented in method.ExplicitInterfaceImplementations)
				{
					yield return implemented;
				}

				break;
			case IPropertySymbol property:
				if (property.OverriddenProperty is { } overriddenProperty)
				{
					yield return overriddenProperty;
				}

				foreach (IPropertySymbol implemented in property.ExplicitInterfaceImplementations)
				{
					yield return implemented;
				}

				break;
			case IEventSymbol @event:
				if (@event.OverriddenEvent is { } overriddenEvent)
				{
					yield return overriddenEvent;
				}

				foreach (IEventSymbol implemented in @event.ExplicitInterfaceImplementations)
				{
					yield return implemented;
				}

				break;
		}
	}

	private static (ISymbol Member, ITypeSymbol? InaccessibleType)? FindInaccessibleMember(ISymbol member,
		IAssemblySymbol sourceAssembly)
	{
		switch (member)
		{
			case IMethodSymbol { MethodKind: MethodKind.Ordinary, } method:
				return !IsAccessibleFrom(method, sourceAssembly)
					? (method, null)
					: Combine(method, FindInaccessibleSignatureType(method, sourceAssembly));
			case IPropertySymbol property:
				return FindInaccessibleAccessor(property, sourceAssembly) is { } accessor
					? (accessor, null)
					: Combine(property, FindInaccessibleSignatureType(property, sourceAssembly));
			case IEventSymbol @event:
				return !IsAccessibleFrom(@event, sourceAssembly)
					? (@event, null)
					: Combine(@event, FindInaccessibleSignatureType(@event, sourceAssembly));
			default:
				return null;
		}

		static (ISymbol Member, ITypeSymbol? InaccessibleType)? Combine(ISymbol member, ITypeSymbol? inaccessibleType)
			=> inaccessibleType is null ? null : (member, inaccessibleType);
	}

	/// <summary>
	///     The first type named in <paramref name="member" />'s signature that the mock cannot restate,
	///     or <see langword="null" /> when the whole signature is reachable. Mirrors
	///     <c>Helpers.HasAccessibleSignature</c> in the source generator; keep both in sync.
	/// </summary>
	private static ITypeSymbol? FindInaccessibleSignatureType(ISymbol member, IAssemblySymbol sourceAssembly)
	{
		switch (member)
		{
			case IMethodSymbol method:
				return FirstInaccessible([
					method.ReturnType,
					..method.Parameters.Select(parameter => parameter.Type),
					..method.TypeParameters.SelectMany(typeParameter => typeParameter.ConstraintTypes),
				]);
			case IPropertySymbol property:
				return FirstInaccessible([
					property.Type, ..property.Parameters.Select(parameter => parameter.Type),
				]);
			case IEventSymbol @event:
				return FirstInaccessible([@event.Type,]);
			default:
				return null;
		}

		ITypeSymbol? FirstInaccessible(IEnumerable<ITypeSymbol> types)
			=> types.FirstOrDefault(type => !IsTypeAccessibleFrom(type, sourceAssembly));
	}

	/// <summary>
	///     Mirror of <c>Helpers.IsAccessibleFrom</c>: every type in the containing chain and every
	///     composed type must be public, or internal/protected internal with access granted. The
	///     <see langword="protected" /> half never counts, because the surfaces naming the type do not
	///     derive from the mocked type.
	/// </summary>
	internal static bool IsTypeAccessibleFrom(ITypeSymbol type, IAssemblySymbol sourceAssembly)
	{
		switch (type)
		{
			case IArrayTypeSymbol array:
				return IsTypeAccessibleFrom(array.ElementType, sourceAssembly);
			case IPointerTypeSymbol pointer:
				return IsTypeAccessibleFrom(pointer.PointedAtType, sourceAssembly);
			case INamedTypeSymbol named:
				for (INamedTypeSymbol? t = named; t is not null; t = t.ContainingType)
				{
					if (!IsDeclarationAccessible(t) ||
					    !t.TypeArguments.All(argument => IsTypeAccessibleFrom(argument, sourceAssembly)))
					{
						return false;
					}
				}

				return true;
			default:
				return true;
		}

		bool IsDeclarationAccessible(INamedTypeSymbol candidate)
			=> candidate.DeclaredAccessibility switch
			{
				Accessibility.Public => true,
				Accessibility.Internal or Accessibility.ProtectedOrInternal =>
					SymbolEqualityComparer.Default.Equals(candidate.ContainingAssembly, sourceAssembly) ||
					candidate.ContainingAssembly?.GivesAccessTo(sourceAssembly) == true,
				_ => false,
			};
	}

	private static ISymbol? FindInaccessibleAccessor(IPropertySymbol property, IAssemblySymbol sourceAssembly)
	{
		if (property.GetMethod is { } getter && !IsAccessibleFrom(getter, sourceAssembly))
		{
			return getter;
		}

		if (property.SetMethod is { } setter && !IsAccessibleFrom(setter, sourceAssembly))
		{
			return setter;
		}

		return null;
	}

	/// <summary>
	///     Yields the types that declare the members a mock of <paramref name="type" /> is obliged to
	///     implement: the type itself, plus its base interfaces (for an interface) or its base class
	///     chain (for a class).
	/// </summary>
	/// <remarks>
	///     A class must already implement every interface member it inherits (CS0535), so those members
	///     are not the mock's obligation and folding them in here would reject types that mock perfectly well.
	/// </remarks>
	private static IEnumerable<ITypeSymbol> EnumerateImplementedTypes(ITypeSymbol type)
	{
		yield return type;

		if (type.TypeKind == TypeKind.Interface)
		{
			foreach (INamedTypeSymbol @interface in type.AllInterfaces)
			{
				yield return @interface;
			}

			yield break;
		}

		for (ITypeSymbol? baseType = type.BaseType;
		     baseType is not null && baseType.SpecialType != SpecialType.System_Object;
		     baseType = baseType.BaseType)
		{
			yield return baseType;
		}
	}

	/// <summary>
	///     A member (or accessor) declared in another assembly is overridable only if the overriding
	///     assembly can actually see it. <see langword="internal" /> and <c>private protected</c> are invisible
	///     across assembly boundaries unless the declaring assembly grants InternalsVisibleTo.
	///     <c>protected internal</c> (= protected OR internal) is always reachable via the protected
	///     half from a derived class.
	/// </summary>
	/// <remarks>
	///     Must stay in sync with <c>Helpers.IsOverridableFrom</c> in
	///     <c>Source/Mockolate.SourceGenerators/Helpers.cs</c>, which gates the generator on the same
	///     rule. The two projects share no sources, so the logic is duplicated by necessity: if this
	///     check and the generator's disagree, the analyzer either reports a type the generator mocks
	///     fine or stays silent on one it refuses to emit.
	/// </remarks>
	internal static bool IsAccessibleFrom(ISymbol member, IAssemblySymbol sourceAssembly)
	{
		if (member.DeclaredAccessibility is not (Accessibility.Internal or Accessibility.ProtectedAndInternal))
		{
			return true;
		}

		IAssemblySymbol containingAssembly = member.ContainingAssembly;
		return SymbolEqualityComparer.Default.Equals(containingAssembly, sourceAssembly) ||
		       containingAssembly.GivesAccessTo(sourceAssembly);
	}

	/// <summary>
	///     A type that is mocked through <c>CreateMock()</c> or <c>Implementing&lt;T&gt;()</c>, as it is spelled at
	///     <see cref="Location" />.
	/// </summary>
	private sealed class MockedSpelling
	{
		private static readonly SymbolDisplayFormat s_spellingFormat = new(
			globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Included,
			typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
			genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
			miscellaneousOptions: SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers |
			                      SymbolDisplayMiscellaneousOptions.UseSpecialTypes |
			                      SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

		private static readonly SymbolDisplayFormat s_typeFormat = s_spellingFormat.WithMiscellaneousOptions(
			SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers |
			SymbolDisplayMiscellaneousOptions.UseSpecialTypes |
			SymbolDisplayMiscellaneousOptions.ExpandValueTuple);

		private static readonly SymbolDisplayFormat s_displayFormat =
			s_spellingFormat.WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted);

		private readonly ITypeSymbol _type;

		public MockedSpelling(ITypeSymbol type, Location location)
		{
			_type = type;
			Type = ToDisplayStringWithDynamicAsObject(type, s_typeFormat);
			Spelling = ToDisplayStringWithDynamicAsObject(type, s_spellingFormat);
			Location = location;
		}

		/// <summary>
		///     The type without tuple element names and nullable annotations.
		/// </summary>
		public string Type { get; }

		/// <summary>
		///     The name of the mocked type in the generated code, which differs per spelling.
		/// </summary>
		/// <remarks>
		///     Mirrors <c>Class.ClassFullName</c> in the generator, which mocks <see langword="dynamic" /> as
		///     <see langword="object" />, so that these two spellings are not reported.
		/// </remarks>
		public string Spelling { get; }

		public string Display => _type.ToDisplayString(s_displayFormat);

		public Location Location { get; }

		private static string ToDisplayStringWithDynamicAsObject(ITypeSymbol type, SymbolDisplayFormat format)
		{
			StringBuilder sb = new();
			foreach (SymbolDisplayPart part in type.ToDisplayParts(format))
			{
				sb.Append(part.Symbol is IDynamicTypeSymbol ? "object" : part.ToString());
			}

			return sb.ToString();
		}
	}
}

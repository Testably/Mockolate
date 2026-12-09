using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.Analyzers;

/// <summary>
///     An analyzer that reports the mocks whose dedicated logging or memory cache mock the generator skips, because the
///     referenced <c>Microsoft.Extensions.Logging.Abstractions</c> or <c>Microsoft.Extensions.Caching.Abstractions</c>
///     has an unexpected shape.
/// </summary>
/// <remarks>
///     Mirrors <c>MockAdapter.HasExpectedShape</c> in the generator, with the same <see cref="AdapterShapes" />. Reports
///     the <c>CreateMock()</c> and <c>Implementing&lt;T&gt;()</c> calls of interfaces that are or implement the adapted
///     interface, and of classes that implement it and whose mock would be adapted with the expected shape, as
///     <c>Class.GetAdapterBindings</c> decides: a logger class whose mock can override <c>Log</c>, and a cache class
///     whose <c>TryGetValue</c>, <c>CreateEntry</c> and <c>Remove</c> are abstract.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class AdapterShapeAnalyzer : DiagnosticAnalyzer
{
	private static readonly DiagnosticDescriptor s_adapterShapeRule = new(
		"Mockolate0018",
		new LocalizableResourceString(nameof(Resources.Mockolate0018Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0018MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Info,
		isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0018Description),
			Resources.ResourceManager, typeof(Resources)));

	private static readonly AdaptedInterface[] s_adaptedInterfaces =
	[
		new("Microsoft.Extensions.Logging.ILogger", "MockolateDisableLoggingSupport",
			[AdapterShapes.LoggerLog,], requireAbstract: false, AdapterShapes.HasExpectedLoggingShape),
		new("Microsoft.Extensions.Logging.ILoggerFactory", "MockolateDisableLoggingSupport",
			classMembers: null, requireAbstract: false, AdapterShapes.HasExpectedLoggingShape),
		new("Microsoft.Extensions.Caching.Memory.IMemoryCache", "MockolateDisableMemoryCacheSupport",
			[AdapterShapes.MemoryCacheTryGetValue, AdapterShapes.MemoryCacheCreateEntry, AdapterShapes.MemoryCacheRemove,],
			requireAbstract: true, AdapterShapes.HasExpectedMemoryCacheShape),
	];

	/// <inheritdoc cref="DiagnosticAnalyzer.SupportedDiagnostics" />
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
		=> ImmutableArray.Create(s_adapterShapeRule);

	/// <inheritdoc cref="DiagnosticAnalyzer.Initialize(AnalysisContext)" />
	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
		context.EnableConcurrentExecution();

		context.RegisterCompilationStartAction(static startContext =>
		{
			List<(INamedTypeSymbol Target, AdaptedInterface Adapted)> skipped = [];
			foreach (AdaptedInterface adaptedInterface in s_adaptedInterfaces)
			{
				if (!IsTrue(startContext.Options.AnalyzerConfigOptionsProvider.GlobalOptions, adaptedInterface.DisableProperty) &&
				    startContext.Compilation.GetTypeByMetadataName(adaptedInterface.MetadataName) is { TypeKind: TypeKind.Interface, } target &&
				    !adaptedInterface.HasExpectedShape(target))
				{
					skipped.Add((target, adaptedInterface));
				}
			}

			if (skipped.Count > 0)
			{
				startContext.RegisterSyntaxNodeAction(nodeContext => AnalyzeInvocation(nodeContext, skipped),
					SyntaxKind.InvocationExpression);
			}
		});
	}

	private static void AnalyzeInvocation(SyntaxNodeAnalysisContext context,
		List<(INamedTypeSymbol Target, AdaptedInterface Adapted)> skipped)
	{
		if (context.Node is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax memberAccess, } invocation ||
		    GetMockedType(context, invocation, memberAccess) is not INamedTypeSymbol mockedType)
		{
			return;
		}

		foreach ((INamedTypeSymbol target, AdaptedInterface adapted) in skipped)
		{
			if ((SymbolEqualityComparer.Default.Equals(mockedType, target) ||
			     mockedType.AllInterfaces.Contains(target, SymbolEqualityComparer.Default)) &&
			    (mockedType.TypeKind == TypeKind.Interface ||
			     (mockedType.TypeKind == TypeKind.Class && IsAdaptedClass(mockedType, target, adapted))))
			{
				context.ReportDiagnostic(Diagnostic.Create(s_adapterShapeRule, memberAccess.Name.GetLocation(),
					target.Name, target.ContainingAssembly.Identity.Name + " " + target.ContainingAssembly.Identity.Version));
			}
		}
	}

	/// <summary>
	///     The type that a <c>CreateMock()</c> or <c>Implementing&lt;T&gt;()</c> call of Mockolate mocks, if any.
	/// </summary>
	private static ITypeSymbol? GetMockedType(SyntaxNodeAnalysisContext context, InvocationExpressionSyntax invocation,
		MemberAccessExpressionSyntax memberAccess)
	{
		ITypeSymbol? mockedType = memberAccess.Name switch
		{
			IdentifierNameSyntax { Identifier.ValueText: "CreateMock", }
				=> context.SemanticModel.GetSymbolInfo(memberAccess.Expression, context.CancellationToken).Symbol as ITypeSymbol,
			GenericNameSyntax { Identifier.ValueText: "Implementing", TypeArgumentList.Arguments.Count: 1, } genericName
				=> context.SemanticModel.GetTypeInfo(genericName.TypeArgumentList.Arguments[0], context.CancellationToken).Type,
			_ => null,
		};
		if (mockedType is null)
		{
			return null;
		}

		// When C# 14 extension member syntax is not fully supported by the host Roslyn version, the call may be unresolved.
		SymbolInfo invocationInfo = context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken);
		return (invocationInfo.Symbol ?? invocationInfo.CandidateSymbols.FirstOrDefault()) is IMethodSymbol method &&
		       AnalyzerHelpers.IsMockolateNamespace(method.ContainingNamespace)
			? mockedType
			: null;
	}

	/// <summary>
	///     Whether the mock of the class <paramref name="mockedType" /> would be adapted if the
	///     <paramref name="target" /> had the expected shape: its mock overrides every required member.
	/// </summary>
	/// <remarks>
	///     A member with another signature in the referenced version is looked up by its name instead.
	/// </remarks>
	private static bool IsAdaptedClass(INamedTypeSymbol mockedType, INamedTypeSymbol target, AdaptedInterface adapted)
		=> adapted.ClassMembers is { } classMembers &&
		   classMembers.All(signature =>
			   (AdapterShapes.FindMethod(target, signature) ??
			    target.GetMembers(signature.Name).OfType<IMethodSymbol>().FirstOrDefault()) is { } interfaceMember &&
			   AdapterShapes.FindOverridableImplementation(mockedType, interfaceMember, adapted.RequireAbstract) is not null);

	private static bool IsTrue(AnalyzerConfigOptions options, string property)
		=> options.TryGetValue("build_property." + property, out string? value) &&
		   string.Equals(value.Trim(), "true", StringComparison.OrdinalIgnoreCase);

	/// <param name="metadataName">The metadata name of the adapted interface.</param>
	/// <param name="disableProperty">The build property that turns off the adapter.</param>
	/// <param name="classMembers">
	///     The members that the mock of a class must override to be adapted, or <see langword="null" /> when classes are
	///     not adapted (mirrors <c>MockAdapter.Classes</c>).
	/// </param>
	/// <param name="requireAbstract">Whether these members must be abstract.</param>
	/// <param name="hasExpectedShape">The shape check of the adapter.</param>
	private sealed class AdaptedInterface(
		string metadataName,
		string disableProperty,
		AdapterMemberSignature[]? classMembers,
		bool requireAbstract,
		Func<INamedTypeSymbol, bool> hasExpectedShape)
	{
		public string MetadataName { get; } = metadataName;
		public string DisableProperty { get; } = disableProperty;
		public AdapterMemberSignature[]? ClassMembers { get; } = classMembers;
		public bool RequireAbstract { get; } = requireAbstract;
		public Func<INamedTypeSymbol, bool> HasExpectedShape { get; } = hasExpectedShape;
	}
}

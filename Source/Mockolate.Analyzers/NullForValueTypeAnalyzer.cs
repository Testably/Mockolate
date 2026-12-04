using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Mockolate.Analyzers;

/// <summary>
///     An analyzer that reports a <see langword="null" /> literal for a parameter of a non-nullable value type in
///     <c>Setup</c> or <c>Verify</c>, where it silently matches the default value of the type, and a
///     <see langword="default" /> literal for an optional parameter of a non-nullable value type, where it stands for the
///     declared default value instead of the default value of the type.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class NullForValueTypeAnalyzer : DiagnosticAnalyzer
{
	/// <summary>
	///     A <see langword="null" /> or <see langword="default" /> literal for a value-type parameter matches a value it
	///     does not name.
	/// </summary>
	/// <remarks>
	///     Declared here instead of in <see cref="Rules" />, because the release tracking analyzer reports RS2002 for an
	///     unshipped rule declared in another file.
	/// </remarks>
	public static readonly DiagnosticDescriptor NullForValueTypeRule = new(
		"Mockolate0017",
		new LocalizableResourceString(nameof(Resources.Mockolate0017Title),
			Resources.ResourceManager, typeof(Resources)),
		new LocalizableResourceString(nameof(Resources.Mockolate0017MessageFormat),
			Resources.ResourceManager, typeof(Resources)),
		"Usage",
		DiagnosticSeverity.Warning,
		isEnabledByDefault: true,
		new LocalizableResourceString(nameof(Resources.Mockolate0017Description),
			Resources.ResourceManager, typeof(Resources)));

	/// <summary>
	///     The prefixes of the generated interfaces that declare the <c>Setup</c>, <c>Verify</c>, <c>SetupGeneric</c> and
	///     <c>VerifyGeneric</c> members, followed by the name of the mocked type.
	/// </summary>
	private static readonly string[] SetupOrVerifyInterfacePrefixes =
	[
		"IMockSetupFor", "IMockProtectedSetupFor", "IMockStaticSetupFor",
		"IMockVerifyFor", "IMockProtectedVerifyFor", "IMockStaticVerifyFor",
		"IMockGenericSetupFor", "IMockProtectedGenericSetupFor",
		"IMockGenericVerifyFor", "IMockProtectedGenericVerifyFor",
	];

	/// <inheritdoc cref="DiagnosticAnalyzer.SupportedDiagnostics" />
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
	[
		NullForValueTypeRule,
	];

	/// <inheritdoc cref="DiagnosticAnalyzer.Initialize(AnalysisContext)" />
	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
		context.EnableConcurrentExecution();

		context.RegisterCompilationStartAction(compilationContext =>
		{
			INamedTypeSymbol? typedParameter =
				compilationContext.Compilation.GetTypeByMetadataName("Mockolate.Parameters.IParameter`1");
			if (typedParameter is null)
			{
				return;
			}

			ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<ITypeSymbol>> mockedTypes =
				new(SymbolEqualityComparer.Default);
			compilationContext.RegisterOperationAction(c => AnalyzeArgument(c, typedParameter, mockedTypes),
				OperationKind.Argument);
		});
	}

	private static void AnalyzeArgument(OperationAnalysisContext context, INamedTypeSymbol typedParameter,
		ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<ITypeSymbol>> mockedTypes)
	{
		if (context.Operation is not IArgumentOperation
		    {
			    ArgumentKind: not ArgumentKind.DefaultValue, Parameter: { } parameter, Value.Syntax: { } valueSyntax,
		    })
		{
			return;
		}

		bool isNull = valueSyntax.IsKind(SyntaxKind.NullLiteralExpression);
		if ((!isNull && !valueSyntax.IsKind(SyntaxKind.DefaultLiteralExpression)) ||
		    GetMatchedType(parameter.Type, typedParameter) is not { IsValueType: true, } valueType ||
		    valueType is ITypeParameterSymbol ||
		    valueType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
		{
			return;
		}

		ISymbol member = parameter.ContainingSymbol;
		string typeName = valueType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
		if (IsVerificationSet(member))
		{
			if (isNull)
			{
				Report(context, valueSyntax, parameter.Name,
					string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0017DefaultValueHint, typeName));
			}

			return;
		}

		if (!IsSetupOrVerifyMember(member) ||
		    FindMockedParameter(member, parameter, typedParameter, mockedTypes) is not { } mocked)
		{
			return;
		}

		if (isNull && !mocked.HasExplicitDefaultValue)
		{
			Report(context, valueSyntax, mocked.Name,
				string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0017DefaultValueHint, typeName));
		}
		else if (!isNull && mocked.HasExplicitDefaultValue && !IsDefaultValue(mocked.ExplicitDefaultValue))
		{
			Report(context, valueSyntax, mocked.Name,
				string.Format(CultureInfo.InvariantCulture, Resources.Mockolate0017DeclaredDefaultHint,
					FormatDeclaredDefault(mocked), typeName));
		}
	}

	private static void Report(OperationAnalysisContext context, SyntaxNode valueSyntax, string parameterName,
		string hint)
	{
		string literal = valueSyntax.ToString();
		// The operation skips parentheses and `!`, which belong to the reported literal.
		while (valueSyntax.Parent is ParenthesizedExpressionSyntax or PostfixUnaryExpressionSyntax
		       {
			       RawKind: (int)SyntaxKind.SuppressNullableWarningExpression,
		       })
		{
			valueSyntax = valueSyntax.Parent;
		}

		context.ReportDiagnostic(Diagnostic.Create(NullForValueTypeRule, valueSyntax.GetLocation(), literal,
			parameterName, hint));
	}

	/// <summary>
	///     The type that a matcher slot matches: <c>T</c> of an <c>IParameter&lt;T&gt;</c> or of a nullable
	///     <c>ParameterArg&lt;T&gt;</c>, or <see langword="null" /> for any other parameter type.
	/// </summary>
	private static ITypeSymbol? GetMatchedType(ITypeSymbol type, INamedTypeSymbol typedParameter)
	{
		if (type is INamedTypeSymbol { TypeArguments.Length: 1, } matcher &&
		    SymbolEqualityComparer.Default.Equals(matcher.OriginalDefinition, typedParameter))
		{
			return matcher.TypeArguments[0];
		}

		if (type is INamedTypeSymbol { IsValueType: true, TypeArguments.Length: 1, } nullable &&
		    nullable.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T &&
		    nullable.TypeArguments[0] is INamedTypeSymbol { Name: "ParameterArg", TypeArguments.Length: 1, } parameterArg &&
		    AnalyzerHelpers.IsMockolateNamespace(parameterArg.ContainingNamespace))
		{
			return parameterArg.TypeArguments[0];
		}

		return null;
	}

	/// <summary>
	///     The parameter of the mocked member that <paramref name="parameter" /> of the <c>Setup</c> or <c>Verify</c>
	///     <paramref name="member" /> stands for, or <see langword="null" /> when it cannot be told: the members of the
	///     mocked types with the same name (or the indexers, or the <c>Invoke</c> method of a mocked delegate) whose
	///     leading parameters have the same names and types and whose further parameters are optional, as an overload
	///     that leaves them out has. Several such members only count when they agree on the default value.
	/// </summary>
	private static IParameterSymbol? FindMockedParameter(ISymbol member, IParameterSymbol parameter,
		INamedTypeSymbol typedParameter,
		ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<ITypeSymbol>> mockedTypes)
	{
		ImmutableArray<IParameterSymbol> slots = member switch
		{
			IMethodSymbol method => method.Parameters,
			IPropertySymbol { IsIndexer: true, } indexer => indexer.Parameters,
			_ => ImmutableArray<IParameterSymbol>.Empty,
		};
		int count = CountMatchedSlots(slots);
		if (parameter.Ordinal >= count)
		{
			return null;
		}

		IParameterSymbol? result = null;
		foreach (ImmutableArray<IParameterSymbol> candidate in GetCandidates(member,
			         mockedTypes.GetOrAdd(member.ContainingType, FindMockedTypes)))
		{
			if (!Fits(member is IMethodSymbol, slots, count, candidate, typedParameter))
			{
				continue;
			}

			IParameterSymbol mocked = candidate[parameter.Ordinal];
			if (result is null)
			{
				result = mocked;
			}
			else if (!HaveSameDefaultValue(result, mocked))
			{
				return null;
			}
		}

		return result;
	}

	/// <summary>
	///     The number of leading <paramref name="slots" /> that stand for parameters of the mocked member: the trailing
	///     parameters of a predicate overload in union mode take the caller argument expressions.
	/// </summary>
	private static int CountMatchedSlots(ImmutableArray<IParameterSymbol> slots)
	{
		int count = slots.Length;
		while (count > 0 && HasCallerArgumentExpression(slots[count - 1]))
		{
			count--;
		}

		return count;
	}

	/// <summary>
	///     Whether the parameters of a mocked member (<paramref name="candidate" />) start with parameters of the same
	///     names (for methods) and types as the first <paramref name="count" /> <paramref name="slots" />, and are
	///     optional after them.
	/// </summary>
	private static bool Fits(bool compareNames, ImmutableArray<IParameterSymbol> slots, int count,
		ImmutableArray<IParameterSymbol> candidate, INamedTypeSymbol typedParameter)
	{
		if (candidate.Length < count || candidate.Skip(count).Any(p => !p.IsOptional && !p.IsParams))
		{
			return false;
		}

		for (int i = 0; i < count; i++)
		{
			if ((compareNames && !string.Equals(slots[i].Name, candidate[i].Name, StringComparison.Ordinal)) ||
			    !IsCompatible(slots[i].Type, candidate[i].Type, typedParameter))
			{
				return false;
			}
		}

		return true;
	}

	private static bool HaveSameDefaultValue(IParameterSymbol first, IParameterSymbol second)
		=> first.HasExplicitDefaultValue == second.HasExplicitDefaultValue &&
		   (!second.HasExplicitDefaultValue || Equals(first.ExplicitDefaultValue, second.ExplicitDefaultValue));

	/// <summary>
	///     Whether a slot of <paramref name="slotType" /> can stand for a parameter of <paramref name="mockedType" />: a
	///     value or matcher of the same type, or a type that depends on a type parameter. A Mockolate type such as the
	///     matcher of a <see langword="ref" /> parameter or of a span is not compared.
	/// </summary>
	private static bool IsCompatible(ITypeSymbol slotType, ITypeSymbol mockedType, INamedTypeSymbol typedParameter)
	{
		ITypeSymbol matchedType = GetMatchedType(slotType, typedParameter) ?? slotType;
		return IsInMockolateNamespace(matchedType) || ContainsTypeParameter(matchedType) ||
		       ContainsTypeParameter(mockedType) || SymbolEqualityComparer.Default.Equals(matchedType, mockedType);
	}

	private static bool ContainsTypeParameter(ITypeSymbol type)
		=> type switch
		{
			ITypeParameterSymbol => true,
			IArrayTypeSymbol array => ContainsTypeParameter(array.ElementType),
			INamedTypeSymbol named => named.TypeArguments.Any(ContainsTypeParameter),
			_ => false,
		};

	private static IEnumerable<ImmutableArray<IParameterSymbol>> GetCandidates(ISymbol member,
		ImmutableArray<ITypeSymbol> mockedTypes)
	{
		bool isIndexer = member is IPropertySymbol { IsIndexer: true, };
		foreach (ITypeSymbol mockedType in mockedTypes)
		{
			if (mockedType is INamedTypeSymbol { DelegateInvokeMethod: { } invoke, })
			{
				if (!isIndexer)
				{
					yield return invoke.Parameters;
				}

				continue;
			}

			foreach (ISymbol candidate in mockedType.GetMembers())
			{
				if (isIndexer && candidate is IPropertySymbol { IsIndexer: true, } indexer)
				{
					yield return indexer.Parameters;
				}
				else if (!isIndexer && candidate is IMethodSymbol { MethodKind: MethodKind.Ordinary, } method &&
				         string.Equals(method.Name, member.Name, StringComparison.Ordinal))
				{
					yield return method.Parameters;
				}
			}
		}
	}

	/// <summary>
	///     The mocked types of a generated <c>Setup</c> or <c>Verify</c> interface: the type argument of its
	///     <c>IMockSetup&lt;T&gt;</c> or <c>IMockVerify&lt;T&gt;</c> base interface, and the base classes and
	///     interfaces of the mock class in <c>Mockolate.Mock</c> that implements it.
	/// </summary>
	private static ImmutableArray<ITypeSymbol> FindMockedTypes(INamedTypeSymbol setupOrVerifyType)
	{
		HashSet<ITypeSymbol> result = new(SymbolEqualityComparer.Default);
		foreach (INamedTypeSymbol @interface in setupOrVerifyType.AllInterfaces)
		{
			if (@interface is { Name: "IMockSetup" or "IMockVerify", TypeArguments.Length: 1, })
			{
				result.Add(@interface.TypeArguments[0]);
			}
		}

		foreach (INamedTypeSymbol mock in setupOrVerifyType.ContainingType?.GetTypeMembers() ??
		                                  ImmutableArray<INamedTypeSymbol>.Empty)
		{
			if (mock.TypeKind == TypeKind.Class &&
			    mock.AllInterfaces.Contains(setupOrVerifyType, SymbolEqualityComparer.Default))
			{
				AddMockedTypes(mock, result);
			}
		}

		return [..result,];
	}

	/// <summary>
	///     Adds the base classes and the interfaces outside of Mockolate of the <paramref name="mock" /> class.
	/// </summary>
	private static void AddMockedTypes(INamedTypeSymbol mock, HashSet<ITypeSymbol> result)
	{
		for (INamedTypeSymbol? baseType = mock.BaseType;
		     baseType is not null && baseType.SpecialType != SpecialType.System_Object;
		     baseType = baseType.BaseType)
		{
			result.Add(baseType);
		}

		foreach (INamedTypeSymbol @interface in mock.AllInterfaces)
		{
			if (!IsInMockolateNamespace(@interface))
			{
				result.Add(@interface);
			}
		}
	}

	private static bool IsInMockolateNamespace(ITypeSymbol type)
	{
		for (INamespaceSymbol? ns = type.ContainingNamespace; ns is { IsGlobalNamespace: false, }; ns = ns.ContainingNamespace)
		{
			if (AnalyzerHelpers.IsMockolateNamespace(ns))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasCallerArgumentExpression(IParameterSymbol parameter)
		=> parameter.Type.SpecialType == SpecialType.System_String &&
		   parameter.GetAttributes().Any(attribute => string.Equals(attribute.AttributeClass?.Name, "CallerArgumentExpressionAttribute", StringComparison.Ordinal));

	/// <summary>
	///     Whether the declared default <paramref name="value" /> of a value-type parameter is the default value of its
	///     type: <see langword="null" /> for <see langword="default" />, zero, <see langword="false" /> or <c>'\0'</c>.
	/// </summary>
	private static bool IsDefaultValue(object? value)
		=> value switch
		{
			null => true,
			bool b => !b,
			char c => c == '\0',
			double d => d.Equals(0d),
			float f => f.Equals(0f),
			decimal m => m == 0m,
			IConvertible convertible => convertible.ToDecimal(CultureInfo.InvariantCulture) == 0m,
			_ => false,
		};

	private static string FormatDeclaredDefault(IParameterSymbol parameter)
	{
		string value = SymbolDisplay.FormatPrimitive(parameter.ExplicitDefaultValue!, quoteStrings: true,
			useHexadecimalNumbers: false);
		return parameter.Type.TypeKind == TypeKind.Enum
			? $"({parameter.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)}){value}"
			: value;
	}

	/// <summary>
	///     The generated <c>Setup</c> and <c>Verify</c> members are declared in <c>IMock…SetupFor…</c> and
	///     <c>IMock…VerifyFor…</c> interfaces nested in <c>Mockolate.Mock</c>.
	/// </summary>
	private static bool IsSetupOrVerifyMember(ISymbol member)
	{
		if (member.ContainingType is not { } containingType ||
		    !SetupOrVerifyInterfacePrefixes.Any(prefix => containingType.Name.StartsWith(prefix, StringComparison.Ordinal)))
		{
			return false;
		}

		return containingType.ContainingType is { Name: "Mock", ContainingType: null, } mock &&
		       AnalyzerHelpers.IsMockolateNamespace(mock.ContainingNamespace);
	}

	/// <summary>
	///     <c>Set</c> of a property or indexer verification, whose value is never optional.
	/// </summary>
	private static bool IsVerificationSet(ISymbol member)
		=> member is IMethodSymbol { Name: "Set", ContainingType.ContainingNamespace: { Name: "Verify", } ns, } &&
		   AnalyzerHelpers.IsMockolateNamespace(ns.ContainingNamespace);
}

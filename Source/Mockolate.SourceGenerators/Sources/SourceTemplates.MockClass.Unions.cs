using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Entities;
using Type = Mockolate.SourceGenerators.Entities.Type;

namespace Mockolate.SourceGenerators.Sources;

/// <summary>
///     Union mode for the per-method setup and verify overloads. When the consuming compilation supports C# unions,
///     the classic matcher/value overload set (one overload per matcher-or-value assignment of the parameters) is
///     replaced by one overload per union-or-predicate assignment: a <c>ParameterArg&lt;T&gt;?</c> slot accepts an
///     <c>It</c> matcher or a literal value, a <c>Func&lt;T, bool&gt;</c> slot accepts a predicate. The overload count
///     stays at 2^n for n eligible parameters, but predicates become available at every call site.
/// </summary>
internal static partial class SourceTemplates
{
	/// <summary>
	///     How one parameter slot is rendered in a union-mode overload.
	/// </summary>
	private enum UnionSlot : byte
	{
		/// <summary>
		///     The parameter cannot carry a literal value (<see langword="ref" />/<see langword="out" />, Span): rendered exactly like the classic
		///     matcher slot.
		/// </summary>
		Fixed,

		/// <summary>
		///     <c>ParameterArg&lt;T&gt;?</c>: an <c>It</c> matcher or a literal value; <see langword="null" /> and
		///     <see langword="default" /> stand for the literal default value, or for the declared default value of an
		///     optional parameter.
		/// </summary>
		Union,

		/// <summary>
		///     <c>Func&lt;T, bool&gt;</c>, forwarded to <c>It.Satisfies</c> together with the caller's argument expression.
		/// </summary>
		Predicate,

		/// <summary>
		///     The raw delegate type of a delegate-typed parameter: lambdas never convert to a union, so this keeps
		///     <c>Setup.Register(x =&gt; x &gt; 0)</c> binding as a literal value instead of being mistaken for a predicate.
		/// </summary>
		RawDelegate,

		/// <summary>
		///     A trailing optional parameter left out of the signature: the overload uses its declared default value, as
		///     an explicit <see langword="null" /> or <see langword="default" /> argument for it does.
		/// </summary>
		Omitted,
	}

	/// <summary>
	///     Whether <paramref name="method" /> gets the union-mode overload set instead of the classic one.
	///     Only methods whose name is unique on the mocked type qualify (<paramref name="hasUniqueName" />, see
	///     <see cref="HasUniqueMethodName" />): a union conversion loses to the identity and numeric conversions of a
	///     sibling overload, so <c>Setup.M(5)</c> on <c>M(int)</c>/<c>M(long)</c> would be ambiguous or bind to the
	///     wrong method. Generic methods keep the classic set because a union slot hides the type argument from type
	///     inference (<c>Setup.Method(1, "x")</c> would need explicit type arguments); <see langword="params" /> methods keep it
	///     because a <c>params T[]</c> value slot cannot survive inside a union type; ref-struct pipelines have no
	///     value overloads at all.
	/// </summary>
	private static bool UseUnionOverloads(Method method, bool hasUniqueName, bool useUnionOverloads)
		=> useUnionOverloads &&
		   hasUniqueName &&
		   (method.GenericParameters is null || method.GenericParameters.Value.Count == 0) &&
		   method.Parameters.Count > 0 &&
		   !method.Parameters.Any(p => p.NeedsRefStructPipeline() || p.IsParams) &&
		   method.Parameters.Any(p => p.CanUseNullableParameterOverload());

	/// <inheritdoc cref="UseUnionOverloads(Method, bool, bool)" />
	/// <remarks>
	///     Checks the cheap conditions first so the <see cref="HasUniqueMethodName" /> scan never runs when union
	///     mode is off.
	/// </remarks>
	private static bool UseUnionOverloads(Class @class, Method method, bool useUnionOverloads)
		=> UseUnionOverloads(method, hasUniqueName: true, useUnionOverloads) &&
		   HasUniqueMethodName(@class, method);

	/// <summary>
	///     Whether no other mockable method of <paramref name="class" /> in the same member scope shares the C# name
	///     of <paramref name="method" />. The setup/verify interfaces are emitted per <see cref="MemberType" />, so
	///     a same-named method in another scope never competes in overload resolution.
	///     <see cref="Method.Name" /> carries the type parameter list of generic methods (<c>Foo&lt;T&gt;</c>), so the
	///     comparison strips it: a generic sibling is an overload for the compiler as well. With
	///     <paramref name="sameTypeParameterCount" />, only siblings with as many type parameters count, as for a call
	///     with explicit type arguments.
	/// </summary>
	private static bool HasUniqueMethodName(Class @class, Method method, bool sameTypeParameterCount = false)
	{
		string bareName = BareMethodName(method);
		return @class.AllMethods().Where(m => m.ExplicitImplementation is null && !m.SharesSurfaceOfOverload &&
		                                      m.MemberType == method.MemberType &&
		                                      string.Equals(BareMethodName(m), bareName, StringComparison.Ordinal) &&
		                                      (!sameTypeParameterCount ||
		                                       TypeParameterCount(m) == TypeParameterCount(method))).Take(2).Count() == 1;

		static int TypeParameterCount(Method m)
			=> m.GenericParameters?.Count ?? 0;
	}

	private static string BareMethodName(Method method)
	{
		int typeParameterList = method.Name.IndexOf('<');
		return typeParameterList < 0 ? method.Name : method.Name.Substring(0, typeParameterList);
	}

	/// <summary>
	///     Enumerates the slot assignments of the union-mode overload set, all-union first. Above
	///     <see cref="MaxExplicitParameters" /> the all-union overload is emitted (it already covers matchers and
	///     values) plus — when delegate-typed parameters exist — one overload with the raw delegate slot for them
	///     (a lambda never converts to a union, mirroring the classic all-values overload); predicates are not
	///     offered there. With <paramref name="allowOmission" />, the same set is repeated for every count of left-out
	///     trailing optional parameters (see <see cref="UnionSlot.Omitted" />).
	/// </summary>
	private static IEnumerable<UnionSlot[]> GenerateUnionSlotCombinations(EquatableArray<MethodParameter> parameters,
		bool allowOmission = false)
	{
		MethodParameter[] all = parameters.AsArray();
		int omittable = 0;
		while (allowOmission && omittable < all.Length &&
		       all[all.Length - 1 - omittable] is { HasExplicitDefaultValue: true, } p &&
		       p.CanUseNullableParameterOverload())
		{
			omittable++;
		}

		for (int omitted = 0; omitted <= omittable; omitted++)
		{
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(all, all.Length - omitted))
			{
				yield return slots;
			}
		}
	}

	private static IEnumerable<UnionSlot[]> GenerateUnionSlotCombinations(MethodParameter[] all, int keptCount)
	{
		int[] valueableIndices = all
			.Take(keptCount)
			.Select((p, i) => (p, i))
			.Where(x => x.p.CanUseNullableParameterOverload())
			.Select(x => x.i)
			.ToArray();
		if (all.Length > MaxExplicitParameters)
		{
			UnionSlot[] allUnion = NewSlots(all.Length, keptCount);
			foreach (int index in valueableIndices)
			{
				allUnion[index] = UnionSlot.Union;
			}

			yield return allUnion;
			int[] delegateIndices = valueableIndices.Where(index => all[index].Type.IsDelegate).ToArray();
			if (delegateIndices.Length > 0)
			{
				UnionSlot[] withRawDelegates = (UnionSlot[])allUnion.Clone();
				foreach (int index in delegateIndices)
				{
					withRawDelegates[index] = UnionSlot.RawDelegate;
				}

				yield return withRawDelegates;
			}

			yield break;
		}

		int totalCombos = 1 << valueableIndices.Length;
		for (int combo = 0; combo < totalCombos; combo++)
		{
			UnionSlot[] slots = NewSlots(all.Length, keptCount);
			for (int bit = 0; bit < valueableIndices.Length; bit++)
			{
				int index = valueableIndices[bit];
				UnionSlot predicateSlot = all[index].Type.IsDelegate ? UnionSlot.RawDelegate : UnionSlot.Predicate;
				slots[index] = (combo & (1 << bit)) == 0 ? UnionSlot.Union : predicateSlot;
			}

			yield return slots;
		}

		static UnionSlot[] NewSlots(int length, int keptCount)
		{
			UnionSlot[] slots = new UnionSlot[length];
			for (int i = keptCount; i < length; i++)
			{
				slots[i] = UnionSlot.Omitted;
			}

			return slots;
		}
	}

	// Priority hierarchy of the union-mode overloads, mirroring the classic set:
	//   all-union             : int.MaxValue (takes the classic all-values role: binds `Method(null, …)` / `Method(default, …)`)
	//   IParameters           : int.MaxValue - 1 (unchanged)
	//   all-union, object slot: parameterCount (an IParameters argument converts to object, so it must not outrank IParameters)
	//   with predicates       : count of union/fixed slots, so a null argument binds to the union-heavier overload
	//   with omitted slots    : negative, below every full overload (an argument for an omitted parameter would otherwise
	//                           bind to a trailing caller-argument-expression string), fewer omitted slots rank higher
	private static string UnionOverloadPriority(EquatableArray<MethodParameter> parameters, UnionSlot[] slots)
	{
		int unionCount = slots.Count(s => s is UnionSlot.Union or UnionSlot.Fixed);
		int omittedCount = slots.Count(s => s == UnionSlot.Omitted);
		if (omittedCount > 0)
		{
			return (unionCount - (slots.Length + 1) * omittedCount).ToString(CultureInfo.InvariantCulture);
		}

		if (unionCount < slots.Length)
		{
			return unionCount.ToString(CultureInfo.InvariantCulture);
		}

		bool[] unionFlags = slots.Select(s => s == UnionSlot.Union).ToArray();
		return ParametersBlockAllValuesPromotion(parameters, unionFlags) ? unionCount.ToString(CultureInfo.InvariantCulture) : "int.MaxValue";
	}

	private static string UnionArgumentLocalName(Method method, MethodParameter parameter)
		=> CreateUniqueParameterName(method.Parameters, $"{parameter.Name}Arg");

	private static string UnionExpressionParameterName(Method method, MethodParameter parameter)
		=> CreateUniqueParameterName(method.Parameters, $"{parameter.Name}Expression");

	private static void AppendUnionSummary(StringBuilder sb, Class @class, Method method, UnionSlot[] slots,
		string? methodNameOverride, bool isVerify)
	{
		string action = isVerify ? "Verify invocations for" : "Setup for";
		sb.Append("\t\t/// <summary>").AppendLine();
		if (methodNameOverride is null)
		{
			sb.Append("\t\t///     ").Append(action).Append(" the method ").Append(method.XmlDocReference);
		}
		else
		{
			sb.Append("\t\t///     ").Append(action).Append(" the delegate ").Append(@class.XmlDocReference);
		}

		string[] keptParameters = method.Parameters.AsArray()
			.Where((_, i) => slots[i] != UnionSlot.Omitted)
			.Select(p => $"<paramref name=\"{p.Name.TrimStart('@')}\"/>")
			.ToArray();
		if (keptParameters.Length > 0)
		{
			sb.Append(" with the given ").Append(string.Join(", ", keptParameters));
		}

		sb.Append('.').AppendLine();
		sb.Append("\t\t/// </summary>").AppendLine();
	}

	private static void AppendUnionOverloadRemark(StringBuilder sb, Method method, UnionSlot[] slots)
		=> AppendUnionOverloadRemark(sb, method.Parameters.AsArray(),
			method.Parameters.AsArray().Select(p => p.Name).ToArray(), slots);

	private static void AppendUnionOverloadRemark(StringBuilder sb, MethodParameter[] parameters,
		string[] parameterNames, UnionSlot[] slots)
	{
		List<string> parts = [];
		AddPart(parts, UnionSlot.Union, "an <see cref=\"global::Mockolate.It\" /> matcher or a direct value for {0}");
		AddPart(parts, UnionSlot.Predicate, "a predicate for {0}");
		AddPart(parts, UnionSlot.RawDelegate, "a delegate value for {0}");
		AddPart(parts, UnionSlot.Fixed, "an <see cref=\"global::Mockolate.It\" /> matcher for {0}");
		string accepts = "";
		if (slots.All(s => s == UnionSlot.Union))
		{
			accepts = "This overload accepts an <see cref=\"global::Mockolate.It\" /> matcher or a direct value for every parameter. ";
		}
		else if (parts.Count > 0)
		{
			accepts = $"This overload accepts {string.Join(" and ", parts)}. ";
		}
		string omitted = string.Join(", ", parameterNames
			.Where((_, i) => slots[i] == UnionSlot.Omitted)
			.Select(name => $"<c>{name}</c>"));
		string omission = omitted.Length > 0 ? $"It uses the declared default value for {omitted}. " : "";
		string[] optional = parameterNames
			.Where((_, i) => slots[i] == UnionSlot.Union && parameters[i].HasExplicitDefaultValue)
			.Select(name => $"<paramref name=\"{name.TrimStart('@')}\" />")
			.ToArray();
		bool isEveryUnionSlotOptional = Enumerable.Range(0, slots.Length)
			.All(i => slots[i] != UnionSlot.Union || parameters[i].HasExplicitDefaultValue);
		string nullArgument;
		if (optional.Length == 0)
		{
			nullArgument = "A <see langword=\"null\" /> or <see langword=\"default\" /> argument stands for the default value of the parameter type.";
		}
		else if (isEveryUnionSlotOptional)
		{
			nullArgument = "A <see langword=\"null\" /> or <see langword=\"default\" /> argument stands for the declared default value, as a left-out argument does.";
		}
		else
		{
			nullArgument = $"A <see langword=\"null\" /> or <see langword=\"default\" /> argument stands for the default value of the parameter type, and for the declared default value of {string.Join(", ", optional)}, as a left-out argument does.";
		}
		sb.AppendXmlRemarks($"{accepts}{omission}{nullArgument}");

		void AddPart(List<string> target, UnionSlot slot, string format)
		{
			string[] names = parameterNames
				.Where((_, i) => slots[i] == slot)
				.Select(name => $"<paramref name=\"{name.TrimStart('@')}\" />")
				.ToArray();
			if (names.Length > 0)
			{
				target.Add(string.Format(CultureInfo.InvariantCulture, format, string.Join(", ", names)));
			}
		}
	}

	private static void AppendUnionPriority(StringBuilder sb, Method method, UnionSlot[] slots)
		=> sb.Append("\t\t[global::System.Runtime.CompilerServices.OverloadResolutionPriority(")
			.Append(UnionOverloadPriority(method.Parameters, slots))
			.Append(")]").AppendLine();

	/// <summary>
	///     <c>&lt;TReturn, T1, …&gt;</c> for returning methods, <c>&lt;T1, …&gt;</c> for void methods.
	/// </summary>
	private static void AppendSetupTypeArguments(StringBuilder sb, Method method)
	{
		sb.Append('<');
		bool first = true;
		if (method.ReturnType != Type.Void)
		{
			AppendSetupReturnType(sb, method);
			first = false;
		}

		foreach (MethodParameter parameter in method.Parameters)
		{
			if (!first)
			{
				sb.Append(", ");
			}

			sb.AppendTypeOrWrapper(parameter.Type);
			first = false;
		}

		sb.Append('>');
	}

	private static void AppendUnionParameters(StringBuilder sb, Method method, UnionSlot[] slots, bool isDefinition,
		bool isVerify)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		// Only matcher slots take a `= null` default (it stands for the declared default, as in the classic set): a
		// union slot is left out through an overload of its own, which ranks below the full ones.
		bool[] breaksDefaults = slots.Select(s => s is not (UnionSlot.Fixed or UnionSlot.Omitted)).ToArray();
		bool[] hasTrailingDefault = isDefinition
			? ComputeTrailingDefaults(method.Parameters.AsSpan(), breaksDefaults)
			: new bool[parameters.Length];
		string[] names = parameters.Select(p => p.Name).ToArray();
		string[] expressionNames = parameters.Select(p => UnionExpressionParameterName(method, p)).ToArray();
		bool first = true;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (slots[i] == UnionSlot.Omitted)
			{
				continue;
			}

			if (!first)
			{
				sb.Append(", ");
			}

			first = false;
			AppendUnionSlotParameter(sb, parameters[i], names[i], slots[i], isVerify);
			if (hasTrailingDefault[i])
			{
				sb.Append(" = null");
			}
		}

		AppendUnionExpressionParameters(sb, names, expressionNames, slots, isDefinition);
	}

	private static void AppendUnionSlotParameter(StringBuilder sb, MethodParameter parameter, string name,
		UnionSlot slot, bool isVerify)
	{
		switch (slot)
		{
			case UnionSlot.Union:
				sb.Append("global::Mockolate.ParameterArg<").Append(parameter.ToNullableType()).Append(">? ").Append(name);
				break;
			case UnionSlot.Predicate:
				sb.Append("global::System.Func<").Append(parameter.ToNullableType()).Append(", bool> ").Append(name);
				break;
			case UnionSlot.RawDelegate:
				sb.Append(parameter.ToNullableType()).Append(' ').Append(name);
				break;
			default:
				if (isVerify)
				{
					sb.AppendVerifyParameter(parameter);
				}
				else
				{
					sb.Append(parameter.ToParameter());
				}

				sb.Append(' ').Append(name);
				break;
		}
	}

	/// <summary>
	///     One trailing <see langword="string" /> per predicate slot carrying the caller's argument text; the definition adds the
	///     <c>[CallerArgumentExpression]</c> and the default, the explicit implementation just the parameter.
	/// </summary>
	private static void AppendUnionExpressionParameters(StringBuilder sb, string[] names, string[] expressionNames,
		UnionSlot[] slots, bool isDefinition)
	{
		for (int i = 0; i < names.Length; i++)
		{
			if (slots[i] != UnionSlot.Predicate)
			{
				continue;
			}

			sb.Append(", ");
			if (isDefinition)
			{
				// Parameter names are stored escaped (`@params`); the attribute needs the bare identifier.
				sb.Append("[global::System.Runtime.CompilerServices.CallerArgumentExpression(\"")
					.Append(names[i].TrimStart('@')).Append("\")] ");
			}

			sb.Append("string ").Append(expressionNames[i]);
			if (isDefinition)
			{
				sb.Append(" = \"\"");
			}
		}
	}

	/// <summary>
	///     <c>ParameterArg&lt;T&gt; xArg = …;</c> per union or omitted slot (see <see cref="UnionArgument" />), an
	///     omitted parameter is its declared default value.
	/// </summary>
	private static void AppendUnionArgumentLocals(StringBuilder sb, Method method, UnionSlot[] slots)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		for (int i = 0; i < parameters.Length; i++)
		{
			if (slots[i] is not (UnionSlot.Union or UnionSlot.Omitted))
			{
				continue;
			}

			MethodParameter parameter = parameters[i];
			string type = parameter.ToNullableType();
			sb.Append("\t\t\tglobal::Mockolate.ParameterArg<").Append(type).Append("> ")
				.Append(UnionArgumentLocalName(method, parameter)).Append(" = ");
			if (slots[i] == UnionSlot.Omitted)
			{
				sb.Append("new global::Mockolate.ParameterArg<").Append(type).Append(">((").Append(type).Append(")(")
					.Append(parameter.ExplicitDefaultValue).Append("));").AppendLine();
			}
			else
			{
				sb.Append(parameter.HasExplicitDefaultValue
					? UnionArgument(parameter, parameter.Name)
					: parameter.Name + " ?? default").Append(';').AppendLine();
			}
		}
	}

	/// <summary>
	///     The <c>ParameterArg&lt;T&gt;</c> of a union slot: a <see langword="null" /> argument is the literal
	///     <c>default(T)</c>, but for an optional parameter, a <see langword="null" /> argument, matcher or value stands for
	///     its declared default value, as a left-out argument does.
	/// </summary>
	private static string UnionArgument(MethodParameter parameter, string name)
		=> parameter.HasExplicitDefaultValue
			? $"global::Mockolate.ParameterArg<{parameter.ToNullableType()}>.OrDeclaredDefault({name}, {DeclaredDefaultValue(parameter)})"
			: $"({name} ?? default)";

	private static string UnionLiteralExpression(Method method, MethodParameter parameter, UnionSlot slot)
		=> slot is UnionSlot.Union or UnionSlot.Omitted
			? $"{UnionArgumentLocalName(method, parameter)}.Literal!"
			: parameter.Name;

	private static void AppendUnionMatchExpression(StringBuilder sb, Method method, MethodParameter parameter,
		UnionSlot slot)
	{
		switch (slot)
		{
			case UnionSlot.Union:
			case UnionSlot.Omitted:
				sb.Append(UnionArgumentLocalName(method, parameter)).Append(".ToParameterMatch()");
				break;
			case UnionSlot.Predicate:
				sb.Append("(global::Mockolate.Parameters.IParameterMatch<").Append(parameter.ToTypeOrWrapper())
					.Append(">)global::Mockolate.It.Satisfies<").Append(parameter.ToNullableType()).Append(">(")
					.Append(parameter.Name).Append(", ").Append(UnionExpressionParameterName(method, parameter)).Append(')');
				break;
			case UnionSlot.RawDelegate:
				AppendNamedValueParameter(sb, parameter);
				break;
			default:
				AppendNamedParameter(sb, parameter);
				break;
		}
	}

	private static string UnionExpectationLambda(Method method, UnionSlot[] slots)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		IEnumerable<string> placeholders = parameters.Select((p, i) => slots[i] switch
		{
			UnionSlot.Union or UnionSlot.Omitted => $"{{{UnionArgumentLocalName(method, p)}}}",
			UnionSlot.Predicate => $"{{{UnionExpressionParameterName(method, p)}}}",
			_ => $"{{{p.Name}}}",
		});
		return $"() => $\"{method.Name}({string.Join(", ", placeholders)})\"";
	}

	/// <summary>
	///     The static formatter for the literal branch: it rebuilds the <c>ParameterArg&lt;T&gt;</c> of each union slot
	///     from the literal value, so the text stays the one of <see cref="UnionExpectationLambda" />.
	/// </summary>
	private static string UnionLiteralExpectationLambda(Method method, UnionSlot[] slots)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		IEnumerable<string> placeholders = parameters.Select((p, i) => slots[i] is UnionSlot.Union or UnionSlot.Omitted
			? $"{{(new global::Mockolate.ParameterArg<{p.ToNullableType()}>({p.Name}))}}"
			: $"{{{p.Name}}}");
		return
			$"static ({string.Join(", ", parameters.Select(p => p.Name))}) => $\"{method.Name}({string.Join(", ", placeholders)})\"";
	}

	/// <summary>
	///     The <c>TState</c> type, its value and the static formatter for the typed branch: the union arguments,
	///     predicate expressions and raw delegates the message prints, as one value or a value tuple.
	/// </summary>
	private static (string Type, string Value, string Expectation) UnionExpectationState(Method method,
		UnionSlot[] slots)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		string[] types = parameters.Select((p, i) => slots[i] switch
		{
			UnionSlot.Union or UnionSlot.Omitted => $"global::Mockolate.ParameterArg<{p.ToNullableType()}>",
			UnionSlot.Predicate => "string",
			_ => p.ToNullableType(),
		}).ToArray();
		string[] values = parameters.Select((p, i) => slots[i] switch
		{
			UnionSlot.Union or UnionSlot.Omitted => UnionArgumentLocalName(method, p),
			UnionSlot.Predicate => UnionExpressionParameterName(method, p),
			_ => p.Name,
		}).ToArray();
		if (parameters.Length == 1)
		{
			return (types[0], values[0], $"static state => $\"{method.Name}({{state}})\"");
		}

		string placeholders = string.Join(", ", parameters.Select((_, i) => FormattableString.Invariant($"{{state.Item{i + 1}}}")));
		return ($"({string.Join(", ", types)})", $"({string.Join(", ", values)})",
			$"static state => $\"{method.Name}({placeholders})\"");
	}

	private static string UnionLiteralCondition(Method method, UnionSlot[] slots)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		return string.Join(" && ", parameters
			.Where((_, i) => slots[i] == UnionSlot.Union)
			.Select(p => $"{UnionArgumentLocalName(method, p)}.IsLiteral"));
	}

	private static void AppendUnionMethodSetupDefinition(StringBuilder sb, Class @class, Method method,
		UnionSlot[] slots, string? methodNameOverride = null)
	{
		AppendUnionSummary(sb, @class, method, slots, methodNameOverride, isVerify: false);
		AppendUnionOverloadRemark(sb, method, slots);
		AppendUnionPriority(sb, method, slots);
		sb.Append(method.ReturnType != Type.Void
			? "\t\tglobal::Mockolate.Setup.IReturnMethodSetupParameterIgnorer"
			: "\t\tglobal::Mockolate.Setup.IVoidMethodSetupParameterIgnorer");
		AppendSetupTypeArguments(sb, method);
		sb.Append(' ').Append(methodNameOverride ?? method.Name).Append('(');
		AppendUnionParameters(sb, method, slots, isDefinition: true, isVerify: false);
		sb.Append(");").AppendLine();
		sb.AppendLine();
	}

#pragma warning disable S107 // Methods should not have too many parameters
	private static void AppendUnionMethodSetupImplementation(StringBuilder sb, Method method, string mockRegistryName,
		string setupName, MemberIdTable memberIds, string memberIdPrefix, UnionSlot[] slots,
		string? methodNameOverride = null, string? scopeExpression = null)
#pragma warning restore S107
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		bool isVoid = method.ReturnType == Type.Void;
		string scopePrefix = scopeExpression is null ? "" : scopeExpression + ", ";
		string ignorerType = isVoid
			? "global::Mockolate.Setup.IVoidMethodSetupParameterIgnorer"
			: "global::Mockolate.Setup.IReturnMethodSetupParameterIgnorer";
		StringBuilder typeArguments = new();
		AppendSetupTypeArguments(typeArguments, method);
		string setupType = (isVoid ? "global::Mockolate.Setup.VoidMethodSetup" : "global::Mockolate.Setup.ReturnMethodSetup") +
		                   typeArguments;

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\t").Append(ignorerType).Append(typeArguments).Append(" global::Mockolate.Mock.").Append(setupName)
			.Append('.').Append(methodNameOverride ?? method.Name).Append('(');
		AppendUnionParameters(sb, method, slots, isDefinition: false, isVerify: false);
		sb.Append(')').AppendLine();
		sb.AppendLine("\t\t{");
		AppendUnionArgumentLocals(sb, method, slots);

		string methodSetupVar = Helpers.GetUniqueLocalVariableName("methodSetup", method.Parameters);
		string memberIdRef = memberIdPrefix + memberIds.GetMethodIdentifier(method);
		// Same fast path as the classic all-values overload: when every argument turns out to be a literal value the
		// setup stores the values directly (WithLiteralValues, arity 1..4) instead of allocating one matcher per slot.
		bool literalEligible = parameters.Length <= MaxExplicitParameters &&
		                       slots.All(s => s is UnionSlot.Union or UnionSlot.RawDelegate or UnionSlot.Omitted);
		string literalCondition = literalEligible ? UnionLiteralCondition(method, slots) : "";
		if (literalEligible && literalCondition.Length > 0)
		{
			sb.Append("\t\t\t").Append(setupType).Append(' ').Append(methodSetupVar).Append(';').AppendLine();
			sb.Append("\t\t\tif (").Append(literalCondition).Append(')').AppendLine();
			sb.AppendLine("\t\t\t{");
			sb.Append("\t\t\t\t").Append(methodSetupVar).Append(" = new ").Append(setupType);
			AppendLiteralSetup(sb);
			sb.AppendLine("\t\t\t}");
			sb.AppendLine("\t\t\telse");
			sb.AppendLine("\t\t\t{");
			sb.Append("\t\t\t\t").Append(methodSetupVar).Append(" = new ").Append(setupType);
			AppendCollectionSetup(sb);
			sb.AppendLine("\t\t\t}");
		}
		else
		{
			sb.Append("\t\t\tvar ").Append(methodSetupVar).Append(" = new ").Append(setupType);
			if (literalEligible)
			{
				AppendLiteralSetup(sb);
			}
			else
			{
				AppendCollectionSetup(sb);
			}
		}

		sb.Append("\t\t\tthis.").Append(mockRegistryName).Append(".SetupMethod(").Append(memberIdRef).Append(", ")
			.Append(scopePrefix).Append(methodSetupVar).Append(");").AppendLine();
		sb.Append("\t\t\treturn (").Append(ignorerType).Append(typeArguments).Append(')').Append(methodSetupVar)
			.Append(';').AppendLine();
		sb.AppendLine("\t\t}");
		sb.AppendLine();

		void AppendLiteralSetup(StringBuilder target)
		{
			target.Append(".WithLiteralValues(this.").Append(mockRegistryName).Append(", ")
				.Append(method.GetUniqueNameString());
			for (int i = 0; i < parameters.Length; i++)
			{
				target.Append(", ").Append(UnionLiteralExpression(method, parameters[i], slots[i]));
			}

			target.Append(");").AppendLine();
		}

		void AppendCollectionSetup(StringBuilder target)
		{
			target.Append(".WithParameterCollection(this.").Append(mockRegistryName).Append(", ")
				.Append(method.GetUniqueNameString());
			for (int i = 0; i < parameters.Length; i++)
			{
				target.Append(", ");
				AppendUnionMatchExpression(target, method, parameters[i], slots[i]);
			}

			target.Append(");").AppendLine();
		}
	}

	private static void AppendUnionMethodVerifyDefinition(StringBuilder sb, Class @class, Method method,
		string verifyName, UnionSlot[] slots, string? methodNameOverride = null)
	{
		AppendUnionSummary(sb, @class, method, slots, methodNameOverride, isVerify: true);
		AppendUnionOverloadRemark(sb, method, slots);
		AppendUnionPriority(sb, method, slots);
		sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(verifyName)
			.Append(">.IgnoreParameters ").Append(methodNameOverride ?? method.Name).Append('(');
		AppendUnionParameters(sb, method, slots, isDefinition: true, isVerify: true);
		sb.Append(");").AppendLine();
		sb.AppendLine();
	}

#pragma warning disable S107 // Methods should not have too many parameters
	private static void AppendUnionMethodVerifyImplementation(StringBuilder sb, Method method,
		string mockRegistryName, string verifyName, MemberIdTable memberIds, string memberIdPrefix,
		bool useTypedRecords, UnionSlot[] slots, string? methodNameOverride = null)
#pragma warning restore S107
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		bool useTypedRecordsForMethod = useTypedRecords && IsTypedRecordingEligibleMethod(method);
		string methodMemberId = useTypedRecordsForMethod
			? memberIdPrefix + memberIds.GetMethodIdentifier(method)
			: "-1";
		string typeArguments = string.Join(", ", parameters.Select(p => p.ToTypeOrWrapper()));

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(verifyName).Append(">.IgnoreParameters ")
			.Append(verifyName).Append('.').Append(methodNameOverride ?? method.Name).Append('(');
		AppendUnionParameters(sb, method, slots, isDefinition: false, isVerify: true);
		sb.Append(')').AppendLine();
		sb.AppendLine("\t\t{");
		AppendUnionArgumentLocals(sb, method, slots);

		// Mirrors the classic verify paths: literal values go through the allocation-free VerifyMethod overload,
		// matchers through the typed overload when the member is recorded typed, everything else through the
		// MethodInvocation predicate.
		bool noFixedSlots = slots.All(s => s != UnionSlot.Fixed);
		bool literalEligible = parameters.Length <= MaxExplicitParameters && noFixedSlots &&
		                       slots.All(s => s is UnionSlot.Union or UnionSlot.RawDelegate or UnionSlot.Omitted);
		bool typedEligible = useTypedRecordsForMethod && parameters.Length <= MaxExplicitParameters && noFixedSlots;
		if (literalEligible)
		{
			string literalCondition = UnionLiteralCondition(method, slots);
			string indent = "\t\t\t";
			if (literalCondition.Length > 0)
			{
				sb.Append("\t\t\tif (").Append(literalCondition).Append(')').AppendLine();
				sb.AppendLine("\t\t\t{");
				indent = "\t\t\t\t";
			}

			sb.Append(indent).Append("return this.").Append(mockRegistryName).Append(".VerifyMethod<").Append(verifyName)
				.Append(", ").Append(typeArguments).Append(">(this, ").Append(methodMemberId).Append(", ")
				.Append(method.GetUniqueNameString());
			for (int i = 0; i < parameters.Length; i++)
			{
				sb.Append(", ").Append(UnionLiteralExpression(method, parameters[i], slots[i]));
			}

			sb.Append(", ").Append(UnionLiteralExpectationLambda(method, slots)).Append(");").AppendLine();
			if (literalCondition.Length == 0)
			{
				sb.AppendLine("\t\t}");
				sb.AppendLine();
				return;
			}

			sb.AppendLine("\t\t\t}");
		}

		if (typedEligible)
		{
			(string stateType, string stateValue, string stateExpectation) = UnionExpectationState(method, slots);
			sb.Append("\t\t\treturn this.").Append(mockRegistryName).Append(".VerifyMethod<").Append(verifyName)
				.Append(", ").Append(typeArguments).Append(", ").Append(stateType).Append(">(this, ")
				.Append(methodMemberId).Append(", ").Append(method.GetUniqueNameString());
			for (int i = 0; i < parameters.Length; i++)
			{
				sb.Append(", ");
				AppendUnionMatchExpression(sb, method, parameters[i], slots[i]);
			}

			sb.Append(", ").Append(stateValue).Append(", ").Append(stateExpectation).Append(");").AppendLine();
		}
		else
		{
			for (int i = 0; i < parameters.Length; i++)
			{
				if (slots[i] is not (UnionSlot.Union or UnionSlot.Predicate or UnionSlot.Omitted))
				{
					continue;
				}

				sb.Append("\t\t\tglobal::Mockolate.Parameters.IParameterMatch<").Append(parameters[i].ToTypeOrWrapper())
					.Append("> ").Append(UnionMatchLocalName(method, parameters[i])).Append(" = ");
				AppendUnionMatchExpression(sb, method, parameters[i], slots[i]);
				sb.Append(';').AppendLine();
			}

			string invocation = Helpers.GetUniqueLocalVariableName("__i", method.Parameters);
			sb.Append("\t\t\treturn this.").Append(mockRegistryName).Append(".VerifyMethod<").Append(verifyName)
				.Append(", global::Mockolate.Interactions.MethodInvocation<").Append(typeArguments).Append(">>(this, ")
				.Append(methodMemberId).Append(", ").Append(method.GetUniqueNameString()).Append(", ").Append(invocation)
				.Append(" => ");
			for (int i = 0; i < parameters.Length; i++)
			{
				if (i > 0)
				{
					sb.Append(" && ");
				}

				sb.AppendLine().Append("\t\t\t\t");
				MethodParameter parameter = parameters[i];
				string type = parameter.ToTypeOrWrapper();
				string invocationValue = FormattableString.Invariant($"{invocation}.Parameter{i + 1}");
				switch (slots[i])
				{
					case UnionSlot.Union:
					case UnionSlot.Predicate:
					case UnionSlot.Omitted:
						sb.Append('(').Append(UnionMatchLocalName(method, parameter)).Append(".Matches(")
							.Append(invocationValue).Append("))");
						break;
					case UnionSlot.RawDelegate:
						sb.Append("(global::System.Collections.Generic.EqualityComparer<").Append(type)
							.Append(">.Default.Equals(").Append(parameter.Name).Append(", ").Append(invocationValue).Append("))");
						break;
					default:
						AppendSlowVerifyMatcherCondition(sb, parameter, invocationValue);
						break;
				}
			}

			sb.Append(", ").Append(UnionExpectationLambda(method, slots)).Append(");").AppendLine();
		}

		sb.AppendLine("\t\t}");
		sb.AppendLine();
	}

	private static string UnionMatchLocalName(Method method, MethodParameter parameter)
		=> CreateUniqueParameterName(method.Parameters, $"{parameter.Name}Match");

	#region Indexers

	/// <summary>
	///     Whether the indexer gets the union-mode key overloads. Only an indexer that is the sole one of its key count
	///     qualifies (<paramref name="hasUniqueKeyCount" />, see <see cref="HasUniqueIndexerKeyCount" />): two same-arity
	///     indexers with convertible key types (<c>this[int]</c>/<c>this[long]</c>) would make <c>Setup[5]</c> ambiguous
	///     because a union conversion loses to the numeric conversion, while indexers of different arity never compete.
	///     Ref-struct keys have no value overloads at all and a <see langword="params" /> key cannot survive inside a union type.
	/// </summary>
	private static bool UseUnionIndexer(Property indexer, bool hasUniqueKeyCount, bool useUnionOverloads)
		=> useUnionOverloads &&
		   hasUniqueKeyCount &&
		   indexer.IndexerParameters is { } parameters &&
		   !parameters.Any(p => p.NeedsRefStructPipeline() || p.IsParams) &&
		   parameters.Any(p => p.CanUseNullableParameterOverload());

	/// <inheritdoc cref="UseUnionIndexer(Property, bool, bool)" />
	/// <remarks>
	///     Checks the cheap conditions first so the <see cref="HasUniqueIndexerKeyCount" /> scan never runs when
	///     union mode is off.
	/// </remarks>
	private static bool UseUnionIndexer(Class @class, Property indexer, bool useUnionOverloads)
		=> UseUnionIndexer(indexer, hasUniqueKeyCount: true, useUnionOverloads) &&
		   HasUniqueIndexerKeyCount(@class, indexer);

	private static bool HasUniqueIndexerKeyCount(Class @class, Property indexer)
	{
		int keyCount = indexer.IndexerParameters!.Value.Count;
		return @class.AllProperties().Where(p =>
			p.IsIndexer && p.ExplicitImplementation is null && p.MemberType == indexer.MemberType &&
			p.IndexerParameters?.Count == keyCount).Take(2).Count() == 1;
	}

	/// <summary>
	///     The slot assignments of the union-mode indexer overloads, repeated like the method ones for every count of
	///     left-out trailing keys from <paramref name="firstOmittable" /> on (see <see cref="FirstOmittableIndexerKey" />).
	/// </summary>
	private static IEnumerable<UnionSlot[]> GenerateUnionIndexerSlotCombinations(Property indexer, int firstOmittable)
	{
		MethodParameter[] all = indexer.IndexerParameters!.Value.AsArray();
		for (int keptCount = all.Length; keptCount >= firstOmittable; keptCount--)
		{
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(all, keptCount))
			{
				yield return slots;
			}
		}
	}

	// Indexers have no IParameters overload, so the all-union indexer simply takes the top priority the classic
	// all-matcher indexer has; combinations with predicates rank by their union/fixed slot count, and those with
	// omitted keys rank below every full overload, as for methods.
	private static string UnionIndexerPriority(UnionSlot[] slots)
	{
		int unionCount = slots.Count(s => s is UnionSlot.Union or UnionSlot.Fixed);
		int omittedCount = slots.Count(s => s == UnionSlot.Omitted);
		if (omittedCount > 0)
		{
			return (unionCount - (slots.Length + 1) * omittedCount).ToString(CultureInfo.InvariantCulture);
		}

		return unionCount == slots.Length ? "int.MaxValue" : unionCount.ToString(CultureInfo.InvariantCulture);
	}

	private static string[] UnionIndexerSetupNames(Property indexer)
		=> Enumerable.Range(1, indexer.IndexerParameters!.Value.Count).Select(i => FormattableString.Invariant($"parameter{i}")).ToArray();

	private static string[] UnionIndexerVerifyNames(Property indexer)
		=> indexer.IndexerParameters!.Value.AsArray().Select(p => p.Name).ToArray();

	private static string[] UnionIndexerExpressionNames(Property indexer, string[] names)
		=> names.Select(name => CreateUniqueParameterName(indexer.IndexerParameters!.Value, $"{name}Expression"))
			.ToArray();

	private static void AppendUnionIndexerParameters(StringBuilder sb, Property indexer, string[] names,
		string[] expressionNames, UnionSlot[] slots, bool isDefinition, bool isVerify)
	{
		MethodParameter[] parameters = indexer.IndexerParameters!.Value.AsArray();
		for (int i = 0; i < parameters.Length; i++)
		{
			if (slots[i] == UnionSlot.Omitted)
			{
				continue;
			}

			if (i > 0)
			{
				sb.Append(", ");
			}

			AppendUnionSlotParameter(sb, parameters[i], names[i], slots[i], isVerify);
		}

		AppendUnionExpressionParameters(sb, names, expressionNames, slots, isDefinition);
	}

	/// <summary>
	///     The <c>IParameterMatch&lt;T&gt;</c> for one indexer key. Indexers have no literal fast path, so a union slot
	///     always goes through <c>ToParameterMatch()</c>; a <see langword="null" /> key is as in <see cref="UnionArgument" />.
	/// </summary>
	private static void AppendUnionIndexerKeyMatch(StringBuilder sb, MethodParameter parameter, string name,
		string expressionName, UnionSlot slot)
	{
		switch (slot)
		{
			case UnionSlot.Union:
				sb.Append(UnionArgument(parameter, name)).Append(".ToParameterMatch()");
				break;
			case UnionSlot.Omitted:
				sb.Append(UnionOmittedIndexerKey(parameter)).Append(".ToParameterMatch()");
				break;
			case UnionSlot.Predicate:
				sb.Append("(global::Mockolate.Parameters.IParameterMatch<").Append(parameter.ToTypeOrWrapper())
					.Append(">)global::Mockolate.It.Satisfies<").Append(parameter.ToNullableType()).Append(">(")
					.Append(name).Append(", ").Append(expressionName).Append(')');
				break;
			case UnionSlot.RawDelegate:
				AppendNamedValueParameter(sb, parameter, name);
				break;
			default:
				sb.Append("global::Mockolate.CovariantParameterAdapter<").Append(parameter.ToTypeOrWrapper()).Append(">.Wrap(")
					.Append(name).Append(')');
				break;
		}
	}

	private static string UnionOmittedIndexerKey(MethodParameter parameter)
		=> $"new global::Mockolate.ParameterArg<{parameter.ToNullableType()}>({DeclaredDefaultValue(parameter)})";

	private static void AppendUnionIndexerSetupDefinition(StringBuilder sb, Property indexer, UnionSlot[] slots)
	{
		string[] names = UnionIndexerSetupNames(indexer);
		sb.AppendXmlSummary(
			$"Setup for the {indexer.Type.Fullname.EscapeForXmlDoc()} indexer {indexer.XmlDocReference}");
		AppendUnionOverloadRemark(sb, indexer.IndexerParameters!.Value.AsArray(), names, slots);
		sb.Append("\t\t[global::System.Runtime.CompilerServices.OverloadResolutionPriority(")
			.Append(UnionIndexerPriority(slots)).Append(")]").AppendLine();
		sb.Append("\t\t").Append(GetIndexerSetupType(indexer)).AppendTypeOrWrapper(indexer.Type);
		foreach (MethodParameter parameter in indexer.IndexerParameters!)
		{
			sb.Append(", ").AppendTypeOrWrapper(parameter.Type);
		}

		sb.Append("> this[");
		AppendUnionIndexerParameters(sb, indexer, names, UnionIndexerExpressionNames(indexer, names), slots,
			isDefinition: true, isVerify: false);
		sb.Append("] { get; }").AppendLine();
		sb.AppendLine();
	}

#pragma warning disable S107 // Methods should not have too many parameters
	private static void AppendUnionIndexerSetupImplementation(StringBuilder sb, Property indexer,
		string mockRegistryName, string setupName, MemberIdTable memberIds, string memberIdPrefix,
		UnionSlot[] slots, string? scopeExpression = null)
#pragma warning restore S107
	{
		MethodParameter[] parameters = indexer.IndexerParameters!.Value.AsArray();
		string[] names = UnionIndexerSetupNames(indexer);
		string[] expressionNames = UnionIndexerExpressionNames(indexer, names);
		string scopePrefix = scopeExpression is null ? "" : scopeExpression + ", ";
		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append(
				"\t\t[global::System.Diagnostics.DebuggerBrowsable(global::System.Diagnostics.DebuggerBrowsableState.Never)]")
			.AppendLine();
		sb.Append("\t\t").Append(GetIndexerSetupType(indexer)).AppendTypeOrWrapper(indexer.Type);
		foreach (MethodParameter parameter in parameters)
		{
			sb.Append(", ").AppendTypeOrWrapper(parameter.Type);
		}

		sb.Append("> global::Mockolate.Mock.").Append(setupName).Append(".this[");
		AppendUnionIndexerParameters(sb, indexer, names, expressionNames, slots, isDefinition: false,
			isVerify: false);
		sb.Append(']').AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tget").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tvar indexerSetup = new global::Mockolate.Setup.IndexerSetup<")
			.AppendTypeOrWrapper(indexer.Type);
		foreach (MethodParameter parameter in parameters)
		{
			sb.Append(", ").AppendTypeOrWrapper(parameter.Type);
		}

		sb.Append(">(").Append(mockRegistryName);
		for (int i = 0; i < parameters.Length; i++)
		{
			sb.Append(", ");
			AppendUnionIndexerKeyMatch(sb, parameters[i], names[i], expressionNames[i], slots[i]);
		}

		sb.Append(");").AppendLine();
		sb.Append("\t\t\t\tthis.").Append(mockRegistryName).Append(".SetupIndexer(")
			.Append(memberIdPrefix).Append(memberIds.GetIndexerGetIdentifier(indexer)).Append(", ")
			.Append(scopePrefix).Append("indexerSetup);").AppendLine();
		sb.Append("\t\t\t\treturn indexerSetup;").AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();
	}

	private static void AppendUnionIndexerVerifyDefinition(StringBuilder sb, Property indexer, string verifyName,
		UnionSlot[] slots)
	{
		string[] names = UnionIndexerVerifyNames(indexer);
		sb.AppendXmlSummary(
			$"Verify interactions with the {indexer.Type.Fullname.EscapeForXmlDoc()} indexer {indexer.XmlDocReference}.");
		AppendUnionOverloadRemark(sb, indexer.IndexerParameters!.Value.AsArray(), names, slots);
		sb.Append("\t\t[global::System.Runtime.CompilerServices.OverloadResolutionPriority(")
			.Append(UnionIndexerPriority(slots)).Append(")]").AppendLine();
		sb.Append("\t\t");
		AppendIndexerVerifyType(sb, indexer, verifyName);
		sb.Append(" this[");
		AppendUnionIndexerParameters(sb, indexer, names, UnionIndexerExpressionNames(indexer, names), slots,
			isDefinition: true, isVerify: true);
		sb.Append("] { get; }").AppendLine();
		sb.AppendLine();
	}

#pragma warning disable S107 // Methods should not have too many parameters
	private static void AppendUnionIndexerVerifyImplementation(StringBuilder sb, Property indexer,
		string mockRegistryName, string verifyName, MemberIdTable memberIds, string memberIdPrefix,
		bool useTypedRecords, UnionSlot[] slots)
#pragma warning restore S107
	{
		MethodParameter[] parameters = indexer.IndexerParameters!.Value.AsArray();
		string[] names = UnionIndexerVerifyNames(indexer);
		string[] expressionNames = UnionIndexerExpressionNames(indexer, names);
		bool useTypedRecordsForIndexer = useTypedRecords && IsTypedRecordingEligibleIndexer(indexer);
		string indexerGetMemberId = useTypedRecordsForIndexer
			? memberIdPrefix + memberIds.GetIndexerGetIdentifier(indexer)
			: "-1";
		string indexerSetMemberId = useTypedRecordsForIndexer
			? memberIdPrefix + memberIds.GetIndexerSetIdentifier(indexer)
			: "-1";
		PropertyAccessors interceptedAccessors = GetInterceptedAccessors(indexer);

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append(
				"\t\t[global::System.Diagnostics.DebuggerBrowsable(global::System.Diagnostics.DebuggerBrowsableState.Never)]")
			.AppendLine();
		sb.Append("\t\t");
		AppendIndexerVerifyType(sb, indexer, verifyName);
		sb.Append(' ').Append(verifyName).Append(".this[");
		AppendUnionIndexerParameters(sb, indexer, names, expressionNames, slots, isDefinition: false,
			isVerify: true);
		sb.Append(']').AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tget").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		if (parameters.Length <= MaxExplicitParameters)
		{
			// Typed path: one IParameterMatch<T> per key, exactly like the classic matcher indexer.
			string typedVerifyType = interceptedAccessors switch
			{
				PropertyAccessors.GetOnly => "VerificationIndexerGetterResult",
				PropertyAccessors.SetOnly => "VerificationIndexerSetterResult",
				_ => "VerificationIndexerResult",
			};
			string verifyMemberIds = interceptedAccessors switch
			{
				PropertyAccessors.GetOnly => indexerGetMemberId,
				PropertyAccessors.SetOnly => indexerSetMemberId,
				_ => $"{indexerGetMemberId}, {indexerSetMemberId}",
			};
			sb.Append("\t\t\t\treturn new global::Mockolate.Verify.").Append(typedVerifyType).Append('<')
				.Append(verifyName);
			foreach (MethodParameter parameter in parameters)
			{
				sb.Append(", ").AppendTypeOrWrapper(parameter.Type);
			}

			if (interceptedAccessors != PropertyAccessors.GetOnly)
			{
				sb.Append(", ").AppendTypeOrWrapper(indexer.Type);
			}

			sb.Append(">(this, this.").Append(mockRegistryName)
				.Append(", ").Append(verifyMemberIds).Append(',').AppendLine();
			for (int i = 0; i < parameters.Length; i++)
			{
				sb.Append("\t\t\t\t\t");
				AppendUnionIndexerKeyMatch(sb, parameters[i], names[i], expressionNames[i], slots[i]);
				sb.Append(',').AppendLine();
			}
		}
		else
		{
			// Hoist the key matchers out of the per-interaction lambdas, like the method slow path.
			string[] matchNames = names
				.Select(n => CreateUniqueParameterName(indexer.IndexerParameters!.Value, $"{n}Match"))
				.ToArray();
			for (int i = 0; i < parameters.Length; i++)
			{
				sb.Append("\t\t\t\tglobal::Mockolate.Parameters.IParameterMatch<")
					.Append(parameters[i].ToTypeOrWrapper()).Append("> ").Append(matchNames[i]).Append(" = ");
				AppendUnionIndexerKeyMatch(sb, parameters[i], names[i], expressionNames[i], slots[i]);
				sb.Append(';').AppendLine();
			}

			switch (interceptedAccessors)
			{
				case PropertyAccessors.GetOnly:
					sb.Append("\t\t\t\treturn new global::Mockolate.Verify.VerificationIndexerGetterResult<")
						.Append(verifyName);
					foreach (MethodParameter parameter in parameters)
					{
						sb.Append(", ").AppendTypeOrWrapper(parameter.Type);
					}

					sb.Append(">(this, this.").Append(mockRegistryName)
						.Append(", ").Append(indexerGetMemberId).Append(',').AppendLine();
					break;
				case PropertyAccessors.SetOnly:
					sb.Append("\t\t\t\treturn new global::Mockolate.Verify.VerificationIndexerSetterResult<")
						.Append(verifyName);
					foreach (MethodParameter parameter in parameters)
					{
						sb.Append(", ").AppendTypeOrWrapper(parameter.Type);
					}

					sb.Append(", ").AppendTypeOrWrapper(indexer.Type).Append(">(this, this.").Append(mockRegistryName)
						.Append(", ").Append(indexerSetMemberId).Append(',').AppendLine();
					break;
				default:
					sb.Append("\t\t\t\treturn new global::Mockolate.Verify.VerificationIndexerResult<").Append(verifyName)
						.Append(", ").AppendTypeOrWrapper(indexer.Type).Append(">(this, this.").Append(mockRegistryName)
						.Append(", ").Append(indexerGetMemberId).Append(", ").Append(indexerSetMemberId).Append(',').AppendLine();
					break;
			}

			if (interceptedAccessors != PropertyAccessors.SetOnly)
			{
				sb.Append("\t\t\t\t\tinteraction => interaction is global::Mockolate.Interactions.IndexerGetterAccess<")
					.Append(string.Join(", ", parameters.Select(p => p.ToTypeOrWrapper()))).Append("> g");
				AppendUnionIndexerKeyMatches(sb, matchNames, "g");
				sb.Append(',').AppendLine();
			}

			if (interceptedAccessors != PropertyAccessors.GetOnly)
			{
				sb.Append(
					"\t\t\t\t\t(interaction, value) => interaction is global::Mockolate.Interactions.IndexerSetterAccess<");
				foreach (MethodParameter parameter in parameters)
				{
					sb.AppendTypeOrWrapper(parameter.Type).Append(", ");
				}

				sb.AppendTypeOrWrapper(indexer.Type).Append("> s");
				AppendUnionIndexerKeyMatches(sb, matchNames, "s");
				sb.Append(" && value.Matches(s.TypedValue),").AppendLine();
			}
		}

		sb.Append("\t\t\t\t\t() => global::System.String.Format(\"[")
			.Append(string.Join(", ", Enumerable.Range(0, parameters.Length).Select(k => FormattableString.Invariant($"{{{k}}}"))))
			.Append("]\"");
		for (int i = 0; i < parameters.Length; i++)
		{
			sb.Append(", ");
			switch (slots[i])
			{
				case UnionSlot.Union:
					sb.Append("(object?)").Append(UnionArgument(parameters[i], names[i]));
					break;
				case UnionSlot.Predicate:
					sb.Append("(object?)").Append(expressionNames[i]);
					break;
				case UnionSlot.Omitted:
					sb.Append("(object?)").Append(UnionOmittedIndexerKey(parameters[i]));
					break;
				default:
					sb.Append("(object?)").Append(names[i]).Append(" ?? \"null\"");
					break;
			}
		}

		sb.Append("));").AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();
	}

	private static void AppendUnionIndexerKeyMatches(StringBuilder sb, string[] matchNames, string interactionVar)
	{
		for (int i = 0; i < matchNames.Length; i++)
		{
			sb.Append(" && ").Append(matchNames[i])
				.Append(".Matches(").Append(interactionVar).Append(".Parameter").Append(i + 1).Append(')');
		}
	}

	#endregion Indexers
}

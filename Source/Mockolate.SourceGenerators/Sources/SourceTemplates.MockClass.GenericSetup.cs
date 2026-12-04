using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Entities;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     The generic methods on <c>SetupGeneric</c>/<c>VerifyGeneric</c> (or, for <see cref="MemberType.Protected" />,
	///     on <c>SetupProtectedGeneric</c>/<c>VerifyProtectedGeneric</c>), with the types of their parameters there:
	///     <see langword="object" /> for a parameter that depends on a type argument, its own type otherwise.
	/// </summary>
	/// <remarks>
	///     Overloads whose counterparts share a signature, setup name and parameter names are offered once, as one setup
	///     matches the calls of all of them (e.g. both generic <c>Send</c> overloads of MediatR's <c>ISender</c>). Other
	///     methods whose counterparts would share a signature are left out, as their setups could not be told apart, and
	///     so are methods that an adapter intercepts, as their calls never reach the setups.
	/// </remarks>
	private static List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> GetGenericFacadeMethods(Class @class,
		MemberType memberType)
	{
		Method[] genericMethods = @class.AllMethods().Where(method => method.GenericParameters is not null).ToArray();
		return genericMethods
			.Where(method => method.MemberType == memberType && method.ExplicitImplementation is null &&
			                 !method.SharesSurfaceOfOverload &&
			                 HasGenericFacadeShape(method) &&
			                 FindAdapterMember(@class, method) is not { Member.Kind: MockAdapterMemberKind.Intercepted, })
			.GroupBy(GetGenericFacadeSignature)
			.Where(group => group.Select(method => GetGenericSetupName(method) + GetGenericParameterNames(method))
				.Distinct().Take(2).Count() == 1)
			.Select(group => group.ToArray())
			.Select(overloads => (overloads[0], GetGenericFacadeParameterTypes(overloads), overloads,
				GetGenericIsCallOf(overloads, genericMethods)))
			.ToList();
	}

	/// <summary>
	///     The expression that recognizes the calls of the <paramref name="overloads" /> by the types of their
	///     parameters, or <see langword="null" /> when their name and their numbers of type parameters and parameters already do.
	/// </summary>
	/// <remarks>
	///     A call is recorded with the name of the method, its type arguments and the types of its parameters. Another
	///     method of that name with as many type parameters and parameters is therefore told apart by a parameter type:
	///     the type itself when it does not depend on a type argument, the type argument when it is a type parameter.
	///     Any other type that depends on a type argument, e.g. <c>List&lt;T&gt;</c>, is not checked.
	/// </remarks>
	private static string GetGenericIsCallOf(Method[] overloads, Method[] genericMethods)
	{
		Method method = overloads[0];
		string setupName = GetGenericSetupName(method);
		if (!genericMethods.Any(other => !overloads.Contains(other) && other.Parameters.Count == method.Parameters.Count &&
		                                 string.Equals(GetGenericSetupName(other), setupName, StringComparison.Ordinal)))
		{
			return "null";
		}

		string invocation = Helpers.GetUniqueLocalVariableName("invocation", method.Parameters);
		List<string> alternatives = [];
		foreach (Method overload in overloads)
		{
			if (GetGenericOverloadRecognition(overload, invocation) is not { } recognition)
			{
				return "null";
			}

			alternatives.Add(recognition);
		}

		return $"static {invocation} => {string.Join(" || ", alternatives.Select(alternative => $"({alternative})"))}";
	}

	/// <summary>
	///     The condition that a recorded call in the variable <paramref name="invocation" /> is a call of the
	///     <paramref name="overload" />, by the types of its parameters, or <see langword="null" /> when no parameter
	///     tells, see <see cref="GetGenericIsCallOf" />.
	/// </summary>
	private static string? GetGenericOverloadRecognition(Method overload, string invocation)
	{
		List<string> checks = GetGenericOverloadChecks(overload,
			(index, type) => FormattableString.Invariant($"{invocation}.GetParameterTypeAt({index}) == typeof({type.IdentityName})"),
			(index, typeArgumentIndex, isNullable) => FormattableString.Invariant(
				$"global::Mockolate.Internals.GenericMethodInvocations.IsTypeArgument({invocation}, {index}, {typeArgumentIndex}{(isNullable ? ", true" : "")})"));
		return checks.Count == 0 ? null : string.Join(" && ", checks);
	}

	/// <summary>
	///     The condition that a call of the <paramref name="method" /> would be recognized as a call of the
	///     <paramref name="overload" /> once recorded, see <see cref="GetGenericOverloadRecognition" />, in the body of the
	///     <paramref name="method" />: <c>"true"</c>, <c>"false"</c> or an expression of its type parameters, or
	///     <see langword="null" /> when no parameter of the <paramref name="overload" /> tells.
	/// </summary>
	private static string? GetGenericOverloadRecognitionInBody(Method overload, Method method)
	{
		MethodParameter[] parameters = method.Parameters.AsArray();
		GenericParameter[] typeParameters = method.GenericParameters!.Value.AsArray();
		bool isFalse = false;
		List<string> checks = GetGenericOverloadChecks(overload,
			(index, type) =>
			{
				Entities.Type parameterType = parameters[index].Type;
				if (!method.UsesTypeParameter(parameterType))
				{
					isFalse |= !string.Equals(parameterType.IdentityName, type.IdentityName, StringComparison.Ordinal);
					return "";
				}

				return $"typeof({parameterType.IdentityName}) == typeof({type.IdentityName})";
			},
			(index, typeArgumentIndex, isNullable) =>
			{
				string parameterType = $"typeof({parameters[index].Type.IdentityName})";
				string typeArgument = $"typeof({typeParameters[typeArgumentIndex].Name})";
				return isNullable
					? $"global::System.Nullable.GetUnderlyingType({parameterType}) == {typeArgument}"
					: $"{parameterType} == {typeArgument}";
			});
		if (checks.Count == 0)
		{
			return null;
		}

		if (isFalse)
		{
			return "false";
		}

		checks.RemoveAll(check => check.Length == 0);
		return checks.Count == 0 ? "true" : string.Join(" && ", checks);
	}

	/// <summary>
	///     The checks that recognize a call of the <paramref name="overload" /> by the types of its parameters: the type
	///     itself when it does not depend on a type argument (<paramref name="isType" />), the type argument when it is a
	///     type parameter (<paramref name="isTypeArgument" />, also for <c>T?</c> of a value type <c>T</c>).
	/// </summary>
	private static List<string> GetGenericOverloadChecks(Method overload, Func<int, Entities.Type, string> isType,
		Func<int, int, bool, string> isTypeArgument)
	{
		GenericParameter[] genericParameters = overload.GenericParameters!.Value.AsArray();
		List<string> checks = [];
		int index = 0;
		foreach (MethodParameter parameter in overload.Parameters)
		{
			if (!overload.UsesTypeParameter(parameter.Type))
			{
				checks.Add(isType(index, parameter.Type));
			}
			else if (Array.FindIndex(genericParameters, genericParameter
				         => string.Equals(parameter.Type.Fullname, genericParameter.Name, StringComparison.Ordinal) ||
				            string.Equals(parameter.Type.Fullname, genericParameter.Name + "?", StringComparison.Ordinal))
			         is >= 0 and int typeArgumentIndex)
			{
				bool isNullable = parameter.Type.Fullname.EndsWith("?", StringComparison.Ordinal) && genericParameters[typeArgumentIndex].IsValueType;
				checks.Add(isTypeArgument(index, typeArgumentIndex, isNullable));
			}

			index++;
		}

		return checks;
	}

	/// <remarks>
	///     A nullable annotation of a reference type does not change the signature, unlike <see cref="System.Nullable{T}" />.
	/// </remarks>
	private static string GetGenericFacadeSignature(Method method)
		=> GetGenericFacadeName(method) + "(" + string.Join(",", method.Parameters.Select(parameter
			=> method.UsesTypeParameter(parameter.Type) ? "object" : parameter.Type.IdentityName)) + ")";

	private static bool HasGenericFacadeMethods(Class @class, MemberType memberType)
		=> GetGenericFacadeMethods(@class, memberType).Count > 0;

	private static string GetGenericSetupFacadeName(MemberType memberType, string name)
		=> memberType == MemberType.Protected ? $"IMockProtectedGenericSetupFor{name}" : $"IMockGenericSetupFor{name}";

	private static string GetGenericVerifyFacadeName(MemberType memberType, string name)
		=> memberType == MemberType.Protected ? $"IMockProtectedGenericVerifyFor{name}" : $"IMockGenericVerifyFor{name}";

	private static string GetGenericVerifyResultName(MemberType memberType, string name)
		=> memberType == MemberType.Protected ? $"IMockProtectedVerifyFor{name}" : $"IMockVerifyFor{name}";

	private static void AppendGenericFacadeInterfaces(StringBuilder sb, Class @class, string name)
	{
		foreach (MemberType memberType in new[] { MemberType.Public, MemberType.Protected, })
		{
			if (HasGenericFacadeMethods(@class, memberType))
			{
				sb.Append(", ").Append(GetGenericSetupFacadeName(memberType, name))
					.Append(", ").Append(GetGenericVerifyFacadeName(memberType, name));
			}
		}
	}

	private static void ImplementGenericFacade(StringBuilder sb, Class @class, string name, string mockRegistryName,
		MemberIdTable memberIds, string memberIdPrefix)
	{
		ImplementGenericSetupFacade(sb, @class, name, mockRegistryName, memberIds, memberIdPrefix, scenario: null);
		foreach (MemberType memberType in new[] { MemberType.Public, MemberType.Protected, })
		{
			ImplementGenericVerifyFacade(sb, @class, name, memberType, mockRegistryName);
		}
	}

	private static void ImplementGenericSetupFacade(StringBuilder sb, Class @class, string name, string mockRegistryName,
		MemberIdTable memberIds, string memberIdPrefix, string? scenario)
	{
		foreach (MemberType memberType in new[] { MemberType.Public, MemberType.Protected, })
		{
			List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods = GetGenericFacadeMethods(@class, memberType);
			if (methods.Count == 0)
			{
				continue;
			}

			string facadeName = GetGenericSetupFacadeName(memberType, name);
			sb.AppendLine();
			sb.Append("\t\t#region ").Append(facadeName).AppendLine();
			sb.AppendLine();
			ImplementGenericSetupInterface(sb, methods, facadeName, mockRegistryName, memberIds, memberIdPrefix, scenario);
			sb.Append("\t\t#endregion ").Append(facadeName).AppendLine();
		}
	}

	private static void ImplementGenericVerifyFacade(StringBuilder sb, Class @class, string name, MemberType memberType,
		string mockRegistryName)
	{
		List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods = GetGenericFacadeMethods(@class, memberType);
		if (methods.Count == 0)
		{
			return;
		}

		string facadeName = GetGenericVerifyFacadeName(memberType, name);
		sb.AppendLine();
		sb.Append("\t\t#region ").Append(facadeName).AppendLine();
		sb.AppendLine();
		ImplementGenericVerifyInterface(sb, methods, facadeName, GetGenericVerifyResultName(memberType, name),
			mockRegistryName);
		sb.Append("\t\t#endregion ").Append(facadeName).AppendLine();
	}

	private static void DefineGenericFacadeInterfaces(StringBuilder sb, Class @class, string name,
		string classReference, bool hasOverloadResolutionPriority)
	{
		foreach (MemberType memberType in new[] { MemberType.Public, MemberType.Protected, })
		{
			List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods = GetGenericFacadeMethods(@class, memberType);
			if (methods.Count == 0)
			{
				continue;
			}

			string members = memberType == MemberType.Protected
				? "<see langword=\"protected\" /> generic methods"
				: "generic methods";
			sb.AppendLine();
			DefineGenericSetupInterface(sb, methods, GetGenericSetupFacadeName(memberType, name),
				$"Set up the {members} of the mock of {classReference} for any type argument.",
				hasOverloadResolutionPriority);
			DefineGenericVerifyInterface(sb, methods, GetGenericVerifyFacadeName(memberType, name),
				GetGenericVerifyResultName(memberType, name),
				$"Verify interactions with the {members} of the mock of {classReference} for any type argument.",
				hasOverloadResolutionPriority);
		}
	}

	/// <remarks>
	///     Also true for an explicit implementation, which a <c>SetupGeneric</c> of the interface that declares it sets up.
	/// </remarks>
	internal static bool HasGenericFacadeShape(Method method)
		=> method is { GenericParameters.Count: > 0, IsStatic: false, } &&
		   method.Parameters.All(parameter
			   => parameter is { RefKind: RefKind.None, IsParams: false, Type.IsRefStruct: false, }) &&
		   !method.HasUnsupportedRefStructReturn;

	private static string[] GetGenericFacadeParameterTypes(Method method)
		=> GetGenericFacadeParameterTypes([method,]);

	/// <summary>
	///     The types of the parameters on the facade for the <paramref name="overloads" /> that share it:
	///     <see langword="object" /> for a parameter that depends on a type argument in any of them, its own type
	///     otherwise.
	/// </summary>
	private static string[] GetGenericFacadeParameterTypes(Method[] overloads)
		=> overloads[0].Parameters
			.Select((parameter, index) => IsTypeDependent(overloads, index) ? "object?" : parameter.Type.Fullname)
			.ToArray();

	/// <summary>
	///     Whether the parameter at the zero-based <paramref name="index" /> depends on a type argument in any of the
	///     <paramref name="overloads" /> that share a facade method, so that the facade takes a matcher of any type for it.
	/// </summary>
	private static bool IsTypeDependent(Method[] overloads, int index)
		=> overloads.Any(overload => overload.UsesTypeParameter(overload.Parameters.AsArray()[index].Type));

	/// <summary>
	///     How the type of the <paramref name="parameter" /> depends on a type argument of the <paramref name="method" />,
	///     as a member of <c>ParameterTypeDependency</c>. <c>T?</c> is the type parameter itself unless <c>T</c> is a value
	///     type, where it is a <see cref="System.Nullable{T}" /> of it, which only partly depends on it.
	/// </summary>
	private static string GetParameterTypeDependency(Method method, MethodParameter parameter)
	{
		if (!method.UsesTypeParameter(parameter.Type))
		{
			return "global::Mockolate.Internals.ParameterTypeDependency.Independent";
		}

		bool isTypeParameter = method.GenericParameters is { } genericParameters && genericParameters.Any(genericParameter
			=> string.Equals(parameter.Type.Fullname, genericParameter.Name, StringComparison.Ordinal) ||
			   (string.Equals(parameter.Type.Fullname, genericParameter.Name + "?", StringComparison.Ordinal) &&
			    !genericParameter.IsValueType));
		return isTypeParameter
			? "global::Mockolate.Internals.ParameterTypeDependency.TypeParameter"
			: "global::Mockolate.Internals.ParameterTypeDependency.PartlyDependent";
	}

	/// <summary>
	///     The arguments that tell a <c>TypeArgumentParameterMatch</c> how the type of the parameter at the zero-based
	///     <paramref name="index" /> depends on a type argument in a recorded call: a constant when it does so the same
	///     way in all <paramref name="overloads" />, otherwise also a function that recognizes the overload of a call.
	/// </summary>
	/// <remarks>
	///     The overloads are recognized by the types of their parameters, as in <see cref="GetGenericIsCallOf" />, and an
	///     overload that no parameter type recognizes comes last. A recorded call that two overloads could have made,
	///     e.g. <c>Foo&lt;object&gt;(…)</c> of <c>Foo&lt;T&gt;(T value)</c> and <c>Foo&lt;T&gt;(object value)</c>, is
	///     taken as one of the overload whose parameter does not depend on a type argument, which C# chooses for it as
	///     the more specific one.
	/// </remarks>
	private static string GetGenericDependencyArguments(Method[] overloads, int index)
	{
		string[] dependencies = overloads
			.Select(overload => GetParameterTypeDependency(overload, overload.Parameters.AsArray()[index]))
			.ToArray();
		if (dependencies.Distinct(StringComparer.Ordinal).Take(2).Count() == 1)
		{
			return dependencies[0];
		}

		string invocation = Helpers.GetUniqueLocalVariableName("invocation", overloads[0].Parameters);
		List<(Method Overload, string? Recognition, string Dependency)> alternatives =
			GetGenericDependencyAlternatives(overloads, index, overload => GetGenericOverloadRecognition(overload, invocation));
		StringBuilder dependencyOf = new();
		dependencyOf.Append("static ").Append(invocation).Append(" => ");
		foreach ((_, string? recognition, string dependency) in alternatives.Take(alternatives.Count - 1))
		{
			if (recognition is null)
			{
				break;
			}

			dependencyOf.Append(recognition).Append(" ? ").Append(dependency).Append(" : ");
		}

		string fallback = GetGenericDependencyFallback(alternatives);
		dependencyOf.Append(fallback);
		return $"{fallback}, {dependencyOf}";
	}

	/// <summary>
	///     The overloads with the condition that recognizes their calls and how their parameter at the zero-based
	///     <paramref name="index" /> depends on a type argument, in the order in which they are tried: overloads
	///     recognized by the type of a parameter that does not depend on a type argument first, as C# chooses them over
	///     the others for a call that both could make, then the other recognized ones, then the ones that no parameter
	///     type recognizes. Within each, an overload recognized by more parameters comes first, so that the condition of
	///     an overload that only checks some of them, e.g. <c>key</c> of <c>Add&lt;T&gt;(string key, IEnumerable&lt;T&gt; value)</c>,
	///     does not take the calls of <c>Add&lt;T&gt;(string key, T value)</c>.
	/// </summary>
	private static List<(Method Overload, string? Recognition, string Dependency)> GetGenericDependencyAlternatives(
		Method[] overloads, int index, Func<Method, string?> recognize)
		=> overloads
			.Select(overload => (Overload: overload, Recognition: recognize(overload),
				Dependency: GetParameterTypeDependency(overload, overload.Parameters.AsArray()[index])))
			.OrderBy(alternative =>
			{
				if (alternative.Recognition is null)
				{
					return 2;
				}

				return alternative.Dependency.EndsWith(".Independent", StringComparison.Ordinal) ? 0 : 1;
			})
			.ThenByDescending(alternative => GetGenericOverloadChecks(alternative.Overload,
				static (_, _) => "", static (_, _, _) => "").Count)
			.ToList();

	private static string GetGenericDependencyFallback(
		List<(Method Overload, string? Recognition, string Dependency)> alternatives)
		=> alternatives.Find(alternative => alternative.Recognition is null).Dependency ??
		   alternatives[alternatives.Count - 1].Dependency;

	/// <summary>
	///     How the parameter at the zero-based <paramref name="index" /> of the <paramref name="method" /> depends on a type
	///     argument in its own call, as the setups for any type argument see it once the call is recorded, see
	///     <see cref="GetGenericDependencyArguments" />: an overload of the same setup that is tried first and whose
	///     calls look the same, e.g. <c>Foo&lt;T&gt;(object value)</c> for a call <c>Foo&lt;object&gt;(…)</c> of
	///     <c>Foo&lt;T&gt;(T value)</c>, decides.
	/// </summary>
	private static string GetGenericDependencyInBody(Method[] overloads, Method method, int index)
	{
		string own = GetParameterTypeDependency(method, method.Parameters.AsArray()[index]);
		if (overloads.Length < 2)
		{
			return own;
		}

		List<(Method Overload, string? Recognition, string Dependency)> alternatives =
			GetGenericDependencyAlternatives(overloads, index, overload => GetGenericOverloadRecognitionInBody(overload, method));
		StringBuilder dependency = new();
		foreach ((Method overload, string? recognition, string alternativeDependency) in alternatives)
		{
			bool isRecognized = string.Equals(recognition, "true", StringComparison.Ordinal);
			if (overload.Equals(method) || recognition is null || isRecognized)
			{
				dependency.Append(overload.Equals(method) || isRecognized
					? alternativeDependency
					: GetGenericDependencyFallback(alternatives));
				return dependency.ToString();
			}

			if (!string.Equals(recognition, "false", StringComparison.Ordinal))
			{
				dependency.Append(recognition).Append(" ? ").Append(alternativeDependency).Append(" : ");
			}
		}

		return dependency.Append(own).ToString();
	}


	private static string GetGenericFacadeName(Method method)
		=> method.Name.Substring(0, method.Name.IndexOf('<'));

	/// <summary>
	///     The name of a setup for any type argument, e.g. <c>Ns.IFoo.Send&lt;,&gt;</c> for two type parameters.
	/// </summary>
	/// <remarks>
	///     It leaves out the names of the type parameters, which a class that implements an interface method may
	///     choose differently.
	/// </remarks>
	private static string GetGenericSetupName(Method method)
		=> $"\"{method.ContainingType}.{GetGenericFacadeName(method)}<{new string(',', method.GenericParameters!.Value.Count - 1)}>\"";

	private static string GetGenericSetupType(string[] parameterTypes)
		=> parameterTypes.Length == 0
			? "global::Mockolate.Setup.VoidMethodSetup"
			: $"global::Mockolate.Setup.VoidMethodSetup<{string.Join(", ", parameterTypes)}>";

	/// <summary>
	///     The setup class for any type argument that <c>SetupGeneric</c> creates, e.g. <c>GenericMethodSetup</c> or
	///     <c>GenericMethodSetupWithParameters</c>.
	/// </summary>
	private static string GetGenericSetupClass(string className, string[] parameterTypes)
		=> parameterTypes.Length == 0
			? $"global::Mockolate.Internals.{className}"
			: $"global::Mockolate.Internals.{className}<{string.Join(", ", parameterTypes)}>";

	private static string GetGenericSetupInterface(string[] parameterTypes)
		=> parameterTypes.Length == 0
			? "global::Mockolate.Setup.IGenericMethodSetup"
			: $"global::Mockolate.Setup.IGenericMethodSetup<{string.Join(", ", parameterTypes)}>";

	/// <summary>
	///     The type of the setups for any type argument that a call of the <paramref name="method" /> is matched against,
	///     the arguments to match, and, for each parameter whose type depends on a type argument, its index and its type
	///     in the call, which the matchers of a setup check as well.
	/// </summary>
	private static (string Type, string MatchArgs, (int Index, string Type)[] ParameterTypes)? GetGenericDispatch(
		Class @class, Method method)
	{
		if (!HasGenericFacadeShape(method))
		{
			return null;
		}

		Method[] overloads = GetGenericFacadeMethods(@class, method.MemberType)
			.Select(facadeMethod => facadeMethod.Overloads)
			.FirstOrDefault(group => group.Contains(method)) ?? [method,];

		string[] parameterTypes = GetGenericFacadeParameterTypes(method);
		return (GetGenericSetupType(parameterTypes),
			string.Join(", ", method.Parameters.Select((parameter, i)
				=> string.Equals(parameterTypes[i], "object?", StringComparison.Ordinal) ? $"(object?){parameter.Name}" : parameter.Name)),
			method.Parameters
				.Select((parameter, i) => (Index: i, Parameter: parameter))
				.Where(item => method.UsesTypeParameter(item.Parameter.Type))
				.Select(item => (item.Index, $"typeof({item.Parameter.Type.IdentityName}), {GetGenericDependencyInBody(overloads, method, item.Index)}"))
				.ToArray());
	}

	/// <remarks>
	///     A parameter whose type depends on a type argument takes a non-generic <c>IParameter</c>, so that it accepts a
	///     matcher of any type, e.g. <c>It.IsAny&lt;int&gt;()</c>, or <see langword="null" />, independent of the other
	///     parameters. The other parameters take a matcher of their type. With <paramref name="matcherTypes" />, every
	///     parameter takes a matcher of the given type, which is a type parameter of the overload for a parameter that
	///     depends on a type argument.
	/// </remarks>
	private static void AppendGenericFacadeParameters(StringBuilder sb, Method[] overloads, string[] parameterTypes,
		string[]? matcherTypes = null)
	{
		int index = 0;
		foreach (MethodParameter parameter in overloads[0].Parameters)
		{
			if (index > 0)
			{
				sb.Append(", ");
			}

			if (matcherTypes is null && IsTypeDependent(overloads, index))
			{
				sb.Append("global::Mockolate.Parameters.IParameter? ").Append(parameter.Name);
			}
			else
			{
				sb.Append("global::Mockolate.Parameters.IParameter<").Append((matcherTypes ?? parameterTypes)[index])
					.Append(">? ").Append(parameter.Name);
			}

			index++;
		}
	}

	/// <summary>
	///     The type parameters of the overload of a facade method that takes a matcher of the exact type, e.g.
	///     <c>It.IsAny&lt;ArgumentException&gt;()</c>, for each parameter that depends on a type argument, and the types of
	///     its matchers; <see langword="null" /> when no parameter depends on a type argument.
	/// </summary>
	/// <remarks>
	///     Without it, a matcher whose type converts to the parameter of another overload, e.g. <c>IParameter&lt;Exception&gt;</c>
	///     of <c>Log&lt;T&gt;(Exception error)</c>, would bind to that overload instead of <c>Log&lt;T&gt;(T state)</c>,
	///     because its conversion is better than the one to the non-generic <c>IParameter</c>. A <see langword="null" />
	///     literal cannot infer a type parameter, so it still binds to the overload that takes the non-generic
	///     <c>IParameter</c>.
	/// </remarks>
	private static (string[] MatcherTypes, string TypeParameters)? GetGenericMatcherOverload(Method[] overloads,
		string[] parameterTypes)
	{
		MethodParameter[] parameters = overloads[0].Parameters.AsArray();
		List<int> indices = Enumerable.Range(0, parameters.Length)
			.Where(index => IsTypeDependent(overloads, index))
			.ToList();
		if (indices.Count == 0)
		{
			return null;
		}

		HashSet<string> usedNames = new(parameters.Select(parameter => parameter.Name.TrimStart('@')));
		string[] names = indices
			.Select(index => parameters[index].Name.TrimStart('@'))
			.Select(name =>
			{
				string candidate = "T" + char.ToUpperInvariant(name[0]) + name.Substring(1);
				string unique = candidate;
				for (int suffix = 1; !usedNames.Add(unique); suffix++)
				{
					unique = candidate + suffix.ToString(CultureInfo.InvariantCulture);
				}

				return unique;
			})
			.ToArray();

		string[] types = (string[])parameterTypes.Clone();
		for (int i = 0; i < indices.Count; i++)
		{
			types[indices[i]] = names[i];
		}

		return (types, string.Join(", ", names));
	}

	/// <remarks>
	///     A parameter whose type depends on a type argument is matched by a <c>TypeArgumentParameterMatch</c>, so that
	///     the type of the matcher selects the type arguments of the calls it matches: the static type of the matcher in
	///     the overload that takes a matcher of the exact type (<paramref name="matcherType" />), and the type of the
	///     <c>IParameter&lt;T&gt;</c> that it implements in the overload that takes a non-generic <c>IParameter</c>.
	///     For any other parameter, a <see langword="null" /> matcher matches <c>default(T)</c>, or the declared default
	///     value of an optional parameter, as a left-out argument does; overloads whose declared default values differ
	///     share no value, so <see langword="null" /> keeps matching <c>default(T)</c> there.
	/// </remarks>
	private static string GetGenericParameterMatch(Method[] overloads, int index, MethodParameter parameter,
		string parameterType, string? matcherType)
	{
		if (!IsTypeDependent(overloads, index))
		{
			string nullMatch = parameter.HasExplicitDefaultValue && overloads.All(overload =>
				overload.Parameters.AsArray()[index] is { HasExplicitDefaultValue: true, } other &&
				string.Equals(other.ExplicitDefaultValue, parameter.ExplicitDefaultValue, StringComparison.Ordinal))
				? $"global::Mockolate.It.Is<{parameterType}>({parameter.ExplicitDefaultValue})"
				: $"global::Mockolate.Internals.Matchers.IsNull<{parameterType}>()";
			return $"global::Mockolate.CovariantParameterAdapter<{parameterType}>.Wrap({parameter.Name} ?? {nullMatch})";
		}

		string typeArgument = matcherType is null ? "" : $"<{matcherType}>";
		return $"global::Mockolate.Internals.TypeArgumentParameterMatch.Create{typeArgument}({parameter.Name}, {GetGenericDependencyArguments(overloads, index)})";
	}

	private static string GetGenericParameterNames(Method method)
		=> string.Concat(method.Parameters.Select(parameter => $", \"{parameter.Name.TrimStart('@')}\""));

	private static string GetGenericParameterReferences(Method method)
		=> string.Join(" ", method.Parameters.Select(parameter => $"<paramref name=\"{parameter.Name.TrimStart('@')}\" />"));

	private static bool HasGenericParametersOverload(List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods,
		Method method)
		=> method.Parameters.Count > 0 &&
		   methods.Where(other => string.Equals(GetGenericFacadeName(other.Method), GetGenericFacadeName(method), StringComparison.Ordinal)).Take(2).Count() == 1;

	/// <summary>
	///     Lets a <see langword="null" /> literal for the only parameter choose the overload that takes a matcher, where
	///     it matches a <see langword="null" /> argument, over the one that takes <c>IParameters</c>.
	/// </summary>
	private static void AppendGenericMatcherPriority(StringBuilder sb,
		List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods, Method method,
		bool hasOverloadResolutionPriority)
	{
		if (hasOverloadResolutionPriority && method.Parameters.Count == 1 && HasGenericParametersOverload(methods, method))
		{
			sb.Append("\t\t[global::System.Runtime.CompilerServices.OverloadResolutionPriority(1)]").AppendLine();
		}
	}

	private static void DefineGenericSetupInterface(StringBuilder sb,
		List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods, string facadeName, string summary,
		bool hasOverloadResolutionPriority)
	{
		sb.AppendXmlSummary(summary, "\t");
		sb.Append("\tinternal interface ").Append(facadeName).AppendLine();
		sb.Append("\t{").AppendLine();
		foreach ((Method method, string[] parameterTypes, Method[] overloads, _) in methods)
		{
			string setupInterface = GetGenericSetupInterface(parameterTypes);
			if (HasGenericParametersOverload(methods, method))
			{
				sb.AppendXmlSummary($"Setup for the method {method.XmlDocReference} for any type argument with the given <paramref name=\"parameters\" />.");
				sb.Append("\t\t").Append(setupInterface).Append(' ').Append(GetGenericFacadeName(method))
					.Append("(global::Mockolate.Parameters.IParameters parameters);").AppendLine();
				sb.AppendLine();
			}

			string methodSummary = method.Parameters.Count == 0
				? $"Setup for the method {method.XmlDocReference} for any type argument."
				: $"Setup for the method {method.XmlDocReference} for any type argument with the given {GetGenericParameterReferences(method)}.";
			sb.AppendXmlSummary(methodSummary);
			AppendGenericMatcherPriority(sb, methods, method, hasOverloadResolutionPriority);
			sb.Append("\t\t").Append(setupInterface).Append(' ').Append(GetGenericFacadeName(method)).Append('(');
			AppendGenericFacadeParameters(sb, overloads, parameterTypes);
			sb.Append(");").AppendLine();
			sb.AppendLine();
			if (GetGenericMatcherOverload(overloads, parameterTypes) is (string[] matcherTypes, string typeParameters))
			{
				sb.AppendXmlSummary(methodSummary);
				AppendGenericMatcherPriority(sb, methods, method, hasOverloadResolutionPriority);
				sb.Append("\t\t").Append(setupInterface).Append(' ').Append(GetGenericFacadeName(method)).Append('<')
					.Append(typeParameters).Append(">(");
				AppendGenericFacadeParameters(sb, overloads, parameterTypes, matcherTypes);
				sb.Append(");").AppendLine();
				sb.AppendLine();
			}
		}

		sb.Append("\t}").AppendLine();
	}

	private static void ImplementGenericSetupInterface(StringBuilder sb,
		List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods, string facadeName, string mockRegistryName,
		MemberIdTable memberIds, string memberIdPrefix, string? scenario)
	{
		foreach ((Method method, string[] parameterTypes, Method[] overloads, string isCallOf) in methods)
		{
			string setupInterface = GetGenericSetupInterface(parameterTypes);
			string[] memberIdRefs = overloads
				.Select(overload => memberIdPrefix + memberIds.GetMethodIdentifier(overload))
				.ToArray();
			string methodSetup = Helpers.GetUniqueLocalVariableName("methodSetup", method.Parameters);
			if (HasGenericParametersOverload(methods, method))
			{
				sb.Append("\t\t/// <inheritdoc />").AppendLine();
				sb.Append("\t\t").Append(setupInterface).Append(' ').Append(facadeName).Append('.')
					.Append(GetGenericFacadeName(method)).Append("(global::Mockolate.Parameters.IParameters parameters)")
					.AppendLine();
				sb.Append("\t\t{").AppendLine();
				sb.Append("\t\t\tvar methodSetup = new ").Append(GetGenericSetupClass("GenericMethodSetupWithParameters", parameterTypes)).Append("(this.")
					.Append(mockRegistryName).Append(", ").Append(GetGenericSetupName(method)).Append(", ").Append(isCallOf)
					.Append(", parameters")
					.Append(GetGenericParameterNames(method)).Append(");").AppendLine();
				AppendRegisterGenericSetup(sb, mockRegistryName, memberIdRefs, "methodSetup", scenario);
			}

			AppendSetup(matcherTypes: null, typeParameters: null);
			if (GetGenericMatcherOverload(overloads, parameterTypes) is (string[] matcherTypes, string typeParameters))
			{
				AppendSetup(matcherTypes, typeParameters);
			}

			void AppendSetup(string[]? matcherTypes, string? typeParameters)
			{
				sb.Append("\t\t/// <inheritdoc />").AppendLine();
				sb.Append("\t\t").Append(setupInterface).Append(' ').Append(facadeName).Append('.')
					.Append(GetGenericFacadeName(method));
				if (typeParameters is not null)
				{
					sb.Append('<').Append(typeParameters).Append('>');
				}

				sb.Append('(');
				AppendGenericFacadeParameters(sb, overloads, parameterTypes, matcherTypes);
				sb.Append(')').AppendLine();
				sb.Append("\t\t{").AppendLine();
				sb.Append("\t\t\tvar ").Append(methodSetup).Append(" = new ").Append(GetGenericSetupClass("GenericMethodSetup", parameterTypes))
					.Append("(this.").Append(mockRegistryName).Append(", ")
					.Append(GetGenericSetupName(method));
				if (method.Parameters.Count > 0)
				{
					sb.Append(", ").Append(isCallOf);
				}

				int index = 0;
				foreach (MethodParameter parameter in method.Parameters)
				{
					sb.Append(", ").Append(GetGenericParameterMatch(overloads, index, parameter, parameterTypes[index],
						matcherTypes?[index]));
					index++;
				}

				sb.Append(");").AppendLine();
				AppendRegisterGenericSetup(sb, mockRegistryName, memberIdRefs, methodSetup, scenario);
			}
		}
	}

	/// <remarks>
	///     A setup that matches several overloads is registered for each of them, so that it is searched together with the
	///     setups of each overload and the latest matching one wins. A scenario looks setups up by name, so there it is
	///     registered once.
	/// </remarks>
	private static void AppendRegisterGenericSetup(StringBuilder sb, string mockRegistryName, string[] memberIdRefs,
		string methodSetup, string? scenario)
	{
		sb.Append("\t\t\tthis.").Append(mockRegistryName).Append(".SetupMethod(").Append(memberIdRefs[0]);
		if (scenario is not null)
		{
			sb.Append(", ").Append(scenario);
		}

		sb.Append(", ").Append(methodSetup).Append(");").AppendLine();
		if (memberIdRefs.Length > 1)
		{
			string indent = "\t\t\t";
			if (scenario is not null)
			{
				sb.Append("\t\t\tif (string.IsNullOrEmpty(").Append(scenario).Append("))").AppendLine();
				sb.Append("\t\t\t{").AppendLine();
				indent = "\t\t\t\t";
			}

			foreach (string memberIdRef in memberIdRefs.Skip(1))
			{
				sb.Append(indent).Append("this.").Append(mockRegistryName).Append(".SetupMethod(").Append(memberIdRef)
					.Append(", ").Append(methodSetup).Append(");").AppendLine();
			}

			if (scenario is not null)
			{
				sb.Append("\t\t\t}").AppendLine();
			}
		}

		sb.Append("\t\t\treturn ").Append(methodSetup).Append(';').AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();
	}

	private static void DefineGenericVerifyInterface(StringBuilder sb,
		List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods, string facadeName, string resultName, string summary,
		bool hasOverloadResolutionPriority)
	{
		sb.AppendXmlSummary(summary, "\t");
		sb.Append("\tinternal interface ").Append(facadeName).AppendLine();
		sb.Append("\t{").AppendLine();
		foreach ((Method method, string[] parameterTypes, Method[] overloads, _) in methods)
		{
			if (HasGenericParametersOverload(methods, method))
			{
				sb.AppendXmlSummary($"Validates the invocations for the method {method.XmlDocReference} for any type argument with the given <paramref name=\"parameters\" />.");
				sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(resultName).Append("> ")
					.Append(GetGenericFacadeName(method)).Append("(global::Mockolate.Parameters.IParameters parameters);")
					.AppendLine();
				sb.AppendLine();
			}

			string methodSummary = method.Parameters.Count == 0
				? $"Validates the invocations for the method {method.XmlDocReference} for any type argument."
				: $"Validates the invocations for the method {method.XmlDocReference} for any type argument with the given {GetGenericParameterReferences(method)}.";
			sb.AppendXmlSummary(methodSummary);
			AppendGenericMatcherPriority(sb, methods, method, hasOverloadResolutionPriority);
			sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(resultName).Append("> ")
				.Append(GetGenericFacadeName(method)).Append('(');
			AppendGenericFacadeParameters(sb, overloads, parameterTypes);
			sb.Append(");").AppendLine();
			sb.AppendLine();
			if (GetGenericMatcherOverload(overloads, parameterTypes) is (string[] matcherTypes, string typeParameters))
			{
				sb.AppendXmlSummary(methodSummary);
				AppendGenericMatcherPriority(sb, methods, method, hasOverloadResolutionPriority);
				sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(resultName).Append("> ")
					.Append(GetGenericFacadeName(method)).Append('<').Append(typeParameters).Append(">(");
				AppendGenericFacadeParameters(sb, overloads, parameterTypes, matcherTypes);
				sb.Append(");").AppendLine();
				sb.AppendLine();
			}
		}

		sb.Append("\t}").AppendLine();
	}

	private static void ImplementGenericVerifyInterface(StringBuilder sb,
		List<(Method Method, string[] ParameterTypes, Method[] Overloads, string IsCallOf)> methods, string facadeName, string resultName,
		string mockRegistryName)
	{
		foreach ((Method method, string[] parameterTypes, Method[] overloads, string isCallOf) in methods)
		{
			string invocation = Helpers.GetUniqueLocalVariableName("invocation", method.Parameters);
			if (HasGenericParametersOverload(methods, method))
			{
				sb.Append("\t\t/// <inheritdoc />").AppendLine();
				sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(resultName).Append("> ")
					.Append(facadeName).Append('.').Append(GetGenericFacadeName(method))
					.Append("(global::Mockolate.Parameters.IParameters parameters)").AppendLine();
				sb.Append("\t\t\t=> this.").Append(mockRegistryName).Append(".VerifyGenericMethod<").Append(resultName)
					.Append(">(this, ").Append(GetGenericSetupName(method)).Append(", ")
					.Append(method.Parameters.Count).Append(", ").Append(isCallOf).Append(", ").Append(invocation)
					.Append(" => global::Mockolate.Internals.GenericMethodInvocations.Matches(parameters, ")
					.Append(invocation).Append(GetGenericParameterNames(method)).Append("), () => $\"")
					.Append(method.Name).Append("({parameters})\");").AppendLine();
				sb.AppendLine();
			}

			AppendVerify(matcherTypes: null, typeParameters: null);
			if (GetGenericMatcherOverload(overloads, parameterTypes) is (string[] matcherTypes, string typeParameters))
			{
				AppendVerify(matcherTypes, typeParameters);
			}

			void AppendVerify(string[]? matcherTypes, string? typeParameters)
			{
				sb.Append("\t\t/// <inheritdoc />").AppendLine();
				sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<").Append(resultName).Append("> ")
					.Append(facadeName).Append('.').Append(GetGenericFacadeName(method));
				if (typeParameters is not null)
				{
					sb.Append('<').Append(typeParameters).Append('>');
				}

				sb.Append('(');
				AppendGenericFacadeParameters(sb, overloads, parameterTypes, matcherTypes);
				sb.Append(')').AppendLine();
				sb.Append("\t\t{").AppendLine();
				StringBuilder predicate = new();
				int index = 0;
				foreach (MethodParameter parameter in method.Parameters)
				{
					string match = Helpers.GetUniqueLocalVariableName(FormattableString.Invariant($"match{index + 1}"), method.Parameters);
					sb.Append("\t\t\tglobal::Mockolate.Parameters.IParameterMatch<").Append(parameterTypes[index])
						.Append("> ").Append(match).Append(" = ")
						.Append(GetGenericParameterMatch(overloads, index, parameter, parameterTypes[index],
							matcherTypes?[index]))
						.Append(';').AppendLine();
					if (index > 0)
					{
						predicate.Append(" && ");
					}

					predicate.Append("global::Mockolate.Internals.GenericMethodInvocations.Matches(").Append(match)
						.Append(", ").Append(invocation).Append(", ").Append(index).Append(')');
					index++;
				}

				sb.Append("\t\t\treturn this.").Append(mockRegistryName).Append(".VerifyGenericMethod<").Append(resultName)
					.Append(">(this, ").Append(GetGenericSetupName(method)).Append(", ")
					.Append(method.Parameters.Count).Append(", ").Append(isCallOf).Append(", ")
					.Append(method.Parameters.Count == 0 ? "static " : "").Append(invocation).Append(" => ")
					.Append(method.Parameters.Count == 0 ? "true" : predicate.ToString()).Append(", () => $\"")
					.Append(method.Name).Append('(')
					.Append(string.Join(", ", method.Parameters.Select(parameter
						=> $"{{(global::Mockolate.Internals.ValueFormatter.Format((object?){parameter.Name}))}}")))
					.Append(")\");").AppendLine();
				sb.Append("\t\t}").AppendLine();
				sb.AppendLine();
			}
		}
	}

	/// <summary>
	///     Emits the setup lookup of a generic method on <c>SetupGeneric</c>: setups of the closed method and setups for
	///     any type argument are searched together. A matching setup of the closed method wins over every setup for any
	///     type argument, and otherwise the latest matching setup for any type argument applies. This holds within one
	///     scope: a matching setup of the active scenario, of either kind, wins over the default setups.
	/// </summary>
	/// <remarks>
	///     A setup for any type argument returns no value, so a later one would otherwise hide the return value of an
	///     earlier setup of the type argument.
	/// </remarks>
#pragma warning disable S107 // Methods should not have too many parameters
	private static void EmitMethodSetupLookupWithGeneric(StringBuilder sb, string indent, string mockRegistry,
		string methodSetup, string methodSetupType, string memberIdRef, string uniqueNameString, string matchArgs,
		string genericSetup, string genericSetupType, string genericSetupName, string genericMatchArgs,
		(int Index, string Type)[] genericParameterTypes, EquatableArray<MethodParameter> parameters)
#pragma warning restore S107
	{
		string snapshotVar = Helpers.GetUniqueLocalVariableName($"snapshot_{methodSetup}", parameters);
		string nameVar = Helpers.GetUniqueLocalVariableName($"name_{methodSetup}", parameters);
		string indexVar = Helpers.GetUniqueLocalVariableName($"i_{methodSetup}", parameters);
		string itemVar = Helpers.GetUniqueLocalVariableName($"s_{methodSetup}", parameters);
		string typedVar = Helpers.GetUniqueLocalVariableName($"t_{methodSetup}", parameters);
		string genericVar = Helpers.GetUniqueLocalVariableName($"g_{methodSetup}", parameters);
		string fallbackVar = Helpers.GetUniqueLocalVariableName($"fallback_{methodSetup}", parameters);
		string scenarioVar = Helpers.GetUniqueLocalVariableName($"scenario_{methodSetup}", parameters);

		sb.Append(indent).Append(methodSetupType).Append("? ").Append(methodSetup).Append(" = null;").AppendLine();
		sb.Append(indent).Append(genericSetupType).Append("? ").Append(genericSetup).Append(" = null;").AppendLine();
		sb.Append(indent).Append("string ").Append(nameVar).Append(" = ").Append(uniqueNameString).Append(';').AppendLine();
		sb.Append(indent).Append("if (string.IsNullOrEmpty(").Append(mockRegistry).Append(".Scenario))").AppendLine();
		sb.Append(indent).Append('{').AppendLine();
		sb.Append(indent).Append("\tglobal::Mockolate.Setup.MethodSetup[]? ").Append(snapshotVar)
			.Append(" = ").Append(mockRegistry).Append(".GetMethodSetupSnapshot(").Append(memberIdRef).Append(");")
			.AppendLine();
		sb.Append(indent).Append("\tif (").Append(snapshotVar).Append(" is not null)").AppendLine();
		sb.Append(indent).Append("\t{").AppendLine();
		sb.Append(indent).Append("\t\tfor (int ").Append(indexVar).Append(" = ").Append(snapshotVar)
			.Append(".Length - 1; ").Append(indexVar).Append(" >= 0; ").Append(indexVar).Append("--)").AppendLine();
		sb.Append(indent).Append("\t\t{").AppendLine();
		AppendMatch(indent + "\t\t\t", $"{snapshotVar}[{indexVar}]");
		sb.Append(indent).Append("\t\t}").AppendLine();
		sb.Append(indent).Append("\t}").AppendLine();
		sb.Append(indent).Append("\tif (").Append(methodSetup).Append(" is null && ")
			.Append(mockRegistry).Append(".GetFallbackMethodSetups<global::Mockolate.Setup.MethodSetup>(")
			.Append(memberIdRef).Append(", ").Append(nameVar).Append(", ").Append(genericSetupName).Append(") is { } ")
			.Append(fallbackVar).Append(')').AppendLine();
		sb.Append(indent).Append("\t{").AppendLine();
		AppendLoop(indent + "\t\t", fallbackVar);
		sb.Append(indent).Append("\t}").AppendLine();
		sb.Append(indent).Append('}').AppendLine();
		sb.Append(indent).Append("else").AppendLine();
		sb.Append(indent).Append('{').AppendLine();
		sb.Append(indent).Append("\tif (").Append(mockRegistry)
			.Append(".GetScenarioMethodSetups<global::Mockolate.Setup.MethodSetup>(").Append(nameVar).Append(", ")
			.Append(genericSetupName).Append(") is { } ").Append(scenarioVar).Append(')').AppendLine();
		sb.Append(indent).Append("\t{").AppendLine();
		AppendLoop(indent + "\t\t", scenarioVar);
		sb.Append(indent).Append("\t}").AppendLine();
		sb.Append(indent).Append("\tif (").Append(methodSetup).Append(" is null && ").Append(genericSetup)
			.Append(" is null)").AppendLine();
		sb.Append(indent).Append("\t{").AppendLine();
		AppendLoop(indent + "\t\t",
			$"{mockRegistry}.GetDefaultMethodSetups<global::Mockolate.Setup.MethodSetup>({memberIdRef}, {nameVar}, {genericSetupName})");
		sb.Append(indent).Append("\t}").AppendLine();
		sb.Append(indent).Append('}').AppendLine();
		sb.Append(indent).Append("if (").Append(methodSetup).Append(" is not null)").AppendLine();
		sb.Append(indent).Append('{').AppendLine();
		sb.Append(indent).Append('\t').Append(genericSetup).Append(" = null;").AppendLine();
		sb.Append(indent).Append('}').AppendLine();

		void AppendLoop(string loopIndent, string setups)
		{
			sb.Append(loopIndent).Append("foreach (global::Mockolate.Setup.MethodSetup ").Append(itemVar).Append(" in ")
				.Append(setups).Append(')').AppendLine();
			sb.Append(loopIndent).Append('{').AppendLine();
			AppendMatch(loopIndent + "\t", itemVar);
			sb.Append(loopIndent).Append('}').AppendLine();
		}

		void AppendMatch(string matchIndent, string candidate)
		{
			sb.Append(matchIndent).Append("if (").Append(candidate).Append(" is ").Append(methodSetupType).Append(' ')
				.Append(typedVar).Append(" && ").Append(typedVar).Append(".Name == ").Append(nameVar).Append(" && ")
				.Append(typedVar).Append(".Matches(").Append(matchArgs).Append("))").AppendLine();
			sb.Append(matchIndent).Append('{').AppendLine();
			sb.Append(matchIndent).Append('\t').Append(methodSetup).Append(" = ").Append(typedVar).Append(';').AppendLine();
			sb.Append(matchIndent).Append("\tbreak;").AppendLine();
			sb.Append(matchIndent).Append('}').AppendLine();
			sb.Append(matchIndent).Append("if (").Append(genericSetup).Append(" is null && ").Append(candidate).Append(" is ")
				.Append(genericSetupType).Append(' ')
				.Append(genericVar).Append(" && ").Append(genericVar).Append(".Name == ").Append(genericSetupName)
				.Append(" && ");
			foreach ((int index, string type) in genericParameterTypes)
			{
				sb.Append("global::Mockolate.Internals.GenericMethodInvocations.MatchesParameterType(").Append(genericVar)
					.Append(", ").Append(index).Append(", ").Append(type).Append(") && ");
			}

			sb.Append(genericVar).Append(".Matches(").Append(genericMatchArgs).Append("))").AppendLine();
			sb.Append(matchIndent).Append('{').AppendLine();
			sb.Append(matchIndent).Append('\t').Append(genericSetup).Append(" = ").Append(genericVar).Append(';').AppendLine();
			sb.Append(matchIndent).Append('}').AppendLine();
		}
	}
}

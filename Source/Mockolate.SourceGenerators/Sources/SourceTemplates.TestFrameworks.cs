namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     Creates the arguments from the <see cref="System.Reflection.ParameterInfo" />s of the test method, for the test
	///     frameworks that provide them.
	/// </summary>
	private const string ParameterInfoArguments = """
	                                              		// The attribute is generated into every test assembly, next to the code that creates the parameters.
	                                              		private static object?[] CreateArguments(global::System.Reflection.ParameterInfo[] parameters, object?[] arguments,
	                                              			int[] positions, int[] counts)
	                                              			=> new global::Mockolate.Integrations.AutoMockRow(typeof(AutoMockArgumentsAttribute).Assembly,
	                                              				global::System.Array.ConvertAll(parameters, parameter => parameter.ParameterType),
	                                              				global::System.Array.ConvertAll(parameters, parameter => parameter.Name ?? ""),
	                                              				index => global::System.Reflection.CustomAttributeExtensions.IsDefined(parameters[index],
	                                              					typeof(global::Mockolate.Integrations.NotSharedParameterAttribute), false),
	                                              				index => global::System.Reflection.CustomAttributeExtensions.IsDefined(parameters[index],
	                                              					typeof(global::Mockolate.Integrations.DeferredParameterAttribute), false),
	                                              				index => global::Mockolate.Integrations.AutoMockRow.GetAsDefaultTypes(parameters[index]),
	                                              				index => global::Mockolate.Integrations.AutoMockRow.GetValueFrom(parameters[index], positions[index], counts[index]),
	                                              				arguments, DefaultBehavior?.Invoke()).Create();


	                                              """;

	/// <summary>
	///     The code that the <c>AutoMockArguments</c> attributes of all test frameworks share, guarded by the constant that
	///     <c>Mockolate.targets</c> defines when the project references a supported test framework.
	/// </summary>
	/// <remarks>
	///     All attributes are emitted as post-initialization output, because TUnit's own source generator discovers data
	///     sources and cannot see the regular output of another generator: the test would compile, but run without arguments.
	///     The types are embedded, so that test projects which see each other's internals do not get conflicting types. The
	///     embedded attribute is declared here instead of through <c>AddEmbeddedAttributeDefinition</c>, so that only
	///     projects with a test framework get it; it is partial like the one that API adds for other generators.
	/// </remarks>
	public static string AutoMockArgumentsShared()
		=> InitializeBuilder().Append("""
		                              #if MOCKOLATE_TEST_FRAMEWORK
		                              #nullable enable
		                              namespace Microsoft.CodeAnalysis
		                              {
		                              	internal sealed partial class EmbeddedAttribute : global::System.Attribute
		                              	{
		                              	}
		                              }

		                              namespace Mockolate.Integrations
		                              {
		                              	/// <summary>
		                              	///     Excludes a test parameter from the arguments that are shared with the classes under test.
		                              	/// </summary>
		                              	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                              	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		                              	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                              	[global::Microsoft.CodeAnalysis.Embedded]
		                              	internal abstract class NotSharedParameterAttribute : global::System.Attribute
		                              	{
		                              	}

		                              	/// <summary>
		                              	///     Makes a <see cref="global::System.Func{TResult}" /> test parameter create a new value of its result type
		                              	///     each time it is called.
		                              	/// </summary>
		                              	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                              	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		                              	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                              	[global::Microsoft.CodeAnalysis.Embedded]
		                              	internal abstract class DeferredParameterAttribute : global::System.Attribute
		                              	{
		                              	}

		                              	/// <summary>
		                              	///     Makes a test parameter the default value of its type and of the <see cref="Types" /> for all mocks of the
		                              	///     test case.
		                              	/// </summary>
		                              	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                              	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		                              	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                              	[global::Microsoft.CodeAnalysis.Embedded]
		                              	internal abstract class AsDefaultParameterAttribute : global::System.Attribute
		                              	{
		                              		/// <param name="types">The other types for which the test parameter is used.</param>
		                              		protected AsDefaultParameterAttribute(global::System.Type[]? types)
		                              		{
		                              			Types = types ?? global::System.Type.EmptyTypes;
		                              		}

		                              		/// <summary>
		                              		///     The other types for which the test parameter is used, besides its own type.
		                              		/// </summary>
		                              		public global::System.Type[] Types { get; }
		                              	}

		                              	/// <summary>
		                              	///     Takes the value of a test parameter from a constant, static property or parameterless static method of the
		                              	///     test class.
		                              	/// </summary>
		                              	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                              	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		                              	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                              	[global::Microsoft.CodeAnalysis.Embedded]
		                              	internal abstract class ValueFromParameterAttribute : global::System.Attribute
		                              	{
		                              		/// <param name="memberName">The name of the constant, static property or parameterless static method.</param>
		                              		protected ValueFromParameterAttribute(string memberName)
		                              		{
		                              			MemberName = memberName;
		                              		}

		                              		/// <summary>
		                              		///     The name of the constant, static property or parameterless static method of the test class.
		                              		/// </summary>
		                              		public string MemberName { get; }
		                              	}

		                              	/// <summary>
		                              	///     Creates the arguments of one test invocation on demand, so that a class under test receives the arguments of
		                              	///     the other parameters whatever their order.
		                              	/// </summary>
		                              	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
		                              	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                              	[global::Microsoft.CodeAnalysis.Embedded]
		                              	internal sealed class AutoMockRow
		                              	{
		                              		private readonly global::System.Reflection.Assembly _assembly;
		                              		private readonly global::System.Type[] _types;
		                              		private readonly string[] _names;
		                              		private readonly global::System.Func<int, bool> _isNotSharedParameter;
		                              		private readonly global::System.Func<int, bool> _isDeferredParameter;
		                              		private readonly global::System.Func<int, global::System.Type[]?> _getAsDefaultTypes;
		                              		private readonly global::System.Func<int, global::System.Func<object?>?> _getValueFrom;
		                              		private readonly object?[] _arguments;
		                              		private global::Mockolate.MockBehavior? _behavior;
		                              		private readonly int[] _states;
		                              		private readonly object?[] _values;
		                              		private readonly bool?[] _isNotShared;
		                              		private readonly global::System.Type[]?[] _asDefaultTypes;

		                              		/// <param name="assembly">The test assembly, whose generated code creates the parameters.</param>
		                              		/// <param name="types">The types of the parameters of the test method.</param>
		                              		/// <param name="names">The names of the parameters of the test method.</param>
		                              		/// <param name="isNotSharedParameter">Whether the parameter at an index is marked as not shared.</param>
		                              		/// <param name="isDeferredParameter">Whether the parameter at an index is marked as deferred.</param>
		                              		/// <param name="getAsDefaultTypes">
		                              		///     The other types of which the parameter at an index is the default value, or <see langword="null" /> when it
		                              		///     is not the default value of its own type either.
		                              		/// </param>
		                              		/// <param name="getValueFrom">
		                              		///     The value provider or member that provides the value of the parameter at an index, or <see langword="null" /> when
		                              		///     Mockolate creates it.
		                              		/// </param>
		                              		/// <param name="arguments">The given arguments of the first parameters, which are not shared.</param>
		                              		/// <param name="behavior">The behavior of the created mocks and values.</param>
		                              		public AutoMockRow(global::System.Reflection.Assembly assembly, global::System.Type[] types, string[] names,
		                              			global::System.Func<int, bool> isNotSharedParameter,
		                              			global::System.Func<int, bool> isDeferredParameter,
		                              			global::System.Func<int, global::System.Type[]?> getAsDefaultTypes,
		                              			global::System.Func<int, global::System.Func<object?>?> getValueFrom,
		                              			object?[] arguments, global::Mockolate.MockBehavior? behavior)
		                              		{
		                              			if (arguments.Length > types.Length)
		                              			{
		                              				throw new global::Mockolate.Exceptions.MockException(
		                              					$"AutoMockArguments has {arguments.Length} arguments, but the test method has only {types.Length} parameters.");
		                              			}

		                              			_assembly = assembly;
		                              			_types = types;
		                              			_names = names;
		                              			_isNotSharedParameter = isNotSharedParameter;
		                              			_isDeferredParameter = isDeferredParameter;
		                              			_getAsDefaultTypes = getAsDefaultTypes;
		                              			_getValueFrom = getValueFrom;
		                              			_arguments = arguments;
		                              			_behavior = behavior;
		                              			_states = new int[types.Length];
		                              			_values = new object?[types.Length];
		                              			_isNotShared = new bool?[types.Length];
		                              			_asDefaultTypes = new global::System.Type[]?[types.Length];
		                              		}

		                              		/// <summary>
		                              		///     The other types of all <see cref="AsDefaultParameterAttribute" />s of the <paramref name="parameter" />, or
		                              		///     <see langword="null" /> when it has none.
		                              		/// </summary>
		                              		public static global::System.Type[]? GetAsDefaultTypes(global::System.Reflection.ParameterInfo parameter)
		                              		{
		                              			object[] attributes = parameter.GetCustomAttributes(typeof(AsDefaultParameterAttribute), false);
		                              			if (attributes.Length == 0)
		                              			{
		                              				return null;
		                              			}

		                              			global::System.Collections.Generic.List<global::System.Type> types = new();
		                              			foreach (AsDefaultParameterAttribute attribute in attributes)
		                              			{
		                              				types.AddRange(attribute.Types);
		                              			}

		                              			return types.ToArray();
		                              		}

		                              		/// <summary>
		                              		///     The positions of the values of the <paramref name="parameters" /> in each test case: every combination of
		                              		///     the elements of the collections of the value provider and <see cref="ValueFromParameterAttribute" /> parameters
		                              		///     after the given arguments, with the
		                              		///     <paramref name="counts" /> of their elements, which are <c>0</c> for a parameter with one value and <c>-1</c>
		                              		///     for a collection that cannot be read, is empty or <see langword="null" />. A parameter without reflection info
		                              		///     has one value.
		                              		/// </summary>
		                              		public static int[][] GetCases(global::System.Reflection.ParameterInfo?[] parameters, int givenCount,
		                              			out int[] counts)
		                              		{
		                              			counts = new int[parameters.Length];
		                              			for (int index = 0; index < parameters.Length; index++)
		                              			{
		                              				counts[index] = index >= givenCount && parameters[index] is { } parameter ? GetValueCount(parameter) : 0;
		                              			}

		                              			global::System.Collections.Generic.List<int[]> cases = new();
		                              			int[] positions = new int[parameters.Length];
		                              			while (true)
		                              			{
		                              				cases.Add((int[])positions.Clone());
		                              				int position = positions.Length - 1;
		                              				while (position >= 0 && ++positions[position] >= counts[position])
		                              				{
		                              					positions[position] = 0;
		                              					position--;
		                              				}

		                              				if (position < 0)
		                              				{
		                              					return cases.ToArray();
		                              				}
		                              			}
		                              		}

		                              		/// <summary>
		                              		///     The number of elements of the collection that the value provider or the member of the
		                              		///     <see cref="ValueFromParameterAttribute" /> of the <paramref name="parameter" /> returns, <c>0</c> when the parameter
		                              		///     takes one value, or <c>-1</c> when the collection cannot be read or is empty.
		                              		/// </summary>
		                              		/// <remarks>
		                              		///     A test case reads the value again: with <c>-1</c>, it takes a single value or a collection of one element, and
		                              		///     reports why the collection cannot be read otherwise. A value provider whose
		                              		///     <see cref="global::Mockolate.ProvidesValuesForAttribute" /> declares no collection that the parameter cannot take
		                              		///     is not called here. A parameter of a type parameter of the test method takes one value, because it may take the
		                              		///     collection once the test framework constructs the method.
		                              		/// </remarks>
		                              		private static int GetValueCount(global::System.Reflection.ParameterInfo parameter)
		                              		{
		                              			global::System.Func<object?> read;
		                              			try
		                              			{
		                              				switch (GetValueSource(parameter))
		                              				{
		                              					case global::Mockolate.IParameterValueProvider provider when !MayProvideCollection(provider, parameter):
		                              						return 0;
		                              					case global::Mockolate.IParameterValueProvider provider:
		                              						read = () => provider.ProvideValue(parameter);
		                              						break;
		                              					case ValueFromParameterAttribute valueFrom:
		                              						global::System.Reflection.MemberInfo member = GetValueMember(parameter, valueFrom);
		                              						if (!IsCollection(parameter, member))
		                              						{
		                              							return 0;
		                              						}

		                              						read = () => ReadMember(member);
		                              						break;
		                              					default:
		                              						return 0;
		                              				}
		                              			}
		                              			catch (global::System.Exception)
		                              			{
		                              				// The test case reports the invalid value source.
		                              				return 0;
		                              			}

		                              			if (parameter.ParameterType.ContainsGenericParameters)
		                              			{
		                              				return 0;
		                              			}

		                              			try
		                              			{
		                              				object? value = read();
		                              				if (value is null)
		                              				{
		                              					// The collection may not exist yet, e.g. before a one-time setup.
		                              					return -1;
		                              				}

		                              				if (!IsCollectionValue(parameter, value))
		                              				{
		                              					return 0;
		                              				}

		                              				int count = 0;
		                              				foreach (object? _ in (global::System.Collections.IEnumerable)value!)
		                              				{
		                              					count++;
		                              				}

		                              				return count > 0 ? count : -1;
		                              			}
		                              			catch (global::System.Exception)
		                              			{
		                              				return -1;
		                              			}
		                              		}

		                              		/// <summary>
		                              		///     Whether the <paramref name="provider" /> may return a collection that the <paramref name="parameter" /> cannot
		                              		///     take: it declares no types with <see cref="global::Mockolate.ProvidesValuesForAttribute" />, or one of them is
		                              		///     such a collection.
		                              		/// </summary>
		                              		private static bool MayProvideCollection(global::Mockolate.IParameterValueProvider provider,
		                              			global::System.Reflection.ParameterInfo parameter)
		                              		{
		                              			object[] attributes = provider.GetType().GetCustomAttributes(typeof(global::Mockolate.ProvidesValuesForAttribute), true);
		                              			if (attributes.Length == 0 || ((global::Mockolate.ProvidesValuesForAttribute)attributes[0]).Types is not { Length: > 0, } types)
		                              			{
		                              				return true;
		                              			}

		                              			return global::System.Array.Exists(types, type => type is not null &&
		                              			                                                  typeof(global::System.Collections.IEnumerable).IsAssignableFrom(type) &&
		                              			                                                  !CanTake(parameter.ParameterType, type));
		                              		}

		                              		/// <summary>
		                              		///     Whether the <paramref name="parameterType" /> can take a value of the <paramref name="type" />. A generic type
		                              		///     definition such as <c>List&lt;&gt;</c> stands for its constructed types, so it fits <see langword="object" /> and
		                              		///     a constructed type of itself or of one of its base classes, but not of an interface, whose lookup trimming
		                              		///     does not support.
		                              		/// </summary>
		                              		private static bool CanTake(global::System.Type parameterType, global::System.Type type)
		                              		{
		                              			if (!type.IsGenericTypeDefinition)
		                              			{
		                              				return parameterType.IsAssignableFrom(type);
		                              			}

		                              			if (parameterType == typeof(object))
		                              			{
		                              				return true;
		                              			}

		                              			if (!parameterType.IsGenericType)
		                              			{
		                              				return false;
		                              			}

		                              			global::System.Type definition = parameterType.GetGenericTypeDefinition();
		                              			for (global::System.Type? candidate = type; candidate is not null; candidate = candidate.BaseType)
		                              			{
		                              				if (candidate.IsGenericType && candidate.GetGenericTypeDefinition() == definition)
		                              				{
		                              					return true;
		                              				}
		                              			}

		                              			return false;
		                              		}

		                              		/// <summary>
		                              		///     The value of the <see cref="global::Mockolate.IParameterValueProvider" /> attribute of the
		                              		///     <paramref name="parameter" />, or of the constant, static property or parameterless static method of the test
		                              		///     class that its <see cref="ValueFromParameterAttribute" /> names, or the element at the <paramref name="position" />
		                              		///     of the collection that either returns. <see langword="null" /> when the parameter has neither.
		                              		/// </summary>
		                              		/// <param name="parameter">The test parameter.</param>
		                              		/// <param name="position">The position of the element of the collection in the test case.</param>
		                              		/// <param name="count">
		                              		///     The number of elements of the collection when the test cases were created, <c>0</c> when the parameter takes
		                              		///     one value, or <c>-1</c> when the collection could not be read then, was empty or <see langword="null" />, so that the value that is returned decides.
		                              		/// </param>
		                              		public static global::System.Func<object?>? GetValueFrom(global::System.Reflection.ParameterInfo parameter,
		                              			int position, int count)
		                              		{
		                              			global::System.Func<object?> read;
		                              			string source;
		                              			string label;
		                              			switch (GetValueSource(parameter))
		                              			{
		                              				case global::Mockolate.IParameterValueProvider provider:
		                              					read = () => provider.ProvideValue(parameter);
		                              					source = $"value provider '{provider.GetType()}'";
		                              					label = "parameter";
		                              					break;
		                              				case ValueFromParameterAttribute valueFrom:
		                              					global::System.Reflection.MemberInfo member = GetValueMember(parameter, valueFrom);
		                              					read = () => ReadMember(member);
		                              					source = $"member '{valueFrom.MemberName}' of '{parameter.Member.DeclaringType}'";
		                              					label = "[ValueFrom] parameter";
		                              					break;
		                              				default:
		                              					return null;
		                              			}

		                              			if (count == 0)
		                              			{
		                              				return () => CheckValue(parameter, read(), $"The {source} returned", label);
		                              			}

		                              			// The collection is read again in each test case, so that the test case gets new instances.
		                              			return () =>
		                              			{
		                              				object? value = read();
		                              				if (!IsCollectionValue(parameter, value))
		                              				{
		                              					if (count > 0)
		                              					{
		                              						throw new global::Mockolate.Exceptions.MockException(
		                              							$"The {source} returned {(value is null ? "null" : $"a '{value.GetType()}'")} for the {label} '{parameter.Name}', but a collection of {count} values when the test cases were created.");
		                              					}

		                              					return CheckValue(parameter, value, $"The {source} returned", label);
		                              				}

		                              				global::System.Collections.Generic.List<object?> elements = new();
		                              				foreach (object? element in (global::System.Collections.IEnumerable)value!)
		                              				{
		                              					elements.Add(element);
		                              				}

		                              				// A test case would otherwise miss elements, or get the same one as another test case.
		                              				if (elements.Count != (count > 0 ? count : 1))
		                              				{
		                              					throw new global::Mockolate.Exceptions.MockException(elements.Count == 0
		                              						? $"The {source} returned no values for the {label} '{parameter.Name}'."
		                              						: count > 0
		                              							? $"The {source} returned {elements.Count} values for the {label} '{parameter.Name}', but {count} when the test cases were created."
		                              							: $"The {source} returned {elements.Count} values for the {label} '{parameter.Name}', but none when the test cases were created.");
		                              				}

		                              				return CheckValue(parameter, elements[position], $"The element at index {position} of the {source} is", label);
		                              			};
		                              		}

		                              		/// <summary>
		                              		///     Whether the <paramref name="value" /> is a collection of values of the <paramref name="parameter" />, which it
		                              		///     cannot take itself.
		                              		/// </summary>
		                              		private static bool IsCollectionValue(global::System.Reflection.ParameterInfo parameter, object? value)
		                              			=> value is global::System.Collections.IEnumerable && !parameter.ParameterType.IsInstanceOfType(value);

		                              		/// <summary>
		                              		///     The <see cref="global::Mockolate.IParameterValueProvider" /> or <see cref="ValueFromParameterAttribute" /> of the
		                              		///     <paramref name="parameter" />, or <see langword="null" /> when it has neither.
		                              		/// </summary>
		                              		private static object? GetValueSource(global::System.Reflection.ParameterInfo parameter)
		                              		{
		                              			object? source = null;
		                              			foreach (object attribute in parameter.GetCustomAttributes(false))
		                              			{
		                              				if (attribute is global::Mockolate.IParameterValueProvider or ValueFromParameterAttribute)
		                              				{
		                              					if (source is not null)
		                              					{
		                              						throw new global::Mockolate.Exceptions.MockException(
		                              							$"The parameter '{parameter.Name}' has more than one value provider or [ValueFrom].");
		                              					}

		                              					source = attribute;
		                              				}
		                              			}

		                              			return source;
		                              		}

		                              		private static global::System.Reflection.MemberInfo GetValueMember(global::System.Reflection.ParameterInfo parameter,
		                              			ValueFromParameterAttribute valueFrom)
		                              		{
		                              			string memberName = valueFrom.MemberName;
		                              			global::System.Type? testClass = parameter.Member.DeclaringType;
		                              			if (testClass is { ContainsGenericParameters: true, })
		                              			{
		                              				throw new global::Mockolate.Exceptions.MockException(
		                              					$"The [ValueFrom] parameter '{parameter.Name}' cannot read '{memberName}', because the test framework does not provide the type arguments of the generic test class '{testClass}'.");
		                              			}

		                              			if (FindValueMember(testClass, memberName) is not { } member)
		                              			{
		                              				throw new global::Mockolate.Exceptions.MockException(
		                              					$"The [ValueFrom] parameter '{parameter.Name}' needs a constant, static property or parameterless static method '{memberName}' in '{testClass}'.");
		                              			}

		                              			return member;
		                              		}

		                              		/// <summary>
		                              		///     Whether the <paramref name="member" /> returns a collection of values of the <paramref name="parameter" />
		                              		///     instead of one value: its type is a collection that the parameter cannot take.
		                              		/// </summary>
		                              		private static bool IsCollection(global::System.Reflection.ParameterInfo parameter,
		                              			global::System.Reflection.MemberInfo member)
		                              		{
		                              			global::System.Type memberType = member is global::System.Reflection.FieldInfo field
		                              				? field.FieldType
		                              				: ((global::System.Reflection.MethodInfo)member).ReturnType;
		                              			return !parameter.ParameterType.IsAssignableFrom(memberType) &&
		                              			       typeof(global::System.Collections.IEnumerable).IsAssignableFrom(memberType);
		                              		}

		                              		private static object? ReadMember(global::System.Reflection.MemberInfo member)
		                              		{
		                              			try
		                              			{
		                              				return member is global::System.Reflection.FieldInfo field
		                              					? field.GetValue(null)
		                              					: ((global::System.Reflection.MethodInfo)member).Invoke(null, null);
		                              			}
		                              			catch (global::System.Reflection.TargetInvocationException exception) when (exception.InnerException is not null)
		                              			{
		                              				global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
		                              				throw;
		                              			}
		                              		}

		                              		private static object? CheckValue(global::System.Reflection.ParameterInfo parameter, object? value, string description,
		                              			string label)
		                              		{
		                              			if (value is null
		                              				    ? parameter.ParameterType.IsValueType && global::System.Nullable.GetUnderlyingType(parameter.ParameterType) is null
		                              				    : !parameter.ParameterType.IsInstanceOfType(value))
		                              			{
		                              				throw new global::Mockolate.Exceptions.MockException(
		                              					$"{description} {(value is null ? "null" : $"a '{value.GetType()}'")}, which is not assignable to the {label} '{parameter.Name}' of type '{parameter.ParameterType}'.");
		                              			}

		                              			return value;
		                              		}

		                              		/// <summary>
		                              		///     The constant, the getter of the property or the parameterless method named <paramref name="memberName" />
		                              		///     of the <paramref name="testClass" /> or the first of its base classes that declares a non-private one, like
		                              		///     C# name lookup, or <see langword="null" /> when there is none, it is not static or it is a field that is
		                              		///     not constant.
		                              		/// </summary>
		                              #if NET5_0_OR_GREATER
		                              		[global::System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2070",
		                              			Justification = "The generated module initializer keeps the fields, properties and methods of every test class with a [ValueFrom] parameter and of its base classes.")]
		                              		[global::System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2075",
		                              			Justification = "The generated module initializer keeps the fields, properties and methods of every test class with a [ValueFrom] parameter and of its base classes.")]
		                              #endif
		                              		private static global::System.Reflection.MemberInfo? FindValueMember(global::System.Type? testClass, string memberName)
		                              		{
		                              			const global::System.Reflection.BindingFlags flags = global::System.Reflection.BindingFlags.Static |
		                              			                                                     global::System.Reflection.BindingFlags.Instance |
		                              			                                                     global::System.Reflection.BindingFlags.Public |
		                              			                                                     global::System.Reflection.BindingFlags.NonPublic |
		                              			                                                     global::System.Reflection.BindingFlags.DeclaredOnly;
		                              			for (global::System.Type? type = testClass; type is not null; type = type.BaseType)
		                              			{
		                              				foreach (global::System.Reflection.FieldInfo field in type.GetFields(flags))
		                              				{
		                              					if (field.Name == memberName && (type == testClass || !field.IsPrivate) &&
		                              					    !field.IsDefined(typeof(global::System.Runtime.CompilerServices.CompilerGeneratedAttribute), false))
		                              					{
		                              						return field.IsLiteral || field.IsDefined(typeof(global::System.Runtime.CompilerServices.DecimalConstantAttribute), false)
		                              							? field
		                              							: null;
		                              					}
		                              				}

		                              				foreach (global::System.Reflection.PropertyInfo property in type.GetProperties(flags))
		                              				{
		                              					if (property.Name == memberName && property.GetMethod is { } getter &&
		                              					    property.GetIndexParameters().Length == 0 && (type == testClass || !getter.IsPrivate))
		                              					{
		                              						return getter.IsStatic ? getter : null;
		                              					}
		                              				}

		                              				foreach (global::System.Reflection.MethodInfo method in type.GetMethods(flags))
		                              				{
		                              					if (method.Name == memberName && !method.IsSpecialName && !method.IsGenericMethodDefinition &&
		                              					    method.GetParameters().Length == 0 && (type == testClass || !method.IsPrivate))
		                              					{
		                              						return method.IsStatic ? method : null;
		                              					}
		                              				}
		                              			}

		                              			return null;
		                              		}

		                              #if MOCKOLATE_NUNIT || MOCKOLATE_MSTEST
		                              		/// <summary>
		                              		///     The name of a test case. It contains the given arguments and, for a parameter whose value provider or
		                              		///     <see cref="ValueFromParameterAttribute" /> member returns a collection, the index of its element, but no created
		                              		///     value, because formatting a mock would call its members before the test starts.
		                              		/// </summary>
		                              		public static string GetDisplayName(string name, object?[] arguments,
		                              			global::System.Reflection.ParameterInfo[] parameters, int[]? positions, int[]? counts)
		                              		{
		                              			global::System.Collections.Generic.List<string> items = new(global::System.Array.ConvertAll(arguments, FormatValue));
		                              			for (int index = arguments.Length; positions is not null && counts is not null && index < parameters.Length; index++)
		                              			{
		                              				// Only a parameter with a counted collection has a positive count, so it has a single value source.
		                              				if (counts[index] <= 0)
		                              				{
		                              					continue;
		                              				}

		                              				string source;
		                              				object? valueSource = GetValueSource(parameters[index]);
		                              				if (valueSource is ValueFromParameterAttribute valueFrom)
		                              				{
		                              					source = valueFrom.MemberName;
		                              				}
		                              				else
		                              				{
		                              					// A generic attribute such as OneOfAttribute`1 is named OneOf.
		                              					source = valueSource?.GetType().Name.Split('`')[0] ?? "";
		                              					if (source.EndsWith("Attribute", global::System.StringComparison.Ordinal))
		                              					{
		                              						source = source.Substring(0, source.Length - "Attribute".Length);
		                              					}
		                              				}

		                              				items.Add($"{parameters[index].Name}: {source}[{positions[index]}]");
		                              			}

		                              			return items.Count == 0 ? name : $"{name}({string.Join(", ", items)})";
		                              		}

		                              		private static string FormatValue(object? value)
		                              		{
		                              			global::System.Globalization.CultureInfo culture = global::System.Globalization.CultureInfo.InvariantCulture;
		                              			switch (value)
		                              			{
		                              				case null:
		                              					return "null";
		                              				case string text:
		                              					return $"\"{Escape(text, '"')}\"";
		                              				case char character:
		                              					return $"'{Escape(character.ToString(), '\'')}'";
		                              				case bool flag:
		                              					return flag ? "true" : "false";
		                              				case long number:
		                              					return number.ToString(culture) + "L";
		                              				case ulong number:
		                              					return number.ToString(culture) + "UL";
		                              				case uint number:
		                              					return number.ToString(culture) + "U";
		                              				case float number when float.IsNaN(number) || float.IsInfinity(number):
		                              					return float.IsNaN(number) ? "float.NaN" : number > 0 ? "float.PositiveInfinity" : "float.NegativeInfinity";
		                              				case float number:
		                              					return number.ToString("R", culture) + "F";
		                              				case double number when double.IsNaN(number) || double.IsInfinity(number):
		                              					return double.IsNaN(number) ? "double.NaN" : number > 0 ? "double.PositiveInfinity" : "double.NegativeInfinity";
		                              				case double number:
		                              					return number.ToString("R", culture) + "D";
		                              				case decimal number:
		                              					return number.ToString(culture) + "M";
		                              				case global::System.Array array:
		                              					string[] items = new string[array.Length];
		                              					for (int index = 0; index < items.Length; index++)
		                              					{
		                              						items[index] = FormatValue(array.GetValue(index));
		                              					}

		                              					return $"[{string.Join(", ", items)}]";
		                              				case global::System.Enum enumValue:
		                              					return $"{enumValue.GetType().Name}.{enumValue}";
		                              				case global::System.IFormattable formattable:
		                              					return formattable.ToString(null, culture);
		                              				default:
		                              					return value.ToString() ?? "null";
		                              			}
		                              		}

		                              		private static string Escape(string text, char quote)
		                              		{
		                              			global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder(text.Length);
		                              			foreach (char character in text)
		                              			{
		                              				switch (character)
		                              				{
		                              					case '\\': builder.Append("\\\\"); break;
		                              					case '\0': builder.Append("\\0"); break;
		                              					case '\n': builder.Append("\\n"); break;
		                              					case '\r': builder.Append("\\r"); break;
		                              					case '\t': builder.Append("\\t"); break;
		                              					default:
		                              						if (character == quote)
		                              						{
		                              							builder.Append('\\').Append(character);
		                              						}
		                              						else if (char.IsControl(character))
		                              						{
		                              							builder.Append("\\u").Append(((int)character).ToString("x4", global::System.Globalization.CultureInfo.InvariantCulture));
		                              						}
		                              						else
		                              						{
		                              							builder.Append(character);
		                              						}

		                              						break;
		                              				}
		                              			}

		                              			return builder.ToString();
		                              		}
		                              #endif

		                              		public object?[] Create()
		                              		{
		                              			for (int index = 0; index < _arguments.Length; index++)
		                              			{
		                              				_values[index] = _arguments[index];
		                              				_states[index] = 2;
		                              			}

		                              			for (int index = 0; index < _types.Length; index++)
		                              			{
		                              				if (_getAsDefaultTypes(index) is { } otherTypes)
		                              				{
		                              					_asDefaultTypes[index] = otherTypes;
		                              					UseAsDefault(index, _types[index]);
		                              					foreach (global::System.Type? otherType in otherTypes)
		                              					{
		                              						if (otherType is null || !otherType.IsAssignableFrom(_types[index]))
		                              						{
		                              							throw new global::Mockolate.Exceptions.MockException(
		                              								$"The [AsDefault] parameter '{_names[index]}' of type '{_types[index]}' is not assignable to '{otherType?.ToString() ?? "null"}'.");
		                              						}

		                              						UseAsDefault(index, otherType);
		                              					}
		                              				}
		                              			}

		                              			for (int index = 0; index < _types.Length; index++)
		                              			{
		                              				GetOrCreate(index);
		                              			}

		                              			return _values;
		                              		}

		                              		/// <summary>
		                              		///     The parameter is created on the first request. While it is being created, the previous default values
		                              		///     apply, so that its own creation does not recurse.
		                              		/// </summary>
		                              		private void UseAsDefault(int index, global::System.Type type)
		                              		{
		                              			global::Mockolate.MockBehavior previous = _behavior ?? global::Mockolate.MockBehavior.Default;
		                              			_behavior = previous.WithDefaultValueFor(new global::Mockolate.DefaultValueFactory(
		                              				candidate => candidate == type,
		                              				(_, parameters) => _states[index] == 1
		                              					? previous.DefaultValue.GenerateValue(type, parameters)
		                              					: GetOrCreate(index)));
		                              		}

		                              		private object? GetOrCreate(int index)
		                              		{
		                              			if (_states[index] == 2)
		                              			{
		                              				return _values[index];
		                              			}

		                              			_states[index] = 1;
		                              			global::Mockolate.Internals.MockArgumentResolver resolve =
		                              				(global::System.Type type, string parameterName, out object? value) =>
		                              					TryResolve(type, parameterName, index, out value);
		                              			object? created;
		                              			if (_getValueFrom(index) is { } valueFrom)
		                              			{
		                              				created = valueFrom();
		                              			}
		                              			else if (_isDeferredParameter(index))
		                              			{
		                              				if (!global::Mockolate.Internals.MockDataSource.TryCreateDeferred(_assembly, _types[index], _behavior,
		                              					    resolve, out created))
		                              				{
		                              					throw new global::Mockolate.Exceptions.MockException(
		                              						$"Mockolate cannot create the [Deferred] parameter '{_names[index]}' of type '{_types[index]}'. Only a Func<T> of a type that Mockolate can create can be deferred.");
		                              				}
		                              			}
		                              			else if (!global::Mockolate.Internals.MockDataSource.TryCreate(_assembly, _types[index], _behavior,
		                              				         resolve, out created))
		                              			{
		                              				throw new global::Mockolate.Exceptions.MockException(
		                              					$"Mockolate cannot create the parameter '{_names[index]}' of type '{_types[index]}'. Pass it as an argument, or register a default value for its type through AutoMockArgumentsAttribute.DefaultBehavior.");
		                              			}

		                              			_values[index] = created;
		                              			_states[index] = 2;
		                              			return created;
		                              		}

		                              		// Given arguments are not shared: a value like 4 would otherwise reach every int of every class under test.
		                              		// Neither is a deferred factory, which is not a mock that the test can set up.
		                              		private bool IsNotShared(int index)
		                              			=> index < _arguments.Length ||
		                              			   (_isNotShared[index] ??= _isNotSharedParameter(index) || _isDeferredParameter(index));

		                              		/// <summary>
		                              		///     The shared test parameter of the <paramref name="type" />, or the [AsDefault] parameter for it; the
		                              		///     <paramref name="parameterName" /> of the constructor parameter decides between several of them, and must
		                              		///     match for a value type or a string. A parameter that is being created is no candidate, so that two classes
		                              		///     can depend on each other's type.
		                              		/// </summary>
		                              		private bool TryResolve(global::System.Type type, string parameterName, int requester, out object? value)
		                              		{
		                              			global::System.Collections.Generic.List<int> candidates = new();
		                              			for (int index = 0; index < _types.Length; index++)
		                              			{
		                              				if (index != requester && _states[index] != 1 &&
		                              				    (_types[index] == type || (_asDefaultTypes[index] is { } otherTypes &&
		                              				                               global::System.Array.IndexOf(otherTypes, type) >= 0)) &&
		                              				    !IsNotShared(index))
		                              				{
		                              					candidates.Add(index);
		                              				}
		                              			}

		                              			if (type.IsValueType || type == typeof(string))
		                              			{
		                              				// A value is only shared by name: a value like 0 would otherwise reach every int of every class under test.
		                              				candidates = candidates.FindAll(index =>
		                              					string.Equals(_names[index], parameterName, global::System.StringComparison.OrdinalIgnoreCase));
		                              			}

		                              			if (candidates.Count > 1)
		                              			{
		                              				global::System.Collections.Generic.List<int> named = candidates.FindAll(index =>
		                              					string.Equals(_names[index], parameterName, global::System.StringComparison.OrdinalIgnoreCase));
		                              				if (named.Count != 1)
		                              				{
		                              					string names = string.Join(", ", candidates.ConvertAll(index => $"'{_names[index]}'"));
		                              					throw new global::Mockolate.Exceptions.MockException(
		                              						$"The constructor parameter '{parameterName}' of type '{type}' matches the test parameters {names}; name one of them '{parameterName}' or mark the others [NotShared].");
		                              				}

		                              				candidates = named;
		                              			}

		                              			if (candidates.Count == 1)
		                              			{
		                              				value = GetOrCreate(candidates[0]);
		                              				return true;
		                              			}

		                              			value = null;
		                              			return false;
		                              		}
		                              	}
		                              }
		                              #nullable disable
		                              #endif

		                              """).ToString();

#pragma warning disable MA0028 // Replace string interpolation with multiple Append calls or use an interpolated string
	private static string AutoMockArgumentsAttribute(string condition, string @namespace, string timing, string baseType,
		string members)
		=> InitializeBuilder().Append($$"""
		                                #if {{condition}}
		                                #nullable enable
		                                namespace Mockolate.Integrations.{{@namespace}}
		                                {
		                                	/// <summary>
		                                	///     Passes the <see cref="Arguments" /> to the first parameters of the test method and fills every remaining
		                                	///     parameter: an interface, delegate or abstract class gets a mock, a class gets a mock that forwards to its real
		                                	///     implementation, and a sealed class or record a real instance. Their constructor dependencies are mocks, and
		                                	///     other values come from the default values of the behavior.
		                                	/// </summary>
		                                	/// <remarks>
		                                	///     A constructor dependency of a class under test gets the argument of the test parameter of the same type, so the
		                                	///     test can set up and verify the mock that the class under test uses. When several test parameters have the type,
		                                	///     the one with the name of the constructor parameter (ignoring case) is used; a value type or string is only
		                                	///     shared with a constructor parameter of its name. The given arguments and a <see cref="NotSharedAttribute" />
		                                	///     parameter are not shared. An <see cref="AsDefaultAttribute" /> parameter is the default value of its type and
		                                	///     of the types it names for all mocks, and is also shared with constructor dependencies of the types it names.
		                                	///     Each attribute on a method is one test case, or one for each combination of the elements of the collections
		                                	///     that the value providers and <see cref="ValueFromAttribute" /> members of the parameters return.
		                                	/// </remarks>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Method, AllowMultiple = true)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class AutoMockArgumentsAttribute
		                                		: {{baseType}}, global::Mockolate.Internals.IMockDataSource
		                                	{
		                                		/// <summary>
		                                		///     Fills every parameter of the test method, or the parameters after the given <paramref name="arguments" />.
		                                		/// </summary>
		                                		/// <param name="arguments">The arguments of the first parameters of the test method.</param>
		                                		public AutoMockArgumentsAttribute(params object?[]? arguments)
		                                		{
		                                			// A single null argument binds to the array itself.
		                                			Arguments = arguments ?? new object?[] { null, };
		                                		}

		                                		/// <summary>
		                                		///     The arguments of the first parameters of the test method.
		                                		/// </summary>
		                                		public object?[] Arguments { get; }

		                                		/// <summary>
		                                		///     Provides the behavior of the created mocks and of the values that are neither mocked nor given, each time
		                                		///     the arguments are created. <see langword="null" /> stands for the default behavior.
		                                		/// </summary>
		                                		/// <remarks>
		                                		///     Assign it in a module initializer: {{timing}}
		                                		///     so neither a hook nor a thread-static or async-local value set there reliably takes effect.
		                                		/// </remarks>
		                                		public static global::System.Func<global::Mockolate.MockBehavior?> DefaultBehavior { get; set; } = static () => null;

		                                {{members}}
		                                	}

		                                	/// <summary>
		                                	///     Excludes the test parameter from the arguments that <see cref="AutoMockArgumentsAttribute" /> shares with the
		                                	///     classes under test, so that they get their own instances.
		                                	/// </summary>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class NotSharedAttribute : global::Mockolate.Integrations.NotSharedParameterAttribute
		                                	{
		                                	}

		                                	/// <summary>
		                                	///     Makes a <see cref="global::System.Func{TResult}" /> test parameter create a new value of its result type
		                                	///     each time the test calls it, like <see cref="AutoMockArgumentsAttribute" /> creates a parameter of that type,
		                                	///     with the arguments of the other parameters. The test can set up these mocks before it creates the class
		                                	///     under test. The parameter is not shared with the classes under test.
		                                	/// </summary>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class DeferredAttribute : global::Mockolate.Integrations.DeferredParameterAttribute
		                                	{
		                                	}

		                                	/// <summary>
		                                	///     Takes the value of the test parameter from a constant, static property or parameterless static method of
		                                	///     the test class, once per test case, instead of letting <see cref="AutoMockArgumentsAttribute" /> create it.
		                                	///     When the member returns a collection that the parameter cannot take, each element is one test case, and the
		                                	///     member is also read when the test cases are created, to count them. The value is shared with the classes
		                                	///     under test like a created parameter.
		                                	/// </summary>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class ValueFromAttribute : global::Mockolate.Integrations.ValueFromParameterAttribute
		                                	{
		                                		/// <param name="memberName">The name of the constant, static property or parameterless static method, e.g. <c>nameof(Rule)</c>.</param>
		                                		public ValueFromAttribute(string memberName) : base(memberName)
		                                		{
		                                		}
		                                	}

		                                	/// <summary>
		                                	///     Makes the test parameter the default value of its exact type and of the given <c>types</c> for all mocks
		                                	///     that <see cref="AutoMockArgumentsAttribute" /> creates for the test case, so that their members without a
		                                	///     setup return it, also wrapped in a task. A constructor parameter of one of the given <c>types</c> receives
		                                	///     it, like one of its own type.
		                                	/// </summary>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class AsDefaultAttribute : global::Mockolate.Integrations.AsDefaultParameterAttribute
		                                	{
		                                		/// <param name="types">The other types for which the test parameter is used, e.g. the interfaces it implements.</param>
		                                		public AsDefaultAttribute(params global::System.Type[]? types) : base(types)
		                                		{
		                                		}
		                                	}
		                                #if NET7_0_OR_GREATER

		                                	/// <inheritdoc cref="AsDefaultAttribute" />
		                                	/// <typeparam name="T1">Another type for which the test parameter is used.</typeparam>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class AsDefaultAttribute<T1> : global::Mockolate.Integrations.AsDefaultParameterAttribute
		                                	{
		                                		/// <inheritdoc cref="AsDefaultAttribute{T1}" />
		                                		public AsDefaultAttribute() : base(new[] { typeof(T1), })
		                                		{
		                                		}
		                                	}

		                                	/// <inheritdoc cref="AsDefaultAttribute" />
		                                	/// <typeparam name="T1">Another type for which the test parameter is used.</typeparam>
		                                	/// <typeparam name="T2">Another type for which the test parameter is used.</typeparam>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class AsDefaultAttribute<T1, T2> : global::Mockolate.Integrations.AsDefaultParameterAttribute
		                                	{
		                                		/// <inheritdoc cref="AsDefaultAttribute{T1, T2}" />
		                                		public AsDefaultAttribute() : base(new[] { typeof(T1), typeof(T2), })
		                                		{
		                                		}
		                                	}

		                                	/// <inheritdoc cref="AsDefaultAttribute" />
		                                	/// <typeparam name="T1">Another type for which the test parameter is used.</typeparam>
		                                	/// <typeparam name="T2">Another type for which the test parameter is used.</typeparam>
		                                	/// <typeparam name="T3">Another type for which the test parameter is used.</typeparam>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class AsDefaultAttribute<T1, T2, T3> : global::Mockolate.Integrations.AsDefaultParameterAttribute
		                                	{
		                                		/// <inheritdoc cref="AsDefaultAttribute{T1, T2, T3}" />
		                                		public AsDefaultAttribute() : base(new[] { typeof(T1), typeof(T2), typeof(T3), })
		                                		{
		                                		}
		                                	}

		                                	/// <inheritdoc cref="AsDefaultAttribute" />
		                                	/// <typeparam name="T1">Another type for which the test parameter is used.</typeparam>
		                                	/// <typeparam name="T2">Another type for which the test parameter is used.</typeparam>
		                                	/// <typeparam name="T3">Another type for which the test parameter is used.</typeparam>
		                                	/// <typeparam name="T4">Another type for which the test parameter is used.</typeparam>
		                                	[global::System.AttributeUsage(global::System.AttributeTargets.Parameter)]
		                                	[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
		                                	[global::Microsoft.CodeAnalysis.Embedded]
		                                	internal sealed class AsDefaultAttribute<T1, T2, T3, T4> : global::Mockolate.Integrations.AsDefaultParameterAttribute
		                                	{
		                                		/// <inheritdoc cref="AsDefaultAttribute{T1, T2, T3, T4}" />
		                                		public AsDefaultAttribute() : base(new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), })
		                                		{
		                                		}
		                                	}
		                                #endif
		                                }
		                                #nullable disable
		                                #endif

		                                """).ToString();
#pragma warning restore MA0028
}

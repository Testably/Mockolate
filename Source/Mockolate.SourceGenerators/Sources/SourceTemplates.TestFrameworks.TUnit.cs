namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     The <c>AutoMockArguments</c> attribute for TUnit.
	/// </summary>
	/// <remarks>
	///     The settings of a test case are applied by the event receivers of the attribute. Before TUnit calls them only for
	///     the attribute that created the test case, each test case marks its attribute in the state bag of the test. TUnit
	///     creates the arguments once for all attempts of a retry, so the attribute replaces them when a further attempt
	///     starts.
	/// </remarks>
	public static string AutoMockArgumentsForTUnit()
		=> AutoMockArgumentsAttribute("MOCKOLATE_TUNIT", "TUnit", "TUnit creates the arguments before it runs any hook, and on another thread,",
			"global::TUnit.Core.UntypedDataSourceGeneratorAttribute, global::TUnit.Core.Interfaces.ITestDiscoveryEventReceiver, global::TUnit.Core.Interfaces.ITestRegisteredEventReceiver, global::TUnit.Core.Interfaces.ITestStartEventReceiver",
			"""
					private const string TestCaseKey = "Mockolate.AutoMockArguments.TestCase";

					/// <summary>
					///     Skips the test cases with this reason, like <c>ArgumentsAttribute.Skip</c>.
					/// </summary>
					public string? Skip { get; set; }

					/// <summary>
					///     The display name of the test cases, like <c>ArgumentsAttribute.DisplayName</c>. <c>$name</c> or <c>$arg1</c>,
					///     <c>$arg2</c>, ... stand for the argument of the parameter with that name or at that position. When the
					///     attribute runs several test cases for the elements of collections, each name ends with the index of its
					///     elements.
					/// </summary>
					public string? DisplayName { get; set; }

					/// <summary>
					///     The categories of the test cases, like <c>ArgumentsAttribute.Categories</c>.
					/// </summary>
					public string[]? Categories { get; set; }

					/// <inheritdoc />
					public int Order => 0;

					/// <inheritdoc />
					protected override global::System.Collections.Generic.IEnumerable<global::System.Func<object?[]?>> GenerateDataSources(
						global::TUnit.Core.DataGeneratorMetadata dataGeneratorMetadata)
					{
						// The attribute only applies to methods, so every member is a parameter.
						global::TUnit.Core.ParameterMetadata[] parameters = global::System.Array.ConvertAll(
							dataGeneratorMetadata.MembersToGenerate, member => (global::TUnit.Core.ParameterMetadata)member);
						global::System.Type[] types = global::System.Array.ConvertAll(parameters, parameter => parameter.Type);
						string[] names = global::System.Array.ConvertAll(parameters, parameter => parameter.Name);
						// The attribute is generated into every test assembly, next to the code that creates the parameters.
						global::System.Reflection.Assembly assembly = typeof(AutoMockArgumentsAttribute).Assembly;
						// Only a parameter that could be shared or has a value source needs its reflection info, which older versions
						// of TUnit can lack.
						global::System.Reflection.ParameterInfo?[] reflectionInfos = global::System.Array.ConvertAll(parameters,
							parameter => (global::System.Reflection.ParameterInfo?)parameter.ReflectionInfo);
						int[][] cases = global::Mockolate.Integrations.AutoMockRow.GetCases(reflectionInfos, Arguments.Length, out int[] counts);
						foreach (int[] positions in cases)
						{
							global::System.Func<object?[]> create = () => new global::Mockolate.Integrations.AutoMockRow(assembly, types, names,
								index => parameters[index].ReflectionInfo is { } reflectionInfo &&
								         global::System.Reflection.CustomAttributeExtensions.IsDefined(reflectionInfo,
									         typeof(global::Mockolate.Integrations.NotSharedParameterAttribute), false),
								index => parameters[index].ReflectionInfo is { } reflectionInfo &&
								         global::System.Reflection.CustomAttributeExtensions.IsDefined(reflectionInfo,
									         typeof(global::Mockolate.Integrations.DeferredParameterAttribute), false),
								index => parameters[index].ReflectionInfo is { } reflectionInfo
									? global::Mockolate.Integrations.AutoMockRow.GetAsDefaultTypes(reflectionInfo)
									: null,
								index => parameters[index].ReflectionInfo is { } reflectionInfo
									? global::Mockolate.Integrations.AutoMockRow.GetValueFrom(reflectionInfo, positions[index], counts[index])
									: null,
								Arguments, DefaultBehavior?.Invoke()).Create();
							yield return () =>
							{
								// Marks every test case, so that no other attribute takes it for its own.
								dataGeneratorMetadata.TestBuilderContext.Current.StateBag[TestCaseKey] =
									new TestCase(this, reflectionInfos, positions, counts, create);

								return create();
							};
						}
					}

					/// <inheritdoc />
					public global::System.Threading.Tasks.ValueTask OnTestDiscovered(global::TUnit.Core.DiscoveredTestContext context)
					{
						if (GetTestCase(context.TestContext) is not { } testCase)
						{
							return default;
						}

						foreach (string category in Categories ?? global::System.Array.Empty<string>())
						{
							context.AddCategory(category);
						}

						if (!string.IsNullOrEmpty(DisplayName))
						{
							context.SetDisplayName(global::Mockolate.Integrations.AutoMockRow.GetDisplayName(
								SubstituteArguments(DisplayName!, context), null, global::System.Array.Empty<object?>(),
								testCase.Parameters, testCase.Positions, testCase.Counts));
						}

						return default;
					}

					/// <inheritdoc />
					public global::System.Threading.Tasks.ValueTask OnTestRegistered(global::TUnit.Core.TestRegisteredContext context)
					{
						if (!string.IsNullOrEmpty(Skip) && GetTestCase(context.TestContext) is not null)
						{
							context.SetSkipped(Skip!);
						}

						return default;
					}

					/// <summary>
					///     Creates new arguments for a retry, because TUnit creates them only once for all attempts of a test case.
					/// </summary>
					/// <remarks>
					///     TUnit has no API to replace the arguments, but the array of the test details is the one that it passes to
					///     the test method in every attempt, so the created values are replaced in it and the given arguments are kept.
					///     The new values are not initialized like TUnit does for the values of the first attempt, because TUnit
					///     versions differ in whether they would initialize them again.
					/// </remarks>
					public global::System.Threading.Tasks.ValueTask OnTestStart(global::TUnit.Core.TestContext context)
					{
						if (context.Execution.CurrentRetryAttempt > 0 && GetTestCase(context) is { } testCase)
						{
							object?[] arguments = context.Metadata.TestDetails.TestMethodArguments;
							object?[] created = testCase.Create();
							for (int index = Arguments.Length; index < created.Length && index < arguments.Length; index++)
							{
								arguments[index] = created[index];
							}
						}

						return default;
					}

					private TestCase? GetTestCase(global::TUnit.Core.TestContext testContext)
						=> testContext.StateBag.Items.TryGetValue(TestCaseKey, out object? value) &&
						   value is TestCase testCase && ReferenceEquals(testCase.Attribute, this)
							? testCase
							: null;

					/// <summary>
					///     Replaces <c>$arg1</c>, <c>$arg2</c>, ... and then <c>$name</c> of each parameter with its formatted argument,
					///     but not where an identifier continues, like TUnit does.
					/// </summary>
					private static string SubstituteArguments(string displayName, global::TUnit.Core.DiscoveredTestContext context)
					{
						object?[] arguments = context.TestDetails.TestMethodArguments;
						global::TUnit.Core.ParameterMetadata[] parameters = context.TestDetails.MethodMetadata.Parameters;
						for (int index = 0; index < arguments.Length && displayName.IndexOf('$') >= 0; index++)
						{
							displayName = Replace(displayName, $"$arg{index + 1}", arguments[index], context);
						}

						for (int index = 0; index < arguments.Length && index < parameters.Length && displayName.IndexOf('$') >= 0; index++)
						{
							displayName = Replace(displayName, $"${parameters[index].Name}", arguments[index], context);
						}

						return displayName;
					}

					private static string Replace(string text, string placeholder, object? argument,
						global::TUnit.Core.DiscoveredTestContext context)
					{
						global::System.Text.StringBuilder builder = new();
						int start = 0;
						for (int index = text.IndexOf(placeholder, global::System.StringComparison.Ordinal); index >= 0;
						     index = text.IndexOf(placeholder, start, global::System.StringComparison.Ordinal))
						{
							int end = index + placeholder.Length;
							builder.Append(text, start, index - start);
							builder.Append(end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] == '_')
								? placeholder
								: global::TUnit.Core.Helpers.ArgumentFormatter.Format(argument, context.ArgumentDisplayFormatters));
							start = end;
						}

						return builder.Append(text, start, text.Length - start).ToString();
					}

					/// <summary>
					///     The attribute that created a test case, the positions and counts of the elements of its parameters when
					///     it created several test cases, and the factory that creates its arguments.
					/// </summary>
					private sealed class TestCase(AutoMockArgumentsAttribute attribute,
						global::System.Reflection.ParameterInfo?[] parameters, int[] positions, int[] counts,
						global::System.Func<object?[]> create)
					{
						public AutoMockArgumentsAttribute Attribute { get; } = attribute;
						public global::System.Reflection.ParameterInfo?[] Parameters { get; } = parameters;
						public int[] Positions { get; } = positions;
						public int[] Counts { get; } = counts;
						public global::System.Func<object?[]> Create { get; } = create;
					}
			""");
}

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     The <c>AutoMockArguments</c> attribute for xUnit v2, which a project that also references xUnit v3 does not get.
	/// </summary>
	public static string AutoMockArgumentsForXunit2()
		=> AutoMockArgumentsAttribute("MOCKOLATE_XUNIT2 && !MOCKOLATE_XUNIT3", "Xunit", "xUnit can create the arguments during discovery, on another thread,",
			"global::Xunit.Sdk.DataAttribute", ParameterInfoArguments + """
			                                                            		/// <inheritdoc />
			                                                            		public override global::System.Collections.Generic.IEnumerable<object[]> GetData(
			                                                            			global::System.Reflection.MethodInfo testMethod)
			                                                            		{
			                                                            			global::System.Reflection.ParameterInfo[] parameters = testMethod.GetParameters();
			                                                            			int[][] cases = global::Mockolate.Integrations.AutoMockRow.GetCases(parameters, Arguments.Length, out int[] counts);
			                                                            			foreach (int[] positions in cases)
			                                                            			{
			                                                            				yield return CreateArguments(parameters, Arguments, positions, counts)!;
			                                                            			}
			                                                            		}
			                                                            """);

	/// <summary>
	///     The <c>AutoMockArguments</c> attribute for xUnit v3.
	/// </summary>
	public static string AutoMockArgumentsForXunit3()
		=> AutoMockArgumentsAttribute("MOCKOLATE_XUNIT3", "Xunit", "xUnit creates the arguments before it runs the test, possibly on another thread,",
			"global::Xunit.v3.DataAttribute", ParameterInfoArguments + """
			                                                           		/// <inheritdoc />
			                                                           		public override global::System.Threading.Tasks.ValueTask<global::System.Collections.Generic.IReadOnlyCollection<global::Xunit.ITheoryDataRow>> GetData(
			                                                           			global::System.Reflection.MethodInfo testMethod, global::Xunit.Sdk.DisposalTracker disposalTracker)
			                                                           		{
			                                                           			global::System.Reflection.ParameterInfo[] parameters = testMethod.GetParameters();
			                                                           			// Like xUnit's InlineData, each row takes every setting of the attribute that the version of xUnit knows.
			                                                           #if MOCKOLATE_XUNIT3_LABEL
			                                                           			int[][] cases = global::Mockolate.Integrations.AutoMockRow.GetCases(parameters, Arguments.Length, out int[] counts,
			                                                           				out object?[]?[] elements);
			                                                           			string?[]?[] values = global::Mockolate.Integrations.AutoMockRow.FormatValues(elements,
			                                                           				global::Mockolate.Integrations.AutoMockRow.FormatValue);
			                                                           			return new global::System.Threading.Tasks.ValueTask<global::System.Collections.Generic.IReadOnlyCollection<global::Xunit.ITheoryDataRow>>(
			                                                           				global::System.Array.ConvertAll(cases, positions => ConvertDataRow(
			                                                           					new global::Xunit.TheoryDataRow(CreateArguments(parameters, Arguments, positions, counts))
			                                                           					{
			                                                           						Label = GetLabel(parameters, positions, counts, values),
			                                                           					})));
			                                                           #else
			                                                           			int[][] cases = global::Mockolate.Integrations.AutoMockRow.GetCases(parameters, Arguments.Length, out int[] counts);
			                                                           			return new global::System.Threading.Tasks.ValueTask<global::System.Collections.Generic.IReadOnlyCollection<global::Xunit.ITheoryDataRow>>(
			                                                           				global::System.Array.ConvertAll(cases, positions => ConvertDataRow(CreateArguments(parameters, Arguments, positions, counts))));
			                                                           #endif
			                                                           		}
			                                                           #if MOCKOLATE_XUNIT3_LABEL

			                                                           		/// <summary>
			                                                           		///     The label of a test case, which xUnit shows after the name of the test in place of the formatted arguments:
			                                                           		///     the given arguments, or the <c>Label</c> of the attribute in their place, and the value or index of each
			                                                           		///     element of a collection, each after the name of its parameter.
			                                                           		/// </summary>
			                                                           		/// <remarks>
			                                                           		///     xUnit formats the arguments of a test case without a label. For an argument whose type does not override
			                                                           		///     <c>ToString</c>, such as a class under test, it calls the getters of all public properties, which would run code
			                                                           		///     of the class under test and record interactions on its mocks before the test starts.
			                                                           		/// </remarks>
			                                                           		private string GetLabel(global::System.Reflection.ParameterInfo[] parameters, int[] positions, int[] counts,
			                                                           			string?[]?[] values)
			                                                           		{
			                                                           			// An empty label of the attribute hides the given arguments; the parameters of these have no counted collection.
			                                                           			object?[] given = new object?[Label is null ? global::System.Math.Min(Arguments.Length, parameters.Length) : 0];
			                                                           			for (int index = 0; index < given.Length; index++)
			                                                           			{
			                                                           				given[index] = parameters[index].Name + ": " + global::Mockolate.Integrations.AutoMockRow.FormatValue(Arguments[index]);
			                                                           			}

			                                                           			// The given arguments are already formatted, because xUnit shows each one after the name of its parameter.
			                                                           			return string.Join(", ", global::Mockolate.Integrations.AutoMockRow.DescribeArguments(
			                                                           				string.IsNullOrEmpty(Label) ? null : Label, given, parameters, positions, counts, values,
			                                                           				static name => (string)name!));
			                                                           		}
			                                                           #endif

			                                                           		/// <summary>
			                                                           		///     Mocks cannot be serialized, so the arguments are created when the test runs.
			                                                           		/// </summary>
			                                                           		public override bool SupportsDiscoveryEnumeration()
			                                                           			=> false;
			                                                           """);
}

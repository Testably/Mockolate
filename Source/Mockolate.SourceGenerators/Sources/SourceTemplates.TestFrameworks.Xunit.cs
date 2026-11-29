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
			                                                           			int[][] cases = global::Mockolate.Integrations.AutoMockRow.GetCases(parameters, Arguments.Length, out int[] counts);
			                                                           			// Like xUnit's InlineData, each row takes every setting of the attribute that the version of xUnit knows.
			                                                           			return new global::System.Threading.Tasks.ValueTask<global::System.Collections.Generic.IReadOnlyCollection<global::Xunit.ITheoryDataRow>>(
			                                                           				global::System.Array.ConvertAll(cases, positions => ConvertDataRow(CreateArguments(parameters, Arguments, positions, counts))));
			                                                           		}

			                                                           		/// <summary>
			                                                           		///     Mocks cannot be serialized, so the arguments are created when the test runs.
			                                                           		/// </summary>
			                                                           		public override bool SupportsDiscoveryEnumeration()
			                                                           			=> false;
			                                                           """);
}

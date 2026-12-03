namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     The <c>AutoMockArguments</c> attribute for MSTest, which is used on a <c>[TestMethod]</c> like <c>[DataRow]</c>.
	/// </summary>
	/// <remarks>
	///     MSTest v3 folds the test cases of the attribute, because a runner that saves the test cases would otherwise serialize
	///     their values. MSTest v4 moved this option to <c>TestMethodAttribute.UnfoldingStrategy</c> and
	///     <c>TestDataSourceOptionsAttribute</c>, which a test project sets.
	/// </remarks>
	public static string AutoMockArgumentsForMSTest()
		=> AutoMockArgumentsAttribute("MOCKOLATE_MSTEST", "MSTest", "MSTest can create the arguments during discovery,",
			"""
			global::System.Attribute,
			#if MOCKOLATE_MSTEST3
					global::Microsoft.VisualStudio.TestTools.UnitTesting.ITestDataSourceUnfoldingCapability,
			#endif
			#if !MOCKOLATE_MSTEST3 || MOCKOLATE_MSTEST_IGNORE
					global::Microsoft.VisualStudio.TestTools.UnitTesting.ITestDataSourceIgnoreCapability,
			#endif
					global::Microsoft.VisualStudio.TestTools.UnitTesting.ITestDataSource
			""", ParameterInfoArguments + """
			                         		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<object?[], TestCase> TestCases = new();

			                         		/// <summary>
			                         		///     The name of the test cases in the test results, instead of the name of the test method and the given
			                         		///     arguments, like <c>DataRowAttribute.DisplayName</c>. When the attribute runs several test cases for the
			                         		///     elements of collections, each name ends with the index of its elements.
			                         		/// </summary>
			                         		public string? DisplayName { get; set; }

			                         		/// <summary>
			                         		///     The text that replaces the given arguments in the name of the test cases, after the name of the test
			                         		///     method, like <c>DataRowAttribute.ArgumentsDisplayName</c>. A <see cref="DisplayName" /> takes precedence.
			                         		/// </summary>
			                         		public string? ArgumentsDisplayName { get; set; }
			                         #if !MOCKOLATE_MSTEST3 || MOCKOLATE_MSTEST_IGNORE

			                         		/// <summary>
			                         		///     The reason to ignore the test cases of the attribute, like <c>DataRowAttribute.IgnoreMessage</c>. A value
			                         		///     that is not <see langword="null" /> ignores them.
			                         		/// </summary>
			                         		public string? IgnoreMessage { get; set; }
			                         #endif

			                         		/// <inheritdoc />
			                         		public global::System.Collections.Generic.IEnumerable<object?[]> GetData(
			                         			global::System.Reflection.MethodInfo methodInfo)
			                         		{
			                         			global::System.Reflection.ParameterInfo[] parameters = methodInfo.GetParameters();
			                         			int[][] cases = global::Mockolate.Integrations.AutoMockRow.GetCases(parameters, Arguments.Length, out int[] counts,
			                         				out object?[]?[] elements);
			                         			string?[]?[] values = global::Mockolate.Integrations.AutoMockRow.FormatValues(elements,
			                         				global::Mockolate.Integrations.AutoMockRow.FormatValue);
			                         			foreach (int[] positions in cases)
			                         			{
			                         				object?[] data = CreateArguments(parameters, Arguments, positions, counts);
			                         				TestCases.Add(data, new TestCase(positions, counts, values));
			                         				yield return data;
			                         			}
			                         		}

			                         		/// <inheritdoc />
			                         		public string? GetDisplayName(global::System.Reflection.MethodInfo methodInfo, object?[]? data)
			                         		{
			                         			// MSTest passes the data of the row, unless it serialized it.
			                         			TestCase? testCase = null;
			                         			if (data is not null)
			                         			{
			                         				TestCases.TryGetValue(data, out testCase);
			                         			}

			                         			if (!string.IsNullOrWhiteSpace(DisplayName))
			                         			{
			                         				return global::Mockolate.Integrations.AutoMockRow.GetDisplayName(DisplayName!, null,
			                         					global::System.Array.Empty<object?>(), methodInfo.GetParameters(), testCase?.Positions, testCase?.Counts,
			                         					testCase?.Values, global::Mockolate.Integrations.AutoMockRow.FormatValue);
			                         			}

			                         			return global::Mockolate.Integrations.AutoMockRow.GetDisplayName(
			                         				global::System.Reflection.CustomAttributeExtensions
			                         					.GetCustomAttribute<global::Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute>(methodInfo, true)
			                         					?.DisplayName ?? methodInfo.Name,
			                         				string.IsNullOrWhiteSpace(ArgumentsDisplayName) ? null : ArgumentsDisplayName,
			                         				Arguments, methodInfo.GetParameters(), testCase?.Positions, testCase?.Counts, testCase?.Values,
			                         				global::Mockolate.Integrations.AutoMockRow.FormatValue);
			                         		}

			                         		/// <summary>
			                         		///     The positions of the values of the parameters of a test case, the numbers of elements of their collections
			                         		///     and the formatted values of these elements.
			                         		/// </summary>
			                         		private sealed class TestCase(int[] positions, int[] counts, string?[]?[] values)
			                         		{
			                         			public int[] Positions { get; } = positions;
			                         			public int[] Counts { get; } = counts;
			                         			public string?[]?[] Values { get; } = values;
			                         		}
			                         #if MOCKOLATE_MSTEST3

			                         		/// <summary>
			                         		///     Mocks cannot be serialized, so the arguments are created when the test runs.
			                         		/// </summary>
			                         		public global::Microsoft.VisualStudio.TestTools.UnitTesting.TestDataSourceUnfoldingStrategy UnfoldingStrategy
			                         			=> global::Microsoft.VisualStudio.TestTools.UnitTesting.TestDataSourceUnfoldingStrategy.Fold;
			                         #endif
			                         """);
}

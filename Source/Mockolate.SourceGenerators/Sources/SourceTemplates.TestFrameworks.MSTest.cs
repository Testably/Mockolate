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
			                         			string?[]?[] values = global::Mockolate.Integrations.AutoMockRow.FormatValues(elements, FormatValue);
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
			                         					testCase?.Values, FormatValue);
			                         			}

			                         			return global::Mockolate.Integrations.AutoMockRow.GetDisplayName(
			                         				global::System.Reflection.CustomAttributeExtensions
			                         					.GetCustomAttribute<global::Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute>(methodInfo, true)
			                         					?.DisplayName ?? methodInfo.Name,
			                         				string.IsNullOrWhiteSpace(ArgumentsDisplayName) ? null : ArgumentsDisplayName,
			                         				Arguments, methodInfo.GetParameters(), testCase?.Positions, testCase?.Counts, testCase?.Values, FormatValue);
			                         		}

			                         		/// <summary>
			                         		///     Formats the <paramref name="value" /> like MSTest 4 formats an argument of a <c>[DataRow]</c> in its name, but
			                         		///     independent of the current culture.
			                         		/// </summary>
			                         		private static string FormatValue(object? value)
			                         		{
			                         			switch (value)
			                         			{
			                         				case null:
			                         					return "null";
			                         				case string text:
			                         					return $"\"{Escape(text, '"')}\"";
			                         				case char character:
			                         					return $"'{Escape(character.ToString(), '\'')}'";
			                         				case global::System.Array array:
			                         					string[] items = new string[array.Length];
			                         					for (int index = 0; index < items.Length; index++)
			                         					{
			                         						items[index] = FormatValue(array.GetValue(index));
			                         					}

			                         					return $"[{string.Join(",", items)}]";
			                         				case global::System.IFormattable formattable:
			                         					return formattable.ToString(null, global::System.Globalization.CultureInfo.InvariantCulture);
			                         				default:
			                         					return value.ToString() ?? "";
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Escapes the <paramref name="text" /> like MSTest 4, which keeps only the surrogates that form a pair.
			                         		/// </summary>
			                         		private static string Escape(string text, char quote)
			                         		{
			                         			global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder(text.Length);
			                         			for (int index = 0; index < text.Length; index++)
			                         			{
			                         				char character = text[index];
			                         				char escape = character switch
			                         				{
			                         					'\0' => '0',
			                         					'\a' => 'a',
			                         					'\b' => 'b',
			                         					'\f' => 'f',
			                         					'\n' => 'n',
			                         					'\r' => 'r',
			                         					'\t' => 't',
			                         					'\v' => 'v',
			                         					'\\' => '\\',
			                         					_ when character == quote => quote,
			                         					_ => '\0',
			                         				};
			                         				if (escape != '\0')
			                         				{
			                         					builder.Append('\\').Append(escape);
			                         				}
			                         				else if (char.IsControl(character) || (int)character is 0x2028 or 0x2029 ||
			                         				         (char.IsHighSurrogate(character) && !char.IsSurrogatePair(text, index)) ||
			                         				         (char.IsLowSurrogate(character) && (index == 0 || !char.IsSurrogatePair(text, index - 1))))
			                         				{
			                         					builder.Append("\\u").Append(((int)character).ToString("X4", global::System.Globalization.CultureInfo.InvariantCulture));
			                         				}
			                         				else
			                         				{
			                         					builder.Append(character);
			                         				}
			                         			}

			                         			return builder.ToString();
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

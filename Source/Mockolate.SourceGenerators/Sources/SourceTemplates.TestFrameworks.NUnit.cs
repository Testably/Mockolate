namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     The <c>AutoMockArguments</c> attribute for NUnit, which replaces <c>[Test]</c> like <c>[TestCase]</c> does.
	/// </summary>
	/// <remarks>
	///     NUnit builds the test cases during discovery and keeps their arguments, so the attribute only reserves them there
	///     and creates them right before the test method runs, also in a repeated or retried test.
	/// </remarks>
	public static string AutoMockArgumentsForNUnit()
		=> AutoMockArgumentsAttribute("MOCKOLATE_NUNIT", "NUnit", "NUnit can run a test method on another thread than its set-up,",
			"global::NUnit.Framework.NUnitAttribute, global::NUnit.Framework.Interfaces.ITestBuilder, global::NUnit.Framework.Interfaces.IImplyFixture, global::NUnit.Framework.Interfaces.IWrapTestMethod",
			ParameterInfoArguments + """
			                         		private static readonly global::System.Runtime.CompilerServices.ConditionalWeakTable<object?[], TestCase> TestCases = new();
			                         		private readonly global::NUnit.Framework.Internal.PropertyBag _properties = new();
			                         		private global::NUnit.Framework.Interfaces.RunState _runState = global::NUnit.Framework.Interfaces.RunState.Runnable;
			                         		private global::NUnit.Framework.Interfaces.RunState _originalRunState = global::NUnit.Framework.Interfaces.RunState.Runnable;
			                         		private global::System.DateTimeOffset? _untilDate;
			                         		private object? _expectedResult;
			                         		private global::System.Type? _testOf;

			                         		/// <summary>
			                         		///     The name of the test cases instead of the name of the test method and the given arguments, like
			                         		///     <c>TestCaseAttribute.TestName</c>. It can contain the patterns of NUnit, such as <c>{m}</c> for the name of
			                         		///     the method and <c>{a}</c> for the given arguments. When the attribute runs several test cases for the
			                         		///     elements of collections, each name ends with the index of its elements.
			                         		/// </summary>
			                         		public string? TestName { get; set; }

			                         		/// <summary>
			                         		///     The description of the test cases, like <c>TestCaseAttribute.Description</c>.
			                         		/// </summary>
			                         		public string? Description
			                         		{
			                         			get => _properties.Get(global::NUnit.Framework.Internal.PropertyNames.Description) as string;
			                         			set => _properties.Set(global::NUnit.Framework.Internal.PropertyNames.Description, value!);
			                         		}

			                         		/// <summary>
			                         		///     The author of the test cases, like <c>TestCaseAttribute.Author</c>.
			                         		/// </summary>
			                         		public string? Author
			                         		{
			                         			get => _properties.Get(global::NUnit.Framework.Internal.PropertyNames.Author) as string;
			                         			set => _properties.Set(global::NUnit.Framework.Internal.PropertyNames.Author, value!);
			                         		}

			                         		/// <summary>
			                         		///     The type that the test cases test, like <c>TestCaseAttribute.TestOf</c>.
			                         		/// </summary>
			                         		public global::System.Type? TestOf
			                         		{
			                         			get => _testOf;
			                         			set
			                         			{
			                         				_testOf = value;
			                         				_properties.Set(global::NUnit.Framework.Internal.PropertyNames.TestOf, value!.FullName ?? value.Name);
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     The comma-separated categories of the test cases, like <c>TestCaseAttribute.Category</c>.
			                         		/// </summary>
			                         		public string? Category
			                         		{
			                         			get => _properties.Get(global::NUnit.Framework.Internal.PropertyNames.Category) as string;
			                         			set
			                         			{
			                         				foreach (string category in value!.Split(','))
			                         				{
			                         					_properties.Add(global::NUnit.Framework.Internal.PropertyNames.Category, category);
			                         				}
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Ignores the test cases with this reason, like <c>TestCaseAttribute.Ignore</c>.
			                         		/// </summary>
			                         		public string? Ignore
			                         		{
			                         			get => IgnoreReason;
			                         			set => IgnoreReason = value;
			                         		}

			                         		/// <summary>
			                         		///     Ignores the test cases with this reason, like <c>TestCaseAttribute.IgnoreReason</c>.
			                         		/// </summary>
			                         		public string? IgnoreReason
			                         		{
			                         			get => Reason;
			                         			set
			                         			{
			                         				_originalRunState = _runState;
			                         				_runState = global::NUnit.Framework.Interfaces.RunState.Ignored;
			                         				Reason = value;
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Ignores the test cases only until this date, in UTC unless it states a time zone, like
			                         		///     <c>TestCaseAttribute.Until</c>. Set <see cref="Ignore" /> first, or the test cases cannot run.
			                         		/// </summary>
			                         		public string? Until
			                         		{
			                         			get => _properties.Get(global::NUnit.Framework.Internal.PropertyNames.IgnoreUntilDate) as string;
			                         			set
			                         			{
			                         				if (!string.IsNullOrEmpty(IgnoreReason))
			                         				{
			                         					_untilDate = global::System.DateTimeOffset.Parse(value!, global::System.Globalization.CultureInfo.InvariantCulture,
			                         						global::System.Globalization.DateTimeStyles.AssumeUniversal | global::System.Globalization.DateTimeStyles.AdjustToUniversal);
			                         					_properties.Set(global::NUnit.Framework.Internal.PropertyNames.IgnoreUntilDate,
			                         						_untilDate.Value.ToString("u", global::System.Globalization.CultureInfo.InvariantCulture));
			                         				}
			                         				else
			                         				{
			                         					_runState = global::NUnit.Framework.Interfaces.RunState.NotRunnable;
			                         				}
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Runs the test cases only when they are selected explicitly, like <c>TestCaseAttribute.Explicit</c>.
			                         		/// </summary>
			                         		public bool Explicit
			                         		{
			                         			get => _runState == global::NUnit.Framework.Interfaces.RunState.Explicit;
			                         			set => _runState = value ? global::NUnit.Framework.Interfaces.RunState.Explicit : global::NUnit.Framework.Interfaces.RunState.Runnable;
			                         		}

			                         		/// <summary>
			                         		///     The reason why the test cases are explicit or ignored, like <c>TestCaseAttribute.Reason</c>.
			                         		/// </summary>
			                         		public string? Reason
			                         		{
			                         			get => _properties.Get(global::NUnit.Framework.Internal.PropertyNames.SkipReason) as string;
			                         			set => _properties.Set(global::NUnit.Framework.Internal.PropertyNames.SkipReason, value!);
			                         		}

			                         		/// <summary>
			                         		///     The value that the test method must return, like <c>TestCaseAttribute.ExpectedResult</c>.
			                         		/// </summary>
			                         		public object? ExpectedResult
			                         		{
			                         			get => _expectedResult;
			                         			set
			                         			{
			                         				_expectedResult = value;
			                         				HasExpectedResult = true;
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Whether <see cref="ExpectedResult" /> is set.
			                         		/// </summary>
			                         		public bool HasExpectedResult { get; private set; }

			                         		/// <inheritdoc />
			                         		public global::System.Collections.Generic.IEnumerable<global::NUnit.Framework.Internal.TestMethod> BuildFrom(
			                         			global::NUnit.Framework.Interfaces.IMethodInfo method, global::NUnit.Framework.Internal.Test? suite)
			                         		{
			                         			global::System.Reflection.ParameterInfo[] parameters = method.MethodInfo.GetParameters();
			                         			int parameterCount = parameters.Length;
			                         			// NUnit 4 passes its own token to a last CancellationToken parameter that gets no argument.
			                         			if (typeof(global::NUnit.Framework.NUnitAttribute).Assembly.GetName().Version?.Major >= 4 &&
			                         			    parameterCount > Arguments.Length &&
			                         			    parameters[parameterCount - 1].ParameterType == typeof(global::System.Threading.CancellationToken))
			                         			{
			                         				parameterCount--;
			                         			}

			                         			global::System.Array.Resize(ref parameters, parameterCount);
			                         			string? conversionError = null;
			                         			object?[] given = Arguments.Length > parameterCount
			                         				? Arguments
			                         				: ConvertArguments(method, suite, parameters, out conversionError);
			                         			int[] counts;
			                         			object?[]?[] elements;
			                         			int[][] cases;
			                         			if (Arguments.Length > parameterCount)
			                         			{
			                         				counts = new int[parameterCount];
			                         				elements = new object?[]?[parameterCount];
			                         				cases = new[] { new int[parameterCount], };
			                         			}
			                         			else
			                         			{
			                         				cases = global::Mockolate.Integrations.AutoMockRow.GetCases(parameters, Arguments.Length, out counts,
			                         					out elements);
			                         			}
			                         			string?[]?[]? values = null;
			                         			foreach (int[] positions in cases)
			                         			{
			                         				global::NUnit.Framework.Internal.TestCaseParameters testCase;
			                         				if (Arguments.Length > parameterCount)
			                         				{
			                         					testCase = new global::NUnit.Framework.Internal.TestCaseParameters(new global::Mockolate.Exceptions.MockException(
			                         						$"AutoMockArguments has {Arguments.Length} arguments, but the test method has only {parameterCount} parameters."));
			                         				}
			                         				else
			                         				{
			                         					object?[] reserved = new object?[parameterCount];
			                         					global::System.Array.Copy(given, reserved, given.Length);
			                         					testCase = new global::NUnit.Framework.Internal.TestCaseParameters(reserved);
			                         					if (conversionError is not null)
			                         					{
			                         						testCase.RunState = global::NUnit.Framework.Interfaces.RunState.NotRunnable;
			                         						testCase.Properties.Set(global::NUnit.Framework.Internal.PropertyNames.SkipReason, conversionError);
			                         					}
			                         				}

			                         				ApplySettings(testCase);
			                         				// NUnit would read braces in the given arguments as a pattern, so the name is set on the built test.
			                         				testCase.TestName = method.Name;
			                         				global::NUnit.Framework.Internal.TestMethod test =
			                         					new global::NUnit.Framework.Internal.Builders.NUnitTestCaseBuilder().BuildTestMethod(method, suite, testCase);
			                         				ApplyUntil(test);
			                         				values ??= global::Mockolate.Integrations.AutoMockRow.FormatValues(elements, value => FormatValue(test, value));
			                         				test.Name = TestName is null
			                         					? global::Mockolate.Integrations.AutoMockRow.GetDisplayName(method.Name, null, Arguments, parameters,
			                         						positions, counts, values, value => FormatValue(test, value))
			                         					: global::Mockolate.Integrations.AutoMockRow.GetDisplayName(
			                         						new global::NUnit.Framework.Internal.TestNameGenerator(TestName).GetDisplayName(test, Arguments), null,
			                         						global::System.Array.Empty<object?>(), parameters, positions, counts, values,
			                         						value => FormatValue(test, value));
			                         				test.FullName = $"{suite?.FullName ?? method.TypeInfo.FullName}.{test.Name}";
			                         				// A test case that is not runnable has no arguments with NUnit before 3.13, and shares an empty array otherwise.
			                         				if (test.Arguments is { Length: > 0, } reservedArguments)
			                         				{
			                         					TestCases.Add(reservedArguments, new TestCase(given, positions, counts));
			                         				}

			                         				yield return test;
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Converts the given arguments to the types of their <paramref name="parameters" /> like <c>TestCaseAttribute</c>
			                         		///     does, e.g. a string to a <see langword="decimal" /> with the invariant culture, because NUnit converts the
			                         		///     arguments of no other test builder. The <paramref name="error" /> is why <c>TestCaseAttribute</c> could not
			                         		///     convert them.
			                         		/// </summary>
			                         		private object?[] ConvertArguments(global::NUnit.Framework.Interfaces.IMethodInfo method,
			                         			global::NUnit.Framework.Internal.Test? suite, global::System.Reflection.ParameterInfo[] parameters, out string? error)
			                         		{
			                         			error = null;
			                         			bool needsConversion = false;
			                         			for (int index = 0; index < Arguments.Length; index++)
			                         			{
			                         				global::System.Type type = parameters[index].ParameterType;
			                         				if (Arguments[index] is { } argument && !type.ContainsGenericParameters && !type.IsInstanceOfType(argument))
			                         				{
			                         					needsConversion = true;
			                         					break;
			                         				}
			                         			}

			                         			if (!needsConversion)
			                         			{
			                         				return Arguments;
			                         			}

			                         			object?[] padded = new object?[parameters.Length];
			                         			global::System.Array.Copy(Arguments, padded, Arguments.Length);
			                         			foreach (global::NUnit.Framework.Internal.TestMethod converted in
			                         			         new global::NUnit.Framework.TestCaseAttribute(padded).BuildFrom(method, suite))
			                         			{
			                         				if (converted.RunState == global::NUnit.Framework.Interfaces.RunState.NotRunnable)
			                         				{
			                         					error = converted.Properties.Get(global::NUnit.Framework.Internal.PropertyNames.SkipReason) as string;
			                         					return Arguments;
			                         				}

			                         				object?[] given = new object?[Arguments.Length];
			                         				global::System.Array.Copy(converted.Arguments, given, given.Length);
			                         				return given;
			                         			}

			                         			return Arguments;
			                         		}

			                         		/// <summary>
			                         		///     Applies the settings of the attribute to a test case, like <c>TestCaseAttribute</c> does. A test case that
			                         		///     is not runnable keeps its state.
			                         		/// </summary>
			                         		private void ApplySettings(global::NUnit.Framework.Internal.TestCaseParameters testCase)
			                         		{
			                         			if (testCase.RunState != global::NUnit.Framework.Interfaces.RunState.NotRunnable)
			                         			{
			                         				testCase.RunState = _runState;
			                         			}

			                         			foreach (string key in _properties.Keys)
			                         			{
			                         				foreach (object value in _properties[key])
			                         				{
			                         					testCase.Properties.Add(key, value);
			                         				}
			                         			}

			                         			if (HasExpectedResult)
			                         			{
			                         				testCase.ExpectedResult = _expectedResult;
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Ignores the test until the date of <see cref="Until" />, and restores its state afterwards.
			                         		/// </summary>
			                         		private void ApplyUntil(global::NUnit.Framework.Internal.TestMethod test)
			                         		{
			                         			if (_untilDate is not { } untilDate || test.RunState == global::NUnit.Framework.Interfaces.RunState.NotRunnable)
			                         			{
			                         				return;
			                         			}

			                         			if (untilDate > global::System.DateTimeOffset.UtcNow)
			                         			{
			                         				test.RunState = global::NUnit.Framework.Interfaces.RunState.Ignored;
			                         				test.Properties.Set(global::NUnit.Framework.Internal.PropertyNames.SkipReason,
			                         					$"Ignoring until {untilDate.ToString("u", global::System.Globalization.CultureInfo.InvariantCulture)}. {IgnoreReason}");
			                         			}
			                         			else
			                         			{
			                         				test.RunState = _originalRunState;
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     Formats the <paramref name="value" /> like NUnit formats an argument of a <c>[TestCase]</c> in its name.
			                         		/// </summary>
			                         		private static string FormatValue(global::NUnit.Framework.Internal.TestMethod test, object? value)
			                         		{
			                         			string arguments = new global::NUnit.Framework.Internal.TestNameGenerator("{a}")
			                         				.GetDisplayName(test, new object?[] { value, });
			                         			return arguments.Substring(1, arguments.Length - 2);
			                         		}

			                         		/// <summary>
			                         		///     Every <c>AutoMockArguments</c> attribute on the method wraps each of its test cases, so a command that already
			                         		///     creates the arguments is kept as it is.
			                         		/// </summary>
			                         		/// <remarks>
			                         		///     The command of the test method itself is replaced, so that the arguments are created right before the method
			                         		///     runs and other wrappers, such as the execution hooks of NUnit 4.5, still get a command of the test method.
			                         		/// </remarks>
			                         		public global::NUnit.Framework.Internal.Commands.TestCommand Wrap(
			                         			global::NUnit.Framework.Internal.Commands.TestCommand command)
			                         			=> command switch
			                         			{
			                         				CreateArgumentsTestMethodCommand or CreateArgumentsCommand => command,
			                         				// A subclass of another attribute runs code of its own, so only the command of NUnit is replaced.
			                         				global::NUnit.Framework.Internal.Commands.TestMethodCommand { Test: global::NUnit.Framework.Internal.TestMethod test, }
			                         					when command.GetType() == typeof(global::NUnit.Framework.Internal.Commands.TestMethodCommand) =>
			                         					new CreateArgumentsTestMethodCommand(test),
			                         				_ => new CreateArgumentsCommand(command),
			                         			};

			                         		/// <summary>
			                         		///     Creates the arguments of the test after the set-up, again for every repeated or retried run.
			                         		/// </summary>
			                         		private static void CreateArguments(global::NUnit.Framework.Internal.Test test)
			                         		{
			                         			if (test is global::NUnit.Framework.Internal.TestMethod testMethod &&
			                         			    TestCases.TryGetValue(testMethod.Arguments, out TestCase? testCase))
			                         			{
			                         				// The method of the test is the constructed one of a generic test method. A last parameter without an
			                         				// argument gets the token of NUnit 4.
			                         				global::System.Reflection.ParameterInfo[] parameters = testMethod.Method.MethodInfo.GetParameters();
			                         				global::System.Array.Resize(ref parameters, testMethod.Arguments.Length);
			                         				object?[] given = testCase.Given;
			                         				object?[] values = CreateArguments(parameters, given, testCase.Positions, testCase.Counts);
			                         				// The given arguments keep the conversions of NUnit.
			                         				global::System.Array.Copy(values, given.Length, testMethod.Arguments, given.Length, values.Length - given.Length);
			                         			}
			                         		}

			                         		/// <summary>
			                         		///     The given arguments, the positions of the values of the parameters of a test case, and the numbers of elements
			                         		///     of their collections.
			                         		/// </summary>
			                         		private sealed class TestCase(object?[] given, int[] positions, int[] counts)
			                         		{
			                         			public object?[] Given { get; } = given;
			                         			public int[] Positions { get; } = positions;
			                         			public int[] Counts { get; } = counts;
			                         		}

			                         		private sealed class CreateArgumentsTestMethodCommand(global::NUnit.Framework.Internal.TestMethod testMethod)
			                         			: global::NUnit.Framework.Internal.Commands.TestMethodCommand(testMethod)
			                         		{
			                         			/// <inheritdoc />
			                         			public override global::NUnit.Framework.Internal.TestResult Execute(
			                         				global::NUnit.Framework.Internal.TestExecutionContext context)
			                         			{
			                         				CreateArguments(Test);
			                         				return base.Execute(context);
			                         			}
			                         		}

			                         		private sealed class CreateArgumentsCommand(global::NUnit.Framework.Internal.Commands.TestCommand innerCommand)
			                         			: global::NUnit.Framework.Internal.Commands.DelegatingTestCommand(innerCommand)
			                         		{
			                         			/// <inheritdoc />
			                         			public override global::NUnit.Framework.Internal.TestResult Execute(
			                         				global::NUnit.Framework.Internal.TestExecutionContext context)
			                         			{
			                         				CreateArguments(Test);
			                         				return innerCommand.Execute(context);
			                         			}
			                         		}
			                         """);
}

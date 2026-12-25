namespace Mockolate.ArityGenerator.Templates;

/// <summary>
///     The nested classes that <c>ReturnMethodSetup</c> and <c>VoidMethodSetup</c> share.
/// </summary>
internal static class MethodSetupMatchers
{
	/// <summary>
	///     The concrete setups nested in the class with the <paramref name="name" /> and the type parameters
	///     <paramref name="types" />, one per way to match the parameters. The <paramref name="returnType" /> starts the
	///     interpolated string that <c>ToString()</c> returns.
	/// </summary>
	public static string Classes(Arity a, string name, string types, string returnType) => $$"""
			/// <summary>
			///     Setup for a method with {{a.Parameters}} matching against <see cref="IParameters" />.
			/// </summary>
			public class WithParameters : {{name}}<{{types}}>
			{
				{{a.Lines(i => $"private readonly string _parameterName{i};", "\t\t")}}

				/// <inheritdoc cref="{{name}}{{{types}}}" />
				public WithParameters(MockRegistry mockRegistry, string name, IParameters parameters, {{a.Join(i => $"string parameterName{i}")}})
					: base(mockRegistry, name)
				{
					Parameters = parameters;
					{{a.Lines(i => $"_parameterName{i} = parameterName{i};", "\t\t\t")}}
				}

				/// <summary>
				///     The parameters match for the method.
				/// </summary>
				private IParameters Parameters { get; }

				/// <inheritdoc cref="{{name}}{{{types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> Parameters switch
					{
						IParametersMatch m => m.Matches([{{a.Join(i => $"p{i}Value")}},]),
						INamedParametersMatch m => m.Matches([{{a.Join(i => $"(_parameterName{i}, p{i}Value)")}},]),
						_ => true,
					};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{{returnType}} {ValueFormatter.FormatMethodName(Name)}({Parameters})";
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} matching against individual <see cref="IParameterMatch{T}" />.
			/// </summary>
			public class WithParameterCollection : {{name}}<{{types}}>,
				I{{name}}ParameterIgnorer<{{types}}>
			{
				private bool _matchAnyParameters;

				/// <inheritdoc cref="{{name}}{{{types}}}" />
				public WithParameterCollection(MockRegistry mockRegistry, string name, {{a.Join(i => $"IParameterMatch<T{i}> parameter{i}")}})
					: base(mockRegistry, name)
				{
					{{a.Lines(i => $"Parameter{i} = parameter{i};", "\t\t\t")}}
				}

				{{a.Lines(i => Template.ParameterProperty(a, i), "\t\t", blankLines: true)}}

				/// <inheritdoc cref="I{{name}}ParameterIgnorer{{{types}}}.AnyParameters()" />
				I{{name}}<{{types}}> I{{name}}ParameterIgnorer<{{types}}>.AnyParameters()
				{
					_matchAnyParameters = true;
					return this;
				}

				/// <inheritdoc cref="{{name}}{{{types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> _matchAnyParameters || {{a.And(i => $"Parameter{i}.Matches(p{i}Value)")}};

				/// <inheritdoc cref="{{name}}{{{types}}}.TriggerCallbacks({{a.Types}})" />
				public override void TriggerCallbacks({{a.Join(i => $"T{i} parameter{i}")}})
				{
					{{a.Lines(i => $"Parameter{i}.InvokeCallbacks(parameter{i});", "\t\t\t")}}
					base.TriggerCallbacks({{a.Join(i => $"parameter{i}")}});
				}

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{{returnType}} {ValueFormatter.FormatMethodName(Name)}({{a.Join(i => $"{{Parameter{i}}}")}})";
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} where the expected {{a.Plural("value is", "values are")}} stored directly on the
			///     setup, avoiding the per-call <see cref="IParameterMatch{T}" /> {{a.Plural("allocation", "allocations")}} that
			///     <see cref="WithParameterCollection" /> requires.
			/// </summary>
			public class WithLiteralValues : {{name}}<{{types}}>,
				I{{name}}ParameterIgnorer<{{types}}>
			{
				{{a.Lines(i => $"private readonly T{i} _value{i};", "\t\t")}}
				private bool _matchAnyParameters;

				/// <inheritdoc cref="{{name}}{{{types}}}" />
				public WithLiteralValues(MockRegistry mockRegistry, string name, {{a.Join(i => $"T{i} value{i}")}})
					: base(mockRegistry, name)
				{
					{{a.Lines(i => $"_value{i} = value{i};", "\t\t\t")}}
				}

				/// <inheritdoc cref="I{{name}}ParameterIgnorer{{{types}}}.AnyParameters()" />
				I{{name}}<{{types}}> I{{name}}ParameterIgnorer<{{types}}>.AnyParameters()
				{
					_matchAnyParameters = true;
					return this;
				}

				/// <inheritdoc cref="{{name}}{{{types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> _matchAnyParameters || {{a.And(i => $"EqualityComparer<T{i}>.Default.Equals(_value{i}, p{i}Value)")}};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{{returnType}} {ValueFormatter.FormatMethodName(Name)}({{a.Join(i => $"{{FormatLiteralValue(_value{i})}}")}})";
			}
		""";
}

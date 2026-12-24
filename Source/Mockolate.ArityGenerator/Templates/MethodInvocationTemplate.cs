namespace Mockolate.ArityGenerator.Templates;

internal static class MethodInvocationTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Interactions",
			["System", "System.Collections.Generic", "System.Diagnostics", "Mockolate.Internals",],
			Declaration);

	private static string Declaration(Arity a)
	{
		string t = a.Types;
		string parameters = a.Join(i => $"T{i} parameter{i}");
		string formatted = a.Join(i => "{ValueFormatter.Format(Parameter" + i + ")}");
		return $$"""
			/// <summary>
			///     An invocation of a method with {{a.Plural("a single", $"{a.CountWord} parameters")}} {{a.ParamRefs(i => $"parameter{i}")}}.
			/// </summary>
			[DebuggerDisplay("{ToString()}")]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			public class MethodInvocation<{{t}}>(string name, {{parameters}})
				: IMethodInteraction, IMethodInvocationParameters, IMethodInvocationTypeArguments
			{
				/// <summary>
				///     The name of the method.
				/// </summary>
				public string Name { get; } = name;

				private readonly IReadOnlyList<Type> _typeArguments = Type.EmptyTypes;

				/// <summary>
				///     An invocation of a generic method, which records the <paramref name="typeArguments" /> of the call.
				/// </summary>
				/// <param name="name">The name of the method, followed by the type arguments, e.g. <c>global::Ns.IFoo.Write&lt;System.String&gt;</c>.</param>
				/// <param name="typeArguments">The type arguments of the called method, in the order of its type parameters.</param>
				{{a.Lines(i => $"/// <param name=\"parameter{i}\">The {a.Position(i)} parameter value of the method.</param>", "\t")}}
				public MethodInvocation(string name, IReadOnlyList<Type> typeArguments, {{parameters}})
					: this(name, {{a.Join(i => $"parameter{i}")}})
				{
					_typeArguments = typeArguments ?? throw new ArgumentNullException(nameof(typeArguments));
				}

				{{a.Lines(i => Property(a, i), "\t", blankLines: true)}}

				IReadOnlyList<Type> IMethodInvocationTypeArguments.GetTypeArguments()
					=> _typeArguments;

				int IMethodInvocationParameters.ParameterCount => {{a.Count}};

				object? IMethodInvocationParameters.GetParameterValueAt(int index)
					=> index switch
					{
						{{a.Lines(i => $"{i - 1} => Parameter{i},", "\t\t\t")}}
						_ => null,
					};

				Type? IMethodInvocationParameters.GetParameterTypeAt(int index)
					=> index switch
					{
						{{a.Lines(i => $"{i - 1} => typeof(T{i}),", "\t\t\t")}}
						_ => null,
					};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"invoke method {ValueFormatter.FormatMethodName(Name)}({{formatted}})";
			}

			""";
	}

	private static string Property(Arity a, uint index) => $$"""
		/// <summary>
		///     The {{a.Position(index)}} parameter value of the method.
		/// </summary>
		public T{{index}} Parameter{{index}} { get; } = parameter{{index}};
		""";
}

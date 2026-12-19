namespace Mockolate.ArityGenerator.Templates;

internal static class GenericMethodSetupTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Internals",
			["System", "System.ComponentModel", "System.Diagnostics", "Mockolate.Interactions", "Mockolate.Parameters", "Mockolate.Setup",],
			a => WithParameters(a) + "\n" + WithParameterCollection(a));

	private static string WithParameters(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Setup for a generic method with {{a.Parameters}}, for any type argument, matching against
			///     <see cref="IParameters" />.
			/// </summary>
			/// <remarks>
			///     This type is public only so that generated code can use it; it is not intended to be used directly.
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			public sealed class GenericMethodSetupWithParameters<{{t}}> : VoidMethodSetup<{{t}}>.WithParameters, IMethodSetupForAnyTypeArguments,
				IGenericMethodSetupCallbackBuilder<{{t}}>, IGenericMethodSetupReturnBuilder<{{t}}>
			{
				private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

				/// <inheritdoc cref="VoidMethodSetup{{{t}}}" />
				public GenericMethodSetupWithParameters(MockRegistry mockRegistry, string name,
					Func<IMethodInvocationParameters, bool>? isCallOf, IParameters parameters, {{a.Join(i => $"string parameterName{i}")}})
					: base(mockRegistry, name, parameters, {{a.Join(i => $"parameterName{i}")}})
				{
					_isCallOf = isCallOf;
				}

				/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
				protected override bool MatchesInteraction(IMethodInteraction interaction)
					=> GenericMethodInvocations.TryGetInvocation(interaction, Name, {{a.Count}}, _isCallOf, out IMethodInvocationParameters invocation) &&
					   {{a.Lines(i => $"GenericMethodInvocations.TryGetValue(invocation, {i - 1}, out T{i} p{i}Value) &&", "\t\t   ")}}
					   Matches({{a.Join(i => $"p{i}Value")}});

			{{Forwarders(a)}}
			}

			""";
	}

	private static string WithParameterCollection(Arity a)
	{
		string t = a.Types;
		return $$"""
			/// <summary>
			///     Setup for a generic method with {{a.Parameters}}, for any type argument, matching against {{a.Plural("an individual", "individual")}}
			///     <see cref="IParameterMatch{T}" />.
			/// </summary>
			/// <remarks>
			///     This type is public only so that generated code can use it; it is not intended to be used directly.
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			public sealed class GenericMethodSetup<{{t}}> : VoidMethodSetup<{{t}}>.WithParameterCollection, IMethodSetupForAnyTypeArguments,
				IGenericMethodParameterTypes, IGenericMethodSetupCallbackBuilder<{{t}}>, IGenericMethodSetupReturnBuilder<{{t}}>
			{
				private readonly Func<IMethodInvocationParameters, bool>? _isCallOf;

				/// <inheritdoc cref="VoidMethodSetup{{{t}}}" />
				public GenericMethodSetup(MockRegistry mockRegistry, string name,
					Func<IMethodInvocationParameters, bool>? isCallOf, {{a.Join(i => $"IParameterMatch<T{i}> parameter{i}")}})
					: base(mockRegistry, name, {{a.Join(i => $"parameter{i}")}})
				{
					_isCallOf = isCallOf;
				}

				/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
				protected override bool MatchesInteraction(IMethodInteraction interaction)
					=> GenericMethodInvocations.TryGetInvocation(interaction, Name, {{a.Count}}, _isCallOf, out IMethodInvocationParameters invocation) &&
					   {{a.Lines(i => $"GenericMethodInvocations.TryGetValue(invocation, {i - 1}, out T{i} p{i}Value) &&", "\t\t   ")}}
					   {{a.Lines(i => $"GenericMethodInvocations.MatchesType(Parameter{i}, invocation, {i - 1}) &&", "\t\t   ")}}
					   Matches({{a.Join(i => $"p{i}Value")}});

				/// <inheritdoc cref="IGenericMethodParameterTypes.MatchesParameterType(int, Type, ParameterTypeDependency)" />
				bool IGenericMethodParameterTypes.MatchesParameterType(int index, Type parameterType, ParameterTypeDependency dependency)
					=> index switch
					{
						{{a.Lines(i => $"{i - 1} => GenericMethodInvocations.MatchesType(Parameter{i}, parameterType, dependency),", "\t\t\t")}}
						_ => true,
					};

			{{Forwarders(a)}}
			}

			""";
	}

	private static string Forwarders(Arity a)
	{
		string t = a.Types;
		return $$"""
				/// <inheritdoc />
				IGenericMethodSetup<{{t}}> IGenericMethodSetup<{{t}}>.SkippingBaseClass(bool skipBaseClass)
				{
					((IVoidMethodSetup<{{t}}>)this).SkippingBaseClass(skipBaseClass);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupCallbackBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Do(Action callback)
				{
					((IVoidMethodSetup<{{t}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupCallbackBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Do(Action<{{t}}> callback)
				{
					((IVoidMethodSetupWithCallback<{{t}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupCallbackBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Do(Action<int, {{t}}> callback)
				{
					((IVoidMethodSetupWithCallback<{{t}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupParallelCallbackBuilder<{{t}}> IGenericMethodSetup<{{t}}>.TransitionTo(string scenario)
				{
					((IVoidMethodSetup<{{t}}>)this).TransitionTo(scenario);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetup<{{t}}> IGenericMethodSetup<{{t}}>.DoesNotThrow()
				{
					((IVoidMethodSetup<{{t}}>)this).DoesNotThrow();
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupReturnBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Throws<TException>()
				{
					((IVoidMethodSetup<{{t}}>)this).Throws<TException>();
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupReturnBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Throws(Exception exception)
				{
					((IVoidMethodSetup<{{t}}>)this).Throws(exception);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupReturnBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Throws(Func<Exception> callback)
				{
					((IVoidMethodSetup<{{t}}>)this).Throws(callback);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupReturnBuilder<{{t}}> IGenericMethodSetup<{{t}}>.Throws(Func<{{t}}, Exception> callback)
				{
					((IVoidMethodSetupWithCallback<{{t}}>)this).Throws(callback);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupParallelCallbackBuilder<{{t}}> IGenericMethodSetupCallbackBuilder<{{t}}>.InParallel()
				{
					((IVoidMethodSetupCallbackBuilder<{{t}}>)this).InParallel();
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupCallbackWhenBuilder<{{t}}> IGenericMethodSetupParallelCallbackBuilder<{{t}}>.When(Func<int, bool> predicate)
				{
					((IVoidMethodSetupParallelCallbackBuilder<{{t}}>)this).When(predicate);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupCallbackWhenBuilder<{{t}}> IGenericMethodSetupCallbackWhenBuilder<{{t}}>.For(int times)
				{
					((IVoidMethodSetupCallbackWhenBuilder<{{t}}>)this).For(times);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetup<{{t}}> IGenericMethodSetupCallbackWhenBuilder<{{t}}>.Only(int times)
				{
					((IVoidMethodSetupCallbackWhenBuilder<{{t}}>)this).Only(times);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupReturnWhenBuilder<{{t}}> IGenericMethodSetupReturnBuilder<{{t}}>.When(Func<int, bool> predicate)
				{
					((IVoidMethodSetupReturnBuilder<{{t}}>)this).When(predicate);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetupReturnWhenBuilder<{{t}}> IGenericMethodSetupReturnWhenBuilder<{{t}}>.For(int times)
				{
					((IVoidMethodSetupReturnWhenBuilder<{{t}}>)this).For(times);
					return this;
				}

				/// <inheritdoc />
				IGenericMethodSetup<{{t}}> IGenericMethodSetupReturnWhenBuilder<{{t}}>.Only(int times)
				{
					((IVoidMethodSetupReturnWhenBuilder<{{t}}>)this).Only(times);
					return this;
				}
			""";
	}
}

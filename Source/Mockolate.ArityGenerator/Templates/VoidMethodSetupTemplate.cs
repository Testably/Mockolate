namespace Mockolate.ArityGenerator.Templates;

internal static class VoidMethodSetupTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Setup",
			["System", "System.Collections.Generic", "System.ComponentModel", "System.Diagnostics", "Mockolate.Interactions", "Mockolate.Internals", "Mockolate.Parameters",],
			Declaration);

	private static string Declaration(Arity a) => $$"""
		/// <summary>
		///     Setup for a method with {{a.Parameters}} {{a.TypeParamRefs}} returning <see langword="void" />.
		/// </summary>
		/// <remarks>
		///     This type is public only so that generated code can use it; it is not intended to be used directly.
		/// </remarks>
		[EditorBrowsable(EditorBrowsableState.Never)]
		#if !DEBUG
		[DebuggerNonUserCode]
		#endif
		public abstract class VoidMethodSetup<{{a.Types}}> : MethodSetup,
			IVoidMethodSetupWithCallback<{{a.Types}}>,
			IVoidMethodSetupCallbackBuilder<{{a.Types}}>,
			IVoidMethodSetupReturnBuilder<{{a.Types}}>
		{
			private readonly MockRegistry _mockRegistry;
			private Callbacks<Action<int, {{a.Types}}>>? _callbacks;
			private Callbacks<Action<int, {{a.Types}}>>? _returnCallbacks;
			private bool? _skipBaseClass;

			/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}" />
			protected VoidMethodSetup(MockRegistry mockRegistry, string name) : base(name)
			{
				_mockRegistry = mockRegistry;
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.SkippingBaseClass(bool)" />
			IVoidMethodSetup<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.SkippingBaseClass(bool skipBaseClass)
			{
				_skipBaseClass = skipBaseClass;
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.Do(Action)" />
			IVoidMethodSetupCallbackBuilder<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.Do(Action callback)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_callbacks = _callbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					callback();
				}
			}

			/// <inheritdoc cref="IVoidMethodSetupWithCallback{{{a.Types}}}.Do(Action{{{a.Types}}})" />
			IVoidMethodSetupCallbackBuilder<{{a.Types}}> IVoidMethodSetupWithCallback<{{a.Types}}>.Do(Action<{{a.Types}}> callback)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_callbacks = _callbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					callback({{a.Join(i => $"p{i}")}});
				}
			}

			/// <inheritdoc cref="IVoidMethodSetupWithCallback{{{a.Types}}}.Do(Action{int, {{a.Types}}})" />
			IVoidMethodSetupCallbackBuilder<{{a.Types}}> IVoidMethodSetupWithCallback<{{a.Types}}>.Do(Action<int, {{a.Types}}> callback)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(callback);
				_callbacks = _callbacks.Register(currentCallback);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.TransitionTo(string)" />
			IVoidMethodSetupParallelCallbackBuilder<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.TransitionTo(string scenario)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new((_, {{a.Discards}}) => _mockRegistry.TransitionTo(scenario));
				currentCallback.InParallel();
				_callbacks = _callbacks.Register(currentCallback);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.DoesNotThrow()" />
			IVoidMethodSetup<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.DoesNotThrow()
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_returnCallbacks = _returnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
				}
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.Throws{TException}()" />
			IVoidMethodSetupReturnBuilder<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.Throws<TException>()
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_returnCallbacks = _returnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw new TException();
				}
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.Throws(Exception)" />
			IVoidMethodSetupReturnBuilder<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.Throws(Exception exception)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_returnCallbacks = _returnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw exception;
				}
			}

			/// <inheritdoc cref="IVoidMethodSetup{{{a.Types}}}.Throws(Func{Exception})" />
			IVoidMethodSetupReturnBuilder<{{a.Types}}> IVoidMethodSetup<{{a.Types}}>.Throws(Func<Exception> callback)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_returnCallbacks = _returnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw callback();
				}
			}

			/// <inheritdoc cref="IVoidMethodSetupWithCallback{{{a.Types}}}.Throws(Func{{{a.Types}}, Exception})" />
			IVoidMethodSetupReturnBuilder<{{a.Types}}> IVoidMethodSetupWithCallback<{{a.Types}}>.Throws(Func<{{a.Types}}, Exception> callback)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(Delegate);
				_returnCallbacks = _returnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				void Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw callback({{a.Join(i => $"p{i}")}});
				}
			}

			/// <inheritdoc cref="IVoidMethodSetupCallbackBuilder{{{a.Types}}}.InParallel()" />
			IVoidMethodSetupParallelCallbackBuilder<{{a.Types}}> IVoidMethodSetupCallbackBuilder<{{a.Types}}>.InParallel()
			{
				_callbacks?.Active?.InParallel();
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetupParallelCallbackBuilder{{{a.Types}}}.When(Func{int, bool})" />
			IVoidMethodSetupCallbackWhenBuilder<{{a.Types}}> IVoidMethodSetupParallelCallbackBuilder<{{a.Types}}>.When(Func<int, bool> predicate)
			{
				_callbacks?.Active?.When(predicate);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{{{a.Types}}}.For(int)" />
			IVoidMethodSetupCallbackWhenBuilder<{{a.Types}}> IVoidMethodSetupCallbackWhenBuilder<{{a.Types}}>.For(int times)
			{
				_callbacks?.Active?.For(times);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetupCallbackWhenBuilder{{{a.Types}}}.Only(int)" />
			IVoidMethodSetup<{{a.Types}}> IVoidMethodSetupCallbackWhenBuilder<{{a.Types}}>.Only(int times)
			{
				_callbacks?.Active?.Only(times);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetupReturnBuilder{{{a.Types}}}.When(Func{int, bool})" />
			IVoidMethodSetupReturnWhenBuilder<{{a.Types}}> IVoidMethodSetupReturnBuilder<{{a.Types}}>.When(Func<int, bool> predicate)
			{
				_returnCallbacks?.Active?.When(predicate);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{{{a.Types}}}.For(int)" />
			IVoidMethodSetupReturnWhenBuilder<{{a.Types}}> IVoidMethodSetupReturnWhenBuilder<{{a.Types}}>.For(int times)
			{
				_returnCallbacks?.Active?.For(times);
				return this;
			}

			/// <inheritdoc cref="IVoidMethodSetupReturnWhenBuilder{{{a.Types}}}.Only(int)" />
			IVoidMethodSetup<{{a.Types}}> IVoidMethodSetupReturnWhenBuilder<{{a.Types}}>.Only(int times)
			{
				_returnCallbacks?.Active?.Only(times);
				return this;
			}

			/// <inheritdoc cref="MethodSetup.MatchesInteraction(IMethodInteraction)" />
			protected override bool MatchesInteraction(IMethodInteraction interaction)
			{
				if (interaction is MethodInvocation<{{a.Types}}> invocation)
				{
					return Matches({{a.Join(i => $"invocation.Parameter{i}")}});
				}

				return false;
			}

			/// <summary>
			///     Gets the flag indicating if the base class implementation should be skipped.
			/// </summary>
			public bool SkipBaseClass(MockBehavior behavior)
				=> _skipBaseClass ?? behavior.SkipBaseClass;

			/// <summary>
			///     Check if the setup matches the specified parameter {{a.Plural("value", "values")}} {{a.ParamRefs(i => $"p{i}Value")}}.
			/// </summary>
			public abstract bool Matches({{a.Join(i => $"T{i} p{i}Value")}});

			/// <summary>
			///     Triggers any configured parameter callbacks for the method setup with the specified {{a.Plural("parameter", "parameters")}} {{a.ParamRefs(i => $"parameter{i}")}}.
			/// </summary>
			public virtual void TriggerCallbacks({{a.Join(i => $"T{i} parameter{i}")}})
			{
				if (_callbacks is not null)
				{
					bool wasInvoked = false;
					int currentCallbacksIndex = _callbacks.CurrentIndex;
					for (int i = 0; i < _callbacks.Count; i++)
					{
						Callback<Action<int, {{a.Types}}>> callback =
							_callbacks[(currentCallbacksIndex + i) % _callbacks.Count];
						if (callback.Invoke(wasInvoked, ref _callbacks.CurrentIndex, {{a.State("parameter")}},
							    static (count, @delegate, state) => @delegate(count, {{a.StateArguments("parameter")}})))
						{
							wasInvoked = true;
						}
					}
				}

				if (_returnCallbacks is not null)
				{
					foreach (Callback<Action<int, {{a.Types}}>> _ in _returnCallbacks)
					{
						Callback<Action<int, {{a.Types}}>> returnCallback =
							_returnCallbacks[_returnCallbacks.CurrentIndex % _returnCallbacks.Count];
						if (returnCallback.Invoke(ref _returnCallbacks.CurrentIndex, {{a.State("parameter")}},
							    static (count, @delegate, state) => @delegate(count, {{a.StateArguments("parameter")}})))
						{
							return;
						}
					}
				}
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} matching against <see cref="IParameters" />.
			/// </summary>
			public class WithParameters : VoidMethodSetup<{{a.Types}}>
			{
				{{a.Lines(i => $"private readonly string _parameterName{i};", "\t\t")}}

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}" />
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

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> Parameters switch
					{
						IParametersMatch m => m.Matches([{{a.Join(i => $"p{i}Value")}},]),
						INamedParametersMatch m => m.Matches([{{a.Join(i => $"(_parameterName{i}, p{i}Value)")}},]),
						_ => true,
					};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"void {ValueFormatter.FormatMethodName(Name)}({Parameters})";
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} matching against individual <see cref="IParameterMatch{T}" />.
			/// </summary>
			public class WithParameterCollection : VoidMethodSetup<{{a.Types}}>,
				IVoidMethodSetupParameterIgnorer<{{a.Types}}>
			{
				private bool _matchAnyParameters;

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}" />
				public WithParameterCollection(MockRegistry mockRegistry, string name, {{a.Join(i => $"IParameterMatch<T{i}> parameter{i}")}})
					: base(mockRegistry, name)
				{
					{{a.Lines(i => $"Parameter{i} = parameter{i};", "\t\t\t")}}
				}

				{{a.Lines(i => Template.ParameterProperty(a, i), "\t\t", blankLines: true)}}

				/// <inheritdoc cref="IVoidMethodSetupParameterIgnorer{{{a.Types}}}.AnyParameters()" />
				IVoidMethodSetup<{{a.Types}}> IVoidMethodSetupParameterIgnorer<{{a.Types}}>.AnyParameters()
				{
					_matchAnyParameters = true;
					return this;
				}

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> _matchAnyParameters || {{a.And(i => $"Parameter{i}.Matches(p{i}Value)")}};

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}.TriggerCallbacks({{a.Types}})" />
				public override void TriggerCallbacks({{a.Join(i => $"T{i} parameter{i}")}})
				{
					{{a.Lines(i => $"Parameter{i}.InvokeCallbacks(parameter{i});", "\t\t\t")}}
					base.TriggerCallbacks({{a.Join(i => $"parameter{i}")}});
				}

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"void {ValueFormatter.FormatMethodName(Name)}({{a.Join(i => $"{{Parameter{i}}}")}})";
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} where the expected {{a.Plural("value is", "values are")}} stored directly on the
			///     setup, avoiding the per-call <see cref="IParameterMatch{T}" /> {{a.Plural("allocation", "allocations")}} that
			///     <see cref="WithParameterCollection" /> requires.
			/// </summary>
			public class WithLiteralValues : VoidMethodSetup<{{a.Types}}>,
				IVoidMethodSetupParameterIgnorer<{{a.Types}}>
			{
				{{a.Lines(i => $"private readonly T{i} _value{i};", "\t\t")}}
				private bool _matchAnyParameters;

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}" />
				public WithLiteralValues(MockRegistry mockRegistry, string name, {{a.Join(i => $"T{i} value{i}")}})
					: base(mockRegistry, name)
				{
					{{a.Lines(i => $"_value{i} = value{i};", "\t\t\t")}}
				}

				/// <inheritdoc cref="IVoidMethodSetupParameterIgnorer{{{a.Types}}}.AnyParameters()" />
				IVoidMethodSetup<{{a.Types}}> IVoidMethodSetupParameterIgnorer<{{a.Types}}>.AnyParameters()
				{
					_matchAnyParameters = true;
					return this;
				}

				/// <inheritdoc cref="VoidMethodSetup{{{a.Types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> _matchAnyParameters || {{a.And(i => $"EqualityComparer<T{i}>.Default.Equals(_value{i}, p{i}Value)")}};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"void {ValueFormatter.FormatMethodName(Name)}({{a.Join(i => $"{{FormatLiteralValue(_value{i})}}")}})";
			}
		}

		""";
}

namespace Mockolate.ArityGenerator.Templates;

internal static class ReturnMethodSetupTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Setup",
			["System", "System.Collections.Generic", "System.ComponentModel", "System.Diagnostics", "Mockolate.Interactions", "Mockolate.Internals", "Mockolate.Parameters",],
			Declaration);

	private static string Declaration(Arity a) => $$"""
		/// <summary>
		///     Setup for a method with {{a.Parameters}} {{a.TypeParamRefs}} returning <typeparamref name="TReturn" />.
		/// </summary>
		/// <remarks>
		///     This type is public only so that generated code can use it; it is not intended to be used directly.
		/// </remarks>
		[EditorBrowsable(EditorBrowsableState.Never)]
		#if !DEBUG
		[DebuggerNonUserCode]
		#endif
		public abstract class ReturnMethodSetup<TReturn, {{a.Types}}> : MethodSetup,
			IReturnMethodSetupWithCallback<TReturn, {{a.Types}}>,
			IReturnMethodSetupCallbackBuilder<TReturn, {{a.Types}}>,
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}>
		{
			private readonly MockRegistry _mockRegistry;
			private Callbacks<Action<int, {{a.Types}}>>? _callbacks;
			private Callbacks<Func<int, {{a.Types}}, TReturn>>? _returnCallbacks;
			private TReturn _returnValue = default!;
			private bool _hasReturnValue;
			private int _returnValueCount;
			private bool? _skipBaseClass;

			/// <summary>
			///     The return callbacks, after turning a directly stored return value into a regular callback.
			/// </summary>
			private Callbacks<Func<int, {{a.Types}}, TReturn>>? ReturnCallbacks
			{
				get
				{
					if (_hasReturnValue)
					{
						TReturn returnValue = _returnValue;
						_hasReturnValue = false;
						_returnValue = default!;
						_returnCallbacks = _returnCallbacks.Register(
							new Callback<Func<int, {{a.Types}}, TReturn>>((_, {{a.Discards}}) => returnValue), _returnValueCount);
					}

					return _returnCallbacks;
				}
			}

			/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}" />
			protected ReturnMethodSetup(MockRegistry mockRegistry, string name) : base(name)
			{
				_mockRegistry = mockRegistry;
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.SkippingBaseClass(bool)" />
			IReturnMethodSetup<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.SkippingBaseClass(bool skipBaseClass)
			{
				_skipBaseClass = skipBaseClass;
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.Do(Action)" />
			IReturnMethodSetupCallbackBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.Do(Action callback)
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

			/// <inheritdoc cref="IReturnMethodSetupWithCallback{TReturn, {{a.Types}}}.Do(Action{{{a.Types}}})" />
			IReturnMethodSetupCallbackBuilder<TReturn, {{a.Types}}> IReturnMethodSetupWithCallback<TReturn, {{a.Types}}>.Do(Action<{{a.Types}}> callback)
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

			/// <inheritdoc cref="IReturnMethodSetupWithCallback{TReturn, {{a.Types}}}.Do(Action{int, {{a.Types}}})" />
			IReturnMethodSetupCallbackBuilder<TReturn, {{a.Types}}> IReturnMethodSetupWithCallback<TReturn, {{a.Types}}>.Do(Action<int, {{a.Types}}> callback)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new(callback);
				_callbacks = _callbacks.Register(currentCallback);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.TransitionTo(string)" />
			IReturnMethodSetupParallelCallbackBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.TransitionTo(string scenario)
			{
				Callback<Action<int, {{a.Types}}>> currentCallback = new((_, {{a.Discards}}) => _mockRegistry.TransitionTo(scenario));
				currentCallback.InParallel();
				_callbacks = _callbacks.Register(currentCallback);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupWithCallback{TReturn, {{a.Types}}}.Returns(Func{{{a.Types}}, TReturn})" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetupWithCallback<TReturn, {{a.Types}}>.Returns(Func<{{a.Types}}, TReturn> callback)
			{
				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					return callback({{a.Join(i => $"p{i}")}});
				}
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.Returns(Func{TReturn})" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.Returns(Func<TReturn> callback)
			{
				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					return callback();
				}
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.Returns(TReturn)" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.Returns(TReturn returnValue)
			{
				if (!_hasReturnValue && _returnCallbacks is null)
				{
					_returnValue = returnValue;
					_hasReturnValue = true;
					return this;
				}

				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					return returnValue;
				}
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.Throws{TException}()" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.Throws<TException>()
			{
				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw new TException();
				}
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.Throws(Exception)" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.Throws(Exception exception)
			{
				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw exception;
				}
			}

			/// <inheritdoc cref="IReturnMethodSetup{TReturn, {{a.Types}}}.Throws(Func{Exception})" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetup<TReturn, {{a.Types}}>.Throws(Func<Exception> callback)
			{
				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw callback();
				}
			}

			/// <inheritdoc cref="IReturnMethodSetupWithCallback{TReturn, {{a.Types}}}.Throws(Func{{{a.Types}}, Exception})" />
			IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}> IReturnMethodSetupWithCallback<TReturn, {{a.Types}}>.Throws(Func<{{a.Types}}, Exception> callback)
			{
				Callback<Func<int, {{a.Types}}, TReturn>> currentCallback = new(Delegate);
				_returnCallbacks = ReturnCallbacks.Register(currentCallback);
				return this;

				[DebuggerNonUserCode]
				TReturn Delegate(int _, {{a.Join(i => $"T{i} p{i}")}})
				{
					throw callback({{a.Join(i => $"p{i}")}});
				}
			}

			/// <inheritdoc cref="IReturnMethodSetupCallbackBuilder{TReturn, {{a.Types}}}.InParallel()" />
			IReturnMethodSetupParallelCallbackBuilder<TReturn, {{a.Types}}> IReturnMethodSetupCallbackBuilder<TReturn, {{a.Types}}>.InParallel()
			{
				_callbacks?.Active?.InParallel();
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupParallelCallbackBuilder{TReturn, {{a.Types}}}.When(Func{int, bool})" />
			IReturnMethodSetupCallbackWhenBuilder<TReturn, {{a.Types}}> IReturnMethodSetupParallelCallbackBuilder<TReturn, {{a.Types}}>.When(Func<int, bool> predicate)
			{
				_callbacks?.Active?.When(predicate);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupCallbackWhenBuilder{TReturn, {{a.Types}}}.For(int)" />
			IReturnMethodSetupCallbackWhenBuilder<TReturn, {{a.Types}}> IReturnMethodSetupCallbackWhenBuilder<TReturn, {{a.Types}}>.For(int times)
			{
				_callbacks?.Active?.For(times);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupCallbackWhenBuilder{TReturn, {{a.Types}}}.Only(int)" />
			IReturnMethodSetup<TReturn, {{a.Types}}> IReturnMethodSetupCallbackWhenBuilder<TReturn, {{a.Types}}>.Only(int times)
			{
				_callbacks?.Active?.Only(times);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupReturnBuilder{TReturn, {{a.Types}}}.When(Func{int, bool})" />
			IReturnMethodSetupReturnWhenBuilder<TReturn, {{a.Types}}> IReturnMethodSetupReturnBuilder<TReturn, {{a.Types}}>.When(Func<int, bool> predicate)
			{
				ReturnCallbacks?.Active?.When(predicate);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupReturnWhenBuilder{TReturn, {{a.Types}}}.For(int)" />
			IReturnMethodSetupReturnWhenBuilder<TReturn, {{a.Types}}> IReturnMethodSetupReturnWhenBuilder<TReturn, {{a.Types}}>.For(int times)
			{
				ReturnCallbacks?.Active?.For(times);
				return this;
			}

			/// <inheritdoc cref="IReturnMethodSetupReturnWhenBuilder{TReturn, {{a.Types}}}.Only(int)" />
			IReturnMethodSetup<TReturn, {{a.Types}}> IReturnMethodSetupReturnWhenBuilder<TReturn, {{a.Types}}>.Only(int times)
			{
				ReturnCallbacks?.Active?.Only(times);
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
			///     Flag indicating, if any return callbacks have been registered on this setup.
			/// </summary>
			public bool HasReturnCallbacks => _hasReturnValue || _returnCallbacks is { Count: > 0, };

			/// <summary>
			///     Gets the flag indicating if the base class implementation should be skipped.
			/// </summary>
			public bool SkipBaseClass(MockBehavior behavior)
				=> _skipBaseClass ?? behavior.SkipBaseClass;

			/// <summary>
			///     Tries to get the registered return value if any is set up for the specified parameter {{a.Plural("value", "values")}} {{a.ParamRefs(i => $"p{i}")}}.
			/// </summary>
			public bool TryGetReturnValue({{a.Join(i => $"T{i} p{i}")}}, out TReturn returnValue)
			{
				if (_hasReturnValue)
				{
					_returnValueCount++;
					returnValue = _returnValue;
					return true;
				}

				if (_returnCallbacks != null)
				{
					foreach (Callback<Func<int, {{a.Types}}, TReturn>> _ in _returnCallbacks)
					{
						Callback<Func<int, {{a.Types}}, TReturn>> returnCallback =
							_returnCallbacks[_returnCallbacks.CurrentIndex % _returnCallbacks.Count];
						if (returnCallback.Invoke(ref _returnCallbacks.CurrentIndex, {{a.State("p")}},
							    static (count, @delegate, state) => @delegate(count, {{a.StateArguments("p")}}),
							    out TReturn? newValue))
						{
							returnValue = newValue;
							return true;
						}
					}
				}

				returnValue = default!;
				return false;
			}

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
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} matching against <see cref="IParameters" />.
			/// </summary>
			public class WithParameters : ReturnMethodSetup<TReturn, {{a.Types}}>
			{
				{{a.Lines(i => $"private readonly string _parameterName{i};", "\t\t")}}

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}" />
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

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> Parameters switch
					{
						IParametersMatch m => m.Matches([{{a.Join(i => $"p{i}Value")}},]),
						INamedParametersMatch m => m.Matches([{{a.Join(i => $"(_parameterName{i}, p{i}Value)")}},]),
						_ => true,
					};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{FormatType(typeof(TReturn))} {ValueFormatter.FormatMethodName(Name)}({Parameters})";
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} matching against individual <see cref="IParameterMatch{T}" />.
			/// </summary>
			public class WithParameterCollection : ReturnMethodSetup<TReturn, {{a.Types}}>,
				IReturnMethodSetupParameterIgnorer<TReturn, {{a.Types}}>
			{
				private bool _matchAnyParameters;

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}" />
				public WithParameterCollection(MockRegistry mockRegistry, string name, {{a.Join(i => $"IParameterMatch<T{i}> parameter{i}")}})
					: base(mockRegistry, name)
				{
					{{a.Lines(i => $"Parameter{i} = parameter{i};", "\t\t\t")}}
				}

				{{a.Lines(i => Template.ParameterProperty(a, i), "\t\t", blankLines: true)}}

				/// <inheritdoc cref="IReturnMethodSetupParameterIgnorer{TReturn, {{a.Types}}}.AnyParameters()" />
				IReturnMethodSetup<TReturn, {{a.Types}}> IReturnMethodSetupParameterIgnorer<TReturn, {{a.Types}}>.AnyParameters()
				{
					_matchAnyParameters = true;
					return this;
				}

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> _matchAnyParameters || {{a.And(i => $"Parameter{i}.Matches(p{i}Value)")}};

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}.TriggerCallbacks({{a.Types}})" />
				public override void TriggerCallbacks({{a.Join(i => $"T{i} parameter{i}")}})
				{
					{{a.Lines(i => $"Parameter{i}.InvokeCallbacks(parameter{i});", "\t\t\t")}}
					base.TriggerCallbacks({{a.Join(i => $"parameter{i}")}});
				}

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{FormatType(typeof(TReturn))} {ValueFormatter.FormatMethodName(Name)}({{a.Join(i => $"{{Parameter{i}}}")}})";
			}

			/// <summary>
			///     Setup for a method with {{a.Parameters}} where the expected {{a.Plural("value is", "values are")}} stored directly on the
			///     setup, avoiding the per-call <see cref="IParameterMatch{T}" /> {{a.Plural("allocation", "allocations")}} that
			///     <see cref="WithParameterCollection" /> requires.
			/// </summary>
			public class WithLiteralValues : ReturnMethodSetup<TReturn, {{a.Types}}>,
				IReturnMethodSetupParameterIgnorer<TReturn, {{a.Types}}>
			{
				{{a.Lines(i => $"private readonly T{i} _value{i};", "\t\t")}}
				private bool _matchAnyParameters;

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}" />
				public WithLiteralValues(MockRegistry mockRegistry, string name, {{a.Join(i => $"T{i} value{i}")}})
					: base(mockRegistry, name)
				{
					{{a.Lines(i => $"_value{i} = value{i};", "\t\t\t")}}
				}

				/// <inheritdoc cref="IReturnMethodSetupParameterIgnorer{TReturn, {{a.Types}}}.AnyParameters()" />
				IReturnMethodSetup<TReturn, {{a.Types}}> IReturnMethodSetupParameterIgnorer<TReturn, {{a.Types}}>.AnyParameters()
				{
					_matchAnyParameters = true;
					return this;
				}

				/// <inheritdoc cref="ReturnMethodSetup{TReturn, {{a.Types}}}.Matches({{a.Types}})" />
				public override bool Matches({{a.Join(i => $"T{i} p{i}Value")}})
					=> _matchAnyParameters || {{a.And(i => $"EqualityComparer<T{i}>.Default.Equals(_value{i}, p{i}Value)")}};

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{FormatType(typeof(TReturn))} {ValueFormatter.FormatMethodName(Name)}({{a.Join(i => $"{{FormatLiteralValue(_value{i})}}")}})";
			}
		}

		""";
}

namespace Mockolate.ArityGenerator.Templates;

internal static class IndexerSetupTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Setup",
			["System", "System.ComponentModel", "System.Diagnostics", "Mockolate.Exceptions", "Mockolate.Interactions", "Mockolate.Internals", "Mockolate.Parameters",],
			Declaration);

	private static string Declaration(Arity a)
	{
		string g = $"TValue, {a.Types}";
		string ps = a.Join(i => $"T{i} p{i}");
		string args = a.Join(i => $"p{i}");
		return $$"""
			/// <summary>
			///     Sets up a <typeparamref name="TValue" /> indexer for {{a.TypeParamRefs}}.
			/// </summary>
			/// <remarks>
			///     This type is public only so that generated code can use it; it is not intended to be used directly.
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[DebuggerNonUserCode]
			#endif
			public class IndexerSetup<{{g}}>(MockRegistry mockRegistry, {{a.Join(i => $"IParameterMatch<T{i}> parameter{i}")}}) : IndexerSetup(mockRegistry),
				IIndexerSetupWithCallback<{{g}}>,
				IIndexerGetterSetupCallbackBuilder<{{g}}>, IIndexerSetterSetupCallbackBuilder<{{g}}>,
				IIndexerSetupReturnBuilder<{{g}}>,
				IIndexerGetterSetupWithCallback<{{g}}>, IIndexerSetterSetupWithCallback<{{g}}>,
				IIndexerGetterOnlySetup<{{g}}>, IIndexerSetterOnlySetup<{{g}}>,
				IIndexerGetterOnlyGetterSetup<{{g}}>, IIndexerSetterOnlySetterSetup<{{g}}>,
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}>,
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}>,
				IIndexerGetterOnlySetupReturnBuilder<{{g}}>
			{
				private Callbacks<Action<int, {{a.Types}}, TValue>>? _getterCallbacks;
				private Callbacks<Func<int, {{a.Types}}, TValue, TValue>>? _returnCallbacks;
				private TValue _returnValue = default!;
				private bool _hasReturnValue;
				private int _returnValueCount;
				private Callbacks<Action<int, {{a.Types}}, TValue>>? _setterCallbacks;
				private Func<{{a.Types}}, TValue>? _initialization;
				private bool? _skipBaseClass;

				/// <summary>
				///     The return callbacks, after turning a directly stored return value into a regular callback.
				/// </summary>
				private Callbacks<Func<int, {{a.Types}}, TValue, TValue>>? ReturnCallbacks
				{
					get
					{
						if (_hasReturnValue)
						{
							TValue returnValue = _returnValue;
							_hasReturnValue = false;
							_returnValue = default!;
							_returnCallbacks = _returnCallbacks.Register(
								new Callback<Func<int, {{a.Types}}, TValue, TValue>>((_, {{a.Discards}}, _) => returnValue), _returnValueCount);
						}

						return _returnCallbacks;
					}
				}

				/// <inheritdoc cref="IIndexerGetterSetup{{{g}}}.Do(Action)" />
				IIndexerGetterSetupCallbackBuilder<{{g}}> IIndexerGetterSetup<{{g}}>.Do(Action callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(Delegate);
					_getterCallbacks = _getterCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					void Delegate(int _, {{ps}}, TValue currentValue)
					{
						callback();
					}
				}

				/// <inheritdoc cref="IIndexerGetterSetupWithCallback{{{g}}}.Do(Action{{{a.Types}}})" />
				IIndexerGetterSetupCallbackBuilder<{{g}}> IIndexerGetterSetupWithCallback<{{g}}>.Do(Action<{{a.Types}}> callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(Delegate);
					_getterCallbacks = _getterCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					void Delegate(int _, {{ps}}, TValue currentValue)
					{
						callback({{args}});
					}
				}

				/// <inheritdoc cref="IIndexerGetterSetupWithCallback{{{g}}}.Do(Action{{{a.Types}}, TValue})" />
				IIndexerGetterSetupCallbackBuilder<{{g}}> IIndexerGetterSetupWithCallback<{{g}}>.Do(Action<{{a.Types}}, TValue> callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(Delegate);
					_getterCallbacks = _getterCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					void Delegate(int _, {{ps}}, TValue v)
					{
						callback({{args}}, v);
					}
				}

				/// <inheritdoc cref="IIndexerGetterSetupWithCallback{{{g}}}.Do(Action{int, {{a.Types}}, TValue})" />
				IIndexerGetterSetupCallbackBuilder<{{g}}> IIndexerGetterSetupWithCallback<{{g}}>.Do(Action<int, {{a.Types}}, TValue> callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(callback);
					_getterCallbacks = _getterCallbacks.Register(currentCallback);
					return this;
				}

				IIndexerGetterSetupParallelCallbackBuilder<{{g}}> IIndexerGetterSetup<{{g}}>.TransitionTo(string scenario)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new((_, {{a.Discards}}, _) =>
						TransitionScenario(scenario));
					currentCallback.InParallel();
					_getterCallbacks = _getterCallbacks.Register(currentCallback);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterSetup{{{g}}}.Do(Action)" />
				IIndexerSetterSetupCallbackBuilder<{{g}}> IIndexerSetterSetup<{{g}}>.Do(Action callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(Delegate);
					_setterCallbacks = _setterCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					void Delegate(int _, {{ps}}, TValue newValue)
					{
						callback();
					}
				}

				/// <inheritdoc cref="IIndexerSetterSetup{{{g}}}.Do(Action{TValue})" />
				IIndexerSetterSetupCallbackBuilder<{{g}}> IIndexerSetterSetup<{{g}}>.Do(Action<TValue> callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(Delegate);
					_setterCallbacks = _setterCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					void Delegate(int _, {{ps}}, TValue v)
					{
						callback(v);
					}
				}

				/// <inheritdoc cref="IIndexerSetterSetupWithCallback{{{g}}}.Do(Action{{{a.Types}}, TValue})" />
				IIndexerSetterSetupCallbackBuilder<{{g}}> IIndexerSetterSetupWithCallback<{{g}}>.Do(Action<{{a.Types}}, TValue> callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(Delegate);
					_setterCallbacks = _setterCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					void Delegate(int _, {{ps}}, TValue v)
					{
						callback({{args}}, v);
					}
				}

				/// <inheritdoc cref="IIndexerSetterSetupWithCallback{{{g}}}.Do(Action{int, {{a.Types}}, TValue})" />
				IIndexerSetterSetupCallbackBuilder<{{g}}> IIndexerSetterSetupWithCallback<{{g}}>.Do(Action<int, {{a.Types}}, TValue> callback)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new(callback);
					_setterCallbacks = _setterCallbacks.Register(currentCallback);
					return this;
				}

				IIndexerSetterSetupParallelCallbackBuilder<{{g}}> IIndexerSetterSetup<{{g}}>.TransitionTo(string scenario)
				{
					Callback<Action<int, {{a.Types}}, TValue>> currentCallback = new((_, {{a.Discards}}, _) =>
						TransitionScenario(scenario));
					currentCallback.InParallel();
					_setterCallbacks = _setterCallbacks.Register(currentCallback);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.SkippingBaseClass(bool)" />
				public IIndexerSetup<{{g}}> SkippingBaseClass(bool skipBaseClass = true)
				{
					_skipBaseClass = skipBaseClass;
					return this;
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.InitializeWith(TValue)" />
				public IIndexerSetupWithCallback<{{g}}> InitializeWith(TValue value)
				{
					if (_initialization is not null)
					{
						throw new MockException("The indexer is already initialized. You cannot initialize it twice.");
					}

					_initialization = ({{a.Discards}}) => value;
					return this;
				}

				IIndexerSetup<{{g}}> IIndexerSetup<{{g}}>.InitializeWith(TValue value)
					=> InitializeWith(value);

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.InitializeWith(Func{{{a.Types}}, TValue})" />
				public IIndexerSetup<{{g}}> InitializeWith(Func<{{a.Types}}, TValue> valueGenerator)
				{
					if (_initialization is not null)
					{
						throw new MockException("The indexer is already initialized. You cannot initialize it twice.");
					}

					_initialization = valueGenerator;
					return this;
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.OnGet" />
				public IIndexerGetterSetupWithCallback<{{g}}> OnGet
					=> this;

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.OnSet" />
				public IIndexerSetterSetupWithCallback<{{g}}> OnSet
					=> this;

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Returns(TValue)" />
				public IIndexerSetupReturnBuilder<{{g}}> Returns(TValue returnValue)
				{
					if (!_hasReturnValue && _returnCallbacks is null)
					{
						_returnValue = returnValue;
						_hasReturnValue = true;
						return this;
					}

					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						return returnValue;
					}
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Returns(Func{TValue})" />
				public IIndexerSetupReturnBuilder<{{g}}> Returns(Func<TValue> callback)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						return callback();
					}
				}

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Returns(Func{{{a.Types}}, TValue})" />
				public IIndexerSetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TValue> callback)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						return callback({{args}});
					}
				}

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Returns(Func{{{a.Types}}, TValue, TValue})" />
				public IIndexerSetupReturnBuilder<{{g}}> Returns(Func<{{a.Types}}, TValue, TValue> callback)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue v)
					{
						return callback({{args}}, v);
					}
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Throws{TException}()" />
				public IIndexerSetupReturnBuilder<{{g}}> Throws<TException>()
					where TException : Exception, new()
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						throw new TException();
					}
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Throws(Exception)" />
				public IIndexerSetupReturnBuilder<{{g}}> Throws(Exception exception)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						throw exception;
					}
				}

				/// <inheritdoc cref="IIndexerSetup{{{g}}}.Throws(Func{Exception})" />
				public IIndexerSetupReturnBuilder<{{g}}> Throws(Func<Exception> callback)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						throw callback();
					}
				}

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Throws(Func{{{a.Types}}, Exception})" />
				public IIndexerSetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, Exception> callback)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue currentValue)
					{
						throw callback({{args}});
					}
				}

				/// <inheritdoc cref="IIndexerSetupWithCallback{{{g}}}.Throws(Func{{{a.Types}}, TValue, Exception})" />
				public IIndexerSetupReturnBuilder<{{g}}> Throws(Func<{{a.Types}}, TValue, Exception> callback)
				{
					Callback<Func<int, {{a.Types}}, TValue, TValue>> currentCallback = new(Delegate);
					_returnCallbacks = ReturnCallbacks.Register(currentCallback);
					return this;

					[DebuggerNonUserCode]
					TValue Delegate(int _, {{ps}}, TValue v)
					{
						throw callback({{args}}, v);
					}
				}

				/// <inheritdoc cref="IIndexerGetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerGetterSetupCallbackWhenBuilder<{{g}}> IIndexerGetterSetupParallelCallbackBuilder<{{g}}>.When(Func<int, bool> predicate)
				{
					_getterCallbacks?.Active?.When(predicate);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterSetupCallbackBuilder{{{g}}}.InParallel()" />
				IIndexerGetterSetupParallelCallbackBuilder<{{g}}> IIndexerGetterSetupCallbackBuilder<{{g}}>.InParallel()
				{
					_getterCallbacks?.Active?.InParallel();
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterSetupCallbackWhenBuilder{{{g}}}.For(int)" />
				IIndexerGetterSetupCallbackWhenBuilder<{{g}}> IIndexerGetterSetupCallbackWhenBuilder<{{g}}>.For(int times)
				{
					_getterCallbacks?.Active?.For(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterSetupCallbackWhenBuilder{{{g}}}.Only(int)" />
				IIndexerSetup<{{g}}> IIndexerGetterSetupCallbackWhenBuilder<{{g}}>.Only(int times)
				{
					_getterCallbacks?.Active?.Only(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterSetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerSetterSetupCallbackWhenBuilder<{{g}}> IIndexerSetterSetupParallelCallbackBuilder<{{g}}>.When(Func<int, bool> predicate)
				{
					_setterCallbacks?.Active?.When(predicate);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterSetupCallbackBuilder{{{g}}}.InParallel()" />
				IIndexerSetterSetupParallelCallbackBuilder<{{g}}> IIndexerSetterSetupCallbackBuilder<{{g}}>.InParallel()
				{
					_setterCallbacks?.Active?.InParallel();
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterSetupCallbackWhenBuilder{{{g}}}.For(int)" />
				IIndexerSetterSetupCallbackWhenBuilder<{{g}}> IIndexerSetterSetupCallbackWhenBuilder<{{g}}>.For(int times)
				{
					_setterCallbacks?.Active?.For(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterSetupCallbackWhenBuilder{{{g}}}.Only(int)" />
				IIndexerSetup<{{g}}> IIndexerSetterSetupCallbackWhenBuilder<{{g}}>.Only(int times)
				{
					_setterCallbacks?.Active?.Only(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetupReturnBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerSetupReturnWhenBuilder<{{g}}> IIndexerSetupReturnBuilder<{{g}}>.When(Func<int, bool> predicate)
				{
					ReturnCallbacks?.Active?.When(predicate);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetupReturnWhenBuilder{{{g}}}.For(int)" />
				IIndexerSetupReturnWhenBuilder<{{g}}> IIndexerSetupReturnWhenBuilder<{{g}}>.For(int times)
				{
					ReturnCallbacks?.Active?.For(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetupReturnWhenBuilder{{{g}}}.Only(int)" />
				IIndexerSetup<{{g}}> IIndexerSetupReturnWhenBuilder<{{g}}>.Only(int times)
				{
					ReturnCallbacks?.Active?.Only(times);
					return this;
				}

				/// <inheritdoc cref="object.ToString()" />
				public override string ToString()
					=> $"{FormatType(typeof(TValue))} this[{{a.Join(i => $"{{parameter{i}}}")}}]";

				/// <inheritdoc cref="IndexerSetup.SkipBaseClass()" />
				public override bool? SkipBaseClass()
					=> _skipBaseClass;

				/// <summary>
				///     Check if the setup matches the specified parameter {{a.Plural("value", "values")}} {{a.ParamRefs(i => $"p{i}")}}.
				/// </summary>
				public virtual bool Matches({{ps}})
				{
					if ({{a.Join(i => $"!parameter{i}.Matches(p{i})", " || ")}})
					{
						return false;
					}

					{{a.Lines(i => $"parameter{i}.InvokeCallbacks(p{i});", "\t\t")}}
					return true;
				}

				/// <summary>
				///     Check if the setup matches the specified parameter values.
				/// </summary>
				public virtual bool Matches({{ps}}, TValue value)
					=> Matches({{args}});

				/// <inheritdoc cref="IndexerSetup.MatchesAccess(IndexerAccess)" />
				protected override bool MatchesAccess(IndexerAccess access)
				{
					if (access is IndexerGetterAccess<{{a.Types}}> getter)
					{
						return Matches({{a.Join(i => $"getter.Parameter{i}")}});
					}

					if (access is IndexerSetterAccess<{{a.Types}}, TValue> setter)
					{
						return Matches({{a.Join(i => $"setter.Parameter{i}")}}, setter.TypedValue);
					}

					return false;
				}

				/// <inheritdoc cref="IndexerSetup.GetResult{TResult}(IndexerAccess, MockBehavior, TResult)" />
				public override TResult GetResult<TResult>(IndexerAccess access, MockBehavior behavior, TResult baseValue)
				{
					if (!TryExtractParameters(access, {{a.Join(i => $"out T{i} p{i}")}}))
					{
						return baseValue;
					}

					TValue currentValue = TryCast(baseValue, out TValue casted, behavior) ? casted : default!;
					currentValue = ExecuteGetterCallbacks({{args}}, currentValue);
					currentValue = ExecuteReturnCallbacks({{args}}, currentValue);
					access.StoreValue(currentValue);
					return TryCast(currentValue, out TResult result, behavior) ? result : baseValue;
				}

				/// <inheritdoc cref="IndexerSetup.GetResult{TResult}(IndexerAccess, MockBehavior, Func{MockBehavior, TResult})" />
				public override TResult GetResult<TResult>(IndexerAccess access, MockBehavior behavior, Func<MockBehavior, TResult> defaultValueGenerator)
				{
					if (!TryExtractParameters(access, {{a.Join(i => $"out T{i} p{i}")}}))
					{
						return defaultValueGenerator(behavior);
					}

					TValue currentValue;
					if (access.TryFindStoredValue(out TValue existing))
					{
						currentValue = existing;
					}
					else if (_initialization is not null)
					{
						currentValue = _initialization.Invoke({{args}});
					}
					else
					{
						currentValue = TryCast(AutoMocks.Or(behavior, defaultValueGenerator(behavior), access), out TValue casted, behavior)
							? casted
							: default!;
					}

					currentValue = ExecuteGetterCallbacks({{args}}, currentValue);
					currentValue = ExecuteReturnCallbacks({{args}}, currentValue);
					access.StoreValue(currentValue);
					return TryCast(currentValue, out TResult result, behavior)
						? result
						: defaultValueGenerator(behavior);
				}

				/// <inheritdoc cref="IndexerSetup.GetResult{TResult}(IndexerAccess, MockBehavior, Func{TResult})" />
				public override TResult GetResult<TResult>(IndexerAccess access, MockBehavior behavior, Func<TResult> defaultValueGenerator)
				{
					if (!TryExtractParameters(access, {{a.Join(i => $"out T{i} p{i}")}}))
					{
						return defaultValueGenerator();
					}

					TValue currentValue;
					if (access.TryFindStoredValue(out TValue existing))
					{
						currentValue = existing;
					}
					else if (_initialization is not null)
					{
						currentValue = _initialization.Invoke({{args}});
					}
					else
					{
						currentValue = TryCast(defaultValueGenerator(), out TValue casted, behavior) ? casted : default!;
					}

					currentValue = ExecuteGetterCallbacks({{args}}, currentValue);
					currentValue = ExecuteReturnCallbacks({{args}}, currentValue);
					access.StoreValue(currentValue);
					return TryCast(currentValue, out TResult result, behavior) ? result : defaultValueGenerator();
				}

				/// <inheritdoc cref="IndexerSetup.SetResult{TResult}(IndexerAccess, MockBehavior, TResult)" />
				public override void SetResult<TResult>(IndexerAccess access, MockBehavior behavior, TResult value)
				{
					access.StoreValue(value);
					if (!TryExtractParameters(access, {{a.Join(i => $"out T{i} p{i}")}}))
					{
						return;
					}

					if (!TryCast(value, out TValue resultValue, behavior))
					{
						return;
					}

					ExecuteSetterCallbacks({{args}}, resultValue);
				}

				internal TValue GetResult(IndexerValueStorage<TValue> leaf, {{ps}}, MockBehavior behavior, Func<MockBehavior, TValue> defaultValueGenerator)
				{
					TValue currentValue;
					if (leaf.HasValue)
					{
						currentValue = leaf.Value;
					}
					else if (_initialization is not null)
					{
						currentValue = _initialization.Invoke({{args}});
					}
					else
					{
						currentValue = AutoMocks.Or(behavior, defaultValueGenerator(behavior), leaf);
					}

					currentValue = ExecuteGetterCallbacks({{args}}, currentValue);
					currentValue = ExecuteReturnCallbacks({{args}}, currentValue);
					leaf.Store(currentValue);
					return currentValue;
				}

				internal TValue GetResultWithBase(IndexerValueStorage<TValue> leaf, {{ps}}, TValue baseValue)
				{
					TValue currentValue = ExecuteGetterCallbacks({{args}}, baseValue);
					currentValue = ExecuteReturnCallbacks({{args}}, currentValue);
					leaf.Store(currentValue);
					return currentValue;
				}

				internal void SetResult(IndexerValueStorage<TValue> leaf, {{ps}}, TValue value)
				{
					leaf.Store(value);
					ExecuteSetterCallbacks({{args}}, value);
				}

				private void ExecuteSetterCallbacks({{ps}}, TValue resultValue)
				{
					if (_setterCallbacks is not null)
					{
						bool wasInvoked = false;
						int currentSetterCallbacksIndex = _setterCallbacks.CurrentIndex;
						for (int i = 0; i < _setterCallbacks.Count; i++)
						{
							Callback<Action<int, {{a.Types}}, TValue>> setterCallback =
								_setterCallbacks[(currentSetterCallbacksIndex + i) % _setterCallbacks.Count];
							if (setterCallback.Invoke(wasInvoked, ref _setterCallbacks.CurrentIndex, ({{args}}, resultValue),
								    static (count, @delegate, state) => @delegate(count, {{a.Join(i => $"state.p{i}")}}, state.resultValue)))
							{
								wasInvoked = true;
							}
						}
					}
				}

				private TValue ExecuteGetterCallbacks({{ps}}, TValue currentValue)
				{
					if (_getterCallbacks is not null)
					{
						bool wasInvoked = false;
						int currentGetterCallbacksIndex = _getterCallbacks.CurrentIndex;
						for (int i = 0; i < _getterCallbacks.Count; i++)
						{
							Callback<Action<int, {{a.Types}}, TValue>> getterCallback =
								_getterCallbacks[(currentGetterCallbacksIndex + i) % _getterCallbacks.Count];
							if (getterCallback.Invoke(wasInvoked, ref _getterCallbacks.CurrentIndex, ({{args}}, currentValue),
								    static (count, @delegate, state) => @delegate(count, {{a.Join(i => $"state.p{i}")}}, state.currentValue)))
							{
								wasInvoked = true;
							}
						}
					}

					return currentValue;
				}

				private TValue ExecuteReturnCallbacks({{ps}}, TValue currentValue)
				{
					if (_hasReturnValue)
					{
						_returnValueCount++;
						return _returnValue;
					}

					if (_returnCallbacks is not null)
					{
						foreach (Callback<Func<int, {{a.Types}}, TValue, TValue>> _ in _returnCallbacks)
						{
							Callback<Func<int, {{a.Types}}, TValue, TValue>> returnCallback =
								_returnCallbacks[_returnCallbacks.CurrentIndex % _returnCallbacks.Count];
							if (returnCallback.Invoke(ref _returnCallbacks.CurrentIndex, ({{args}}, currentValue),
								    static (count, @delegate, state) => @delegate(count, {{a.Join(i => $"state.p{i}")}}, state.currentValue),
								    out TValue? newValue))
							{
								return newValue!;
							}
						}
					}

					return currentValue;
				}

				private static bool TryExtractParameters(IndexerAccess access, {{a.Join(i => $"out T{i} p{i}")}})
				{
					if (access is IndexerGetterAccess<{{a.Types}}> getter)
					{
						{{a.Lines(i => $"p{i} = getter.Parameter{i};", "\t\t\t")}}
						return true;
					}

					if (access is IndexerSetterAccess<{{a.Types}}, TValue> setter)
					{
						{{a.Lines(i => $"p{i} = setter.Parameter{i};", "\t\t\t")}}
						return true;
					}

					{{a.Lines(i => $"p{i} = default!;", "\t\t")}}
					return false;
				}

				#region Accessor-restricted views

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.SkippingBaseClass(bool)" />
				IIndexerGetterOnlySetup<{{g}}> IIndexerGetterOnlySetup<{{g}}>.SkippingBaseClass(bool skipBaseClass)
				{
					SkippingBaseClass(skipBaseClass);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.InitializeWith(TValue)" />
				IIndexerGetterOnlySetup<{{g}}> IIndexerGetterOnlySetup<{{g}}>.InitializeWith(TValue value)
				{
					InitializeWith(value);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.InitializeWith(Func{{{a.Types}}, TValue})" />
				IIndexerGetterOnlySetup<{{g}}> IIndexerGetterOnlySetup<{{g}}>.InitializeWith(Func<{{a.Types}}, TValue> valueGenerator)
				{
					InitializeWith(valueGenerator);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.OnGet" />
				IIndexerGetterOnlyGetterSetup<{{g}}> IIndexerGetterOnlySetup<{{g}}>.OnGet
					=> this;

				/// <inheritdoc cref="IIndexerGetterOnlyGetterSetup{{{g}}}.Do(Action)" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> IIndexerGetterOnlyGetterSetup<{{g}}>.Do(Action callback)
				{
					((IIndexerGetterSetup<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlyGetterSetup{{{g}}}.Do(Action{{{a.Types}}})" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> IIndexerGetterOnlyGetterSetup<{{g}}>.Do(Action<{{a.Types}}> callback)
				{
					((IIndexerGetterSetupWithCallback<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlyGetterSetup{{{g}}}.Do(Action{{{a.Types}}, TValue})" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> IIndexerGetterOnlyGetterSetup<{{g}}>.Do(Action<{{a.Types}}, TValue> callback)
				{
					((IIndexerGetterSetupWithCallback<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlyGetterSetup{{{g}}}.Do(Action{int, {{a.Types}}, TValue})" />
				IIndexerGetterOnlySetupCallbackBuilder<{{g}}> IIndexerGetterOnlyGetterSetup<{{g}}>.Do(Action<int, {{a.Types}}, TValue> callback)
				{
					((IIndexerGetterSetupWithCallback<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlyGetterSetup{{{g}}}.TransitionTo(string)" />
				IIndexerGetterOnlySetupParallelCallbackBuilder<{{g}}> IIndexerGetterOnlyGetterSetup<{{g}}>.TransitionTo(string scenario)
				{
					((IIndexerGetterSetup<{{g}}>)this).TransitionTo(scenario);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupCallbackBuilder{{{g}}}.InParallel()" />
				IIndexerGetterOnlySetupParallelCallbackBuilder<{{g}}> IIndexerGetterOnlySetupCallbackBuilder<{{g}}>.InParallel()
				{
					((IIndexerGetterSetupCallbackBuilder<{{g}}>)this).InParallel();
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}> IIndexerGetterOnlySetupParallelCallbackBuilder<{{g}}>.When(Func<int, bool> predicate)
				{
					((IIndexerGetterSetupParallelCallbackBuilder<{{g}}>)this).When(predicate);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupCallbackWhenBuilder{{{g}}}.For(int)" />
				IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}> IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}>.For(int times)
				{
					((IIndexerGetterSetupCallbackWhenBuilder<{{g}}>)this).For(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupCallbackWhenBuilder{{{g}}}.Only(int)" />
				IIndexerGetterOnlySetup<{{g}}> IIndexerGetterOnlySetupCallbackWhenBuilder<{{g}}>.Only(int times)
				{
					((IIndexerGetterSetupCallbackWhenBuilder<{{g}}>)this).Only(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Returns(TValue)" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Returns(TValue returnValue)
				{
					Returns(returnValue);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Returns(Func{TValue})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Returns(Func<TValue> callback)
				{
					Returns(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Returns(Func{{{a.Types}}, TValue})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Returns(Func<{{a.Types}}, TValue> callback)
				{
					Returns(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Returns(Func{{{a.Types}}, TValue, TValue})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Returns(Func<{{a.Types}}, TValue, TValue> callback)
				{
					Returns(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Throws{TException}()" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Throws<TException>()
				{
					Throws<TException>();
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Throws(Exception)" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Throws(Exception exception)
				{
					Throws(exception);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Throws(Func{Exception})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Throws(Func<Exception> callback)
				{
					Throws(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Throws(Func{{{a.Types}}, Exception})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Throws(Func<{{a.Types}}, Exception> callback)
				{
					Throws(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetup{{{g}}}.Throws(Func{{{a.Types}}, TValue, Exception})" />
				IIndexerGetterOnlySetupReturnBuilder<{{g}}> IIndexerGetterOnlySetup<{{g}}>.Throws(Func<{{a.Types}}, TValue, Exception> callback)
				{
					Throws(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupReturnBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}> IIndexerGetterOnlySetupReturnBuilder<{{g}}>.When(Func<int, bool> predicate)
				{
					((IIndexerSetupReturnBuilder<{{g}}>)this).When(predicate);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupReturnWhenBuilder{{{g}}}.For(int)" />
				IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}> IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}>.For(int times)
				{
					((IIndexerSetupReturnWhenBuilder<{{g}}>)this).For(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerGetterOnlySetupReturnWhenBuilder{{{g}}}.Only(int)" />
				IIndexerGetterOnlySetup<{{g}}> IIndexerGetterOnlySetupReturnWhenBuilder<{{g}}>.Only(int times)
				{
					((IIndexerSetupReturnWhenBuilder<{{g}}>)this).Only(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetup{{{g}}}.SkippingBaseClass(bool)" />
				IIndexerSetterOnlySetup<{{g}}> IIndexerSetterOnlySetup<{{g}}>.SkippingBaseClass(bool skipBaseClass)
				{
					SkippingBaseClass(skipBaseClass);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetup{{{g}}}.OnSet" />
				IIndexerSetterOnlySetterSetup<{{g}}> IIndexerSetterOnlySetup<{{g}}>.OnSet
					=> this;

				/// <inheritdoc cref="IIndexerSetterOnlySetterSetup{{{g}}}.Do(Action)" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> IIndexerSetterOnlySetterSetup<{{g}}>.Do(Action callback)
				{
					((IIndexerSetterSetup<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetterSetup{{{g}}}.Do(Action{TValue})" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> IIndexerSetterOnlySetterSetup<{{g}}>.Do(Action<TValue> callback)
				{
					((IIndexerSetterSetup<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetterSetup{{{g}}}.Do(Action{{{a.Types}}, TValue})" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> IIndexerSetterOnlySetterSetup<{{g}}>.Do(Action<{{a.Types}}, TValue> callback)
				{
					((IIndexerSetterSetupWithCallback<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetterSetup{{{g}}}.Do(Action{int, {{a.Types}}, TValue})" />
				IIndexerSetterOnlySetupCallbackBuilder<{{g}}> IIndexerSetterOnlySetterSetup<{{g}}>.Do(Action<int, {{a.Types}}, TValue> callback)
				{
					((IIndexerSetterSetupWithCallback<{{g}}>)this).Do(callback);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetterSetup{{{g}}}.TransitionTo(string)" />
				IIndexerSetterOnlySetupParallelCallbackBuilder<{{g}}> IIndexerSetterOnlySetterSetup<{{g}}>.TransitionTo(string scenario)
				{
					((IIndexerSetterSetup<{{g}}>)this).TransitionTo(scenario);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetupCallbackBuilder{{{g}}}.InParallel()" />
				IIndexerSetterOnlySetupParallelCallbackBuilder<{{g}}> IIndexerSetterOnlySetupCallbackBuilder<{{g}}>.InParallel()
				{
					((IIndexerSetterSetupCallbackBuilder<{{g}}>)this).InParallel();
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetupParallelCallbackBuilder{{{g}}}.When(Func{int, bool})" />
				IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}> IIndexerSetterOnlySetupParallelCallbackBuilder<{{g}}>.When(Func<int, bool> predicate)
				{
					((IIndexerSetterSetupParallelCallbackBuilder<{{g}}>)this).When(predicate);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetupCallbackWhenBuilder{{{g}}}.For(int)" />
				IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}> IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}>.For(int times)
				{
					((IIndexerSetterSetupCallbackWhenBuilder<{{g}}>)this).For(times);
					return this;
				}

				/// <inheritdoc cref="IIndexerSetterOnlySetupCallbackWhenBuilder{{{g}}}.Only(int)" />
				IIndexerSetterOnlySetup<{{g}}> IIndexerSetterOnlySetupCallbackWhenBuilder<{{g}}>.Only(int times)
				{
					((IIndexerSetterSetupCallbackWhenBuilder<{{g}}>)this).Only(times);
					return this;
				}

				#endregion Accessor-restricted views
			}

			""";
	}
}

namespace Mockolate.ArityGenerator.Templates;

internal static class RefStructIndexerSetupTemplate
{
	public static string Render()
		=> RefStruct.File(["System", "System.ComponentModel", "Mockolate.Parameters",],
			a => Interface(a) + "\n" + Class(a));

	private static string Interface(Arity a)
	{
		string setup = $"IRefStructIndexerSetup<TValue, {a.Types}>";
		return $$"""
			/// <summary>
			///     Combined getter + setter setup for a ref-struct-keyed indexer with {{a.CountWord}} keys.
			///     See <see cref="IRefStructIndexerSetup{TValue, T}" />.
			/// </summary>
			public interface {{setup}} : IMethodSetup
				{{RefStruct.Constraints(a)}}
			{
				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.SkippingBaseClass(bool)" />
				{{setup}} SkippingBaseClass(bool skipBaseClass = true);

				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.Returns(TValue)" />
				{{setup}} Returns(TValue returnValue);

				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.Returns(Func{TValue})" />
				{{setup}} Returns(Func<TValue> returnFactory);

				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.OnSet(Action{TValue})" />
				{{setup}} OnSet(Action<TValue> callback);

				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.Throws{TException}()" />
				{{setup}} Throws<TException>()
					where TException : Exception, new();

				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.Throws(Exception)" />
				{{setup}} Throws(Exception exception);

				/// <inheritdoc cref="IRefStructIndexerSetup{TValue, T}.Throws(Func{Exception})" />
				{{setup}} Throws(Func<Exception> exceptionFactory);
			}

			""";
	}

	private static string Class(Arity a)
	{
		string t = a.Types;
		string setup = $"IRefStructIndexerSetup<TValue, {t}>";
		string getter = $"IRefStructIndexerGetterSetup<TValue, {t}>";
		string setter = $"IRefStructIndexerSetterSetup<TValue, {t}>";
		string matchers = a.Join(i => $"matcher{i}");
		return $$"""
			/// <summary>
			///     Concrete combined getter + setter setup for a ref-struct-keyed indexer with {{a.CountWord}} keys.
			///     See <see cref="RefStructIndexerSetup{TValue, T}" />.
			/// </summary>
			/// <remarks>
			///     <inheritdoc cref="RefStructIndexerSetup{TValue, T}" path="/remarks" />
			/// </remarks>
			[EditorBrowsable(EditorBrowsableState.Never)]
			#if !DEBUG
			[System.Diagnostics.DebuggerNonUserCode]
			#endif
			public sealed class RefStructIndexerSetup<TValue, {{t}}> : MethodSetup, {{setup}}
				{{RefStruct.Constraints(a)}}
			{
				/// <inheritdoc cref="RefStructIndexerSetup{TValue, T}.Getter" />
				public RefStructIndexerGetterSetup<TValue, {{t}}> Getter { get; }

				/// <inheritdoc cref="RefStructIndexerSetup{TValue, T}.Setter" />
				public RefStructIndexerSetterSetup<TValue, {{t}}> Setter { get; }

				/// <inheritdoc cref="RefStructIndexerSetup{TValue, {{t}}}" />
				public RefStructIndexerSetup(string getterName, string setterName,
					{{RefStruct.MatcherParameters(a)}})
					: base(getterName)
				{
					Getter = new RefStructIndexerGetterSetup<TValue, {{t}}>(getterName, {{matchers}});
					Setter = new RefStructIndexerSetterSetup<TValue, {{t}}>(setterName, {{matchers}});
					Setter.BoundGetter = Getter;
				}

				/// <inheritdoc cref="RefStructIndexerSetup{TValue, T}.MatchesInteraction(Mockolate.Interactions.IMethodInteraction)" />
				protected override bool MatchesInteraction(Interactions.IMethodInteraction interaction) => false;

				{{setup}} {{setup}}.SkippingBaseClass(bool skipBaseClass)
				{
					(({{getter}})Getter).SkippingBaseClass(skipBaseClass);
					(({{setter}})Setter).SkippingBaseClass(skipBaseClass);
					return this;
				}

				{{setup}} {{setup}}.Returns(TValue returnValue)
				{
					(({{getter}})Getter).Returns(returnValue);
					return this;
				}

				{{setup}} {{setup}}.Returns(Func<TValue> returnFactory)
				{
					(({{getter}})Getter).Returns(returnFactory);
					return this;
				}

				{{setup}} {{setup}}.OnSet(Action<TValue> callback)
				{
					(({{setter}})Setter).OnSet(callback);
					return this;
				}

				{{setup}} {{setup}}.Throws<TException>()
				{
					(({{getter}})Getter).Throws<TException>();
					(({{setter}})Setter).Throws<TException>();
					return this;
				}

				{{setup}} {{setup}}.Throws(Exception exception)
				{
					(({{getter}})Getter).Throws(exception);
					(({{setter}})Setter).Throws(exception);
					return this;
				}

				{{setup}} {{setup}}.Throws(Func<Exception> exceptionFactory)
				{
					(({{getter}})Getter).Throws(exceptionFactory);
					(({{setter}})Setter).Throws(exceptionFactory);
					return this;
				}
			}

			""";
	}
}

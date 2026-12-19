namespace Mockolate.ArityGenerator.Templates;

internal static class MockRegistryIndexersTemplate
{
	public static string Render()
		=> Template.File("Mockolate.Internals",
			["System", "Mockolate.Exceptions", "Mockolate.Interactions", "Mockolate.Setup",],
			Declaration);

	private static string Declaration(Arity a)
	{
		string g = $"TValue, {a.Types}";
		string setup = $"IndexerSetup<{g}>";
		string parameters = a.Join(i => $"T{i} parameter{i}");
		string args = a.Join(i => $"parameter{i}");
		string getterAccess = $"new IndexerGetterAccess<{a.Types}>({args})";
		string setterAccess = $"new IndexerSetterAccess<{a.Types}, TValue>({args}, value)";
		string leaf = "Setup.Indexers.GetOrCreateStorage<TValue>(signatureIndex)\n\t\t\t." + a.Join(i => $"GetOrAddChild(parameter{i})", ".");
		string typeParams = a.Lines(i => $"/// <typeparam name=\"T{i}\">The type of indexer parameter {i}.</typeparam>", "\t");
		string paramDocs = a.Lines(i => $"/// <param name=\"parameter{i}\">The value of indexer parameter {i}.</param>", "\t");
		return $$"""
			public partial class MockRegistry
			{
				/// <summary>
				///     Returns the setup that matches the indexer getter access and is not registered under the
				///     <paramref name="memberId" />, or <see langword="null" /> when there is none.
				/// </summary>
				/// <typeparam name="TValue">The indexer's value type.</typeparam>
				{{typeParams}}
				/// <param name="memberId">The generator-emitted member id whose setups were already checked.</param>
				{{paramDocs}}
				public {{setup}}? FindIndexerGetterSetup<{{g}}>(int memberId, {{parameters}})
					=> HasIndexerSetupsBeyond(memberId)
						? GetIndexerSetup<{{setup}}>({{getterAccess}})
						: null;

				/// <summary>
				///     Returns the setup that matches the indexer setter access and is not registered under the
				///     <paramref name="memberId" />, or <see langword="null" /> when there is none.
				/// </summary>
				/// <typeparam name="TValue">The indexer's value type.</typeparam>
				{{typeParams}}
				/// <param name="memberId">The generator-emitted member id whose setups were already checked.</param>
				{{paramDocs}}
				/// <param name="value">The value being assigned.</param>
				public {{setup}}? FindIndexerSetterSetup<{{g}}>(int memberId, {{parameters}}, TValue value)
					=> HasIndexerSetupsBeyond(memberId)
						? GetIndexerSetup<{{setup}}>({{setterAccess}})
						: null;

				/// <summary>
				///     Gets the value of an indexer from the <paramref name="setup" />, or the stored or default value when
				///     <paramref name="setup" /> is <see langword="null" />.
				/// </summary>
				/// <typeparam name="TValue">The indexer's value type.</typeparam>
				{{typeParams}}
				/// <param name="setup">The matching indexer setup, or <see langword="null" />.</param>
				{{paramDocs}}
				/// <param name="defaultValueGenerator">Cached factory invoked with the active <see cref="MockBehavior" /> when a default value is needed.</param>
				/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
				/// <returns>The value of the indexer.</returns>
				/// <exception cref="MockNotSetupException"><paramref name="setup" /> is <see langword="null" />, <see cref="MockBehavior.ThrowWhenNotSetup" /> is <see langword="true" /> and no value was stored.</exception>
				public TValue GetIndexer<{{g}}>({{setup}}? setup, {{parameters}},
					Func<MockBehavior, TValue> defaultValueGenerator, int signatureIndex)
				{
					if (setup is not null && setup.GetType() != typeof({{setup}}))
					{
						return ApplyIndexerSetup<TValue>({{getterAccess}}, setup, defaultValueGenerator, signatureIndex);
					}

					IndexerValueStorage<TValue> leaf = {{leaf}};
					if (setup is not null)
					{
						return setup.GetResult(leaf, {{args}}, Behavior, defaultValueGenerator);
					}

					if (leaf.HasValue)
					{
						return leaf.Value;
					}

					if (Behavior.ThrowWhenNotSetup)
					{
						throw new MockNotSetupException(
							$"{{{getterAccess}}} was accessed without prior setup.");
					}

					TValue value = AutoMocks.Or(Behavior, defaultValueGenerator(Behavior), leaf);
					leaf.Store(value);
					return value;
				}

				/// <summary>
				///     Gets the value of an indexer from the <paramref name="setup" /> starting with the
				///     <paramref name="baseValue" />, or the stored value or <paramref name="baseValue" /> when
				///     <paramref name="setup" /> is <see langword="null" />.
				/// </summary>
				/// <typeparam name="TValue">The indexer's value type.</typeparam>
				{{typeParams}}
				/// <param name="setup">The matching indexer setup, or <see langword="null" />.</param>
				{{paramDocs}}
				/// <param name="baseValue">The value returned by the base class or the wrapped instance.</param>
				/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
				/// <returns>The value of the indexer.</returns>
				public TValue GetIndexer<{{g}}>({{setup}}? setup, {{parameters}}, TValue baseValue,
					int signatureIndex)
				{
					if (setup is not null && setup.GetType() != typeof({{setup}}))
					{
						return ApplyIndexerGetter({{getterAccess}}, setup, baseValue, signatureIndex);
					}

					IndexerValueStorage<TValue> leaf = {{leaf}};
					if (setup is not null)
					{
						return setup.GetResultWithBase(leaf, {{args}}, baseValue);
					}

					if (leaf.HasValue)
					{
						return leaf.Value;
					}

					leaf.Store(baseValue);
					return baseValue;
				}

				/// <summary>
				///     Stores the <paramref name="value" /> of an indexer and applies the <paramref name="setup" />.
				/// </summary>
				/// <typeparam name="TValue">The indexer's value type.</typeparam>
				{{typeParams}}
				/// <param name="setup">The matching indexer setup, or <see langword="null" />.</param>
				{{paramDocs}}
				/// <param name="value">The value being assigned.</param>
				/// <param name="signatureIndex">Index into the mock's indexer-signature table (emitted by the source generator).</param>
				/// <returns><see langword="true" /> when the base-class setter should be skipped.</returns>
				public bool SetIndexer<{{g}}>({{setup}}? setup, {{parameters}}, TValue value,
					int signatureIndex)
				{
					if (setup is not null && setup.GetType() != typeof({{setup}}))
					{
						return ApplyIndexerSetter({{setterAccess}}, setup, value,
							signatureIndex);
					}

					IndexerValueStorage<TValue> leaf = {{leaf}};
					if (setup is null)
					{
						leaf.Store(value);
						return Behavior.SkipBaseClass;
					}

					setup.SetResult(leaf, {{args}}, value);
					return setup.SkipBaseClass() ?? Behavior.SkipBaseClass;
				}
			}

			""";
	}
}

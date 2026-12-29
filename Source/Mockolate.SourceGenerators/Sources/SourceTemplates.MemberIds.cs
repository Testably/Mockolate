using System.Globalization;
using System.Text;
using Mockolate.SourceGenerators.Entities;
using Event = Mockolate.SourceGenerators.Entities.Event;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	/// <summary>
	///     Emits a member-id-keyed lookup of the latest matching <paramref name="methodSetupType" /> setup,
	///     with a slow-path fallback for cases the fast path cannot cover.
	/// </summary>
	/// <remarks>
	///     <para>
	///         Fast path (default scope only): walks the lock-free <c>GetMethodSetupSnapshot</c> array in
	///         reverse and runs <c>Matches({matchArgs})</c> directly. Eliminates the per-call closure
	///         allocation, the string-name comparison, and the lock taken by the legacy
	///         <c>MethodSetups.GetMatching</c> walk.
	///     </para>
	///     <para>
	///         Slow-path fallback: <c>GetMethodSetups</c> when an active scenario is set, and
	///         <c>GetFallbackMethodSetups</c>, which skips the bucket the fast path already searched, when
	///         the fast path finds no match and returns <see langword="null" /> when there is nothing to fall
	///         back to. The member-id array is only populated by the
	///         <c>SetupMethod(int, ...)</c> overloads emitted by the generator; setups registered through the
	///         hand-written <c>SetupMethod(MethodSetup)</c> overload (e.g. the
	///         <c>HttpClientExtensions.SetupMethod</c> pipeline) live only in the string-keyed list, so the
	///         fallback also covers them.
	///     </para>
	/// </remarks>
#pragma warning disable S107 // Methods should not have too many parameters
	internal static void EmitMethodSetupLookup(StringBuilder sb, string indent, string mockRegistry,
		string methodSetup, string methodSetupType, string memberIdRef, string uniqueNameString, string matchArgs,
		bool isGeneric, EquatableArray<MethodParameter> parameters)
#pragma warning restore S107
	{
		// All loop-locals carry the `methodSetup` suffix so they stay distinct across nested scopes.
		string snapshotVar = Helpers.GetUniqueLocalVariableName($"snapshot_{methodSetup}", parameters);
		string nameVar = Helpers.GetUniqueLocalVariableName($"name_{methodSetup}", parameters);
		string indexVar = Helpers.GetUniqueLocalVariableName($"i_{methodSetup}", parameters);
		string itemVar = Helpers.GetUniqueLocalVariableName($"s_{methodSetup}", parameters);

		sb.Append(indent).Append(methodSetupType).Append("? ").Append(methodSetup).Append(" = null;").AppendLine();
		sb.Append(indent).Append("if (string.IsNullOrEmpty(").Append(mockRegistry).Append(".Scenario))").AppendLine();
		sb.Append(indent).Append('{').AppendLine();
		sb.Append(indent).Append("\tglobal::Mockolate.Setup.MethodSetup[]? ").Append(snapshotVar)
			.Append(" = ").Append(mockRegistry).Append(".GetMethodSetupSnapshot(").Append(memberIdRef).Append(");")
			.AppendLine();
		if (isGeneric)
		{
			// A single member id covers every instantiation of a generic method, so the snapshot
			// can hold setups whose closed-generic Name differs from this call site's instantiation.
			// Pre-compute the runtime name and filter the bucket by setup.Name to keep lookups
			// instantiation-scoped.
			sb.Append(indent).Append("\tstring ").Append(nameVar).Append(" = ")
				.Append(uniqueNameString).Append(';').AppendLine();
		}

		sb.Append(indent).Append("\tif (").Append(snapshotVar).Append(" is not null)").AppendLine();
		sb.Append(indent).Append("\t{").AppendLine();
		sb.Append(indent).Append("\t\tfor (int ").Append(indexVar).Append(" = ").Append(snapshotVar)
			.Append(".Length - 1; ").Append(indexVar).Append(" >= 0; ").Append(indexVar).Append("--)").AppendLine();
		sb.Append(indent).Append("\t\t{").AppendLine();
		sb.Append(indent).Append("\t\t\tif (").Append(snapshotVar).Append('[').Append(indexVar)
			.Append("] is ").Append(methodSetupType).Append(' ').Append(itemVar);
		if (isGeneric)
		{
			sb.Append(" && ").Append(itemVar).Append(".Name == ").Append(nameVar);
		}

		sb.Append(" && ").Append(itemVar).Append(".Matches(").Append(matchArgs).Append("))")
			.AppendLine();
		sb.Append(indent).Append("\t\t\t{").AppendLine();
		sb.Append(indent).Append("\t\t\t\t").Append(methodSetup).Append(" = ").Append(itemVar)
			.Append(';').AppendLine();
		sb.Append(indent).Append("\t\t\t\tbreak;").AppendLine();
		sb.Append(indent).Append("\t\t\t}").AppendLine();
		sb.Append(indent).Append("\t\t}").AppendLine();
		sb.Append(indent).Append("\t}").AppendLine();
		string fallbackVar = Helpers.GetUniqueLocalVariableName($"fallback_{methodSetup}", parameters);
		sb.Append(indent).Append("\tif (").Append(methodSetup).Append(" is null && ").Append(mockRegistry)
			.Append(".GetFallbackMethodSetups<").Append(methodSetupType).Append(">(").Append(memberIdRef).Append(", ")
			.Append(isGeneric ? nameVar : uniqueNameString).Append(") is { } ").Append(fallbackVar).Append(')')
			.AppendLine();
		sb.Append(indent).Append("\t{").AppendLine();
		AppendSetupLoop(indent + "\t\t", fallbackVar);
		sb.Append(indent).Append("\t}").AppendLine();
		sb.Append(indent).Append('}').AppendLine();
		sb.Append(indent).Append("else").AppendLine();
		sb.Append(indent).Append('{').AppendLine();
		AppendSetupLoop(indent + "\t",
			$"{mockRegistry}.GetMethodSetups<{methodSetupType}>({uniqueNameString})");
		sb.Append(indent).Append('}').AppendLine();

		void AppendSetupLoop(string loopIndent, string setups)
		{
			sb.Append(loopIndent).Append("foreach (").Append(methodSetupType).Append(' ').Append(itemVar).Append(" in ")
				.Append(setups).Append(')').AppendLine();
			sb.Append(loopIndent).Append('{').AppendLine();
			sb.Append(loopIndent).Append("\tif (").Append(itemVar).Append(".Matches(").Append(matchArgs).Append("))")
				.AppendLine();
			sb.Append(loopIndent).Append("\t{").AppendLine();
			sb.Append(loopIndent).Append("\t\t").Append(methodSetup).Append(" = ").Append(itemVar).Append(';')
				.AppendLine();
			sb.Append(loopIndent).Append("\t\tbreak;").AppendLine();
			sb.Append(loopIndent).Append("\t}").AppendLine();
			sb.Append(loopIndent).Append('}').AppendLine();
		}
	}

	internal static MemberIdTable ComputeMemberIds(params Class[] classes)
		=> ComputeMemberIds(new MemberAliases(), classes);

	/// <remarks>
	///     <paramref name="classes" /> must start with the mocked class, so an aliased member's target
	///     already has an id by the time the additional interface is processed.
	/// </remarks>
	internal static MemberIdTable ComputeMemberIds(MemberAliases aliases, params Class[] classes)
	{
		MemberIdTable table = new(aliases, classes[0]);
		foreach (Class @class in classes)
		{
			AddMissing(@class.AllProperties().Where(p => !p.IsIndexer), table.PropertyGetIds, table.AddProperty,
				table.IsAlias);
			AddMissing(@class.AllEvents(), table.EventSubscribeIds, table.AddEvent, table.IsAlias);
			AddMissing(@class.AllProperties().Where(p => p.IsIndexer), table.IndexerGetIds, table.AddIndexer,
				table.IsAlias);
			AddMissing(@class.AllMethods(), table.MethodIds, table.AddMethod, table.IsAlias);
		}

		return table;
	}

	private static void AddMissing<T>(IEnumerable<T> items, Dictionary<T, int> existing, Action<T> add,
		Func<T, bool> isAlias)
		where T : notnull
	{
		foreach (T item in items)
		{
			if (!existing.ContainsKey(item) && !isAlias(item))
			{
				add(item);
			}
		}
	}

	/// <summary>
	///     Per-member id assignments for a generated mock class. The ids are compile-time constants
	///     emitted into the proxy class body; setup registrations and proxy method bodies look up
	///     setups by id instead of by string name for fast dispatch.
	/// </summary>
	/// <remarks>
	///     Ids are assigned in a deterministic order: properties (get + set), events (subscribe +
	///     unsubscribe), indexers (get + set per signature), methods (overloaded methods receive
	///     distinct ids). The same member always receives the same id across regenerations of a
	///     given class shape.
	/// </remarks>
	internal sealed class MemberIdTable
	{
		private readonly MemberAliases _aliases;
		private readonly List<string> _declarations = new();
		private readonly List<(Property Property, string FieldName)> _propertyGetterAccessFields = new();
		private readonly Class _mockedClass;
		private readonly HashSet<string> _usedIdentifiers = new(StringComparer.Ordinal);
		private readonly HashSet<string> _usedFieldNames = new(StringComparer.Ordinal);
		private readonly Dictionary<string, string> _eventBackingFieldNames = new(StringComparer.Ordinal);

		internal MemberIdTable(MemberAliases aliases, Class mockedClass)
		{
			_aliases = aliases;
			_mockedClass = mockedClass;
			MemberCountName = mockedClass.GetUniqueName("MemberCount", "MockolateMemberCount");
		}

		/// <summary>
		///     The name of the constant that holds the number of member ids.
		/// </summary>
		internal string MemberCountName { get; }

		/// <summary>
		///     True when the member is an additional interface member that the mocked class already
		///     implements, and whose slot is therefore served by the mock's own override.
		/// </summary>
		internal bool IsAlias(Method method) => _aliases.IsAlias(method);

		internal bool IsAlias(Property property) => _aliases.IsAlias(property);

		internal bool IsAlias(Event @event) => _aliases.IsAlias(@event);

		// The setup surface of a base interface declares a member without the explicit implementation that the mock gives
		// it, so comparing the entities by value would assign it an id that the mock never reads.
		internal Dictionary<Method, int> MethodIds { get; } = new(Method.EqualityComparer);
		internal Dictionary<Property, int> PropertyGetIds { get; } = new(Property.EqualityComparer);
		internal Dictionary<Property, int> PropertySetIds { get; } = new(Property.EqualityComparer);
		internal Dictionary<Property, string> PropertyGetterAccessFieldNames { get; } = new(Property.EqualityComparer);
		internal Dictionary<Property, int> IndexerGetIds { get; } = new(Property.EqualityComparer);
		internal Dictionary<Property, int> IndexerSetIds { get; } = new(Property.EqualityComparer);
		internal Dictionary<Event, int> EventSubscribeIds { get; } = new(Event.EqualityComparer);
		internal Dictionary<Event, int> EventUnsubscribeIds { get; } = new(Event.EqualityComparer);

		internal string GetMethodIdentifier(Method method)
			=> _declarations[MethodIds[_aliases.Resolve(method)]];

		internal bool HasIdentifier(string identifier) => _declarations.Contains(identifier);

		/// <summary>
		///     Whether the mock class declares a member id, the member count or a property access with the
		///     <paramref name="name" />.
		/// </summary>
		internal bool Declares(string name)
			=> _declarations.Contains(name) || string.Equals(name, MemberCountName, StringComparison.Ordinal) ||
			   PropertyGetterAccessFieldNames.ContainsValue(name);

		internal string GetPropertyGetIdentifier(Property property)
			=> _declarations[PropertyGetIds[_aliases.Resolve(property)]];

		internal string GetPropertySetIdentifier(Property property)
			=> _declarations[PropertySetIds[_aliases.Resolve(property)]];

		internal string GetIndexerGetIdentifier(Property indexer)
			=> _declarations[IndexerGetIds[_aliases.Resolve(indexer)]];

		internal string GetIndexerSetIdentifier(Property indexer)
			=> _declarations[IndexerSetIds[_aliases.Resolve(indexer)]];

		internal string GetEventSubscribeIdentifier(Event @event)
			=> _declarations[EventSubscribeIds[_aliases.Resolve(@event)]];

		internal string GetEventUnsubscribeIdentifier(Event @event)
			=> _declarations[EventUnsubscribeIds[_aliases.Resolve(@event)]];

		private int AllocateId(string identifier)
		{
			int id = _declarations.Count;
			_declarations.Add(identifier);
			return id;
		}

		private string UniqueIdentifier(string baseIdentifier)
		{
			string sanitized = Sanitize(baseIdentifier);
			string identifier = sanitized;
			int count = 1;
			// A suffixed identifier can equal the identifier of another member (`Foo_2`), and the fields
			// named after the identifier share their scope with the members of the mocked class.
			while (_mockedClass.HasReservedName("MemberId_" + identifier) ||
			       _mockedClass.HasReservedName("PropertyAccess_" + identifier) ||
			       !_usedIdentifiers.Add(identifier))
			{
				identifier = sanitized + "_" + (++count).ToString(CultureInfo.InvariantCulture);
			}

			return identifier;
		}

		/// <summary>
		///     Reserves the <paramref name="name" /> of a generated member, or returns <see langword="false" /> when it is
		///     already taken.
		/// </summary>
		internal bool TryReserveName(string name) => _usedFieldNames.Add(name);

		/// <summary>
		///     Returns a name for a field of the mock class that starts with <paramref name="baseName" /> and differs
		///     from the fields named before and from the members of the mocked class.
		/// </summary>
		internal string UniqueFieldName(string baseName)
		{
			string name = baseName;
			int count = 1;
			while (_mockedClass.HasReservedName(name) || !_usedFieldNames.Add(name))
			{
				name = baseName + "_" + (++count).ToString(CultureInfo.InvariantCulture);
			}

			return name;
		}

		/// <summary>
		///     The name of the field that holds the subscribers of the <paramref name="event" />, which its accessors
		///     and its raise methods share.
		/// </summary>
		internal string GetEventBackingFieldName(Event @event)
		{
			string baseName = @event.GetBackingFieldName();
			if (!_eventBackingFieldNames.TryGetValue(baseName, out string? name))
			{
				name = UniqueFieldName(baseName);
				_eventBackingFieldNames[baseName] = name;
			}

			return name;
		}

		internal void AddProperty(Property property)
		{
			string identifierGet = UniqueIdentifier(property.Name + "_Get");
			int getId = AllocateId("MemberId_" + identifierGet);
			PropertyGetIds[property] = getId;

			// PropertyGetterAccess is identified solely by Name, so the generator emits one
			// static readonly per-property singleton next to MemberId_<X>_Get and reuses it for
			// every recorded access. Sharing one reference is safe because the only two
			// reference-keyed verification paths in the codebase tolerate it: the
			// MockInteractions._verified filter is all-or-nothing per matched property
			// (every recording of a getter shares the same predicate result), and
			// VerificationResultExtensions.Then walks the snapshot positionally so repeated
			// occurrences of the same reference still resolve to distinct positions.
			string accessFieldName = "PropertyAccess_" + identifierGet;
			PropertyGetterAccessFieldNames[property] = accessFieldName;
			_propertyGetterAccessFields.Add((property, accessFieldName));

			string identifierSet = UniqueIdentifier(property.Name + "_Set");
			int setId = AllocateId("MemberId_" + identifierSet);
			PropertySetIds[property] = setId;
		}

		internal string GetPropertyGetterAccessFieldName(Property property)
			=> PropertyGetterAccessFieldNames[_aliases.Resolve(property)];

		internal void AddIndexer(Property indexer)
		{
			string keySignature = BuildIndexerSignatureSuffix(indexer);
			string identifierGet = UniqueIdentifier("Indexer" + keySignature + "_Get");
			int getId = AllocateId("MemberId_" + identifierGet);
			IndexerGetIds[indexer] = getId;

			string identifierSet = UniqueIdentifier("Indexer" + keySignature + "_Set");
			int setId = AllocateId("MemberId_" + identifierSet);
			IndexerSetIds[indexer] = setId;
		}

		internal void AddEvent(Event @event)
		{
			string identifierSub = UniqueIdentifier(@event.Name + "_Subscribe");
			int subId = AllocateId("MemberId_" + identifierSub);
			EventSubscribeIds[@event] = subId;

			string identifierUnsub = UniqueIdentifier(@event.Name + "_Unsubscribe");
			int unsubId = AllocateId("MemberId_" + identifierUnsub);
			EventUnsubscribeIds[@event] = unsubId;
		}

		internal void AddMethod(Method method)
		{
			if (method.SharesSurfaceOfOverload &&
			    MethodIds.Keys.FirstOrDefault(overload => !overload.SharesSurfaceOfOverload &&
			                                              overload.ExplicitImplementation is null &&
			                                              string.Equals(overload.ContainingType, method.ContainingType, StringComparison.Ordinal) &&
			                                              overload.HasSameSurface(method)) is { } sharedOverload)
			{
				MethodIds[method] = MethodIds[sharedOverload];
				return;
			}

			string identifier = UniqueIdentifier(method.Name);
			int id = AllocateId("MemberId_" + identifier);
			MethodIds[method] = id;
		}

		/// <remarks>
		///     <paramref name="idOffset" /> is the expression for the id of the first member, for a mock that
		///     shares its registry with another mock and must not reuse the ids of that mock.
		/// </remarks>
		internal void Emit(StringBuilder sb, string indent, string? idOffset = null)
		{
			string offsetPrefix = idOffset is null ? "" : idOffset + " + ";
			if (_declarations.Count == 0)
			{
				sb.Append(indent).Append("internal const int ").Append(MemberCountName).Append(" = ").Append(offsetPrefix).Append("0;").AppendLine();
				return;
			}

			for (int i = 0; i < _declarations.Count; i++)
			{
				sb.Append(indent).Append("internal const int ").Append(_declarations[i])
					.Append(" = ").Append(offsetPrefix).Append(i).Append(';').AppendLine();
			}

			sb.Append(indent).Append("internal const int ").Append(MemberCountName).Append(" = ").Append(offsetPrefix).Append(_declarations.Count)
				.Append(';').AppendLine();

			foreach ((Property property, string fieldName) in _propertyGetterAccessFields)
			{
				sb.Append(indent)
					.Append(
						"internal static readonly global::Mockolate.Interactions.PropertyGetterAccess ")
					.Append(fieldName)
					.Append(" = new global::Mockolate.Interactions.PropertyGetterAccess(")
					.Append(property.GetUniqueNameString()).Append(");").AppendLine();
			}
		}

		private static string BuildIndexerSignatureSuffix(Property indexer)
		{
			if (indexer.IndexerParameters is null || indexer.IndexerParameters.Count == 0)
			{
				return string.Empty;
			}

			StringBuilder sb = new();
			foreach (MethodParameter parameter in indexer.IndexerParameters)
			{
				sb.Append('_').Append(Sanitize(parameter.Type.Fullname));
			}

			return sb.ToString();
		}

		private static string Sanitize(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "_";
			}

			StringBuilder sb = new(value.Length);
			foreach (char c in value)
			{
				if (char.IsLetterOrDigit(c))
				{
					sb.Append(c);
				}
				else
				{
					sb.Append('_');
				}
			}

			if (sb.Length == 0 || char.IsDigit(sb[0]))
			{
				sb.Insert(0, '_');
			}

			return sb.ToString();
		}
	}
}

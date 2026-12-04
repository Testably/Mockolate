using System.Text;
using Microsoft.CodeAnalysis;
using Mockolate.SourceGenerators.Entities;
using Mockolate.SourceGenerators.Internals;
using Type = Mockolate.SourceGenerators.Entities.Type;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	public static string MockDelegate(string name, MockClass @class, Method delegateMethod,
		AutoMockingOptions? autoMocking, bool hasOverloadResolutionPriority = false, bool useUnionOverloads = false)
	{
		string mockRegistryName = @class.GetUniqueName("MockRegistry", "MockolateMockRegistry");
		int omittable = OmittableMethodParameterCount(@class:null, delegateMethod, hasOverloadResolutionPriority);
		string classReference = @class.XmlDocReference;
		MemberIdTable memberIds = new(new MemberAliases(), @class);
		memberIds.AddMethod(delegateMethod);
		string memberIdPrefix = $"global::Mockolate.Mock.{name}.";
		StringBuilder sb = InitializeBuilder();
		sb.Append("#nullable enable annotations").AppendLine();
		sb.Append("namespace Mockolate;").AppendLine();
		sb.AppendLine();

		#region Mock

		sb.Append("internal static partial class Mock").AppendLine();
		sb.Append('{').AppendLine();
		
		#region MockForXXX

		sb.Append("\t/// <summary>").AppendLine();
		sb.Append("\t///     A mock implementation for ").Append(classReference).Append('.').AppendLine();
		sb.Append("\t/// </summary>").AppendLine();
		sb.Append("\t[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]").AppendLine();
		AppendDebuggerNonUserCode(sb, "\t");
		sb.Append("\t[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]").AppendLine();
		sb.Append("\tinternal class ").Append(name).Append(" :").AppendLine();
		sb.Append("\t\tIMockFor").Append(name).Append(',').AppendLine();
		sb.Append("\t\tglobal::Mockolate.IMock").AppendLine();
		sb.Append("\t{").AppendLine();
		memberIds.Emit(sb, "\t\t");
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\t[global::System.Diagnostics.DebuggerBrowsable(global::System.Diagnostics.DebuggerBrowsableState.Never)]").AppendLine();
		sb.Append("\t\tglobal::Mockolate.Internals.MockRegistry global::Mockolate.IMock.MockRegistry => this.").Append(mockRegistryName).Append(';').AppendLine();
		sb.Append("\t\tprivate global::Mockolate.Internals.MockRegistry ").Append(mockRegistryName).Append(" { get; }").AppendLine();
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc cref=\"").Append(name).Append("\" />").AppendLine();
		sb.Append("\t\tpublic ").Append(name).Append("(global::Mockolate.Internals.MockRegistry mockRegistry)").AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tthis.").Append(mockRegistryName).Append(" = mockRegistry;").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();
		sb.AppendXmlSummary("Returns the actual delegate with the mock as target.");
		sb.Append("\t\tpublic ").Append(@class.ClassFullName).Append(" Object => new(Invoke);").AppendLine();
		// A ref return needs a location that outlives the call, like the ref returns of a mocked method.
		if (HasRefReturnStorage(delegateMethod))
		{
			sb.Append("\t\tprivate ").Append(delegateMethod.ReturnType.Fullname).Append(' ').Append(RefReturnStorageField).Append(';').AppendLine();
		}

		string returnRefPrefix = (delegateMethod.IsRefReturn, delegateMethod.IsRefReadonlyReturn) switch
		{
			(true, _) => "ref ",
			(false, true) => "ref readonly ",
			(_, _) => "",
		};
		sb.Append("\t\tprivate ").Append(returnRefPrefix)
			.Append(delegateMethod.ReturnType == Type.Void ? "void" : delegateMethod.ReturnType.Fullname).Append(" Invoke(")
			.Append(string.Join(", ", delegateMethod.Parameters.Select(p => $"{p.GetScopedModifier()}{p.RefKind.GetString()}{p.Type.Fullname} {p.Name}"))).Append(')').AppendLine();
		sb.Append("\t\t{").AppendLine();
		AppendMockDelegateInvokeBody(sb, delegateMethod, mockRegistryName, memberIds, memberIdPrefix, autoMocking);
		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tstring global::Mockolate.IMock.ToString()").AppendLine();
		sb.Append("\t\t\t=> \"").Append(@class.DisplayString).Append(" mock\";").AppendLine();
		// A class named ToString cannot have a member of its name (CS0542).
		if (!string.Equals(name, "ToString", StringComparison.Ordinal))
		{
			AppendObjectToString(sb, $"{@class.DisplayString} mock");
		}
		sb.AppendLine();

		if (UseUnionOverloads(delegateMethod, hasUniqueName: true, useUnionOverloads))
		{
			AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: true, memberIds, memberIdPrefix, "Setup", forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: true));
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(delegateMethod.Parameters, allowOmission: true))
			{
				AppendUnionMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", memberIds, memberIdPrefix, slots, "Setup");
			}
		}
		else
		{
			AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: false, memberIds, memberIdPrefix, "Setup", omittable: omittable);

			if (delegateMethod.Parameters.Count > 0)
			{
				AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: true, memberIds, memberIdPrefix, "Setup", forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: false));
			}

			if (TryGetPerElementParamsParameter(delegateMethod))
			{
				AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: false, memberIds, memberIdPrefix, "Setup", perElementParams: true);
			}

			if (HasEmptyParamsOverload(@class, delegateMethod, hasOverloadResolutionPriority))
			{
				AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: false, memberIds, memberIdPrefix, "Setup", valueFlags: EmptyParamsValueFlags(delegateMethod), emptyParams: true);
			}

			if (delegateMethod.Parameters.Count is > 0 and <= MaxExplicitParameters)
			{
				foreach (bool[] valueFlags in GenerateValueFlagCombinations(delegateMethod.Parameters))
				{
					AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: false, memberIds, memberIdPrefix, "Setup", valueFlags, omittable: omittable);
				}
			}
			else if (delegateMethod.Parameters.Count > MaxExplicitParameters)
			{
				bool[] allValueFlags = delegateMethod.Parameters.Select(p => p.CanUseNullableParameterOverload()).ToArray();
				if (allValueFlags.Any(f => f))
				{
					AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: false, memberIds, memberIdPrefix, "Setup", allValueFlags, omittable: omittable);
				}
			}

			foreach ((int keptCount, bool[]? valueFlags) in GenerateOmittedMethodOverloads(delegateMethod, omittable))
			{
				AppendMethodSetupImplementation(sb, delegateMethod, mockRegistryName, $"IMockSetupFor{name}", useParameters: false, memberIds, memberIdPrefix, "Setup", valueFlags, omittable: omittable, keptCount: keptCount);
			}
		}

		// Delegate mocks record through RegisterInteraction, so emit the slow Verify path.
		if (UseUnionOverloads(delegateMethod, hasUniqueName: true, useUnionOverloads))
		{
			AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: true, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: true));
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(delegateMethod.Parameters, allowOmission: true))
			{
				AppendUnionMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", memberIds, memberIdPrefix, useTypedRecords: false, slots, "Verify");
			}
		}
		else
		{
			AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", omittable: omittable);
			if (delegateMethod.Parameters.Count > 0)
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: true, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: false));
			}

			if (TryGetPerElementParamsParameter(delegateMethod))
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", perElementParams: true);
			}

			if (HasEmptyParamsOverload(@class, delegateMethod, hasOverloadResolutionPriority))
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", valueFlags: EmptyParamsValueFlags(delegateMethod), emptyParams: true);
			}

			if (delegateMethod.Parameters.Count is > 0 and <= MaxExplicitParameters)
			{
				foreach (bool[] valueFlags in GenerateValueFlagCombinations(delegateMethod.Parameters))
				{
					AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", valueFlags, omittable: omittable);
				}
			}
			else if (delegateMethod.Parameters.Count > MaxExplicitParameters)
			{
				bool[] allValueFlags = delegateMethod.Parameters.Select(p => p.CanUseNullableParameterOverload()).ToArray();
				if (allValueFlags.Any(f => f))
				{
					AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false,
						memberIds, memberIdPrefix, useTypedRecords: false, "Verify", allValueFlags, omittable: omittable);
				}
			}

			foreach ((int keptCount, bool[]? valueFlags) in GenerateOmittedMethodOverloads(delegateMethod, omittable))
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false,
					memberIds, memberIdPrefix, useTypedRecords: false, "Verify", valueFlags, omittable: omittable, keptCount: keptCount);
			}
		}

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<IMockVerifyFor").Append(name).Append("> IMockFor").Append(name).Append(".VerifySetup(global::Mockolate.Setup.IMethodSetup setup)").AppendLine();
		sb.Append("\t\t\t=> this.").Append(mockRegistryName).Append(".Method<IMockVerifyFor").Append(name).Append(">(this, setup);").AppendLine();
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tbool IMockFor").Append(name).Append(".VerifyThatAllInteractionsAreVerified()").AppendLine();
		sb.Append("\t\t\t=> this.").Append(mockRegistryName).Append(".Interactions.GetUnverifiedInteractions().Count == 0;").AppendLine();
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tbool IMockFor").Append(name).Append(".VerifyThatAllSetupsAreUsed()").AppendLine();
		sb.Append("\t\t\t=> this.").Append(mockRegistryName).Append(".GetUnusedSetups(this.").Append(mockRegistryName).Append(".Interactions).Count == 0;").AppendLine();
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tvoid IMockFor").Append(name).Append(".ClearAllInteractions()").AppendLine();
		sb.Append("\t\t\t=> this.").Append(mockRegistryName).Append(".ClearAllInteractions();").AppendLine();
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tglobal::Mockolate.Monitor.MockMonitor<IMockVerifyFor").Append(name).Append("> IMockFor").Append(name).Append(".Monitor()").AppendLine();
		sb.Append("\t\t\t=> new global::Mockolate.Monitor.MockMonitor<IMockVerifyFor").Append(name).Append(">(this.")
			.Append(mockRegistryName).Append(".Interactions, interactions => new VerifyMonitor").Append(name)
			.Append("(new global::Mockolate.Internals.MockRegistry(this.").Append(mockRegistryName).Append(", interactions)));").AppendLine();
		sb.AppendLine();
		AppendTrackCallOrderImplementation(sb, name, mockRegistryName);
		sb.AppendLine("\t}");
		sb.AppendLine();
		
		AppendDebuggerNonUserCode(sb, "\t");
		sb.Append("\t[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]").AppendLine();
		sb.Append("\tprivate sealed class VerifyMonitor").Append(name).Append("(global::Mockolate.Internals.MockRegistry mockRegistry) : global::Mockolate.Mock.IMockVerifyFor").Append(name).AppendLine();
		sb.Append("\t{").AppendLine();
		sb.Append("\t\tprivate global::Mockolate.Internals.MockRegistry ").Append(mockRegistryName).Append(" { get; } = mockRegistry;").AppendLine();
		sb.AppendLine();
		
		sb.Append("\t\t#region IMockVerifyFor").Append(name).AppendLine();
		sb.AppendLine();
		
		// Delegate mocks record through RegisterInteraction, so emit the slow Verify path.
		if (UseUnionOverloads(delegateMethod, hasUniqueName: true, useUnionOverloads))
		{
			AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: true, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: true));
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(delegateMethod.Parameters, allowOmission: true))
			{
				AppendUnionMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", memberIds, memberIdPrefix, useTypedRecords: false, slots, "Verify");
			}
		}
		else
		{
			AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", omittable: omittable);

			if (delegateMethod.Parameters.Count > 0)
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: true, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: false));
			}

			if (TryGetPerElementParamsParameter(delegateMethod))
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", perElementParams: true);
			}

			if (HasEmptyParamsOverload(@class, delegateMethod, hasOverloadResolutionPriority))
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", valueFlags: EmptyParamsValueFlags(delegateMethod), emptyParams: true);
			}

			if (delegateMethod.Parameters.Count is > 0 and <= MaxExplicitParameters)
			{
				foreach (bool[] valueFlags in GenerateValueFlagCombinations(delegateMethod.Parameters))
				{
					AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", valueFlags, omittable: omittable);
				}
			}
			else if (delegateMethod.Parameters.Count > MaxExplicitParameters)
			{
				bool[] allValueFlags = delegateMethod.Parameters.Select(p => p.CanUseNullableParameterOverload()).ToArray();
				if (allValueFlags.Any(f => f))
				{
					AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false, memberIds, memberIdPrefix, useTypedRecords: false, "Verify", allValueFlags, omittable: omittable);
				}
			}

			foreach ((int keptCount, bool[]? valueFlags) in GenerateOmittedMethodOverloads(delegateMethod, omittable))
			{
				AppendMethodVerifyImplementation(sb, delegateMethod, mockRegistryName, $"IMockVerifyFor{name}", useParameters: false,
					memberIds, memberIdPrefix, useTypedRecords: false, "Verify", valueFlags, omittable: omittable, keptCount: keptCount);
			}
		}

		sb.Append("\t\t#endregion IMockVerifyFor").Append(name).AppendLine();
		sb.Append("\t}").AppendLine();
		sb.AppendLine();

		#endregion MockForXXX

		#region Mock Interfaces

		#region IMockForXXX

		sb.AppendXmlSummary($"Accesses the mock of {classReference}.", "\t");
		sb.Append("\tinternal interface IMockFor").Append(name).Append(" :").AppendLine();
		sb.Append("\t\t IMockSetupFor").Append(name).Append(", IMockVerifyFor").Append(name).Append(", global::Mockolate.IMock").AppendLine();
		sb.Append("\t{").AppendLine();
		sb.AppendXmlSummary("Verifies the method invocations for the <paramref name=\"setup\" /> on the mock.");
		sb.Append("\t\tglobal::Mockolate.Verify.VerificationResult<IMockVerifyFor").Append(name).Append("> VerifySetup(global::Mockolate.Setup.IMethodSetup setup);").AppendLine();
		sb.AppendLine();
		sb.AppendXmlSummary("Gets a value indicating whether all expected interactions have been verified.");
		sb.Append("\t\tbool VerifyThatAllInteractionsAreVerified();").AppendLine();
		sb.AppendLine();
		sb.AppendXmlSummary("Gets a value indicating whether all registered setups were used.");
		sb.Append("\t\tbool VerifyThatAllSetupsAreUsed();").AppendLine();
		sb.AppendLine();
		sb.AppendXmlSummary("Clears all interactions recorded by the mock object.");
		sb.Append("\t\tvoid ClearAllInteractions();").AppendLine();
		sb.AppendLine();
		sb.AppendXmlSummary("Provides monitoring capabilities for a mocked instance of the specified type, allowing inspection of accessed properties, invoked methods, and event subscriptions.");
		sb.Append("\t\tglobal::Mockolate.Monitor.MockMonitor<IMockVerifyFor").Append(name).Append("> Monitor();").AppendLine();
		sb.AppendLine();
		AppendTrackCallOrderDeclaration(sb);
		sb.Append("\t}").AppendLine();
		sb.AppendLine();

		#endregion IMockForXXX

		#region IMockSetupForXXX

		sb.AppendXmlSummary($"Set up the mock of {classReference}.", "\t");
		sb.Append("\tinternal interface IMockSetupFor").Append(name).Append(" : global::Mockolate.Setup.IMockSetup<").Append(@class.ClassFullName).Append('>').AppendLine();
		sb.Append("\t{").AppendLine();
		
		if (UseUnionOverloads(delegateMethod, hasUniqueName: true, useUnionOverloads))
		{
			// Without the priority (guaranteed in union mode) the IParameters overload loses to the union overloads.
			AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: true, "Setup",
				hasOverloadResolutionPriority: true, forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: true));
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(delegateMethod.Parameters, allowOmission: true))
			{
				AppendUnionMethodSetupDefinition(sb, @class, delegateMethod, slots, "Setup");
			}
		}
		else
		{
			AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: false, "Setup",
				hasOverloadResolutionPriority: hasOverloadResolutionPriority, omittable: omittable);

			if (delegateMethod.Parameters.Count > 0)
			{
				AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: true, "Setup",
					hasOverloadResolutionPriority: hasOverloadResolutionPriority, forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: false));
			}

			if (TryGetPerElementParamsParameter(delegateMethod))
			{
				AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: false, "Setup",
					hasOverloadResolutionPriority: hasOverloadResolutionPriority, perElementParams: true);
			}

			if (HasEmptyParamsOverload(@class, delegateMethod, hasOverloadResolutionPriority))
			{
				AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: false, "Setup", valueFlags: EmptyParamsValueFlags(delegateMethod),
					hasOverloadResolutionPriority: hasOverloadResolutionPriority, emptyParams: true);
			}

			if (delegateMethod.Parameters.Count is > 0 and <= MaxExplicitParameters)
			{
				foreach (bool[] valueFlags in GenerateValueFlagCombinations(delegateMethod.Parameters))
				{
					AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: false, "Setup", valueFlags,
						hasOverloadResolutionPriority, omittable: omittable);
				}
			}
			else if (delegateMethod.Parameters.Count > MaxExplicitParameters)
			{
				bool[] allValueFlags = delegateMethod.Parameters.Select(p => p.CanUseNullableParameterOverload()).ToArray();
				if (allValueFlags.Any(f => f))
				{
					AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: false, "Setup", allValueFlags,
						hasOverloadResolutionPriority, omittable: omittable);
				}
			}

			foreach ((int keptCount, bool[]? valueFlags) in GenerateOmittedMethodOverloads(delegateMethod, omittable))
			{
				AppendMethodSetupDefinition(sb, @class, delegateMethod, useParameters: false, "Setup", valueFlags,
					hasOverloadResolutionPriority, omittable: omittable, keptCount: keptCount);
			}
		}

		sb.Append("\t}").AppendLine();
		sb.AppendLine();

		#endregion IMockSetupForXXX

		#region IMockVerifyForXXX

		sb.AppendXmlSummary($"Verify interactions with the mock of {classReference}.", "\t");
		sb.Append("\tinternal interface IMockVerifyFor").Append(name).Append(" : global::Mockolate.Verify.IMockVerify<").Append(@class.ClassFullName).Append('>').AppendLine();
		sb.Append("\t{").AppendLine();
		
		if (UseUnionOverloads(delegateMethod, hasUniqueName: true, useUnionOverloads))
		{
			// Without the priority (guaranteed in union mode) the IParameters overload loses to the union overloads.
			AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: true, "Verify",
				hasOverloadResolutionPriority: true, forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: true));
			foreach (UnionSlot[] slots in GenerateUnionSlotCombinations(delegateMethod.Parameters, allowOmission: true))
			{
				AppendUnionMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", slots, "Verify");
			}
		}
		else
		{
			AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: false, "Verify",
				hasOverloadResolutionPriority: hasOverloadResolutionPriority, omittable: omittable);

			if (delegateMethod.Parameters.Count > 0)
			{
				AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: true, "Verify",
					hasOverloadResolutionPriority: hasOverloadResolutionPriority, forwardsLoneNull: ForwardsLoneNull(@class:null, delegateMethod, useUnionOverloads: false));
			}

			if (TryGetPerElementParamsParameter(delegateMethod))
			{
				AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: false, "Verify",
					hasOverloadResolutionPriority: hasOverloadResolutionPriority, perElementParams: true);
			}

			if (HasEmptyParamsOverload(@class, delegateMethod, hasOverloadResolutionPriority))
			{
				AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: false, "Verify",
					valueFlags: EmptyParamsValueFlags(delegateMethod), hasOverloadResolutionPriority: hasOverloadResolutionPriority, emptyParams: true);
			}

			if (delegateMethod.Parameters.Count is > 0 and <= MaxExplicitParameters)
			{
				foreach (bool[] valueFlags in GenerateValueFlagCombinations(delegateMethod.Parameters))
				{
					AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: false, "Verify", valueFlags,
						hasOverloadResolutionPriority, omittable: omittable);
				}
			}
			else if (delegateMethod.Parameters.Count > MaxExplicitParameters)
			{
				bool[] allValueFlags = delegateMethod.Parameters.Select(p => p.CanUseNullableParameterOverload()).ToArray();
				if (allValueFlags.Any(f => f))
				{
					AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: false, "Verify",
						allValueFlags, hasOverloadResolutionPriority, omittable: omittable);
				}
			}

			foreach ((int keptCount, bool[]? valueFlags) in GenerateOmittedMethodOverloads(delegateMethod, omittable))
			{
				AppendMethodVerifyDefinition(sb, @class, delegateMethod, $"IMockVerifyFor{name}", useParameters: false, "Verify",
					valueFlags, hasOverloadResolutionPriority, omittable: omittable, keptCount: keptCount);
			}
		}

		sb.Append("\t}").AppendLine();

		#endregion IMockVerifyForXXX

		#endregion Mock Interfaces

		sb.Append('}').AppendLine();
		sb.AppendLine();
		
		#endregion Mock

		#region MockForXXXExtensions

		sb.AppendXmlSummary($"Mock extensions for {classReference}.", "");
		AppendDebuggerNonUserCode(sb, "");
		sb.Append("[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]").AppendLine();
		sb.Append("internal static partial class MockExtensionsFor").Append(name).AppendLine();
		sb.Append('{').AppendLine();

		sb.Append("\t/// <inheritdoc cref=\"MockExtensionsFor").Append(name).Append("\" />").AppendLine();
		sb.Append("\textension(").Append(@class.ClassFullName).Append(" mock)").AppendLine();
		sb.Append("\t{").AppendLine();

		#region Mock Property

		sb.AppendXmlSummary($"Get access to the mock of {classReference}.");
		sb.Append("\t\tpublic global::Mockolate.Mock.IMockFor").Append(name).Append(" Mock").AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tget").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tif (mock.Target is global::Mockolate.Mock.IMockFor").Append(name).Append(" mockInterface)")
			.AppendLine();
		sb.Append("\t\t\t\t{").AppendLine();
		sb.Append("\t\t\t\t\treturn mockInterface;").AppendLine();
		sb.Append("\t\t\t\t}").AppendLine();
		sb.Append("\t\t\t\tthrow new global::Mockolate.Exceptions.MockException(\"The subject is no mock.\");")
			.AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.AppendLine();

		#endregion Mock Property

		#region CreateMock

		sb.AppendXmlSummary(
			$"Create a new mock of {classReference} with the default <see cref=\"global::Mockolate.MockBehavior\" />.");
		sb.Append("\t\tpublic static ").Append(@class.ClassFullName).Append(" CreateMock()").AppendLine();
		sb.Append("\t\t\t=> CreateMock(null, []);").AppendLine();
		sb.AppendLine();

		sb.AppendXmlSummary(
			$"Create a new mock of {classReference} with the default <see cref=\"global::Mockolate.MockBehavior\" />.");
		sb.AppendXmlRemarks("All provided <paramref name=\"setups\" /> are immediately applied to the mock.");
		sb.Append("\t\tpublic static ").Append(@class.ClassFullName)
			.Append(" CreateMock(params global::System.Action<global::Mockolate.Mock.IMockSetupFor").Append(name)
			.Append(">[] setups)").AppendLine();
		sb.Append("\t\t\t=> CreateMock(null, setups);").AppendLine();
		sb.AppendLine();

		sb.AppendXmlSummary(
			$"Create a new mock of {classReference} with the given <paramref name=\"mockBehavior\" />.");
		sb.AppendXmlRemarks("All provided <paramref name=\"setups\" /> are immediately applied to the mock.");
		sb.Append("\t\tpublic static ").Append(@class.ClassFullName)
			.Append(
				" CreateMock(global::Mockolate.MockBehavior? mockBehavior = null, params global::System.Action<global::Mockolate.Mock.IMockSetupFor")
			.Append(name).Append(">[] setups)").AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tmockBehavior ??= global::Mockolate.MockBehavior.Default;").AppendLine();
		AppendUseAutoMockFactory(sb, "\t\t\t", "mockBehavior", autoMocking);
		sb.Append(
				"\t\t\tvar mockRegistry = new global::Mockolate.Internals.MockRegistry(mockBehavior, new global::Mockolate.Internals.MockInteractions(0, mockBehavior.SkipInteractionRecording));")
			.AppendLine();
		sb.Append("\t\t\tglobal::Mockolate.Mock.").Append(name).Append(" mockTarget = new global::Mockolate.Mock.")
			.Append(name).Append("(mockRegistry);")
			.AppendLine();
		sb.Append("\t\t\tif (setups.Length > 0)").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tforeach (var setup in setups)").AppendLine();
		sb.Append("\t\t\t\t{").AppendLine();
		sb.Append("\t\t\t\t\tsetup.Invoke(mockTarget);").AppendLine();
		sb.Append("\t\t\t\t}").AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t\treturn mockTarget.Object;").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.Append("\t}").AppendLine();
		sb.Append('}').AppendLine();

		#endregion MockForXXXExtensions

		#endregion MockForXXXExtensions
		
		sb.AppendLine("#nullable disable annotations");
		return sb.ToString();
	}

	/// <summary>
	///     Emits the body of the delegate mock's <c>Invoke</c> method.
	/// </summary>
	private static void AppendMockDelegateInvokeBody(StringBuilder sb, Method delegateMethod,
		string mockRegistryName, MemberIdTable memberIds, string memberIdPrefix, AutoMockingOptions? autoMocking)
	{
		// A non-span ref-struct return cannot parameterize ReturnMethodSetup<TReturn>, a ref struct returned by
		// reference has no location to return a reference to, and a ref-struct
		// parameter cannot parameterize VoidMethodSetup<T>. In each case the delegate gets no setup or
		// verify surface (AppendMethodSetupDefinition skips it) and Invoke throws.
		if (delegateMethod.HasUnsupportedRefStructReturn)
		{
			AppendUnsupportedMethodThrow(sb, delegateMethod, GetUnsupportedRefStructReturnReason(delegateMethod));
			return;
		}

		if (delegateMethod.IsDelegateWithUnsupportedRefStructParameter)
		{
			AppendUnsupportedMethodThrow(sb, delegateMethod,
				"ref-struct parameters are not supported on delegate types");
			return;
		}

		string methodSetup = Helpers.GetUniqueLocalVariableName("methodSetup", delegateMethod.Parameters);
		string methodSetupType = (delegateMethod.ReturnType == Type.Void, delegateMethod.Parameters.Count) switch
		{
			(true, 0) => "global::Mockolate.Setup.VoidMethodSetup",
			(true, _) => $"global::Mockolate.Setup.VoidMethodSetup<{string.Join(", ", delegateMethod.Parameters.Select(p => p.ToTypeOrWrapper()))}>",
			(_, 0) => $"global::Mockolate.Setup.ReturnMethodSetup<{delegateMethod.ReturnType.ToTypeOrWrapper()}>",
			(_, _) => $"global::Mockolate.Setup.ReturnMethodSetup<{delegateMethod.ReturnType.ToTypeOrWrapper()}, {string.Join(", ", delegateMethod.Parameters.Select(p => p.ToTypeOrWrapper()))}>",
		};
		bool hasOutParams = delegateMethod.Parameters.Any(p => p.RefKind is RefKind.Out);
		bool hasRefParams = delegateMethod.Parameters.Any(p => p.RefKind is RefKind.Ref);
		string wpc = Helpers.GetUniqueLocalVariableName("wpc", delegateMethod.Parameters);

		StringBuilder sb2 = new();
		int i = 0;
		foreach (MethodParameter p in delegateMethod.Parameters)
		{
			if (i++ > 0)
			{
				sb2.Append(", ");
			}

			if (p.RefKind == RefKind.Ref)
			{
				string paramRef = Helpers.GetUniqueLocalVariableName($"ref_{p.Name}", delegateMethod.Parameters);

				sb.Append("\t\t\tvar ").Append(paramRef).Append(" = ").Append(p.Name).Append(';').AppendLine();
				sb2.Append(paramRef);
			}
			else if (p.Type.SpecialGenericType == SpecialGenericType.Span ||
			         p.Type.SpecialGenericType == SpecialGenericType.ReadOnlySpan)
			{
				string paramRef = Helpers.GetUniqueLocalVariableName($"ref_{p.Name}", delegateMethod.Parameters);

				sb.Append("\t\t\tvar ").Append(paramRef).Append(" = ").Append(p.ToNameOrWrapper()).Append(';').AppendLine();
				sb2.Append(paramRef);
			}
			else
			{
				sb2.Append(p.RefKind switch
					{
						RefKind.Out => "default",
						_ => p.ToNameOrWrapper(),
					});
			}
		}

		string memberIdRef = memberIdPrefix + memberIds.GetMethodIdentifier(delegateMethod);
		bool isGeneric = delegateMethod.GenericParameters is not null &&
		                 delegateMethod.GenericParameters.Value.Count > 0;
		EmitMethodSetupLookup(sb, "\t\t\t", $"this.{mockRegistryName}", methodSetup, methodSetupType,
			memberIdRef, delegateMethod.GetUniqueNameString(), sb2.ToString(), isGeneric, delegateMethod.Parameters);

		if (hasOutParams)
		{
			foreach (MethodParameter parameter in delegateMethod.Parameters.Where(p => p.RefKind == RefKind.Out))
			{
				sb.Append("\t\t\t").Append(parameter.Name).Append(" = default!;").AppendLine();
			}
		}

		if (hasOutParams || hasRefParams)
		{
			string outParamBase = Helpers.GetUniqueIndexedLocalVariableBase("outParam", delegateMethod.Parameters);
			string refParamBase = Helpers.GetUniqueIndexedLocalVariableBase("refParam", delegateMethod.Parameters);
			sb.Append("\t\t\tif (").Append(methodSetup).Append(" is ").Append(methodSetupType).Append(".WithParameterCollection ").Append(wpc).Append(')').AppendLine();
			sb.Append("\t\t\t{").AppendLine();
			int parameterIndex = 0;
			foreach (MethodParameter parameter in delegateMethod.Parameters)
			{
				parameterIndex++;
				if (parameter.RefKind == RefKind.Out)
				{
					sb.Append("\t\t\t\tif (").Append(wpc).Append(".Parameter").Append(parameterIndex)
						.Append(" is not global::Mockolate.Parameters.IOutParameter<")
						.Append(parameter.Type.ToTypeOrWrapper()).Append("> ").Append(outParamBase)
						.Append(parameterIndex)
						.Append(" || !").Append(outParamBase).Append(parameterIndex).Append(".TryGetValue(out ")
						.Append(parameter.Name).Append("))").AppendLine();
					sb.Append("\t\t\t\t{").AppendLine();
					sb.Append("\t\t\t\t\t").Append(parameter.Name).Append(" = ").AppendDefaultValueGeneratorFor(parameter.Type, $"this.{mockRegistryName}.Behavior.DefaultValue").Append(';').AppendLine();
					sb.Append("\t\t\t\t}").AppendLine();
				}
				else if (parameter.RefKind == RefKind.Ref)
				{
					sb.Append("\t\t\t\tif (").Append(wpc).Append(".Parameter").Append(parameterIndex).Append(" is global::Mockolate.Parameters.IRefParameter<").Append(parameter.Type.ToTypeOrWrapper()).Append("> ").Append(refParamBase).Append(parameterIndex).Append(')').AppendLine();
					sb.Append("\t\t\t\t{").AppendLine();
					sb.Append("\t\t\t\t\t").Append(parameter.Name).Append(" = ").Append(refParamBase).Append(parameterIndex).Append(".GetValue(").Append(parameter.Name).Append(");").AppendLine();
					sb.Append("\t\t\t\t}").AppendLine();
				}
			}

			sb.Append("\t\t\t}").AppendLine();
		}

		sb.Append("\t\t\tif (this.").Append(mockRegistryName).Append(".Behavior.SkipInteractionRecording == false)").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tthis.").Append(mockRegistryName).Append(".RegisterInteraction(new global::Mockolate.Interactions.MethodInvocation");
		if (delegateMethod.Parameters.Count > 0)
		{
			sb.Append('<').Append(string.Join(", ", delegateMethod.Parameters.Select(p => p.ToTypeOrWrapper()))).Append('>');
		}

		sb.Append('(').Append(delegateMethod.GetUniqueNameString());
		if (delegateMethod.Parameters.Count > 0)
		{
			sb.Append(", ").Append(string.Join(", ", delegateMethod.Parameters.Select(p => p.ToNameOrWrapper())));
		}

		sb.Append("));").AppendLine();
		sb.Append("\t\t\t}").AppendLine();

		string displayDelegateName =
			$"{delegateMethod.ContainingType}.{delegateMethod.Name}({string.Join(", ", delegateMethod.Parameters.Select(p => p.Type.DisplayName))})";
		sb.Append("\t\t\tif (").Append(methodSetup).Append(" is null && this.").Append(mockRegistryName).Append(".Behavior.ThrowWhenNotSetup)").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tthrow new global::Mockolate.Exceptions.MockNotSetupException(\"The method '").Append(displayDelegateName).Append("' was invoked without prior setup.\");").AppendLine();
		sb.Append("\t\t\t}").AppendLine();

		AppendTriggerCallbacks(sb, "\t\t\t", methodSetup, delegateMethod.Parameters);

		if (delegateMethod.ReturnType != Type.Void)
		{
			bool hasRefReturnStorage = HasRefReturnStorage(delegateMethod);
			string returnValue = Helpers.GetUniqueLocalVariableName("returnValue", delegateMethod.Parameters);
			sb.Append("\t\t\t").Append(hasRefReturnStorage ? $"this.{RefReturnStorageField} = " : "return ")
				.Append(methodSetup).Append("?.TryGetReturnValue(");
			if (delegateMethod.Parameters.Count > 0)
			{
				sb.Append(string.Join(", ", delegateMethod.Parameters.Select(p => p.ToNameOrWrapper()))).Append(", ");
			}

			sb.Append("out var ").Append(returnValue).Append(") == true ? ").Append(returnValue).Append(" : ")
				.AppendDefaultValueGeneratorFor(delegateMethod.ReturnType, $"this.{mockRegistryName}.Behavior.DefaultValue",
					autoMock: MethodAutoMock(autoMocking, $"this.{mockRegistryName}", memberIdRef))
				.Append(';').AppendLine();
			if (hasRefReturnStorage)
			{
				sb.Append("\t\t\treturn ref this.").Append(RefReturnStorageField).Append(';').AppendLine();
			}
		}
	}

	private const string RefReturnStorageField = "_refReturnStorage";

	/// <remarks>
	///     The shapes that degrade to a <see cref="NotSupportedException" /> stub never touch the storage, and a field
	///     of a ref-struct type does not compile (CS8345).
	/// </remarks>
	private static bool HasRefReturnStorage(Method delegateMethod)
		=> (delegateMethod.IsRefReturn || delegateMethod.IsRefReadonlyReturn) &&
		   !delegateMethod.HasUnsupportedRefStructReturn &&
		   !delegateMethod.IsDelegateWithUnsupportedRefStructParameter;
}

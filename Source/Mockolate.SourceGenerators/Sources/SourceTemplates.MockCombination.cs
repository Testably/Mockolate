using System.Text;
using Mockolate.SourceGenerators.Entities;
using Mockolate.SourceGenerators.Internals;

namespace Mockolate.SourceGenerators.Sources;

internal static partial class SourceTemplates
{
	public static string MockCombinationClass(
		string fileName,
		string name,
		Class @class,
		(string Name, Class Class)[] additionalInterfaces,
		AutoMockingOptions? autoMocking,
		bool hasOverloadResolutionPriority,
		bool useUnionOverloads = false)
	{
		EquatableArray<Method>? constructors = (@class as MockClass)?.Constructors;
		MemberAliases aliases = new();
		if (@class is MockClass { HasImplementedMembers: true, } implementor)
		{
			additionalInterfaces = additionalInterfaces
				.Select(additional => (additional.Name, additional.Class.RebaseOnto(implementor, aliases)))
				.ToArray();
		}

		string classReference = @class.XmlDocReference;
		bool hasEvents = @class.AllEvents().Any(x => !x.IsStatic);
		bool hasStaticEvents = @class.IsInterface && @class.AllEvents().Any(x => x.IsStatic);
		bool hasStaticMembers = @class.IsInterface &&
		                        (@class.AllMethods().Any(x => x.IsStatic) ||
		                         @class.AllProperties().Any(x => x.IsStatic));
		bool hasAnyStaticMembers = hasStaticMembers ||
		                           additionalInterfaces.Any(ai =>
			                           ai.Class.AllMethods().Any(x => x.IsStatic) ||
			                           ai.Class.AllProperties().Any(x => x.IsStatic));
		bool hasAnyStaticEvents = hasStaticEvents ||
		                          additionalInterfaces.Any(ai => ai.Class.AllEvents().Any(x => x.IsStatic));
		(bool hasProtectedMembers, bool hasProtectedEvents) = HasProtectedMembers(@class);
		string mockRegistryName = GetMockRegistryName(@class);
		Class[] allMemberClasses = new Class[1 + additionalInterfaces.Length];
		allMemberClasses[0] = @class;
		for (int memberClassIndex = 0; memberClassIndex < additionalInterfaces.Length; memberClassIndex++)
		{
			allMemberClasses[memberClassIndex + 1] = additionalInterfaces[memberClassIndex].Class;
		}

		MemberIdTable memberIds = ComputeMemberIds(aliases, allMemberClasses);
		string memberIdPrefix = $"global::Mockolate.Mock.{fileName}.";
		bool overridesEquals = OverridesEquals(@class);
		bool declaresFinalize = DeclaresFinalize(@class);
		StringBuilder sb = InitializeBuilder();

		sb.Append("#nullable enable annotations").AppendLine();
		if (overridesEquals)
		{
			sb.Append(DisableEqualsWithoutGetHashCodeWarning).AppendLine();
		}

		if (declaresFinalize)
		{
			sb.Append(DisableFinalizeWarning).AppendLine();
		}

		sb.Append("namespace Mockolate;").AppendLine();
		sb.AppendLine();

		#region Mock

		sb.Append("internal static partial class Mock").AppendLine();
		sb.Append('{').AppendLine();
		
		#region MockForXXX
		
		sb.AppendXmlSummary($"A mock implementation for {classReference} that also implements<br />\n\t///      - {string.Join("<br />\n\t///      - ", additionalInterfaces.Select(x => x.Class.XmlDocReference))}.", "\t");
		sb.Append("\t[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]").AppendLine();
		AppendDebuggerNonUserCode(sb, "\t");
		sb.Append("\t[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]").AppendLine();
		sb.Append("\tinternal class ").Append(fileName).Append(" :").AppendLine();
		sb.Append("\t\t").Append(@class.ClassFullName).Append(", ").Append("IMockFor").Append(name).Append(", IMockSetupFor").Append(name);
		if (hasProtectedMembers)
		{
			sb.Append(", IMockProtectedSetupFor").Append(name);
			sb.Append(", global::Mockolate.MockExtensionsFor").Append(name).Append(".IMockSetupInitializationFor").Append(name);
		}

		if (hasStaticMembers)
		{
			sb.Append(", IMockStaticSetupFor").Append(name);
		}

		if (hasEvents)
		{
			sb.Append(", IMockRaiseOn").Append(name);
		}

		if (hasProtectedEvents)
		{
			sb.Append(", IMockProtectedRaiseOn").Append(name);
		}

		if (hasStaticEvents)
		{
			sb.Append(", IMockStaticRaiseOn").Append(name);
		}

		sb.Append(", IMockVerifyFor").Append(name);
		AppendGenericFacadeInterfaces(sb, @class, name);
		if (hasProtectedMembers || hasProtectedEvents)
		{
			sb.Append(", IMockProtectedVerifyFor").Append(name);
		}

		if (hasStaticMembers || hasStaticEvents)
		{
			sb.Append(", IMockStaticVerifyFor").Append(name);
		}

		sb.Append(',').AppendLine();
		foreach ((string Name, Class Class) additional in additionalInterfaces)
		{
			bool additionalHasStaticMembers = additional.Class.AllMethods().Any(x => x.IsStatic) ||
			                                  additional.Class.AllProperties().Any(x => x.IsStatic);
			bool additionalHasStaticEvents = additional.Class.AllEvents().Any(x => x.IsStatic);
			(bool additionalHasProtectedMembers, bool additionalHasProtectedEvents) = HasProtectedMembers(additional.Class);
			sb.Append("\t\t").Append(additional.Class.ClassFullName).Append(", ").Append("IMockFor").Append(additional.Name).Append(", IMockSetupFor").Append(additional.Name);
			if (additionalHasProtectedMembers)
			{
				sb.Append(", IMockProtectedSetupFor").Append(additional.Name);
				sb.Append(", global::Mockolate.MockExtensionsFor").Append(additional.Name).Append(".IMockSetupInitializationFor").Append(additional.Name);
			}

			if (additionalHasStaticMembers)
			{
				sb.Append(", IMockStaticSetupFor").Append(additional.Name);
			}

			if (additional.Class.AllEvents().Any(x => !x.IsStatic))
			{
				sb.Append(", IMockRaiseOn").Append(additional.Name);
			}

			if (additionalHasProtectedEvents)
			{
				sb.Append(", IMockProtectedRaiseOn").Append(additional.Name);
			}

			if (additionalHasStaticEvents)
			{
				sb.Append(", IMockStaticRaiseOn").Append(additional.Name);
			}

			sb.Append(", IMockVerifyFor").Append(additional.Name);
			AppendGenericFacadeInterfaces(sb, additional.Class, additional.Name);
			if (additionalHasProtectedMembers || additionalHasProtectedEvents)
			{
				sb.Append(", IMockProtectedVerifyFor").Append(additional.Name);
			}

			if (additionalHasStaticMembers || additionalHasStaticEvents)
			{
				sb.Append(", IMockStaticVerifyFor").Append(additional.Name);
			}

			sb.Append(',').AppendLine();
		}

		sb.Append("\t\tglobal::Mockolate.IMock");
		AppendAdapterAccessDeclaration(sb, allMemberClasses);
		sb.AppendLine();
		sb.Append("\t{").AppendLine();

		memberIds.Emit(sb, "\t\t");
		sb.AppendLine();

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\t[global::System.Diagnostics.DebuggerBrowsable(global::System.Diagnostics.DebuggerBrowsableState.Never)]").AppendLine();
		sb.Append("\t\tglobal::Mockolate.Internals.MockRegistry global::Mockolate.IMock.MockRegistry => this.").Append(mockRegistryName).Append(';').AppendLine();
		sb.Append("\t\tprivate global::Mockolate.Internals.MockRegistry ").Append(mockRegistryName).Append(" { get; }").AppendLine();
		if (hasAnyStaticMembers || hasAnyStaticEvents)
		{
			sb.Append("\t\t[global::System.Diagnostics.DebuggerBrowsable(global::System.Diagnostics.DebuggerBrowsableState.Never)]").AppendLine();
			sb.Append("\t\tinternal static readonly global::System.Threading.AsyncLocal<global::Mockolate.Internals.MockRegistry> ").Append(mockRegistryName).Append("Provider = new global::System.Threading.AsyncLocal<global::Mockolate.Internals.MockRegistry>();").AppendLine();
		}

		string? constructorArgumentsName = HasConstructorArguments(@class, constructors)
			? AppendConstructorArgumentsField(sb, @class)
			: null;

		sb.AppendLine();

		string[]? adapterIgnoredNames = GetAdapterIgnoredNames(allMemberClasses);
		string? adapterClearHook = GetAdapterClearHook(allMemberClasses);
		ImplementMockForInterface(sb, mockRegistryName, name, hasEvents, hasProtectedMembers, hasProtectedEvents, hasStaticMembers, hasStaticEvents, adapterIgnoredNames, adapterClearHook, constructorArgumentsName, @class.DisplayString, HasGenericFacadeMethods(@class, MemberType.Public), HasGenericFacadeMethods(@class, MemberType.Protected), GetProtectedSetupName(@class));
		foreach ((string additionalInterfaceName, Class additionalInterface) in additionalInterfaces)
		{
			(bool additionalHasProtectedMembers, bool additionalHasProtectedEvents) = HasProtectedMembers(additionalInterface);
			ImplementMockForInterface(sb, mockRegistryName, additionalInterfaceName,
				additionalInterface.AllEvents().Any(x => !x.IsStatic),
				additionalHasProtectedMembers,
				additionalHasProtectedEvents,
				additionalInterface.AllMethods().Any(x => x.IsStatic) || additionalInterface.AllProperties().Any(x => x.IsStatic),
				additionalInterface.AllEvents().Any(x => x.IsStatic),
				adapterIgnoredNames, adapterClearHook, hasGenericMethods: HasGenericFacadeMethods(additionalInterface, MemberType.Public),
				hasProtectedGenericMethods: HasGenericFacadeMethods(additionalInterface, MemberType.Protected),
				protectedSetupName: GetProtectedSetupName(additionalInterface));
		}

		sb.Append("\t\t/// <inheritdoc />").AppendLine();
		sb.Append("\t\tstring global::Mockolate.IMock.ToString()").AppendLine();
		sb.Append("\t\t\t=> \"").Append(@class.DisplayString).Append(" mock that also implements ").Append(string.Join(", ", additionalInterfaces.Select(x => x.Class.DisplayString))).Append("\";").AppendLine();
		// A class named ToString cannot have a member of its name (CS0542).
		if (@class.IsInterface && !string.Equals(fileName, "ToString", StringComparison.Ordinal) && !allMemberClasses.Any(DeclaresToString))
		{
			AppendObjectToString(sb, $"{@class.DisplayString} mock that also implements {string.Join(", ", additionalInterfaces.Select(x => x.Class.DisplayString))}");
		}

		AppendAdapterAccessImplementation(sb, allMemberClasses, mockRegistryName, "\"\"", memberIds, memberIdPrefix);

		sb.AppendLine();

		if (!@class.IsInterface && constructors is not null)
		{
			int constructorIndex = 0;
			foreach (Method constructor in constructors)
			{
				AppendMockSubject_BaseClassConstructor(sb, mockRegistryName, fileName, constructor, @class,
					hasAnyStaticMembers || hasAnyStaticEvents,
					GetConstructorRecording(@class, constructorArgumentsName, constructor, constructorIndex++));
			}
		}
		else
		{
			sb.Append("\t\t/// <inheritdoc cref=\"").Append(fileName).Append("\" />").AppendLine();
			sb.Append("\t\tpublic ").Append(fileName).Append("(global::Mockolate.Internals.MockRegistry mockRegistry)").AppendLine();
			sb.Append("\t\t{").AppendLine();
			sb.Append("\t\t\tthis.").Append(mockRegistryName).Append(" = mockRegistry;").AppendLine();
			if (hasAnyStaticMembers || hasAnyStaticEvents)
			{
				sb.Append("\t\t\t").Append(mockRegistryName).Append("Provider.Value = mockRegistry;").AppendLine();
			}

			sb.Append("\t\t}").AppendLine();
			sb.AppendLine();
		}

		Dictionary<string, int> signatureIndices = new();
		int[] nextSignatureIndex = [0,];
		
		AppendMockSubject_ImplementClass(sb, @class, mockRegistryName, mockClass: null, memberIds, memberIdPrefix, autoMocking, signatureIndices, nextSignatureIndex);
		
		List<Class> implementedInterfaces = [];
		foreach ((string Name, Class Class) item in additionalInterfaces)
		{
			sb.AppendLine();
			AppendMockSubject_ImplementClass(sb, item.Class, mockRegistryName, @class as MockClass, memberIds, memberIdPrefix, autoMocking, signatureIndices, nextSignatureIndex, implementedInterfaces: implementedInterfaces);
			implementedInterfaces.Add(item.Class);
		}

		sb.AppendLine();

		#region Setup implementations

		sb.Append("\t\t#region IMockSetupFor").Append(name).AppendLine();
		sb.AppendLine();
		
		ImplementSetupInterface(sb, @class, mockRegistryName, $"IMockSetupFor{name}", MemberType.Public, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
		
		sb.Append("\t\t#endregion IMockSetupFor").Append(name).AppendLine();
		if (hasProtectedMembers)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockProtectedSetupFor").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementSetupInterface(sb, @class, mockRegistryName, $"IMockProtectedSetupFor{name}", MemberType.Protected, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
			
			sb.Append("\t\t#endregion IMockProtectedSetupFor").Append(name).AppendLine();
		}

		if (hasStaticMembers)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockStaticSetupFor").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementSetupInterface(sb, @class, mockRegistryName, $"IMockStaticSetupFor{name}", MemberType.Static, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
			
			sb.Append("\t\t#endregion IMockStaticSetupFor").Append(name).AppendLine();
		}

		foreach ((string Name, Class Class) item in additionalInterfaces)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockSetupFor").Append(item.Name).AppendLine();
			sb.AppendLine();
			
			ImplementSetupInterface(sb, item.Class, mockRegistryName, $"IMockSetupFor{item.Name}", MemberType.Public, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
			
			sb.Append("\t\t#endregion IMockSetupFor").Append(item.Name).AppendLine();

			if (HasProtectedMembers(item.Class).Members)
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockProtectedSetupFor").Append(item.Name).AppendLine();
				sb.AppendLine();

				ImplementSetupInterface(sb, item.Class, mockRegistryName, $"IMockProtectedSetupFor{item.Name}", MemberType.Protected, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);

				sb.Append("\t\t#endregion IMockProtectedSetupFor").Append(item.Name).AppendLine();
			}

			if (item.Class.AllMethods().Any(x => x.IsStatic) || item.Class.AllProperties().Any(x => x.IsStatic))
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockStaticSetupFor").Append(item.Name).AppendLine();
				sb.AppendLine();
				
				ImplementSetupInterface(sb, item.Class, mockRegistryName, $"IMockStaticSetupFor{item.Name}", MemberType.Static, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
				
				sb.Append("\t\t#endregion IMockStaticSetupFor").Append(item.Name).AppendLine();
			}
		}

		#endregion Setup implementations

		#region Raise implementations

		if (hasEvents)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockRaiseOn").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementRaiseInterface(sb, @class, mockRegistryName, $"IMockRaiseOn{name}", MemberType.Public, memberIds, memberIdPrefix);
			
			sb.Append("\t\t#endregion IMockRaiseOn").Append(name).AppendLine();
		}

		if (hasProtectedEvents)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockProtectedRaiseOn").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementRaiseInterface(sb, @class, mockRegistryName, $"IMockProtectedRaiseOn{name}", MemberType.Protected, memberIds, memberIdPrefix);
			
			sb.Append("\t\t#endregion IMockProtectedRaiseOn").Append(name).AppendLine();
		}

		if (hasStaticEvents)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockStaticRaiseOn").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementRaiseInterface(sb, @class, mockRegistryName, $"IMockStaticRaiseOn{name}", MemberType.Static, memberIds, memberIdPrefix);
			
			sb.Append("\t\t#endregion IMockStaticRaiseOn").Append(name).AppendLine();
		}
		
		foreach ((string Name, Class Class) item in additionalInterfaces)
		{
			if (item.Class.AllEvents().Any(x => !x.IsStatic))
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockRaiseOn").Append(item.Name).AppendLine();
				sb.AppendLine();
				
				ImplementRaiseInterface(sb, item.Class, mockRegistryName, $"IMockRaiseOn{item.Name}", MemberType.Public, memberIds, memberIdPrefix);
				
				sb.Append("\t\t#endregion IMockRaiseOn").Append(item.Name).AppendLine();
			}

			if (HasProtectedMembers(item.Class).Events)
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockProtectedRaiseOn").Append(item.Name).AppendLine();
				sb.AppendLine();

				ImplementRaiseInterface(sb, item.Class, mockRegistryName, $"IMockProtectedRaiseOn{item.Name}", MemberType.Protected, memberIds, memberIdPrefix);

				sb.Append("\t\t#endregion IMockProtectedRaiseOn").Append(item.Name).AppendLine();
			}

			if (item.Class.AllEvents().Any(x => x.IsStatic))
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockStaticRaiseOn").Append(item.Name).AppendLine();
				sb.AppendLine();
				
				ImplementRaiseInterface(sb, item.Class, mockRegistryName, $"IMockStaticRaiseOn{item.Name}", MemberType.Static, memberIds, memberIdPrefix);
				
				sb.Append("\t\t#endregion IMockStaticRaiseOn").Append(item.Name).AppendLine();
			}
		}

		#endregion Raise implementations

		#region Verify implementation

		sb.AppendLine();
		sb.Append("\t\t#region IMockVerifyFor").Append(name).AppendLine();
		sb.AppendLine();
		ImplementVerifyInterface(sb, @class, mockRegistryName, $"IMockVerifyFor{name}", MemberType.Public, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
		sb.Append("\t\t#endregion IMockVerifyFor").Append(name).AppendLine();
		if (hasProtectedMembers || hasProtectedEvents)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockProtectedVerifyFor").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementVerifyInterface(sb, @class, mockRegistryName, $"IMockProtectedVerifyFor{name}", MemberType.Protected, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
			
			sb.Append("\t\t#endregion IMockProtectedVerifyFor").Append(name).AppendLine();
		}

		if (hasStaticMembers || hasStaticEvents)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockStaticVerifyFor").Append(name).AppendLine();
			sb.AppendLine();
			
			ImplementVerifyInterface(sb, @class, mockRegistryName, $"IMockStaticVerifyFor{name}", MemberType.Static, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
			
			sb.Append("\t\t#endregion IMockStaticVerifyFor").Append(name).AppendLine();
		}

		foreach ((string Name, Class Class) item in additionalInterfaces)
		{
			sb.AppendLine();
			sb.Append("\t\t#region IMockVerifyFor").Append(item.Name).AppendLine();
			sb.AppendLine();
			
			ImplementVerifyInterface(sb, item.Class, mockRegistryName, $"IMockVerifyFor{item.Name}", MemberType.Public, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
			
			sb.Append("\t\t#endregion IMockVerifyFor").Append(item.Name).AppendLine();

			if (HasProtectedMembers(item.Class) is (true, _) or (_, true))
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockProtectedVerifyFor").Append(item.Name).AppendLine();
				sb.AppendLine();

				ImplementVerifyInterface(sb, item.Class, mockRegistryName, $"IMockProtectedVerifyFor{item.Name}", MemberType.Protected, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);

				sb.Append("\t\t#endregion IMockProtectedVerifyFor").Append(item.Name).AppendLine();
			}

			if (item.Class.AllMethods().Any(x => x.IsStatic) || item.Class.AllProperties().Any(x => x.IsStatic) ||
			    item.Class.AllEvents().Any(x => x.IsStatic))
			{
				sb.AppendLine();
				sb.Append("\t\t#region IMockStaticVerifyFor").Append(item.Name).AppendLine();
				sb.AppendLine();
				
				ImplementVerifyInterface(sb, item.Class, mockRegistryName, $"IMockStaticVerifyFor{item.Name}", MemberType.Static, memberIds, memberIdPrefix, hasOverloadResolutionPriority, useUnionOverloads: useUnionOverloads);
				
				sb.Append("\t\t#endregion IMockStaticVerifyFor").Append(item.Name).AppendLine();
			}
		}

		ImplementGenericFacade(sb, @class, name, mockRegistryName, memberIds, memberIdPrefix);
		foreach ((string Name, Class Class) item in additionalInterfaces)
		{
			ImplementGenericFacade(sb, item.Class, item.Name, mockRegistryName, memberIds, memberIdPrefix);
		}

		#endregion Verify implementation

		sb.AppendLine("\t}");
		
		#endregion MockForXXX
		
		sb.Append('}').AppendLine();
		sb.AppendLine();

		#endregion Mock

		#region Extensions

		sb.AppendXmlSummary($"Mock extensions for {classReference} that also implements<br />\n///      - {string.Join("<br />\n///      - ", additionalInterfaces.Select(x => x.Class.XmlDocReference))}.", "");
		AppendDebuggerNonUserCode(sb, "");
		sb.Append("[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]").AppendLine();
		sb.Append("internal static partial class MockExtensionsFor").Append(fileName).AppendLine();
		sb.Append('{').AppendLine();

		#region Implementing

		(string Name, Class Class) lastInterface = additionalInterfaces[additionalInterfaces.Length - 1];
		sb.AppendXmlSummary($"Extends this mock so the returned instance also implements {lastInterface.Class.XmlDocReference}.");
		sb.AppendXmlRemarks([$"The returned instance is a brand-new mock that shares the mock registry (recorded interactions, scenario state, setups) of this one. Cast it to {lastInterface.Class.XmlDocReference} to exercise the extra surface or use <c>.Mock.As&lt;{lastInterface.Class.ClassName.Replace("<", "&lt;").Replace(">", "&gt;")}&gt;()</c> to reach the Setup/Verify surface of the additional interface.",]);
		sb.AppendXmlParam("sut", "The mock instance to extend.");
		sb.AppendXmlParam("setups", "Optional setup callbacks registered on the additional interface before the mock is returned.");
		sb.AppendXmlReturns($"A mock of the original type that additionally implements {lastInterface.Class.XmlDocReference}.");
		sb.Append("\tpublic static ").Append(@class.ClassFullName).Append(" Implementing<TInterface>(this ").Append(@class.ClassFullName).Append(" sut, params global::System.Action<global::Mockolate.Mock.IMockSetupFor").Append(lastInterface.Name).Append(">[] setups)").AppendLine();
		sb.Append("\t\twhere TInterface : ").Append(lastInterface.Class.ClassFullName).AppendLine();
		sb.Append("\t{").AppendLine();
		sb.Append("\t\tif (sut is not global::Mockolate.IMock mock)").AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tthrow new global::Mockolate.Exceptions.MockException(\"The subject is no mock.\");").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.Append("\t\tglobal::Mockolate.Mock.").Append(fileName).Append(" value;").AppendLine();

		bool useTryCast = false;
		bool useTryCastWithDefaultValue = false;
		if (!@class.IsInterface && constructors?.Count > 0)
		{
			sb.Append("\t\tif (mock.MockRegistry.ConstructorParameters is null || mock.MockRegistry.ConstructorParameters.Length == 0)").AppendLine();
			sb.Append("\t\t{").AppendLine();
			if (@class is MockClass { ConstructorWithoutArguments: { } constructorWithoutArguments, })
			{
				string arguments = AppendArgumentsWithoutConstructorParameters(sb, "\t\t\t", constructors.Value, constructorWithoutArguments);
				sb.Append("\t\t\tvalue = new global::Mockolate.Mock.").Append(fileName).Append("(mock.MockRegistry").Append(arguments).Append(");").AppendLine();
			}
			else
			{
				sb.Append("\t\t\tthrow new global::Mockolate.Exceptions.MockException(\"No parameterless constructor found for '").Append(@class.DisplayString).Append("'. Please provide constructor parameters.\");").AppendLine();
			}

			sb.Append("\t\t}").AppendLine();
			foreach ((int constructorIndex, EquatableArray<MethodParameter> constructorParameters) in GetConstructorsInMatchingOrder(@class, constructors.Value))
			{
				// A ref struct cannot be passed in the object array of constructor parameters.
				if (constructorParameters.Any(parameter => parameter.Type.IsRefStruct))
				{
					continue;
				}

				int requiredParameters = constructorParameters.Count(c => !c.HasExplicitDefaultValue);
				if (requiredParameters < constructorParameters.Count)
				{
					sb.Append("\t\telse if (mock.MockRegistry.ConstructorParameters.Length >= ")
						.Append(requiredParameters).Append(" && mock.MockRegistry.ConstructorParameters.Length <= ")
						.Append(constructorParameters.Count);
				}
				else
				{
					sb.Append("\t\telse if (mock.MockRegistry.ConstructorParameters.Length == ")
						.Append(constructorParameters.Count);
				}

				int constructorParameterIndex = 0;
				foreach (MethodParameter parameter in constructorParameters)
				{
					useTryCast = useTryCast || !parameter.HasExplicitDefaultValue;
					useTryCastWithDefaultValue = useTryCastWithDefaultValue || parameter.HasExplicitDefaultValue;
					sb.AppendLine().Append("\t\t    && ")
						.Append(parameter.HasExplicitDefaultValue ? $"TryCastWithDefaultValue<{parameter.Type.Fullname}>" : "TryCast")
						.Append("(mock.MockRegistry.ConstructorParameters, ")
						.Append(constructorParameterIndex++)
						.Append(parameter.HasExplicitDefaultValue ? $", {parameter.ExplicitDefaultValue}" : "")
						.Append(", mock.MockRegistry.Behavior, out ").Append(parameter.Type.Fullname).Append(" c")
						.Append(constructorIndex)
						.Append('p')
						.Append(constructorParameterIndex).Append(')');
				}

				sb.Append(')').AppendLine();
				sb.Append("\t\t{").AppendLine();
				sb.Append("\t\t\tvalue = new global::Mockolate.Mock.").Append(fileName).Append("(mock.MockRegistry");
				int argumentIndex = 0;
				foreach (MethodParameter parameter in constructorParameters)
				{
					sb.Append(", ").Append(GetConstructorModifier(parameter)).Append('c').Append(constructorIndex).Append('p').Append(++argumentIndex);
				}

				sb.Append(");").AppendLine();
				sb.Append("\t\t}").AppendLine();
			}

			sb.Append("\t\telse").AppendLine();
			sb.Append("\t\t{").AppendLine();
			sb.Append("\t\t\tthrow new global::Mockolate.Exceptions.MockException($\"Could not find any constructor for '").Append(@class.DisplayString).Append("' that matches the {mock.MockRegistry.ConstructorParameters.Length} given parameters ({string.Join(\", \", mock.MockRegistry.ConstructorParameters)}).\");").AppendLine();
			sb.Append("\t\t}").AppendLine();
		}
		else
		{
			sb.Append("\t\tvalue = new global::Mockolate.Mock.").Append(fileName).Append("(mock.MockRegistry);").AppendLine();
		}

		sb.Append("\t\tIMockBehaviorAccess mockBehaviorAccess = (global::Mockolate.IMockBehaviorAccess)mock.MockRegistry.Behavior;").AppendLine();
		sb.Append("\t\tif (mockBehaviorAccess.TryGet<global::System.Action<global::Mockolate.Mock.IMockSetupFor").Append(lastInterface.Name).Append(">[]?>(out var additionalSetups))").AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tif (setups.Length > 0)").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tvar concatenatedSetups = new global::System.Action<global::Mockolate.Mock.IMockSetupFor").Append(lastInterface.Name).Append(">[additionalSetups.Length + setups.Length];").AppendLine();
		sb.Append("\t\t\t\tadditionalSetups.CopyTo(concatenatedSetups, 0);").AppendLine();
		sb.Append("\t\t\t\tsetups.CopyTo(concatenatedSetups, additionalSetups.Length);").AppendLine();
		sb.Append("\t\t\t\tsetups = concatenatedSetups;").AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t\telse").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tsetups = additionalSetups;").AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.Append("\t\tif (setups.Length > 0)").AppendLine();
		sb.Append("\t\t{").AppendLine();
		sb.Append("\t\t\tforeach (var setup in setups)").AppendLine();
		sb.Append("\t\t\t{").AppendLine();
		sb.Append("\t\t\t\tsetup.Invoke(value);").AppendLine();
		sb.Append("\t\t\t}").AppendLine();
		sb.Append("\t\t}").AppendLine();
		sb.Append("\t\treturn value;").AppendLine();
		if (useTryCast)
		{
			sb.Append("""
			          		static bool TryCast<TValue>(object?[] values, int index, global::Mockolate.MockBehavior behavior, out TValue result)
			          		{
			          		    var value = values[index];
			          			if (value is TValue typedValue)
			          			{
			          				result = typedValue;
			          				return true;
			          			}

			          			result = default!;
			          			return value is null;
			          		}
			          """).AppendLine();
		}

		if (useTryCastWithDefaultValue)
		{
			sb.Append("""
			          		static bool TryCastWithDefaultValue<TValue>(object?[] values, int index, TValue defaultValue, global::Mockolate.MockBehavior behavior, out TValue result)
			          		{
			          			if (values.Length > index && values[index] is TValue typedValue)
			          			{
			          				result = typedValue;
			          				return true;
			          			}

			          			result = defaultValue;
			          			return true;
			          		}
			          """).AppendLine();
		}

		sb.Append("\t}").AppendLine();

		#endregion Implementing

		sb.Append('}').AppendLine();
		sb.AppendLine();

		#endregion Extensions

		if (overridesEquals)
		{
			sb.AppendLine(RestoreEqualsWithoutGetHashCodeWarning);
		}

		if (declaresFinalize)
		{
			sb.AppendLine(RestoreFinalizeWarning);
		}

		sb.AppendLine("#nullable disable annotations");
		return sb.ToString();
	}
}

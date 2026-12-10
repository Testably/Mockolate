using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Internals;

/// <summary>
///     The signature of a member of an adapted interface that an adapter binds to its hook: other members with the same
///     name, e.g. an overload that a later version of the interface adds, are mocked like any other member.
/// </summary>
/// <remarks>
///     The types are compared as fully qualified names without nullable annotations, so that the signature also
///     matches a version of the interface without them. Each signature is a single instance, so it is compared by
///     reference.
/// </remarks>
internal sealed class AdapterMemberSignature
{
	private readonly string[] _parameters;

	/// <param name="name">The name of the member, without type parameters.</param>
	/// <param name="typeParameters">The names of the type parameters of the member.</param>
	/// <param name="returnType">The return type, or <see langword="void" />.</param>
	/// <param name="parameters">The parameter types, with the ref kind as prefix, e.g. <c>out object</c>.</param>
	public AdapterMemberSignature(string name, string[] typeParameters, string returnType, params string[] parameters)
	{
		Name = name;
		TypeParameters = typeParameters;
		ReturnType = returnType;
		_parameters = parameters;
	}

	/// <summary>
	///     The name of the member, without type parameters.
	/// </summary>
	public string Name { get; }

	/// <summary>
	///     The names of the type parameters of the member.
	/// </summary>
	public string[] TypeParameters { get; }

	/// <summary>
	///     The return type, or <see langword="void" />.
	/// </summary>
	public string ReturnType { get; }

	/// <summary>
	///     Whether the <paramref name="method" /> has this signature.
	/// </summary>
	public bool Matches(IMethodSymbol method)
		=> method is { MethodKind: MethodKind.Ordinary, IsStatic: false, RefKind: RefKind.None, } &&
		   string.Equals(method.Name, Name, StringComparison.Ordinal) &&
		   method.TypeParameters.Select(typeParameter => typeParameter.Name).SequenceEqual(TypeParameters, StringComparer.Ordinal) &&
		   string.Equals(method.ReturnsVoid ? "void" : AdapterShapes.Format(method.ReturnType), ReturnType, StringComparison.Ordinal) &&
		   method.Parameters.Select(AdapterShapes.Format).SequenceEqual(_parameters, StringComparer.Ordinal);
}

/// <summary>
///     The shapes of the interfaces and types that the logging and memory cache adapters and their generated code rely
///     on. An adapter only applies when the referenced package has the expected shape, because the generated code
///     implements or calls these members and would not compile otherwise.
/// </summary>
/// <remarks>
///     Linked into the analyzers, so that Mockolate0018 reports exactly the mocks whose adapter the generator skips.
/// </remarks>
internal static class AdapterShapes
{
	private const string LoggingNamespace = "global::Microsoft.Extensions.Logging.";
	private const string CachingNamespace = "global::Microsoft.Extensions.Caching.Memory.";

	private static readonly SymbolDisplayFormat s_typeFormat = SymbolDisplayFormat.FullyQualifiedFormat
		.WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers |
		                          SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

	/// <summary>
	///     <c>void ILogger.Log&lt;TState&gt;(LogLevel, EventId, TState, Exception?, Func&lt;TState, Exception?, string&gt;)</c>
	/// </summary>
	public static AdapterMemberSignature LoggerLog { get; } = new("Log", ["TState",], "void",
		LoggingNamespace + "LogLevel", LoggingNamespace + "EventId", "TState", "global::System.Exception",
		"global::System.Func<TState, global::System.Exception, string>");

	/// <summary>
	///     <c>bool ILogger.IsEnabled(LogLevel)</c>
	/// </summary>
	public static AdapterMemberSignature LoggerIsEnabled { get; } = new("IsEnabled", [], "bool",
		LoggingNamespace + "LogLevel");

	/// <summary>
	///     <c>IDisposable? ILogger.BeginScope&lt;TState&gt;(TState)</c>
	/// </summary>
	public static AdapterMemberSignature LoggerBeginScope { get; } = new("BeginScope", ["TState",],
		"global::System.IDisposable", "TState");

	/// <summary>
	///     <c>ILogger ILoggerFactory.CreateLogger(string)</c>
	/// </summary>
	public static AdapterMemberSignature LoggerFactoryCreateLogger { get; } = new("CreateLogger", [],
		LoggingNamespace + "ILogger", "string");

	/// <summary>
	///     <c>void ILoggerFactory.AddProvider(ILoggerProvider)</c>
	/// </summary>
	public static AdapterMemberSignature LoggerFactoryAddProvider { get; } = new("AddProvider", [], "void",
		LoggingNamespace + "ILoggerProvider");

	/// <summary>
	///     <c>bool IMemoryCache.TryGetValue(object, out object?)</c>
	/// </summary>
	public static AdapterMemberSignature MemoryCacheTryGetValue { get; } = new("TryGetValue", [], "bool",
		"object", "out object");

	/// <summary>
	///     <c>ICacheEntry IMemoryCache.CreateEntry(object)</c>
	/// </summary>
	public static AdapterMemberSignature MemoryCacheCreateEntry { get; } = new("CreateEntry", [],
		CachingNamespace + "ICacheEntry", "object");

	/// <summary>
	///     <c>void IMemoryCache.Remove(object)</c>
	/// </summary>
	public static AdapterMemberSignature MemoryCacheRemove { get; } = new("Remove", [], "void", "object");

	/// <summary>
	///     The names of the members that the generated <c>MockolateLogging</c> and <c>MockolateLoggerFactoryLogging</c>
	///     classes add to the setup and verify facades.
	/// </summary>
	/// <remarks>
	///     Lets the analyzers skip binding every other invocation.
	/// </remarks>
	public static HashSet<string> LoggingFacadeMembers { get; } = new(StringComparer.Ordinal)
	{
		"BeginScope", "Log", "LogTrace", "LogDebug", "LogInformation", "LogWarning", "LogError", "LogCritical",
	};

	/// <summary>
	///     The names of the members that the generated <c>MockolateCaching</c> class adds to the setup and verify facades.
	/// </summary>
	/// <remarks>
	///     Lets the analyzers skip binding every other invocation.
	/// </remarks>
	public static HashSet<string> MemoryCacheFacadeMembers { get; } = new(StringComparer.Ordinal)
	{
		"Get", "Set",
	};

	/// <summary>
	///     The properties of <c>ICacheEntry</c> that the generated cache entries implement, with their types and whether
	///     they have a setter. <c>ICacheEntry</c> must have exactly these abstract members, besides
	///     <see cref="IDisposable.Dispose" />.
	/// </summary>
	private static readonly (string Name, string Type, bool HasSetter)[] s_cacheEntryProperties =
	[
		("Key", "object", false),
		("Value", "object", true),
		("AbsoluteExpiration", "global::System.DateTimeOffset?", true),
		("AbsoluteExpirationRelativeToNow", "global::System.TimeSpan?", true),
		("SlidingExpiration", "global::System.TimeSpan?", true),
		("ExpirationTokens", "global::System.Collections.Generic.IList<global::Microsoft.Extensions.Primitives.IChangeToken>", false),
		("PostEvictionCallbacks", "global::System.Collections.Generic.IList<" + CachingNamespace + "PostEvictionCallbackRegistration>", false),
		("Priority", CachingNamespace + "CacheItemPriority", true),
		("Size", "long?", true),
	];

	/// <summary>
	///     The properties of <c>MemoryCacheEntryOptions</c> that the generated verifications read.
	/// </summary>
	private static readonly (string Name, string Type)[] s_cacheEntryOptionsProperties =
	[
		("AbsoluteExpiration", "global::System.DateTimeOffset?"),
		("AbsoluteExpirationRelativeToNow", "global::System.TimeSpan?"),
		("SlidingExpiration", "global::System.TimeSpan?"),
		("Size", "long?"),
		("Priority", CachingNamespace + "CacheItemPriority"),
	];

	/// <summary>
	///     The method of the <paramref name="type" /> with the <paramref name="signature" />, if any.
	/// </summary>
	public static IMethodSymbol? FindMethod(INamedTypeSymbol type, AdapterMemberSignature signature)
		=> type.GetMembers(signature.Name).OfType<IMethodSymbol>().FirstOrDefault(signature.Matches);

	/// <summary>
	///     Whether the logging interfaces of the assembly that declares the <paramref name="target" />, <c>ILogger</c> or
	///     <c>ILoggerFactory</c>, have the shape that the generated logging code relies on.
	/// </summary>
	/// <remarks>
	///     The generated code calls the adapted members of <c>ILogger</c> on a wrapped logger, and implements
	///     <c>ILoggerFactory</c> to get the category name of <c>Logger&lt;T&gt;</c>.
	/// </remarks>
	public static bool HasExpectedLoggingShape(INamedTypeSymbol target)
	{
		IAssemblySymbol assembly = target.ContainingAssembly;
		return assembly.GetTypeByMetadataName("Microsoft.Extensions.Logging.ILogger") is { TypeKind: TypeKind.Interface, } logger &&
		       FindMethod(logger, LoggerLog) is not null &&
		       FindMethod(logger, LoggerIsEnabled) is not null &&
		       FindMethod(logger, LoggerBeginScope) is not null &&
		       assembly.GetTypeByMetadataName("Microsoft.Extensions.Logging.ILoggerFactory") is { TypeKind: TypeKind.Interface, } loggerFactory &&
		       HasOnlyAbstractMembers(loggerFactory, member => member is IMethodSymbol method &&
		                                                       (LoggerFactoryCreateLogger.Matches(method) || LoggerFactoryAddProvider.Matches(method)),
			       2) &&
		       assembly.GetTypeByMetadataName("Microsoft.Extensions.Logging.ILogger`1") is { TypeKind: TypeKind.Interface, } genericLogger &&
		       new[] { genericLogger, }.Concat(genericLogger.AllInterfaces)
			       .Where(@interface => !SymbolEqualityComparer.Default.Equals(@interface, logger))
			       .All(@interface => @interface.GetMembers().All(member => !member.IsAbstract)) &&
		       assembly.GetTypeByMetadataName("Microsoft.Extensions.Logging.Logger`1") is { TypeKind: TypeKind.Class, IsAbstract: false, } loggerClass &&
		       loggerClass.InstanceConstructors.Any(constructor => constructor is { DeclaredAccessibility: Accessibility.Public, Parameters.Length: 1, } &&
		                                                           SymbolEqualityComparer.Default.Equals(constructor.Parameters[0].Type, loggerFactory)) &&
		       assembly.GetTypeByMetadataName("Microsoft.Extensions.Logging.Abstractions.NullLogger") is { TypeKind: TypeKind.Class, } nullLogger &&
		       nullLogger.GetMembers("Instance").Any(member => member is IPropertySymbol { IsStatic: true, } or IFieldSymbol { IsStatic: true, });
	}

	/// <summary>
	///     Whether the <paramref name="memoryCache" /> interface and the types around it have the shape that the
	///     generated cache code relies on: the adapted members of <c>IMemoryCache</c>, the members of <c>ICacheEntry</c>
	///     that the generated cache entries implement, and the options that the verifications read.
	/// </summary>
	public static bool HasExpectedMemoryCacheShape(INamedTypeSymbol memoryCache)
		=> FindMethod(memoryCache, MemoryCacheTryGetValue) is not null &&
		   FindMethod(memoryCache, MemoryCacheRemove) is not null &&
		   FindMethod(memoryCache, MemoryCacheCreateEntry) is { ReturnType: INamedTypeSymbol { TypeKind: TypeKind.Interface, } cacheEntry, } &&
		   HasOnlyAbstractMembers(cacheEntry, IsExpectedCacheEntryProperty, s_cacheEntryProperties.Length) &&
		   memoryCache.ContainingAssembly.GetTypeByMetadataName("Microsoft.Extensions.Caching.Memory.MemoryCacheEntryOptions") is
			   { TypeKind: TypeKind.Class, IsAbstract: false, } options &&
		   options.InstanceConstructors.Any(constructor => constructor is { Parameters.Length: 0, DeclaredAccessibility: Accessibility.Public, }) &&
		   s_cacheEntryOptionsProperties.All(expected => FindProperty(options, expected.Name) is { GetMethod.DeclaredAccessibility: Accessibility.Public, } property &&
		                                                 string.Equals(Format(property.Type), expected.Type, StringComparison.Ordinal)) &&
		   FindProperty(options, "Priority")?.Type is INamedTypeSymbol { TypeKind: TypeKind.Enum, } priority &&
		   priority.GetMembers("Normal").OfType<IFieldSymbol>().Any();

	/// <summary>
	///     The declaration of the method of the class <paramref name="type" /> that implements the
	///     <paramref name="interfaceMember" /> and that its mock can override, so that it calls the hook, or
	///     <see langword="null" /> when the mock cannot override it, or it is not abstract while
	///     <paramref name="requireAbstract" />.
	/// </summary>
	/// <remarks>
	///     Decided on the most derived override, as the mock overrides that one, but returns the virtual or abstract
	///     declaration it overrides.
	/// </remarks>
	public static IMethodSymbol? FindOverridableImplementation(INamedTypeSymbol type, IMethodSymbol interfaceMember,
		bool requireAbstract)
		=> type.FindImplementationForInterfaceMember(interfaceMember) is IMethodSymbol implementation &&
		   GetMostDerivedOverride(type, implementation) is { MethodKind: MethodKind.Ordinary, IsSealed: false, } mostDerived &&
		   (mostDerived.IsAbstract || !requireAbstract)
			? GetDeclaration(mostDerived)
			: null;

	private static IMethodSymbol? GetDeclaration(IMethodSymbol method)
	{
		for (IMethodSymbol? candidate = method; candidate is not null; candidate = candidate.OverriddenMethod)
		{
			if (candidate.IsVirtual || candidate.IsAbstract)
			{
				return candidate;
			}
		}

		return null;
	}

	private static IMethodSymbol GetMostDerivedOverride(INamedTypeSymbol type, IMethodSymbol implementation)
	{
		for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
		{
			foreach (IMethodSymbol candidate in current.GetMembers(implementation.Name).OfType<IMethodSymbol>())
			{
				for (IMethodSymbol? overridden = candidate; overridden is not null; overridden = overridden.OverriddenMethod)
				{
					if (SymbolEqualityComparer.Default.Equals(overridden.OriginalDefinition,
						    implementation.OriginalDefinition))
					{
						return candidate;
					}
				}
			}
		}

		return implementation;
	}

	internal static string Format(ITypeSymbol type)
		=> type.ToDisplayString(s_typeFormat);

	internal static string Format(IParameterSymbol parameter)
		=> parameter.RefKind switch
		{
			RefKind.Out => "out ",
			RefKind.Ref => "ref ",
			RefKind.In => "in ",
			RefKind.None => "",
			_ => parameter.RefKind + " ",
		} + Format(parameter.Type);

	private static bool IsExpectedCacheEntryProperty(ISymbol member)
		=> member is IPropertySymbol { IsIndexer: false, GetMethod: not null, } property &&
		   s_cacheEntryProperties.Any(expected => string.Equals(expected.Name, property.Name, StringComparison.Ordinal) &&
		                                          string.Equals(expected.Type, Format(property.Type), StringComparison.Ordinal) &&
		                                          expected.HasSetter == property.SetMethod is { IsInitOnly: false, });

	/// <summary>
	///     Whether the abstract members of the <paramref name="type" /> and the interfaces it inherits, besides
	///     <see cref="IDisposable.Dispose" />, are exactly <paramref name="count" /> members that are all
	///     <paramref name="isExpected" />, so that a class with these members implements it.
	/// </summary>
	private static bool HasOnlyAbstractMembers(INamedTypeSymbol type, Func<ISymbol, bool> isExpected, int count)
	{
		HashSet<string> found = new(StringComparer.Ordinal);
		foreach (INamedTypeSymbol @interface in new[] { type, }.Concat(type.AllInterfaces))
		{
			if (@interface.SpecialType == SpecialType.System_IDisposable)
			{
				continue;
			}

			foreach (ISymbol member in @interface.GetMembers())
			{
				if (!member.IsAbstract || member is IMethodSymbol { AssociatedSymbol: not null, })
				{
					continue;
				}

				if (!isExpected(member) || !found.Add(member.Name))
				{
					return false;
				}
			}
		}

		return found.Count == count;
	}

	private static IPropertySymbol? FindProperty(INamedTypeSymbol type, string name)
	{
		for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
		{
			if (current.GetMembers(name).OfType<IPropertySymbol>().FirstOrDefault(property => !property.IsStatic && !property.IsIndexer) is { } property)
			{
				return property;
			}
		}

		return null;
	}
}

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.TestHelpers;

/// <summary>
///     The references of a consumer that targets <c>netstandard2.0</c>: the framework, the packages that Mockolate
///     needs there and the <c>netstandard2.0</c> build of Mockolate. Unlike the assemblies of the test run, the
///     framework has no <c>System.Diagnostics.CodeAnalysis.UnscopedRefAttribute</c>.
/// </summary>
public static class NetStandardReferences
{
	private const string TargetFramework = "netstandard2.0";

	private static readonly Lazy<MetadataReference[]> References = new(Load);

	public static MetadataReference[] All => References.Value;

	private static MetadataReference[] Load()
	{
		using JsonDocument assets = JsonDocument.Parse(File.ReadAllText(GetMetadata("MockolateAssetsFile")));
		string[] packageFolders = assets.RootElement.GetProperty("packageFolders").EnumerateObject()
			.Select(folder => folder.Name).ToArray();
		JsonElement libraries = assets.RootElement.GetProperty("libraries");

		List<string> files = [GetMetadata("MockolateNetStandardAssembly"),];
		foreach (JsonProperty library in assets.RootElement.GetProperty("targets").GetProperty(TargetFramework)
			         .EnumerateObject())
		{
			JsonElement description = libraries.GetProperty(library.Name);
			if (description.GetProperty("type").GetString() != "package")
			{
				continue;
			}

			// A package from a fallback folder is not copied into the global packages folder.
			string relativePath = description.GetProperty("path").GetString()!;
			string libraryPath = packageFolders.Select(folder => Path.Combine(folder, relativePath))
				.First(Directory.Exists);
			if (library.Value.TryGetProperty("compile", out JsonElement compile))
			{
				files.AddRange(compile.EnumerateObject()
					.Select(file => file.Name)
					.Where(file => file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
					.Select(file => Path.Combine(libraryPath, file)));
			}

			// The framework itself comes as build assets of NETStandard.Library.
			string frameworkDirectory = Path.Combine(libraryPath, "build", "netstandard2.0", "ref");
			if (library.Name.StartsWith("NETStandard.Library/", StringComparison.OrdinalIgnoreCase) &&
			    Directory.Exists(frameworkDirectory))
			{
				files.AddRange(Directory.GetFiles(frameworkDirectory, "*.dll"));
			}
		}

		return files.Select(file => (MetadataReference)MetadataReference.CreateFromFile(file)).ToArray();
	}

	private static string GetMetadata(string key)
		=> typeof(NetStandardReferences).Assembly
			.GetCustomAttributes<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == key).Value!;
}

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;

namespace Mockolate.SourceGenerators.Tests.TestHelpers;

public static class MSBuildProject
{
	/// <summary>
	///     Evaluates a project that imports the build files of the Mockolate package with MSBuild and returns the global
	///     options that the compiler reads from the .editorconfig that the build generates.
	/// </summary>
	/// <remarks>
	///     The <paramref name="projectContent" /> stands between the imports of <c>Mockolate.props</c> and
	///     <c>Mockolate.targets</c>, like the content of a project that references the package, and the
	///     <paramref name="directoryBuildTargets" /> are imported after them. The <paramref name="directoryBuildProps" />
	///     are imported before <c>Mockolate.props</c>.
	/// </remarks>
	public static Dictionary<string, string> GetCompilerVisibleProperties(string projectContent,
		string directoryBuildTargets = "", string directoryBuildProps = "")
	{
		string buildDirectory = typeof(MSBuildProject).Assembly
			.GetCustomAttributes<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == "MockolateBuildDirectory").Value!;
		string directory = Path.Combine(Path.GetTempPath(), "Mockolate.Tests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		try
		{
			string editorConfig = Path.Combine(directory, "Generated.editorconfig");
			// An own Directory.Build.props keeps MSBuild from importing one from a parent directory.
			File.WriteAllText(Path.Combine(directory, "Directory.Build.props"),
				$"<Project>{directoryBuildProps}</Project>");
			File.WriteAllText(Path.Combine(directory, "Directory.Build.targets"),
				$"<Project>{directoryBuildTargets}</Project>");
			File.WriteAllText(Path.Combine(directory, "Consumer.csproj"), $"""
			                                                                 <Project Sdk="Microsoft.NET.Sdk">
			                                                                 	<Import Project="{Path.Combine(buildDirectory, "Mockolate.props")}"/>
			                                                                 	<PropertyGroup>
			                                                                 		<TargetFramework>netstandard2.0</TargetFramework>
			                                                                 		<GeneratedMSBuildEditorConfigFile>{editorConfig}</GeneratedMSBuildEditorConfigFile>
			                                                                 	</PropertyGroup>
			                                                                 	{projectContent}
			                                                                 	<Import Project="{Path.Combine(buildDirectory, "Mockolate.targets")}"/>
			                                                                 </Project>
			                                                                 """);

			ProcessStartInfo startInfo = new(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
			{
				WorkingDirectory = directory,
				RedirectStandardOutput = true,
				UseShellExecute = false,
			};
			foreach (string argument in (string[])
			         ["msbuild", "Consumer.csproj", "-nologo", "-v:q", "-nodeReuse:false", "-t:GenerateMSBuildEditorConfigFile",])
			{
				startInfo.ArgumentList.Add(argument);
			}

			// The test run inherits these from the SDK that built it, which need not be the SDK that the directory selects.
			foreach (string variable in (string[]) ["MSBuildSDKsPath", "MSBuildExtensionsPath", "MSBUILD_EXE_PATH",])
			{
				startInfo.Environment.Remove(variable);
			}

			using Process process = Process.Start(startInfo)!;
			string output = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			if (process.ExitCode != 0)
			{
				throw new InvalidOperationException($"MSBuild failed with exit code {process.ExitCode}:{Environment.NewLine}{output}");
			}

			AnalyzerConfig config = AnalyzerConfig.Parse(File.ReadAllText(editorConfig), editorConfig);
			ImmutableDictionary<string, string> options = AnalyzerConfigSet.Create(ImmutableArray.Create(config))
				.GlobalConfigOptions.AnalyzerOptions;
			return new Dictionary<string, string>(options, options.KeyComparer);
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}
}

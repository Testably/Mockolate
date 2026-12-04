using System.Collections.Generic;
using Microsoft.CodeAnalysis.CSharp;

namespace Mockolate.SourceGenerators.Tests.AutoMocking;

public sealed partial class AutoMockingTests
{
	/// <summary>
	///     Reads the build properties the way the compiler does: from the .editorconfig that MSBuild generates for a
	///     project with the build files of the package.
	/// </summary>
	public sealed class WithMSBuildPropertiesTests
	{
		[Test]
		public async Task DisableAutoMocking_ShouldGenerateNoAutoMocks()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateDisableAutoMocking>true</MockolateDisableAutoMocking>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IRoot.g.cs").And
				.DoesNotContainKey("Mock.IKept.g.cs")
				.Because("the package must make the property visible to the compiler");
		}

		[Test]
		public async Task ExcludedNamespaces_WhenTheListHasTwoNamespaces_ShouldExcludeBoth()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateAutoMockingExcludedNamespaces>Sdk;Other</MockolateAutoMockingExcludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.DoesNotContainKey("Mock.IClient.g.cs").And
				.DoesNotContainKey("Mock.IService.g.cs").And
				.ContainsKey("Mock.IKept.g.cs")
				.Because("the compiler ends a build property at a ';', so every entry of the list must still reach the generator");
		}

		[Test]
		public async Task ExcludedNamespaces_WhenTheListSpansSeveralLines_ShouldExcludeEachNamespace()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateAutoMockingExcludedNamespaces>
						Sdk ;
						Other;
					</MockolateAutoMockingExcludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.DoesNotContainKey("Mock.IClient.g.cs").And
				.DoesNotContainKey("Mock.IService.g.cs").And
				.ContainsKey("Mock.IKept.g.cs");
		}

		[Test]
		public async Task IncludedNamespaces_WhenAppendedToTheDefault_ShouldIncludeBoth()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateAutoMockingIncludedNamespaces>$(MockolateAutoMockingIncludedNamespaces);Microsoft.Sdk</MockolateAutoMockingIncludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IFileSystem.g.cs").And
				.ContainsKey("Mock.ILogger.g.cs");
		}

		[Test]
		public async Task IncludedNamespaces_WhenEmpty_ShouldStillIncludeTheBuiltInNamespaces()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateAutoMockingIncludedNamespaces/>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IFileSystem.g.cs").And
				.DoesNotContainKey("Mock.ILogger.g.cs").And
				.ContainsKey("Mock.IKept.g.cs");
		}

		[Test]
		public async Task IncludedNamespaces_WhenNotSet_ShouldIncludeTheBuiltInNamespaces()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IFileSystem.g.cs").And
				.DoesNotContainKey("Mock.ILogger.g.cs");
		}

		[Test]
		public async Task IncludedNamespaces_WhenReplaced_ShouldAddToTheBuiltInNamespaces()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateAutoMockingIncludedNamespaces>Microsoft.Sdk</MockolateAutoMockingIncludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IFileSystem.g.cs").And
				.ContainsKey("Mock.ILogger.g.cs");
		}

		[Test]
		public async Task IncludedNamespaces_WhenSetInDirectoryBuildProps_ShouldAddToTheBuiltInNamespaces()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("", directoryBuildProps: """
				<PropertyGroup>
					<MockolateAutoMockingIncludedNamespaces>Microsoft.Sdk</MockolateAutoMockingIncludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IFileSystem.g.cs").And
				.ContainsKey("Mock.ILogger.g.cs")
				.Because("Directory.Build.props is imported before the props of the package, which must not replace the list");
		}

		[Test]
		public async Task ExcludedNamespaces_WhenTheyContainABuiltInNamespace_ShouldNotIncludeIt()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("""
				<PropertyGroup>
					<MockolateAutoMockingExcludedNamespaces>Sdk;System.IO.Abstractions</MockolateAutoMockingExcludedNamespaces>
					<MockolateAutoMockingIncludedNamespaces>Microsoft.Sdk</MockolateAutoMockingIncludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.DoesNotContainKey("Mock.IFileSystem.g.cs").And
				.DoesNotContainKey("Mock.IClient.g.cs").And
				.ContainsKey("Mock.ILogger.g.cs");
		}

		[Test]
		public async Task IncludedNamespaces_WhenSetInDirectoryBuildTargets_ShouldBeIncluded()
		{
			Dictionary<string, string> options = MSBuildProject.GetCompilerVisibleProperties("", """
				<PropertyGroup>
					<MockolateAutoMockingIncludedNamespaces>$(MockolateAutoMockingIncludedNamespaces);Microsoft.Sdk</MockolateAutoMockingIncludedNamespaces>
				</PropertyGroup>
				""");

			GeneratorResult result = Run(options);

			await That(result.Diagnostics).IsEmpty();
			await That(result.Sources)
				.ContainsKey("Mock.IFileSystem.g.cs").And
				.ContainsKey("Mock.ILogger.g.cs")
				.Because("Directory.Build.targets is imported after the targets of the package");
		}

		private static GeneratorResult Run(Dictionary<string, string> options)
			=> Generator.Run([
				"""
				using Mockolate;

				namespace MyCode
				{
				    public class Program
				    {
				        public static void Main(string[] args)
				        {
				            _ = IRoot.CreateMock();
				        }
				    }

				    public interface IRoot
				    {
				        Sdk.IClient GetClient();
				        Other.IService GetService();
				        IKept GetKept();
				        System.IO.Abstractions.IFileSystem GetFileSystem();
				        Microsoft.Sdk.ILogger GetLogger();
				    }

				    public interface IKept { }
				}

				namespace Sdk
				{
				    public interface IClient { }
				}

				namespace Other
				{
				    public interface IService { }
				}

				namespace System.IO.Abstractions
				{
				    public interface IFileSystem { }
				}

				namespace Microsoft.Sdk
				{
				    public interface ILogger { }
				}
				""",
			], [], LanguageVersion.CSharp14, options);
	}
}

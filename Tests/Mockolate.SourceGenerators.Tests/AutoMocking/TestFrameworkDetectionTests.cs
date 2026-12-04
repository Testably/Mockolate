using System.IO;
using System.Linq;
using System.Reflection;

namespace Mockolate.SourceGenerators.Tests.AutoMocking;

/// <summary>
///     Runs the targets of <c>Mockolate.targets</c> that detect the referenced test framework and warn about renamed
///     build properties with MSBuild.
/// </summary>
public sealed class TestFrameworkDetectionTests
{
	[Test]
	public async Task WithTUnitReference_ShouldDefineTheTestFrameworkSymbols()
	{
		string[] constants = MSBuildProject.GetDefineConstants(TUnitReference());

		await That(constants).Contains("MOCKOLATE_TEST_FRAMEWORK").And.Contains("MOCKOLATE_TUNIT");
	}

	[Test]
	[Arguments("true")]
	[Arguments("True")]
	[Arguments(" true ")]
	public async Task WithMockolateDisableTestFrameworkIntegration_ShouldNotDefineTheTestFrameworkSymbols(string value)
	{
		string[] constants = MSBuildProject.GetDefineConstants($"""
			<PropertyGroup>
				<MockolateDisableTestFrameworkIntegration>{value}</MockolateDisableTestFrameworkIntegration>
			</PropertyGroup>
			{TUnitReference()}
			""");

		await That(constants).DoesNotContain("MOCKOLATE_TEST_FRAMEWORK").And.DoesNotContain("MOCKOLATE_TUNIT")
			.Because("the property turns off the generated AutoMockArguments attribute");
	}

	[Test]
	public async Task WithMockolateDisableTestFrameworkIntegrationFalse_ShouldDefineTheTestFrameworkSymbols()
	{
		string[] constants = MSBuildProject.GetDefineConstants($"""
			<PropertyGroup>
				<MockolateDisableTestFrameworkIntegration>false</MockolateDisableTestFrameworkIntegration>
			</PropertyGroup>
			{TUnitReference()}
			""");

		await That(constants).Contains("MOCKOLATE_TEST_FRAMEWORK").And.Contains("MOCKOLATE_TUNIT");
	}

	[Test]
	[Arguments("MockolateSkipAutoMocking", "MockolateDisableAutoMocking")]
	[Arguments("MockolateTestFrameworkIntegration", "MockolateDisableTestFrameworkIntegration")]
	public async Task WithRenamedProperty_ShouldWarn(string oldName, string newName)
	{
		string[] warnings = MSBuildProject.GetWarnings($"""
			<PropertyGroup>
				<{oldName}>false</{oldName}>
			</PropertyGroup>
			""");

		await That(warnings).HasSingle().Which
			.Contains($"The {oldName} build property was renamed and has no effect: set {newName} to true instead.");
	}

	[Test]
	public async Task WithoutRenamedProperties_ShouldNotWarn()
	{
		string[] warnings = MSBuildProject.GetWarnings("""
			<PropertyGroup>
				<MockolateDisableAutoMocking>true</MockolateDisableAutoMocking>
				<MockolateDisableTestFrameworkIntegration>true</MockolateDisableTestFrameworkIntegration>
			</PropertyGroup>
			""");

		await That(warnings).IsEmpty();
	}

	/// <summary>
	///     References the oldest supported TUnit.Core assembly directly, without a package version like a project
	///     reference.
	/// </summary>
	private static string TUnitReference()
	{
		string packageRoot = typeof(TestFrameworkDetectionTests).Assembly
			.GetCustomAttributes<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == "NuGetPackageRoot").Value!;
		string path = Path.Combine(packageRoot, "tunit.core", "1.0.27", "lib", "netstandard2.0", "TUnit.Core.dll");
		return $"""
		        <ItemGroup>
		        	<Reference Include="TUnit.Core" HintPath="{path}"/>
		        </ItemGroup>
		        """;
	}
}

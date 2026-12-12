using Fallout.Common;
using Fallout.Common.Tools.SonarScanner;

// ReSharper disable AllUnderscoreLocalParameterName

namespace Build;

partial class Build
{
	[Parameter("The key to push to sonarcloud")] [Secret] readonly string SonarToken;

	Target CodeAnalysisBegin => _ => _
		.Unlisted()
		.Before(Compile)
		.Before(CodeCoverage)
		.Executes(() =>
		{
			SonarScannerTasks.SonarScannerBegin(s => s
				.SetOrganization("testably")
				.SetProjectKey("Testably_Mockolate")
				.AddVSTestReports(TestResultsDirectory / "*.trx")
				.AddGenericCoveragePaths(TestResultsDirectory / "reports" / "SonarQube.xml")
				.AddCoverageExclusions(".github/**")
				.SetPullRequestOrBranchName(GitHubActions, GitVersion)
				.SetVersion(GitVersion.SemVer)
				.SetQualityGateWait(GitHubActions?.IsPullRequest == true)
				.SetToken(SonarToken));
		});

	Target CodeAnalysisEnd => _ => _
		.Unlisted()
		.DependsOn(Compile)
		.DependsOn(CodeCoverage)
		.OnlyWhenDynamic(() => IsServerBuild)
		.Executes(() =>
		{
			SonarScannerTasks.SonarScannerEnd(s => s
				.SetToken(SonarToken));
		});

	Target CodeAnalysis => _ => _
		.DependsOn(CodeAnalysisBegin)
		.DependsOn(CodeAnalysisEnd);
}

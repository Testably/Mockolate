using System.Runtime.InteropServices;
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;
using static Fallout.Common.Tools.DotNet.DotNetTasks;

// ReSharper disable UnusedMember.Local
// ReSharper disable AllUnderscoreLocalParameterName

namespace Build;

partial class Build
{
	/// <summary>
	///     Runs the smoke tests from the compiled output and again published with Native AOT for the current platform.
	/// </summary>
	/// <remarks>
	///     Most of the code that runs in a test is generated into the consumer's assembly, which the analyzers of the
	///     library never see, so only publishing a consumer verifies that the generated mocks work without the JIT.
	///     The generated code differs with the <c>MockolateDisableAutoMocking</c> build property, so both variants run.
	/// </remarks>
	Target AotSmokeTests => _ => _
		.DependsOn(Compile)
		.Executes(() =>
		{
			Project project = Solution.Tests.Aot.Mockolate_AotCompatibility_TestApp;
			foreach (bool autoMocking in new[] { true, false, })
			{
				DotNetRun(s => s
					.SetProjectFile(project)
					.SetConfiguration(Configuration)
					.SetProperty("MockolateDisableAutoMocking", !autoMocking)
					.SetNoBuild(autoMocking));

				AbsolutePath output = ArtifactsDirectory / "Aot" / (project.Name + (autoMocking ? "-AutoMocking" : ""));
				DotNetPublish(s => s
					.SetProject(project)
					.SetConfiguration(Configuration)
					.SetRuntime(RuntimeInformation.RuntimeIdentifier)
					.SetProperty("MockolateDisableAutoMocking", !autoMocking)
					.SetOutput(output));

				string executable = output / (project.Name + (EnvironmentInfo.IsWin ? ".exe" : ""));
				ProcessTasks.StartProcess(executable, string.Empty, output)
					.AssertZeroExitCode();
			}
		});
}

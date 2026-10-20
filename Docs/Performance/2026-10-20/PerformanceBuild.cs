using UnityEditor;
using UnityEditor.Build.Reporting;

/// <summary>Builds the disposable macOS benchmark player.</summary>
public static class PerformanceBuild
{
    /// <summary>Builds the viewer scene and exits with the build result.</summary>
    public static void Build()
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/2-SampleScene.unity" },
            locationPathName = "/private/tmp/bmn-perf-player.app",
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.Development
        });
        EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}

using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class StudyReleaseBuilder
{
    [MenuItem("Study/Release/Build Web")]
    public static void BuildWeb() { Build(BuildTarget.WebGL); }

    [MenuItem("Study/Release/Build Mac")]
    public static void BuildMac() { Build(BuildTarget.StandaloneOSX); }

    static void Build(BuildTarget target)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stop Play Mode before building a release.");
        string root = Path.GetFullPath("../Releases/v" + PlayerSettings.bundleVersion + "-" + DateTime.Now.ToString("yyyy-MM-dd"));
        string folder = Path.Combine(root, target == BuildTarget.WebGL ? "Web" : "Mac");
        Directory.CreateDirectory(folder);
        if (target == BuildTarget.StandaloneOSX)
            PlayerSettings.SetArchitecture(UnityEditor.Build.NamedBuildTarget.Standalone, 2);
        AssetDatabase.SaveAssets();
        // DetailedBuildReport can crash Unity 6000.0.34f1 while collecting scene usage.
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Study/Studio.unity" },
            locationPathName = target == BuildTarget.WebGL ? folder : Path.Combine(folder, "Unfinished Study.app"),
            target = target,
            options = BuildOptions.StrictMode
        });
        string summary = "Version: " + PlayerSettings.bundleVersion + "\nTarget: " + target +
            "\nResult: " + report.summary.result + "\nBytes: " + report.summary.totalSize +
            "\nErrors: " + report.summary.totalErrors + "\nWarnings: " + report.summary.totalWarnings +
            "\nDuration: " + report.summary.totalTime + "\n";
        File.WriteAllText(Path.Combine(root, target + "-build-report.txt"), summary);
        Debug.Log("STUDY_RELEASE_BUILD: " + summary);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("Release build failed: " + target);
    }
}

// Assets/_Game/Editor/AndroidBuild.cs
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Menu: MallTycoon > Build Android APK. Writes apk/<Product> V<version>.apk; never overwrites an older one.
public static class AndroidBuild
{
    [MenuItem("MallTycoon/Build Android APK")]
    public static void Build()
    {
        Directory.CreateDirectory("apk");
        string path = NextPath();

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = path,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.CompressWithLz4
        });
        Debug.Log($"[AndroidBuild] {report.summary.result} {path} errors={report.summary.totalErrors} time={report.summary.totalTime.TotalSeconds:F0}s");
    }

    /// Raises the version (0.1.5 -> 0.1.6) until the file name is free. Android needs a higher version code for updates.
    private static string NextPath()
    {
        string path;
        while (File.Exists(path = $"apk/{PlayerSettings.productName} V{PlayerSettings.bundleVersion}.apk"))
        {
            var v = new System.Version(PlayerSettings.bundleVersion);
            PlayerSettings.bundleVersion = $"{v.Major}.{v.Minor}.{v.Build + 1}";
            PlayerSettings.Android.bundleVersionCode++;
        }
        AssetDatabase.SaveAssets();
        return path;
    }
}

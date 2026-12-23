// Assets/_Game/Editor/AndroidBuild.cs
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEngine;

/// Menu: MallTycoon > Build Android APK. Writes apk/<Product> V<version>.apk; never overwrites an older one.
public static class AndroidBuild
{
    private const string CONTINUE_KEY = "MallTycoon.ContinueAndroidBuild";

    [MenuItem("MallTycoon/Build Android APK")]
    public static void Build()
    {
        // URP picks which shaders to keep from the ACTIVE platform's quality settings. Building for Android
        // while Windows is active strips every lit shader, and all 3D models are invisible on the phone.
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            Debug.Log("[AndroidBuild] Switching to Android first. The build continues by itself.");
            SessionState.SetBool(CONTINUE_KEY, true);
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            return;
        }

        Directory.CreateDirectory("apk");
        string path = NextPath();
        LitShaderGuard.Reset();

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = path,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.CompressWithLz4HC
        });

        if (report.summary.result == BuildResult.Succeeded && LitShaderGuard.IsBroken)
        {
            File.Delete(path);
            Debug.LogError("[AndroidBuild] BROKEN: every URP/Lit shader was stripped, models would be invisible. APK deleted.");
            return;
        }
        float mb = File.Exists(path) ? new FileInfo(path).Length / 1048576f : 0f;
        Debug.Log($"[AndroidBuild] {report.summary.result} {path} {mb:F1} MB, lit shader variants={LitShaderGuard.Summary}, errors={report.summary.totalErrors}, time={report.summary.totalTime.TotalSeconds:F0}s");
    }

    [InitializeOnLoadMethod]
    private static void ContinueAfterSwitch()
    {
        if (!SessionState.GetBool(CONTINUE_KEY, false) || EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) return;
        SessionState.EraseBool(CONTINUE_KEY);
        EditorApplication.delayCall += Build;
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

/// Counts the URP/Lit color variants that survive stripping.
class LitShaderGuard : IPreprocessShaders
{
    private static int _kept = -1;   // -1 = Unity reused cached shaders and did not process them again

    public int callbackOrder => int.MaxValue;   // after URP's own stripping
    public static bool IsBroken => _kept == 0;
    public static string Summary => _kept < 0 ? "cached" : _kept.ToString();
    public static void Reset() => _kept = -1;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
    {
        if (shader.name != "Universal Render Pipeline/Lit" || snippet.passName != "ForwardLit") return;
        _kept = Mathf.Max(_kept, 0) + data.Count;
    }
}

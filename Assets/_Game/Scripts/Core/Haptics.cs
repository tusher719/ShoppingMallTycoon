// Assets/_Game/Scripts/Core/Haptics.cs
using UnityEngine;

/// Short vibrations on Android. Does nothing in the Editor.
public static class Haptics
{
    private const string KEY = "set_vibration";

    public static bool Enabled
    {
        get => PlayerPrefs.GetInt(KEY, 1) == 1;
        set { PlayerPrefs.SetInt(KEY, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static void Tap(int milliseconds = 18)
    {
        if (!Enabled) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            using var version = new AndroidJavaClass("android.os.Build$VERSION");
            // Handheld.Vibrate must stay reachable: it makes Unity add the VIBRATE permission
            if (version.GetStatic<int>("SDK_INT") < 26) { Handheld.Vibrate(); return; }
            using var effects = new AndroidJavaClass("android.os.VibrationEffect");
            using var effect = effects.CallStatic<AndroidJavaObject>("createOneShot", (long)milliseconds, -1);
            vibrator.Call("vibrate", effect);
        }
        catch (AndroidJavaException e) { Debug.LogWarning("[Haptics] " + e.Message); }
#endif
    }
}

// Assets/_Game/Scripts/UI/UIAnim.cs
using UnityEngine;

/// Small shared helpers for UI motion and number formatting.
public static class UIAnim
{
    public static float EaseOutBack(float from, float to, float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float x = Mathf.Clamp01(t) - 1f;
        return Mathf.LerpUnclamped(from, to, 1f + c3 * x * x * x + c1 * x * x);
    }

    public static string Money(float v)
    {
        if (v >= 1000000f) return (v / 1000000f).ToString("0.##") + "M";
        if (v >= 100000f) return (v / 1000f).ToString("0.#") + "K";
        return Mathf.FloorToInt(v).ToString("N0");
    }
}

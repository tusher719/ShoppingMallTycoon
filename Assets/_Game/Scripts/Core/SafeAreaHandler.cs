// Assets/_Game/Scripts/Core/SafeAreaHandler.cs
using UnityEngine;

/// Fits this RectTransform inside the device safe area (notch / punch-hole).
public class SafeAreaHandler : MonoBehaviour
{
    private Rect _last;

    void Awake() => Apply();
    void Update() { if (Screen.safeArea != _last) Apply(); }

    private void Apply()
    {
        _last = Screen.safeArea;
        if (Screen.width <= 0 || Screen.height <= 0) return;
        var rt = (RectTransform)transform;
        rt.anchorMin = new Vector2(_last.xMin / Screen.width, _last.yMin / Screen.height);
        rt.anchorMax = new Vector2(_last.xMax / Screen.width, _last.yMax / Screen.height);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}

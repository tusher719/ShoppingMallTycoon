// Assets/_Game/Scripts/UI/UIProgressBar.cs
using UnityEngine;

/// Rounded progress bar: stretches a 9-sliced fill instead of cropping it.
public class UIProgressBar : MonoBehaviour
{
    [SerializeField] private RectTransform fill;
    private float _target, _shown;

    void Awake() => Apply();

    public void Set(float value, bool instant = false)
    {
        _target = Mathf.Clamp01(value);
        if (instant) { _shown = _target; Apply(); }
    }

    void Update()
    {
        if (Mathf.Approximately(_shown, _target)) return;
        _shown = Mathf.MoveTowards(_shown, _target, Time.unscaledDeltaTime * 1.5f);
        Apply();
    }

    private void Apply()
    {
        fill.gameObject.SetActive(_shown > 0.001f);
        float width = ((RectTransform)transform).rect.width;
        float min = width > 0f ? ((RectTransform)transform).rect.height / width : 0f;  // keep the cap round
        fill.anchorMax = new Vector2(Mathf.Max(_shown, min), 1f);
    }
}

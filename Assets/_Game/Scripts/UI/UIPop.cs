// Assets/_Game/Scripts/UI/UIPop.cs
using UnityEngine;

/// Scales the object in each time it is enabled.
public class UIPop : MonoBehaviour
{
    [SerializeField] private float duration = 0.28f;
    [SerializeField] private float from = 0.8f;
    private float _t;

    void OnEnable() { _t = 0f; transform.localScale = Vector3.one * from; }
    void OnDisable() => transform.localScale = Vector3.one;

    void Update()
    {
        if (_t >= 1f) return;
        _t = Mathf.Min(1f, _t + Time.unscaledDeltaTime / duration);
        transform.localScale = Vector3.one * UIAnim.EaseOutBack(from, 1f, _t);
    }
}

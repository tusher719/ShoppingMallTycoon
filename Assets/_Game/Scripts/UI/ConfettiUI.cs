// Assets/_Game/Scripts/UI/ConfettiUI.cs
using UnityEngine;
using UnityEngine.UI;

/// Falling confetti; plays each time the object is enabled.
public class ConfettiUI : MonoBehaviour
{
    [SerializeField] private int count = 70;
    [SerializeField] private Color[] colors;

    private RectTransform[] _bits;
    private Vector3[] _motion;  // x drift, y fall speed, z spin

    void OnEnable()
    {
        var area = ((RectTransform)transform).rect;
        if (_bits == null) Create();
        for (int i = 0; i < count; i++)
        {
            _bits[i].anchoredPosition = new Vector2(Random.Range(-area.width, area.width) * 0.5f, area.height * 0.5f + Random.Range(0f, 1400f));
            _motion[i] = new Vector3(Random.Range(-90f, 90f), Random.Range(500f, 950f), Random.Range(-360f, 360f));
        }
    }

    private void Create()
    {
        _bits = new RectTransform[count];
        _motion = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            var img = new GameObject("Bit", typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(transform, false);
            img.color = colors[i % colors.Length];
            img.raycastTarget = false;
            _bits[i] = img.rectTransform;
            _bits[i].sizeDelta = new Vector2(Random.Range(16f, 28f), Random.Range(24f, 40f));
        }
    }

    void Update()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 m = _motion[i];
            _bits[i].anchoredPosition += new Vector2(m.x + Mathf.Sin(Time.unscaledTime * 3f + i) * 80f, -m.y) * Time.unscaledDeltaTime;
            _bits[i].Rotate(m.z * 0.6f * Time.unscaledDeltaTime, 0f, m.z * Time.unscaledDeltaTime);
        }
    }
}

// Assets/_Game/Scripts/UI/ServiceUI.cs
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// A ring with the seconds left above everyone who is being served in a shop or checked at the gate.
public class ServiceUI : MonoBehaviour
{
    [SerializeField] private RectTransform template;    // children: Fill, Center/Seconds
    [SerializeField] private Color shopColor = Color.green;
    [SerializeField] private Color gateColor = Color.blue;
    [SerializeField] private Color vipColor = Color.yellow;

    private class Ring { public RectTransform root; public Image fill; public TextMeshProUGUI seconds; public int shown = -1; }
    private readonly List<Ring> _rings = new();
    private Camera _camera;

    void Awake() => template.gameObject.SetActive(false);
    void Start() => _camera = Camera.main;

    void LateUpdate()
    {
        int used = 0;
        float scale = Mathf.Clamp(18f / _camera.orthographicSize, 0.55f, 1.25f);
        foreach (var c in CustomerController.Active)
        {
            if (!c.IsBeingServed) continue;
            Vector3 p = _camera.WorldToScreenPoint(c.transform.position + Vector3.up * 1.7f);
            if (p.x < 0f || p.y < 0f || p.x > Screen.width || p.y > Screen.height) continue;
            p.z = 0f;

            Ring r = used < _rings.Count ? _rings[used] : Add();
            used++;
            if (!r.root.gameObject.activeSelf) r.root.gameObject.SetActive(true);
            r.root.position = p;
            r.root.localScale = Vector3.one * scale;
            r.fill.fillAmount = c.ServiceProgress;
            r.fill.color = c.IsVip ? vipColor : c.IsAtGate ? gateColor : shopColor;
            int left = Mathf.CeilToInt(c.ServiceSecondsLeft);
            if (left == r.shown) continue;
            r.shown = left;
            r.seconds.SetText("{0}", left);
        }
        for (int i = used; i < _rings.Count; i++)
            if (_rings[i].root.gameObject.activeSelf) _rings[i].root.gameObject.SetActive(false);
    }

    private Ring Add()
    {
        RectTransform t = Instantiate(template, transform);
        var ring = new Ring { root = t, fill = t.Find("Fill").GetComponent<Image>(), seconds = t.GetComponentInChildren<TextMeshProUGUI>(true) };
        _rings.Add(ring);
        return ring;
    }
}

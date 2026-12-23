// Assets/_Game/Scripts/UI/IncomePopupUI.cs
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// Floating "+$20" labels over shops. Labels are pooled.
public class IncomePopupUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI template;
    private readonly Stack<TextMeshProUGUI> _pool = new();

    void Awake() => template.gameObject.SetActive(false);
    void OnEnable() { ShopController.OnSale += ShowSale; GateController.OnTicketSold += Show; }
    void OnDisable() { ShopController.OnSale -= ShowSale; GateController.OnTicketSold -= Show; }

    private void ShowSale(ShopController shop, float amount) => Show(shop.transform.position + Vector3.up * 3.2f, amount);

    private void Show(Vector3 worldPos, float amount)
    {
        var label = _pool.Count > 0 ? _pool.Pop() : Instantiate(template, transform);
        label.text = $"+${UIAnim.Money(amount)}";
        StartCoroutine(Float(label, worldPos));
    }

    private IEnumerator Float(TextMeshProUGUI label, Vector3 worldPos)
    {
        label.gameObject.SetActive(true);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 1.1f)
        {
            Vector3 p = Camera.main.WorldToScreenPoint(worldPos + Vector3.up * (t * 1.6f));
            p.z = 0f;
            label.transform.position = p;
            label.alpha = 1f - Mathf.Clamp01((t - 0.5f) * 2f);
            yield return null;
        }
        label.gameObject.SetActive(false);
        _pool.Push(label);
    }
}

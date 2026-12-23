// Assets/_Game/Scripts/UI/TipUI.cs
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Tip coins that customers drop. Tap them quickly in a row to build a combo.
public class TipUI : MonoBehaviour
{
    [SerializeField] private Button coinTemplate;
    [SerializeField] private RectTransform coinTarget;
    [SerializeField] private GameObject comboBox;
    [SerializeField] private TextMeshProUGUI txtCombo;

    [Header("Balance")]
    [SerializeField, Range(0f, 1f)] private float tipChance = 0.35f;
    [SerializeField] private float tipShare = 0.25f;     // part of the payment
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float comboWindow = 2.5f;
    [SerializeField] private int maxCombo = 5;
    [SerializeField] private int maxCoins = 12;

    public static event System.Action OnTipTaken;

    private int _combo, _alive;
    private float _comboTimer;

    void Awake()
    {
        coinTemplate.gameObject.SetActive(false);
        comboBox.SetActive(false);
    }

    void OnEnable() => CustomerController.OnPaid += HandlePaid;
    void OnDisable() => CustomerController.OnPaid -= HandlePaid;

    void Update()
    {
        if (_combo == 0) return;
        _comboTimer -= Time.deltaTime;
        if (_comboTimer > 0f) return;
        _combo = 0;
        comboBox.SetActive(false);
    }

    private void HandlePaid(CustomerController customer, float amount)
    {
        bool sure = customer.IsVip || RushHourManager.IsActive;
        if (_alive >= maxCoins || (!sure && Random.value > tipChance)) return;
        StartCoroutine(CoinRoutine(customer.transform.position + Vector3.down * 0.4f, amount * tipShare));
    }

    private IEnumerator CoinRoutine(Vector3 worldPos, float value)
    {
        _alive++;
        Button coin = Instantiate(coinTemplate, transform);
        coin.gameObject.SetActive(true);
        bool taken = false;
        coin.onClick.AddListener(() => taken = true);
        var group = coin.GetComponent<CanvasGroup>();

        for (float t = 0f; t < lifetime && !taken; t += Time.deltaTime)
        {
            Vector3 p = Camera.main.WorldToScreenPoint(worldPos);
            p.z = 0f;
            coin.transform.position = p + Vector3.up * (Mathf.Abs(Mathf.Sin(t * 4f)) * 18f * transform.lossyScale.y);
            coin.transform.localScale = Vector3.one * (t < 0.3f ? UIAnim.EaseOutBack(0.2f, 1f, t / 0.3f) : 1f);
            group.alpha = lifetime - t < 2f && Mathf.Repeat(t, 0.3f) < 0.12f ? 0.35f : 1f;  // blink before it is gone
            yield return null;
        }

        _alive--;
        if (taken) yield return Collect(coin, group, value);
        Destroy(coin.gameObject);
    }

    private IEnumerator Collect(Button coin, CanvasGroup group, float value)
    {
        coin.interactable = false;
        group.blocksRaycasts = false;
        group.alpha = 1f;

        _combo = Mathf.Min(_combo + 1, maxCombo);
        _comboTimer = comboWindow;
        float total = value * _combo;
        EconomyManager.Instance.AddMoney(total);
        OnTipTaken?.Invoke();
        Haptics.Tap(12);
        AudioManager.Instance?.PlaySFX("sfx_coin", 1f + (_combo - 1) * 0.12f);

        txtCombo.text = _combo > 1 ? $"Combo x{_combo}   +${total:F0}" : $"Tip +${total:F0}";
        comboBox.SetActive(false);  // replays the pop animation
        comboBox.SetActive(true);

        Vector3 from = coin.transform.position;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.45f)
        {
            coin.transform.position = Vector3.Lerp(from, coinTarget.position, t * t);
            coin.transform.localScale = Vector3.one * Mathf.Lerp(1.2f, 0.7f, t);
            yield return null;
        }
    }
}

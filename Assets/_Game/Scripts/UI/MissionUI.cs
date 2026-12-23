// Assets/_Game/Scripts/UI/MissionUI.cs
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionUI : MonoBehaviour
{
    [Serializable]
    private class MissionRow
    {
        public UIProgressBar bar;
        public TextMeshProUGUI txtTitle;
        public TextMeshProUGUI txtProgress;
        public TextMeshProUGUI txtReward;
        public Button btnCollect;
        public Image btnImage;
        public GameObject doneMark;
        public int rewardCoins;
        [NonSerialized] public bool reached, collected;
    }

    [Header("Window")]
    [SerializeField] private GameObject window;
    [SerializeField] private Button btnOpen;
    [SerializeField] private Button btnClose;
    [SerializeField] private GameObject claimBadge;
    [SerializeField] private TextMeshProUGUI txtSummary;

    [Header("Rows")]
    [SerializeField] private MissionRow shops;
    [SerializeField] private MissionRow customers;
    [SerializeField] private MissionRow money;
    [SerializeField] private Sprite spriteClaim;
    [SerializeField] private Sprite spriteLocked;

    [Header("Coin Fly Animation")]
    [SerializeField] private RectTransform coinFlyPrefab;
    [SerializeField] private RectTransform coinTarget;
    [SerializeField] private RectTransform flyLayer;

    private MissionRow[] Rows => new[] { shops, customers, money };

    void OnEnable()
    {
        LevelObjectiveManager.OnShopsProgress     += UpdateShops;
        LevelObjectiveManager.OnCustomersProgress += UpdateCustomers;
        LevelObjectiveManager.OnMoneyProgress     += UpdateMoney;
    }

    void OnDisable()
    {
        LevelObjectiveManager.OnShopsProgress     -= UpdateShops;
        LevelObjectiveManager.OnCustomersProgress -= UpdateCustomers;
        LevelObjectiveManager.OnMoneyProgress     -= UpdateMoney;
    }

    void Start()
    {
        btnOpen.onClick.AddListener(() => window.SetActive(true));
        btnClose.onClick.AddListener(() => window.SetActive(false));
        foreach (var row in Rows) row.btnCollect.onClick.AddListener(() => Collect(row));

        var obj = LevelObjectiveManager.Instance;
        shops.txtTitle.text = $"Build {obj.TargetShopsBuilt} shops";
        customers.txtTitle.text = $"Serve {obj.TargetCustomersServed} customers";
        money.txtTitle.text = $"Earn ${UIAnim.Money(obj.TargetMoneyEarned)}";
        UpdateShops(obj.ShopsBuilt, obj.TargetShopsBuilt);
        UpdateCustomers(obj.CustomersServed, obj.TargetCustomersServed);
        UpdateMoney(obj.MoneyEarned, obj.TargetMoneyEarned);
        window.SetActive(false);
    }

    // ── Progress updates ─────────────────────────────────────

    private void UpdateShops(int current, int target) => UpdateRow(shops, current, target, "");
    private void UpdateCustomers(int current, int target) => UpdateRow(customers, current, target, "");
    private void UpdateMoney(float current, float target) => UpdateRow(money, current, target, "$");

    private void UpdateRow(MissionRow row, float current, float target, string prefix)
    {
        float shown = Mathf.Min(current, target);
        row.txtProgress.text = $"{prefix}{UIAnim.Money(shown)} / {prefix}{UIAnim.Money(target)}";
        row.bar.Set(target > 0f ? current / target : 1f);
        row.reached = current >= target;
        RefreshRow(row);
    }

    private void RefreshRow(MissionRow row)
    {
        bool claimable = row.reached && !row.collected;
        row.btnCollect.gameObject.SetActive(!row.collected);
        row.btnCollect.interactable = claimable;
        row.btnImage.sprite = claimable ? spriteClaim : spriteLocked;
        row.txtReward.text = claimable ? $"Claim ${row.rewardCoins}" : $"${row.rewardCoins}";
        row.doneMark.SetActive(row.collected);

        int reached = 0;
        bool anyClaim = false;
        foreach (var r in Rows)
        {
            if (r.reached) reached++;
            anyClaim |= r.reached && !r.collected;
        }
        claimBadge.SetActive(anyClaim);
        txtSummary.text = $"{reached}/{Rows.Length}";
    }

    private void Collect(MissionRow row)
    {
        if (!row.reached || row.collected) return;
        row.collected = true;
        Vector3 from = row.btnCollect.transform.position;
        RefreshRow(row);
        EconomyManager.Instance.AddMoney(row.rewardCoins);
        for (int i = 0; i < 6; i++) StartCoroutine(CoinFlyAnim(from, i * 0.06f));
    }

    // ── Coin fly animation ────────────────────────────────────

    private IEnumerator CoinFlyAnim(Vector3 from, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        RectTransform coin = Instantiate(coinFlyPrefab, flyLayer);
        coin.sizeDelta = new Vector2(80f, 80f);
        float scale = flyLayer.lossyScale.x;
        Vector3 start = from + (Vector3)(UnityEngine.Random.insideUnitCircle * 70f * scale);
        Vector3 end = coinTarget.position;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.6f)
        {
            float e = Mathf.SmoothStep(0f, 1f, t);
            coin.position = Vector3.Lerp(start, end, e) + Vector3.right * (Mathf.Sin(e * Mathf.PI) * 90f * scale);
            coin.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, e);
            yield return null;
        }
        Destroy(coin.gameObject);
    }
}

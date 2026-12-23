// Assets/_Game/Scripts/UI/MissionUI.cs
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Current mission under the top bar, plus a window that lists all missions of the level.
public class MissionUI : MonoBehaviour
{
    [Header("Bar on the main screen")]
    [SerializeField] private Button btnBar;
    [SerializeField] private Image barBack;
    [SerializeField] private Color barNormal = Color.white;
    [SerializeField] private Color barClaim = new Color(1f, 0.93f, 0.62f);
    [SerializeField] private Image barIcon;
    [SerializeField] private TextMeshProUGUI txtBarTitle;
    [SerializeField] private TextMeshProUGUI txtBarProgress;
    [SerializeField] private UIProgressBar barProgress;
    [SerializeField] private TextMeshProUGUI txtBarReward;

    [Header("Window")]
    [SerializeField] private GameObject window;
    [SerializeField] private Button btnOpen;
    [SerializeField] private Button btnClose;
    [SerializeField] private GameObject claimBadge;
    [SerializeField] private TextMeshProUGUI txtSummary;
    [SerializeField] private RectTransform content;
    [SerializeField] private MissionRow rowTemplate;

    [Header("Icons: shops, level, customers, money, gate, happiness")]
    [SerializeField] private Sprite[] icons;

    [Header("Coin Fly Animation")]
    [SerializeField] private RectTransform coinFlyPrefab;
    [SerializeField] private RectTransform coinTarget;
    [SerializeField] private RectTransform flyLayer;

    private readonly List<MissionRow> _rows = new();
    private float _timer;

    private static LevelObjectiveManager Goals => LevelObjectiveManager.Instance;

    void Start()
    {
        btnOpen.onClick.AddListener(Open);
        btnClose.onClick.AddListener(() => window.SetActive(false));
        btnBar.onClick.AddListener(() => { if (Goals.CanClaim) Claim(btnBar.transform.position); else Open(); });

        rowTemplate.gameObject.SetActive(false);
        for (int i = 0; i < Goals.Missions.Length; i++)
        {
            MissionRow row = Instantiate(rowTemplate, content);
            row.gameObject.SetActive(true);
            row.Setup(Goals.Missions[i], icons[(int)Goals.Missions[i].type], () => Claim(row.transform.position));
            _rows.Add(row);
        }
        window.SetActive(false);
        Refresh();
    }

    void Update()
    {
        _timer -= Time.unscaledDeltaTime;
        if (_timer > 0f) return;
        _timer = 0.2f;
        Refresh();
    }

    private void Open()
    {
        window.SetActive(true);
        Refresh();
        // Scroll the current mission into view
        Canvas.ForceUpdateCanvases();
        float hidden = Mathf.Max(0f, content.rect.height - ((RectTransform)content.parent).rect.height);
        float y = Goals.IsComplete ? hidden : -((RectTransform)_rows[Goals.Index].transform).anchoredPosition.y - 200f;
        content.anchoredPosition = new Vector2(0f, Mathf.Clamp(y, 0f, hidden));
    }

    private void Refresh()
    {
        bool claim = Goals.CanClaim;
        claimBadge.SetActive(claim);
        txtSummary.text = $"{Goals.Index}/{Goals.Missions.Length}";
        btnBar.gameObject.SetActive(!Goals.IsComplete);

        if (!Goals.IsComplete)
        {
            Mission m = Goals.Current;
            Goals.Progress(m, out float now, out float goal);
            barBack.color = claim ? barClaim : barNormal;
            barIcon.sprite = icons[(int)m.type];
            txtBarTitle.text = m.Title;
            txtBarProgress.text = $"{UIAnim.Money(now)} / {UIAnim.Money(goal)}";
            barProgress.Set(goal > 0f ? now / goal : 1f);
            txtBarReward.text = claim ? "Claim!" : $"${UIAnim.Money(m.rewardCoins)}";
            btnBar.transform.localScale = Vector3.one * (claim ? 1f + Mathf.PingPong(Time.unscaledTime * 0.1f, 0.03f) : 1f);
        }

        if (!window.activeSelf) return;
        for (int i = 0; i < _rows.Count; i++)
        {
            Goals.Progress(Goals.Missions[i], out float now, out float goal);
            _rows[i].Show(i < Goals.Index, i == Goals.Index, now, goal);
        }
    }

    private void Claim(Vector3 from)
    {
        if (!Goals.Claim()) return;
        Refresh();
        if (Goals.IsComplete) window.SetActive(false);
        for (int i = 0; i < 6; i++) StartCoroutine(CoinFlyAnim(from, i * 0.06f));
    }

    private IEnumerator CoinFlyAnim(Vector3 from, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        RectTransform coin = Instantiate(coinFlyPrefab, flyLayer);
        coin.sizeDelta = new Vector2(80f, 80f);
        float scale = flyLayer.lossyScale.x;
        Vector3 start = from + (Vector3)(Random.insideUnitCircle * 70f * scale);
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

// Assets/_Game/Scripts/UI/MissionUI.cs
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// The two running missions under the top bar, plus a window that lists all missions of the level.
public class MissionUI : MonoBehaviour
{
    [Header("Small cards on the main screen")]
    [SerializeField] private MissionCard[] cards;

    [Header("Window")]
    [SerializeField] private GameObject window;
    [SerializeField] private Button btnOpen;
    [SerializeField] private Button btnClose;
    [SerializeField] private GameObject claimBadge;
    [SerializeField] private TextMeshProUGUI txtSummary;
    [SerializeField] private RectTransform content;
    [SerializeField] private MissionRow rowTemplate;
    [SerializeField] private AwardsUI awards;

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
        foreach (var card in cards)
            card.Setup(c => { if (Goals.CanClaim(c.Index)) Claim(c.Index, c.transform.position); else Open(); });

        rowTemplate.gameObject.SetActive(false);
        for (int i = 0; i < Goals.Missions.Length; i++)
        {
            int index = i;
            MissionRow row = Instantiate(rowTemplate, content);
            row.gameObject.SetActive(true);
            row.Setup(Goals.Missions[i], icons[(int)Goals.Missions[i].type], () => Claim(index, row.transform.position));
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
        awards.Show(false);
        Refresh();
        // Scroll the first running mission into view
        Canvas.ForceUpdateCanvases();
        float hidden = Mathf.Max(0f, content.rect.height - ((RectTransform)content.parent).rect.height);
        float y = Goals.IsComplete ? hidden : -((RectTransform)_rows[Goals.ActiveMission(0)].transform).anchoredPosition.y - 200f;
        content.anchoredPosition = new Vector2(0f, Mathf.Clamp(y, 0f, hidden));
    }

    private void Refresh()
    {
        claimBadge.SetActive(Goals.AnyClaim || Awards.AnyClaim);
        txtSummary.text = $"{Goals.DoneCount}/{Goals.Missions.Length}";
        for (int slot = 0; slot < cards.Length; slot++)
        {
            int i = Goals.ActiveMission(slot);
            if (i < 0) { cards[slot].Hide(); continue; }
            Mission m = Goals.Missions[i];
            Goals.Progress(m, out float value, out float target);
            cards[slot].Show(i, m, icons[(int)m.type], value, target);
        }

        if (!window.activeSelf) return;
        for (int i = 0; i < _rows.Count; i++)
        {
            Goals.Progress(Goals.Missions[i], out float now, out float goal);
            _rows[i].Show(Goals.IsClaimed(i), Goals.IsActive(i), now, goal);
        }
    }

    private void Claim(int index, Vector3 from)
    {
        if (!Goals.Claim(index)) return;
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

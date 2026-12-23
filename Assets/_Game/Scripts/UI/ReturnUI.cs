// Assets/_Game/Scripts/UI/ReturnUI.cs
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Welcomes players back: a little income for the time away and one gift per day.
public class ReturnUI : MonoBehaviour
{
    [Header("Away income")]
    [SerializeField] private GameObject awayWindow;
    [SerializeField] private TextMeshProUGUI txtAwayTime;
    [SerializeField] private TextMeshProUGUI txtAwayCoins;
    [SerializeField] private Button btnCollect;
    [SerializeField] private Button btnDouble;
    [SerializeField] private Image imgDouble;
    [SerializeField] private Sprite spriteDouble;
    [SerializeField] private Sprite spriteDisabled;

    [Header("Daily gift")]
    [SerializeField] private GameObject dailyWindow;
    [SerializeField] private Image[] dayCards;
    [SerializeField] private GameObject[] dayChecks;
    [SerializeField] private Button btnClaim;
    [SerializeField] private Color cardToday = Color.yellow, cardOther = Color.white;

    [Header("Balance")]
    [Tooltip("Share of the normal income earned while the app is closed. Keep it small, or levels finish by themselves.")]
    [SerializeField] private float awayShare = 0.006f;
    [SerializeField] private float minMinutes = 2f;
    [SerializeField] private float maxMinutes = 120f;

    public const int COST_DOUBLE = 10;
    public static readonly int[] Gifts = { 3, 4, 5, 6, 7, 8, 15 };
    private const string KEY_DATE = "save_daily_date", KEY_DAY = "save_daily_day";

    private float _coins;
    private long _leftAt;

    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    private static int Today => int.Parse(DateTime.Now.ToString("yyyyMMdd"));

    void Awake()
    {
        btnCollect.onClick.AddListener(() => Collect(1f));
        btnDouble.onClick.AddListener(() => { if (EconomyManager.Instance.SpendGems(COST_DOUBLE)) Collect(2f); });
        btnClaim.onClick.AddListener(ClaimGift);
        awayWindow.SetActive(false);
        dailyWindow.SetActive(false);
    }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(1.2f);
        yield return WaitUntilFree();
        if (RunSave.Loaded != null && RunSave.Loaded.savedAt > 0) Offer(Now - RunSave.Loaded.savedAt, RunSave.Loaded.salesPerMinute);
        while (awayWindow.activeSelf) yield return null;
        yield return WaitUntilFree();
        if (PlayerPrefs.GetInt(KEY_DATE, 0) != Today) ShowGifts();
    }

    /// Story, guide and an open upgrade sheet come first, so windows never stack up.
    private static IEnumerator WaitUntilFree()
    {
        var sheet = FindFirstObjectByType<UpgradeUI>();
        while (TutorialManager.Instance.IsRunning || sheet.IsOpen) yield return null;
        yield return new WaitForSecondsRealtime(0.5f);
    }

    // The app often stays in memory on a phone, so coming back counts too
    void OnApplicationPause(bool paused)
    {
        if (paused) { _leftAt = Now; return; }
        if (_leftAt > 0 && !awayWindow.activeSelf && !LevelObjectiveManager.Instance.IsComplete)
            Offer(Now - _leftAt, RunSave.SalesPerMinute);
        _leftAt = 0;
    }

    private void Offer(long seconds, float perMinute)
    {
        float minutes = Mathf.Min(seconds / 60f, maxMinutes);
        _coins = Mathf.Floor(perMinute * awayShare * minutes);
        if (minutes < minMinutes || _coins < 1f) return;

        long total = seconds / 60;
        txtAwayTime.text = total >= 60 ? $"You were away for {total / 60}h {total % 60}m" : $"You were away for {total} min";
        txtAwayCoins.text = $"+${UIAnim.Money(_coins)}";
        btnDouble.interactable = EconomyManager.Instance.CurrentGems >= COST_DOUBLE;
        imgDouble.sprite = btnDouble.interactable ? spriteDouble : spriteDisabled;
        awayWindow.SetActive(true);
    }

    private void Collect(float factor)
    {
        if (!awayWindow.activeSelf) return;
        awayWindow.SetActive(false);
        EconomyManager.Instance.AddMoney(_coins * factor);
        AudioManager.Instance.PlaySFX("sfx_coin");
        Haptics.Tap();
    }

    private void ShowGifts()
    {
        int day = PlayerPrefs.GetInt(KEY_DAY, 0) % Gifts.Length;
        for (int i = 0; i < dayCards.Length; i++)
        {
            dayCards[i].color = i == day ? cardToday : cardOther;
            dayChecks[i].SetActive(i < day);
        }
        dailyWindow.SetActive(true);
    }

    private void ClaimGift()
    {
        if (!dailyWindow.activeSelf || PlayerPrefs.GetInt(KEY_DATE, 0) == Today) return;
        int day = PlayerPrefs.GetInt(KEY_DAY, 0) % Gifts.Length;
        PlayerPrefs.SetInt(KEY_DATE, Today);
        PlayerPrefs.SetInt(KEY_DAY, day + 1);   // a missed day does not reset the streak
        PlayerPrefs.Save();
        dailyWindow.SetActive(false);
        GemManager.Instance.Reward(Gifts[day]);
        Haptics.Tap(30);
    }
}

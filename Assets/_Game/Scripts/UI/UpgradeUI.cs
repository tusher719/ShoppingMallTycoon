// Assets/_Game/Scripts/UI/UpgradeUI.cs
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Bottom sheet for the selected shop or the gate. The arrows walk through all of them.
public class UpgradeUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject sheet;
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnPrevious;
    [SerializeField] private Button btnNext;

    [Header("Info")]
    [SerializeField] private Image imgIcon;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private UIProgressBar milestoneBar;
    [SerializeField] private TextMeshProUGUI txtMilestone;

    [Header("Four stats: name, value with the change of the next level")]
    [SerializeField] private TextMeshProUGUI[] txtStatLabels;
    [SerializeField] private TextMeshProUGUI[] txtStatValues;
    [SerializeField] private UIProgressBar[] nowBars;   // price and time: this level
    [SerializeField] private UIProgressBar[] nextBars;  // the same with the next level, behind nowBars
    [SerializeField] private Image[] imgCounts;         // people at once and room
    [SerializeField] private Sprite[] spritesShop;
    [SerializeField] private Sprite[] spritesGate;

    [Header("Income")]
    [SerializeField] private TextMeshProUGUI txtNowMinute;
    [SerializeField] private TextMeshProUGUI txtNowHour;
    [SerializeField] private TextMeshProUGUI txtMaxMinute;
    [SerializeField] private TextMeshProUGUI txtMaxHour;

    [Header("Buttons")]
    [SerializeField] private Button btnUpgrade;
    [SerializeField] private UIHold holdUpgrade;        // keeps upgrading while pressed
    [SerializeField] private UIProgressBar savedBar;    // how much of the price is saved up
    [SerializeField] private Image btnUpgradeImage;
    [SerializeField] private TextMeshProUGUI txtBtnUpgrade;
    [SerializeField] private Button btnInstantUpgrade;
    [SerializeField] private Image btnInstantImage;
    [SerializeField] private TextMeshProUGUI txtInstantCost;
    [SerializeField] private TextMeshProUGUI txtInstantLevel;
    [SerializeField] private Sprite spriteUpgrade;
    [SerializeField] private Sprite spriteInstant;
    [SerializeField] private Sprite spriteDisabled;

    private const string NEXT_COLOR = "#1FA85B";
    private const float MIN_GAIN = 0.02f;   // keeps the green part of a bar visible
    private IUpgradeTarget _target;
    private CameraInputHandler _camera;
    private float _timer;

    public static event Action OnOpened;
    public bool IsOpen => sheet.activeSelf;

    void Start()
    {
        _camera = FindFirstObjectByType<CameraInputHandler>();
        holdUpgrade.OnAct += () => _target?.Upgrade();
        btnInstantUpgrade.onClick.AddListener(() => GemManager.Instance.UseInstantUpgrade(_target));
        btnClose.onClick.AddListener(ClosePanel);
        btnPrevious.onClick.AddListener(() => Step(-1));
        btnNext.onClick.AddListener(() => Step(1));
        sheet.SetActive(false);
    }

    void Update()
    {
        // The measured income changes without any event
        _timer -= Time.unscaledDeltaTime;
        if (_timer > 0f || _target == null) return;
        _timer = 0.5f;
        ShowEarnings();
    }

    void OnEnable()
    {
        ShopController.OnShopUpgraded += HandleShopUpgraded;
        GateController.OnGateUpgraded += RefreshUI;
        EconomyManager.OnMoneyChanged += HandleMoneyChanged;
        EconomyManager.OnGemsChanged += HandleGemsChanged;
    }

    void OnDisable()
    {
        ShopController.OnShopUpgraded -= HandleShopUpgraded;
        GateController.OnGateUpgraded -= RefreshUI;
        EconomyManager.OnMoneyChanged -= HandleMoneyChanged;
        EconomyManager.OnGemsChanged -= HandleGemsChanged;
    }

    public void OpenPanel(IUpgradeTarget target)
    {
        _target = target;
        sheet.SetActive(true);
        _camera.CenterOnTarget(target.Focus);
        RefreshUI(true);
        OnOpened?.Invoke();
    }

    public void ClosePanel()
    {
        sheet.SetActive(false);
        _target = null;
    }

    /// Shops in the order they were built, then the gate, then the first shop again.
    private void Step(int direction)
    {
        List<IUpgradeTarget> all = ShopController.Built.Cast<IUpgradeTarget>().Append(GateController.Instance).ToList();
        int i = all.IndexOf(_target);
        OpenPanel(all[(i + direction + all.Count) % all.Count]);
    }

    private void RefreshUI() => RefreshUI(false);

    private void RefreshUI(bool instant)
    {
        if (_target == null) return;
        int level = _target.Level;
        bool canUpgrade = level < _target.MaxLevel;

        imgIcon.sprite = _target.Icon;
        txtName.text = _target.Title;
        txtLevel.text = canUpgrade ? $"Level {level} / {_target.MaxLevel}" : $"Level {level} - Max";
        txtMilestone.text = canUpgrade ? $"Lv {_target.NextMilestone}: {_target.MilestoneHint}" : _target.MilestoneHint;
        float start = _target.NextMilestone - 5;
        milestoneBar.Set(canUpgrade ? (level - start) / 5f : 1f, instant);

        Stat[] now = _target.StatsAt(level), next = _target.StatsAt(canUpgrade ? level + 1 : level);
        for (int i = 0; i < now.Length; i++)
        {
            txtStatLabels[i].text = now[i].label;
            string change = now[i].GainTo(next[i]);
            txtStatValues[i].text = change == "" ? now[i].Text : $"{now[i].Text} <size=78%><color={NEXT_COLOR}>{change}</color></size>";
        }

        // A full bar is the highest level
        Stat[] best = _target.StatsAt(_target.MaxLevel);
        for (int i = 0; i < nowBars.Length; i++)
        {
            float share = now[i].ShareOf(best[i]);
            nowBars[i].Set(share, instant);
            nextBars[i].Set(canUpgrade ? Mathf.Max(next[i].ShareOf(best[i]), share + MIN_GAIN) : share, instant);
        }
        for (int i = 0; i < imgCounts.Length; i++) imgCounts[i].sprite = (_target is GateController ? spritesGate : spritesShop)[i];

        float most = _target.MaxPerMinuteAt(level);
        string gain = canUpgrade ? $" <color={NEXT_COLOR}>+${UIAnim.Money(_target.MaxPerMinuteAt(level + 1) - most)}</color>" : "";
        txtMaxMinute.text = $"${UIAnim.Money(most)}/min{gain}";
        txtMaxHour.text = $"${UIAnim.Money(most * 60f)}/hr";
        ShowEarnings();

        float cost = _target.UpgradeCost;
        bool canAfford = canUpgrade && EconomyManager.Instance.CurrentCoins >= cost;
        btnUpgrade.interactable = canAfford;
        savedBar.gameObject.SetActive(canUpgrade && !canAfford);
        savedBar.Set(EconomyManager.Instance.CurrentCoins / cost, true);
        btnUpgradeImage.sprite = canAfford ? spriteUpgrade : spriteDisabled;
        txtBtnUpgrade.text = canUpgrade ? $"Upgrade  ${UIAnim.Money(cost)}" : "Max Level";

        bool canInstant = canUpgrade && EconomyManager.Instance.CurrentGems >= GemManager.COST_INSTANT_UPGRADE;
        btnInstantUpgrade.gameObject.SetActive(canUpgrade);
        btnInstantUpgrade.interactable = canInstant;
        btnInstantImage.sprite = canInstant ? spriteInstant : spriteDisabled;
        txtInstantCost.text = GemManager.COST_INSTANT_UPGRADE.ToString();
        txtInstantLevel.text = $"Jump to Lv {_target.NextMilestone}";
    }

    private void ShowEarnings()
    {
        float now = _target.EarningPerMinute;
        txtNowMinute.text = $"${UIAnim.Money(now)}/min";
        txtNowHour.text = $"${UIAnim.Money(now * 60f)}/hr";
    }

    private void HandleMoneyChanged(float coins) => RefreshUI();
    private void HandleGemsChanged(int gems) => RefreshUI();
    private void HandleShopUpgraded(ShopController shop) => RefreshUI();
}

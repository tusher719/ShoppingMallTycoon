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
    [SerializeField] private TextMeshProUGUI txtIncomeLabel;
    [SerializeField] private TextMeshProUGUI txtIncome;
    [SerializeField] private TextMeshProUGUI txtCapacityLabel;
    [SerializeField] private TextMeshProUGUI txtCapacity;

    [Header("Buttons")]
    [SerializeField] private Button btnUpgrade;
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
    private IUpgradeTarget _target;
    private CameraInputHandler _camera;

    public static event Action OnOpened;
    public bool IsOpen => sheet.activeSelf;

    void Start()
    {
        _camera = FindFirstObjectByType<CameraInputHandler>();
        btnUpgrade.onClick.AddListener(() => _target?.Upgrade());
        btnInstantUpgrade.onClick.AddListener(() => GemManager.Instance.UseInstantUpgrade(_target));
        btnClose.onClick.AddListener(ClosePanel);
        btnPrevious.onClick.AddListener(() => Step(-1));
        btnNext.onClick.AddListener(() => Step(1));
        sheet.SetActive(false);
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

        txtIncomeLabel.text = _target.IncomeLabel;
        txtCapacityLabel.text = _target.CapacityLabel;
        txtIncome.text = WithNext(_target.IncomeAt, level, canUpgrade);
        txtCapacity.text = WithNext(_target.CapacityAt, level, canUpgrade);

        float cost = _target.UpgradeCost;
        bool canAfford = canUpgrade && EconomyManager.Instance.CurrentCoins >= cost;
        btnUpgrade.interactable = canAfford;
        btnUpgradeImage.sprite = canAfford ? spriteUpgrade : spriteDisabled;
        txtBtnUpgrade.text = canUpgrade ? $"Upgrade  ${UIAnim.Money(cost)}" : "Max Level";

        bool canInstant = canUpgrade && EconomyManager.Instance.CurrentGems >= GemManager.COST_INSTANT_UPGRADE;
        btnInstantUpgrade.gameObject.SetActive(canUpgrade);
        btnInstantUpgrade.interactable = canInstant;
        btnInstantImage.sprite = canInstant ? spriteInstant : spriteDisabled;
        txtInstantCost.text = GemManager.COST_INSTANT_UPGRADE.ToString();
        txtInstantLevel.text = $"Jump to Lv {_target.NextMilestone}";
    }

    private static string WithNext(Func<int, string> at, int level, bool canUpgrade)
    {
        string now = at(level);
        string next = canUpgrade ? at(level + 1) : now;
        return next == now ? now : $"{now} <color={NEXT_COLOR}>> {next}</color>";
    }

    private void HandleMoneyChanged(float coins) => RefreshUI();
    private void HandleGemsChanged(int gems) => RefreshUI();
    private void HandleShopUpgraded(ShopController shop) => RefreshUI();
}

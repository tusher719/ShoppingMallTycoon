// Assets/_Game/Scripts/UI/UpgradeUI.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Bottom sheet for the selected shop.
public class UpgradeUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject sheet;
    [SerializeField] private Button btnClose;

    [Header("Info")]
    [SerializeField] private Image imgIcon;
    [SerializeField] private TextMeshProUGUI txtShopName;
    [SerializeField] private TextMeshProUGUI txtCurrentTier;
    [SerializeField] private Image[] tierStars;
    [SerializeField] private Sprite starOn;
    [SerializeField] private Sprite starOff;
    [SerializeField] private TextMeshProUGUI txtIncomeInfo;
    [SerializeField] private TextMeshProUGUI txtCapacityInfo;

    [Header("Buttons")]
    [SerializeField] private Button btnUpgrade;
    [SerializeField] private Image btnUpgradeImage;
    [SerializeField] private TextMeshProUGUI txtBtnUpgrade;
    [SerializeField] private Button btnInstantUpgrade;
    [SerializeField] private Image btnInstantImage;
    [SerializeField] private TextMeshProUGUI txtInstantUpgradeLabel;
    [SerializeField] private Sprite spriteUpgrade;
    [SerializeField] private Sprite spriteInstant;
    [SerializeField] private Sprite spriteDisabled;

    private const string NEXT_COLOR = "#1FA85B";
    private ShopController _selectedShop;

    void Start()
    {
        btnUpgrade.onClick.AddListener(OnUpgradeClicked);
        btnClose.onClick.AddListener(ClosePanel);
        btnInstantUpgrade.onClick.AddListener(OnInstantUpgradeClicked);
        sheet.SetActive(false);
    }

    void OnEnable()
    {
        ShopController.OnShopUpgraded += HandleShopUpgraded;
        EconomyManager.OnMoneyChanged += HandleMoneyChanged;
        EconomyManager.OnGemsChanged += HandleGemsChanged;
    }

    void OnDisable()
    {
        ShopController.OnShopUpgraded -= HandleShopUpgraded;
        EconomyManager.OnMoneyChanged -= HandleMoneyChanged;
        EconomyManager.OnGemsChanged -= HandleGemsChanged;
    }

    public void OpenPanel(ShopController shop)
    {
        _selectedShop = shop;
        sheet.SetActive(true);
        RefreshUI();
    }

    public void ClosePanel()
    {
        sheet.SetActive(false);
        _selectedShop = null;
    }

    private void RefreshUI()
    {
        if (_selectedShop == null) return;

        ShopData data = _selectedShop.Data;
        int tier = _selectedShop.CurrentTier;
        float level = LevelManager.Instance != null ? LevelManager.Instance.GetIncomeMultiplier() : 1f;
        float income = data.baseIncome * _selectedShop.GetCurrentMultiplier() * level;
        int capacity = _selectedShop.GetMaxCustomers();
        bool canUpgrade = _selectedShop.CanUpgrade();

        imgIcon.sprite = data.shopIcon;
        txtShopName.text = _selectedShop.DisplayName;
        txtCurrentTier.text = canUpgrade ? _selectedShop.GetTierName() : _selectedShop.GetTierName() + " - Max";
        for (int i = 0; i < tierStars.Length; i++) tierStars[i].sprite = i <= tier ? starOn : starOff;

        if (canUpgrade)
        {
            UpgradeTier next = data.upgradeTiers[tier + 1];
            int extra = next.maxCustomers - data.upgradeTiers[tier].maxCustomers;
            txtIncomeInfo.text = $"${income:F0} <color={NEXT_COLOR}>> ${data.baseIncome * next.incomeMultiplier * level:F0}</color>";
            txtCapacityInfo.text = $"{capacity} <color={NEXT_COLOR}>> {capacity + extra}</color>";
        }
        else
        {
            txtIncomeInfo.text = $"${income:F0}";
            txtCapacityInfo.text = capacity.ToString();
        }

        float cost = _selectedShop.GetUpgradeCost();
        bool canAfford = canUpgrade && EconomyManager.Instance.CurrentCoins >= cost;
        btnUpgrade.interactable = canAfford;
        btnUpgradeImage.sprite = canAfford ? spriteUpgrade : spriteDisabled;
        txtBtnUpgrade.text = canUpgrade ? $"Upgrade  ${cost:F0}" : "Max Level";

        bool canInstant = canUpgrade && EconomyManager.Instance.CurrentGems >= GemManager.COST_INSTANT_UPGRADE;
        btnInstantUpgrade.gameObject.SetActive(canUpgrade);
        btnInstantUpgrade.interactable = canInstant;
        btnInstantImage.sprite = canInstant ? spriteInstant : spriteDisabled;
        txtInstantUpgradeLabel.text = GemManager.COST_INSTANT_UPGRADE.ToString();
    }

    private void HandleMoneyChanged(float coins) => RefreshUI();
    private void HandleGemsChanged(int gems) => RefreshUI();
    private void HandleShopUpgraded(ShopController shop) { if (_selectedShop == shop) RefreshUI(); }

    private void OnUpgradeClicked()
    {
        if (_selectedShop != null) _selectedShop.Upgrade();
    }

    private void OnInstantUpgradeClicked()
    {
        if (_selectedShop != null) GemManager.Instance.UseInstantUpgrade(_selectedShop);
    }
}

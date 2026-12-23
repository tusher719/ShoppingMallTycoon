// Assets/_Game/Scripts/UI/HUDManager.cs
using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Top Bar")]
    [SerializeField] private TextMeshProUGUI txtLevelNumber;
    [SerializeField] private TextMeshProUGUI txtLevelName;
    [SerializeField] private TextMeshProUGUI txtGems;
    [SerializeField] private TextMeshProUGUI txtCoins;
    [SerializeField] private TextMeshProUGUI txtIncomeRate;

    [Header("Stat Chips")]
    [SerializeField] private TextMeshProUGUI txtShopCount;
    [SerializeField] private TextMeshProUGUI txtCustomerCount;
    [SerializeField] private TextMeshProUGUI txtSatisfaction;

    private int _shopCount = 0;
    private int _customerCount = 0;
    private float _rateTimer = 0f;
    private float _rateUpdateInterval = 1f;
    private float _shownCoins, _targetCoins;

    void OnEnable()
    {
        EconomyManager.OnMoneyChanged += UpdateCoins;
        EconomyManager.OnGemsChanged += UpdateGems;
        ShopController.OnShopBuilt += HandleShopBuilt;
        ShopController.OnShopUpgraded += HandleShopUpgraded;
        CustomerController.OnCustomerLeft += HandleCustomerLeft;
        SatisfactionManager.OnSatisfactionChanged += UpdateSatisfaction;
    }

    void OnDisable()
    {
        EconomyManager.OnMoneyChanged -= UpdateCoins;
        EconomyManager.OnGemsChanged -= UpdateGems;
        ShopController.OnShopBuilt -= HandleShopBuilt;
        ShopController.OnShopUpgraded -= HandleShopUpgraded;
        CustomerController.OnCustomerLeft -= HandleCustomerLeft;
        SatisfactionManager.OnSatisfactionChanged -= UpdateSatisfaction;
    }

    void Start()
    {
        LevelData level = LevelManager.Instance.Data;
        txtLevelNumber.text = level.levelNumber.ToString();
        txtLevelName.text = level.levelName;

        _targetCoins = _shownCoins = EconomyManager.Instance.CurrentCoins;
        txtCoins.text = UIAnim.Money(_shownCoins);
        UpdateGems(EconomyManager.Instance.CurrentGems);
        UpdateSatisfaction(SatisfactionManager.Instance.Satisfaction);
        UpdateShopCount();
        UpdateCustomerCount();
        UpdateIncomeRate();
    }

    void Update()
    {
        if (!Mathf.Approximately(_shownCoins, _targetCoins))
        {
            // Count up/down toward the real balance in about a third of a second
            float speed = Mathf.Max(60f, Mathf.Abs(_targetCoins - _shownCoins) * 8f);
            _shownCoins = Mathf.MoveTowards(_shownCoins, _targetCoins, speed * Time.unscaledDeltaTime);
            txtCoins.text = UIAnim.Money(_shownCoins);
        }

        _rateTimer += Time.deltaTime;
        if (_rateTimer < _rateUpdateInterval) return;
        _rateTimer = 0f;
        UpdateIncomeRate();
    }

    private void UpdateIncomeRate() => txtIncomeRate.text = $"+{UIAnim.Money(CalculateIncomePerMin())}/min";

    private float CalculateIncomePerMin()
    {
        float totalPerMin = 0f;
        foreach (var shop in FindObjectsByType<ShopController>(FindObjectsSortMode.None))
        {
            if (!shop.IsBuilt) continue;
            float income = shop.Data.baseIncome * shop.GetCurrentMultiplier() * LevelManager.Instance.GetIncomeMultiplier();
            totalPerMin += income / shop.IncomeInterval * 60f;
        }
        return totalPerMin;
    }

    private void UpdateCoins(float coins) => _targetCoins = coins;
    private void UpdateGems(int gems) => txtGems.text = gems.ToString("N0");
    private void UpdateSatisfaction(float value) => txtSatisfaction.text = $"{value:F0}%";

    private void HandleShopBuilt(ShopController shop)
    {
        _shopCount++;
        UpdateShopCount();
        UpdateIncomeRate();
    }

    private void HandleShopUpgraded(ShopController shop) => UpdateIncomeRate();

    private void HandleCustomerLeft()
    {
        _customerCount = Mathf.Max(0, _customerCount - 1);
        UpdateCustomerCount();
    }

    public void OnCustomerSpawned()
    {
        _customerCount++;
        UpdateCustomerCount();
    }

    private void UpdateShopCount() => txtShopCount.text = $"{_shopCount}/{LevelManager.Instance.Data.maxShops}";
    private void UpdateCustomerCount() => txtCustomerCount.text = _customerCount.ToString();
}

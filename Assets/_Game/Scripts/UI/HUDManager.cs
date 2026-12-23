// Assets/_Game/Scripts/UI/HUDManager.cs
using System.Collections.Generic;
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

    private readonly Queue<(float time, float amount)> _income = new();
    private float _incomeSum;
    private float _rateTimer = 0f;
    private float _rateUpdateInterval = 1f;
    private float _shownCoins, _targetCoins;

    void OnEnable()
    {
        EconomyManager.OnMoneyChanged += UpdateCoins;
        EconomyManager.OnGemsChanged += UpdateGems;
        ShopController.OnShopBuilt += HandleShopBuilt;
        EconomyManager.OnMoneyAdded += HandleIncome;
        SatisfactionManager.OnSatisfactionChanged += UpdateSatisfaction;
    }

    void OnDisable()
    {
        EconomyManager.OnMoneyChanged -= UpdateCoins;
        EconomyManager.OnGemsChanged -= UpdateGems;
        ShopController.OnShopBuilt -= HandleShopBuilt;
        EconomyManager.OnMoneyAdded -= HandleIncome;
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
        UpdateCustomerCount();
    }

    private void UpdateIncomeRate() => txtIncomeRate.text = $"+{UIAnim.Money(CalculateIncomePerMin())}/min";

    private void HandleIncome(float amount)
    {
        _income.Enqueue((Time.time, amount));
        _incomeSum += amount;
    }

    /// Real earnings of the last 30 seconds.
    private float CalculateIncomePerMin()
    {
        while (_income.Count > 0 && Time.time - _income.Peek().time > 30f) _incomeSum -= _income.Dequeue().amount;
        return Mathf.Max(0f, _incomeSum) * 2f;
    }

    private void UpdateCoins(float coins) => _targetCoins = coins;
    private void UpdateGems(int gems) => txtGems.text = gems.ToString("N0");
    private void UpdateSatisfaction(float value)
    {
        txtSatisfaction.text = $"{value:F0}%";
        txtSatisfaction.color = value >= 80f ? new Color(0.48f, 0.94f, 0.67f) : value >= 50f ? Color.white : new Color(1f, 0.5f, 0.5f);
    }

    private void HandleShopBuilt(ShopController shop) => UpdateShopCount();

    private void UpdateShopCount() => txtShopCount.text = $"{ShopController.Built.Count}/{LevelManager.Instance.Data.maxShops}";
    private void UpdateCustomerCount() => txtCustomerCount.text = $"{CustomerController.VisitorCount}/{GateController.Instance.Capacity}";
}

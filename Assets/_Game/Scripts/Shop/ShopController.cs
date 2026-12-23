// Assets/_Game/Scripts/Shop/ShopController.cs
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class ShopController : MonoBehaviour
{
    [SerializeField] private ShopData shopData;

    private bool _isBuilt = false;
    private int _currentTier = 0;
    private float _incomeTimer = 0f;
    private float _incomeInterval = 5f;
    private int _extraCustomerSlots = 0;

    private static int _shopCounter = 0;
    public int ShopID { get; private set; }
    public string DisplayName { get; private set; }
    public int CustomersInside { get; private set; }   // includes customers on their way

    /// Every built shop in the current level.
    public static readonly List<ShopController> Built = new();
    private int _nextSlot;

    /// Shop numbers restart at #1 in every level.
    public static void ResetCounter() => _shopCounter = 0;

    public ShopData Data => shopData;
    public bool IsBuilt => _isBuilt;
    public int CurrentTier => _currentTier;

    public static event Action<ShopController> OnShopBuilt;
    public static event Action<ShopController> OnShopUpgraded;
    public static event Action<ShopController, float> OnIncomeGenerated;

    public float IncomeInterval => _incomeInterval;

    public bool TryReserve(out int slot)
    {
        slot = 0;
        if (!_isBuilt || CustomersInside >= GetMaxCustomers()) return false;
        CustomersInside++;
        slot = _nextSlot++ % 6;
        return true;
    }

    public void Release() => CustomersInside = Mathf.Max(0, CustomersInside - 1);

    /// Standing spots in front of the door: two rows of three.
    public Vector3 GetSlotPoint(int slot) =>
        transform.position + new Vector3((slot % 3 - 1) * 1.2f, 0f, -3.3f - slot / 3 * 0.9f);

    void OnDestroy() => Built.Remove(this);

    void Awake()
    {
        _shopCounter++;
        ShopID = _shopCounter;
        DisplayName = $"Shop #{ShopID}";
    }

    public void Build()
    {
        _isBuilt = true;
        DisplayName = $"{shopData.shopName} #{ShopID}";
        gameObject.name = DisplayName;
        Built.Add(this);
        StartCoroutine(PopIn());
        OnShopBuilt?.Invoke(this);
        // Debug.Log($"[ShopController] Built: {DisplayName}");
    }

    void Update()
    {
        if (!_isBuilt) return;
        _incomeTimer += Time.deltaTime;
        if (_incomeTimer < _incomeInterval) return;
        _incomeTimer = 0f;
        GenerateIncome();
    }

    void GenerateIncome()
    {
        float multiplier = GetCurrentMultiplier();
        float income = shopData.baseIncome * multiplier;
        if (LevelManager.Instance != null)
            income *= LevelManager.Instance.GetIncomeMultiplier();
        EconomyManager.Instance.AddMoney(income);
        OnIncomeGenerated?.Invoke(this, income);
    }

    public bool CanUpgrade()
    {
        if (shopData.upgradeTiers == null) return false;
        return _currentTier < shopData.upgradeTiers.Length - 1;
    }

    public float GetUpgradeCost()
    {
        if (!CanUpgrade()) return 0f;
        return shopData.upgradeTiers[_currentTier + 1].upgradeCost;
    }

    public bool Upgrade()
    {
        if (!CanUpgrade()) return false;
        float cost = GetUpgradeCost();
        if (!EconomyManager.Instance.SpendMoney(cost)) return false;
        return UpgradeFree();
    }

    /// Raises the tier without spending coins (used by the gem upgrade).
    public bool UpgradeFree()
    {
        if (!CanUpgrade()) return false;
        _currentTier++;
        StartCoroutine(PopIn());
        OnShopUpgraded?.Invoke(this);
        return true;
    }

    private IEnumerator PopIn()
    {
        const float duration = 0.35f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.localScale = Vector3.one * UIAnim.EaseOutBack(0.6f, 1f, t);
            yield return null;
        }
        transform.localScale = Vector3.one;
    }

    public float GetCurrentMultiplier()
    {
        if (shopData.upgradeTiers == null || shopData.upgradeTiers.Length == 0) return 1f;
        return shopData.upgradeTiers[_currentTier].incomeMultiplier;
    }

    public string GetTierName()
    {
        if (shopData.upgradeTiers == null || shopData.upgradeTiers.Length == 0) return "Tier 1";
        return shopData.upgradeTiers[_currentTier].tierName;
    }

    public void SetIncomeInterval(float interval) => _incomeInterval = Mathf.Max(0.5f, interval);
    public void AddTemporaryCustomerSlots(int count) => _extraCustomerSlots += count;
    public void RemoveTemporaryCustomerSlots(int count) => _extraCustomerSlots = Mathf.Max(0, _extraCustomerSlots - count);
    public int GetMaxCustomers() => shopData.upgradeTiers[_currentTier].maxCustomers + _extraCustomerSlots;
}

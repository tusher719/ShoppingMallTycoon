// Assets/_Game/Scripts/Economy/GemManager.cs
using UnityEngine;
using System;
using System.Collections;

public class GemManager : MonoBehaviour
{
    public static GemManager Instance { get; private set; }

    // Gem costs
    public const int COST_INSTANT_UPGRADE = 20;
    public const int COST_SPEED_BOOST = 10;
    public const int COST_EXTRA_CUSTOMERS = 15;

    // Speed boost
    public static event Action<float> OnSpeedBoostActivated; // duration
    public static event Action OnSpeedBoostEnded;
    public static event Action<int> OnGemEarned;             // amount earned (for popup)

    private bool _speedBoostActive = false;
    private int _totalCustomersServed = 0;
    private bool _milestone5Done = false;
    private bool _milestone10Done = false;
    private bool _firstUpgradeDone = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void OnEnable()
    {
        ShopController.OnShopBuilt += HandleShopBuilt;
        ShopController.OnShopUpgraded += HandleShopUpgraded;
        CustomerController.OnCustomerServed += HandleCustomerServed;
        LevelManager.OnLevelComplete += HandleLevelComplete;
    }

    void OnDisable()
    {
        ShopController.OnShopBuilt -= HandleShopBuilt;
        ShopController.OnShopUpgraded -= HandleShopUpgraded;
        CustomerController.OnCustomerServed -= HandleCustomerServed;
        LevelManager.OnLevelComplete -= HandleLevelComplete;
    }

    // ── Milestone handlers ──────────────────────────────────────

    private bool _firstShopDone = false;
    private void HandleShopBuilt(ShopController shop)
    {
        if (_firstShopDone) return;
        _firstShopDone = true;
        EarnMilestone("shop", 5, "First Shop!");
    }

    private void HandleShopUpgraded(ShopController shop)
    {
        if (_firstUpgradeDone) return;
        _firstUpgradeDone = true;
        EarnMilestone("upgrade", 5, "First Upgrade!");
    }

    private void HandleCustomerServed()
    {
        _totalCustomersServed++;

        if (!_milestone5Done && _totalCustomersServed >= 5)
        {
            _milestone5Done = true;
            EarnMilestone("cust5", 3, "5 Customers!");
        }
        if (!_milestone10Done && _totalCustomersServed >= 10)
        {
            _milestone10Done = true;
            EarnMilestone("cust10", 5, "10 Customers!");
        }
    }

    public int LastLevelReward { get; private set; }

    public static int GetLevelReward(int stars) => stars switch { >= 3 => 25, 2 => 15, 1 => 10, _ => 0 };

    private void HandleLevelComplete(int stars)
    {
        int index = LevelManager.Instance.CurrentLevelIndex;
        // Replays only pay for stars that were not earned before
        int reward = GetLevelReward(stars) - GetLevelReward(LevelCatalog.GetStars(index));
        LastLevelReward = Mathf.Max(0, reward);
        if (LastLevelReward > 0) EarnGems(LastLevelReward, $"{stars} Star Complete!");
    }

    // Gems are saved, so each milestone pays once per level (no farming by restarting)
    private void EarnMilestone(string id, int amount, string reason)
    {
        string key = $"save_gem_{LevelManager.Instance.CurrentLevelIndex}_{id}";
        if (PlayerPrefs.GetInt(key, 0) == 1) return;
        PlayerPrefs.SetInt(key, 1);
        EarnGems(amount, reason);
    }

    private void EarnGems(int amount, string reason)
    {
        EconomyManager.Instance.AddGems(amount);
        OnGemEarned?.Invoke(amount);
        // Debug.Log($"[GemManager] +{amount} gems — {reason}");
    }

    // ── Spend actions ───────────────────────────────────────────

    /// Instant upgrade — coin cost skip, gem cost pay
    public bool UseInstantUpgrade(ShopController shop)
    {
        if (shop == null || !shop.CanUpgrade()) return false;
        if (!EconomyManager.Instance.SpendGems(COST_INSTANT_UPGRADE)) return false;

        return shop.UpgradeFree();
    }

    /// 2× income speed for duration seconds
    public bool UseSpeedBoost(float duration = 30f)
    {
        if (_speedBoostActive) return false;
        if (!EconomyManager.Instance.SpendGems(COST_SPEED_BOOST)) return false;

        StartCoroutine(SpeedBoostRoutine(duration));
        return true;
    }

    private IEnumerator SpeedBoostRoutine(float duration)
    {
        _speedBoostActive = true;
        OnSpeedBoostActivated?.Invoke(duration);

        // Tell all shops to double their income interval
        ShopController[] shops = FindObjectsByType<ShopController>(FindObjectsSortMode.None);
        foreach (var s in shops)
            if (s.IsBuilt) s.SetIncomeInterval(2.5f); // half of normal 5s

        yield return new WaitForSeconds(duration);

        foreach (var s in FindObjectsByType<ShopController>(FindObjectsSortMode.None))
            if (s.IsBuilt) s.SetIncomeInterval(5f);

        _speedBoostActive = false;
        OnSpeedBoostEnded?.Invoke();
    }

    /// Extra customers — temporarily increase max for all shops
    public bool UseExtraCustomers(float duration = 60f)
    {
        if (!EconomyManager.Instance.SpendGems(COST_EXTRA_CUSTOMERS)) return false;
        StartCoroutine(ExtraCustomersRoutine(duration));
        return true;
    }

    private IEnumerator ExtraCustomersRoutine(float duration)
    {
        ShopController[] shops = FindObjectsByType<ShopController>(FindObjectsSortMode.None);
        foreach (var s in shops)
            if (s.IsBuilt) s.AddTemporaryCustomerSlots(2);

        yield return new WaitForSeconds(duration);

        foreach (var s in FindObjectsByType<ShopController>(FindObjectsSortMode.None))
            if (s.IsBuilt) s.RemoveTemporaryCustomerSlots(2);
    }

    public bool IsSpeedBoostActive => _speedBoostActive;
}

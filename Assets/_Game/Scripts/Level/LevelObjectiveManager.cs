// Assets/_Game/Scripts/Level/LevelObjectiveManager.cs
using System;
using System.Linq;
using UnityEngine;

/// Runs the level's missions one after the other. Claiming the last one completes the level.
[DefaultExecutionOrder(-50)]
public class LevelObjectiveManager : MonoBehaviour
{
    public static LevelObjectiveManager Instance { get; private set; }

    public static event Action OnMissionClaimed;
    public static event Action OnAllObjectivesComplete;

    public Mission[] Missions => LevelManager.Instance.Data.missions;
    public int Index { get; private set; }
    public int CustomersServed { get; private set; }
    public float MoneyEarned { get; private set; }
    public bool IsComplete => Index >= Missions.Length;
    public Mission Current => IsComplete ? null : Missions[Index];

    /// The more famous the mall, the better the shops visitors expect.
    public int ExpectedShopLevel => Mathf.Min(18, 1 + CustomersServed / Mathf.Max(1, LevelManager.Instance.Data.servedPerExpectation));

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void OnEnable()
    {
        CustomerController.OnCustomerServed += HandleCustomerServed;
        EconomyManager.OnMoneyAdded += HandleMoneyAdded;
    }

    void OnDisable()
    {
        CustomerController.OnCustomerServed -= HandleCustomerServed;
        EconomyManager.OnMoneyAdded -= HandleMoneyAdded;
    }

    private void HandleCustomerServed() => CustomersServed++;
    private void HandleMoneyAdded(float amount) => MoneyEarned += amount;

    public void Restore(int index, int served, float earned)
    {
        Index = Mathf.Clamp(index, 0, Missions.Length - 1);
        CustomersServed = served;
        MoneyEarned = earned;
    }

    /// Current value and goal of a mission.
    public void Progress(Mission m, out float now, out float goal)
    {
        goal = m.target;
        var shops = ShopController.Built;
        switch (m.type)
        {
            case MissionType.BuildShops: now = shops.Count; break;
            case MissionType.ServeCustomers: now = CustomersServed; break;
            case MissionType.EarnMoney: now = MoneyEarned; break;
            case MissionType.GateLevel: now = GateController.Instance.Level; break;
            case MissionType.Happiness: now = Mathf.Floor(SatisfactionManager.Instance.Satisfaction); break;
            default:
                // Several shops: count the levels of the best ones, so every upgrade moves the bar
                goal = m.target * m.shops;
                now = shops.OrderByDescending(s => s.Level).Take(m.shops).Sum(s => Mathf.Min(s.Level, m.target));
                break;
        }
        now = Mathf.Min(now, goal);
    }

    public bool CanClaim
    {
        get
        {
            if (IsComplete) return false;
            Progress(Current, out float now, out float goal);
            return now >= goal;
        }
    }

    public bool Claim()
    {
        if (!CanClaim) return false;
        Mission done = Current;
        Index++;
        EconomyManager.Instance.AddMoney(done.rewardCoins);
        GemManager.Instance.Reward(done.rewardGems);
        OnMissionClaimed?.Invoke();
        if (IsComplete) OnAllObjectivesComplete?.Invoke();
        return true;
    }
}

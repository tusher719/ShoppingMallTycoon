// Assets/_Game/Scripts/Level/LevelObjectiveManager.cs
using System;
using System.Linq;
using UnityEngine;

/// Runs the level's missions, two at a time. Claiming the last one completes the level.
[DefaultExecutionOrder(-50)]
public class LevelObjectiveManager : MonoBehaviour
{
    public static LevelObjectiveManager Instance { get; private set; }

    public static event Action OnMissionClaimed;
    public static event Action OnAllObjectivesComplete;

    public Mission[] Missions => LevelManager.Instance.Data.missions;
    public int ClaimedMask { get; private set; }        // bit i = mission i is claimed
    public int DoneCount { get; private set; }
    public int CustomersServed { get; private set; }
    public float MoneyEarned { get; private set; }
    public bool IsComplete => DoneCount >= Missions.Length;
    public bool IsClaimed(int i) => (ClaimedMask & 1 << i) != 0;

    public const int AT_ONCE = 2;

    /// The first missions that are not claimed yet, -1 when there is none left for the slot.
    public int ActiveMission(int slot)
    {
        for (int i = 0; i < Missions.Length; i++)
            if (!IsClaimed(i) && slot-- == 0) return i;
        return -1;
    }

    public bool IsActive(int i) => i >= 0 && (ActiveMission(0) == i || ActiveMission(1) == i);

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

    public void Restore(int claimedMask, int served, float earned)
    {
        ClaimedMask = claimedMask;
        DoneCount = 0;
        for (int i = 0; i < Missions.Length; i++) if (IsClaimed(i)) DoneCount++;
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

    public bool CanClaim(int i)
    {
        if (!IsActive(i)) return false;
        Progress(Missions[i], out float now, out float goal);
        return now >= goal;
    }

    public bool AnyClaim => CanClaim(ActiveMission(0)) || CanClaim(ActiveMission(1));

    public bool Claim(int i)
    {
        if (!CanClaim(i)) return false;
        Mission done = Missions[i];
        ClaimedMask |= 1 << i;
        DoneCount++;
        EconomyManager.Instance.AddMoney(done.rewardCoins);
        GemManager.Instance.Reward(done.rewardGems);
        OnMissionClaimed?.Invoke();
        if (IsComplete) OnAllObjectivesComplete?.Invoke();
        return true;
    }
}

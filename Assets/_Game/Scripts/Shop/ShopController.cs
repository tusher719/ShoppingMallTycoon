// Assets/_Game/Scripts/Shop/ShopController.cs
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// One shop. It earns only when customers buy something, and serves a limited number at once.
public class ShopController : MonoBehaviour, IUpgradeTarget
{
    [SerializeField] private ShopData shopData;

    private readonly bool[] _counterTaken = new bool[9];
    private readonly bool[] _seatTaken = new bool[4];
    private readonly List<CustomerController> _queue = new();   // people on chairs, first come first served
    private ShopLook _look;
    private int _extraCounters;
    private RateMeter _earnings;

    /// Every built shop in the current level.
    public static readonly List<ShopController> Built = new();
    public static float IncomeBoost = 1f;       // gem boost

    public static event Action<ShopController> OnShopBuilt;
    public static event Action<ShopController> OnShopUpgraded;
    public static event Action<ShopController, float> OnSale;

    public ShopData Data => shopData;
    public string DisplayName { get; private set; }
    public bool IsBuilt { get; private set; }
    public int Level { get; private set; } = 1;

    void Awake() => _look = GetComponent<ShopLook>();
    void OnDestroy() => Built.Remove(this);

    public static int CountOf(ShopData data) => Built.Count(s => s.shopData == data);

    public void Build(int level = 1)
    {
        IsBuilt = true;
        _earnings = new RateMeter();
        Level = Mathf.Clamp(level, 1, ShopData.MAX_LEVEL);
        DisplayName = shopData.NameFor(CountOf(shopData));
        gameObject.name = DisplayName;
        _look.SetName(DisplayName);
        _look.Show(Level);
        Built.Add(this);
        StartCoroutine(PopIn());
        OnShopBuilt?.Invoke(this);
    }

    // ── Counters and waiting chairs ──────────────────────────

    public int Waiting => _queue.Count;
    public int Counters => ShopData.Counters(Level) + _extraCounters;
    public void AddTemporaryCustomerSlots(int count) => _extraCounters += count;
    public void RemoveTemporaryCustomerSlots(int count) => _extraCounters = Mathf.Max(0, _extraCounters - count);

    /// People on the chairs go before anyone who just walks by.
    public bool TryReserveCounter(CustomerController who, out int counter)
    {
        counter = 0;
        if (_queue.Count > 0 && _queue[0] != who) return false;
        for (; counter < Mathf.Min(Counters, _counterTaken.Length); counter++)
        {
            if (_counterTaken[counter]) continue;
            _counterTaken[counter] = true;
            return true;
        }
        return false;
    }

    public bool TryReserveSeat(CustomerController who, out int seat)
    {
        for (seat = 0; seat < ShopData.Seats(Level); seat++)
        {
            if (_seatTaken[seat]) continue;
            _seatTaken[seat] = true;
            _queue.Add(who);
            return true;
        }
        return false;
    }

    public void LeaveCounter(int counter) => _counterTaken[counter] = false;
    public void LeaveSeat(CustomerController who, int seat) { _seatTaken[seat] = false; _queue.Remove(who); }

    /// Standing spots in front of the door: rows of three.
    public Vector3 CounterPoint(int counter) =>
        transform.position + new Vector3((counter % 3 - 1) * 1.2f, 0f, -3.3f - counter / 3 * 0.9f);
    public Vector3 ChairPoint(int seat) => _look.ChairPoint(seat);

    // ── Money ────────────────────────────────────────────────

    private static float MallFactor => LevelManager.Instance.GetIncomeMultiplier();
    public float ServiceTime => shopData.ServiceTimeAt(Level);
    public float SalePrice => shopData.IncomeAt(Level) * MallFactor * IncomeBoost;

    public float Sell(float factor)
    {
        float amount = SalePrice * factor;
        EconomyManager.Instance.AddMoney(amount);
        _earnings.Add(amount);
        OnSale?.Invoke(this, amount);
        return amount;
    }

    // ── Upgrades ─────────────────────────────────────────────

    public string Title => DisplayName;
    public Sprite Icon => shopData.shopIcon;
    public int MaxLevel => ShopData.MAX_LEVEL;
    public int NextMilestone => ShopData.NextMilestone(Level);
    public float UpgradeCost => shopData.UpgradeCost(Level);
    public Vector3 Focus => transform.position;
    public Stat[] StatsAt(int level) => new[]
    {
        new Stat("Per customer", shopData.IncomeAt(level) * MallFactor, Stat.Kind.Money),
        new Stat("Time each", shopData.ServiceTimeAt(level), Stat.Kind.Seconds),
        new Stat("At once", ShopData.Counters(level), Stat.Kind.Count),
        new Stat("Chairs", ShopData.Seats(level), Stat.Kind.Count)
    };
    public float EarningPerMinute => _earnings?.PerMinute ?? 0f;
    public float MaxPerMinuteAt(int level) => shopData.IncomeAt(level) * MallFactor * ShopData.Counters(level) * 60f / shopData.ServiceTimeAt(level);
    public string MilestoneHint => ShopData.Stage(Level) switch
    {
        0 => "Garden front, +1 customer",
        1 => "Second floor, +1 customer, +1 chair",
        2 => "Golden trim, +1 customer",
        3 => "Star tower, +1 customer, +1 chair",
        _ => "Best shop in town!"
    };

    public bool Upgrade()
    {
        if (Level >= MaxLevel || !EconomyManager.Instance.SpendMoney(UpgradeCost)) return false;
        UpgradeTo(Level + 1);
        return true;
    }

    public void UpgradeTo(int level)
    {
        Level = Mathf.Min(level, MaxLevel);
        _look.Show(Level);
        StopAllCoroutines();
        StartCoroutine(PopIn());
        OnShopUpgraded?.Invoke(this);
    }

    private IEnumerator PopIn()
    {
        const float duration = 0.35f;
        float from = IsBuilt && Level > 1 ? 0.88f : 0.6f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.localScale = Vector3.one * UIAnim.EaseOutBack(from, 1f, t);
            yield return null;
        }
        transform.localScale = Vector3.one;
    }
}

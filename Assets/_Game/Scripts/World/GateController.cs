// Assets/_Game/Scripts/World/GateController.cs
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// The mall entrance: visitors stand in line, get their ticket checked and walk in.
/// Upgrades raise the visitor limit, check faster and open more lanes.
public class GateController : MonoBehaviour, IUpgradeTarget
{
    public static GateController Instance { get; private set; }

    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject[] stages;   // levels 5 and 10
    [SerializeField] private GameObject[] laneModels;
    [SerializeField] private TextMeshPro counterText;
    [Tooltip("Seconds for one ticket at level 1")]
    [SerializeField] private float checkTime = 6f;
    [SerializeField] private float checkTimePerLevel = 0.9f;

    public const float LANE_Z = -2.6f;
    public static readonly float[] LANE_X = { -1.2f, -2.6f, 0.2f, -4f };    // the right side stays free for people going home
    private const int ROWS = 4;
    private const float SPACING = 1.1f;

    public static event Action<Vector3, float> OnTicketSold;
    public static event Action OnGateUpgraded;

    private readonly CustomerController[] _lanes = new CustomerController[LANE_X.Length];
    private readonly List<CustomerController> _line = new();
    private LevelData _data;
    private RateMeter _earnings;
    private float _timer;

    public int Level { get; private set; } = 1;
    public int MaxLevel => 10;
    public int Capacity => CapacityFor(Level);
    public int Waiting => _line.Count;
    public float CheckTime => CheckTimeFor(Level);

    void Awake()
    {
        Instance = this;
        _data = LevelManager.Instance.Data;
        _earnings = new RateMeter();
        ShowStages();
    }

    void Update()
    {
        for (int i = 0; i < LanesFor(Level) && _line.Count > 0; i++)
        {
            if (_lanes[i] != null) continue;
            _lanes[i] = _line[0];
            _line.RemoveAt(0);
            _lanes[i].CallToGate(LanePoint(i));
        }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;
        _timer = 0.3f;
        counterText.text = $"{CustomerController.VisitorCount}/{Capacity}";
    }

    // ── The line ─────────────────────────────────────────────

    public Vector3 ArrivalPoint => At(-1f, -7.2f);
    public Vector3 ExitPoint => At(3.2f, -3.5f);

    /// VIPs do not stand in line.
    public void Join(CustomerController visitor)
    {
        if (visitor.IsVip) _line.Insert(0, visitor);
        else _line.Add(visitor);
    }

    public void Leave(CustomerController visitor)
    {
        _line.Remove(visitor);
        int lane = Array.IndexOf(_lanes, visitor);
        if (lane >= 0) _lanes[lane] = null;
    }

    /// Rows behind the open lanes; a long line continues along the sidewalk.
    public Vector3 SpotOf(CustomerController visitor)
    {
        int i = _line.IndexOf(visitor), lanes = LanesFor(Level);
        int row = i / lanes;
        return row < ROWS ? At(LANE_X[i % lanes], LANE_Z - SPACING * (row + 1)) : At(-5f - SPACING * (i - ROWS * lanes), -8.6f);
    }

    private Vector3 LanePoint(int lane) => At(LANE_X[lane], LANE_Z);
    private Vector3 At(float x, float z) => transform.position + new Vector3(x, 0f, z);

    public void SellTicket(CustomerController visitor)
    {
        float price = TicketFor(Level) * (visitor.IsVip ? 5f : 1f);
        EconomyManager.Instance.AddMoney(price);
        _earnings.Add(price);
        AudioManager.Instance?.PlaySFX("sfx_coin", 0.8f, 0.35f);
        OnTicketSold?.Invoke(visitor.transform.position, price);
    }

    // ── Values per level ─────────────────────────────────────

    private int CapacityFor(int level) => Mathf.RoundToInt(Mathf.Lerp(_data.gateStartCapacity, _data.maxCustomers, (level - 1) / (MaxLevel - 1f)));
    private float TicketFor(int level) => _data.ticketPrice * (1f + 0.6f * (level - 1));
    private float CheckTimeFor(int level) => checkTime * Mathf.Pow(checkTimePerLevel, level - 1);
    private static int LanesFor(int level) => level >= 10 ? 4 : level >= 5 ? 3 : level >= 3 ? 2 : 1;

    public string Title => "Mall Gate";
    public Sprite Icon => icon;
    public int NextMilestone => Level < 5 ? 5 : 10;
    public float UpgradeCost => Mathf.Round(_data.gateUpgradeCost * Mathf.Pow(1.6f, Level - 1) / 10f) * 10f;
    public Vector3 Focus => transform.position;
    public string MilestoneHint => Level < 5 ? "Flags, 3 entry lanes" : Level < 10 ? "Golden star gate, 4 entry lanes" : "The grandest gate!";

    public Stat[] StatsAt(int level) => new[]
    {
        new Stat("Ticket", TicketFor(level), Stat.Kind.Money),
        new Stat("Entry time", CheckTimeFor(level), Stat.Kind.Seconds),
        new Stat("Entry lanes", LanesFor(level), Stat.Kind.Count),
        new Stat("Visitor limit", CapacityFor(level), Stat.Kind.Count)
    };
    public float EarningPerMinute => _earnings.PerMinute;
    public float MaxPerMinuteAt(int level) => TicketFor(level) * LanesFor(level) * 60f / CheckTimeFor(level);

    public bool Upgrade()
    {
        if (Level >= MaxLevel || !EconomyManager.Instance.SpendMoney(UpgradeCost)) return false;
        UpgradeTo(Level + 1);
        return true;
    }

    public void UpgradeTo(int level) { Restore(level); OnGateUpgraded?.Invoke(); }

    public void Restore(int level)
    {
        Level = Mathf.Clamp(level, 1, MaxLevel);
        ShowStages();
    }

    private void ShowStages()
    {
        for (int i = 0; i < stages.Length; i++) stages[i].SetActive(Level >= (i + 1) * 5);
        for (int i = 0; i < laneModels.Length; i++) laneModels[i].SetActive(i < LanesFor(Level));
    }
}

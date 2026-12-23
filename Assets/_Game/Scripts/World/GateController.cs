// Assets/_Game/Scripts/World/GateController.cs
using System;
using TMPro;
using UnityEngine;

/// The mall entrance: sells tickets and limits how many visitors fit in the mall.
public class GateController : MonoBehaviour, IUpgradeTarget
{
    public static GateController Instance { get; private set; }

    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject[] stages;   // levels 5 and 10
    [SerializeField] private TextMeshPro counterText;

    public static event Action<Vector3, float> OnTicketSold;
    public static event Action OnGateUpgraded;

    private LevelData _data;
    private float _timer;

    public int Level { get; private set; } = 1;
    public int MaxLevel => 10;
    public int Capacity => CapacityFor(Level);
    public bool IsFull => CustomerController.VisitorCount >= Capacity;

    void Awake()
    {
        Instance = this;
        _data = LevelManager.Instance.Data;
        ShowStages();
    }

    void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;
        _timer = 0.3f;
        counterText.text = $"{CustomerController.VisitorCount}/{Capacity}";
    }

    public void SellTicket(CustomerController visitor)
    {
        float price = TicketFor(Level) * (visitor.IsVip ? 5f : 1f);
        EconomyManager.Instance.AddMoney(price);
        AudioManager.Instance?.PlaySFX("sfx_coin", 0.8f, 0.35f);
        OnTicketSold?.Invoke(visitor.transform.position, price);
    }

    private int CapacityFor(int level) => Mathf.RoundToInt(Mathf.Lerp(_data.gateStartCapacity, _data.maxCustomers, (level - 1) / (MaxLevel - 1f)));
    private float TicketFor(int level) => _data.ticketPrice * (1f + 0.6f * (level - 1));

    public string Title => "Mall Gate";
    public Sprite Icon => icon;
    public int NextMilestone => Level < 5 ? 5 : 10;
    public float UpgradeCost => Mathf.Round(_data.gateUpgradeCost * Mathf.Pow(1.6f, Level - 1) / 10f) * 10f;
    public Vector3 Focus => transform.position;
    public string IncomeLabel => "Ticket price";
    public string CapacityLabel => "Visitor limit";
    public string IncomeAt(int level) => $"${UIAnim.Money(TicketFor(level))}";
    public string CapacityAt(int level) => CapacityFor(level).ToString();
    public string MilestoneHint => Level < 5 ? "Flags on the gate" : Level < 10 ? "Golden star gate" : "The grandest gate!";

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
    }
}

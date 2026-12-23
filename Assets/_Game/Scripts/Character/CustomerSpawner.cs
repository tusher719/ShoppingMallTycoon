// Assets/_Game/Scripts/Character/CustomerSpawner.cs
using UnityEngine;

/// Brings visitors one by one, as many as the shops attract and the gate allows.
/// They walk in along the sidewalk or get out of a car; rush hour brings a bus.
public class CustomerSpawner : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField, Range(0f, 1f)] private float openingShare = 0.6f;   // already inside when a saved level continues
    [SerializeField, Range(0f, 1f)] private float carShare = 0.5f;
    [SerializeField, Range(0f, 1f)] private float vipChance = 0.08f;

    /// Extra visitors during rush hour.
    public static int BonusCustomers;

    private float _spawnTimer;
    private int _incoming;      // still sitting in a car
    private int _sinceVip;
    private bool _busSent;

    /// How many people want to be here: grows with every shop and every upgrade, and with happiness.
    public static float Demand
    {
        get
        {
            float sum = 0f;
            foreach (var s in ShopController.Built) sum += 2.4f + 0.2f * (s.Level - 1) + 0.4f * ShopData.Stage(s.Level);
            return sum * SatisfactionManager.Instance.Appeal;
        }
    }

    void Start()
    {
        BonusCustomers = 0;
        spawnInterval = LevelManager.Instance.Data.spawnInterval;
        _spawnTimer = spawnInterval - 1f;
        // A continued level opens with visitors in it, a new mall is empty
        int inside = Mathf.Min(Mathf.RoundToInt(Demand * openingShare), GateController.Instance.Capacity);
        for (int i = 0; i < inside; i++) Spawn(StreetNetwork.Instance.RandomPointNear(Vector3.zero, 20f), false, false, true);
    }

    void Update()
    {
        // The gate never lets in more than its limit, not even during rush hour
        int wanted = Mathf.Min(Mathf.RoundToInt(Demand) + BonusCustomers, GateController.Instance.Capacity);
        int room = wanted - CustomerController.VisitorCount - _incoming;
        if (BonusCustomers == 0) _busSent = false;
        else if (!_busSent && room > 0)
        {
            _busSent = true;
            Bring(room, false, true);
            return;
        }

        _spawnTimer += Time.deltaTime;
        if (room <= 0 || _spawnTimer < spawnInterval / SatisfactionManager.Instance.Appeal) return;
        _spawnTimer = 0f;

        // Guarantees a VIP at least every 15 visitors
        bool vip = ShopController.Built.Count > 1 && (Random.value < vipChance || _sinceVip >= 14);
        if (vip) Bring(1, true, false);
        else if (Random.value < carShare) Bring(Mathf.Min(room, Random.Range(1, 3)), false, false);
        else Spawn(StreetNetwork.Instance.RandomSidewalkEnd(), false, false);
    }

    private void Bring(int count, bool vip, bool bus)
    {
        _incoming += count;
        RideManager.Instance.BringVisitors(count, vip, bus, curb =>
        {
            _incoming--;
            Spawn(curb, vip, true);
        });
    }

    private void Spawn(Vector3 pos, bool vip, bool fromCar, bool hasTicket = false)
    {
        if (UnityEngine.AI.NavMesh.SamplePosition(pos, out var hit, 4f, UnityEngine.AI.NavMesh.AllAreas)) pos = hit.position;
        _sinceVip = vip ? 0 : _sinceVip + 1;
        GameObject go = Instantiate(customerPrefab, pos, Quaternion.Euler(0f, Random.Range(-60f, 60f), 0f));
        go.GetComponent<CustomerController>().Begin(vip, fromCar, hasTicket);
    }
}

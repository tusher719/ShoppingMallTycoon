// Assets/_Game/Scripts/Character/CustomerSpawner.cs
using UnityEngine;

/// Keeps the mall filled with LevelData.maxCustomers visitors.
/// They walk in along the sidewalk or get out of a car; rush hour brings a bus.
public class CustomerSpawner : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxCustomers = 10;
    [SerializeField, Range(0f, 1f)] private float openingShare = 0.6f;   // already inside when the level starts
    [SerializeField, Range(0f, 1f)] private float carShare = 0.5f;
    [SerializeField, Range(0f, 1f)] private float vipChance = 0.08f;

    /// Extra visitors during rush hour.
    public static int BonusCustomers;

    private float _spawnTimer;
    private int _incoming;      // still sitting in a car
    private int _sinceVip;
    private bool _busSent;
    private HUDManager _hud;

    void Start()
    {
        BonusCustomers = 0;
        _hud = FindFirstObjectByType<HUDManager>();
        LevelData level = LevelManager.Instance != null ? LevelManager.Instance.Data : null;
        if (level != null)
        {
            spawnInterval = level.spawnInterval;
            maxCustomers = level.maxCustomers;
        }
        int inside = Mathf.RoundToInt(maxCustomers * openingShare);
        for (int i = 0; i < inside; i++) Spawn(StreetNetwork.Instance.RandomPointNear(Vector3.zero, 20f), false, false);
        _spawnTimer = spawnInterval;
    }

    void Update()
    {
        int room = maxCustomers + BonusCustomers - CustomerController.VisitorCount - _incoming;
        if (BonusCustomers == 0) _busSent = false;
        else if (!_busSent && room > 0)
        {
            _busSent = true;
            Bring(room, false, true);
            return;
        }

        _spawnTimer += Time.deltaTime;
        if (room <= 0 || _spawnTimer < spawnInterval) return;
        _spawnTimer = 0f;

        // Guarantees a VIP at least every 15 visitors
        bool vip = ShopController.Built.Count > 0 && (Random.value < vipChance || _sinceVip >= 14);
        if (vip) Bring(1, true, false);
        else if (Random.value < carShare) Bring(Mathf.Min(room, Random.Range(1, 4)), false, false);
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

    private void Spawn(Vector3 pos, bool vip, bool fromCar)
    {
        if (UnityEngine.AI.NavMesh.SamplePosition(pos, out var hit, 4f, UnityEngine.AI.NavMesh.AllAreas)) pos = hit.position;
        _sinceVip = vip ? 0 : _sinceVip + 1;
        GameObject go = Instantiate(customerPrefab, pos, Quaternion.Euler(0f, Random.Range(-60f, 60f), 0f));
        go.GetComponent<CustomerController>().Begin(vip, fromCar);
        if (_hud != null) _hud.OnCustomerSpawned();
    }
}

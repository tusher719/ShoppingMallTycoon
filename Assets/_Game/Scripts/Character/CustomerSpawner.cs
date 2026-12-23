// Assets/_Game/Scripts/Character/CustomerSpawner.cs
using UnityEngine;

/// Keeps the mall filled with LevelData.maxCustomers visitors.
public class CustomerSpawner : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxCustomers = 10;
    [SerializeField] private float openingInterval = 0.35f;   // fast fill when the level starts
    [SerializeField, Range(0f, 1f)] private float vipChance = 0.08f;

    /// Extra visitors during rush hour.
    public static int BonusCustomers;

    private float _spawnTimer;
    private bool _openingDone;
    private int _sinceVip;
    private HUDManager _hud;

    void Start()
    {
        BonusCustomers = 0;
        _hud = FindFirstObjectByType<HUDManager>();
        LevelData level = LevelManager.Instance != null ? LevelManager.Instance.Data : null;
        if (level == null) return;
        spawnInterval = level.spawnInterval;
        maxCustomers = level.maxCustomers;
    }

    void Update()
    {
        if (CustomerController.Active.Count >= maxCustomers + BonusCustomers)
        {
            _openingDone = true;
            return;
        }

        _spawnTimer += Time.deltaTime;
        bool fast = !_openingDone || BonusCustomers > 0;
        if (_spawnTimer < (fast ? openingInterval : spawnInterval)) return;
        _spawnTimer = 0f;
        SpawnCustomer();
    }

    private void SpawnCustomer()
    {
        // Until the first fill is done, people also appear on the plaza so the mall opens busy
        bool inside = !_openingDone && CustomerController.Active.Count % 2 == 0;
        Vector3 pos = inside
            ? new Vector3(Random.Range(-8f, 8f), 0f, Random.Range(-16f, -5f))
            : spawnPoint.position + new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(-1f, 1f));
        if (UnityEngine.AI.NavMesh.SamplePosition(pos, out var hit, 4f, UnityEngine.AI.NavMesh.AllAreas)) pos = hit.position;

        // Guarantees a VIP at least every 15 visitors
        bool vip = ShopController.Built.Count > 0 && (Random.value < vipChance || _sinceVip >= 14);
        _sinceVip = vip ? 0 : _sinceVip + 1;

        GameObject go = Instantiate(customerPrefab, pos, Quaternion.identity);
        go.GetComponent<CustomerController>().Begin(spawnPoint.position, vip);
        if (_hud != null) _hud.OnCustomerSpawned();
    }
}

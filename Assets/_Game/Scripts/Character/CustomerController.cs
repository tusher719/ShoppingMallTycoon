// Assets/_Game/Scripts/Character/CustomerController.cs
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class CustomerController : CharacterBase
{
    public enum CustomerState { Strolling, Walking, Shopping, Paying, Leaving }
    public enum Emote { Happy, Angry, Vip }

    [Header("Settings")]
    public float shoppingDuration = 4f;
    public float payingDuration = 1f;
    [SerializeField] private float patience = 35f;      // seconds without finding a free shop
    [SerializeField] private float vipMultiplier = 5f;
    [SerializeField] private GameObject crown;

    public static readonly List<CustomerController> Active = new();
    public static float SpeedMultiplier = 1f;           // raised during rush hour

    public static event Action OnCustomerServed;
    public static event Action OnCustomerWaiting;       // gave up without finding a free shop
    public static event Action OnCustomerLeft;
    public static event Action<CustomerController, float> OnPaid;
    public static event Action<Transform, Emote> OnEmote;

    public bool IsVip { get; private set; }

    private CustomerState _state;
    private ShopController _shop;
    private Vector3 _exit;
    private float _timer, _patienceLeft, _baseSpeed;
    private int _visitsLeft;
    private bool _paused;

    public void Begin(Vector3 exitPoint, bool vip)
    {
        _exit = exitPoint;
        IsVip = vip;
        if (crown != null) crown.SetActive(vip);
        _visitsLeft = Random.Range(1, 4);
        Initialize();
        if (vip) OnEmote?.Invoke(transform, Emote.Vip);
    }

    public override void Initialize()
    {
        _baseSpeed = agent.speed * Random.Range(0.9f, 1.15f);
        _patienceLeft = patience;
        StrollSomewhere();
    }

    void OnEnable() => Active.Add(this);

    void OnDisable()
    {
        Active.Remove(this);
        ReleaseShop();
    }

    void Update()
    {
        agent.speed = _baseSpeed * SpeedMultiplier;
        switch (_state)
        {
            case CustomerState.Strolling: HandleStrolling(); break;
            case CustomerState.Walking: HandleWalking(); break;
            case CustomerState.Shopping: HandleShopping(); break;
            case CustomerState.Paying: HandlePaying(); break;
            case CustomerState.Leaving: HandleLeaving(); break;
        }
    }

    // ── Strolling: look around until a shop has room ─────────

    private void StrollSomewhere()
    {
        _state = CustomerState.Strolling;
        _paused = false;
        // Stay around the plaza and shops, where the player is looking
        Vector3 wanted = new Vector3(Random.Range(-9f, 9f), 0f, Random.Range(-15f, -4.5f));
        if (NavMesh.SamplePosition(wanted, out NavMeshHit hit, 3f, NavMesh.AllAreas)) wanted = hit.position;
        MoveTo(wanted);
        PlayAnim("Walk");
    }

    private void HandleStrolling()
    {
        // Nobody gets impatient before the first shop exists
        if (ShopController.Built.Count > 0) _patienceLeft -= Time.deltaTime;

        if (!_paused)
        {
            if (!HasReachedDestination()) return;
            _paused = true;
            _timer = Random.Range(0.4f, 1.6f);
            PlayAnim("Browse");
            return;
        }

        _timer -= Time.deltaTime * SpeedMultiplier;
        if (_timer > 0f) return;

        if (TryPickShop()) return;
        if (_patienceLeft <= 0f)
        {
            OnCustomerWaiting?.Invoke();
            OnEmote?.Invoke(transform, Emote.Angry);
            Leave();
            return;
        }
        StrollSomewhere();
    }

    private bool TryPickShop()
    {
        // Random order, so visitors spread over all shops
        var shops = ShopController.Built;
        int start = shops.Count > 0 ? Random.Range(0, shops.Count) : 0;
        for (int i = 0; i < shops.Count; i++)
        {
            ShopController s = shops[(start + i) % shops.Count];
            if (!s.TryReserve(out int slot)) continue;
            _shop = s;
            MoveTo(s.GetSlotPoint(slot));
            PlayAnim("Walk");
            _state = CustomerState.Walking;
            return true;
        }
        return false;
    }

    private void ReleaseShop()
    {
        if (_shop != null) _shop.Release();
        _shop = null;
    }

    // ── Shopping ─────────────────────────────────────────────

    private void HandleWalking()
    {
        if (!HasReachedDestination()) return;
        PlayAnim("Browse");
        _timer = shoppingDuration;
        _state = CustomerState.Shopping;
    }

    private void HandleShopping()
    {
        FaceShop();
        _timer -= Time.deltaTime * SpeedMultiplier;
        if (_timer > 0f) return;
        PlayAnim("Pay");
        _timer = payingDuration;
        _state = CustomerState.Paying;
    }

    private void HandlePaying()
    {
        _timer -= Time.deltaTime * SpeedMultiplier;
        if (_timer > 0f) return;

        float income = _shop.Data.baseIncome * _shop.GetCurrentMultiplier() * LevelManager.Instance.GetIncomeMultiplier();
        if (IsVip) income *= vipMultiplier;
        EconomyManager.Instance.AddMoney(income);
        ReleaseShop();

        OnPaid?.Invoke(this, income);
        OnCustomerServed?.Invoke();
        OnEmote?.Invoke(transform, IsVip ? Emote.Vip : Emote.Happy);

        _patienceLeft = patience;
        if (--_visitsLeft > 0) StrollSomewhere();
        else Leave();
    }

    private void FaceShop()
    {
        Vector3 dir = _shop.transform.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 6f);
    }

    // ── Leaving ──────────────────────────────────────────────

    private void Leave()
    {
        _state = CustomerState.Leaving;
        PlayAnim("Walk");
        MoveTo(_exit);
    }

    private void HandleLeaving()
    {
        if (!HasReachedDestination()) return;
        OnCustomerLeft?.Invoke();
        Destroy(gameObject);
    }
}

// Assets/_Game/Scripts/Character/CustomerController.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CustomerController : CharacterBase
{
    public enum CustomerState { Strolling, Walking, Shopping, Paying, Leaving, ToRide, WaitingForRide, Boarding }
    public enum Emote { Happy, Angry, Vip }

    [Header("Settings")]
    public float shoppingDuration = 4f;
    public float payingDuration = 1f;
    [SerializeField] private float patience = 35f;      // seconds without finding a free shop
    [SerializeField] private float vipMultiplier = 5f;
    [SerializeField] private float strollRange = 18f;
    [SerializeField, Range(0f, 1f)] private float rideHomeChance = 0.5f;    // the rest walks home
    [SerializeField] private float outsideHurry = 1.4f; // walking speed between street and gate
    [SerializeField] private GameObject crown;

    public static readonly List<CustomerController> Active = new();
    public static int VisitorCount { get; private set; }    // without the ones on their way home
    public static float SpeedMultiplier = 1f;           // raised during rush hour

    public static event Action OnCustomerServed;
    public static event Action OnCustomerWaiting;       // gave up without finding a free shop
    public static event Action OnCustomerLeft;
    public static event Action<CustomerController, float> OnPaid;
    public static event Action<Transform, Emote> OnEmote;

    public bool IsVip { get; private set; }

    private CustomerState _state;
    private ShopController _shop;
    private float _timer, _patienceLeft, _baseSpeed, _lookTimer;
    private int _visitsLeft, _bay;
    private bool _paused, _counted;

    public void Begin(bool vip, bool fromCar)
    {
        IsVip = vip;
        _counted = true;
        VisitorCount++;
        if (crown != null) crown.SetActive(vip);
        _visitsLeft = Random.Range(1, 4);
        Initialize();
        if (vip) OnEmote?.Invoke(transform, Emote.Vip);
        if (fromCar) StartCoroutine(StepOut());
    }

    private IEnumerator StepOut()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f)
        {
            transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, t);
            yield return null;
        }
        transform.localScale = Vector3.one;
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
        StopCounting();
        if (_state == CustomerState.WaitingForRide && RideManager.Instance != null) RideManager.Instance.StopWaiting(_bay);
    }

    void Update()
    {
        bool inside = StreetNetwork.Instance.IsInside(transform.position);
        agent.speed = _baseSpeed * SpeedMultiplier * (inside ? 1f : outsideHurry);
        switch (_state)
        {
            case CustomerState.Strolling: HandleStrolling(inside); break;
            case CustomerState.Walking: HandleWalking(); break;
            case CustomerState.Shopping: HandleShopping(); break;
            case CustomerState.Paying: HandlePaying(); break;
            case CustomerState.Leaving: HandleLeaving(); break;
            case CustomerState.ToRide: HandleToRide(); break;
            case CustomerState.WaitingForRide: HandleWaitingForRide(); break;
        }
    }

    // ── Strolling: look around until a shop has room ─────────

    private void StrollSomewhere()
    {
        _state = CustomerState.Strolling;
        _paused = false;
        _lookTimer = Random.Range(1f, 3f);
        // From outside, the center of the first crossing is the way in
        Vector3 from = StreetNetwork.Instance.IsInside(transform.position) ? transform.position : new Vector3(0f, 0f, -10f);
        MoveTo(StreetNetwork.Instance.RandomPointNear(from, strollRange));
        PlayAnim("Walk");
    }

    private void HandleStrolling(bool inside)
    {
        // Nobody gets impatient before the first shop exists
        if (inside && ShopController.Built.Count > 0) _patienceLeft -= Time.deltaTime;

        if (!_paused)
        {
            // A shop with room catches the eye while walking past
            if (inside) _lookTimer -= Time.deltaTime * SpeedMultiplier;
            if (_lookTimer <= 0f)
            {
                _lookTimer = 1.5f;
                if (TryPickShop()) return;
            }
            if (!Near(1f)) return;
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

    // In a crowd the exact point can be taken, so close enough counts
    private bool Near(float distance) => !agent.pathPending && agent.remainingDistance <= distance;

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
        StopCounting();
        OnCustomerLeft?.Invoke();
        PlayAnim("Walk");
        if (Random.value < rideHomeChance)
        {
            _state = CustomerState.ToRide;
            _bay = RideManager.Instance.RandomBay();
            MoveTo(RideManager.Instance.WaitPoint(_bay));
        }
        else WalkHome();
    }

    private void WalkHome()
    {
        _state = CustomerState.Leaving;
        MoveTo(StreetNetwork.Instance.RandomSidewalkEnd());
    }

    private void StopCounting()
    {
        if (!_counted) return;
        _counted = false;
        VisitorCount--;
    }

    private void HandleLeaving()
    {
        if (Near(1f)) Destroy(gameObject);
    }

    private void HandleToRide()
    {
        if (!Near(1f)) return;
        StopMoving();
        PlayAnim("Browse");
        _timer = 15f;
        _state = CustomerState.WaitingForRide;
        RideManager.Instance.StartWaiting(_bay);
    }

    private void HandleWaitingForRide()
    {
        RideCar car = RideManager.Instance.FindOpenRide(_bay);
        _timer -= Time.deltaTime;
        if (car == null && _timer > 0f) return;

        RideManager.Instance.StopWaiting(_bay);
        PlayAnim("Walk");
        if (car == null) { WalkHome(); return; }
        car.TakeSeat();
        _state = CustomerState.Boarding;
        StartCoroutine(Board(car));
    }

    private IEnumerator Board(RideCar car)
    {
        agent.enabled = false;
        Vector3 from = transform.position;
        Vector3 to = car.DoorPoint;
        transform.rotation = Quaternion.LookRotation(new Vector3(to.x - from.x, 0f, to.z - from.z));
        float duration = Mathf.Max(0.4f, Vector3.Distance(from, to) / 4f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.position = Vector3.Lerp(from, to, t);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.25f, (t - 0.7f) / 0.3f);
            yield return null;
        }
        car.Seated();
        Destroy(gameObject);
    }
}

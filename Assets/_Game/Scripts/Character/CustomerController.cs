// Assets/_Game/Scripts/Character/CustomerController.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CustomerController : CharacterBase
{
    public enum CustomerState { ToGate, InLine, AtGate, Strolling, Walking, ToChair, OnChair, Moving, Shopping, Paying, Leaving, ToRide, WaitingForRide, Boarding }
    public enum Emote { Happy, Angry, Vip, Waiting }

    [Header("Settings")]
    public float payingDuration = 1f;                   // last part of the service time
    [SerializeField] private float patience = 28f;      // seconds of walking around without finding room
    [SerializeField] private float chairPatience = 20f; // seconds on a waiting chair
    [SerializeField] private float vipMultiplier = 5f;
    [SerializeField] private float strollRange = 18f;
    [SerializeField, Range(0f, 1f)] private float rideHomeChance = 0.5f;    // the rest walks home
    [SerializeField] private float outsideHurry = 1.4f; // walking speed between street and gate
    [SerializeField] private GameObject crown;
    [SerializeField] private GameObject cup;            // in the hand after a coffee
    [SerializeField] private float energySpeed = 1.3f;
    [SerializeField] private GameObject bag, meal;      // the meal replaces the bag
    [SerializeField] private int maxCombo = 4;

    public static readonly List<CustomerController> Active = new();
    public static int VisitorCount { get; private set; }    // without the ones on their way home
    public static float SpeedMultiplier = 1f;           // raised during rush hour

    public static event Action OnCustomerServed;
    public static event Action<float> OnRated;          // 0-100, how the visit went
    public static event Action OnCustomerLeft;
    public static event Action<CustomerController, float> OnPaid;
    public static event Action<Transform, Emote> OnEmote;
    public static event Action<Transform, Sprite> OnWish;   // icon of the shop type a visitor looks for
    public static event Action<ShopData> OnWishMissed;      // that type does not exist in the mall yet

    public static event Action OnEnergized;
    public static event Action<int> OnFoodCombo;        // number of shops visited before the meal

    public bool IsVip { get; private set; }
    public bool HasEnergy { get; private set; }

    // ── Progress ring ────────────────────────────────────────

    public bool IsAtGate => _state == CustomerState.AtGate;
    public bool IsBeingServed => _serviceTotal > 0f;
    public float ServiceSecondsLeft => Mathf.Max(0f, _timer + (_state == CustomerState.Shopping ? payingDuration : 0f));
    public float ServiceProgress => 1f - Mathf.Clamp01(ServiceSecondsLeft / _serviceTotal);

    private float _serviceTotal;                        // 0 while nobody serves this visitor
    private Vector3 _gateSpot;
    private Vector3? _afterExit;                        // where to go once outside the gate

    private CustomerState _state;
    private ShopController _shop;
    private float _timer, _patienceLeft, _baseSpeed, _lookTimer;
    private int _shopsBefore;                           // purchases so far
    private int _visitsLeft, _bay, _counter = -1, _seat = -1;
    private float _waited;                              // since the last purchase
    private bool _paused, _counted, _hasTicket;
    private CustomerLook _look;
    private ShopData _wish;                             // null when the level has only one type

    public void Begin(bool vip, bool fromCar, bool hasTicket = false)
    {
        IsVip = vip;
        _hasTicket = hasTicket;
        _counted = true;
        VisitorCount++;
        if (crown != null) crown.SetActive(vip);
        _visitsLeft = Random.Range(1, 4);
        Initialize();
        if (vip) OnEmote?.Invoke(transform, Emote.Vip);
        if (fromCar) StartCoroutine(StepOut());
        if (hasTicket) MakeWish();
    }

    /// Most visitors want a type the mall has; some ask for one that is still missing.
    private void MakeWish()
    {
        ShopData[] types = LevelManager.Instance.Data.shops;
        if (types.Length < 2 || ShopController.Built.Count == 0) return;
        _wish = Random.value < 0.75f ? ShopController.Built[Random.Range(0, ShopController.Built.Count)].Data : types[Random.Range(0, types.Length)];
        OnWish?.Invoke(transform, _wish.shopIcon);
        if (ShopController.CountOf(_wish) == 0) OnWishMissed?.Invoke(_wish);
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
        _look = GetComponent<CustomerLook>();
        _baseSpeed = agent.speed * Random.Range(0.9f, 1.15f);
        _patienceLeft = patience;
        if (_hasTicket) StrollSomewhere();
        else GoToGate();
    }

    void OnEnable() => Active.Add(this);

    void OnDisable()
    {
        Active.Remove(this);
        ReleaseShop();
        if (GateController.Instance != null) GateController.Instance.Leave(this);
        StopCounting();
        if (_state == CustomerState.WaitingForRide && RideManager.Instance != null) RideManager.Instance.StopWaiting(_bay);
    }

    void Update()
    {
        bool inside = StreetNetwork.Instance.IsInside(transform.position);
        agent.speed = _baseSpeed * SpeedMultiplier * (inside ? 1f : outsideHurry);
        switch (_state)
        {
            case CustomerState.ToGate: HandleToGate(); break;
            case CustomerState.InLine: HandleInLine(); break;
            case CustomerState.AtGate: HandleAtGate(); break;
            case CustomerState.ToChair: HandleToChair(); break;
            case CustomerState.OnChair: HandleOnChair(); break;
            case CustomerState.Strolling: HandleStrolling(inside); break;
            case CustomerState.Walking: HandleWalking(); break;
            case CustomerState.Shopping: HandleShopping(); break;
            case CustomerState.Paying: HandlePaying(); break;
            case CustomerState.Leaving: HandleLeaving(); break;
            case CustomerState.ToRide: HandleToRide(); break;
            case CustomerState.WaitingForRide: HandleWaitingForRide(); break;
        }
    }

    // ── Gate: stand in line, show the ticket, walk in ────────

    private void GoToGate()
    {
        _state = CustomerState.ToGate;
        MoveTo(GateController.Instance.ArrivalPoint);
        PlayAnim("Walk");
    }

    private void HandleToGate()
    {
        if (!Near(3f)) return;
        _state = CustomerState.InLine;
        _gateSpot = Vector3.zero;
        _timer = 4f;            // a short line is fine, a long one costs happiness
        GateController.Instance.Join(this);
    }

    private void HandleInLine()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f) _waited += Time.deltaTime * 0.5f;
        Vector3 spot = GateController.Instance.SpotOf(this);
        if ((spot - _gateSpot).sqrMagnitude < 0.01f) return;
        _gateSpot = spot;
        MoveTo(spot);
    }

    /// The gate has a free lane for this visitor.
    public void CallToGate(Vector3 lane)
    {
        _state = CustomerState.AtGate;
        _serviceTotal = 0f;
        _timer = 4f;            // in a crowd the exact spot may be out of reach
        MoveTo(lane);
    }

    private void HandleAtGate()
    {
        _timer -= Time.deltaTime * SpeedMultiplier;
        if (_serviceTotal <= 0f)
        {
            if (!Near(0.6f) && _timer > 0f) return;
            StopMoving();
            PlayAnim("Pay");
            _timer = _serviceTotal = GateController.Instance.CheckTime;
            return;
        }
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, Time.deltaTime * 6f);
        if (_timer > 0f) return;

        _serviceTotal = 0f;
        _hasTicket = true;
        GateController.Instance.SellTicket(this);
        GateController.Instance.Leave(this);
        MakeWish();
        StrollSomewhere();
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
        if (inside && ShopController.Built.Count > 0)
        {
            _patienceLeft -= Time.deltaTime;
            if (_patienceLeft < patience - 8f) _waited += Time.deltaTime;   // a short walk is part of the fun
        }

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
            GiveUp();
            return;
        }
        StrollSomewhere();
    }

    private void GiveUp()
    {
        OnRated?.Invoke(10f);
        OnEmote?.Invoke(transform, Emote.Angry);
        Leave();
    }

    // In a crowd the exact point can be taken, so close enough counts
    private bool Near(float distance) => !agent.pathPending && agent.remainingDistance <= distance;

    private bool TryPickShop()
    {
        var shops = ShopController.Built;
        if (_wish != null && ShopController.CountOf(_wish) > 0)
        {
            if (TryPickFrom(shops.FindAll(s => s.Data == _wish))) return true;
            if (_patienceLeft > patience - 10f) return false;   // keeps looking for a while, then takes any shop
        }
        return TryPickFrom(shops);
    }

    private bool TryPickFrom(List<ShopController> shops)
    {
        // Random order, so visitors spread over all shops
        int start = shops.Count > 0 ? Random.Range(0, shops.Count) : 0;
        for (int i = 0; i < shops.Count; i++)
        {
            ShopController s = shops[(start + i) % shops.Count];
            if (!s.TryReserveCounter(this, out int counter)) continue;
            _shop = s;
            GoToCounter(counter);
            return true;
        }
        // Every counter is busy: take a chair in front of a shop
        for (int i = 0; i < shops.Count; i++)
        {
            ShopController s = shops[(start + i) % shops.Count];
            if (!s.TryReserveSeat(this, out _seat)) continue;
            _shop = s;
            _state = CustomerState.ToChair;
            Vector3 chair = s.ChairPoint(_seat);
            MoveTo(new Vector3(chair.x, transform.position.y, s.transform.position.z - 3.1f));
            PlayAnim("Walk");
            return true;
        }
        _seat = -1;
        return false;
    }

    private void GoToCounter(int counter)
    {
        _counter = counter;
        _state = CustomerState.Walking;
        MoveTo(_shop.CounterPoint(counter));
        PlayAnim("Walk");
    }

    private void ReleaseShop()
    {
        if (_shop != null)
        {
            if (_seat >= 0) _shop.LeaveSeat(this, _seat);
            if (_counter >= 0) _shop.LeaveCounter(_counter);
        }
        _seat = _counter = -1;
        _shop = null;
    }

    // ── Waiting on a chair ───────────────────────────────────

    private void HandleToChair()
    {
        if (_shop.TryReserveCounter(this, out int counter))
        {
            _shop.LeaveSeat(this, _seat);
            _seat = -1;
            GoToCounter(counter);
        }
        else if (Near(0.6f))
        {
            StopMoving();
            StartCoroutine(SitDown());
        }
    }

    private void HandleOnChair()
    {
        _waited += Time.deltaTime;
        _timer -= Time.deltaTime;
        if (_shop.TryReserveCounter(this, out int counter)) StartCoroutine(StandUp(counter));
        else if (_timer <= 0f) StartCoroutine(StandUp(-1));
    }

    private IEnumerator SitDown()
    {
        _state = CustomerState.Moving;
        agent.enabled = false;
        Vector3 chair = _shop.ChairPoint(_seat);
        yield return Slide(new Vector3(chair.x, transform.position.y, chair.z));
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        _look.Sitting = true;
        OnEmote?.Invoke(transform, Emote.Waiting);
        _timer = chairPatience;
        _state = CustomerState.OnChair;
    }

    /// Counter -1 means the customer has waited long enough and goes home.
    private IEnumerator StandUp(int counter)
    {
        _state = CustomerState.Moving;
        _look.Sitting = false;
        _shop.LeaveSeat(this, _seat);
        _seat = -1;
        _counter = counter;
        yield return Slide(new Vector3(transform.position.x, transform.position.y, _shop.transform.position.z - 3.1f));
        agent.enabled = true;
        yield return null;      // the agent needs a frame to find the street again
        if (counter >= 0) GoToCounter(counter);
        else { ReleaseShop(); GiveUp(); }
    }

    private IEnumerator Slide(Vector3 to)
    {
        Vector3 from = transform.position;
        Vector3 dir = to - from;
        if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            transform.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        transform.position = to;
    }

    // ── Shopping ─────────────────────────────────────────────

    private void HandleWalking()
    {
        if (!HasReachedDestination()) return;
        PlayAnim("Browse");
        _serviceTotal = Mathf.Max(_shop.ServiceTime, payingDuration + 0.5f);
        _timer = _serviceTotal - payingDuration;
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

        _serviceTotal = 0f;

        // Long waits and shops below what a famous mall should offer cost happiness
        int missing = Mathf.Max(0, LevelObjectiveManager.Instance.ExpectedShopLevel - _shop.Level);
        float score = 100f - Mathf.Min(45f, _waited * 2.2f) - Mathf.Min(40f, missing * 4f);
        _waited = 0f;

        // The right shop earns more, the wrong one is a small disappointment
        bool gotWish = _wish != null && _shop.Data == _wish;
        if (_wish != null && !gotWish) score = Mathf.Max(0f, score - 15f);

        if (_shop.Data.givesEnergy && !HasEnergy) DrinkCoffee();
        float combo = _shop.Data.comboBonus > 0f ? EatMeal() : 1f;
        _shopsBefore++;
        float income = _shop.Sell((IsVip ? vipMultiplier : 1f) * (gotWish ? 1.15f : 1f) * combo);
        ReleaseShop();
        OnPaid?.Invoke(this, income);
        OnCustomerServed?.Invoke();
        OnRated?.Invoke(score);
        if (IsVip) OnEmote?.Invoke(transform, Emote.Vip);
        else if (score >= 75f) OnEmote?.Invoke(transform, Emote.Happy);
        else if (score < 50f) OnEmote?.Invoke(transform, Emote.Angry);

        _patienceLeft = patience;
        if (--_visitsLeft > 0) { MakeWish(); StrollSomewhere(); }
        else Leave();
    }

    /// Once per visitor: faster on foot and one more shop to visit.
    private void DrinkCoffee()
    {
        HasEnergy = true;
        _baseSpeed *= energySpeed;
        _visitsLeft++;
        if (cup != null) cup.SetActive(true);
        OnEnergized?.Invoke();
    }

    /// The more shops visited before, the hungrier the visitor. Returns the price factor.
    private float EatMeal()
    {
        int combo = Mathf.Min(maxCombo, _shopsBefore);
        if (meal != null) { meal.SetActive(true); bag.SetActive(false); }
        if (combo > 0) OnFoodCombo?.Invoke(combo);
        return 1f + _shop.Data.comboBonus * combo;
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
            MoveOut(RideManager.Instance.WaitPoint(_bay));
        }
        else WalkHome();
    }

    private void WalkHome()
    {
        _state = CustomerState.Leaving;
        MoveOut(StreetNetwork.Instance.RandomSidewalkEnd());
    }

    /// People inside leave through the free side of the gate, past the line.
    private void MoveOut(Vector3 target)
    {
        bool inside = StreetNetwork.Instance.IsInside(transform.position);
        _afterExit = inside ? target : null;
        MoveTo(inside ? GateController.Instance.ExitPoint : target);
    }

    private bool StillGoingOut()
    {
        if (!_afterExit.HasValue) return false;
        if (!Near(1.5f)) return true;
        MoveTo(_afterExit.Value);
        _afterExit = null;
        return true;
    }

    private void StopCounting()
    {
        if (!_counted) return;
        _counted = false;
        VisitorCount--;
    }

    private void HandleLeaving()
    {
        if (!StillGoingOut() && Near(1f)) Destroy(gameObject);
    }

    private void HandleToRide()
    {
        if (StillGoingOut() || !Near(1f)) return;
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

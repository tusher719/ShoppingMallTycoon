// Assets/_Game/Scripts/World/RideManager.cs
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// Cars, taxis and buses on the lane next to the mall. They bring visitors and pick them up again.
public class RideManager : MonoBehaviour
{
    public static RideManager Instance { get; private set; }

    [Header("Templates (inactive scene objects)")]
    [SerializeField] private GameObject[] carTemplates;
    [SerializeField] private GameObject limoTemplate;   // VIPs
    [SerializeField] private GameObject busTemplate;    // rush hour

    [Header("Lane: cars drive toward -X")]
    [SerializeField] private float laneZ;
    [SerializeField] private float curbZ;
    [SerializeField] private float startX = 60f;
    [SerializeField] private float[] bays = { -8.5f, 8.5f };

    private readonly List<RideCar> _cars = new();
    private int[] _waiting;
    private float _pickupTimer;

    public float EndX => -startX;

    void Awake()
    {
        Instance = this;
        _waiting = new int[bays.Length];
    }

    void Update()
    {
        // Send an empty taxi to a stop where people wait and nothing is on its way
        _pickupTimer -= Time.deltaTime;
        if (_pickupTimer > 0f) return;
        _pickupTimer = 1f;
        for (int b = 0; b < bays.Length; b++)
            if (_waiting[b] > 0 && !_cars.Exists(c => c.Bay == b && !c.Departed))
                Send(carTemplates[0], b, 0, false, null);
    }

    // ── Arriving ─────────────────────────────────────────────

    /// onPassenger runs once for each passenger, at the curb where that person gets out.
    public void BringVisitors(int count, bool vip, bool bus, Action<Vector3> onPassenger)
    {
        GameObject template = bus ? busTemplate : vip ? limoTemplate : carTemplates[Random.Range(0, carTemplates.Length)];
        Send(template, Random.Range(0, bays.Length), count, bus, onPassenger);
    }

    private void Send(GameObject template, int bay, int passengers, bool bus, Action<Vector3> onPassenger)
    {
        // Line up behind the last car when several start together
        float x = startX;
        foreach (var c in _cars) x = Mathf.Max(x, c.transform.position.x + 11f);
        GameObject go = Instantiate(template, new Vector3(x, 0f, laneZ), Quaternion.Euler(0f, 180f, 0f), transform);
        go.SetActive(true);
        var car = go.AddComponent<RideCar>();
        car.Begin(this, bay, passengers, bus, onPassenger);
        _cars.Add(car);
    }

    public void Remove(RideCar car) => _cars.Remove(car);
    public float BayX(int bay) => bays[bay];
    public int WaitingAt(int bay) => _waiting[bay];
    public Vector3 CurbPoint(float x) => new Vector3(x, 0f, curbZ);

    /// Free road in front of a car before it would touch the next one.
    public float GapAhead(RideCar car)
    {
        float gap = float.MaxValue;
        float x = car.transform.position.x;
        foreach (var other in _cars)
        {
            if (other == car || other.transform.position.x >= x) continue;
            gap = Mathf.Min(gap, x - other.transform.position.x - car.HalfLength - other.HalfLength - 1.2f);
        }
        return gap;
    }

    // ── Leaving ──────────────────────────────────────────────

    public int RandomBay() => Random.Range(0, bays.Length);
    public Vector3 WaitPoint(int bay) => CurbPoint(bays[bay] + Random.Range(-2.2f, 2.2f)) + Vector3.forward * Random.Range(0.2f, 1.2f);
    public void StartWaiting(int bay) => _waiting[bay]++;
    public void StopWaiting(int bay) => _waiting[bay] = Mathf.Max(0, _waiting[bay] - 1);

    public RideCar FindOpenRide(int bay) => _cars.Find(c => c.Bay == bay && c.HasFreeSeat);
}

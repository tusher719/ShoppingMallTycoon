// Assets/_Game/Scripts/World/RideCar.cs
using System;
using UnityEngine;

/// One vehicle: drives to its stop, lets people out, picks people up, drives away.
public class RideCar : MonoBehaviour
{
    private enum Phase { Driving, Dropping, Boarding, Departed }

    private const float MAX_SPEED = 13f, ACCEL = 9f;

    private RideManager _manager;
    private Action<Vector3> _onPassenger;
    private Phase _phase;
    private int _passengers, _seats;
    private float _speed, _timer, _boardTime;

    public int Bay { get; private set; }
    public float HalfLength { get; private set; }
    public int Boarding { get; private set; }
    public bool Departed => _phase == Phase.Departed;
    public bool HasFreeSeat => _phase == Phase.Boarding && _seats > 0;
    public Vector3 DoorPoint => transform.position + new Vector3(0f, 0.6f, 0.4f);

    public void Begin(RideManager manager, int bay, int passengers, bool bus, Action<Vector3> onPassenger)
    {
        _manager = manager;
        Bay = bay;
        _passengers = passengers;
        _onPassenger = onPassenger;
        _seats = bus ? 12 : 4;
        HalfLength = bus ? 4.2f : 2f;
        _speed = MAX_SPEED;
    }

    void Update()
    {
        switch (_phase)
        {
            case Phase.Driving:
                float toStop = transform.position.x - _manager.BayX(Bay);
                Drive(toStop);
                if (toStop < 0.15f) { _phase = Phase.Dropping; _timer = 0.3f; }
                break;

            case Phase.Dropping:
                _timer -= Time.deltaTime;
                if (_timer > 0f) break;
                if (_passengers > 0)
                {
                    _passengers--;
                    _timer = 0.3f;
                    // Along the side of the vehicle, so a bus unloads through more than one door
                    float offset = UnityEngine.Random.Range(-HalfLength, HalfLength) * 0.7f;
                    _onPassenger?.Invoke(_manager.CurbPoint(transform.position.x + offset));
                }
                else { _phase = Phase.Boarding; _boardTime = 0f; }
                break;

            case Phase.Boarding:
                _boardTime += Time.deltaTime;
                bool someoneComing = _seats > 0 && _manager.WaitingAt(Bay) > 0 && _boardTime < 5f;
                if (_boardTime > 1f && Boarding == 0 && !someoneComing) _phase = Phase.Departed;
                break;

            case Phase.Departed:
                Drive(float.MaxValue);
                if (transform.position.x < _manager.EndX) Destroy(gameObject);
                break;
        }
    }

    private void Drive(float toStop)
    {
        // The fastest speed from which the car can still brake in time
        float free = Mathf.Max(0f, Mathf.Min(toStop, _manager.GapAhead(this)));
        float target = Mathf.Min(MAX_SPEED, Mathf.Sqrt(2f * ACCEL * 0.7f * Mathf.Min(free, 100f)));
        _speed = target < _speed ? target : Mathf.MoveTowards(_speed, target, ACCEL * Time.deltaTime);
        if (free > 0.05f) _speed = Mathf.Max(_speed, 0.5f);
        transform.position += Vector3.left * Mathf.Min(_speed * Time.deltaTime, free);
    }

    public void TakeSeat() { _seats--; Boarding++; }
    public void Seated() => Boarding--;

    void OnDestroy() { if (_manager != null) _manager.Remove(this); }
}

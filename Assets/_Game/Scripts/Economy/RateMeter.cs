// Assets/_Game/Scripts/Economy/RateMeter.cs
using System.Collections.Generic;
using UnityEngine;

/// Real earnings per minute, measured over the last 60 seconds.
public class RateMeter
{
    private const float WINDOW = 60f;
    private readonly Queue<(float time, float amount)> _entries = new();
    private readonly float _start = Time.time;
    private float _sum;

    public void Add(float amount)
    {
        _entries.Enqueue((Time.time, amount));
        _sum += amount;
    }

    public float PerMinute
    {
        get
        {
            while (_entries.Count > 0 && Time.time - _entries.Peek().time > WINDOW) _sum -= _entries.Dequeue().amount;
            // A new shop has no full minute yet; at least 20 seconds keeps the first sale from looking huge
            return Mathf.Max(0f, _sum) * 60f / Mathf.Clamp(Time.time - _start, 20f, WINDOW);
        }
    }
}

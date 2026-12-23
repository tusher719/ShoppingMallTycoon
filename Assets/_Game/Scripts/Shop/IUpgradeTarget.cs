using UnityEngine;

/// Anything the upgrade sheet can show: shops and the gate.
public interface IUpgradeTarget
{
    string Title { get; }
    Sprite Icon { get; }
    int Level { get; }
    int MaxLevel { get; }
    int NextMilestone { get; }
    float UpgradeCost { get; }
    Vector3 Focus { get; }
    string MilestoneHint { get; }

    /// Four values in the order price, time, people at once, room.
    Stat[] StatsAt(int level);
    float EarningPerMinute { get; }         // measured
    float MaxPerMinuteAt(int level);        // when nobody has to be waited for

    bool Upgrade();
    void UpgradeTo(int level);  // free, used by the gem upgrade
}

public readonly struct Stat
{
    public enum Kind { Money, Seconds, Count }
    public readonly string label;
    public readonly float value;
    private readonly Kind _kind;

    public Stat(string label, float value, Kind kind) { this.label = label; this.value = value; _kind = kind; }

    public string Text => Format(value);

    /// 0-1, how close this is to the best value. A shorter time is better.
    public float ShareOf(Stat best) => _kind == Kind.Seconds ? best.value / value : value / best.value;

    /// What the next level changes, like "+$4" or "-0.2s". Empty when nothing changes.
    public string GainTo(Stat next)
    {
        float d = next.value - value;
        if (Mathf.Abs(d) < 0.005f) return "";
        return (d > 0f ? "+" : "-") + Format(Mathf.Abs(d), true);
    }

    private string Format(float v, bool small = false) => _kind switch
    {
        // Cheap tickets and first upgrades change by less than a dollar
        Kind.Money => v < 10f && v % 1f > 0.05f ? $"${v:0.0}" : $"${UIAnim.Money(v)}",
        Kind.Seconds => small ? $"{v:0.00}s" : $"{v:0.0}s",
        _ => v.ToString("0")
    };
}

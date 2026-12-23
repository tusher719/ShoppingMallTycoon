// Assets/_Game/Scripts/Shop/IUpgradeTarget.cs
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

    string IncomeLabel { get; }
    string CapacityLabel { get; }
    string IncomeAt(int level);
    string CapacityAt(int level);
    string MilestoneHint { get; }

    bool Upgrade();
    void UpgradeTo(int level);  // free, used by the gem upgrade
}

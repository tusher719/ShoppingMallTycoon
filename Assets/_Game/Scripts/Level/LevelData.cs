// Assets/_Game/Scripts/Level/LevelData.cs
using System;
using UnityEngine;

public enum MissionType { BuildShops, ShopLevel, ServeCustomers, EarnMoney, GateLevel, Happiness }

[Serializable]
public class Mission
{
    public MissionType type;
    public int target;
    [Tooltip("Only for ShopLevel: how many shops need that level")]
    public int shops = 1;
    public int rewardCoins;
    public int rewardGems;

    public string Title => type switch
    {
        MissionType.BuildShops => target == 1 ? "Build your first shop" : $"Build {target} shops",
        MissionType.ShopLevel => shops > 1 ? $"Get {shops} shops to level {target}" : $"Get a shop to level {target}",
        MissionType.ServeCustomers => $"Serve {target} customers",
        MissionType.EarnMoney => $"Earn ${UIAnim.Money(target)}",
        MissionType.GateLevel => $"Upgrade the gate to level {target}",
        _ => $"Reach {target}% happiness"
    };
}

[CreateAssetMenu(fileName = "LevelData", menuName = "MallTycoon/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Info")]
    public int levelNumber = 1;
    public string levelName;
    public string sceneName;
    public bool comingSoon;

    [Header("Economy")]
    public float startingCoins = 150f;
    public ShopData[] shops;
    public int maxShops = 3;

    [Header("Missions, two run at the same time")]
    public Mission[] missions;

    [Header("Visitors")]
    [Tooltip("Seconds between arrivals at normal happiness")]
    public float spawnInterval = 3f;
    [Tooltip("Visitor limit of the fully upgraded gate")]
    public int maxCustomers = 28;
    public int gateStartCapacity = 6;
    public float gateUpgradeCost = 80f;
    public float ticketPrice = 3f;
    [Tooltip("After this many served customers, visitors expect shops to be one level higher")]
    public int servedPerExpectation = 20;
    [HideInInspector] public int balanceVersion;
}

// Assets/_Game/Scripts/Shop/ShopData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "ShopData", menuName = "MallTycoon/Shop Data")]
public class ShopData : ScriptableObject
{
    public const int MAX_LEVEL = 20;
    public const int MILESTONE = 5;     // levels 5, 10, 15 and 20 change the building

    [Header("Basic Info")]
    public string shopName;
    [Tooltip("Each new shop of this type takes the next name")]
    public string[] names;
    public int unlockLevel;
    public Sprite shopIcon;
    public GameObject shopPrefab;
    public Color accentColor = Color.white;

    [Tooltip("Customers walk faster afterwards and visit one more shop")]
    public bool givesEnergy;
    [Tooltip("Extra pay for every shop the customer visited before, 0.25 = +25% each")]
    public float comboBonus;

    [Header("Balance")]
    public float baseCost;
    [Tooltip("Price of each further shop of the same type")]
    public float buildCostGrowth = 1.6f;
    [Tooltip("What one visitor pays at level 1")]
    public float baseIncome;
    public float incomePerLevel = 0.15f;
    public float milestoneIncomeBonus = 1.25f;
    [Tooltip("First upgrade, as a share of baseCost")]
    public float upgradeCostFactor = 0.45f;
    public float upgradeCostGrowth = 1.3f;
    [Tooltip("Seconds one customer needs at level 1")]
    public float serviceTime = 7.5f;
    [Tooltip("Each level multiplies the time by this")]
    public float serviceTimePerLevel = 0.97f;
    [HideInInspector] public int balanceVersion;

    public static int Stage(int level) => level / MILESTONE;                    // 0-4
    public static int NextMilestone(int level) => Mathf.Min(MAX_LEVEL, (Stage(level) + 1) * MILESTONE);
    public static int Counters(int level) => 1 + Stage(level);                  // customers served at once
    public static int Seats(int level) => 2 + Stage(level) / 2;                 // waiting chairs

    public float IncomeAt(int level) => baseIncome * (1f + incomePerLevel * (level - 1)) * Mathf.Pow(milestoneIncomeBonus, Stage(level));
    public float ServiceTimeAt(int level) => serviceTime * Mathf.Pow(serviceTimePerLevel, level - 1);
    public float UpgradeCost(int level) => Mathf.Round(baseCost * upgradeCostFactor * Mathf.Pow(upgradeCostGrowth, level - 1));
    public float BuildCost(int alreadyBuilt) => Mathf.Round(baseCost * Mathf.Pow(buildCostGrowth, alreadyBuilt) / 10f) * 10f;
    public string NameFor(int number) => names == null || names.Length == 0 ? $"{shopName} {number + 1}"
        : number < names.Length ? names[number] : $"{names[number % names.Length]} {number / names.Length + 1}";
}

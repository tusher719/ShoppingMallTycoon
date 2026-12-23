// Assets/_Game/Scripts/Level/LevelData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "MallTycoon/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Info")]
    public int levelNumber = 1;
    public string levelName;
    public string sceneName;
    public bool comingSoon;

    [Header("Economy")]
    public float startingCoins = 500f;
    public ShopData[] shops;
    public int maxShops = 3;

    [Header("Objectives")]
    public int targetShopsBuilt = 3;
    public int targetCustomersServed = 20;
    public float targetMoneyEarned = 500f;

    [Header("Customers")]
    public float spawnInterval = 5f;
    public int maxCustomers = 12;
}

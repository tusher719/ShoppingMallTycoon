// Assets/_Game/Scripts/Level/RunSave.cs
using System;
using System.Collections.Generic;
using UnityEngine;

/// Saves the unfinished level, so closing the app does not lose shops and coins.
[DefaultExecutionOrder(-40)]
public class RunSave : MonoBehaviour
{
    [Serializable] public class ShopEntry { public int type, level; }

    [Serializable]
    public class RunData
    {
        public float coins, earned, happiness;
        public int served, mission, gate = 1;   // mission: how many are claimed
        public int claimed;                     // which ones, as bits; 0 in saves from before V0.1.13
        public long savedAt;            // unix seconds, for the income while away
        public float salesPerMinute;
        public List<ShopEntry> shops = new();
    }

    public static RunData Loaded { get; private set; }     // null on a fresh start
    public static bool Restoring { get; private set; }
    public static float SalesPerMinute { get; private set; }   // smoothed, without tips and rewards

    private static RunSave _instance;
    private float _timer, _sold;
    private bool _finished, _ready;

    private static string Key => KeyOf(LevelManager.Instance.CurrentLevelIndex);
    private static string KeyOf(int level) => $"save_run_{level}";

    /// The unfinished mall of any level, or null.
    public static RunData Peek(int level)
    {
        string json = PlayerPrefs.GetString(KeyOf(level), "");
        return json == "" ? null : JsonUtility.FromJson<RunData>(json);
    }

    void Awake()
    {
        _instance = this;
        Loaded = Peek(LevelManager.Instance.CurrentLevelIndex);
        SalesPerMinute = Loaded?.salesPerMinute ?? 0f;
    }

    void OnEnable() { LevelManager.OnLevelComplete += Finish; ShopController.OnSale += CountSale; }
    void OnDisable() { LevelManager.OnLevelComplete -= Finish; ShopController.OnSale -= CountSale; }
    private void CountSale(ShopController shop, float amount) => _sold += amount;

    void Start()
    {
        if (Loaded != null)
        {
            Restoring = true;
            LevelObjectiveManager.Instance.Restore(Loaded.claimed != 0 ? Loaded.claimed : (1 << Loaded.mission) - 1, Loaded.served, Loaded.earned);
            SatisfactionManager.Instance.Restore(Loaded.happiness);
            GateController.Instance.Restore(Loaded.gate);
            ShopData[] types = LevelManager.Instance.Data.shops;
            foreach (var s in Loaded.shops)
                if (s.type >= 0 && s.type < types.Length) GridManager.Instance.PlaceShop(types[s.type], s.level);
            Restoring = false;
        }
        _ready = true;
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < 5f) return;
        SalesPerMinute = Mathf.Lerp(SalesPerMinute, _sold * 60f / _timer, 0.1f);
        _timer = _sold = 0f;
        Save();
    }

    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() => Save();

    private void Finish(int stars) => Discard();

    /// Forgets the running level, so it starts fresh next time.
    public static void Discard()
    {
        _instance._finished = true;
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }

    private void Save()
    {
        // Nothing worth keeping before the first shop
        if (!_ready || _finished || ShopController.Built.Count == 0) return;
        var goals = LevelObjectiveManager.Instance;
        var data = new RunData
        {
            coins = EconomyManager.Instance.CurrentCoins, earned = goals.MoneyEarned, served = goals.CustomersServed,
            mission = goals.DoneCount, claimed = goals.ClaimedMask, happiness = SatisfactionManager.Instance.Satisfaction, gate = GateController.Instance.Level,
            savedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(), salesPerMinute = SalesPerMinute
        };
        foreach (var s in ShopController.Built)
            data.shops.Add(new ShopEntry { type = Array.IndexOf(LevelManager.Instance.Data.shops, s.Data), level = s.Level });
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
}

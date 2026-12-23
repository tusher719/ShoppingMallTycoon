// Assets/_Game/Scripts/Level/Awards.cs
using System;
using System.Linq;
using UnityEngine;

/// One award with three steps. The counter is saved and grows over all levels.
public class Award
{
    private static readonly int[] StepGems = { 3, 6, 12 };

    private readonly string _id, _text;
    private readonly int[] _goals;
    private readonly Func<int> _count;

    public Award(string id, string text, int[] goals, Func<int> count = null)
    {
        _id = id; _text = text; _goals = goals;
        _count = count ?? (() => PlayerPrefs.GetInt($"save_life_{id}", 0));
    }

    private int Step => PlayerPrefs.GetInt($"save_award_{_id}", 0);    // steps already claimed
    private int Shown => Mathf.Min(Step, _goals.Length - 1);

    public bool Done => Step >= _goals.Length;
    public int Goal => _goals[Shown];
    public int Gems => StepGems[Shown];
    public int Count => Mathf.Min(_count(), Goal);
    public string Title => string.Format(_text, UIAnim.Money(Goal));
    public bool CanClaim => !Done && Count >= Goal;

    public void Add() => PlayerPrefs.SetInt($"save_life_{_id}", PlayerPrefs.GetInt($"save_life_{_id}", 0) + 1);
    public void NextStep() { PlayerPrefs.SetInt($"save_award_{_id}", Step + 1); PlayerPrefs.Save(); }
}

/// Counts what happens in every mall and hands out gems for it.
public class Awards : MonoBehaviour
{
    private static readonly Award
        Served = new("served", "Serve {0} customers", new[] { 200, 1000, 3000 }),
        Shops = new("shops", "Build {0} shops", new[] { 10, 30, 60 }),
        Upgrades = new("upgrades", "Upgrade shops {0} times", new[] { 50, 300, 900 }),
        Vips = new("vips", "Sell to a VIP {0} times", new[] { 10, 50, 150 }),
        Tips = new("tips", "Collect {0} tip coins", new[] { 25, 100, 300 }),
        Stars = new("stars", "Earn {0} level stars", new[] { 3, 8, 15 }, CountStars);

    public static readonly Award[] All = { Served, Shops, Upgrades, Vips, Tips, Stars };
    public static bool AnyClaim => All.Any(a => a.CanClaim);

    public static bool Claim(Award award)
    {
        if (!award.CanClaim) return false;
        int gems = award.Gems;
        award.NextStep();
        GemManager.Instance.Reward(gems);
        return true;
    }

    private static int CountStars()
    {
        int sum = 0;
        for (int i = 0; i < LevelManager.Instance.Catalog.levels.Length; i++) sum += LevelCatalog.GetStars(i);
        return sum;
    }

    void OnEnable()
    {
        CustomerController.OnCustomerServed += Served.Add;
        CustomerController.OnPaid += CountVip;
        ShopController.OnShopBuilt += CountShop;
        ShopController.OnShopUpgraded += CountUpgrade;
        TipUI.OnTipTaken += Tips.Add;
    }

    void OnDisable()
    {
        CustomerController.OnCustomerServed -= Served.Add;
        CustomerController.OnPaid -= CountVip;
        ShopController.OnShopBuilt -= CountShop;
        ShopController.OnShopUpgraded -= CountUpgrade;
        TipUI.OnTipTaken -= Tips.Add;
    }

    private void CountVip(CustomerController c, float amount) { if (c.IsVip) Vips.Add(); }
    private void CountShop(ShopController s) { if (!RunSave.Restoring) Shops.Add(); }   // loading a save builds nothing new
    private void CountUpgrade(ShopController s) => Upgrades.Add();
}

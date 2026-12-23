// Assets/_Game/Scripts/UI/BuildUI.cs
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BuildUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform cardContainer;
    [SerializeField] private ShopCard cardTemplate;
    [SerializeField] private TextMeshProUGUI txtSlots;

    private readonly List<ShopCard> _cards = new();
    private int _shopsBuilt = 0;
    private int _maxShops;

    void OnEnable()
    {
        EconomyManager.OnMoneyChanged += HandleMoneyChanged;
        ShopController.OnShopBuilt += HandleShopBuilt;
    }

    void OnDisable()
    {
        EconomyManager.OnMoneyChanged -= HandleMoneyChanged;
        ShopController.OnShopBuilt -= HandleShopBuilt;
    }

    void Start()
    {
        LevelData level = LevelManager.Instance.Data;
        _maxShops = level.maxShops;
        cardTemplate.gameObject.SetActive(false);

        foreach (ShopData shop in level.shops)
        {
            ShopCard card = Instantiate(cardTemplate, cardContainer);
            card.gameObject.SetActive(true);
            card.Setup(shop, LevelManager.Instance.GetIncomeMultiplier(), OnBuildClicked);
            if (level.shops.Length > 2) card.SetCompact();
            _cards.Add(card);
        }
        Refresh();
    }

    private void HandleMoneyChanged(float coins) => Refresh();

    private void HandleShopBuilt(ShopController shop)
    {
        _shopsBuilt++;
        Refresh();
    }

    private void OnBuildClicked(ShopData data)
    {
        if (_shopsBuilt >= _maxShops) return;
        if (EconomyManager.Instance.CurrentCoins < data.baseCost) return;
        if (!GridManager.Instance.TryGetNextTile(out Vector3 spawnPos))
        {
            Debug.LogWarning("[BuildUI] Grid full!");
            return;
        }
        EconomyManager.Instance.SpendMoney(data.baseCost);

        GameObject mallParent = GameObject.Find("--- Mall ---");
        GameObject shopGO = Instantiate(data.shopPrefab, spawnPos, Quaternion.identity);
        if (mallParent != null) shopGO.transform.SetParent(mallParent.transform);
        shopGO.GetComponent<ShopController>().Build();
    }

    private void Refresh()
    {
        bool full = _shopsBuilt >= _maxShops;
        foreach (var card in _cards) card.Refresh(EconomyManager.Instance.CurrentCoins, full);
        txtSlots.text = $"{_shopsBuilt}/{_maxShops}";
    }
}

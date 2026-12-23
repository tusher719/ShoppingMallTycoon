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
            if (level.shops.Length > 3) card.SetNarrow();
            else if (level.shops.Length > 2) card.SetCompact();
            _cards.Add(card);
        }
        Refresh();
    }

    private void HandleMoneyChanged(float coins) => Refresh();

    private void HandleShopBuilt(ShopController shop)
    {
        Refresh();
    }

    private void OnBuildClicked(ShopData data)
    {
        float price = data.BuildCost(ShopController.CountOf(data));
        if (ShopController.Built.Count >= _maxShops || EconomyManager.Instance.CurrentCoins < price) return;
        if (GridManager.Instance.PlaceShop(data)) EconomyManager.Instance.SpendMoney(price);
    }

    private void Refresh()
    {
        bool full = ShopController.Built.Count >= _maxShops;
        foreach (var card in _cards) card.Refresh(EconomyManager.Instance.CurrentCoins, full, card.Data.BuildCost(ShopController.CountOf(card.Data)));
        txtSlots.text = $"{ShopController.Built.Count}/{_maxShops}";
    }
}

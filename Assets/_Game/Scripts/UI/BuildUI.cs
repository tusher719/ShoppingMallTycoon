// Assets/_Game/Scripts/UI/BuildUI.cs
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Build bar at the bottom. It folds to a small strip, by hand or when every plot is taken.
public class BuildUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform cardContainer;
    [SerializeField] private ShopCard cardTemplate;
    [SerializeField] private TextMeshProUGUI txtSlots;

    [Header("Folding")]
    [SerializeField] private Button btnHeader;
    [SerializeField] private TextMeshProUGUI txtTitle;
    [SerializeField] private RectTransform chevron;
    [SerializeField] private ShopListUI shopList;
    [SerializeField] private float openHeight = 340f;
    [SerializeField] private float foldedHeight = 96f;

    private readonly List<ShopCard> _cards = new();
    private RectTransform _rect;
    private Image _panel;
    private int _maxShops;
    private bool _folded;

    private bool Full => ShopController.Built.Count >= _maxShops;

    void Awake()
    {
        _rect = (RectTransform)transform;
        _panel = GetComponent<Image>();
        btnHeader.onClick.AddListener(() => { if (Full) shopList.Open(); else SetFolded(!_folded); });
    }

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

        bool five = level.shops.Length > 4;
        if (five) cardContainer.GetComponent<HorizontalLayoutGroup>().spacing = 10f;

        foreach (ShopData shop in level.shops)
        {
            ShopCard card = Instantiate(cardTemplate, cardContainer);
            card.gameObject.SetActive(true);
            card.Setup(shop, LevelManager.Instance.GetIncomeMultiplier(), OnBuildClicked);
            if (level.shops.Length > 3) card.SetNarrow(five);
            else if (level.shops.Length > 2) card.SetCompact();
            _cards.Add(card);
        }
        SetFolded(Full);
        Refresh();
    }

    void Update()
    {
        float height = _folded ? foldedHeight : openHeight;
        if (Mathf.Approximately(_rect.sizeDelta.y, height)) return;
        height = Mathf.MoveTowards(_rect.sizeDelta.y, height, 1800f * Time.unscaledDeltaTime);
        _rect.sizeDelta = new Vector2(_rect.sizeDelta.x, height);
        // Keeps the rounded corners even when the bar is lower than its borders
        _panel.pixelsPerUnitMultiplier = Mathf.Max(1f, (_panel.sprite.border.y + _panel.sprite.border.w) / height);
        cardContainer.gameObject.SetActive(!_folded && height > openHeight - 20f);
    }

    public void SetFolded(bool folded)
    {
        _folded = folded || Full;
        if (_folded) cardContainer.gameObject.SetActive(false);
        txtTitle.text = Full ? "All shops built. Upgrade them!" : _folded ? "Tap to build a shop" : "Build a shop";
        // Down = fold, up = open, right = goes to the shop list
        chevron.localRotation = Quaternion.Euler(0f, 0f, Full ? 0f : _folded ? 90f : -90f);
    }

    private void HandleMoneyChanged(float coins) => Refresh();

    private void HandleShopBuilt(ShopController shop)
    {
        if (_maxShops == 0) return;     // a save is still loading
        if (Full) SetFolded(true);
        Refresh();
    }

    private void OnBuildClicked(ShopData data)
    {
        float price = data.BuildCost(ShopController.CountOf(data));
        if (Full || EconomyManager.Instance.CurrentCoins < price) return;
        if (GridManager.Instance.PlaceShop(data)) EconomyManager.Instance.SpendMoney(price);
    }

    private void Refresh()
    {
        foreach (var card in _cards) card.Refresh(EconomyManager.Instance.CurrentCoins, Full, card.Data.BuildCost(ShopController.CountOf(card.Data)));
        txtSlots.text = $"{ShopController.Built.Count}/{_maxShops}";
    }
}

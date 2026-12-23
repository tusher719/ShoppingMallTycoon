// Assets/_Game/Scripts/UI/ShopCard.cs
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// One buildable shop in the build bar.
public class ShopCard : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtIncome;
    [SerializeField] private TextMeshProUGUI txtPrice;
    [SerializeField] private Button btnBuild;
    [SerializeField] private Image btnImage;
    [SerializeField] private Sprite spriteEnabled;
    [SerializeField] private Sprite spriteDisabled;
    [SerializeField] private RectTransform iconBack;
    [SerializeField] private RectTransform info;

    public ShopData Data { get; private set; }

    public void Setup(ShopData data, float levelMultiplier, Action<ShopData> onBuild)
    {
        Data = data;
        icon.sprite = data.shopIcon;
        txtName.text = data.shopName;
        txtIncome.text = $"${data.baseIncome * levelMultiplier:F0} / visitor";
        btnBuild.onClick.AddListener(() => onBuild(data));
    }

    /// Narrow layout for three or more cards: small icon on top, full-width button below.
    public void SetCompact()
    {
        iconBack.anchorMin = iconBack.anchorMax = iconBack.pivot = new Vector2(0f, 1f);
        iconBack.anchoredPosition = new Vector2(12f, -10f);
        iconBack.sizeDelta = new Vector2(92f, 92f);
        icon.rectTransform.sizeDelta = new Vector2(78f, 78f);
        info.offsetMin = new Vector2(14f, 14f);
        info.offsetMax = new Vector2(-12f, -10f);
        foreach (var text in new[] { txtName, txtIncome })
            text.rectTransform.offsetMin = new Vector2(98f, text.rectTransform.offsetMin.y);
    }

    public void Refresh(float coins, bool full, float price)
    {
        bool can = !full && coins >= price;
        btnBuild.interactable = can;
        btnImage.sprite = can ? spriteEnabled : spriteDisabled;
        txtPrice.text = full ? "Full" : $"${UIAnim.Money(price)}";
    }
}

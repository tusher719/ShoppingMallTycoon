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
    [SerializeField] private UIProgressBar savedBar;    // how much of the price is saved up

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

    /// Four or five (tight) cards: the name gets the full width, icon and income share the row below it.
    public void SetNarrow(bool tight)
    {
        txtName.text = Data.shopName.Replace(" Shop", "").Replace(" Court", "");
        txtName.alignment = TextAlignmentOptions.Center;
        txtIncome.text = txtIncome.text.Replace(" / visitor", tight ? "\n<size=70%>per visit</size>" : "\n<size=70%>per visitor</size>");
        iconBack.anchorMin = iconBack.anchorMax = iconBack.pivot = new Vector2(0f, 1f);
        iconBack.anchoredPosition = new Vector2(tight ? 8f : 12f, -50f);
        iconBack.sizeDelta = tight ? new Vector2(70f, 70f) : new Vector2(76f, 76f);
        icon.rectTransform.sizeDelta = tight ? new Vector2(58f, 58f) : new Vector2(64f, 64f);
        info.offsetMin = new Vector2(tight ? 8f : 12f, 12f);
        info.offsetMax = new Vector2(tight ? -8f : -12f, -6f);
        var income = txtIncome.rectTransform;
        income.offsetMin = new Vector2(tight ? 76f : 84f, income.offsetMin.y);
        income.sizeDelta = new Vector2(income.sizeDelta.x, 76f);
        ((RectTransform)btnBuild.transform).sizeDelta = new Vector2(((RectTransform)btnBuild.transform).sizeDelta.x, 84f);
    }

    public void Refresh(float coins, bool full, float price)
    {
        bool can = !full && coins >= price;
        btnBuild.interactable = can;
        btnImage.sprite = can ? spriteEnabled : spriteDisabled;
        savedBar.gameObject.SetActive(!can && !full);
        savedBar.Set(coins / price, true);
        txtPrice.text = full ? "Full" : $"${UIAnim.Money(price)}";
    }
}

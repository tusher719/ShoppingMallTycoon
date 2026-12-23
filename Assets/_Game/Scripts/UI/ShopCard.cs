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

    public ShopData Data { get; private set; }

    public void Setup(ShopData data, float levelMultiplier, Action<ShopData> onBuild)
    {
        Data = data;
        icon.sprite = data.shopIcon;
        txtName.text = data.shopName;
        txtIncome.text = $"+${data.baseIncome * levelMultiplier:F0} / 5s";
        btnBuild.onClick.AddListener(() => onBuild(data));
    }

    public void Refresh(float coins, bool full)
    {
        bool can = !full && coins >= Data.baseCost;
        btnBuild.interactable = can;
        btnImage.sprite = can ? spriteEnabled : spriteDisabled;
        txtPrice.text = full ? "Full" : $"${Data.baseCost:F0}";
    }
}

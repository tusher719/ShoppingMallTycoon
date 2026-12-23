// Assets/_Game/Scripts/UI/ShopListRow.cs
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// One shop, or the gate, in the My Shops window.
public class ShopListRow : MonoBehaviour
{
    [SerializeField] private Button btnShow;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private TextMeshProUGUI txtState;
    [SerializeField] private UIProgressBar levelBar;
    [SerializeField] private UIHold upgrade;
    [SerializeField] private Button btnUpgrade;
    [SerializeField] private TextMeshProUGUI txtPrice;
    [SerializeField] private UIProgressBar savedBar;
    [SerializeField] private Sprite spriteEnabled;
    [SerializeField] private Sprite spriteDisabled;

    private IUpgradeTarget _target;

    public static int WaitingAt(IUpgradeTarget t) => t is ShopController s ? s.Waiting : GateController.Instance.Waiting;

    public void Setup(Action<IUpgradeTarget> onShow)
    {
        btnShow.onClick.AddListener(() => onShow(_target));
        upgrade.OnAct += () => { if (_target.Upgrade()) Refresh(); };
    }

    public void Bind(IUpgradeTarget target)
    {
        _target = target;
        icon.sprite = target.Icon;
        txtName.text = target.Title;
        levelBar.Set((float)target.Level / target.MaxLevel, true);
    }

    public void Refresh()
    {
        bool max = _target.Level >= _target.MaxLevel;
        float coins = EconomyManager.Instance.CurrentCoins, cost = _target.UpgradeCost;
        bool can = !max && coins >= cost;
        int waiting = WaitingAt(_target);
        txtLevel.text = max ? "Max level" : $"Level {_target.Level} / {_target.MaxLevel}";
        txtState.text = $"${UIAnim.Money(_target.EarningPerMinute)}/min" + (waiting > 0 ? $"   <color=#E8730C>{waiting} waiting</color>" : "");
        levelBar.Set((float)_target.Level / _target.MaxLevel);
        btnUpgrade.interactable = can;
        btnUpgrade.image.sprite = can ? spriteEnabled : spriteDisabled;
        txtPrice.text = max ? "Max" : $"${UIAnim.Money(cost)}";
        savedBar.gameObject.SetActive(!can && !max);
        savedBar.Set(coins / cost, true);
    }
}

// Assets/_Game/Scripts/UI/MissionRow.cs
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// One mission or award in the missions window.
public class MissionRow : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI txtTitle;
    [SerializeField] private TextMeshProUGUI txtProgress;
    [SerializeField] private UIProgressBar bar;
    [SerializeField] private Button btnClaim;
    [SerializeField] private Image btnImage;
    [SerializeField] private TextMeshProUGUI txtReward;
    [SerializeField] private GameObject doneMark;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Sprite spriteClaim;
    [SerializeField] private Sprite spriteLocked;

    private string _reward;

    public void Setup(Mission mission, Sprite sprite, Action onClaim) =>
        Setup(mission.Title, $"${UIAnim.Money(mission.rewardCoins)}" + (mission.rewardGems > 0 ? $"\n+{mission.rewardGems} gems" : ""), sprite, onClaim);

    public void SetText(string title, string reward) { txtTitle.text = title; _reward = reward; }

    public void Setup(string title, string reward, Sprite sprite, Action onClaim)
    {
        icon.sprite = sprite;
        SetText(title, reward);
        btnClaim.onClick.AddListener(() => onClaim());
    }

    public void Show(bool done, bool current, float now, float goal)
    {
        bool claim = current && now >= goal;
        if (done) now = goal;
        txtProgress.text = $"{UIAnim.Money(now)} / {UIAnim.Money(goal)}";
        bar.Set(goal > 0f ? now / goal : 1f);
        doneMark.SetActive(done);
        btnClaim.gameObject.SetActive(!done);
        btnClaim.interactable = claim;
        btnImage.sprite = claim ? spriteClaim : spriteLocked;
        txtReward.text = claim ? "Claim" : _reward;
        group.alpha = done || current ? 1f : 0.6f;
    }
}

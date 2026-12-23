// Assets/_Game/Scripts/UI/MissionCard.cs
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// One of the small mission cards under the top bar.
public class MissionCard : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image back;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI txtTitle;
    [SerializeField] private TextMeshProUGUI txtProgress;
    [SerializeField] private UIProgressBar bar;
    [SerializeField] private Color normal = Color.white;
    [SerializeField] private Color claim = new Color(1f, 0.87f, 0.4f);

    public int Index { get; private set; } = -1;

    public void Setup(Action<MissionCard> onTap) => button.onClick.AddListener(() => onTap(this));

    public void Show(int index, Mission mission, Sprite sprite, float now, float goal)
    {
        bool changed = index != Index, done = now >= goal;
        Index = index;
        gameObject.SetActive(true);
        icon.sprite = sprite;
        back.color = done ? claim : normal;
        txtTitle.text = mission.Title;
        txtProgress.text = done ? $"Claim ${UIAnim.Money(mission.rewardCoins)}" : $"{UIAnim.Money(now)}/{UIAnim.Money(goal)}";
        bar.gameObject.SetActive(!done);
        bar.Set(goal > 0f ? now / goal : 1f, changed);
        transform.localScale = Vector3.one * (done ? 1f + Mathf.PingPong(Time.unscaledTime * 0.1f, 0.03f) : 1f);
    }

    public void Hide() { Index = -1; gameObject.SetActive(false); }
}

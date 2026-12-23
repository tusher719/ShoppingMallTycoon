// Assets/_Game/Scripts/UI/RushHourUI.cs
using UnityEngine;

/// Banner with a countdown bar during rush hour.
public class RushHourUI : MonoBehaviour
{
    [SerializeField] private GameObject banner;
    [SerializeField] private UIProgressBar timeBar;
    private float _left, _duration;

    void Awake() => banner.SetActive(false);
    void OnEnable() { RushHourManager.OnRushStart += Begin; RushHourManager.OnRushEnd += End; }
    void OnDisable() { RushHourManager.OnRushStart -= Begin; RushHourManager.OnRushEnd -= End; }

    private void Begin(float duration)
    {
        _left = _duration = duration;
        banner.SetActive(true);
    }

    private void End() => banner.SetActive(false);

    void Update()
    {
        if (!banner.activeSelf) return;
        _left -= Time.deltaTime;
        timeBar.Set(_left / _duration, true);
    }
}

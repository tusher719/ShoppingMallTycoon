// Assets/_Game/Scripts/Level/RushHourManager.cs
using System;
using System.Collections;
using UnityEngine;

/// Every so often the mall gets crowded: more visitors, faster shopping, guaranteed tips.
public class RushHourManager : MonoBehaviour
{
    [SerializeField] private float firstDelay = 30f;    // counted from the first shop
    [SerializeField] private float interval = 45f;
    [SerializeField] private float duration = 15f;
    [SerializeField] private float speedMultiplier = 1.6f;

    public static bool IsActive { get; private set; }
    public static event Action<float> OnRushStart;      // duration
    public static event Action OnRushEnd;

    IEnumerator Start()
    {
        Stop();
        while (ShopController.Built.Count == 0) yield return null;
        yield return new WaitForSeconds(firstDelay);
        while (true)
        {
            IsActive = true;
            CustomerController.SpeedMultiplier = speedMultiplier;
            CustomerSpawner.BonusCustomers = Mathf.CeilToInt(LevelManager.Instance.Data.maxCustomers * 0.5f);
            AudioManager.Instance?.PlaySFX("sfx_rush");
            OnRushStart?.Invoke(duration);
            yield return new WaitForSeconds(duration);
            Stop();
            OnRushEnd?.Invoke();
            yield return new WaitForSeconds(interval);
        }
    }

    void OnDestroy() => Stop();

    private static void Stop()
    {
        IsActive = false;
        CustomerController.SpeedMultiplier = 1f;
        CustomerSpawner.BonusCustomers = 0;
    }
}

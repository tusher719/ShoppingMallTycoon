// Assets/_Game/Scripts/Level/SatisfactionManager.cs
using System;
using UnityEngine;

/// Mall happiness: a running average of how customers rate their visits.
[DefaultExecutionOrder(-50)]
public class SatisfactionManager : MonoBehaviour
{
    public static SatisfactionManager Instance { get; private set; }

    [SerializeField] private float startValue = 75f;
    [SerializeField, Range(0.01f, 0.3f)] private float weightPerRating = 0.05f;

    public static event Action<float> OnSatisfactionChanged;

    public float Satisfaction { get; private set; }

    /// How many people want to come: 0.5 (nobody likes it) to 1.15 (everyone recommends it)
    public float Appeal => Mathf.Lerp(0.5f, 1.15f, Satisfaction / 100f);

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
        Satisfaction = startValue;
    }

    void OnEnable() => CustomerController.OnRated += HandleRating;
    void OnDisable() => CustomerController.OnRated -= HandleRating;

    public void Restore(float value) => Satisfaction = value;

    private void HandleRating(float score)
    {
        Satisfaction = Mathf.Lerp(Satisfaction, score, weightPerRating);
        OnSatisfactionChanged?.Invoke(Satisfaction);
    }
}

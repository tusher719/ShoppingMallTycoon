// Assets/_Game/Scripts/Level/LevelManager.cs
using UnityEngine;
using System;

[DefaultExecutionOrder(-100)]
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private LevelData levelData;
    [SerializeField] private LevelCatalog catalog;

    public LevelData Data => levelData;
    public LevelCatalog Catalog => catalog;
    public int CurrentLevelIndex => levelData != null ? levelData.levelNumber - 1 : 0;  // Level 1 = index 0

    public static event Action<int> OnLevelComplete;  // passes star count

    private bool _levelComplete = false;
    public bool IsComplete => _levelComplete;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
        ShopController.IncomeBoost = 1f;
        Time.timeScale = 1f;
    }

    void OnEnable()
    {
        LevelObjectiveManager.OnAllObjectivesComplete += HandleObjectivesComplete;
    }

    void OnDisable()
    {
        LevelObjectiveManager.OnAllObjectivesComplete -= HandleObjectivesComplete;
    }

    private void HandleObjectivesComplete()
    {
        if (_levelComplete) return;
        _levelComplete = true;

        int stars = CalculateStars();

        // Listeners run first so they can still see the previous best star count
        OnLevelComplete?.Invoke(stars);

        // Replaying a level must never lower the saved progress
        string starKey = $"save_stars_{CurrentLevelIndex}";
        PlayerPrefs.SetInt(starKey, Mathf.Max(stars, PlayerPrefs.GetInt(starKey, 0)));
        PlayerPrefs.SetInt("save_level", Mathf.Max(CurrentLevelIndex + 1, PlayerPrefs.GetInt("save_level", 0)));
        PlayerPrefs.Save();
    }

    private int CalculateStars()
    {
        return StarsFor(SatisfactionManager.Instance.Satisfaction);
    }

    public static int StarsFor(float happiness) => happiness >= HappinessFor(3) ? 3 : happiness >= HappinessFor(2) ? 2 : 1;

    /// Happiness needed for a number of stars.
    public static float HappinessFor(int stars) => stars switch { >= 3 => 80f, 2 => 50f, _ => 0f };

    public float GetIncomeMultiplier()
    {
        return Mathf.Pow(1.2f, CurrentLevelIndex);
    }
}

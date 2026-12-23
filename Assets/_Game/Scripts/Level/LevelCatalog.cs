// Assets/_Game/Scripts/Level/LevelCatalog.cs
using UnityEngine;

/// Ordered list of every level, plus read access to saved progress.
[CreateAssetMenu(fileName = "LevelCatalog", menuName = "MallTycoon/Level Catalog")]
public class LevelCatalog : ScriptableObject
{
    public LevelData[] levels;

    // save_level = index of the highest unlocked level
    public static int UnlockedIndex => PlayerPrefs.GetInt("save_level", 0);
    public static int GetStars(int index) => PlayerPrefs.GetInt($"save_stars_{index}", 0);

    public bool IsPlayable(int index) =>
        index >= 0 && index < levels.Length && !levels[index].comingSoon && index <= UnlockedIndex;

    /// Highest level the player can currently play.
    public LevelData GetCurrentLevel()
    {
        for (int i = Mathf.Min(UnlockedIndex, levels.Length - 1); i > 0; i--)
            if (IsPlayable(i)) return levels[i];
        return levels[0];
    }
}

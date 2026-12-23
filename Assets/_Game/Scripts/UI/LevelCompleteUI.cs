// Assets/_Game/Scripts/UI/LevelCompleteUI.cs
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform rays;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite starOn;
    [SerializeField] private Sprite starOff;
    [SerializeField] private TextMeshProUGUI txtSubtitle;
    [SerializeField] private TextMeshProUGUI txtSatisfaction;
    [SerializeField] private TextMeshProUGUI txtMoneyEarned;
    [SerializeField] private TextMeshProUGUI txtGemReward;
    [SerializeField] private Button btnNext;
    [SerializeField] private TextMeshProUGUI txtNext;
    [SerializeField] private Button btnMap;
    [SerializeField] private Button btnReplay;
    [SerializeField] private LevelMapUI levelMap;

    void OnEnable() => LevelManager.OnLevelComplete += Show;
    void OnDisable() => LevelManager.OnLevelComplete -= Show;

    void Start()
    {
        btnNext.onClick.AddListener(GoNext);
        btnMap.onClick.AddListener(() => levelMap.Open());
        btnReplay.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
        panel.SetActive(false);
    }

    void Update()
    {
        if (panel.activeSelf) rays.Rotate(0f, 0f, -20f * Time.unscaledDeltaTime);
    }

    private LevelData NextLevel()
    {
        LevelData[] levels = LevelManager.Instance.Catalog.levels;
        int next = LevelManager.Instance.CurrentLevelIndex + 1;
        return next < levels.Length && !levels[next].comingSoon ? levels[next] : null;
    }

    private void GoNext()
    {
        LevelData next = NextLevel();
        if (next != null) SceneManager.LoadScene(next.sceneName);
        else levelMap.Open();
    }

    private void Show(int starCount) => StartCoroutine(ShowRoutine(starCount));

    private IEnumerator ShowRoutine(int starCount)
    {
        yield return new WaitForSeconds(0.8f);

        LevelData level = LevelManager.Instance.Data;
        LevelData[] all = LevelManager.Instance.Catalog.levels;
        bool upcoming = level.levelNumber < all.Length && all[level.levelNumber].comingSoon;
        txtSubtitle.text = upcoming ? $"Every open mall is yours! {all[level.levelNumber].levelName} is coming soon."
            : NextLevel() == null ? "All malls are open. The city is yours!" : $"Level {level.levelNumber} - {level.levelName}";
        txtSatisfaction.text = $"{SatisfactionManager.Instance.Satisfaction:F0}%";
        txtMoneyEarned.text = $"${UIAnim.Money(LevelObjectiveManager.Instance.MoneyEarned)}";
        txtGemReward.text = $"+{GemManager.Instance.LastLevelReward}";
        txtNext.text = NextLevel() != null ? "Next Level" : "City Map";
        if (NextLevel() == null)
        {
            // The big button already opens the map, so the small one would be a duplicate
            btnMap.gameObject.SetActive(false);
            var replay = (RectTransform)btnReplay.transform;
            replay.anchoredPosition = new Vector2(0f, replay.anchoredPosition.y);
        }
        foreach (var s in stars) s.sprite = starOff;
        panel.SetActive(true);

        for (int i = 0; i < Mathf.Min(starCount, stars.Length); i++)
        {
            yield return new WaitForSeconds(0.35f);
            stars[i].sprite = starOn;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f)
            {
                stars[i].transform.localScale = Vector3.one * UIAnim.EaseOutBack(0.3f, 1f, t);
                yield return null;
            }
            stars[i].transform.localScale = Vector3.one;
        }
    }
}

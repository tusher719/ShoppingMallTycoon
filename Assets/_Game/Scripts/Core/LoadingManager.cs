using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private UIProgressBar progressBar;
    [SerializeField] private TextMeshProUGUI loadingText;

    [Header("Levels")]
    [SerializeField] private LevelCatalog catalog;

    private const string KEY_ONBOARDED = "save_onboarded";
    private const string SCENE_ONBOARDING = "Onboarding";

    void Start()
    {
        Application.targetFrameRate = 60;  // Android defaults to 30
        StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        // Returning players continue at their highest unlocked level
        string targetScene = PlayerPrefs.GetInt(KEY_ONBOARDED, 0) == 1
            ? catalog.GetCurrentLevel().sceneName
            : SCENE_ONBOARDING;

        AsyncOperation op = SceneManager.LoadSceneAsync(targetScene);
        op.allowSceneActivation = false;

        float displayProgress = 0f;

        while (!op.isDone)
        {
            // Unity caps at 0.9 until allowSceneActivation = true
            float targetProgress = Mathf.Clamp01(op.progress / 0.9f);
            displayProgress = Mathf.MoveTowards(displayProgress, targetProgress, Time.deltaTime * 0.8f);

            progressBar.Set(displayProgress, true);
            loadingText.text = $"Loading... {Mathf.RoundToInt(displayProgress * 100)}%";

            if (op.progress >= 0.9f && displayProgress >= 0.99f)
            {
                progressBar.Set(1f, true);
                yield return new WaitForSeconds(0.3f);
                op.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}

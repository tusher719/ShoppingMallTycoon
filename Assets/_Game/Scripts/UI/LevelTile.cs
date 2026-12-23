// Assets/_Game/Scripts/UI/LevelTile.cs
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// One row in the level map.
public class LevelTile : MonoBehaviour
{
    [SerializeField] private Image badge;
    [SerializeField] private TextMeshProUGUI txtNumber;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtStatus;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite starOn;
    [SerializeField] private Sprite starOff;
    [SerializeField] private Button btnPlay;
    [SerializeField] private TextMeshProUGUI txtPlay;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Color badgeOpen = Color.blue;
    [SerializeField] private Color badgeLocked = Color.grey;

    public void Setup(LevelData level, bool playable, bool current, int starCount)
    {
        txtNumber.text = level.levelNumber.ToString();
        txtNumber.gameObject.SetActive(playable);
        lockIcon.SetActive(!playable);
        badge.color = playable ? badgeOpen : badgeLocked;
        txtName.text = level.levelName;

        txtStatus.gameObject.SetActive(!playable);
        txtStatus.text = level.comingSoon ? "Coming soon" : $"Finish Level {level.levelNumber - 1} to unlock";
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].gameObject.SetActive(playable);
            stars[i].sprite = i < starCount ? starOn : starOff;
        }

        btnPlay.gameObject.SetActive(playable);
        txtPlay.text = current ? "Restart" : "Play";
        btnPlay.onClick.RemoveAllListeners();
        bool sure = false;
        btnPlay.onClick.AddListener(() =>
        {
            // Restarting throws the running mall away, so ask once
            if (current && !sure) { sure = true; txtPlay.text = "Sure?"; return; }
            if (current) RunSave.Discard();
            SceneManager.LoadScene(level.sceneName);
        });
        group.alpha = playable ? 1f : 0.7f;
    }
}

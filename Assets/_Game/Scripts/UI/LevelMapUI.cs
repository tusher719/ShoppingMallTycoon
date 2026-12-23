// Assets/_Game/Scripts/UI/LevelMapUI.cs
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// City map with one mall per level. Tapping a mall shows it in the card at the bottom.
public class LevelMapUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button btnOpen;
    [SerializeField] private Button btnClose;
    [SerializeField] private TextMeshProUGUI txtStars;

    [Header("Map")]
    [SerializeField] private ScrollRect scroll;
    [SerializeField] private LevelNode[] nodes;     // same order as the level catalog
    [SerializeField] private RectTransform pin;     // stands on the running level
    [SerializeField] private float pinHeight = 120f;
    [SerializeField] private RectTransform[] clouds;

    [Header("Card")]
    [SerializeField] private Image imgMall;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtStatus;
    [SerializeField] private TextMeshProUGUI txtShops;
    [SerializeField] private Image[] shopIcons;
    [SerializeField] private Button btnPlay;
    [SerializeField] private Image btnPlayImage;
    [SerializeField] private TextMeshProUGUI txtPlay;
    [SerializeField] private Sprite spritePlay;
    [SerializeField] private Sprite spriteLocked;
    [SerializeField] private Button btnRestart;
    [SerializeField] private TextMeshProUGUI txtRestart;

    private LevelCatalog _catalog;
    private Vector2 _pinHome;
    private Vector2[] _cloudHomes;
    private int _selected;
    private bool _sure;

    void Start()
    {
        _catalog = LevelManager.Instance.Catalog;
        btnOpen.onClick.AddListener(Open);
        btnClose.onClick.AddListener(() => panel.SetActive(false));
        btnPlay.onClick.AddListener(Play);
        btnRestart.onClick.AddListener(Restart);
        for (int i = 0; i < nodes.Length; i++)
        {
            int index = i;
            nodes[i].button.onClick.AddListener(() => Select(index));
        }
        _cloudHomes = System.Array.ConvertAll(clouds, c => c.anchoredPosition);
        panel.SetActive(false);
    }

    void Update()
    {
        if (!panel.activeSelf) return;
        float t = Time.unscaledTime;
        pin.anchoredPosition = _pinHome + Vector2.up * (Mathf.Abs(Mathf.Sin(t * 3f)) * 22f);
        for (int i = 0; i < clouds.Length; i++)
            clouds[i].anchoredPosition = _cloudHomes[i] + Vector2.right * (Mathf.Sin(t * 0.5f + i * 2f) * 26f);
    }

    public void Open()
    {
        int current = LevelManager.Instance.CurrentLevelIndex, stars = 0, possible = 0;
        for (int i = 0; i < nodes.Length; i++)
        {
            nodes[i].Setup(_catalog.levels[i], _catalog.IsPlayable(i), LevelCatalog.GetStars(i));
            stars += LevelCatalog.GetStars(i);
            if (!_catalog.levels[i].comingSoon) possible += 3;
        }
        txtStars.text = $"{stars}/{possible}";
        _pinHome = ((RectTransform)nodes[current].transform).anchoredPosition + Vector2.up * pinHeight;

        // A finished level points at the next one
        int focus = LevelManager.Instance.IsComplete && _catalog.IsPlayable(current + 1) ? current + 1 : current;
        panel.SetActive(true);
        Select(focus);
        ScrollTo((RectTransform)nodes[focus].transform);
    }

    private void ScrollTo(RectTransform node)
    {
        Canvas.ForceUpdateCanvases();
        float view = scroll.viewport.rect.height, hidden = scroll.content.rect.height - view;
        float top = -node.anchoredPosition.y - view * 0.45f;
        scroll.StopMovement();
        scroll.verticalNormalizedPosition = hidden <= 0f ? 1f : 1f - Mathf.Clamp01(top / hidden);
    }

    private void Select(int index)
    {
        _selected = index;
        _sure = false;
        for (int i = 0; i < nodes.Length; i++) nodes[i].Select(i == index);

        LevelData level = _catalog.levels[index];
        bool playable = _catalog.IsPlayable(index), current = index == LevelManager.Instance.CurrentLevelIndex;
        RunSave.RunData run = playable ? RunSave.Peek(index) : null;

        imgMall.sprite = nodes[index].Picture;
        txtName.text = $"Level {level.levelNumber}: {level.levelName}";
        txtStatus.text = level.comingSoon ? "This mall opens in a later update"
            : !playable ? $"Finish Level {level.levelNumber - 1} to unlock"
            : current ? "You are here"
            : run != null ? $"Still open: {run.shops.Count} of {level.maxShops} shops"
            : LevelCatalog.GetStars(index) > 0 ? "Finished. Play again for more stars" : "Ready to open";

        txtShops.gameObject.SetActive(!level.comingSoon);
        txtShops.text = $"{level.maxShops} shops";
        for (int i = 0; i < shopIcons.Length; i++)
        {
            bool used = i < level.shops.Length;
            shopIcons[i].gameObject.SetActive(used);
            if (used) shopIcons[i].sprite = level.shops[i].shopIcon;
        }

        btnPlay.interactable = playable;
        btnPlayImage.sprite = playable ? spritePlay : spriteLocked;
        txtPlay.text = level.comingSoon ? "Coming soon" : !playable ? "Locked" : current || run != null ? "Continue" : "Play";
        btnRestart.gameObject.SetActive(current);
        txtRestart.text = "Restart";
    }

    private void Play()
    {
        if (_selected == LevelManager.Instance.CurrentLevelIndex) panel.SetActive(false);
        else SceneManager.LoadScene(_catalog.levels[_selected].sceneName);
    }

    private void Restart()
    {
        // Restarting throws the running mall away, so ask once
        if (!_sure) { _sure = true; txtRestart.text = "Sure?"; return; }
        RunSave.Discard();
        SceneManager.LoadScene(_catalog.levels[_selected].sceneName);
    }
}

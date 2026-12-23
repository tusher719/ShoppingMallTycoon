// Assets/_Game/Scripts/Level/TutorialManager.cs
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// First visit: the story, then a guide that waits until the player has really done each step.
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private StoryUI story;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private Image dim;
    [SerializeField] private Button btnContinue;
    [SerializeField] private GameObject continueHint;
    [SerializeField] private RectTransform messageBox;
    [SerializeField] private RectTransform arrowRect;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Button btnHelp;

    [Header("Arrow targets")]
    [SerializeField] private RectTransform buildBar;
    [SerializeField] private RectTransform upgradeButton;
    [SerializeField] private RectTransform nextButton;
    [SerializeField] private RectTransform missionBar;
    [SerializeField] private RectTransform happinessChip;
    [SerializeField] private RectTransform shopsButton;

    [Header("Debug")]
    [Tooltip("Show story and guide on every start. Keep off for release.")]
    [SerializeField] private bool alwaysShowTutorial = false;

    private const string KEY_DONE = "save_guide_done";

    private class Step
    {
        public string text;
        public Func<Vector3?> arrow;    // screen position to point at
        public Func<bool> done;         // empty = tap to continue
    }

    private Step[] _steps;
    private int _step = -1;
    private bool _paid, _opened, _upgraded;
    private float _boxHome;     // normal anchored height of the message box
    private float _shownFor;
    private UpgradeUI _sheet;

    public bool IsRunning => story.IsOpen || tutorialPanel.activeSelf;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        _boxHome = messageBox.anchoredPosition.y;
        _steps = new[]
        {
            new Step { text = "Welcome, boss! An empty mall needs a shop. Build your first one.", arrow = () => Above(buildBar), done = () => ShopController.Built.Count > 0 },
            new Step { text = "Visitors get a ticket at the gate, then look for your shop. The ring shows the seconds left. Wait for the first sale!", arrow = FirstShop, done = () => _paid },
            new Step { text = "Money! Now tap your shop.", arrow = FirstShop, done = () => _opened },
            new Step { text = "Upgrade it. A better shop earns more, works faster and attracts more visitors. Hold the button to keep upgrading.", arrow = () => _sheet.IsOpen ? Above(upgradeButton) : FirstShop(), done = () => _upgraded },
            new Step { text = "At levels 5, 10, 15 and 20 the shop grows and serves more people at once.", arrow = () => null },
            new Step { text = "The arrows take you to the next shop, and to the gate. Upgrade the gate for faster entry, more lanes and more visitors.", arrow = () => _sheet.IsOpen ? Above(nextButton) : null },
            new Step { text = "My Shops shows every shop in one list. Upgrade them there and see which one is busy.", arrow = () => Below(shopsButton) },
            new Step { text = "Long waits and weak shops make visitors unhappy. Unhappy visitors stay away, so watch this number.", arrow = () => Below(happinessChip) },
            new Step { text = "These are your missions. Finish one and tap it to claim the reward. Good luck!", arrow = () => Below(missionBar) },
        };
        btnContinue.onClick.AddListener(() => { if (_steps[_step].done == null && _shownFor > 0.5f) NextStep(); });
        btnHelp.onClick.AddListener(Replay);
    }

    void OnEnable()
    {
        CustomerController.OnPaid += HandlePaid;
        ShopController.OnShopUpgraded += HandleUpgraded;
        UpgradeUI.OnOpened += HandleOpened;
    }

    void OnDisable()
    {
        CustomerController.OnPaid -= HandlePaid;
        ShopController.OnShopUpgraded -= HandleUpgraded;
        UpgradeUI.OnOpened -= HandleOpened;
    }

    void Start()
    {
        _sheet = FindFirstObjectByType<UpgradeUI>();
        tutorialPanel.SetActive(false);
        if (alwaysShowTutorial || PlayerPrefs.GetInt(KEY_DONE, 0) == 0) Replay();
    }

    /// Story and guide from the start, also used by the Help button.
    public void Replay()
    {
        _step = -1;
        tutorialPanel.SetActive(false);
        // Players who already have shops only need the reading steps
        _paid = _opened = _upgraded = ShopController.Built.Count > 0;
        story.Play(NextStep);
    }

    private void HandlePaid(CustomerController c, float amount) => _paid = true;
    private void HandleUpgraded(ShopController s) => _upgraded = true;
    private void HandleOpened() { if (_step >= 2) _opened = true; }

    private void NextStep()
    {
        do _step++;
        while (_step < _steps.Length && _steps[_step].done != null && _steps[_step].done());

        if (_step >= _steps.Length) { Complete(); return; }

        Step s = _steps[_step];
        bool waits = s.done != null;
        tutorialPanel.SetActive(true);
        messageText.text = s.text;
        continueHint.SetActive(!waits);
        dim.raycastTarget = !waits;     // while waiting for an action the game stays playable
        dim.color = new Color(dim.color.r, dim.color.g, dim.color.b, waits ? 0f : 0.5f);
        _shownFor = 0f;
        messageBox.anchoredPosition = new Vector2(messageBox.anchoredPosition.x, _boxHome);
        messageBox.gameObject.SetActive(false);
        messageBox.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!tutorialPanel.activeSelf) return;
        _shownFor += Time.unscaledDeltaTime;
        Step s = _steps[_step];
        if (s.done != null && s.done()) { NextStep(); return; }

        Vector3? target = s.arrow();
        arrowRect.gameObject.SetActive(target.HasValue);
        if (!target.HasValue) return;
        bool pointsUp = target.Value.y > Screen.height * 0.6f;
        float scale = arrowRect.lossyScale.y;
        float bob = (Mathf.Sin(Time.unscaledTime * 6f) + 1f) * 14f * scale;
        float gap = arrowRect.rect.height * scale * 0.6f + bob;
        arrowRect.position = target.Value + Vector3.up * (pointsUp ? -gap : gap);
        if (pointsUp)   // the box makes room when the arrow reaches down to it
        {
            float top = target.Value.y - (arrowRect.rect.height * 1.2f + 28f) * scale;
            messageBox.anchoredPosition = new Vector2(messageBox.anchoredPosition.x, _boxHome);
            Vector3 p = messageBox.position;    // pivot is the top edge
            messageBox.position = new Vector3(p.x, Mathf.Min(p.y, top), p.z);
        }
        arrowRect.localRotation = Quaternion.Euler(0f, 0f, pointsUp ? 180f : 0f);  // sprite points down
    }

    private static Vector3 Edge(RectTransform rt, bool top)
    {
        var c = new Vector3[4];
        rt.GetWorldCorners(c);
        return new Vector3((c[0].x + c[2].x) * 0.5f, top ? c[1].y : c[0].y, 0f);
    }

    private static Vector3? Above(RectTransform rt) => Edge(rt, true);
    private static Vector3? Below(RectTransform rt) => Edge(rt, false);

    private static Vector3? FirstShop()
    {
        if (ShopController.Built.Count == 0) return null;
        Vector3 p = Camera.main.WorldToScreenPoint(ShopController.Built[0].transform.position + Vector3.up * 4f);
        // The guide's own message box sits at the top; keep the arrow below it
        return new Vector3(p.x, Mathf.Min(p.y, Screen.height * 0.59f), 0f);
    }

    private void Complete()
    {
        tutorialPanel.SetActive(false);
        PlayerPrefs.SetInt(KEY_DONE, 1);
        PlayerPrefs.Save();
    }
}

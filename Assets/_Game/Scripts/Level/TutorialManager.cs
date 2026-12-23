using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private RectTransform arrowRect;
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Step Targets (empty = no arrow)")]
    [SerializeField] private RectTransform[] stepTargets = new RectTransform[4];

    [Header("Debug")]
    [Tooltip("Show the tutorial on every start. Keep off for release.")]
    [SerializeField] private bool alwaysShowTutorial = false;

    private readonly string[] messages = new string[]
    {
        "Tap here to build your first shop!",
        "Customers walk in and spend money at your shops.",
        "Tap a shop to upgrade it and earn more.",
        "Finish every mission to complete the level!"
    };

    private int currentStep = 0;
    private bool tutorialActive = false;
    private bool inputBlocked = false;

    private Vector3 _arrowBase;
    private float _arrowDir;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        if (alwaysShowTutorial || PlayerPrefs.GetInt("save_tutorial_done", 0) == 0)
            StartTutorial();
        else
            tutorialPanel.SetActive(false);
    }

    public void StartTutorial()
    {
        currentStep = 0;
        tutorialActive = true;
        tutorialPanel.SetActive(true);
        ShowStep(currentStep);
    }

    void ShowStep(int step)
    {
        messageText.text = messages[step];

        RectTransform target = step < stepTargets.Length ? stepTargets[step] : null;
        arrowRect.gameObject.SetActive(target != null);
        if (target != null)
        {
            // Point at the target from whichever side faces the screen center
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            bool above = (corners[0].y + corners[1].y) * 0.5f < Screen.height * 0.5f;
            float gap = arrowRect.rect.height * arrowRect.lossyScale.y * 0.7f;
            _arrowDir = above ? 1f : -1f;
            _arrowBase = new Vector3((corners[0].x + corners[3].x) * 0.5f,
                above ? corners[1].y + gap : corners[0].y - gap, 0f);
            arrowRect.localRotation = Quaternion.Euler(0f, 0f, above ? 0f : 180f);  // sprite points down
        }

        // Block input briefly to prevent accidental skip
        StartCoroutine(UnblockInputAfterDelay(0.5f));
    }

    void Update()
    {
        if (tutorialActive && arrowRect.gameObject.activeSelf)
        {
            float bob = (Mathf.Sin(Time.unscaledTime * 6f) + 1f) * 14f * arrowRect.lossyScale.y;
            arrowRect.position = _arrowBase + Vector3.up * (_arrowDir * bob);
        }

        if (!tutorialActive || inputBlocked) return;

        bool tapped = false;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            tapped = true;
#endif

#if UNITY_ANDROID || UNITY_IOS
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            tapped = true;
#endif

        if (tapped) NextStep();
    }

    void NextStep()
    {
        currentStep++;

        if (currentStep >= messages.Length)
        {
            CompleteTutorial();
        }
        else
        {
            inputBlocked = true;
            ShowStep(currentStep);
        }
    }

    void CompleteTutorial()
    {
        tutorialActive = false;
        tutorialPanel.SetActive(false);
        PlayerPrefs.SetInt("save_tutorial_done", 1);
        PlayerPrefs.Save();
    }

    IEnumerator UnblockInputAfterDelay(float delay)
    {
        inputBlocked = true;
        yield return new WaitForSeconds(delay);
        inputBlocked = false;
    }

    // Call this from other scripts if needed
    public void SkipTutorial()
    {
        CompleteTutorial();
    }
}

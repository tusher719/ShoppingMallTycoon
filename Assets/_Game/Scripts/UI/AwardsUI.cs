// Assets/_Game/Scripts/UI/AwardsUI.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Second tab of the missions window: goals that count over all malls and pay gems.
public class AwardsUI : MonoBehaviour
{
    [SerializeField] private Button tabLevel;
    [SerializeField] private Button tabAwards;
    [SerializeField] private Sprite spriteOn;
    [SerializeField] private Sprite spriteOff;
    [SerializeField] private GameObject viewLevel;
    [SerializeField] private GameObject viewAwards;
    [SerializeField] private GameObject badge;
    [SerializeField] private RectTransform content;
    [SerializeField] private MissionRow rowTemplate;
    [Tooltip("Same order as Awards.All")]
    [SerializeField] private Sprite[] icons;

    private readonly List<MissionRow> _rows = new();
    private float _timer;

    void Start()
    {
        tabLevel.onClick.AddListener(() => Show(false));
        tabAwards.onClick.AddListener(() => Show(true));
        for (int i = 0; i < Awards.All.Length; i++)
        {
            Award award = Awards.All[i];
            MissionRow row = Instantiate(rowTemplate, content);
            row.gameObject.SetActive(true);
            row.Setup("", "", icons[i], () => { if (Awards.Claim(award)) Refresh(); });
            _rows.Add(row);
        }
        Show(false);
    }

    void Update()
    {
        _timer -= Time.unscaledDeltaTime;
        if (_timer > 0f) return;
        _timer = 0.3f;
        badge.SetActive(Awards.AnyClaim);
        if (viewAwards.activeInHierarchy) Refresh();
    }

    public void Show(bool awards)
    {
        viewLevel.SetActive(!awards);
        viewAwards.SetActive(awards);
        tabLevel.image.sprite = awards ? spriteOff : spriteOn;
        tabAwards.image.sprite = awards ? spriteOn : spriteOff;
        if (!awards) return;
        Refresh();
        // Rewards that are ready go first; the order stays while the list is open
        int first = 0;
        for (int i = 0; i < _rows.Count; i++) if (Awards.All[i].CanClaim) _rows[i].transform.SetSiblingIndex(first++);
        content.anchoredPosition = Vector2.zero;
    }

    private void Refresh()
    {
        for (int i = 0; i < _rows.Count; i++)
        {
            Award a = Awards.All[i];
            _rows[i].SetText(a.Title, $"+{a.Gems}\ngems");
            _rows[i].Show(a.Done, !a.Done, a.Count, a.Goal);
        }
    }
}

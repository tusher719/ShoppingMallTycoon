// Assets/_Game/Scripts/UI/ShopListUI.cs
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// "My Shops": every shop and the gate in one list, with upgrades, sorting and the state of the mall.
public class ShopListUI : MonoBehaviour
{
    private enum Order { Cheapest, Level, Earning, Busy }
    private static readonly string[] OrderNames = { "Cheapest", "Lowest level", "Top earner", "Busiest" };

    [SerializeField] private GameObject window;
    [SerializeField] private Button btnClose;
    [Tooltip("Side button and the shop and happiness chips")]
    [SerializeField] private Button[] btnOpen;
    [SerializeField] private Button btnGate;        // visitor chip, leads to the gate

    [Header("State of the mall")]
    [SerializeField] private TextMeshProUGUI txtIncome;
    [SerializeField] private TextMeshProUGUI txtHappiness;
    [SerializeField] private TextMeshProUGUI txtNextStar;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite starOn;
    [SerializeField] private Sprite starOff;

    [Header("List")]
    [SerializeField] private Button btnSort;
    [SerializeField] private TextMeshProUGUI txtSort;
    [SerializeField] private TextMeshProUGUI txtCount;
    [SerializeField] private RectTransform content;
    [SerializeField] private ShopListRow rowTemplate;

    private readonly List<ShopListRow> _rows = new();
    private UpgradeUI _sheet;
    private Order _order;
    private float _timer;

    void Start()
    {
        _sheet = FindFirstObjectByType<UpgradeUI>();
        foreach (var b in btnOpen) b.onClick.AddListener(Open);
        btnGate.onClick.AddListener(() => _sheet.OpenPanel(GateController.Instance));
        btnClose.onClick.AddListener(() => window.SetActive(false));
        btnSort.onClick.AddListener(() => { _order = (Order)(((int)_order + 1) % OrderNames.Length); Sort(); });
        rowTemplate.gameObject.SetActive(false);
        window.SetActive(false);
    }

    void Update()
    {
        if (!window.activeSelf) return;
        _timer -= Time.unscaledDeltaTime;
        if (_timer > 0f) return;
        _timer = 0.2f;
        Refresh();
    }

    public void Open()
    {
        window.SetActive(true);
        Sort();
    }

    // Rows keep their place while the player upgrades; only opening and the sort button move them
    private void Sort()
    {
        IEnumerable<IUpgradeTarget> all = ShopController.Built.Cast<IUpgradeTarget>().Append(GateController.Instance);
        // Finished shops have nothing to do, so they go last
        List<IUpgradeTarget> list = (_order switch
        {
            Order.Cheapest => all.OrderBy(Finished).ThenBy(t => t.UpgradeCost),
            Order.Level => all.OrderBy(Finished).ThenBy(t => t.Level),
            Order.Earning => all.OrderByDescending(t => t.EarningPerMinute),
            _ => all.OrderByDescending(ShopListRow.WaitingAt)
        }).ToList();

        while (_rows.Count < list.Count)
        {
            ShopListRow row = Instantiate(rowTemplate, content);
            row.Setup(Show);
            _rows.Add(row);
        }
        for (int i = 0; i < _rows.Count; i++)
        {
            _rows[i].gameObject.SetActive(i < list.Count);
            if (i < list.Count) _rows[i].Bind(list[i]);
        }
        content.anchoredPosition = Vector2.zero;
        txtSort.text = $"Sort: {OrderNames[(int)_order]}";
        Refresh();
    }

    /// What all shops and the gate earned in the last minute.
    public static float TotalPerMinute()
    {
        float sum = GateController.Instance.EarningPerMinute;
        foreach (var s in ShopController.Built) sum += s.EarningPerMinute;
        return sum;
    }

    private static bool Finished(IUpgradeTarget t) => t.Level >= t.MaxLevel;

    private void Refresh()
    {
        float income = TotalPerMinute(), happy = SatisfactionManager.Instance.Satisfaction;
        txtIncome.text = $"${UIAnim.Money(income)}/min";
        txtHappiness.text = $"{happy:F0}%";
        int now = LevelManager.StarsFor(happy);
        for (int i = 0; i < stars.Length; i++) stars[i].sprite = i < now ? starOn : starOff;
        txtNextStar.text = now >= 3 ? "Stars right now" : $"Next star at {LevelManager.HappinessFor(now + 1):F0}%";
        txtCount.text = $"{ShopController.Built.Count} of {LevelManager.Instance.Data.maxShops} shops";
        foreach (var row in _rows) if (row.gameObject.activeSelf) row.Refresh();
    }

    private void Show(IUpgradeTarget target)
    {
        window.SetActive(false);
        _sheet.OpenPanel(target);
    }
}

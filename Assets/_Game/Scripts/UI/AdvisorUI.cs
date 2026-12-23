// Assets/_Game/Scripts/UI/AdvisorUI.cs
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Watches the mall and names its biggest problem. Tapping the tip leads to the fix.
public class AdvisorUI : MonoBehaviour
{
    [SerializeField] private Button tip;
    [SerializeField] private TextMeshProUGUI txtTip;
    [SerializeField] private RectTransform buildBar;
    [SerializeField] private float minimumTime = 8f;    // a tip stays readable at least this long
    [SerializeField] private float pause = 15f;         // quiet time between two tips

    private const string KEY_WISH = "save_tip_wish", KEY_COFFEE = "save_tip_coffee", KEY_FOOD = "save_tip_food";

    private readonly Dictionary<ShopController, float> _crowd = new();
    private readonly Dictionary<ShopData, float> _missed = new();
    private UpgradeUI _sheet;
    private IUpgradeTarget _target;
    private string _text;
    private float _timer, _shownFor;
    private float _explainWish, _explainCoffee, _explainFood, _quiet, _gateLine;

    void Awake() => tip.onClick.AddListener(Open);
    void OnEnable() { CustomerController.OnWishMissed += HandleMissed; CustomerController.OnWish += HandleWish; CustomerController.OnEnergized += HandleCoffee; CustomerController.OnFoodCombo += HandleFood; }
    void OnDisable() { CustomerController.OnWishMissed -= HandleMissed; CustomerController.OnWish -= HandleWish; CustomerController.OnEnergized -= HandleCoffee; CustomerController.OnFoodCombo -= HandleFood; }

    void Start()
    {
        _sheet = FindFirstObjectByType<UpgradeUI>();
        tip.gameObject.SetActive(false);
    }

    private void HandleMissed(ShopData type) => _missed[type] = _missed.GetValueOrDefault(type) + 1f;

    private void HandleWish(Transform visitor, Sprite icon)
    {
        if (PlayerPrefs.GetInt(KEY_WISH, 0) == 1) return;
        PlayerPrefs.SetInt(KEY_WISH, 1);
        _explainWish = 12f;
    }

    private void HandleCoffee()
    {
        if (PlayerPrefs.GetInt(KEY_COFFEE, 0) == 1) return;
        PlayerPrefs.SetInt(KEY_COFFEE, 1);
        _explainCoffee = 25f;
    }

    private void HandleFood(int combo)
    {
        if (PlayerPrefs.GetInt(KEY_FOOD, 0) == 1) return;
        PlayerPrefs.SetInt(KEY_FOOD, 1);
        _explainFood = 25f;
    }

    void Update()
    {
        _shownFor += Time.deltaTime;
        _explainWish -= Time.deltaTime;
        _explainCoffee -= Time.deltaTime;
        _explainFood -= Time.deltaTime;
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            _timer = 1f;
            Measure();
            _quiet -= 1f;
            string old = _text;
            if (old == null ? _quiet <= 0f : _shownFor >= minimumTime || Solved()) Decide();
            if (_text != old)
            {
                // A different tip waits a moment, so the player is not flooded
                if (old != null) { _text = null; _target = null; _quiet = pause; }
                _shownFor = 0f;
                txtTip.text = _text;
                tip.gameObject.SetActive(false);
            }
        }
        bool visible = _text != null && !_sheet.IsOpen && !TutorialManager.Instance.IsRunning;
        if (tip.gameObject.activeSelf != visible) tip.gameObject.SetActive(visible);
        // Stays right above the build bar, folded or not
        if (visible) ((RectTransform)tip.transform).anchoredPosition = new Vector2(0f, buildBar.anchoredPosition.y + buildBar.rect.height + 18f);
    }

    private void Measure()
    {
        foreach (var s in ShopController.Built)
            _crowd[s] = Mathf.Lerp(_crowd.GetValueOrDefault(s), s.Waiting, 0.12f);
        _gateLine = Mathf.Lerp(_gateLine, GateController.Instance.Waiting, 0.12f);
        foreach (var type in _missed.Keys.ToList()) _missed[type] *= 0.97f;     // old wishes fade
    }

    private bool Solved() => _target is ShopController s && s.Level >= s.MaxLevel;

    private void Decide()
    {
        _target = null;
        _text = null;
        if (LevelObjectiveManager.Instance.IsComplete || ShopController.Built.Count == 0) return;

        if (_explainWish > 0f) { _text = "Bubbles show which shop a visitor wants. The right shop earns 15% more!"; return; }

        if (_explainCoffee > 0f) { _text = "Coffee gives energy: visitors walk faster and visit one more shop!"; return; }

        if (_explainFood > 0f) { _text = "Food combo! Each shop visited before a meal adds 25% to the food bill."; return; }

        // 1. A type of shop that visitors ask for is missing
        bool hasPlot = ShopController.Built.Count < LevelManager.Instance.Data.maxShops;
        var wanted = _missed.Where(m => ShopController.CountOf(m.Key) == 0).OrderByDescending(m => m.Value).FirstOrDefault();
        if (hasPlot && wanted.Key != null && wanted.Value >= 2f) { _text = $"Visitors ask for a {wanted.Key.shopName}. Build one!"; return; }

        // 2. People keep waiting at one shop
        var busy = ShopController.Built.Where(s => s.Level < s.MaxLevel).OrderByDescending(s => _crowd.GetValueOrDefault(s)).FirstOrDefault();
        if (busy != null && _crowd.GetValueOrDefault(busy) > 1.1f)
        {
            _target = busy;
            _text = $"{busy.DisplayName} is crowded. Level {busy.NextMilestone} serves more people.";
            return;
        }

        // 3. A shop is far below what visitors expect
        int expected = LevelObjectiveManager.Instance.ExpectedShopLevel;
        var weak = ShopController.Built.OrderBy(s => s.Level).First();
        if (expected - weak.Level >= 3)
        {
            _target = weak;
            _text = $"Visitors expect level {expected}, but {weak.DisplayName} is only level {weak.Level}.";
            return;
        }

        // 4. A long line outside
        if (GateController.Instance.Level < GateController.Instance.MaxLevel && _gateLine > 3f)
        {
            _target = GateController.Instance;
            _text = "There is a long line at the gate. Upgrade it for faster entry.";
            return;
        }

        // 5. More people want to come than the gate allows
        var gate = GateController.Instance;
        if (gate.Level < gate.MaxLevel && CustomerSpawner.Demand > gate.Capacity + 1f)
        {
            _target = gate;
            _text = "The gate is full. Upgrade it to let more visitors in.";
        }
    }

    private void Open()
    {
        if (_target != null) _sheet.OpenPanel(_target);
        else { buildBar.GetComponent<BuildUI>().SetFolded(false); StartCoroutine(Pulse()); }
    }

    private IEnumerator Pulse()
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.5f)
        {
            buildBar.localScale = Vector3.one * (1f + Mathf.Sin(t * Mathf.PI) * 0.04f);
            yield return null;
        }
        buildBar.localScale = Vector3.one;
    }
}

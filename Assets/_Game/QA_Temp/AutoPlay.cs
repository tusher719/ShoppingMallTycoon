#if UNITY_EDITOR
// Temporary test driver. Plays story, guide and the levels through real UI raycasts, then restores the save.
using System; using System.Collections; using System.Collections.Generic; using System.Linq;
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.EventSystems; using UnityEngine.SceneManagement; using UnityEngine.UI;
public class AutoPlay : MonoBehaviour {
    const string SHOTS = "C:/Users/UseR/AppData/Local/Temp/claude/s/425276060538/scratchpad/shots14/";
    static readonly string[] AW = { "served", "shops", "upgrades", "vips", "tips", "stars" };
    static readonly string[] KEYS = new[] { "save_level", "save_gems", "save_guide_done", "save_tip_wish", "save_tip_coffee", "save_tip_food", "save_daily_date", "save_daily_day" }.Concat(Enumerable.Range(0, 6).Select(l => "save_stars_" + l)).Concat(AW.SelectMany(a => new[] { "save_life_" + a, "save_award_" + a })).Concat(Enumerable.Range(0, 6).SelectMany(l => new[] { "cust10", "cust5", "shop", "upgrade" }.Select(i => $"save_gem_{l}_{i}"))).ToArray();
    static readonly string[] SKEYS = Enumerable.Range(0, 6).Select(l => "save_run_" + l).ToArray();
    [MenuItem("MallTycoon/QA UI L5")] static void G5() => Go(5); [MenuItem("MallTycoon/QA Play L1")] static void G1() => Go(1); [MenuItem("MallTycoon/QA Play L3")] static void G3() => Go(3);
    static void Go(int l) { SessionState.SetInt("qa", l); EditorSceneManager.OpenScene($"Assets/_Game/Scenes/Level_0{l}.unity"); EditorApplication.EnterPlaymode(); }
    static int L; static readonly Dictionary<string, int> _save = new(); static readonly Dictionary<string, string> _ssave = new();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Boot() {
        L = SessionState.GetInt("qa", 0); if (L == 0) return; SessionState.SetInt("qa", 0); _save.Clear(); _ssave.Clear();
        foreach (var k in KEYS) if (PlayerPrefs.HasKey(k)) _save[k] = PlayerPrefs.GetInt(k); foreach (var k in SKEYS) if (PlayerPrefs.HasKey(k)) _ssave[k] = PlayerPrefs.GetString(k);
        foreach (var k in SKEYS) PlayerPrefs.DeleteKey(k); PlayerPrefs.DeleteKey("save_gems"); foreach (var a in AW) { PlayerPrefs.DeleteKey("save_life_" + a); PlayerPrefs.DeleteKey("save_award_" + a); }
        foreach (var k in new[] { "save_tip_wish", "save_tip_coffee", "save_tip_food", "save_guide_done" }) PlayerPrefs.SetInt(k, 1); PlayerPrefs.SetInt("save_level", 5); for (int l = 0; l < 5; l++) PlayerPrefs.SetInt("save_stars_" + l, 2);
        var g = new GameObject("AutoPlay"); DontDestroyOnLoad(g); g.AddComponent<AutoPlay>(); }
    int _tips, _vip, _angry, _happy, _rush, _blocked, _peak, _sat, _seated; bool _done; float _ticket;
    void Awake() {
        CustomerController.OnEmote += (t, e) => { if (e == CustomerController.Emote.Angry) _angry++; if (e == CustomerController.Emote.Happy) _happy++; if (e == CustomerController.Emote.Waiting) _seated++; };
        CustomerController.OnEnergized += () => _energy++; GateController.OnTicketSold += (p, a) => _ticket += a; RushHourManager.OnRushStart += d => _rush++; LevelObjectiveManager.OnMissionClaimed += () => Stats("CLAIM");
        LevelManager.OnLevelComplete += s => { _done = true; Log($"COMPLETE L{L} stars={s} t={Time.timeSinceLevelLoad:F0}s"); Stats("END"); };
        Application.logMessageReceived += (m, st, ty) => { if (ty == LogType.Exception || ty == LogType.Error) Log("FAIL " + m + " | " + st.Split('\n').FirstOrDefault()); }; }
    int _energy, _n, _list; void Check(string n, bool ok) => Log((ok ? "ok " : "FAIL ") + n);
    bool Visible(Transform x) { var v = x.GetComponentInParent<ScrollRect>().viewport; return RectTransformUtility.RectangleContainsScreenPoint(v, x.position); }
    Button In(string root, string n) => GameObject.Find(root)?.GetComponentsInChildren<Button>().FirstOrDefault(b => b.name == n);
    IEnumerator Tour() {
        var eco = EconomyManager.Instance; var lv = LevelManager.Instance.Data; yield return W(4f); Shot("1_start"); yield return W(.4f);
        eco.AddMoney(300); yield return W(.3f);
        Tap(Named("BtnFold")); yield return W(.6f); Shot("2_folded"); Check("fold", GameObject.Find("Cards") == null); yield return W(.3f); Tap(Named("BtnFold")); yield return W(.6f); Check("unfold", GameObject.Find("Cards") != null);
        eco.AddMoney(60000); yield return W(.2f);
        for (int i = 0; i < 9; i++) { var c = FindObjectsByType<ShopCard>(FindObjectsSortMode.None).Where(x => x.Data != null).OrderBy(x => ShopController.CountOf(x.Data)).First(); Tap(c.GetComponentInChildren<Button>()); yield return W(.25f); }
        Check("9 shops", ShopController.Built.Count == 9); Time.timeScale = 6; yield return new WaitForSeconds(70); Time.timeScale = 1; if (Named("BtnClaim") != null) Tap(Named("BtnClaim"));
        // hold to upgrade
        var ui = FindFirstObjectByType<UpgradeUI>(); var s = ShopController.Built[0]; ui.OpenPanel(s); yield return W(.5f); int l0 = s.Level; var ub = Named("BtnUpgrade"); var e = new PointerEventData(EventSystem.current); ExecuteEvents.Execute(ub.gameObject, e, ExecuteEvents.pointerDownHandler); yield return W(1.3f); ExecuteEvents.Execute(ub.gameObject, e, ExecuteEvents.pointerUpHandler); int l1 = s.Level; ExecuteEvents.Execute(ub.gameObject, e, ExecuteEvents.pointerClickHandler); Log($"hold {l0} -> {l1}, after release {s.Level}"); Check("hold", l1 > l0 + 2 && s.Level == l1);
        eco.SpendMoney(eco.CurrentCoins - s.UpgradeCost * .6f); yield return W(.4f); Shot("3_card_saving"); yield return W(.3f); ui.ClosePanel(); yield return W(.3f);
        Tap(Named("BtnShops")); yield return W(.7f); Shot("4_myshops"); yield return W(.3f); eco.AddMoney(4000); for (int i = 0; i < 3; i++) { Tap(Named("BtnSort")); yield return W(.3f); } Shot("5_myshops_busy"); yield return W(.3f);
        var row = FindObjectsByType<ShopListRow>(FindObjectsSortMode.None).First(x => Visible(x.transform)); Tap(row.GetComponent<Button>()); yield return W(.5f); Check("row opens card", ui.IsOpen); ui.ClosePanel();
        Tap(Named("Customers")); yield return W(.4f); Check("visitor chip opens gate", ui.IsOpen); ui.ClosePanel(); yield return W(.2f);
        Tap(Named("BtnMissions")); yield return W(.6f); Shot("6_missions"); yield return W(.3f); Tap(Named("TabAwards")); yield return W(.6f); Shot("7_awards"); yield return W(.3f);
        int g = eco.CurrentGems; var cl = FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.name == "BtnCollect" && b.interactable); Tap(cl); yield return W(.4f); Log($"award gems {g} -> {eco.CurrentGems}"); Check("award claim", eco.CurrentGems > g); Tap(Named("BtnClose")); yield return W(.4f);
        Tap(Named("BtnSettings")); yield return W(.5f); Shot("8_settings"); yield return W(.3f); Tap(Named("BtnHelp")); yield return W(1f); Shot("9_story"); yield return W(.3f); Tap(Named("BtnStorySkip")); yield return W(.8f);
        for (int i = 0; i < 9; i++) { var tx = GameObject.Find("MessageText")?.GetComponent<TMPro.TextMeshProUGUI>(); if (tx == null) break; Log("guide: " + tx.text); if (tx.text.StartsWith("My Shops")) { Shot("10_guide"); yield return W(.3f); } var cp = GameObject.Find("TutorialPanel"); Tap(cp.GetComponent<Button>()); yield return W(.8f); } Check("guide ends", !TutorialManager.Instance.IsRunning);
        Tap(Named("BtnMap")); yield return W(1f); Shot("11_map"); yield return W(.3f); GameObject.Find("Level6").GetComponent<Button>().onClick.Invoke(); FindFirstObjectByType<ScrollRect>().verticalNormalizedPosition = 1; yield return W(.5f); Shot("12_map_l6"); yield return W(.3f); Check("level 6 closed", !In("LevelMapPanel", "BtnPlay").interactable); Tap(In("LevelMapPanel", "BtnClose")); yield return W(.4f);
        eco.AddMoney(9000000); while (ShopController.Built.Count < lv.maxShops) { var c = FindObjectsByType<ShopCard>(FindObjectsSortMode.None).Where(x => x.Data != null).OrderBy(x => ShopController.CountOf(x.Data)).FirstOrDefault(); if (c == null) break; Tap(c.GetComponentInChildren<Button>()); yield return W(.2f); } yield return W(1f); Shot("13_full"); yield return W(.3f); Check("full folds", GameObject.Find("Cards") == null);
        Tap(Named("BtnFold")); yield return W(.6f); Check("strip opens list", FindObjectsByType<ShopListRow>(FindObjectsSortMode.None).Length == lv.maxShops + 1); Shot("14_list_full"); yield return W(.3f); Tap(Named("BtnClose")); yield return W(.3f);
        FindFirstObjectByType<LevelManager>().SendMessage("HandleObjectivesComplete"); yield return W(3.5f); Shot("15_done"); yield return W(.4f); Log("FINISHED"); EditorApplication.ExitPlaymode(); }
     static string T(LevelObjectiveManager o, int s) { int i = o.ActiveMission(s); return i < 0 ? "-" : o.Missions[i].Title; }
    static void Log(string s) => Debug.Log("[QA14] " + s);
    void OnApplicationQuit() => StartCoroutineSafe();
    void StartCoroutineSafe() { EditorApplication.playModeStateChanged += Restore; }
    static void Restore(PlayModeStateChange c) { if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= Restore;
        foreach (var k in KEYS.Concat(SKEYS)) PlayerPrefs.DeleteKey(k); foreach (var p in _save) PlayerPrefs.SetInt(p.Key, p.Value); foreach (var p in _ssave) PlayerPrefs.SetString(p.Key, p.Value); PlayerPrefs.Save(); Log("save restored " + _save.Count); }
    void Shot(string n) => ScreenCapture.CaptureScreenshot(SHOTS + n + ".png");
    void Stats(string tag) { var o = LevelObjectiveManager.Instance; Log($"{tag} L{L} t={Time.timeSinceLevelLoad:F0} mission={o.DoneCount}/{o.Missions.Length} [{T(o,0)} | {T(o,1)}] line={GateController.Instance.Waiting} energy={CustomerController.Active.Count(c => c.HasEnergy)}/{_energy} people={CustomerController.Active.Count} fps={1f / Time.unscaledDeltaTime:F0} in={CustomerController.VisitorCount} demand={CustomerSpawner.Demand:F0} cap={GateController.Instance.Capacity} peak={_peak} lv={string.Join(",", ShopController.Built.Select(s => s.Level))} gate={GateController.Instance.Level} served={o.CustomersServed} earned={o.MoneyEarned:F0} coins={EconomyManager.Instance.CurrentCoins:F0} sat={SatisfactionManager.Instance.Satisfaction:F0} exp={o.ExpectedShopLevel} seated={_seated} angry={_angry} happy={_happy} tips={_tips} rush={_rush} ticket={_ticket:F0} blocked={_blocked} list={_list}"); }
    bool Tap(Button b) { if (b == null || !b.isActiveAndEnabled || !b.interactable) return false; var rt = (RectTransform)b.transform; return TapAt(rt.TransformPoint(rt.rect.center), b.transform); }
    bool TapAt(Vector2 pos, Transform want) { var e = new PointerEventData(EventSystem.current) { position = pos }; if (pos.x < 0 || pos.y < 0 || pos.x > Screen.width || pos.y > Screen.height) return false;
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(e, hits); if (hits.Count == 0 || !hits[0].gameObject.transform.IsChildOf(want)) { _blocked++; Log($"blocked {want.name} by {(hits.Count > 0 ? hits[0].gameObject.name : "none")}"); return false; }
        ExecuteEvents.Execute(want.gameObject, e, ExecuteEvents.pointerClickHandler); return true; }
    Button Named(string n) => FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.name == n && b.interactable);
    static WaitForSecondsRealtime W(float s) => new(s);
    IEnumerator Start() {
        yield return W(1.5f);
        yield return W(1f); Tap(Named("BtnClaim")); yield return W(.8f);
        if (L == 5) { yield return Tour(); yield break; }
        _angry = _happy = _rush = _seated = 0; bool energyShot = false;
        float nextStat = 0, nextAct = 0; int shot = 0; _done = false;
        while (!_done) {
            yield return new WaitForSeconds(.5f); float t = Time.timeSinceLevelLoad; _peak = Mathf.Max(_peak, CustomerController.VisitorCount); Time.timeScale = 8;
            if (t > 3000) { Stats("FAIL timeout"); break; } if (t > nextStat) { nextStat = t + 60; Stats("tick"); }
            if (t > new[] { 240f, 99999f }[shot]) { shot++; Time.timeScale = 1; Shot($"L{L}_t{shot}"); yield return W(.2f); }
            foreach (var c in FindObjectsByType<Button>(FindObjectsSortMode.None).Where(b => b.name.StartsWith("CoinTemplate")).Take(1)) if (UnityEngine.Random.value < .5f && Tap(c)) _tips++;
            if (Tap(Named("BtnClaim"))) { yield return W(1f); continue; }
            if (t < nextAct) continue; nextAct = t + 2f;
            var o = LevelObjectiveManager.Instance; if (o.AnyClaim) { Tap(Named("MissionCard" + (o.CanClaim(o.ActiveMission(0)) ? 0 : 1))); continue; }
            float coins = EconomyManager.Instance.CurrentCoins; var m = o.Missions[o.ActiveMission(0)]; var built = ShopController.Built; IUpgradeTarget want = null;
            var card = FindObjectsByType<ShopCard>(FindObjectsSortMode.None).Where(c => c.Data != null).OrderBy(c => c.Data.BuildCost(ShopController.CountOf(c.Data)) / c.Data.baseIncome).FirstOrDefault(); float bc = card == null ? 1e9f : card.Data.BuildCost(ShopController.CountOf(card.Data));
            if (built.Count < LevelManager.Instance.Data.maxShops && (m.type == MissionType.BuildShops || bc < built.Min(s => s.UpgradeCost) * 3)) { if (coins >= bc) Tap(card.GetComponentInChildren<Button>()); continue; }
            var gate = GateController.Instance;
            if (gate.Level < 10 && (m.type == MissionType.GateLevel || CustomerSpawner.Demand > gate.Capacity)) want = gate;
            else if (m.type == MissionType.ShopLevel) want = built.OrderByDescending(s => s.Level).Take(m.shops).Where(s => s.Level < m.target).LastOrDefault();
            want ??= built.Where(s => s.Level < 20).OrderBy(s => s.UpgradeCost).FirstOrDefault();
            if (want == null || coins < want.UpgradeCost) continue;
            if (_n++ % 4 == 3 && Tap(Named("BtnShops"))) { yield return W(.3f); var rw = FindObjectsByType<ShopListRow>(FindObjectsSortMode.None).FirstOrDefault(x => x.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Any(y => y.text == want.Title)); int l0 = want.Level; if (rw != null && Visible(rw.transform)) { Tap(rw.GetComponentsInChildren<Button>().First(b => b.name == "BtnRowUpgrade")); _list++; if (want.Level != l0 + 1) Log("FAIL list upgrade " + want.Title); } Tap(Named("BtnClose")); yield return W(.2f); continue; }
            var ui = FindFirstObjectByType<UpgradeUI>(); ui.OpenPanel(want); yield return new WaitForSeconds(.6f); int guard = 0; while (EconomyManager.Instance.CurrentCoins >= want.UpgradeCost && want.Level < want.MaxLevel && guard++ < 4) { Tap(Named("BtnUpgrade")); yield return new WaitForSeconds(.3f); } ui.ClosePanel();
        }
        Time.timeScale = 1; yield return W(4); Shot($"L{L}_done"); yield return W(.5f); Log("run save after finish: " + PlayerPrefs.HasKey("save_run_" + (L - 1))); Log("FINISHED"); EditorApplication.ExitPlaymode();
    }
}
#endif

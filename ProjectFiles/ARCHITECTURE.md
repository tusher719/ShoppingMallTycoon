# 🏬 Shopping Mall Tycoon — Architecture & Rules

## 🏗️ Architecture Overview

```
┌─────────────────────────────────────────────────────┐
│                    GameManager                       │
│            (singleton, scene control)                │
└──────┬──────────┬───────────┬────────┬──────────────┘
       │          │           │        │
  EconomyMgr  LevelMgr   SaveMgr  AudioMgr
       │          │                    │
  ShopCtrl   ObjectiveMgr          FXManager
       │       SatisfactionMgr
  CustomerSpawner
       │
  CustomerController (per instance)
       │
  CharacterBase (shared)
```

## 📐 Project Rules

### 1. Singleton Pattern

`GameManager`, `EconomyManager`, `CameraManager`, `AudioManager`, `FXManager`, `SaveManager`, `UIManager`, `GridManager`, `LevelObjectiveManager`, `SatisfactionManager`, `LevelManager` — all Singletons.

```csharp
public static T Instance { get; private set; }
void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }
```

### 2. ScriptableObject for Data

Shop config, level config, customer config — all ScriptableObjects. Never hardcode in scripts.

### 3. CharacterBase — all characters extend this class

```csharp
public abstract class CharacterBase : MonoBehaviour {
    protected Animator animator;
    protected NavMeshAgent agent;
    public abstract void Initialize();
    public void MoveTo(Vector3 target) { agent.SetDestination(target); }
    public void PlayAnim(string trigger) { animator.SetTrigger(trigger); }
}
```

### 4. AnimatorOverrideController — custom animation per character

```csharp
var overrideCtrl = new AnimatorOverrideController(baseAnimator.runtimeAnimatorController);
overrideCtrl["Walk"] = customWalkClip;
animator.runtimeAnimatorController = overrideCtrl;
```

### 5. CameraManager — event-driven switch (Cinemachine 3.x)

```csharp
public void PlayShopUnlock(float duration = 3f, Action onComplete = null) { ... }
public void PlayLevelComplete(float duration = 5f, Action onComplete = null) { ... }
```

**Cinemachine 3.x Notes:**

- `using Unity.Cinemachine;`
- Priority checkbox does not work — use Output Channel to isolate VCs
- CinemachineBrain Channel Mask = Default only
- `EnhancedTouchSupport.Enable()` must be called in OnEnable

### 6. Income Formula

```csharp
float multiplier = Mathf.Pow(1.2f, LevelManager.Instance.CurrentLevelIndex);
float sale = shopData.IncomeAt(shopLevel) * multiplier * IncomeBoost;   // paid per customer, no passive income
```

### 7. Dynamic Shop Cost (Phase 7 — pending)

```csharp
float cost = baseCost * Mathf.Pow(1.5f, shopsBuilt);
```

### 8. AudioManager — BGM + SFX

```csharp
AudioManager.Instance.PlayBGM("bgm_mall");
AudioManager.Instance.StopBGM();
AudioManager.Instance.PlaySFX("sfx_coin");
```

- Two AudioSources: BGM (loop=true), SFX (PlayOneShot)
- Volume saved: `"vol_bgm"`, `"vol_sfx"`

### 9. FXManager — object pool

```csharp
FXManager.Instance.PlayFX(FXType.CoinEarn, transform.position);
FXManager.Instance.PlayFX(FXType.ShopUnlock, shopPosition);
FXManager.Instance.PlayFX(FXType.LevelComplete, Vector3.zero);
```

- No Instantiate/Destroy per play — pooled prefabs

### 10. Canvas Scaler — mobile auto-fit

```
Scale With Screen Size | 1080×1920 | Match: 0.5
```

`SafeAreaHandler.cs` adjusts RectTransform for notch/punch-hole

### 11. Event System — C# events, no direct references

```csharp
public static event Action<float> OnMoneyChanged;
public static event Action<float> OnMoneyAdded;
public static event Action OnCustomerServed;
public static event Action<float> OnRated;   // 0-100 per visit
public static event Action OnCustomerLeft;
public static event Action OnLevelComplete;
public static event Action<ShopController> OnShopBuilt;
public static event Action<ShopController> OnShopUpgraded;
public static event Action OnMissionClaimed;
public static event Action OnGateUpgraded;
public static event Action<Vector3, float> OnTicketSold;
public static event Action OnAllObjectivesComplete;
public static event Action<float> OnSatisfactionChanged;
```

### 12. Save Key Convention

```
"save_run_X"         → JSON of the unfinished level (coins, shops, gate, mission, happiness)
"save_level"         → int
"save_stars_X"       → int
"save_char_gender"   → string ("male"/"female")
"save_char_age"      → string ("young"/"adult"/"senior")
"save_onboarded"     → int (0/1)
"save_daily_date"    → int (yyyyMMdd), "save_daily_day" → int
"save_tip_wish"      → int (0/1), wish bubbles explained
"save_tip_coffee"    → int (0/1), coffee energy explained
"save_tip_food"      → int (0/1), food combo explained
"set_vibration"      → int (0/1)
"save_guide_done"    → int (0/1), story and guide seen
"save_life_X"        → int, City Awards counter (served, shops, upgrades, vips, tips)
"save_award_X"       → int, claimed steps of that award (also "stars")
"vol_bgm"            → float (0.0-1.0)
"vol_sfx"            → float (0.0-1.0)
```

### 13. Game Reset

```csharp
PlayerPrefs.DeleteAll();
PlayerPrefs.Save();
SceneManager.LoadScene("Onboarding");
```

### 14. Naming Convention

| Type             | Convention      | Example                |
| ---------------- | --------------- | ---------------------- |
| Class            | PascalCase      | `CustomerController`   |
| Method           | PascalCase      | `MoveTo()`             |
| Variable         | camelCase       | `currentIncome`        |
| Const            | UPPER_SNAKE     | `MAX_CUSTOMERS`        |
| ScriptableObject | PascalCase_Data | `GroceryShop_Data`     |
| Scene            | PascalCase      | `Level_01`             |
| Prefab           | PascalCase      | `Customer_Normal`      |
| Anim clip        | Type_Action     | `Customer_Walk`        |
| FX Prefab        | FX_Name         | `FX_CoinEarn`          |
| Audio clip       | type_name       | `sfx_coin`, `bgm_mall` |

### 15. Shop Unique ID

```csharp
private static int _shopCounter = 0;
public int ShopID { get; private set; }
public string DisplayName { get; private set; }
// DisplayName = $"{shopData.shopName} #{ShopID}"
// gameObject.name = DisplayName on Build()
```

### 16. Grid System

```csharp
GridManager.Instance.TryGetNextTile(out Vector3 worldPos);
// Returns the next free plot beside a street; plots come from MallBuilder.Streets.cs
// Max shops = number of plots = LevelData.maxShops
```

### 17. Shop Click Detection

```csharp
// ShopClickHandler on ShopBody
// Physics.RaycastAll — handles overlapping colliders
// Main Camera needs PhysicsRaycaster component
// Finds UpgradeUI with FindFirstObjectByType(FindObjectsInactive.Include)
```

### 18. Satisfaction System

```
Satisfaction = BaseSatisfaction(70) - WaitingPenalty(2/customer) + ServedBonus(1.5/customer)
> 80% → OnHighSatisfaction (spawn rate boost — pending)
< 30% → OnLowSatisfaction (customers leave — pending)
```

---

## 🎥 Camera Architecture (Cinemachine 3.x)

```
Main Camera (+ PhysicsRaycaster)
└── CinemachineBrain (Channel Mask: Default only)
    ├── VC_Gameplay      (Output: Default, always live)
    ├── VC_ShopUnlock    (Output: Channel02)
    ├── VC_NewFloor      (Output: Channel02)
    ├── VC_MallOverview  (Output: Channel02)
    └── VC_LevelComplete (Output: Channel02)
```

| VC               | Position   | Rotation | Ortho Size | Channel   |
| ---------------- | ---------- | -------- | ---------- | --------- |
| VC_Gameplay      | (0,20,-15) | (45,0,0) | 10         | Default   |
| VC_ShopUnlock    | (0,15,-10) | (45,0,0) | 7          | Channel02 |
| VC_NewFloor      | (0,25,-20) | (50,0,0) | 15         | Channel02 |
| VC_MallOverview  | (0,35,-25) | (55,0,0) | 20         | Channel02 |
| VC_LevelComplete | (0,18,-12) | (45,0,0) | 8          | Channel02 |

---

## 💰 EconomyManager ✅

```csharp
public static event Action<float> OnMoneyChanged;
public static event Action<float> OnMoneyAdded;   // earned amount (not balance)
public void AddMoney(float amount)    // fires both events
public bool SpendMoney(float amount)  // returns false if insufficient
// Starting coins: 500
```

## 🏪 ShopData ScriptableObject ✅

```
[CreateAssetMenu] → MallTycoon/Shop Data
Fields: shopName, names[], baseCost, buildCostGrowth 1.6, baseIncome, incomePerLevel 0.15, milestoneIncomeBonus 1.25,
        upgradeCostFactor 0.45, upgradeCostGrowth 1.3
Levels 1-20, a milestone every 5: Counters = 1 + stage, Seats = 2 + stage / 2
IncomeAt(level), UpgradeCost(level), BuildCost(alreadyBuilt), NameFor(number)
Balance values are written once by MallBuilder.Progress.cs (BALANCE version); later Inspector changes are kept
⚠️ Always use: public ShopData Data => shopData; — never expose field directly
```

## 🏗️ ShopController ✅

```csharp
// Implements IUpgradeTarget, like GateController, so one sheet can show both
public void Build(int level = 1)
public bool TryReserveCounter(CustomerController who, out int counter)  // people on chairs go first
public bool TryReserveSeat(CustomerController who, out int seat)
public float Sell(float factor)     // adds the money, fires OnSale
public bool Upgrade(); public void UpgradeTo(int level);
public static readonly List<ShopController> Built;
// ShopLook shows the level: badge, one lamp per level, new building parts at 5, 10, 15 and 20
```

## 🚪 GateController ✅

```csharp
// Levels 1-10. Sells a ticket to each visitor who enters. Capacity is a hard limit, also in rush hour
// Capacity: LevelData.gateStartCapacity → LevelData.maxCustomers
```

## 💾 RunSave ✅

```csharp
// Saves the unfinished level every 5s and when the app is paused. Discard() after completion or restart
// Loaded (Awake) → EconomyManager reads coins; Start() rebuilds shops, gate, mission and happiness
```

## 🖥️ BuildUI ✅

```
BuildPanel — Bottom Center, #1A1A2E
BtnBuild   — #4A90D9, grey+disabled when coins < baseCost, "Max" when grid full
TxtBtnLabel — updates dynamically
Max Shops: LevelData.maxShops (one plot each)
Shops spawn in --- Mall --- parent via GridManager.TryGetNextTile()
```

## 🧍 CustomerController ✅

```csharp
// States: Strolling → Walking → Shopping → Paying → Strolling again (1–3 visits) or home
// Way home: Leaving (walks along the sidewalk) or ToRide → WaitingForRide → Boarding (car, taxi, bus)
// The NavMesh covers streets, entrance and sidewalk only, so nobody leaves the road
// Active = everyone in the scene; VisitorCount = without the ones on their way home
// Shop choice: random shop with a free counter, else a waiting chair (ToChair → OnChair, 20s), else keep strolling (28s)
// OnRated: 100 - waiting (max 45) - shop below ExpectedShopLevel (max 40); giving up = 10
// VIP: x5 payment, crown
public static readonly List<CustomerController> Active;
public static float SpeedMultiplier;   // set by RushHourManager
public static event Action OnCustomerServed, OnCustomerLeft;
public static event Action<CustomerController, float> OnPaid;    // TipUI
public static event Action<Transform, Emote> OnEmote;            // EmoteUI
```

## 👥 CustomerSpawner ✅

```csharp
// Keeps LevelData.maxCustomers + BonusCustomers visitors
// 60% are inside when the level starts; the rest walks in from the sidewalk or gets out of a car
// VIPs come by limo, rush hour visitors by bus. One arrival every LevelData.spawnInterval
// Customers pick their own shop, so there is no target to assign
```

## 🛣️ Streets and rides ✅

```csharp
// StreetNetwork: street points to stroll to, both sidewalk ends, gate line
// RideManager: near lane, two stops. BringVisitors(count, vip, bus, onPassenger); FindOpenRide(bay)
// RideCar: Driving → Dropping → Boarding → Departed; keeps distance to the car ahead
// CarMover: far lane, traffic that only passes by
// Layout per level (side streets, plots, cafe, playground): LayoutFor() in Editor/MallBuilder.Streets.cs
// Rebuild checks that every plot and both sidewalk ends can be reached ("Routes checked, problems: 0")
```

## ⏰ RushHourManager ✅

```csharp
// First rush 30s after the first shop, 20s long, 45s break
// Sets CustomerController.SpeedMultiplier and CustomerSpawner.BonusCustomers
public static bool IsActive;
public static event Action<float> OnRushStart;  public static event Action OnRushEnd;
```

## 🎯 LevelObjectiveManager ✅

```csharp
// LevelData.missions: the first two unclaimed ones run together; claiming the last one completes the level
// Mission types: BuildShops, ShopLevel, ServeCustomers, EarnMoney, GateLevel, Happiness
// ActiveMission(slot), IsClaimed(i), Progress(mission, out now, out goal), CanClaim(i), Claim(i), ClaimedMask (saved as RunData.claimed)
// ExpectedShopLevel = 1 + served / LevelData.servedPerExpectation (max 18)
```

## 😊 SatisfactionManager ✅

```csharp
// Starts at 75, running average of OnRated (weight 0.05). Appeal (0.5-1.15) scales demand and arrival speed
```

## ⭐ LevelManager ✅

```csharp
// Listens: LevelObjectiveManager.OnAllObjectivesComplete
// Star calc: satisfaction >= 80 → 3★, >= 50 → 2★, else 1★
// Saves: save_stars_X, save_level
// GetIncomeMultiplier(): Mathf.Pow(1.2f, currentLevelIndex)
// Event: OnLevelComplete(int stars)
```

## 🗺️ GridManager ✅

```csharp
// Hands out the plots along the streets, nearest to the main road first
// TryGetNextTile(out Vector3 worldPos)
// Plots are placed by MallBuilder.Streets.cs (LayoutFor): L1 6, L2 9, L3 12 = LevelData.maxShops
```

## 🖥️ MissionUI ✅

```csharp
// Two MissionCards under the top bar: progress, tap to claim. Window: all missions (MissionRow)
```

## 🖥️ UpgradeUI ✅

```csharp
// Opens on ShopClickHandler (shop or gate). Left/right arrows: all shops, then the gate
// Gem button jumps to the next milestone level
```

## ⏱️ Service time ✅

```csharp
// ShopData.ServiceTimeAt(level), GateController.CheckTime: seconds per visitor
// CustomerController states ToGate → InLine → AtGate → Strolling; IsBeingServed, ServiceProgress, ServiceSecondsLeft
// GateController: Join, SpotOf, CallToGate, Leave; LANE_X / LANE_Z are shared with MallBuilder
// ServiceUI draws one pooled ring per served visitor on screen
// IUpgradeTarget: StatsAt(level) → 4 Stats with GainTo(next), EarningPerMinute (RateMeter), MaxPerMinuteAt(level)
```

## 💡 AdvisorUI, ReturnUI, SettingsUI ✅

```csharp
// Built by Editor/MallBuilder.Smart.cs
// AdvisorUI: Decide() picks one problem by priority; 8s minimum, 15s pause between tips
// ReturnUI: away income from RunData.savedAt and salesPerMinute, then the daily gift. Waits for the guide
// CustomerController.OnWish(visitor, icon), OnWishMissed(type)
// Haptics.Tap(ms): short Android vibration
```

## 📖 StoryUI + TutorialManager ✅

```csharp
// First start: 4-page story (game paused), then a guide that waits for the real action of each step
// Settings > How to play replays both
```

## 📋 ShopListUI, AwardsUI, UIHold ✅

```csharp
// My Shops window, built by Editor/MallBuilder.ShopList.cs. Rows move only on opening and sorting
// ShopListUI.TotalPerMinute(): shops + gate, also shown on the HUD
// Awards (static list All): counters over all levels; a restored save does not count as building
// UIHold.OnAct: one call per tap, repeats while held. Use it instead of Button.onClick
// BuildUI.SetFolded(bool): the bar also folds when all plots are taken
```

## 🖥️ HUDManager ✅

```csharp
// TopBar (left box): Coins, +X/min, Shops: X, Customers: X
// Income rate: recalculates every 1s from all built shops
// Upgrade event → rate updates instantly
// OnCustomerSpawned() called by CustomerSpawner
```

## 🖥️ UI Architecture (Canvas)

```
Canvas (Screen Space - Overlay, 1080×1920, match 0.5)
├── TutorialPanel ✅
├── BuildPanel ✅
├── TxtCoins (disabled — HUD handles this) ✅
├── MissionPanel ✅ (Top Right)
│   ├── TxtTitle
│   └── Content (Vertical Layout Group)
│       ├── TxtShops
│       ├── TxtCustomers
│       └── TxtMoney
├── UpgradePanel ✅ (Center)
│   ├── TxtShopName
│   ├── TxtCurrentTier
│   ├── TxtUpgradeCost
│   ├── TxtIncomeInfo
│   ├── BtnUpgrade
│   └── BtnClose
├── LevelCompletePanel ✅ (Center, starts inactive)
│   ├── TxtTitle
│   └── TxtStars
└── HUDPanel ✅
    └── TopBar (Top Left box)
        ├── TxtCoinsHUD
        ├── TxtIncomeRate
        ├── TxtShopCount
        └── TxtCustomerCount
```

> **Updated:** the Canvas above was rebuilt. See `Editor/MallBuilder.UI.cs` for the current layout. Each panel is an always-active root holding the script, with a child `Window`/`Sheet` that is toggled.

## 🗺️ Levels

```
LevelCatalog (SO) → LevelData[] (SO): shops, maxShops, targets, starting coins, spawn settings, comingSoon
LevelManager.levelData drives EconomyManager, LevelObjectiveManager, CustomerSpawner, BuildUI, HUD
New level: in Editor/MallBuilder.cs fill its Level(...) entry in BuildData, add a BuildLevel(...) call and the scene name in RebuildAll, then run MallTycoon > Rebuild Everything
New shop: ShopData + BuildShopPrefab(...) with its own display method in MallBuilder.World.cs, and an icon in Art/UI
```

## 🧍 Character Architecture

```
CharacterBase (abstract)
├── CustomerController ✅
│   ├── States: Strolling→Walking→Shopping→Paying→Leaving
│   └── AnimatorOverrideController (per customer type)
└── StaffController (Phase 2+, not MVP)
```

## 🔊 Audio Architecture (SFX done, BGM pending)

```
AudioManager (one per level scene)
├── BGM AudioSource → PlayBGM(), StopBGM(), FadeBGM()  — pending
└── SFX AudioSource → PlaySFX(string key) → PlayOneShot()
```

## ✨ FX Architecture (Phase 7B — pending)

```
FXManager (Singleton) — Object Pool per FX type
├── Pool: FX_CoinEarn     (size: 5)
├── Pool: FX_ShopUnlock   (size: 3)
├── Pool: FX_LevelComplete (size: 1)
└── Pool: FX_GemCollect   (size: 5)
```

## 💾 Save Architecture

```
Phase 1 (MVP): PlayerPrefs
Phase 2: JSON → persistentDataPath/save.json
Future: REST API → Remote DB
```

## ⚠️ Key Lessons

- Cinemachine 3.x Priority → use Output Channel instead
- `EnhancedTouchSupport.Enable()` in OnEnable
- Buttons: AddListener in script, not Inspector OnClick
- Materials: URP/Lit or URP/Simple Lit only
- CustomerSpawner Target Shop — event-driven, never Inspector assign
- ShopController.Data property — never .shopData direct
- BuildUI instantiates shop clones — use event to track, not original prefab
- Orthographic camera: OnMouseDown broken → use Physics.RaycastAll in Update()
- FindFirstObjectByType(FindObjectsInactive.Include) — finds inactive panels
- Shop clone parent: GameObject.Find("--- Mall ---") for hierarchy organization
- \_shopCounter is static — resets only on domain reload (not scene reload)
- TMP emoji (Unicode > U+FFFF) not supported by LiberationSans SDF — use plain text

# 🏬 Shopping Mall Tycoon — Next Chat Prompt

> এই পুরো block নতুন chat-এ paste করো।

আমি Shopping Mall Tycoon বানাচ্ছি — Unity 6 (6000.0.47f1) URP Android mobile tycoon game।
Repo: https://github.com/tusher719/ShoppingMallTycoon
Speak to me in Bangla, write all code and docs in English.

[PROJECT_CONTEXT.md এর সম্পূর্ণ content paste করো]

## ✅ Completed Phases

### Phase 1 — Scene Setup ✅

Camera, walls, floor, Cinemachine 3.x, drag/pinch controls (PC ✅ Android ✅)
Main Camera: PhysicsRaycaster component added

### Phase 2 — Character System ✅

CharacterBase.cs, Customer_Normal prefab, AnimatorOverrideController
Step 15 skipped — wire when real 3D model arrives

### Phase 3 — Onboarding ✅

LoadingScreen → Onboarding → Level_01 routing
Gender + Age selection, StoryUI + TutorialManager (story and guide)

### Phase 4 — Economy & Shop ✅

- EconomyManager.cs — AddMoney, SpendMoney, OnMoneyChanged, OnMoneyAdded, starting coins 500
- `ShopData`: 20 levels, milestones at 5/10/15/20 (new look, +1 counter), each shop has its own name
- Shops earn only when a customer pays; no passive income
- `GateController`: line, ticket check time, 1–4 entry lanes, ticket price and visitor limit, 10 levels
- `ServiceUI`: progress ring with seconds above every served visitor
- `RunSave`: keeps the unfinished level (`save_run_X`)
  - ⚠️ ShopController: `public ShopData Data => shopData;` — always use property
- BuildUI.cs — LevelData.maxShops, "Max" button when full
- GridManager.cs — plots beside the streets (Editor/MallBuilder.Streets.cs), shops in --- Mall --- parent

### Phase 5 — Customer System ✅

- Each level scene has its own baked NavMesh (`Scenes/Level_XX/NavMesh-Floor.asset`); built shops carve it
- `CustomerController`: Strolling → Walking → Shopping → Paying → (stroll again or) Leaving
  - Visits 1–3 shops; free counter, else a waiting chair (20s), else strolls (28s) and leaves angry
  - Payment: `ShopData.IncomeAt(level)` × level multiplier (VIP ×5)
  - Events: OnCustomerServed, OnRated, OnCustomerLeft, OnPaid, OnEmote
- `ShopController.Built` lists built shops; `TryReserveCounter` / `TryReserveSeat` manage capacity
- `CustomerSpawner`: `Demand` grows with shops, shop levels and happiness (+50% in rush hour), capped by the gate
- Shops stand along streets (main road, plaza, side streets); customers walk on the streets only
- `CustomerSpawner`: visitors arrive on foot, by car, by limo (VIP) or by bus (rush hour) and leave on foot or by car
- `StreetNetwork`, `RideManager`, `RideCar`: street points and traffic at the gate
- `RushHourManager`, `TipUI` (tap coins, combo x5), `EmoteUI`
- Visitors wish for a shop type (Level 2+); `AdvisorUI` names the biggest problem
- `ReturnUI`: away income and daily gift; `SettingsUI`: music, sound, vibration

### Phase 6 — Objectives & Level ✅

- LevelObjectiveManager: missions in LevelData, two at a time; the last claim completes the level
- SatisfactionManager: running average of visit ratings
- LevelManager: star calc (≥80%→3★, ≥50%→2★, else 1★)
  - GetIncomeMultiplier(): Mathf.Pow(1.2f, currentLevelIndex) — wired to CustomerController
- MissionUI: two mission cards under the top bar + missions window
- LevelCompletePanel: "Level Complete!" + "Stars: X/3" (Center)

### Phase 7 (Steps 37–39) ✅

- GridManager: plots along the streets
- ShopController: 20 levels, milestones at 5/10/15/20
- ShopClickHandler: Physics.RaycastAll on ShopBody (Orthographic camera fix)
- UpgradeUI: one sheet for shops and gate: 4 stats, income per min and hour, left/right arrows
- HUDManager: TopBar left box — Coins, +X/min, Shops, Customers
  - Income rate: `ShopListUI.TotalPerMinute` (shops + gate, last minute)

## 📌 Current Step

**→ Step 43: Cinematic on shop unlock**, then Level 6 "Tech City" (Electronics; now a "coming soon" placeholder on the map: set comingSoon to false in `MallBuilder.BuildData` and add its scene, shop and balance). Steps 40–42, the UI redesign, Level 2, the bigger mall, tips, VIPs, rush hour, SFX, Level 3 (Shoe Street), Level 4 (Coffee Court), Level 5 (Food Plaza), My Shops, City Awards, shop levels, gate, mission chain, story and guide are done (see CHANGELOG).

## Phase 7 Remaining Plan

- Step 40: Gem system (earn via milestones, spend for upgrades)
- Step 41: Mission panel (advanced — task list + reward + progress bar)
- Step 42: Level complete panel + Level Map (Current/Next/Upcoming/Coming Soon tiles)
- Step 43: Cinematic on shop unlock

## ⚠️ Key Rules (don't forget)

- CustomerSpawner Target Shop — event-driven, not Inspector
- ShopController: Data property, never .shopData direct
- Cinemachine: Output Channel, not Priority
- Buttons: AddListener in script only
- Materials: URP/Lit or URP/Simple Lit only
- Orthographic camera: Physics.RaycastAll, not OnMouseDown
- Main Camera: PhysicsRaycaster required for shop click
- FindFirstObjectByType(FindObjectsInactive.Include) for inactive panels
- TMP: no emoji support with LiberationSans SDF — use plain text
- Shops spawn in --- Mall --- parent via GridManager
- Dynamic shop cost (Phase 7 pending): baseCost \* Mathf.Pow(1.5f, shopsBuilt)

## 🗒️ Pending (Phase 7B+)

- BGM, FXManager, FX prefabs
- SaveManager, ResetManager

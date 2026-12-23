# 🏬 Shopping Mall Tycoon — Progress Tracker

## 🔧 Dev Info

- **Unity:** 6000.0.47f1 (URP)
- **Platform:** Android (primary), PC (secondary)
- **Repo:** https://github.com/tusher719/ShoppingMallTycoon
- **Current Phase:** Phase 7 — Upgrade & UI (Step 43 next)

---

## Phase 1 — Scene Setup ✅ COMPLETE

| #   | Task                        | Status | Commit                                  |
| --- | --------------------------- | ------ | --------------------------------------- |
| 01  | Unity project (3D URP)      | ✅     | `init: setup Unity 6 URP project`       |
| 02  | Folder structure            | ✅     | `init: add project folder structure`    |
| 03  | Level_01 scene + Hierarchy  | ✅     | `init: add Level_01 scene`              |
| 04  | Mall floor (Plane, 40×40)   | ✅     | `level01: add mall floor blockout`      |
| 05  | Walls + entrance gap        | ✅     | `level01: add walls and entrance gap`   |
| 06  | Cinemachine 3.1.7           | ✅     | `camera: install Cinemachine package`   |
| 07  | Gameplay camera (isometric) | ✅     | `camera: add isometric gameplay camera` |
| 08  | Cinematic virtual cameras   | ✅     | `camera: add cinematic virtual cameras` |
| 09  | CameraManager.cs            | ✅     | `camera: add CameraManager script`      |
| 10  | Mobile camera controls      | ✅     | `camera: add mobile touch controls`     |

---

## Material & Lighting — apply as you go

| #   | Task                                    | Status |
| --- | --------------------------------------- | ------ |
| L1  | URP Asset mobile settings               | ⬜     |
| L2  | Directional Light (50,-30,0) warm white | ⬜     |
| L3  | Floor material (URP/Lit, #E8DCC8)       | ⬜     |
| L4  | Wall materials (URP/Lit, #F5F0E8)       | ⬜     |
| L5  | Ambient light (Flat, #8AA0B0)           | ⬜     |

---

## Phase 2 — Character System ✅ COMPLETE

| #   | Task                       | Status  | Commit                                  |
| --- | -------------------------- | ------- | --------------------------------------- |
| 11  | CharacterBase.cs           | ✅      | `character: add CharacterBase script`   |
| 12  | BaseAnimator controller    | ✅      | `anim: add BaseAnimator controller`     |
| 13  | Customer_Normal prefab     | ✅      | `character: add Customer_Normal prefab` |
| 14  | AnimatorOverrideController | ✅      | `anim: add animation override system`   |
| 15  | Animation clips            | ⏭ Skip | Wire when real 3D model arrives         |

---

## Phase 3 — Onboarding ✅ COMPLETE

| #   | Task                              | Status | Commit                                          |
| --- | --------------------------------- | ------ | ----------------------------------------------- |
| 16  | LoadingScreen + LoadingManager.cs | ✅     | `loading: add LoadingScreen and LoadingManager` |
| 17  | Onboarding scene                  | ✅     | `onboard: add Onboarding scene`                 |
| 18  | Gender select UI                  | ✅     | `onboard: add gender select UI`                 |
| 19  | Age group select UI               | ✅     | `onboard: add age select UI`                    |
| 20  | OnboardingManager.cs              | ✅     | `onboard: add OnboardingManager`                |
| 21  | TutorialManager.cs                | ✅     | `tutorial: add in-game tutorial system`         |

---

## Phase 4 — Economy & Shop ✅ COMPLETE

| #   | Task                      | Status | Commit                                        |
| --- | ------------------------- | ------ | --------------------------------------------- |
| 22  | EconomyManager.cs         | ✅     | `economy: add EconomyManager with multiplier` |
| 23  | ShopData ScriptableObject | ✅     | `shop: add ShopData ScriptableObject`         |
| 24  | GroceryShop prefab        | ✅     | `shop: add GroceryShop prefab`                |
| 25  | ShopController.cs         | ✅     | `shop: add ShopController`                    |
| 26  | BuildUI.cs + Build Panel  | ✅     | `shop: add build UI and deduct cost`          |

---

## Phase 5 — Customer System ✅ COMPLETE

| #   | Task                                  | Status | Commit                                           |
| --- | ------------------------------------- | ------ | ------------------------------------------------ |
| 27  | NavMesh bake on Level_01              | ✅     | `nav: bake NavMesh on Level_01`                  |
| 28  | CustomerController.cs (state machine) | ✅     | `customer: add CustomerController state machine` |
| 29  | CustomerSpawner.cs                    | ✅     | `customer: add CustomerSpawner`                  |
| 30  | Full shopping flow test               | ✅     | `customer: full shopping flow tested`            |
| 31  | Payment → EconomyManager              | ✅     | `customer: wire payment to EconomyManager`       |

---

## Phase 6 — Objectives & Level ✅ COMPLETE

| #   | Task                                     | Status | Commit                                     |
| --- | ---------------------------------------- | ------ | ------------------------------------------ |
| 32  | LevelObjectiveManager.cs                 | ✅     | `level: add LevelObjectiveManager`         |
| 33  | Track: shops, customers, money           | ✅     | `level: track core objectives`             |
| 34  | SatisfactionManager.cs                   | ✅     | `level: add satisfaction system`           |
| 35  | LevelManager.cs + star calc + multiplier | ✅     | `level: add LevelManager`                  |
| 36  | MissionUI + LevelCompletePanel           | ✅     | `ui: add mission panel and level complete` |

---

## Phase 7 — Upgrade & UI _(in progress)_

| #   | Task                             | Status | Commit                                                                   |
| --- | -------------------------------- | ------ | ------------------------------------------------------------------------ |
| 37  | Grid-based shop placement        | ✅     | `feat: add grid-based shop placement and multi-shop customer routing`    |
| 38  | Shop upgrade logic (3 tiers)     | ✅     | `feat: add 3-tier shop upgrade logic with ScriptableObject tiers`        |
| 38B | Shop upgrade UI                  | ✅     | `feat: add shop upgrade UI with 3-tier system and shop click handler`    |
| 39  | Full HUD                         | ✅     | `feat: add full HUD with coins, income rate, shop count, customer count` |
| 40  | Gem system                       | ✅     | `economy: add gem system`                                                |
| 41  | Mission panel (advanced)         | ✅     | `ui: add advanced mission panel`                                         |
| 42  | Level complete panel + Level Map | ✅     | `ui: add level complete panel and level map`                             |
| 43  | Cinematic on shop unlock         | ⬜     | `camera: trigger cinematic on shop unlock`                               |
| 43B | Bigger mall environment          | ✅     | `world: expand mall and add city around it`                              |
| 43C | Customer AI (stroll, queue, VIP) | ✅     | `customer: add strolling, shop slots and VIPs`                           |
| 43D | Tips, combo, rush hour           | ✅     | `gameplay: add tips and rush hour`                                       |
| 43E | Level 3 + Shoe Shop              | ✅     | `level03: add Shoe Street and Shoe Shop`                                 |
| 43F | Shop levels, gate, mission chain | ✅     | `gameplay: add shop levels, gate and missions`                           |
| 43G | Story, guide, level save         | ✅     | `ui: add story, guide and level save`                                    |
| 43H | Wishes, advisor, away income, daily gift | ✅ | `gameplay: add wishes, advisor and return rewards`                   |
| 43I | Service rings, gate line, income/hr, two missions | ✅ | `feat: add service progress rings, gate line, income per hour and two missions` |
| 43J | City map with a mall per level | ✅ | `ui: replace level list with scrolling city map` |
| 43K | Level 4 + Coffee Shop | ✅ | `level04: add Coffee Court and Coffee Shop` |
| 43L | Level 5 + Food Court | ✅ | `level05: add Food Plaza and Food Court` |
| 43M | My Shops, City Awards, folding build bar, Level 6 placeholder | ✅ | `ui: add My Shops, City Awards and tidy HUD` |

---

## Phase 7B — Audio & FX _(in progress)_

| #   | Task                       | Status | Commit                                   |
| --- | -------------------------- | ------ | ---------------------------------------- |
| 44  | AudioManager.cs (SFX)      | ✅     | `audio: add AudioManager`                |
| 45  | BGM clips + level theme    | ✅     | `audio: add BGM clips and level theme`   |
| 46  | SFX clips                  | ✅     | `audio: wire SFX clips`                  |
| 47  | FXManager.cs (object pool) | ⬜     | `fx: add FXManager with object pool`     |
| 48  | FX_CoinEarn                | ⬜     | `fx: add coin earn particle effect`      |
| 49  | FX_ShopUnlock              | ⬜     | `fx: add shop unlock particle effect`    |
| 50  | FX_LevelComplete           | ⬜     | `fx: add level complete particle effect` |
| 51  | FX_GemCollect              | ⬜     | `fx: add gem collect particle effect`    |

---

## Phase 8 — Save & Polish _(not started)_

| #   | Task                           | Status | Commit                                     |
| --- | ------------------------------ | ------ | ------------------------------------------ |
| 52  | SafeAreaHandler.cs             | ✅     | `ui: add safe area handler`                |
| 53  | Canvas Scaler (1080×1920, 0.5) | ✅     | `ui: configure canvas scaler`              |
| 54  | SaveManager.cs (PlayerPrefs)   | ⬜     | `save: add PlayerPrefs SaveManager`        |
| 55  | Save onboarding + audio        | ⬜     | `save: save onboarding and audio settings` |
| 56  | Save coins, level, shop, stars | ⬜     | `save: save game state`                    |
| 57  | Load on start                  | ✅     | `save: load state on start`                |
| 58  | ResetManager.cs                | ⬜     | `reset: add game reset system`             |
| 59  | Reset confirmation UI          | ⬜     | `ui: add reset confirmation dialog`        |

---

## Phase 9 — Build & Test _(in progress)_

| #   | Task                    | Status | Commit                                  |
| --- | ----------------------- | ------ | --------------------------------------- |
| 60  | Android build settings  | ✅     | `build: configure Android settings`     |
| 61  | Phase 1 Android test    | ✅     | `build: MVP Phase 1 Android test build` |
| 62  | Performance check + fix | ⬜     | `build: mobile performance pass`        |
| 63  | PC standalone test      | ⬜     | `build: PC standalone test build`       |

---

## 📌 Current Step

**→ Step 43: Cinematic on shop unlock**, then Level 6 (Electronics)

---

## 🐛 Known Issues

- Step 15 (animation clips) skipped — real model আসলে করবো
- APK V0.1.6 showed no 3D models (shaders stripped). V0.1.7 (Levels 1–3) fixed it, confirmed on a Pixel 7 Pro
- Shop state and coins are not saved inside a level (Step 56)

## 💡 Decisions Made

- Shop plots stand along streets and are spread over the mall; the player swipes to see them all
- Shop spawn: GridManager.TryGetNextTile(), parent: --- Mall ---
- Mall size: Level 1 56×56, Level 2 68×68, Level 3 80×80, Level 4 88×88, Level 5 96×96, 10-unit entrance gap South (X -5 to +5)
- Visitor limit with a full gate: Level 1 28, Level 2 36, Level 3 44, Level 4 50, Level 5 55 (starts at 6)
- Camera: Isometric Ortho + Cinemachine 3.x + PhysicsRaycaster
- Input: New Input System Package
- No player control — management game only
- MVP: Level 1–3, one new shop type per level (Grocery, Clothing, Shoe), no staff
- Income multiplier: `Mathf.Pow(1.2f, levelIndex)` — wired
- No passive income: customers pay per purchase, plus a ticket at the gate
- Dynamic shop cost: `baseCost * 1.6^(shops of the same type)`
- Customers choose a random shop with free room; demand grows with shops, upgrades and happiness, capped by the gate
- ShopController.Data property — never .shopData direct
- Button disabled: grey (#666) + white text
- Shop names come from `ShopData.names`
- Shop levels 1–20, milestones at 5/10/15/20
- HUD: TopBar left box (Coins, +rate, Shops, Customers)
- Income rate: real earnings of the last 30s
- TMP emoji not supported by LiberationSans SDF — use plain text
- LevelComplete: satisfaction >= 80 → 3★, >= 50 → 2★, else 1★
- Level Map: planned for Step 42 (Current/Next/Upcoming/Coming Soon)
- Audio: singleton BGM loop + SFX PlayOneShot
- FX: FXManager object pool
- Save Phase 1: PlayerPrefs | Phase 2: JSON | Future: Remote DB
- Android: `com.tusher.shoppingmalltycoon`, IL2CPP, ARM64

## 🧩 Script Status

| Script                   | Status |
| ------------------------ | ------ |
| EconomyManager.cs        | ✅     |
| CameraManager.cs         | ✅     |
| CameraInputHandler.cs    | ✅     |
| CharacterBase.cs         | ✅     |
| CustomerController.cs    | ✅     |
| CustomerSpawner.cs       | ✅     |
| ShopController.cs        | ✅     |
| ShopData.cs              | ✅     |
| ShopClickHandler.cs      | ✅     |
| BuildUI.cs               | ✅     |
| UpgradeUI.cs             | ✅     |
| MissionUI.cs             | ✅     |
| HUDManager.cs            | ✅     |
| GridManager.cs           | ✅     |
| LevelObjectiveManager.cs | ✅     |
| SatisfactionManager.cs   | ✅     |
| LevelManager.cs          | ✅     |
| OnboardingManager.cs     | ✅     |
| LoadingManager.cs        | ✅     |
| TutorialManager.cs       | ✅     |
| UIManager.cs             | ⬜     |
| AudioManager.cs          | ✅ SFX |
| RushHourManager.cs       | ✅     |
| TipUI.cs / EmoteUI.cs    | ✅     |
| RushHourUI / ConfettiUI  | ✅     |
| CarMover.cs              | ✅     |
| StreetNetwork.cs         | ✅     |
| RideManager.cs / RideCar | ✅     |
| FXManager.cs             | ⬜     |
| SaveManager.cs           | ⬜     |
| SafeAreaHandler.cs       | ✅     |
| GameManager.cs           | ⬜     |
| ResetManager.cs          | ⬜     |

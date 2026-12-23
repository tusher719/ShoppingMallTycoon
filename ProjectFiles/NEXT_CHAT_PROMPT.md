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
Gender + Age selection, TutorialManager (4-step arrow overlay)

### Phase 4 — Economy & Shop ✅

- EconomyManager.cs — AddMoney, SpendMoney, OnMoneyChanged, OnMoneyAdded, starting coins 500
- ShopData SO — GroceryShop_Data (Cost:100, Income:20/5s)
  - Tier1: ×1.0/$0/2cust | Tier2: ×1.5/$150/4cust | Tier3: ×2.25/$300/6cust
- ShopController.cs — Build() + OnShopBuilt + GenerateIncome() every 5s
  - Upgrade(), CanUpgrade(), GetUpgradeCost(), GetCurrentMultiplier(), GetTierName()
  - Unique ShopID + DisplayName ("Grocery Shop #1")
  - OnShopUpgraded event
  - ⚠️ ShopController: `public ShopData Data => shopData;` — always use property
- BuildUI.cs — LevelData.maxShops, "Max" button when full
- GridManager.cs — plots beside the streets (Editor/MallBuilder.Streets.cs), shops in --- Mall --- parent

### Phase 5 — Customer System ✅

- Each level scene has its own baked NavMesh (`Scenes/Level_XX/NavMesh-Floor.asset`); built shops carve it
- `CustomerController`: Strolling → Walking → Shopping → Paying → (stroll again or) Leaving
  - Visits 1–3 shops; shoppingDuration 4s, payingDuration 1s; gives up after 35s without a free shop (-2 happiness)
  - Payment: baseIncome × tier multiplier × level multiplier (VIP ×5)
  - Events: OnCustomerServed, OnCustomerWaiting, OnCustomerLeft, OnPaid, OnEmote
- `ShopController.Built` lists built shops; `TryReserve(out slot)` / `Release()` manage capacity
- `CustomerSpawner`: keeps `LevelData.maxCustomers` people in the mall (+50% in rush hour)
- Shops stand along streets (main road, plaza, side streets); customers walk on the streets only
- `CustomerSpawner`: visitors arrive on foot, by car, by limo (VIP) or by bus (rush hour) and leave on foot or by car
- `StreetNetwork`, `RideManager`, `RideCar`: street points and traffic at the gate
- `RushHourManager`, `TipUI` (tap coins, combo x5), `EmoteUI`

### Phase 6 — Objectives & Level ✅

- LevelObjectiveManager: targets from LevelData (L1: 5 shops, 60 customers, $8000 | L2: 8, 140, $40000 | L3: 10, 250, $120000)
- SatisfactionManager: base 70, +1.5/served, -2/waiting, high 80, low 30
- LevelManager: star calc (≥80%→3★, ≥50%→2★, else 1★)
  - GetIncomeMultiplier(): Mathf.Pow(1.2f, currentLevelIndex) — wired to CustomerController
- MissionUI: Shops/Customers/Earned progress (Top Right panel)
- LevelCompletePanel: "Level Complete!" + "Stars: X/3" (Center)

### Phase 7 (Steps 37–39) ✅

- GridManager: plots along the streets
- ShopController: 3-tier upgrade via ScriptableObject tiers
- ShopClickHandler: Physics.RaycastAll on ShopBody (Orthographic camera fix)
- UpgradeUI: DisplayName, tier, Cost: -$X, Income: $X→$Y/5s
- HUDManager: TopBar left box — Coins, +X/min, Shops, Customers
  - Income rate: recalculates every 1s from all built shops

## 📌 Current Step

**→ Step 43: Cinematic on shop unlock**, then Level 4 (Coffee Court). Steps 40–42, the UI redesign, Level 2, the bigger mall, tips, VIPs, rush hour, SFX and Level 3 (Shoe Street) are done (see CHANGELOG).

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

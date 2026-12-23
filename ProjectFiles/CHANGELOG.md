# 🏬 Shopping Mall Tycoon — Changelog

## [0.1.0] — Phase 1: Scene Setup ✅ COMPLETE

- Unity 6 URP project initialized
- Folder structure: `Assets/_Game/`
- `Level_01` scene + Hierarchy separators
- Mall floor (Plane, 40×40), Walls, Entrance gap 8 units South (X -4 to +4)
- Cinemachine 3.1.7 (`Unity.Cinemachine` namespace)
- VC_Gameplay (Ortho 10, pos 0,20,-15, rot 45,0,0)
- Cinematic VCs: ShopUnlock, NewFloor, MallOverview, LevelComplete (Channel02)
- CinemachineBrain Channel Mask = Default only
- CameraManager.cs (Output Channel switching)
- CameraInputHandler.cs — drag pan + pinch zoom (PC ✅ Android ✅)

**Lessons:** Cinemachine 3.x Priority broken → Output Channel. `Input.GetTouch` broken in New Input System → EnhancedTouchSupport.

---

## [0.1.1] — Material & Lighting _(apply as you go)_

- URP Asset mobile settings (Additional Lights off, Post Processing off)
- Directional Light: (50,-30,0), #FFF5E0, soft shadow 0.5
- Floor: URP/Lit #E8DCC8 | Walls: URP/Lit #F5F0E8
- Ambient: Flat, #8AA0B0

> ⚠️ Standard shader = pink in URP. Always use URP/Lit or URP/Simple Lit.

---

## [0.2.0] — Phase 2: Characters ✅ COMPLETE

- `CharacterBase.cs` — abstract: MoveTo, PlayAnim, StopMoving, HasReachedDestination
- `BaseAnimator.controller` — Idle, Walk, Browse, Pay states
- `Customer_Normal` prefab — Capsule, URP/Simple Lit #4A90D9
- NavMeshAgent: Speed 3.5, StopDist 1.5, Radius 0.3
- `Customer_Normal_Override.overrideController` → BaseAnimator

**Lessons:** AnimatorOverrideController slots only appear when states have Motion clips. Step 15 skipped — wire when real model arrives.

---

## [0.3.0] — Phase 3: Onboarding ✅ COMPLETE

- `LoadingManager.cs` — AsyncOperation, routes on `save_onboarded`
- Onboarding scene — Gender + Age selection (#4A90D9 selected, #444466 default)
- `OnboardingManager.cs` — AddListener pattern
- `TutorialManager.cs` — 4-step arrow overlay, `save_tutorial_done`
- Tested: Windows ✅ Android ✅

**Lessons:** `Image Type: Filled` needs Source Image first. `save_tutorial_done` reset separately. Buttons via AddListener only.

---

## [0.4.0] — Phase 4: Economy & Shop ✅ COMPLETE

- `EconomyManager.cs` — AddMoney, SpendMoney, OnMoneyChanged, OnMoneyAdded, starting coins 500
- `ShopData.cs` ScriptableObject — GroceryShop_Data (Cost:100, Income:20, MaxCustomers:2)
- `GroceryShop` prefab — ShopBody (#4A90D9) + ShopSign (#F5A623) + ShopTrigger
- `ShopController.cs` — Build() + OnShopBuilt event + GenerateIncome() every 5s
- `BuildUI.cs` — BuildPanel (bottom), TxtCoins (top, #F5A623), grey+disabled when insufficient

---

## [0.5.0] — Phase 5: Customer System ✅ COMPLETE

- NavMesh baked on Level_01 (Floor, Humanoid, All Game Objects, Render Meshes)
- `CustomerController.cs` — state machine: Spawned→Walking→Shopping→Paying→Leaving
  - shoppingDuration: 5s, payingDuration: 2s
  - Payment: baseIncome _ tierMultiplier _ levelMultiplier
  - OnCustomerServed, OnCustomerWaiting, OnCustomerLeft events
  - Exit toward (0, 0, -18) then Destroy
- `CustomerSpawner.cs` — event-driven, random shop selection from built shops list
  - spawnInterval: 8s, maxCustomers: 5, SpawnPoint: (0, 0, -15)
- Windows ✅ Android ✅

**Lessons:** CustomerSpawner Target Shop — Inspector assign না, event দিয়ে করতে হয়. BuildUI Instantiate করে clone, original GroceryShop না. `ShopController.Data` property ব্যবহার করো. Orthographic camera-তে OnMouseDown কাজ করে না → Physics.RaycastAll.

---

## [0.6.0] — Phase 6: Objectives & Level ✅ COMPLETE

### Step 32 — LevelObjectiveManager.cs

- Tracks: shopsBuilt, customersServed, moneyEarned
- Targets: 3 shops, 20 customers, $500 earned
- Events: OnShopsProgress, OnCustomersProgress, OnMoneyProgress, OnAllObjectivesComplete

### Step 33 — Money Earned Tracking

- EconomyManager: OnMoneyAdded event (earned amount, not balance)
- LevelObjectiveManager subscribes to OnMoneyAdded

### Step 34 — SatisfactionManager.cs

- Base: 70, High: 80, Low: 30
- +1.5 per customer served, -2 per customer waiting
- CustomerController: OnCustomerWaiting (on shop arrival), OnCustomerLeft (before Destroy)

### Step 35 — LevelManager.cs

- Listens: OnAllObjectivesComplete → CalculateStars() → OnLevelComplete
- Star calc: satisfaction >= 80 → 3★, >= 50 → 2★, else 1★
- Saves: save_stars_X, save_level
- GetIncomeMultiplier(): Mathf.Pow(1.2f, currentLevelIndex)
- CustomerController multiplier wired

### Step 36 — MissionUI + LevelCompletePanel

- MissionPanel (Top Right): Shops X/3, Customers X/20, Earned $X/500
- LevelCompletePanel (Center): "Level Complete!" + "Stars: X/3"
- TMP emoji not supported → plain text only

---

## [0.7.0] — Phase 7: Upgrade & UI (partial)

### Step 37 — Grid-based Shop Placement ✅

- `GridManager.cs` — 3×3 grid, tileSize 5, origin (-5, 0, 0)
- TryGetNextTile() — row-major, occupancy tracked
- BuildUI: spawns in --- Mall --- parent, max 9 shops
- CustomerSpawner: random shop selection from \_builtShops list

**commit:** `feat: add grid-based shop placement and multi-shop customer routing`

### Step 38 — Shop Upgrade Logic (3-tier) ✅

- ShopData: UpgradeTier[] (tierName, upgradeCost, incomeMultiplier, maxCustomers)
- GroceryShop_Data tiers: Tier1(×1.0/$0), Tier2(×1.5/$150), Tier3(×2.25/$300)
- ShopController: Upgrade(), CanUpgrade(), GetUpgradeCost(), GetCurrentMultiplier(), GetTierName(), GetMaxCustomers()
- ShopController: unique ShopID + DisplayName ("Grocery Shop #1")
- OnShopUpgraded event

**commit:** `feat: add 3-tier shop upgrade logic with ScriptableObject tiers`

### Step 38B — Upgrade UI ✅

- `UpgradeUI.cs` — OpenPanel(shop), ClosePanel(), RefreshUI()
- Shows: DisplayName, CurrentTier, Cost: -$X, Income: $X → $Y/5s (or Max Level)
- `ShopClickHandler.cs` — Physics.RaycastAll on ShopBody collider
- Main Camera: PhysicsRaycaster component added
- FindFirstObjectByType(FindObjectsInactive.Include) for inactive panel

**commit:** `feat: add shop upgrade UI with 3-tier system and shop click handler`

### Step 39 — Full HUD ✅

- `HUDManager.cs` — TopBar left box: Coins, +X/min, Shops: X, Customers: X
- Income rate: recalculates every 1s from all built shops' current tier
- OnShopUpgraded → rate updates instantly
- CustomerSpawner notifies HUDManager.OnCustomerSpawned()

### Steps 40–42 + UI redesign + Level 2 ✅

- **UI redesign (portrait 1080×1920):** Poppins font (OFL), sprite set in `Art/UI`, new Loading, Onboarding, HUD, build bar, upgrade bottom sheet, Missions, Gem Boosts, Level Complete, Level Map, tutorial
- **World:** shop and customer models from primitives, floor/wall/grass materials, entrance gate, build pads, trees, benches, lighting
- **Level 2 "Fashion Corner":** Grocery + Clothing (Cost 250, Income 45/5s), 6 shops, 50 customers, $12000
- `LevelData` / `LevelCatalog` ScriptableObjects hold all level settings; levels 3–5 show as Coming Soon
- `SafeAreaHandler`, portrait-only orientation, 1:1 finger panning
- `Editor/MallBuilder*.cs` — menu `MallTycoon > Rebuild Everything` (replaces each scene's Canvas and Decor)

**Fixes:** duplicate CustomerSpawner on SpawnPoint; customers counted out twice; 3 stars was unreachable (waiting penalty now only when a shop is over capacity); instant gem upgrade counted as earned money; "+2 Customers" boost had no effect; customer payment ignored shop tier; UI taps reached shops behind them; replay lowered saved progress; tutorial reset on every start; gems now saved (`save_gems`, `save_gem_<level>_<id>`)

### Bigger mall + livelier gameplay ✅

- **Mall:** Level 1 is 56×56 and Level 2 is 68×68 (was 40×40). Fountain plaza, cafe, playground, kiosks, parking, street with moving cars (`CarMover`) and a city around it (`Editor/MallBuilder.Decor.cs`)
- **Camera:** wider default view, zoom out to 34, intro that starts on the whole mall and moves in
- **Customers:** `LevelData.maxCustomers` people are always in the mall: 10 / 18 / 26 / 34 / 42 for levels 1–5. They stroll, pick a shop with free room, line up at the door and visit 1–3 shops
- **Tips:** paying customers can drop a coin (`TipUI`). Quick taps build a combo up to x5
- **VIP customers:** wear a crown, pay x5, at least one in every 15 visitors
- **Rush hour:** first at 30s after the first shop, then with a 45s break. For 15s: +50% visitors, x1.6 speed, guaranteed tips (`RushHourManager`)
- **Feedback:** emote bubbles, walk cycle, confetti on level complete, 6 sound effects, mute button (`vol_sfx`)
- **Balance:** L1: 6 plots, 5 shops, 60 customers, $8000. L2: 9 plots, 8 shops, 140 customers, $40000

**Fixes:** customers stopped 1.5 units away from the shop; one NavMesh was shared by both levels, now each level has its own; shops carve the NavMesh, so customers walk around them

### Level 3 "Shoe Street" + APK 0.1.6 ✅

- **Shoe Shop:** Cost 500, Income 90/5s, 3/5/7 customers, upgrades $700 / $1400
- **Level 3:** 80×80 teal mall with a giant sneaker statue, 12 plots, 26 visitors, $800 start. Targets: 10 shops, 250 customers, $120000
- Build bar switches to compact cards when a level has three or more shop types (`ShopCard.SetCompact`)
- `MallTycoon > Build Android APK` (`Editor/AndroidBuild.cs`) writes `apk/ShoppingMallTycoon V<version>.apk` and raises the version when that file exists
- Game runs at 60 FPS on Android
- APK V0.1.6 contains Levels 1–2 only

### APK 0.1.7: invisible models fixed, smaller build ✅

- **Bug:** V0.1.6 showed only UI and a green background on the phone. The build started while Windows was the active platform, so URP stripped every `URP/Lit` color shader (96 variants to 0)
- **Fix:** `AndroidBuild.cs` switches to Android first, then builds. `LitShaderGuard` deletes the APK and logs an error if all Lit variants are stripped again
- **Size:** 49 MB to 32 MB. Default render pipeline is `Mobile_RPAsset`, PC quality is excluded on Android, Mobile renderer uses Forward without post-processing data, IL2CPP optimizes for size, managed stripping is Medium, UI textures use normal compression, TMP examples folder renamed to `Resources_NotInBuild`
- Post-processing needs `postProcessData` on `Mobile_Renderer` again before it can work
- APK V0.1.7 contains Levels 1–3

**Lessons:** Always build with `MallTycoon > Build Android APK`. The Editor does not strip shaders, so it cannot show this bug.

### Streets, spread-out shops and dynamic visitors ✅

- **Streets:** main road from the gate, plaza with fountain or statue, side streets linked by an outer road
- **Shops:** plots are spread along the streets instead of a 3-column grid. The camera moves to a new shop that is off screen
- **Customers walk on the streets only:** the NavMesh covers streets, entrance and sidewalk
- **Arriving:** on foot along the sidewalk, 1–3 people per car, VIPs by limo, rush hour visitors by bus
- **Leaving:** left or right along the sidewalk, or by car from one of two stops (walks home after 15s without a ride)
- Lawns, trees, flower beds, benches and street lamps fill the space between the streets
- APK V0.1.9 contains Levels 1–3 with the new streets. Round meshes are left out of static batching, which had grown V0.1.8 to 43 MB
- Rush hour lasts 20s (was 15s), tip coins stay 10s (was 7s), walking speed 4 (was 3.5)

### Real progression: shop levels, gate, missions, story ✅

- **Shops:** 20 levels instead of 3 tiers, with their own names. Levels 5, 10, 15 and 20 change the building and add a counter
- **Income:** customers pay per purchase; the automatic income every 5s is gone
- **Limits:** a shop serves 1–5 customers at once, 2–4 more wait on chairs in front of it
- **Visitors** come one by one. Shops, upgrades and happiness raise the demand
- **Gate:** ticket price and visitor limit, 10 levels
- **Happiness:** long waits and shops below what visitors expect lower it. Expectations rise with every served customer
- **Missions:** 13–14 per level, one after the other, with the current one under the top bar
- **Upgrade sheet:** left/right arrows for the next shop and the gate
- **Story and guide** on the first start, replay with the Guide button
- **Level save:** an unfinished level continues after closing the app
- An automated player needs about 9–10 minutes per level (555s / 575s / 547s) and gets 3 stars. APK V0.1.10

### Smart mall: wishes, advisor, rewards, music ✅

- **Wishes (Level 2+):** a bubble shows which shop type a visitor wants. The right shop earns 15% more; a wrong one costs 15 rating points
- **Advisor:** one tip above the build bar names the biggest problem (missing shop type, crowded shop, weak shop, full gate). Tapping it opens the right upgrade sheet
- **Away income:** 0.6% of the normal sales rate for up to 2 hours, x2 for 10 gems. Kept small on purpose, so levels do not finish by themselves
- **Daily gift:** 7 days of gems (3 to 15). A missed day does not reset the row
- **Settings window:** music, sound and vibration switches replace the single Sound button
- **Music:** original loop `bgm_mall.wav`, faster in rush hour
- **Vibration** on Android for tips, builds, upgrades and missions
- Automated runs: 563s / 533s (with 90 min away income) / 524s, 3 stars each. APK V0.1.12 (V0.1.11 lacks the vibration permission)

### Service time, gate line, income per hour, two missions ✅

- **Progress ring:** everyone being served in a shop (green), checked at the gate (blue) or VIP (gold) shows a ring with the seconds left
- **Service time:** 7.5 s per customer at shop level 1, 3% less per level (4.2 s at level 20)
- **Gate:** visitors stand in line and get a ticket check before they enter. 6 s at level 1, 10% less per level. 1 lane, then 2 / 3 / 4 lanes at levels 3 / 5 / 10. VIPs skip the line. People going home use the free side
- **Long lines** (more than 4 s) cost happiness; the advisor tip points at the gate
- **Upgrade sheet:** four stats with the gain of the next level, plus "Earning now" (measured over 60 s) and "When always busy", each per minute and per hour
- **Missions:** two run at the same time, as two small cards under the top bar. Old saves are converted
- Automated runs: Level 1 575s, Level 2 575s (before the gate check went from 3.5 s to 6 s), Level 3 571s, 3 stars each. APK V0.1.13
- **Compact upgrade sheet (V0.1.14):** 642 px high instead of 800. The four stats and the income share one strip style, thin milestone bar, close button centered on the top edge, smaller arrows and buttons
- **Stat bar upgrade sheet (V0.1.15):** 700 px high. Price and time are bars: blue is this level, green is what the next level adds, a full bar is the highest level (at least 2% green so it stays visible). People at once and chairs (gate: lanes and visitor limit) share one line with icons. New icon `ic_chair`
- **City map (V0.1.16):** the Levels list is now a scrolling city (`map_city`, 1080x2900) with one mall per level on a road. Pin on the running level, gold road dots to open levels, clouds over the locked part, star total. Tapping a mall fills the card: status, shop count and types, Play / Continue / Locked, Restart (asks once). After a finished level the map points at the next one. `LevelNode` replaces `LevelTile`; `RunSave.Peek(level)` reads any unfinished mall. Built in `MallBuilder.Map.cs`; a new level needs a spot in `LEVEL_SPOTS`, a `map_mall_N` picture and its place on the map picture

### Level 4 "Coffee Court" + APK 0.1.17 ✅

- **Coffee Shop:** cost $1000, $140 per visitor at level 1, brown building with cups on the tables and the roof (`CoffeeShop.prefab`, `shop_coffee.png`)
- **Coffee energy (`ShopData.givesEnergy`):** after the first coffee a visitor walks 30% faster, visits one more shop and carries a cup. `CustomerController.OnEnergized`; the advisor explains it once (`save_tip_coffee`)
- **Level 4:** 88×88 mall with six side streets and 14 plots, giant coffee cup in the plaza, bean garden, bakery. $1000 start, up to 50 visitors, 14 missions
- **Build bar:** `ShopCard.SetNarrow()` for four shop types
- `LevelData` released from "coming soon" now gets its real balance
- Automated run: 711s, 3 stars

### Level 5 "Food Plaza" + APK 0.1.18 ✅

- **Food Court:** cost $2000, $230 per visitor at level 1, red building with burgers, fries and drinks (`FoodCourt.prefab`, `shop_food.png`)
- **Food combo (`ShopData.comboBonus`):** every shop a visitor bought from before the meal adds 25% to the food bill (+75% in practice: a visitor makes at most four purchases, coffee included). The meal box replaces the shopping bag. `CustomerController.OnFoodCombo`; the advisor explains it once (`save_tip_food`)
- **Level 5:** 96×96 mall with six side streets and 16 plots, giant burger in the plaza, three food trucks, picnic lawn, juice bar. $2000 start, up to 55 visitors, 14 missions
- **Build bar:** tighter cards for five shop types; the City Map card shows up to five shop icons
- **Last level:** Level Complete says "All malls are open. The city is yours!"
- Automated run: 736s, 3 stars

### Smarter UI, My Shops, City Awards + APK 0.1.19 ✅

- **My Shops (`ShopListUI`, `ShopListRow`):** every shop and the gate in one list with level, income, waiting visitors and a direct upgrade button. Sort: cheapest, lowest level, top earner, busiest. The header shows income, happiness and the stars the mall has right now. Tapping a row opens its card. Opens from the side button, the shop chip, the happiness chip, or the full build bar
- **Build bar folds** to a strip by tapping its header, and by itself when every plot is taken
- **Hold to upgrade (`UIHold`):** one step per tap, repeats while held (upgrade card and My Shops)
- **Saving bar:** build and upgrade buttons that are too expensive show how much of the price is saved up
- **City Awards (`Awards`, `AwardsUI`):** second tab of the missions window. Six goals over all malls, three steps each, paying 3, 6 and 12 gems
- **HUD:** four side buttons (Missions, My Shops, Map, Settings); the guide moved to Settings > How to play. The income line and My Shops share one number (`ShopListUI.TotalPerMinute`), without tips and mission rewards
- **Guide:** new My Shops step; the message box makes room for its arrow
- **Level 6 "Tech City"** is on the map as "Coming soon" (`map_city` is 1080x3330 now, `map_mall_6`). It has no scene yet. Level Complete on Level 5 names it
- Automated runs: Level 1 581s, Level 3 526s, both 3 stars

---

## [0.7B.0] — Phase 7B: Audio & FX _(in progress)_

- AudioManager with SFX and BGM ✅
- FXManager, FX prefabs — pending

## [0.8.0] — Phase 8: Save & Polish _(not started)_

- SafeAreaHandler, SaveManager, ResetManager

## [0.9.0] — Phase 9: Build & Test _(in progress)_

- Android build settings ✅
- Phase 1 Android test ✅
- Full MVP test, performance check, PC test — pending

## [1.0.0] — MVP Release _(target)_

- Level 1–3 playable on Android, all phases complete

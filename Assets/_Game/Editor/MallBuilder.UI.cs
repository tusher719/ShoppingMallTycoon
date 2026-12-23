// Assets/_Game/Editor/MallBuilder.UI.cs
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static partial class MallBuilder
{
    const TextAlignmentOptions AL = TextAlignmentOptions.Left;

    static void BuildLoading()
    {
        var scene = EditorSceneManager.OpenScene(G + "Scenes/LoadingScreen.unity");
        var cv = NewCanvas();
        Fill(Img(cv, "BG", "bg_gradient", Color.white, C, 0, 0, 0, 0));
        var safe = SafeArea(cv);
        Img(safe, "Rays", "rays", new Color(1, 1, 1, .35f), C, 0, 240, 1300, 1300);
        var logo = Img(safe, "Logo", null, Color.white, C, 0, 240, 620, 620);
        logo.sprite = Logo();
        logo.gameObject.AddComponent<UIPop>();
        Txt(safe, "Title", "SHOPPING MALL", 96, Color.white, C, 0, -170, 980, 120);
        Txt(safe, "Title2", "TYCOON", 118, Gold, C, 0, -285, 980, 140);
        var bar = Bar(safe, "ProgressBar", Hex("#0E1540", .75f), Gold, B, 0, 250, 800, 48);
        var txt = Txt(safe, "LoadingText", "Loading... 0%", 38, Color.white, B, 0, 170, 600, 60, TextAlignmentOptions.Center, false);

        var lm = Object.FindFirstObjectByType<LoadingManager>();
        Set(lm, "progressBar", bar); Set(lm, "loadingText", txt); Set(lm, "catalog", Catalog());
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildOnboarding()
    {
        var scene = EditorSceneManager.OpenScene(G + "Scenes/Onboarding.unity");
        var cv = NewCanvas();
        Fill(Img(cv, "BG", "bg_gradient", Color.white, C, 0, 0, 0, 0));
        var safe = SafeArea(cv);
        var logo = Img(safe, "Logo", null, Color.white, T, 0, -90, 260, 260);
        logo.sprite = Logo();
        Txt(safe, "Title", "Welcome, Boss!", 84, Color.white, T, 0, -370, 960, 110);
        Txt(safe, "SubTitle", "Tell us who runs this mall", 40, Hex("#CFE0FF"), T, 0, -475, 960, 60, TextAlignmentOptions.Center, false);

        var card = Img(safe, "Card", "panel", Color.white, C, 0, -110, 960, 900);
        card.gameObject.AddComponent<UIPop>();
        Txt(card.transform, "GenderLabel", "Choose your character", 42, Navy, T, 0, -44, 860, 60);
        Button Choice(string n, string icon, string label, float x, float y, float w, float h, float fs)
        {
            var b = Btn(card.transform, n, "panel", T, x, y, w, h);
            b.GetComponent<Image>().color = Light;
            if (icon != null) Img(b.transform, "Icon", icon, Navy, T, 0, -34, 170, 170);
            Txt(b.transform, "Label", label, fs, Navy, icon != null ? B : C, 0, icon != null ? 24 : 0, w - 40, 60);
            return b;
        }
        var male = Choice("BtnMale", "ic_male", "Male", -220, -124, 400, 300, 42);
        var female = Choice("BtnFemale", "ic_female", "Female", 220, -124, 400, 300, 42);
        Txt(card.transform, "AgeLabel", "Age group", 42, Navy, T, 0, -480, 860, 60);
        var young = Choice("BtnYoung", null, "Young", -292, -560, 270, 140, 40);
        var adult = Choice("BtnAdult", null, "Adult", 0, -560, 270, 140, 40);
        var senior = Choice("BtnSenior", null, "Senior", 292, -560, 270, 140, 40);
        Txt(card.transform, "Hint", "Pick one of each to continue", 32, Muted, B, 0, 60, 860, 50, TextAlignmentOptions.Center, false);
        var start = TextBtn(safe, "BtnStart", "btn_grey", "Open My Mall", 56, B, 0, 110, 800, 160, out _);

        var om = Object.FindFirstObjectByType<OnboardingManager>();
        Set(om, "btnMale", male); Set(om, "btnFemale", female);
        Set(om, "btnYoung", young); Set(om, "btnAdult", adult); Set(om, "btnSenior", senior);
        Set(om, "btnStart", start); Set(om, "startImage", start.GetComponent<Image>());
        Set(om, "startEnabled", Spr("btn_green")); Set(om, "startDisabled", Spr("btn_grey"));
        Set(om, "colorDefault", Light); Set(om, "colorSelected", Blue);
        Set(om, "textDefault", Navy); Set(om, "textSelected", Color.white);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildGameUI()
    {
        var cv = NewCanvas();
        var popups = Fill(Node(cv, "IncomePopups", C, 0, 0, 0, 0));
        var label = Txt(popups, "Template", "+$20", 46, Hex("#FFE27A"), C, 0, 0, 260, 70);
        label.fontSharedMaterial = OutlineMaterial();
        Set(popups.gameObject.AddComponent<IncomePopupUI>(), "template", label);

        var emotes = Fill(Node(cv, "Emotes", C, 0, 0, 0, 0));
        var em = emotes.gameObject.AddComponent<EmoteUI>();
        var bubble = Img(emotes, "Template", "emote_happy", Color.white, C, 0, 0, 84, 84);
        Img(bubble.transform, "Wish", "shop_grocery", Color.white, C, 0, 7, 46, 46);
        Set(em, "template", bubble); Set(em, "wish", Spr("emote_wish"));
        Set(em, "happy", Spr("emote_happy")); Set(em, "angry", Spr("emote_angry")); Set(em, "vip", Spr("emote_vip")); Set(em, "waiting", Spr("emote_wait"));
        BuildServiceRings(cv);
        var tips = Fill(Node(cv, "Tips", C, 0, 0, 0, 0));   // below the HUD, so buttons always win the tap

        var safe = SafeArea(cv);
        var coinIcon = BuildHUD(safe, out Button btnMission, out GameObject badge, out var summary, out Button btnMap, out Button btnGems);
        BuildTips(tips, safe, coinIcon);
        BuildRushBanner(safe);
        BuildBuildBar(safe);
        BuildUpgradeSheet(safe);
        BuildAdvisor(safe);

        BuildMissionWindow(cv, safe, btnMission, badge, summary, coinIcon);
        BuildGemWindow(cv, safe, btnGems);
        BuildSettings(cv, safe.Find("HUD/BtnSettings").GetComponent<Button>());
        BuildReturn(cv);
        var complete = BuildLevelComplete(cv);
        var map = BuildLevelMap(cv, btnMap);  // drawn above Level Complete, which can open it
        Set(complete, "levelMap", map);
        Fill(Node(cv, "FlyLayer", C, 0, 0, 0, 0));
        Set(cv.GetComponentInChildren<MissionUI>(), "flyLayer", cv.Find("FlyLayer"));
        BuildTutorial(cv, BuildStory(cv));
    }

    static RectTransform BuildHUD(Transform safe, out Button btnMission, out GameObject badge, out TextMeshProUGUI summary, out Button btnMap, out Button btnGems)
    {
        var hud = Fill(Node(safe, "HUD", C, 0, 0, 0, 0));
        var m = hud.gameObject.AddComponent<HUDManager>();

        var lvl = Img(hud, "LevelBadge", "hud_pill", Color.white, TL, 20, -20, 320, 104);
        var star = Img(lvl.transform, "Star", "star", Color.white, L, -2, 2, 112, 112);
        Set(m, "txtLevelNumber", Txt(star.transform, "Number", "1", 42, Hex("#7A3E00"), C, 0, -4, 60, 60));
        Txt(lvl.transform, "Caption", "LEVEL", 22, Hex("#9DB7FF"), L, 116, 20, 180, 30, AL, false);
        Set(m, "txtLevelName", Txt(lvl.transform, "Name", "Tiny Mall", 32, Color.white, L, 116, -14, 186, 44, AL));

        var coins = Img(hud, "Coins", "hud_pill", Color.white, TL, 356, -20, 390, 104);
        var coin = Img(coins.transform, "Icon", null, Color.white, L, 4, 0, 98, 98);
        coin.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/CoinFly.png");
        Set(m, "txtCoins", Txt(coins.transform, "Amount", "500", 46, Color.white, L, 110, 14, 260, 56, AL));
        Set(m, "txtIncomeRate", Txt(coins.transform, "Rate", "+0/min", 25, Hex("#6BEFA0"), L, 110, -26, 260, 34, AL, false));

        btnGems = Btn(hud, "Gems", "hud_pill", TR, -20, -20, 298, 104);
        Img(btnGems.transform, "Icon", "gem", Color.white, L, 18, 0, 68, 68);
        Set(m, "txtGems", Txt(btnGems.transform, "Amount", "0", 44, Color.white, L, 98, 0, 104, 60, AL));
        var plus = Img(btnGems.transform, "Plus", "btn_green", Color.white, R, -14, 0, 78, 78);
        Img(plus.transform, "Icon", "ic_plus", Color.white, C, 0, 4, 42, 42);

        TextMeshProUGUI Chip(string n, string icon, Color c, float x)
        {
            var chip = Img(hud, n, "hud_pill", new Color(1, 1, 1, .92f), TL, x, -140, 190, 66);
            Img(chip.transform, "Icon", icon, c, L, 20, 0, 40, 40);
            return Txt(chip.transform, "Value", "0", 32, Color.white, L, 72, 0, 106, 44, AL);
        }
        Set(m, "txtShopCount", Chip("Shops", "ic_shop", Hex("#7FC4FF"), 20));
        Set(m, "txtCustomerCount", Chip("Customers", "ic_people", Hex("#FFD27A"), 224));
        Set(m, "txtSatisfaction", Chip("Satisfaction", "ic_smile", Hex("#7BF0AC"), 428));

        Button Side(string n, string icon, string caption, float y)
        {
            var b = Btn(hud, n, "circle_btn", TR, -24, y, 132, 132);
            Img(b.transform, "Icon", icon, Color.white, C, 0, 4, 70, 70);
            var tag = Img(b.transform, "Tag", "hud_pill", Color.white, B, 0, -30, 146, 42);
            Fill(Txt(tag.transform, "Label", caption, 23, Color.white, C, 0, 0, 0, 0), 8, 2, 8, 2);
            return b;
        }
        btnMission = Side("BtnMissions", "ic_mission", "Missions", -156);
        btnMap = Side("BtnMap", "ic_map", "Levels", -344);
        Side("BtnSettings", "ic_settings", "Settings", -532);
        Side("BtnHelp", "ic_help", "Guide", -720);
        summary = btnMission.transform.Find("Tag/Label").GetComponent<TextMeshProUGUI>();
        var red = Img(btnMission.transform, "Badge", "circle", Hex("#EE4458"), TR, 6, 6, 50, 50);
        Txt(red.transform, "Mark", "!", 36, Color.white, C, 0, 0, 40, 46);
        badge = red.gameObject;
        return coin.rectTransform;
    }

    static void BuildTips(RectTransform layer, Transform safe, RectTransform coinTarget)
    {
        var ui = layer.gameObject.AddComponent<TipUI>();
        // The tap area is larger than the coin, which is easy to miss on a phone
        var coin = Btn(layer, "CoinTemplate", null, C, 0, 0, 150, 150);
        coin.GetComponent<Image>().color = Color.clear;
        coin.gameObject.AddComponent<CanvasGroup>();
        Img(coin.transform, "Glow", "circle", new Color(1f, .93f, .55f, .55f), C, 0, 0, 112, 112);
        Img(coin.transform, "Coin", null, Color.white, C, 0, 0, 96, 96).sprite = AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/CoinFly.png");

        var combo = Img(safe, "Combo", "hud_pill", Color.white, T, -60, -480, 480, 96);
        combo.gameObject.AddComponent<UIPop>();
        var txt = Fill(Txt(combo.transform, "Text", "Combo x2", 44, Hex("#FFE27A"), C, 0, 0, 0, 0), 24, 6, 24, 6);
        Set(ui, "coinTemplate", coin); Set(ui, "coinTarget", coinTarget); Set(ui, "comboBox", combo.gameObject); Set(ui, "txtCombo", txt);
    }

    static void BuildRushBanner(Transform safe)
    {
        var ui = Fill(Node(safe, "RushHour", C, 0, 0, 0, 0)).gameObject.AddComponent<RushHourUI>();
        var b = Img(ui.transform, "Banner", "btn_red", Color.white, T, -60, -346, 600, 118);
        b.gameObject.AddComponent<UIPop>();
        Img(b.transform, "Icon", "ic_bolt", Gold, L, 30, 8, 66, 66);
        Txt(b.transform, "Label", "RUSH HOUR!  Tap the tips", 36, Color.white, L, 110, 18, 460, 50, AL);
        var bar = Bar(b.transform, "Time", new Color(0, 0, 0, .3f), Gold, L, 110, -20, 450, 20);
        Set(ui, "banner", b.gameObject); Set(ui, "timeBar", bar);
    }

    static void BuildBuildBar(Transform safe)
    {
        var bar = Dock(Img(safe, "BuildPanel", "panel", Color.white, B, 0, 0, 0, 0, true), 0, 20, 20, 20, 340);
        var ui = bar.gameObject.AddComponent<BuildUI>();
        Txt(bar.transform, "Title", "Build a shop", 40, Navy, TL, 40, -20, 500, 56, AL);
        var slots = Img(bar.transform, "Slots", "pill", Light, TR, -36, -20, 170, 56);
        Img(slots.transform, "Icon", "ic_shop", Blue, L, 20, 0, 36, 36);
        var txtSlots = Txt(slots.transform, "Value", "0/3", 30, Navy, L, 66, 0, 90, 44, AL);

        var row = Dock(Node(bar.transform, "Cards", B, 0, 0, 0, 0), 0, 28, 28, 26, 224);
        var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 20; h.childControlWidth = h.childControlHeight = h.childForceExpandWidth = h.childForceExpandHeight = true;

        var card = Img(row, "CardTemplate", "panel", Light, C, 0, 0, 460, 224);
        var sc = card.gameObject.AddComponent<ShopCard>();
        var tile = Img(card.transform, "IconBack", "panel", Color.white, L, 20, 0, 150, 184);
        Set(sc, "icon", Img(tile.transform, "Icon", "shop_grocery", Color.white, C, 0, 0, 126, 126));
        var info = Fill(Node(card.transform, "Info", C, 0, 0, 0, 0), 186, 16, 20, 16);
        Set(sc, "txtName", Dock(Txt(info, "Name", "Grocery Shop", 36, Navy, T, 0, 0, 0, 0, AL), 1, 0, 0, 0, 46));
        Set(sc, "txtIncome", Dock(Txt(info, "Income", "+$20 / 5s", 28, Green, T, 0, 0, 0, 0, AL), 1, 0, 0, -46, 38));
        var btn = TextBtn(info, "BtnBuild", "btn_green", "$100", 42, B, 0, 0, 0, 0, out var price);
        Dock(btn, 0, 0, 0, 0, 100);
        Set(sc, "btnBuild", btn); Set(sc, "btnImage", btn.GetComponent<Image>()); Set(sc, "txtPrice", price);
        Set(sc, "spriteEnabled", Spr("btn_green")); Set(sc, "spriteDisabled", Spr("btn_grey"));

        Set(sc, "iconBack", tile.rectTransform); Set(sc, "info", info);
        Set(ui, "cardContainer", row); Set(ui, "cardTemplate", sc); Set(ui, "txtSlots", txtSlots);
    }

    static void BuildUpgradeSheet(Transform safe)
    {
        var root = Fill(Node(safe, "UpgradePanel", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<UpgradeUI>();
        var sheet = Dock(Img(root, "Sheet", "panel", Color.white, B, 0, 0, 0, 0, true), 0, 20, 20, 20, 700);
        sheet.gameObject.AddComponent<UIPop>();
        Set(sheet.GetComponent<UIPop>(), "from", 0.92f);
        var s = sheet.transform;

        Button Arrow(string n, Vector2 anchor, float x, float flip)
        {
            var b = Btn(s, n, "circle_btn", anchor, x, -66, 96, 96);
            Img(b.transform, "Icon", "ic_next", Color.white, C, 0, 3, 54, 54).transform.localScale = new Vector3(flip, 1, 1);
            return b;
        }
        Set(ui, "btnPrevious", Arrow("BtnPrevious", TL, 24, -1)); Set(ui, "btnNext", Arrow("BtnNext", TR, -24, 1));

        var tile = Img(s, "IconBack", "panel", Light, TL, 144, -38, 152, 152);
        Set(ui, "imgIcon", Img(tile.transform, "Icon", "shop_grocery", Color.white, C, 0, 0, 120, 120));
        Set(ui, "txtName", Txt(s, "ShopName", "Fresh Basket", 46, Navy, TL, 318, -34, 560, 58, AL));
        Set(ui, "txtLevel", Txt(s, "Level", "Level 1 / 20", 32, Blue, TL, 318, -90, 560, 40, AL));
        Set(ui, "milestoneBar", Bar(s, "Milestone", Hex("#D3DCF2"), Gold, TL, 318, -136, 560, 14));
        Set(ui, "txtMilestone", Txt(s, "MilestoneHint", "Lv 5: Garden front", 28, Muted, TL, 318, -156, 560, 38, AL, false));

        // The close button sits on the top edge of the sheet, clear of the arrow below it
        var close = Btn(s, "BtnClose", "btn_red", TR, 10, 46, 92, 92);
        Img(close.transform, "Icon", "ic_close", Color.white, C, 0, 5, 46, 46);
        Set(ui, "btnClose", close);

        // Price and time as bars: blue is this level, green is what the next level adds
        var labels = new TextMeshProUGUI[4]; var values = new TextMeshProUGUI[4];
        var nowBars = new UIProgressBar[2]; var nextBars = new UIProgressBar[2]; var counts = new Image[2];
        for (int i = 0; i < 2; i++)
        {
            var line = Dock(Node(s, "Stat" + i, T, 0, 0, 0, 0), 1, 48, 48, -204 - i * 72, 64);
            labels[i] = Txt(line, "Caption", "Per customer", 30, Navy, TL, 0, 0, 480, 42, AL, false);
            values[i] = Txt(line, "Value", "$20 +$4", 38, Navy, TR, 0, 0, 460, 46, TextAlignmentOptions.Right);
            nextBars[i] = Bar(line, "NextBar", Hex("#E3E8F5"), Hex("#3CCB78"), BL, 0, 0, 944, 14);
            nowBars[i] = Bar(line, "NowBar", Color.clear, Blue, BL, 0, 0, 944, 14);
        }
        // People at once and room, side by side
        for (int i = 0; i < 2; i++)
        {
            var half = Node(s, "Count" + i, TL, 48 + i * 504, -353, 440, 46);
            counts[i] = Img(half, "Icon", "ic_people", Blue, L, 0, 0, 38, 38);
            labels[i + 2] = Txt(half, "Caption", "At once", 30, Navy, L, 52, 0, 230, 42, AL, false);
            values[i + 2] = Txt(half, "Value", "1 +1", 38, Navy, R, 0, 0, 170, 46, TextAlignmentOptions.Right);
        }
        Img(s, "CountLine", null, Hex("#D3DCF2"), T, 0, -357, 3, 38);
        Set(ui, "txtStatLabels", labels); Set(ui, "txtStatValues", values);
        Set(ui, "nowBars", nowBars); Set(ui, "nextBars", nextBars); Set(ui, "imgCounts", counts);
        Set(ui, "spritesShop", new[] { Spr("ic_people"), Spr("ic_chair") });
        Set(ui, "spritesGate", new[] { Spr("ic_gate"), Spr("ic_people") });

        // Income: measured on the left, possible on the right
        var income = Dock(Img(s, "IncomeStrip", "panel", Hex("#E4F7EC"), T, 0, 0, 0, 0), 1, 32, 32, -412, 134).transform;
        Img(income, "Line", null, Hex("#BFE5CF"), C, 0, 0, 3, 92);
        void Side(string n, string caption, int index, string minute, string hour)
        {
            var col = Fill(Node(income, n, C, 0, 0, 0, 0));
            col.anchorMin = new Vector2(index * 0.5f, 0); col.anchorMax = new Vector2(index * 0.5f + 0.5f, 1);
            Txt(col, "Caption", caption, 26, Muted, T, 0, -10, 440, 34, TextAlignmentOptions.Center);
            Set(ui, minute, Txt(col, "Minute", "$0/min", 40, Navy, T, 0, -43, 450, 48, TextAlignmentOptions.Center));
            Set(ui, hour, Txt(col, "Hour", "$0/hr", 28, Muted, T, 0, -90, 440, 36, TextAlignmentOptions.Center));
        }
        Side("Now", "Earning now", 0, "txtNowMinute", "txtNowHour");
        Side("Most", "When always busy", 1, "txtMaxMinute", "txtMaxHour");

        var row = Dock(Node(s, "Buttons", B, 0, 0, 0, 0), 0, 32, 32, 28, 112);
        var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 20; h.childControlWidth = h.childControlHeight = h.childForceExpandHeight = true; h.childForceExpandWidth = false;
        var up = TextBtn(row, "BtnUpgrade", "btn_green", "Upgrade  $150", 42, C, 0, 0, 0, 0, out var upTxt);
        up.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        var inst = Btn(row, "BtnInstantUpgrade", "btn_purple", C, 0, 0, 0, 0);
        inst.gameObject.AddComponent<LayoutElement>().preferredWidth = 270;
        FitSlice(up.GetComponent<Image>(), 112); FitSlice(inst.GetComponent<Image>(), 112);
        Img(inst.transform, "Bolt", "ic_bolt", Color.white, L, 40, 20, 42, 42);
        Img(inst.transform, "Gem", "gem", Color.white, L, 96, 20, 44, 44);
        var instTxt = Txt(inst.transform, "Cost", "20", 38, Color.white, L, 152, 20, 80, 48, AL);
        Set(ui, "txtInstantLevel", Txt(inst.transform, "Caption", "Jump to Lv 5", 24, Color.white, C, 0, -22, 236, 34));
        Set(ui, "btnUpgrade", up); Set(ui, "btnUpgradeImage", up.GetComponent<Image>()); Set(ui, "txtBtnUpgrade", upTxt);
        Set(ui, "btnInstantUpgrade", inst); Set(ui, "btnInstantImage", inst.GetComponent<Image>()); Set(ui, "txtInstantCost", instTxt);
        Set(ui, "spriteUpgrade", Spr("btn_green")); Set(ui, "spriteInstant", Spr("btn_purple")); Set(ui, "spriteDisabled", Spr("btn_grey"));
        Set(ui, "sheet", sheet.gameObject);
    }

    static void BuildMissionWindow(Transform cv, Transform safe, Button open, GameObject badge, TextMeshProUGUI summary, RectTransform coinTarget)
    {
        var root = Fill(Node(cv, "MissionPanel", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<MissionUI>();

        // The two running missions, side by side under the top bar
        var bar = Node(safe, "MissionBar", TL, 20, -220, 880, 92);
        bar.SetSiblingIndex(safe.Find("HUD").GetSiblingIndex() + 1);
        var cards = new MissionCard[2];
        for (int i = 0; i < 2; i++)
        {
            var b = Btn(bar, "MissionCard" + i, "panel", TL, i * 445, 0, 435, 92);
            var mc = b.gameObject.AddComponent<MissionCard>();
            var ib = Img(b.transform, "IconBack", "circle", Blue, L, 12, 0, 64, 64);
            Set(mc, "icon", Img(ib.transform, "Icon", "ic_mission", Color.white, C, 0, 0, 38, 38));
            Set(mc, "txtTitle", Txt(b.transform, "Title", "Mission", 28, Navy, L, 88, 18, 332, 38, AL));
            Set(mc, "bar", Bar(b.transform, "Bar", Hex("#D3DCF2"), Green, L, 88, -20, 190, 20));
            Set(mc, "txtProgress", Txt(b.transform, "Progress", "0/3", 26, Muted, R, -16, -20, 132, 36, TextAlignmentOptions.Right));
            Set(mc, "button", b); Set(mc, "back", b.GetComponent<Image>());
            cards[i] = mc;
        }
        Set(ui, "cards", cards);

        var card = Modal(root, "Window", "Missions", 1360, out var window, out var close);
        var view = Fill(Img(card, "ScrollView", null, new Color(1, 1, 1, 0), C, 0, 0, 0, 0, true), 34, 40, 34, 110);
        view.gameObject.AddComponent<RectMask2D>();
        var content = Dock(Node(view.transform, "Content", T, 0, 0, 0, 0), 1, 0, 0, 0, 0);
        var v = content.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = 18; v.childControlWidth = v.childForceExpandWidth = true; v.childControlHeight = v.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var sr = view.gameObject.AddComponent<ScrollRect>();
        sr.content = content; sr.viewport = view.rectTransform; sr.horizontal = false;

        var row = Img(content, "RowTemplate", "panel", Light, C, 0, 0, 890, 180);
        var mr = row.gameObject.AddComponent<MissionRow>();
        var rib = Img(row.transform, "IconBack", "circle", Blue, L, 24, 0, 108, 108);
        Set(mr, "icon", Img(rib.transform, "Icon", "ic_shop", Color.white, C, 0, 0, 60, 60));
        Set(mr, "txtTitle", Txt(row.transform, "Title", "Mission", 36, Navy, TL, 156, -24, 480, 48, AL));
        Set(mr, "bar", Bar(row.transform, "Bar", Hex("#D3DCF2"), Green, TL, 156, -82, 460, 28));
        Set(mr, "txtProgress", Txt(row.transform, "Progress", "0 / 3", 28, Muted, TL, 156, -120, 460, 40, AL, false));
        var btn = TextBtn(row.transform, "BtnCollect", "btn_gold", "Claim", 34, R, -22, 0, 210, 116, out var txt);
        var done = Img(row.transform, "Done", "circle", Green, R, -78, 0, 96, 96);
        Img(done.transform, "Icon", "ic_check", Color.white, C, 0, 0, 54, 54);
        Set(mr, "btnClaim", btn); Set(mr, "btnImage", btn.GetComponent<Image>()); Set(mr, "txtReward", txt); Set(mr, "doneMark", done.gameObject);
        Set(mr, "group", row.gameObject.AddComponent<CanvasGroup>());
        Set(mr, "spriteClaim", Spr("btn_gold")); Set(mr, "spriteLocked", Spr("btn_grey"));

        Set(ui, "content", content); Set(ui, "rowTemplate", mr);
        Set(ui, "icons", new[] { Spr("ic_shop"), Spr("ic_up"), Spr("ic_people"), Spr("ic_bolt"), Spr("ic_gate"), Spr("ic_smile") });
        Set(ui, "window", window); Set(ui, "btnOpen", open); Set(ui, "btnClose", close);
        Set(ui, "claimBadge", badge); Set(ui, "txtSummary", summary);
        Set(ui, "coinFlyPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(G + "Prefabs/CoinFly.prefab").GetComponent<RectTransform>());
        Set(ui, "coinTarget", coinTarget);
    }

    static void BuildGemWindow(Transform cv, Transform safe, Button open)
    {
        var root = Fill(Node(cv, "GemPanel", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<GemUI>();
        var card = Modal(root, "Window", "Gem Boosts", 700, out var window, out var close);

        Button Row(string n, string icon, Color c, string title, string desc, float y, out TextMeshProUGUI cost)
        {
            var row = Dock(Img(card, n, "panel", Light, T, 0, 0, 0, 0), 1, 40, 40, y, 220);
            var ib = Img(row.transform, "IconBack", "circle", c, L, 28, 0, 130, 130);
            Img(ib.transform, "Icon", icon, Color.white, C, 0, 0, 74, 74);
            Txt(row.transform, "Title", title, 42, Navy, L, 186, 28, 400, 56, AL);
            Txt(row.transform, "Desc", desc, 29, Muted, L, 186, -28, 400, 44, AL, false);
            var b = Btn(row.transform, "BtnBuy", "btn_purple", R, -28, 0, 240, 122);
            Img(b.transform, "Gem", "gem", Color.white, L, 34, 6, 60, 60);
            cost = Txt(b.transform, "Cost", "10", 42, Color.white, L, 106, 6, 122, 60, AL);
            return b;
        }
        var speed = Row("SpeedBoost", "ic_bolt", Gold, "Double Income", "For 30 seconds", -124, out var speedTxt);
        var extra = Row("ExtraCustomers", "ic_people", Blue, "+2 Customers", "Per shop, 60 seconds", -368, out var extraTxt);
        Txt(card, "Hint", "Earn gems from milestones and stars", 30, Muted, B, 0, 34, 860, 46, TextAlignmentOptions.Center, false);

        var toast = Img(safe, "GemPopup", "hud_pill", Color.white, T, -60, -590, 400, 110);
        toast.gameObject.AddComponent<UIPop>();
        Img(toast.transform, "Gem", "gem", Color.white, L, 34, 0, 76, 76);
        var toastTxt = Txt(toast.transform, "Amount", "+5 Gems", 46, Color.white, L, 126, 0, 250, 64, AL);

        Set(ui, "spendPanel", window); Set(ui, "btnOpenPanel", open); Set(ui, "btnClosePanel", close);
        Set(ui, "btnSpeedBoost", speed); Set(ui, "btnExtraCustomers", extra);
        Set(ui, "imgSpeedBoost", speed.GetComponent<Image>()); Set(ui, "imgExtraCustomers", extra.GetComponent<Image>());
        Set(ui, "txtSpeedBoostLabel", speedTxt); Set(ui, "txtExtraCustomersLabel", extraTxt);
        Set(ui, "spriteEnabled", Spr("btn_purple")); Set(ui, "spriteDisabled", Spr("btn_grey"));
        Set(ui, "gemPopup", toast.gameObject); Set(ui, "txtPopupAmount", toastTxt);
    }

    static LevelCompleteUI BuildLevelComplete(Transform cv)
    {
        var root = Fill(Node(cv, "LevelCompletePanel", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<LevelCompleteUI>();
        var dim = Fill(Img(root, "Window", null, Hex("#0A1030", .82f), C, 0, 0, 0, 0, true));
        var rays = Img(dim.transform, "Rays", "rays", new Color(1, 1, 1, .75f), C, 0, 420, 1500, 1500);
        var confetti = Fill(Node(dim.transform, "Confetti", C, 0, 0, 0, 0)).gameObject.AddComponent<ConfettiUI>();
        Set(confetti, "colors", new[] { Gold, Blue, Hex("#FF5C7A"), Hex("#35D07F"), Hex("#A98BFF") });
        var card = Img(dim.transform, "Card", "panel", Color.white, C, 0, -60, 920, 1120, true);
        card.gameObject.AddComponent<UIPop>();
        var c = card.transform;

        var stars = new Image[3];
        stars[0] = Img(c, "Star1", "star_empty", Color.white, T, -250, 90, 250, 250);
        stars[2] = Img(c, "Star3", "star_empty", Color.white, T, 250, 90, 250, 250);
        stars[1] = Img(c, "Star2", "star_empty", Color.white, T, 0, 170, 320, 320);
        stars[0].transform.localEulerAngles = new Vector3(0, 0, 12); stars[2].transform.localEulerAngles = new Vector3(0, 0, -12);
        Txt(c, "Title", "Level Complete!", 82, Navy, T, 0, -180, 840, 110);
        var sub = Txt(c, "Subtitle", "Level 1 - Tiny Mall", 38, Muted, T, 0, -284, 840, 54, TextAlignmentOptions.Center, false);

        TextMeshProUGUI Stat(string n, string icon, Color col, string cap, float x)
        {
            var box = Img(c, n, "panel", Light, T, x, -368, 262, 256);
            var ic = Img(box.transform, "Icon", icon, col, T, 0, -24, 90, 90);
            if (icon == null) ic.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/CoinFly.png");
            Txt(box.transform, "Caption", cap, 26, Muted, B, 0, 26, 240, 38, TextAlignmentOptions.Center, false);
            return Txt(box.transform, "Value", "0", 46, Navy, B, 0, 66, 240, 58);
        }
        Set(ui, "txtMoneyEarned", Stat("Earned", null, Color.white, "Earned", -284));
        Set(ui, "txtSatisfaction", Stat("Happy", "ic_smile", Green, "Happiness", 0));
        Set(ui, "txtGemReward", Stat("Gems", "gem", Color.white, "Gem reward", 284));

        var next = TextBtn(c, "BtnNextLevel", "btn_green", "Next Level", 58, B, 0, 218, 800, 166, out var nextTxt);
        var map = TextBtn(c, "BtnLevelMap", "btn_blue", "Levels", 42, B, -204, 56, 392, 138, out _);
        var replay = TextBtn(c, "BtnReplay", "btn_gold", "Replay", 42, B, 204, 56, 392, 138, out _);
        Set(ui, "panel", dim.gameObject); Set(ui, "rays", rays.rectTransform); Set(ui, "stars", stars);
        Set(ui, "starOn", Spr("star")); Set(ui, "starOff", Spr("star_empty")); Set(ui, "txtSubtitle", sub);
        Set(ui, "btnNext", next); Set(ui, "txtNext", nextTxt); Set(ui, "btnMap", map); Set(ui, "btnReplay", replay);
        return ui;
    }

    static LevelMapUI BuildLevelMap(Transform cv, Button open)
    {
        var root = Fill(Node(cv, "LevelMapPanel", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<LevelMapUI>();
        var bg = Fill(Img(root, "Window", "bg_gradient", Color.white, C, 0, 0, 0, 0, true));
        var safe = SafeArea(bg.transform);
        Txt(safe, "Title", "Level Map", 72, Color.white, T, 0, -44, 700, 100);
        Txt(safe, "Chapter", "Chapter 1", 36, Hex("#CFE0FF"), T, 0, -140, 700, 52, TextAlignmentOptions.Center, false);
        var close = Btn(safe, "BtnClose", "btn_red", TR, -30, -40, 118, 118);
        Img(close.transform, "Icon", "ic_close", Color.white, C, 0, 6, 58, 58);

        var view = Fill(Img(safe, "ScrollView", null, new Color(1, 1, 1, 0), C, 0, 0, 0, 0, true), 40, 30, 40, 230);
        view.gameObject.AddComponent<RectMask2D>();
        var content = Dock(Node(view.transform, "Content", T, 0, 0, 0, 0), 1, 0, 0, 0, 0);
        var v = content.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = 26; v.childControlWidth = v.childForceExpandWidth = true; v.childControlHeight = v.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var sr = view.gameObject.AddComponent<ScrollRect>();
        sr.content = content; sr.viewport = view.rectTransform; sr.horizontal = false;

        var tile = Img(content, "TileTemplate", "panel", Color.white, C, 0, 0, 1000, 240);
        var lt = tile.gameObject.AddComponent<LevelTile>();
        var badge = Img(tile.transform, "Badge", "circle", Blue, L, 34, 0, 156, 156);
        Set(lt, "badge", badge);
        Set(lt, "txtNumber", Txt(badge.transform, "Number", "1", 78, Color.white, C, 0, 0, 120, 100));
        Set(lt, "lockIcon", Img(badge.transform, "Lock", "ic_lock", Color.white, C, 0, 2, 82, 82).gameObject);
        Set(lt, "txtName", Txt(tile.transform, "Name", "Tiny Mall", 46, Navy, L, 222, 38, 480, 64, AL));
        Set(lt, "txtStatus", Txt(tile.transform, "Status", "Coming soon", 32, Muted, L, 222, -30, 600, 48, AL, false));
        var stars = new Image[3];
        for (int i = 0; i < 3; i++) stars[i] = Img(tile.transform, "Star" + (i + 1), "star_empty", Color.white, L, 218 + i * 78, -38, 74, 74);
        Set(lt, "stars", stars); Set(lt, "starOn", Spr("star")); Set(lt, "starOff", Spr("star_empty"));
        Set(lt, "btnPlay", TextBtn(tile.transform, "BtnPlay", "btn_green", "Play", 44, R, -34, 0, 248, 130, out var play));
        Set(lt, "txtPlay", play); Set(lt, "group", tile.gameObject.AddComponent<CanvasGroup>());
        Set(lt, "badgeOpen", Blue); Set(lt, "badgeLocked", Hex("#97A2C0"));

        Set(ui, "panel", bg.gameObject); Set(ui, "btnOpen", open); Set(ui, "btnClose", close);
        Set(ui, "content", content); Set(ui, "tileTemplate", lt);
        return ui;
    }
}

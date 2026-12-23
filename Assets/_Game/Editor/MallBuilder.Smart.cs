// Assets/_Game/Editor/MallBuilder.Smart.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Advisor tip, settings window, income while away and daily gift.
public static partial class MallBuilder
{
    /// Rings above everyone who is being served. Below the HUD, so buttons stay readable.
    static void BuildServiceRings(Transform cv)
    {
        var root = Fill(Node(cv, "ServiceRings", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<ServiceUI>();
        var ring = Img(root, "Template", "circle", Navy, C, 0, 0, 70, 70);
        var fill = Img(ring.transform, "Fill", "circle", Green, C, 0, 0, 62, 62);
        fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Radial360; fill.fillOrigin = (int)Image.Origin360.Top; fill.fillClockwise = true;
        var center = Img(ring.transform, "Center", "circle", Color.white, C, 0, 0, 42, 42);
        Txt(center.transform, "Seconds", "5", 30, Navy, C, 0, 0, 42, 42);
        Set(ui, "template", ring.rectTransform); Set(ui, "shopColor", Hex("#35D07F")); Set(ui, "gateColor", Hex("#4AA3FF")); Set(ui, "vipColor", Gold);
    }

    static void BuildAdvisor(Transform safe)
    {
        var root = Fill(Node(safe, "Advisor", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<AdvisorUI>();
        var tip = Btn(root, "Tip", "hud_pill", B, 0, 378, 960, 96);
        tip.gameObject.AddComponent<UIPop>();
        var back = Img(tip.transform, "IconBack", "circle", Gold, L, 10, 0, 76, 76);
        Img(back.transform, "Icon", "ic_bulb", Navy, C, 0, 0, 48, 48);
        var txt = Fill(Txt(tip.transform, "Text", "Tip", 32, Color.white, C, 0, 0, 0, 0, AL, false), 104, 8, 84, 8);
        txt.textWrappingMode = TextWrappingModes.Normal;     // long tips use two lines
        Img(tip.transform, "Arrow", "ic_next", Gold, R, -28, 0, 40, 40);
        Set(ui, "tip", tip); Set(ui, "txtTip", txt); Set(ui, "buildBar", safe.Find("BuildPanel"));
    }

    static void BuildSettings(Transform cv, Button open)
    {
        var root = Fill(Node(cv, "Settings", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<SettingsUI>();
        var card = Modal(root, "Window", "Settings", 930, out var window, out var close);
        Button Row(string icon, string label, float y)
        {
            var row = Dock(Img(card, label, "panel", Light, T, 0, 0, 0, 0), 1, 40, 40, y, 170);
            var ib = Img(row.transform, "IconBack", "circle", Blue, L, 28, 0, 110, 110);
            Img(ib.transform, "Icon", icon, Color.white, C, 0, 0, 62, 62);
            Txt(row.transform, "Title", label, 44, Navy, L, 170, 0, 400, 60, AL);
            return TextBtn(row.transform, "Switch" + label, "btn_green", "On", 42, R, -28, 0, 210, 112, out _);
        }
        Set(ui, "switches", new Object[] { Row("ic_music", "Music", -130), Row("ic_sound", "Sound", -320), Row("ic_vibrate", "Vibration", -510) });
        var help = Dock(TextBtn(card, "BtnHelp", "btn_blue", "How to play", 44, B, 0, 0, 0, 0, out _), 0, 40, 40, 44, 140);
        Img(help.transform, "Icon", "ic_help", Color.white, L, 40, 5, 70, 70);
        Set(ui, "btnHelp", help);
        Set(ui, "window", window); Set(ui, "btnOpen", open); Set(ui, "btnClose", close);
        Set(ui, "spriteOn", Spr("btn_green")); Set(ui, "spriteOff", Spr("btn_grey"));
        window.SetActive(false);
    }

    static void BuildReturn(Transform cv)
    {
        var root = Fill(Node(cv, "Return", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<ReturnUI>();

        var away = Modal(root, "AwayWindow", "Welcome Back!", 880, out var awayWin, out var closeAway);
        Object.DestroyImmediate(closeAway.gameObject);      // collecting is the only way out, so nothing gets lost
        var coin = Img(away, "Coin", null, Color.white, T, 0, -120, 170, 170);
        coin.sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/CoinFly.png");
        var time = Txt(away, "Time", "You were away for 1h 5m", 36, Muted, T, 0, -304, 840, 50, TextAlignmentOptions.Center, false);
        var coins = Txt(away, "Amount", "+$500", 84, Green, T, 0, -356, 840, 110);
        var collect = TextBtn(away, "BtnCollect", "btn_green", "Collect", 48, B, 0, 196, 800, 140, out _);
        var twice = Btn(away, "BtnDouble", "btn_purple", B, 0, 40, 800, 140);
        Txt(twice.transform, "Label", "Collect x2", 46, Color.white, L, 170, 6, 290, 64, AL);
        Img(twice.transform, "Gem", "gem", Color.white, R, -220, 6, 64, 64);
        Txt(twice.transform, "Cost", ReturnUI.COST_DOUBLE.ToString(), 46, Color.white, R, -120, 6, 90, 64, AL);

        var daily = Modal(root, "DailyWindow", "Daily Gift", 960, out var dailyWin, out var closeDaily);
        Object.DestroyImmediate(closeDaily.gameObject);
        var cards = new Object[7]; var checks = new Object[7];
        for (int i = 0; i < 7; i++)
        {
            bool last = i == 6;
            float x = last ? 0 : -290 + i % 3 * 290, y = -130 - i / 3 * 216;
            var day = Img(daily, "Day" + (i + 1), "panel", Light, T, x, y, last ? 850 : 270, 196);
            Txt(day.transform, "Title", $"Day {i + 1}", 32, Navy, T, 0, -14, 240, 42);
            Img(day.transform, "Gem", "gem", Color.white, C, -48, -18, 76, 76);
            Txt(day.transform, "Amount", ReturnUI.Gifts[i].ToString(), 48, Purple, C, 46, -18, 90, 64);
            var check = Img(day.transform, "Check", "circle", Green, BR, -10, 10, 58, 58);
            Img(check.transform, "Icon", "ic_check", Color.white, C, 0, 0, 36, 36);
            cards[i] = day; checks[i] = check.gameObject;
        }
        var claim = TextBtn(daily, "BtnClaim", "btn_gold", "Claim", 50, B, 0, 34, 620, 138, out _);
        Img(claim.transform, "Icon", "ic_gift", Color.white, L, 110, 6, 72, 72);

        Set(ui, "awayWindow", awayWin); Set(ui, "txtAwayTime", time); Set(ui, "txtAwayCoins", coins);
        Set(ui, "btnCollect", collect); Set(ui, "btnDouble", twice); Set(ui, "imgDouble", twice.GetComponent<Image>());
        Set(ui, "spriteDouble", Spr("btn_purple")); Set(ui, "spriteDisabled", Spr("btn_grey"));
        Set(ui, "dailyWindow", dailyWin); Set(ui, "dayCards", cards); Set(ui, "dayChecks", checks); Set(ui, "btnClaim", claim);
        Set(ui, "cardToday", Hex("#FFE9A0")); Set(ui, "cardOther", Light);
        awayWin.SetActive(false); dailyWin.SetActive(false);
    }
}

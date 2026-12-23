// Assets/_Game/Editor/MallBuilder.Map.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// City map: one mall per level along a road.
public static partial class MallBuilder
{
    // Pixels from the top left of map_city.png; the road in the picture passes 110 below each spot
    static readonly Vector2 MAP_SIZE = new(1080, 3330);
    static readonly Vector2[] LEVEL_SPOTS = { new(300, 2760), new(780, 2350), new(300, 1920), new(780, 1490), new(300, 1070), new(780, 640) };
    const float MAP_ROAD = 110f;

    static LevelMapUI BuildLevelMap(Transform cv, Button open)
    {
        var root = Fill(Node(cv, "LevelMapPanel", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<LevelMapUI>();
        var bg = Fill(Img(root, "Window", null, Hex("#93D36E"), C, 0, 0, 0, 0, true));

        // The map runs from edge to edge, the header and the card stay in the safe area
        // and the map ends behind the card, so Level 1 can be scrolled clear of it
        var view = Fill(Img(bg.transform, "ScrollView", null, new Color(1, 1, 1, 0), C, 0, 0, 0, 0, true), 0, 200, 0, 0);
        view.gameObject.AddComponent<RectMask2D>();
        var map = Img(view.transform, "Map", "map_city", Color.white, T, 0, 0, MAP_SIZE.x, MAP_SIZE.y);
        map.preserveAspect = false;
        var sr = view.gameObject.AddComponent<ScrollRect>();
        sr.content = map.rectTransform; sr.viewport = view.rectTransform; sr.horizontal = false;
        sr.movementType = ScrollRect.MovementType.Clamped;

        var dots = new Image[LEVEL_SPOTS.Length][];
        dots[0] = new Image[0];
        for (int i = 1; i < LEVEL_SPOTS.Length; i++)
        {
            Vector2 a = LEVEL_SPOTS[i - 1] + Vector2.up * MAP_ROAD, b = LEVEL_SPOTS[i] + Vector2.up * MAP_ROAD;
            dots[i] = new Image[6];
            for (int k = 0; k < 6; k++)
            {
                // Same curve as the road in the picture
                float t = 0.35f + 0.06f * k, u = 1f - t, turn = 3f * u * t * t + t * t * t, rise = 1.5f * u * t + t * t * t;
                Vector2 p = new(Mathf.Lerp(a.x, b.x, turn), Mathf.Lerp(a.y, b.y, rise));
                dots[i][k] = Img(map.transform, $"Road{i}_{k}", "circle", Gold, TL, p.x - 13, -p.y + 13, 26, 26);
            }
        }

        var nodes = new LevelNode[LEVEL_SPOTS.Length];
        for (int i = 0; i < nodes.Length; i++)
        {
            Vector2 p = LEVEL_SPOTS[i];
            // The pivot is in the middle, so a selected mall grows evenly
            var b = Btn(map.transform, "Level" + (i + 1), "map_mall_" + (i + 1), TL, 0, 0, 330, 294);
            var rt = (RectTransform)b.transform;
            rt.pivot = C; rt.anchoredPosition = new Vector2(p.x, -p.y);
            var n = b.gameObject.AddComponent<LevelNode>();
            n.button = b;
            var plate = Img(rt, "Plate", "panel_small", Color.white, B, 0, -76, 310, 100);
            Set(n, "plate", plate); Set(n, "building", b.GetComponent<Image>());
            Set(n, "txtName", Txt(plate.transform, "Name", "1. Tiny Mall", 32, Navy, T, 0, -6, 284, 44));
            Set(n, "txtLocked", Txt(plate.transform, "Locked", "Coming soon", 26, Muted, B, 0, 8, 284, 38, TextAlignmentOptions.Center, false));
            var stars = new Image[3];
            for (int k = 0; k < 3; k++) stars[k] = Img(plate.transform, "Star" + (k + 1), "star_empty", Color.white, B, (k - 1) * 50, 6, 44, 44);
            var locked = Img(rt, "Lock", "circle", Navy, C, 0, -14, 96, 96);
            Img(locked.transform, "Icon", "ic_lock", Color.white, C, 0, 2, 54, 54);
            Set(n, "stars", stars); Set(n, "starOn", Spr("star")); Set(n, "starOff", Spr("star_empty"));
            Set(n, "lockIcon", locked.gameObject); Set(n, "road", dots[i]);
            Set(n, "roadOpen", Gold); Set(n, "roadClosed", new Color(1, 1, 1, .5f));
            Set(n, "lockedTint", Hex("#A7B0C8")); Set(n, "selectedPlate", Hex("#FFE08A"));
            nodes[i] = n;
        }

        // Clouds drift over the part of the city that is not open yet
        Vector2[] sky = { new(450, 620), new(1010, 440), new(560, 330), new(1040, 960) };
        var clouds = new RectTransform[sky.Length];
        for (int i = 0; i < sky.Length; i++)
            clouds[i] = Img(map.transform, "Cloud" + i, "map_cloud", new Color(1, 1, 1, .92f), TL, sky[i].x - 150, -sky[i].y + 84, 300, 167).rectTransform;

        var pin = Img(map.transform, "Pin", "map_pin", Color.white, TL, 0, 0, 96, 120).rectTransform;
        pin.pivot = B;
        Img(pin, "Icon", "ic_shop", Blue, T, 0, -26, 40, 40);

        var safe = SafeArea(bg.transform);
        var title = Img(safe, "Title", "hud_pill", Color.white, TL, 24, -24, 470, 112);
        Img(title.transform, "Icon", "ic_map", Color.white, L, 34, 0, 58, 58);
        Txt(title.transform, "Text", "City Map", 50, Color.white, L, 112, 0, 330, 76, AL);
        var chip = Img(safe, "Stars", "hud_pill", Color.white, TL, 514, -24, 250, 112);
        Img(chip.transform, "Icon", "star", Color.white, L, 26, 0, 72, 72);
        Set(ui, "txtStars", Txt(chip.transform, "Value", "0/9", 46, Color.white, L, 110, 0, 120, 70, AL));
        var close = Btn(safe, "BtnClose", "btn_red", TR, -24, -22, 116, 116);
        Img(close.transform, "Icon", "ic_close", Color.white, C, 0, 6, 58, 58);

        var card = Dock(Img(safe, "Card", "panel", Color.white, B, 0, 0, 0, 0, true), 0, 20, 20, 20, 352).transform;
        var tile = Img(card, "Picture", "panel", Light, TL, 28, -28, 200, 164);
        Set(ui, "imgMall", Img(tile.transform, "Mall", "map_mall_1", Color.white, C, 0, 0, 176, 156));
        Set(ui, "txtName", Txt(card, "Name", "Level 1: Tiny Mall", 44, Navy, TL, 254, -26, 750, 58, AL));
        Set(ui, "txtStatus", Txt(card, "Status", "You are here", 32, Blue, TL, 254, -86, 750, 42, AL, false));
        var icons = new Image[5];
        for (int i = 0; i < 5; i++) icons[i] = Img(card, "Shop" + i, "shop_grocery", Color.white, TL, 420 + i * 70, -132, 62, 62);
        Set(ui, "txtShops", Txt(card, "Shops", "6 shops", 30, Muted, TL, 254, -142, 160, 42, AL)); Set(ui, "shopIcons", icons);

        var row = Dock(Node(card, "Buttons", B, 0, 0, 0, 0), 0, 32, 32, 28, 116);
        var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 20; h.childControlWidth = h.childControlHeight = h.childForceExpandHeight = true; h.childForceExpandWidth = false;
        var play = TextBtn(row, "BtnPlay", "btn_green", "Play", 44, C, 0, 0, 0, 0, out var playTxt);
        play.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        var again = TextBtn(row, "BtnRestart", "btn_gold", "Restart", 36, C, 0, 0, 0, 0, out var againTxt);
        again.gameObject.AddComponent<LayoutElement>().preferredWidth = 270;
        FitSlice(play.GetComponent<Image>(), 116); FitSlice(again.GetComponent<Image>(), 116);

        Set(ui, "panel", bg.gameObject); Set(ui, "btnOpen", open); Set(ui, "btnClose", close);
        Set(ui, "scroll", sr); Set(ui, "nodes", nodes); Set(ui, "pin", pin); Set(ui, "clouds", clouds);
        Set(ui, "btnPlay", play); Set(ui, "btnPlayImage", play.GetComponent<Image>()); Set(ui, "txtPlay", playTxt);
        Set(ui, "spritePlay", Spr("btn_green")); Set(ui, "spriteLocked", Spr("btn_grey"));
        Set(ui, "btnRestart", again); Set(ui, "txtRestart", againTxt);
        return ui;
    }
}

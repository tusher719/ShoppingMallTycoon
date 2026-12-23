// Assets/_Game/Editor/MallBuilder.ShopList.cs
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// My Shops window and the scrolling list helper.
public static partial class MallBuilder
{
    /// Vertical scrolling list inside a window card. Returns the content.
    static RectTransform ScrollList(Transform card, string name, float top, out GameObject root)
    {
        var view = Fill(Img(card, name, null, new Color(1, 1, 1, 0), C, 0, 0, 0, 0, true), 34, 40, 34, top);
        view.gameObject.AddComponent<RectMask2D>();
        var content = Dock(Node(view.transform, "Content", T, 0, 0, 0, 0), 1, 0, 0, 0, 0);
        var v = content.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = 18; v.childControlWidth = v.childForceExpandWidth = true; v.childControlHeight = v.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var sr = view.gameObject.AddComponent<ScrollRect>();
        sr.content = content; sr.viewport = view.rectTransform; sr.horizontal = false;
        root = view.gameObject;
        return content;
    }

    static void BuildShopList(Transform cv, Transform safe)
    {
        var root = Fill(Node(cv, "ShopList", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<ShopListUI>();
        var card = Modal(root, "Window", "My Shops", 1480, out var window, out var close);

        // How the mall is doing, in one strip
        var strip = Dock(Img(card, "Summary", "panel", Hex("#E4F7EC"), T, 0, 0, 0, 0), 1, 34, 34, -110, 144).transform;
        TextMeshProUGUI Cell(string n, float from, float to, string caption, out RectTransform cell)
        {
            cell = Fill(Node(strip, n, C, 0, 0, 0, 0));
            cell.anchorMin = new Vector2(from, 0); cell.anchorMax = new Vector2(to, 1);
            return Txt(cell, "Caption", caption, 26, Muted, B, 0, 18, 290, 36, TextAlignmentOptions.Center);
        }
        Cell("Income", 0f, .37f, "Earning now", out var income);
        Set(ui, "txtIncome", Txt(income, "Value", "$0/min", 42, Navy, T, 0, -24, 310, 54));
        Cell("Happy", .37f, .64f, "Happiness", out var happy);
        Set(ui, "txtHappiness", Txt(happy, "Value", "75%", 42, Navy, T, 0, -24, 220, 54));
        Set(ui, "txtNextStar", Cell("Stars", .64f, 1f, "Stars right now", out var starCell));
        var stars = new Image[3];
        for (int i = 0; i < 3; i++) stars[i] = Img(starCell, "Star" + i, "star_empty", Color.white, T, (i - 1) * 66, -20, 62, 62);
        Set(ui, "stars", stars); Set(ui, "starOn", Spr("star")); Set(ui, "starOff", Spr("star_empty"));
        Img(strip, "Line1", null, Hex("#BFE5CF"), L, 330, 0, 3, 96); Img(strip, "Line2", null, Hex("#BFE5CF"), L, 571, 0, 3, 96);

        Set(ui, "txtCount", Txt(card, "Count", "5 of 16 shops", 34, Navy, TL, 54, -280, 400, 50, AL));
        var sort = TextBtn(card, "BtnSort", "btn_blue", "Sort: Cheapest", 32, TR, -34, -266, 400, 84, out var sortTxt);
        Set(ui, "btnSort", sort); Set(ui, "txtSort", sortTxt);

        var content = ScrollList(card, "ScrollView", 366, out _);
        var b = Btn(content, "ShopRow", "panel", C, 0, 0, 892, 164);
        b.GetComponent<Image>().color = Light;
        var row = b.gameObject.AddComponent<ShopListRow>();
        var tile = Img(b.transform, "IconBack", "panel", Color.white, L, 18, 0, 128, 128);
        Set(row, "icon", Img(tile.transform, "Icon", "shop_grocery", Color.white, C, 0, 0, 100, 100));
        Set(row, "txtName", Txt(b.transform, "Name", "Fresh Basket", 36, Navy, TL, 164, -16, 300, 48, AL));
        Set(row, "txtLevel", Txt(b.transform, "Level", "Level 1 / 20", 28, Blue, TL, 470, -20, 172, 40, TextAlignmentOptions.Right));
        Set(row, "txtState", Txt(b.transform, "State", "$0/min", 28, Muted, TL, 164, -68, 478, 38, AL, false));
        Set(row, "levelBar", Bar(b.transform, "Bar", Hex("#D3DCF2"), Blue, TL, 164, -122, 478, 14));
        var up = TextBtn(b.transform, "BtnRowUpgrade", "btn_green", "$100", 36, R, -18, 0, 210, 112, out var price);
        Set(row, "savedBar", Dock(Bar(up.transform, "Saved", new Color(0, 0, 0, .22f), Gold, B, 0, 0, 0, 10), 0, 30, 30, 20, 10));
        Set(row, "btnShow", b); Set(row, "btnUpgrade", up); Set(row, "upgrade", up.gameObject.AddComponent<UIHold>()); Set(row, "txtPrice", price);
        Set(row, "spriteEnabled", Spr("btn_green")); Set(row, "spriteDisabled", Spr("btn_grey"));

        var hud = safe.Find("HUD");
        Set(ui, "btnOpen", new[] { "BtnShops", "Shops", "Satisfaction" }.Select(n => hud.Find(n).GetComponent<Button>()).ToArray());
        Set(ui, "btnGate", hud.Find("Customers").GetComponent<Button>());
        Set(ui, "content", content); Set(ui, "rowTemplate", row); Set(ui, "window", window); Set(ui, "btnClose", close);
        Set(safe.Find("BuildPanel").GetComponent<BuildUI>(), "shopList", ui);
    }
}

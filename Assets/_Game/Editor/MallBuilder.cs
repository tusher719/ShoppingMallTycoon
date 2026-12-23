// Assets/_Game/Editor/MallBuilder.cs
// Builds the art import settings, data assets, prefabs, environment and UI for every scene.
// Menu: MallTycoon > Rebuild Everything. Re-running REPLACES each scene's Canvas and "Decor" object.
using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static partial class MallBuilder
{
    const string G = "Assets/_Game/";
    static TMP_FontAsset _bold, _semi;

    static readonly Color Navy = Hex("#1B2559"), Muted = Hex("#6B7699"), Light = Hex("#EEF3FF"),
        Blue = Hex("#2F7BF2"), Green = Hex("#1FA85B"), Gold = Hex("#FFC93D"), Purple = Hex("#7A4BF0");

    [MenuItem("MallTycoon/Rebuild Everything")]
    public static void RebuildAll()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("[MallBuilder] Stop Play mode first."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        ImportArt();
        _bold = MakeFont("Poppins-Bold");
        _semi = MakeFont("Poppins-SemiBold");
        BuildMaterials();
        BuildCustomerPrefab();
        BuildData();

        BuildLoading();
        BuildOnboarding();
        BuildLevel(0, G + "Scenes/Level_01.unity");
        if (!File.Exists(G + "Scenes/Level_02.unity"))
            AssetDatabase.CopyAsset(G + "Scenes/Level_01.unity", G + "Scenes/Level_02.unity");
        BuildLevel(1, G + "Scenes/Level_02.unity");
        if (!File.Exists(G + "Scenes/Level_03.unity"))
            AssetDatabase.CopyAsset(G + "Scenes/Level_02.unity", G + "Scenes/Level_03.unity");
        BuildLevel(2, G + "Scenes/Level_03.unity");
        if (!File.Exists(G + "Scenes/Level_04.unity"))
            AssetDatabase.CopyAsset(G + "Scenes/Level_03.unity", G + "Scenes/Level_04.unity");
        BuildLevel(3, G + "Scenes/Level_04.unity");
        if (!File.Exists(G + "Scenes/Level_05.unity"))
            AssetDatabase.CopyAsset(G + "Scenes/Level_04.unity", G + "Scenes/Level_05.unity");
        BuildLevel(4, G + "Scenes/Level_05.unity");

        EditorBuildSettings.scenes = new[] { "LoadingScreen", "Onboarding", "Level_01", "Level_02", "Level_03", "Level_04", "Level_05" }
            .Select(s => new EditorBuildSettingsScene(G + $"Scenes/{s}.unity", true)).ToArray();
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(G + "Scenes/Level_01.unity");
        Debug.Log("[MallBuilder] DONE");
    }

    // ── Assets ───────────────────────────────────────────────

    static void ImportArt()
    {
        AssetDatabase.Refresh();
        var bgm = (AudioImporter)AssetImporter.GetAtPath(G + "Audio/bgm_mall.wav");
        if (bgm.defaultSampleSettings.loadType != AudioClipLoadType.Streaming)
        {
            var s = bgm.defaultSampleSettings;
            s.loadType = AudioClipLoadType.Streaming; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .45f;
            bgm.defaultSampleSettings = s;
            bgm.SaveAndReimport();
        }
        var logo = (TextureImporter)AssetImporter.GetAtPath(G + "Art/ShoppingMallTycoon.png");
        if (logo.textureType != TextureImporterType.Sprite || logo.spriteImportMode != SpriteImportMode.Single)
        {
            logo.textureType = TextureImporterType.Sprite; logo.spriteImportMode = SpriteImportMode.Single;
            logo.alphaIsTransparency = true; logo.SaveAndReimport();
        }
        foreach (string path in Directory.GetFiles(G + "Art/UI", "*.png").Select(p => p.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            string n = Path.GetFileNameWithoutExtension(path);
            bool texture = n == "tile_floor" || n == "stripes";
            ti.textureType = texture ? TextureImporterType.Default : TextureImporterType.Sprite;
            ti.mipmapEnabled = texture || n.StartsWith("ic_") || n.StartsWith("shop_") || n.StartsWith("star") || n.StartsWith("story_") || n.StartsWith("map_mall") || n == "gem";
            ti.wrapMode = texture ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.alphaIsTransparency = !texture;
            ti.textureCompression = TextureImporterCompression.Compressed;
            ti.maxTextureSize = n == "map_city" ? 4096 : 2048;
            if (!texture)
            {
                ti.spriteImportMode = SpriteImportMode.Single;
                var s = new TextureImporterSettings();
                ti.ReadTextureSettings(s);
                s.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(s);
                float b = n.StartsWith("btn_") ? 62 : n == "panel" ? 50 : n == "panel_small" ? 25
                    : n == "pill" || n == "hud_pill" ? 47 : n == "card_shadow" ? 82 : 0;
                ti.spriteBorder = new Vector4(b, b, b, b);
            }
            ti.SaveAndReimport();
        }
    }

    static Sprite Logo() => AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/ShoppingMallTycoon.png");

    static Sprite Spr(string n)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(G + $"Art/UI/{n}.png");
        if (s == null) Debug.LogError("[MallBuilder] Missing sprite " + n);
        return s;
    }

    static TMP_FontAsset MakeFont(string n)
    {
        string path = G + $"Fonts/{n} SDF.asset";
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (existing != null) return existing;

        var font = AssetDatabase.LoadAssetAtPath<Font>(G + $"Fonts/{n}.ttf");
        var fa = TMP_FontAsset.CreateFontAsset(font, 80, 8, GlyphRenderMode.SDFAA, 1024, 1024);
        AssetDatabase.CreateAsset(fa, path);
        fa.material.name = n + " Material";
        fa.atlasTexture.name = n + " Atlas";
        AssetDatabase.AddObjectToAsset(fa.material, fa);
        AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
        // Bake ASCII, then lock the atlas so Play mode never edits the asset
        fa.TryAddCharacters(new string(Enumerable.Range(32, 95).Select(i => (char)i).ToArray()));
        fa.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        return fa;
    }

    /// Poppins-Bold with a navy outline, for text drawn over the 3D world.
    static Material OutlineMaterial()
    {
        string path = G + "Fonts/Poppins-Bold Outline.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        m = new Material(_bold.material);
        m.EnableKeyword("OUTLINE_ON");
        m.SetColor(ShaderUtilities.ID_OutlineColor, Navy);
        m.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.3f);
        m.SetFloat(ShaderUtilities.ID_FaceDilate, 0.25f);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static T Asset<T>(string path) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (a != null) return a;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        a = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(a, path);
        return a;
    }

    // Opening a scene unloads unreferenced assets, so always fetch this after OpenScene
    static LevelCatalog Catalog() => AssetDatabase.LoadAssetAtPath<LevelCatalog>(G + "ScriptableObjects/Levels/LevelCatalog.asset");

    static void BuildData()
    {
        var grocery = Asset<ShopData>(G + "ScriptableObjects/Shops/GroceryShop_Data.asset");
        ShopBalance(grocery, 100, 20, "Fresh Basket", "Green Cart", "Daily Harvest", "Happy Pantry", "Farm Corner", "Sunny Market");
        grocery.shopIcon = Spr("shop_grocery");
        grocery.accentColor = Hex("#2FA866");
        grocery.shopPrefab = BuildShopPrefab(G + "Prefabs/GroceryShop.prefab", grocery, "GROCERY", "Mat_Accent_Grocery", GroceryDisplay);
        EditorUtility.SetDirty(grocery);

        bool isNew = !File.Exists(G + "ScriptableObjects/Shops/ClothingShop_Data.asset");
        var clothing = Asset<ShopData>(G + "ScriptableObjects/Shops/ClothingShop_Data.asset");
        if (isNew) { clothing.shopName = "Clothing Shop"; clothing.unlockLevel = 2; }
        ShopBalance(clothing, 250, 40, "Urban Thread", "Velvet Rose", "Style Loft", "Silk Avenue", "Trendy Tailor", "Blue Denim");
        clothing.shopIcon = Spr("shop_clothing");
        clothing.accentColor = Hex("#E2488F");
        if (!File.Exists(G + "Prefabs/ClothingShop.prefab"))
            AssetDatabase.CopyAsset(G + "Prefabs/GroceryShop.prefab", G + "Prefabs/ClothingShop.prefab");
        clothing.shopPrefab = BuildShopPrefab(G + "Prefabs/ClothingShop.prefab", clothing, "FASHION", "Mat_Accent_Clothing", ClothingDisplay);
        EditorUtility.SetDirty(clothing);

        isNew = !File.Exists(G + "ScriptableObjects/Shops/ShoeShop_Data.asset");
        var shoes = Asset<ShopData>(G + "ScriptableObjects/Shops/ShoeShop_Data.asset");
        if (isNew) { shoes.shopName = "Shoe Shop"; shoes.unlockLevel = 3; }
        ShopBalance(shoes, 500, 75, "Sole Mate", "Quick Step", "Lace Up", "Stride Zone", "City Kicks", "Sneaker Lab");
        shoes.shopIcon = Spr("shop_shoes");
        shoes.accentColor = Hex("#F07F1E");
        if (!File.Exists(G + "Prefabs/ShoeShop.prefab"))
            AssetDatabase.CopyAsset(G + "Prefabs/GroceryShop.prefab", G + "Prefabs/ShoeShop.prefab");
        shoes.shopPrefab = BuildShopPrefab(G + "Prefabs/ShoeShop.prefab", shoes, "SHOES", "Mat_Accent_Shoes", ShoeDisplay);
        EditorUtility.SetDirty(shoes);

        isNew = !File.Exists(G + "ScriptableObjects/Shops/CoffeeShop_Data.asset");
        var coffee = Asset<ShopData>(G + "ScriptableObjects/Shops/CoffeeShop_Data.asset");
        if (isNew) { coffee.shopName = "Coffee Shop"; coffee.unlockLevel = 4; coffee.givesEnergy = true; }
        ShopBalance(coffee, 1000, 140, "Bean There", "Daily Grind", "Mocha House", "Cozy Cup", "Latte Lane", "Roast & Co");
        coffee.shopIcon = Spr("shop_coffee");
        coffee.accentColor = Hex("#8A5232");
        if (!File.Exists(G + "Prefabs/CoffeeShop.prefab"))
            AssetDatabase.CopyAsset(G + "Prefabs/GroceryShop.prefab", G + "Prefabs/CoffeeShop.prefab");
        coffee.shopPrefab = BuildShopPrefab(G + "Prefabs/CoffeeShop.prefab", coffee, "COFFEE", "Mat_Accent_Coffee", CoffeeDisplay);
        EditorUtility.SetDirty(coffee);

        isNew = !File.Exists(G + "ScriptableObjects/Shops/FoodCourt_Data.asset");
        var food = Asset<ShopData>(G + "ScriptableObjects/Shops/FoodCourt_Data.asset");
        if (isNew) { food.shopName = "Food Court"; food.unlockLevel = 5; food.comboBonus = .25f; }
        ShopBalance(food, 2000, 230, "Burger Barn", "Pizza Point", "Noodle Nook", "Taco Town", "Grill House", "Hot Dog Hub");
        food.shopIcon = Spr("shop_food");
        food.accentColor = Hex("#E4472F");
        if (!File.Exists(G + "Prefabs/FoodCourt.prefab"))
            AssetDatabase.CopyAsset(G + "Prefabs/GroceryShop.prefab", G + "Prefabs/FoodCourt.prefab");
        food.shopPrefab = BuildShopPrefab(G + "Prefabs/FoodCourt.prefab", food, "FOOD", "Mat_Accent_Food", FoodDisplay);
        EditorUtility.SetDirty(food);

        LevelData Level(int n, string name, bool soon, System.Action<LevelData> fill)
        {
            string p = G + $"ScriptableObjects/Levels/Level_{n:00}_Data.asset";
            bool created = !File.Exists(p);
            var d = Asset<LevelData>(p);
            bool released = d.comingSoon && !soon;  // replaces the "coming soon" placeholder
            if (created || released)  // never overwrite balance values tuned in the Inspector
            {
                d.levelNumber = n; d.levelName = name; d.sceneName = $"Level_{n:00}"; d.comingSoon = soon;
                if (released) d.balanceVersion = 0;     // the placeholder has no real balance yet
                fill?.Invoke(d);
            }
            LevelBalance(d);
            EditorUtility.SetDirty(d);
            return d;
        }

        var catalog = Asset<LevelCatalog>(G + "ScriptableObjects/Levels/LevelCatalog.asset");
        catalog.levels = new[]
        {
            Level(1, "Tiny Mall", false, d =>
            {
                d.shops = new[] { grocery };
                d.maxShops = 6;
            }),
            Level(2, "Fashion Corner", false, d =>
            {
                d.shops = new[] { grocery, clothing };
                d.maxShops = 9;
            }),
            Level(3, "Shoe Street", false, d =>
            {
                d.shops = new[] { grocery, clothing, shoes };
                d.maxShops = 12;
            }),
            Level(4, "Coffee Court", false, d =>
            {
                d.shops = new[] { grocery, clothing, shoes, coffee };
                d.maxShops = 14;
            }),
            Level(5, "Food Plaza", false, d =>
            {
                d.shops = new[] { grocery, clothing, shoes, coffee, food };
                d.maxShops = 16;
            }),
            Level(6, "Tech City", true, d => d.maxCustomers = 60),
        };
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
    }

    // ── UI helpers ───────────────────────────────────────────

    static Color Hex(string h, float a = 1f) { ColorUtility.TryParseHtmlString(h, out var c); c.a = a; return c; }

    static RectTransform Node(Transform p, string n, Vector2 anchor, float x, float y, float w, float h)
    {
        var rt = (RectTransform)new GameObject(n, typeof(RectTransform)).transform;
        rt.SetParent(p, false);
        rt.gameObject.layer = 5;
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    /// Stretch to the parent with insets.
    static T Fill<T>(T c, float l = 0, float b = 0, float r = 0, float t = 0) where T : Component
    {
        var rt = (RectTransform)c.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        return c;
    }

    /// Stretch horizontally, fixed height, docked to the top (edge 1) or bottom (edge 0).
    static T Dock<T>(T c, float edge, float l, float r, float offset, float h) where T : Component
    {
        var rt = (RectTransform)c.transform;
        rt.anchorMin = new Vector2(0, edge); rt.anchorMax = new Vector2(1, edge); rt.pivot = new Vector2(0.5f, edge);
        rt.offsetMin = new Vector2(l, 0); rt.offsetMax = new Vector2(-r, 0);
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);
        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, offset);
        FitSlice(c.GetComponent<Image>(), h);
        return c;
    }

    /// Shrinks 9-slice corners evenly when the image is shorter than its borders (keeps pills round).
    static void FitSlice(Image img, float h)
    {
        if (img == null || img.sprite == null || img.type != Image.Type.Sliced || h <= 0f) return;
        img.pixelsPerUnitMultiplier = Mathf.Max(1f, (img.sprite.border.y + img.sprite.border.w) / h);
    }

    static readonly Vector2 C = new(.5f, .5f), L = new(0, .5f), R = new(1, .5f), T = new(.5f, 1), B = new(.5f, 0),
        TL = new(0, 1), TR = new(1, 1), BL = new(0, 0), BR = new(1, 0);

    static Image Img(Transform p, string n, string sprite, Color c, Vector2 anchor, float x, float y, float w, float h, bool ray = false)
    {
        var img = Node(p, n, anchor, x, y, w, h).gameObject.AddComponent<Image>();
        if (sprite != null) img.sprite = Spr(sprite);
        img.color = c;
        img.raycastTarget = ray;
        if (img.sprite != null && img.sprite.border != Vector4.zero) { img.type = Image.Type.Sliced; FitSlice(img, h); }
        else if (sprite != null && sprite != "bg_gradient") img.preserveAspect = true;
        return img;
    }

    static TextMeshProUGUI Txt(Transform p, string n, string s, float size, Color c, Vector2 anchor, float x, float y, float w, float h,
        TextAlignmentOptions al = TextAlignmentOptions.Center, bool bold = true)
    {
        var t = Node(p, n, anchor, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = bold ? _bold : _semi;
        t.text = s; t.fontSize = size; t.color = c; t.alignment = al; t.raycastTarget = false;
        t.enableAutoSizing = true; t.fontSizeMax = size; t.fontSizeMin = size * 0.55f;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }

    static Button Btn(Transform p, string n, string sprite, Vector2 anchor, float x, float y, float w, float h)
    {
        var img = Img(p, n, sprite, Color.white, anchor, x, y, w, h, true);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        var cb = b.colors;
        cb.pressedColor = new Color(.82f, .82f, .82f); cb.disabledColor = Color.white; cb.fadeDuration = 0.06f;
        b.colors = cb;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        return b;
    }

    static Button TextBtn(Transform p, string n, string sprite, string label, float size, Vector2 anchor, float x, float y, float w, float h, out TextMeshProUGUI txt)
    {
        var b = Btn(p, n, sprite, anchor, x, y, w, h);
        txt = Fill(Txt(b.transform, "Label", label, size, Color.white, C, 0, 0, 0, 0), 20, 16, 20, 6);
        return b;
    }

    static UIProgressBar Bar(Transform p, string n, Color back, Color front, Vector2 anchor, float x, float y, float w, float h)
    {
        var bg = Img(p, n, "pill", back, anchor, x, y, w, h);
        var fill = Fill(Img(bg.transform, "Fill", "pill", front, C, 0, 0, 0, 0));
        ((RectTransform)fill.transform).anchorMax = new Vector2(0.4f, 1f);
        fill.pixelsPerUnitMultiplier = bg.pixelsPerUnitMultiplier;
        var bar = bg.gameObject.AddComponent<UIProgressBar>();
        Set(bar, "fill", fill.rectTransform);
        return bar;
    }

    static void Set(Object target, string field, object value)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p == null) { Debug.LogError($"[MallBuilder] {target.GetType().Name}.{field} not found"); return; }
        Assign(p, value);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Assign(SerializedProperty p, object v)
    {
        switch (v)
        {
            case System.Array arr:
                p.arraySize = arr.Length;
                for (int i = 0; i < arr.Length; i++) Assign(p.GetArrayElementAtIndex(i), arr.GetValue(i));
                break;
            case Color c: p.colorValue = c; break;
            case float f: p.floatValue = f; break;
            case int i: p.intValue = i; break;
            case bool b: p.boolValue = b; break;
            case string s: p.stringValue = s; break;
            case Vector3 v3: p.vector3Value = v3; break;
            case Object o: p.objectReferenceValue = o; break;
            case null: p.objectReferenceValue = null; break;
            default: Debug.LogError("[MallBuilder] Unsupported value for " + p.propertyPath); break;
        }
    }

    static RectTransform NewCanvas()
    {
        foreach (var old in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (old != null && old.isRootCanvas) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)) { layer = 5 };
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var cs = go.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1080, 1920);
        cs.matchWidthOrHeight = 0f;  // portrait game: keep widths exact, let height vary
        return (RectTransform)go.transform;
    }

    static RectTransform SafeArea(Transform canvas)
    {
        var rt = Fill(Node(canvas, "SafeArea", C, 0, 0, 0, 0));
        rt.gameObject.AddComponent<SafeAreaHandler>();
        return rt;
    }

    /// Dimmed full-screen modal with a titled card. Returns the card.
    static RectTransform Modal(Transform canvas, string name, string title, float h, out GameObject root, out Button close)
    {
        var dim = Fill(Img(canvas, name, null, Hex("#0A1030", .72f), C, 0, 0, 0, 0, true));
        root = dim.gameObject;
        var card = Img(dim.transform, "Card", "panel", Color.white, C, 0, 0, 960, h, true);
        card.gameObject.AddComponent<UIPop>();
        var head = Img(card.transform, "Header", "btn_blue", Color.white, T, 0, 46, 640, 130);
        Fill(Txt(head.transform, "Title", title, 54, Color.white, C, 0, 0, 0, 0), 30, 16, 30, 6);
        close = Btn(card.transform, "BtnClose", "btn_red", TR, 22, 22, 112, 112);
        Img(close.transform, "Icon", "ic_close", Color.white, C, 0, 6, 56, 56);
        return card.rectTransform;
    }
}

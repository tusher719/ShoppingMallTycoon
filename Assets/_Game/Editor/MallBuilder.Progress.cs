// Assets/_Game/Editor/MallBuilder.Progress.cs
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Everything that grows with the player: shop stages, gate, balance data, story and guide.
public static partial class MallBuilder
{
    /// Raise this to write the balance values below into existing assets once. Later Inspector changes are kept.
    const int BALANCE = 6;

    // ── Balance ──────────────────────────────────────────────

    static void ShopBalance(ShopData d, float cost, float income, params string[] names)
    {
        if (d.balanceVersion >= BALANCE) return;
        d.balanceVersion = BALANCE;
        d.upgradeCostFactor = cost >= 500 ? .7f : cost >= 250 ? .6f : .45f; d.upgradeCostGrowth = 1.3f;
        d.baseCost = cost; d.baseIncome = income; d.names = names;
    }

    static Mission M(MissionType type, int target, int coins, int gems = 0, int shops = 1) =>
        new Mission { type = type, target = target, rewardCoins = coins, rewardGems = gems, shops = shops };

    static void LevelBalance(LevelData d)
    {
        if (d.balanceVersion >= BALANCE) return;
        d.balanceVersion = BALANCE;
        switch (d.levelNumber)
        {
            case 1:
                d.startingCoins = 150; d.maxCustomers = 28; d.spawnInterval = 3f; d.gateUpgradeCost = 80; d.ticketPrice = 3; d.servedPerExpectation = 14;
                d.missions = new[]
                {
                    M(MissionType.BuildShops, 1, 50), M(MissionType.ShopLevel, 5, 100), M(MissionType.ServeCustomers, 20, 100),
                    M(MissionType.BuildShops, 3, 250), M(MissionType.GateLevel, 3, 250), M(MissionType.ShopLevel, 10, 400, 5),
                    M(MissionType.BuildShops, 5, 700), M(MissionType.Happiness, 75, 500), M(MissionType.ShopLevel, 10, 1200, 5, 3),
                    M(MissionType.ServeCustomers, 250, 1500), M(MissionType.ShopLevel, 15, 2000, 10), M(MissionType.GateLevel, 6, 1500),
                    M(MissionType.ShopLevel, 20, 3000, 15, 2)
                };
                break;
            case 2:
                d.startingCoins = 300; d.maxCustomers = 36; d.spawnInterval = 2.5f; d.gateUpgradeCost = 150; d.ticketPrice = 6; d.servedPerExpectation = 14;
                d.missions = new[]
                {
                    M(MissionType.BuildShops, 2, 150), M(MissionType.ShopLevel, 5, 200), M(MissionType.ServeCustomers, 40, 300),
                    M(MissionType.BuildShops, 4, 500), M(MissionType.GateLevel, 4, 600), M(MissionType.ShopLevel, 10, 800, 5, 2),
                    M(MissionType.BuildShops, 6, 1000), M(MissionType.Happiness, 78, 1000), M(MissionType.ShopLevel, 15, 2000, 10),
                    M(MissionType.ServeCustomers, 400, 2500), M(MissionType.BuildShops, 9, 3000), M(MissionType.GateLevel, 8, 3000),
                    M(MissionType.ShopLevel, 15, 5000, 10, 5), M(MissionType.ShopLevel, 20, 10000, 15, 4)
                };
                break;
            case 3:
                d.startingCoins = 600; d.maxCustomers = 44; d.spawnInterval = 2f; d.gateUpgradeCost = 300; d.ticketPrice = 10; d.servedPerExpectation = 18;
                d.missions = new[]
                {
                    M(MissionType.BuildShops, 3, 300), M(MissionType.ShopLevel, 5, 500, 0, 2), M(MissionType.ServeCustomers, 60, 600),
                    M(MissionType.BuildShops, 5, 1200), M(MissionType.GateLevel, 4, 1500), M(MissionType.ShopLevel, 10, 3000, 5, 3),
                    M(MissionType.Happiness, 80, 3000), M(MissionType.BuildShops, 8, 5000), M(MissionType.ServeCustomers, 450, 5000),
                    M(MissionType.ShopLevel, 15, 7000, 10, 3), M(MissionType.GateLevel, 9, 8000), M(MissionType.BuildShops, 12, 10000),
                    M(MissionType.ShopLevel, 15, 15000, 10, 7), M(MissionType.ShopLevel, 20, 30000, 20, 5)
                };
                break;
            case 4:
                d.startingCoins = 1000; d.maxCustomers = 50; d.spawnInterval = 1.7f; d.gateUpgradeCost = 500; d.ticketPrice = 16; d.servedPerExpectation = 20;
                d.missions = new[]
                {
                    M(MissionType.BuildShops, 4, 500), M(MissionType.ShopLevel, 5, 800, 0, 3), M(MissionType.ServeCustomers, 80, 1000),
                    M(MissionType.BuildShops, 6, 2000), M(MissionType.GateLevel, 5, 2500), M(MissionType.ShopLevel, 10, 4000, 5, 4),
                    M(MissionType.BuildShops, 9, 6000), M(MissionType.Happiness, 85, 5000), M(MissionType.ServeCustomers, 700, 8000),
                    M(MissionType.ShopLevel, 15, 10000, 10, 5), M(MissionType.GateLevel, 10, 12000), M(MissionType.BuildShops, 14, 15000),
                    M(MissionType.ShopLevel, 15, 20000, 10, 10), M(MissionType.ShopLevel, 20, 60000, 25, 10)
                };
                break;
            case 5:
                d.startingCoins = 2000; d.maxCustomers = 55; d.spawnInterval = 1.5f; d.gateUpgradeCost = 900; d.ticketPrice = 25; d.servedPerExpectation = 22;
                d.missions = new[]
                {
                    M(MissionType.BuildShops, 5, 800), M(MissionType.ShopLevel, 5, 1200, 0, 3), M(MissionType.ServeCustomers, 100, 1500),
                    M(MissionType.BuildShops, 7, 3500), M(MissionType.GateLevel, 5, 4000), M(MissionType.ShopLevel, 10, 7000, 5, 5),
                    M(MissionType.BuildShops, 11, 10000), M(MissionType.Happiness, 87, 8000), M(MissionType.ServeCustomers, 800, 15000),
                    M(MissionType.ShopLevel, 15, 18000, 10, 6), M(MissionType.GateLevel, 10, 20000), M(MissionType.BuildShops, 16, 25000),
                    M(MissionType.ShopLevel, 15, 35000, 10, 12), M(MissionType.ShopLevel, 20, 100000, 30, 11)
                };
                break;
        }
    }

    // ── Shop parts that appear with the level ────────────────

    static void ShopParts(GameObject root, Transform m, string acc)
    {
        // Level 5: garden front
        var s1 = Group(m, "Stage 5");
        foreach (int s in new[] { -1, 1 })
        {
            Box(s1, "Pot", "Mat_Pot", s * 1.95f, 2.75f, -1.75f, .5f, .4f, .5f);
            Ball(s1, "Bush", "Mat_LeafLight", s * 1.95f, 3.1f, -1.75f, .7f);
            Box(s1, "Ivy", "Mat_Leaf", s * 2.03f, 1.2f, -1.7f, .12f, 2.1f, .5f);
        }
        // Level 10: second floor
        var s2 = Group(m, "Stage 10");
        Box(s2, "Floor2", "Mat_ShopWall", 0, 3.25f, .75f, 3.4f, 1.6f, 2.5f);
        Box(s2, "Roof2", "Mat_Roof", 0, 4.12f, .75f, 3.7f, .16f, 2.8f);
        for (int i = -1; i <= 1; i++) Box(s2, "Window2", "Mat_Glass", i * 1.05f, 3.6f, -.52f, .75f, .7f, .06f);
        Box(s2, "Trim2", acc, 0, 4.25f, -.62f, 3.7f, .22f, .12f);
        Box(s2, "Skylight2", "Mat_Glass", -.7f, 4.24f, .9f, 1.3f, .08f, 1.2f);
        Box(s2, "Planter2", "Mat_Pot", 1f, 4.4f, .9f, .8f, .4f, .8f);
        Ball(s2, "Bush2", "Mat_LeafLight", 1f, 4.8f, .9f, .9f);
        // Level 15: golden trim and carpet
        var s3 = Group(m, "Stage 15");
        Box(s3, "GoldF", "Mat_Yellow", 0, 2.38f, -2f, 4.4f, .12f, .2f);
        foreach (int s in new[] { -1, 1 })
        {
            Box(s3, "GoldSide", "Mat_Yellow", s * 2.1f, 2.7f, .1f, .2f, .12f, 4.2f);
            Box(s3, "Column", "Mat_Yellow", s * 1.98f, 1.2f, -1.86f, .2f, 2.2f, .2f);
        }
        Box(s3, "CarpetEdge", "Mat_Yellow", 0, .065f, -3.3f, 1.7f, .02f, 2.1f);
        Box(s3, "Carpet", acc, 0, .075f, -3.3f, 1.45f, .02f, 2.1f);
        // Level 20: star tower
        var s4 = Group(m, "Stage 20");
        Box(s4, "Tower", acc, 0, 4.75f, .75f, 1.7f, 1.1f, 1.7f);
        Box(s4, "TowerTop", "Mat_Yellow", 0, 5.36f, .75f, 1.95f, .14f, 1.95f);
        Star(s4, new Vector3(0, 6.3f, .4f), .95f, 40f);
        foreach (int s in new[] { -1, 1 })
        {
            Box(s4, "Pole", "Mat_White", s * 1.6f, 4.9f, .1f, .08f, 1.5f, .08f);
            Box(s4, "Flag", "Mat_Yellow", s * 1.6f + .36f, 5.4f, .1f, .7f, .42f, .04f);
        }

        // One lamp per level on the edge of the awning
        var lamps = new List<GameObject>();
        for (int i = 0; i < 4; i++)
        {
            float x = -1.35f + i * .9f;
            Box(m, "LampBase", "Mat_Dark", x, 1.46f, -2.66f, .24f, .24f, .1f);
            lamps.Add(Box(m, "LampLit", "Mat_Lamp", x, 1.46f, -2.7f, .3f, .3f, .1f));
        }

        // Waiting chairs beside the door, facing the street
        var chairs = new List<GameObject>();
        foreach (float x in new[] { -2.6f, 2.6f, -3.15f, 3.15f })
        {
            var c = Group(m, "Chair"); c.localPosition = new Vector3(x, 0, -1.95f);
            Box(c, "Seat", "Mat_White", 0, .44f, 0, .48f, .1f, .5f);
            Box(c, "Back", acc, 0, .78f, .24f, .48f, .6f, .08f);
            foreach (int s in new[] { -1, 1 }) Box(c, "Leg", "Mat_Dark", s * .19f, .2f, 0, .06f, .4f, .42f);
            chairs.Add(c.gameObject);
        }

        var badge = Group(m, "LevelBadge"); badge.localPosition = new Vector3(1.95f, 4.25f, -2f); badge.localEulerAngles = new Vector3(20, 0, 0);
        Prim(badge, PrimitiveType.Cylinder, "Ring", "Mat_White", Vector3.zero, new Vector3(1.05f, .05f, 1.05f), new Vector3(90, 0, 0));
        Prim(badge, PrimitiveType.Cylinder, "Disc", "Mat_Yellow", new Vector3(0, 0, -.04f), new Vector3(.88f, .05f, .88f), new Vector3(90, 0, 0));
        Sign(badge, "1", new Vector3(0, 0, -.12f), 5.5f, Navy, 0f, new Vector2(.8f, .7f));

        TextMeshPro Text(Transform t)
        {
            var text = t.GetComponentInChildren<TextMeshPro>();
            text.enableAutoSizing = true; text.fontSizeMin = 1.5f; text.fontSizeMax = text.fontSize;
            return text;
        }
        var look = root.GetComponent<ShopLook>();
        if (look == null) look = root.AddComponent<ShopLook>();
        Set(look, "stages", new[] { s1.gameObject, s2.gameObject, s3.gameObject, s4.gameObject });
        Set(look, "lamps", lamps.ToArray()); Set(look, "chairs", chairs.ToArray());
        Set(look, "signText", Text(m.Find("Sign"))); Set(look, "levelText", Text(badge));
    }

    static void Star(Transform p, Vector3 pos, float size, float tilt)
    {
        var t = Group(p, "Star"); t.localPosition = pos; t.localEulerAngles = new Vector3(tilt, 0, 0);
        t.localScale = Vector3.one * size;
        t.gameObject.AddComponent<MeshFilter>().sharedMesh = StarMesh();
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat("Mat_Yellow");
    }

    /// Five-pointed star with a raised center, one unit in radius, facing -Z.
    static Mesh StarMesh()
    {
        string path = G + "Art/Star.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh != null) return mesh;
        var verts = new List<Vector3>();
        Vector3 P(int i) => new Vector3(Mathf.Sin(i * Mathf.PI / 5f), Mathf.Cos(i * Mathf.PI / 5f), 0) * (i % 2 == 0 ? 1f : .48f);
        for (int i = 0; i < 10; i++)
        {
            verts.AddRange(new[] { new Vector3(0, 0, -.3f), P(i), P(i + 1) });
            verts.AddRange(new[] { new Vector3(0, 0, .3f), P(i + 1), P(i) });
        }
        mesh = new Mesh { vertices = verts.ToArray(), triangles = Enumerable.Range(0, verts.Count).ToArray() };
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    // ── Gate ─────────────────────────────────────────────────

    static void BuildGate(Transform env, float half, string trim)
    {
        var g = Fresh(env, "GateControl");
        g.localPosition = new Vector3(0, 0, -half);
        Box(g, "CounterBoard", "Mat_Dark", 0, 4.1f, -1.5f, 3.4f, 1.05f, .16f, 40f);
        Sign(g, "0/6", new Vector3(0, 4.17f, -1.6f), 7.5f, Hex("#FFE27A"), 40f, new Vector2(3.2f, .9f));
        var counter = g.GetComponentInChildren<TextMeshPro>();

        foreach (int s in new[] { -1, 1 })
        {
            var b = Group(g, "TicketBooth"); b.localPosition = new Vector3(s * 7.4f, 0, -1.7f);
            Box(b, "Body", trim, 0, .65f, 0, 2f, 1.3f, 1.5f);
            Box(b, "Glass", "Mat_Glass", 0, 1.7f, 0, 1.8f, .9f, 1.3f);
            Box(b, "Roof", "Mat_Yellow", 0, 2.25f, 0, 2.3f, .2f, 1.8f);
            Box(b, "Board", "Mat_White", 0, 2.7f, -.5f, 2.1f, .65f, .12f, 20f);
            Sign(b, "TICKETS", new Vector3(0, 2.73f, -.6f), 4f, Navy, 20f, new Vector2(2f, .6f));
        }

        var s1 = Group(g, "Stage 5");
        for (int i = -2; i <= 2; i++)
        {
            Box(s1, "Pole", "Mat_White", i * 2.6f, 7.6f, 0, .1f, 1.7f, .1f);
            Box(s1, "Flag", i % 2 == 0 ? "Mat_FruitRed" : "Mat_Trim_01", i * 2.6f + .5f, 8.1f, 0, .95f, .6f, .05f);
        }
        var s2 = Group(g, "Stage 10");
        foreach (int s in new[] { -1, 1 })
        {
            Box(s2, "GoldColumn", "Mat_Yellow", s * 5.4f, 2.6f, -.85f, .8f, 5.2f, .15f);
            Star(s2, new Vector3(s * 5.4f, 5.4f, -1.2f), 1f, 40f);
        }
        Star(s2, new Vector3(0, 9f, -.2f), 1.9f, 30f);

        // Entry lanes, shown as the gate grows. The right side is the way out
        var lanes = new List<GameObject>();
        foreach (float x in GateController.LANE_X)
        {
            var lane = Group(g, "Lane"); lane.localPosition = new Vector3(x, 0, GateController.LANE_Z);
            Box(lane, "Mat", "Mat_Pad", 0, .06f, 0, .95f, .02f, 1.5f);
            foreach (int s in new[] { -1, 1 })
            {
                Box(lane, "Post", trim, s * .62f, .5f, 0, .16f, 1f, .5f);
                Box(lane, "PostTop", "Mat_Yellow", s * .62f, 1.05f, 0, .22f, .12f, .58f);
            }
            lanes.Add(lane.gameObject);
        }
        Box(g, "ExitMat", "Mat_LeafLight", 3.2f, .06f, GateController.LANE_Z, 1.9f, .02f, 1.5f);
        Sign(g, "EXIT", new Vector3(3.2f, .09f, GateController.LANE_Z), 5f, Color.white, 90f, new Vector2(1.8f, .9f));

        var col = g.gameObject.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 3.4f, 0); col.size = new Vector3(12.4f, 7f, 1.8f);
        var gate = g.gameObject.AddComponent<GateController>();
        g.gameObject.AddComponent<ShopClickHandler>();
        Set(gate, "icon", Spr("shop_gate")); Set(gate, "counterText", counter); Set(gate, "laneModels", lanes.ToArray());
        Set(gate, "stages", new[] { s1.gameObject, s2.gameObject });
    }

    // ── Story and guide ──────────────────────────────────────

    static StoryUI BuildStory(Transform cv)
    {
        var root = Fill(Node(cv, "Story", C, 0, 0, 0, 0));
        var ui = root.gameObject.AddComponent<StoryUI>();
        var bg = Fill(Img(root, "Window", "bg_gradient", Color.white, C, 0, 0, 0, 0, true));
        var safe = SafeArea(bg.transform);
        Img(safe, "Rays", "rays", new Color(1, 1, 1, .3f), C, 0, 260, 1500, 1500);
        var card = Img(safe, "PictureCard", "panel", Color.white, C, 0, 260, 990, 762);
        var pic = Img(card.transform, "Picture", "story_1", Color.white, C, 0, 0, 940, 705);
        var title = Txt(safe, "Title", "Title", 66, Gold, C, 0, -210, 980, 90);
        var body = Txt(safe, "Body", "Text", 44, Color.white, C, 0, -385, 920, 230, TextAlignmentOptions.Top, false);
        body.textWrappingMode = TextWrappingModes.Normal;
        var dots = new Image[4];
        for (int i = 0; i < 4; i++) dots[i] = Img(safe, "Dot" + i, "circle", Color.white, C, -75 + i * 50, -550, 26, 26);
        var next = TextBtn(safe, "BtnStoryNext", "btn_green", "Next", 56, B, 0, 90, 640, 156, out var nextTxt);
        var skip = Btn(safe, "BtnStorySkip", "hud_pill", TR, -30, -34, 180, 82);
        Fill(Txt(skip.transform, "Label", "Skip", 36, Color.white, C, 0, 0, 0, 0), 10, 6, 10, 6);

        Set(ui, "panel", bg.gameObject); Set(ui, "picture", pic); Set(ui, "pictureCard", card.rectTransform);
        Set(ui, "txtTitle", title); Set(ui, "txtBody", body); Set(ui, "dots", dots); Set(ui, "dotOff", new Color(1, 1, 1, .35f));
        Set(ui, "btnNext", next); Set(ui, "txtNext", nextTxt); Set(ui, "btnSkip", skip);
        string[,] pages =
        {
            { "The Heart of Town", "This mall was where everyone met. Families shopped, kids laughed, and the lights never went out." },
            { "Then It Went Dark", "One by one the shops closed. The visitors stopped coming, and the town grew quiet." },
            { "The Key Is Yours", "Grandpa never stopped believing in the mall. Today he hands you the key and his last savings." },
            { "Bring It Back!", "Open shops, welcome visitors and make them happy. Rebuild the grandest mall this town has ever seen!" }
        };
        var so = new SerializedObject(ui);
        var list = so.FindProperty("pages");
        list.arraySize = pages.GetLength(0);
        for (int i = 0; i < list.arraySize; i++)
        {
            var p = list.GetArrayElementAtIndex(i);
            p.FindPropertyRelative("picture").objectReferenceValue = Spr("story_" + (i + 1));
            p.FindPropertyRelative("title").stringValue = pages[i, 0];
            p.FindPropertyRelative("text").stringValue = pages[i, 1];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        bg.gameObject.SetActive(false);
        return ui;
    }

    static void BuildTutorial(Transform cv, StoryUI story)
    {
        var panel = Fill(Img(cv, "TutorialPanel", null, Hex("#0A1030", .5f), C, 0, 0, 0, 0, true));
        var tap = panel.gameObject.AddComponent<Button>();
        tap.transition = Selectable.Transition.None;
        var safe = SafeArea(panel.transform);
        var box = Img(safe, "MessageBox", "panel", Color.white, T, 0, -520, 960, 260);
        box.gameObject.AddComponent<UIPop>();
        var msg = Fill(Txt(box.transform, "MessageText", "Welcome!", 42, Navy, C, 0, 0, 0, 0), 44, 62, 44, 24);
        msg.textWrappingMode = TextWrappingModes.Normal;
        var hint = Txt(box.transform, "Hint", "Tap to continue", 30, Blue, B, 0, 18, 600, 42, TextAlignmentOptions.Center, false);
        var arrow = Img(panel.transform, "Arrow", "ic_pointer", Gold, C, 0, -500, 150, 150);

        RectTransform Find(string n) => cv.GetComponentsInChildren<RectTransform>(true).First(t => t.name == n);
        var tm = Object.FindFirstObjectByType<TutorialManager>();
        Set(tm, "story", story); Set(tm, "tutorialPanel", panel.gameObject); Set(tm, "dim", panel); Set(tm, "btnContinue", tap);
        Set(tm, "continueHint", hint.gameObject); Set(tm, "messageBox", box.rectTransform); Set(tm, "arrowRect", arrow.rectTransform); Set(tm, "messageText", msg);
        Set(tm, "btnHelp", Find("BtnHelp").GetComponent<Button>());
        Set(tm, "buildBar", Find("BuildPanel")); Set(tm, "upgradeButton", Find("BtnUpgrade")); Set(tm, "nextButton", Find("BtnNext"));
        Set(tm, "missionBar", Find("MissionBar")); Set(tm, "happinessChip", Find("Satisfaction")); Set(tm, "shopsButton", Find("BtnShops"));
    }
}

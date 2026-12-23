// Assets/_Game/Editor/MallBuilder.World.cs
using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static partial class MallBuilder
{
    const string MAT = G + "Art/Materials/";

    static Material Mat(string n, string hex = null, float smooth = 0.15f, string tex = null, Vector2? tiling = null, float emission = 0f)
    {
        string path = MAT + n + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (hex == null || m != null) return m;  // colors tuned in the Inspector are kept
        Directory.CreateDirectory(MAT);
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", Hex(hex));
        m.SetFloat("_Smoothness", smooth);
        if (tex != null)
        {
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(G + $"Art/UI/{tex}.png"));
            m.SetTextureScale("_BaseMap", tiling ?? Vector2.one);
        }
        if (emission > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            m.SetColor("_EmissionColor", Hex(hex) * emission);
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static void BuildMaterials()
    {
        Mat("Mat_Floor_01", "#FFFFFF", .3f, "tile_floor", new Vector2(10, 10));
        Mat("Mat_Floor_02", "#F3E3F2", .35f, "tile_floor", new Vector2(10, 10));
        Mat("Mat_Floor_03", "#DDF1EE", .35f, "tile_floor", new Vector2(14, 14)); Mat("Mat_Trim_03", "#12A594"); Mat("Mat_Accent_Shoes", "#F07F1E");
        Mat("Mat_Floor_04", "#F6E6D2", .35f, "tile_floor", new Vector2(15, 15)); Mat("Mat_Trim_04", "#A9693F"); Mat("Mat_Accent_Coffee", "#8A5232");
        Mat("Mat_Coffee", "#5B3420", .7f); Mat("Mat_Cream", "#FFE9C9"); Mat("Mat_Bean", "#7A4526", .5f); Mat("Mat_Sack", "#D8B98A", 0f);
        Mat("Mat_Floor_05", "#FBE1D6", .35f, "tile_floor", new Vector2(16, 16)); Mat("Mat_Trim_05", "#EE5A48"); Mat("Mat_Accent_Food", "#E4472F");
        Mat("Mat_Bun", "#E9A24A", .3f); Mat("Mat_Patty", "#6B3A22"); Mat("Mat_Lettuce", "#5CC15A", 0f); Mat("Mat_Cheese", "#FFC62E");
        Mat("Mat_Wall", "#F7F2EA"); Mat("Mat_Trim_01", "#3B82F0"); Mat("Mat_Trim_02", "#D9559B");
        Mat("Mat_Grass", "#8CCB6A", 0f); Mat("Mat_Lawn", "#9AD67A", 0f); Mat("Mat_Street", "#8A93AD", .1f); Mat("Mat_Path", "#D9CDBB"); Mat("Mat_Road", "#5B6278");
        Mat("Mat_Pad", "#CFE0FA"); Mat("Mat_PadEdge", "#8FB4F2");
        Mat("Mat_Leaf", "#4FAE5B", 0f); Mat("Mat_LeafLight", "#74C96A", 0f); Mat("Mat_Wood", "#A9754A"); Mat("Mat_Pot", "#F2F4FA");
        Mat("Mat_ShopWall", "#FBF7F0"); Mat("Mat_Glass", "#9ED8FF", .8f, null, null, .25f); Mat("Mat_Dark", "#39415E");
        Mat("Mat_Roof", "#C3CEE6"); Mat("Mat_White", "#FFFFFF");
        Mat("Mat_Accent_Grocery", "#2FA866"); Mat("Mat_Accent_Clothing", "#E2488F");
        Mat("Mat_FruitRed", "#F0524F"); Mat("Mat_FruitOrange", "#FFA52E"); Mat("Mat_Yellow", "#FFCB3D");
        Mat("Mat_Water", "#4FC3F7", .9f, null, null, .15f); Mat("Mat_Stone", "#DDE2EE"); Mat("Mat_Asphalt", "#6A7188");
        Mat("Mat_BldA", "#F2A65A"); Mat("Mat_BldB", "#6FA8DC"); Mat("Mat_BldC", "#B58BD9"); Mat("Mat_BldD", "#EF8E8E");
        Mat("Mat_CarRed", "#E5484D", .6f); Mat("Mat_CarBlue", "#3E7BFA", .6f); Mat("Mat_CarYellow", "#FFC531", .6f);
        Mat("Mat_Play", "#7ED6A5"); Mat("Mat_Lamp", "#FFF3B0", .2f, null, null, .8f);
        Mat("Mat_Skin", "#F2C49B", 0f); Mat("Mat_Hair", "#4A2F22", 0f); Mat("Mat_Shirt", "#4A90D9", 0f); Mat("Mat_Pants", "#3A4468", 0f);
    }

    static GameObject Prim(Transform p, PrimitiveType type, string n, string mat, Vector3 pos, Vector3 scale, Vector3 rot = default)
    {
        var go = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.name = n;
        go.transform.SetParent(p, false);
        go.transform.localPosition = pos; go.transform.localScale = scale; go.transform.localEulerAngles = rot;
        go.GetComponent<Renderer>().sharedMaterial = Mat(mat);
        return go;
    }
    static GameObject Box(Transform p, string n, string mat, float x, float y, float z, float sx, float sy, float sz, float rx = 0)
        => Prim(p, PrimitiveType.Cube, n, mat, new Vector3(x, y, z), new Vector3(sx, sy, sz), new Vector3(rx, 0, 0));

    static Transform Fresh(Transform parent, string n)
    {
        var old = parent.Find(n);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var t = new GameObject(n).transform;
        t.SetParent(parent, false);
        return t;
    }

    static void Sign(Transform p, string text, Vector3 pos, float size, Color c, float rx, Vector2 area)
    {
        var t = new GameObject("SignText").AddComponent<TextMeshPro>();
        t.transform.SetParent(p, false);
        t.rectTransform.sizeDelta = area;
        t.transform.localPosition = pos; t.transform.localEulerAngles = new Vector3(rx, 0, 0);
        t.font = _bold; t.text = text; t.fontSize = size; t.color = c;
        t.alignment = TextAlignmentOptions.Center; t.textWrappingMode = TextWrappingModes.NoWrap;
    }

    // ── Prefabs ──────────────────────────────────────────────

    /// Keeps the root, ShopBody collider and trigger; swaps the grey-box visuals for a "Model" child.
    static GameObject BuildShopPrefab(string path, ShopData data, string sign, string acc, System.Action<Transform> display)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        Set(root.GetComponent<ShopController>(), "shopData", data);
        foreach (Transform t in root.transform)
        {
            var r = t.GetComponent<MeshRenderer>();
            if (r != null) r.enabled = false;   // old cubes stay for their colliders only
        }
        var signCol = root.transform.Cast<Transform>().First(t => t.name.StartsWith("ShopSign")).GetComponent<Collider>();
        if (signCol != null) signCol.enabled = false;

        // Carves the NavMesh so customers walk around shops, not through them
        var ob = root.GetComponent<UnityEngine.AI.NavMeshObstacle>();
        if (ob == null) ob = root.AddComponent<UnityEngine.AI.NavMeshObstacle>();
        ob.center = new Vector3(0, 1, 0); ob.size = new Vector3(4.2f, 2, 4.2f); ob.carving = true;

        var m = Fresh(root.transform, "Model");
        Box(m, "Base", "Mat_Roof", 0, .08f, 0, 4.4f, .16f, 4.4f);
        Box(m, "Walls", "Mat_ShopWall", 0, 1.2f, .1f, 4f, 2.2f, 3.8f);
        Box(m, "Roof", "Mat_Roof", 0, 2.38f, .1f, 4.3f, .18f, 4.1f);
        Box(m, "RoofTrimF", acc, 0, 2.52f, -1.88f, 4.3f, .3f, .14f);
        Box(m, "RoofTrimB", acc, 0, 2.52f, 2.08f, 4.3f, .3f, .14f);
        Box(m, "RoofTrimL", acc, -2.08f, 2.52f, .1f, .14f, .3f, 4.1f);
        Box(m, "RoofTrimR", acc, 2.08f, 2.52f, .1f, .14f, .3f, 4.1f);
        Box(m, "AC", "Mat_White", 1f, 2.75f, 1f, .9f, .5f, .9f);
        Box(m, "ACVent", "Mat_Dark", 1f, 3.01f, 1f, .6f, .03f, .6f);
        Box(m, "Skylight", "Mat_Glass", -.75f, 2.5f, .7f, 1.5f, .08f, 1.3f);
        Box(m, "SkylightBar", "Mat_White", -.75f, 2.55f, .7f, .08f, .06f, 1.3f);
        Box(m, "Door", "Mat_Dark", 0, .8f, -1.83f, 1.1f, 1.4f, .08f);
        Box(m, "DoorGlass", "Mat_Glass", 0, .85f, -1.88f, .9f, 1.2f, .06f);
        foreach (int s in new[] { -1, 1 })
        {
            Box(m, "WindowFrame", "Mat_Dark", s * 1.28f, .95f, -1.82f, 1.15f, 1.05f, .08f);
            Box(m, "Window", "Mat_Glass", s * 1.28f, .95f, -1.87f, 1f, .9f, .06f);
        }
        for (int i = 0; i < 8; i++)
            Box(m, "Awning", i % 2 == 0 ? acc : "Mat_White", -1.75f + i * .5f, 1.72f, -2.2f, .5f, .08f, .95f, -28f);

        var board = Fresh(m, "Sign");
        board.localPosition = new Vector3(0, 2.95f, -1.7f);
        Box(board, "Board", acc, 0, 0, 0, 3.3f, .85f, .16f, 20f);
        Sign(board, sign, new Vector3(0, .035f, -.1f), 5.6f, Color.white, 20f, new Vector2(3.2f, .8f));

        display(m);
        ShopParts(root, m, acc);

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        return prefab;
    }

    // Goods in front of each shop type
    static void GroceryDisplay(Transform m)
    {
        foreach (int s in new[] { -1, 1 })
        {
            Box(m, "Crate", "Mat_Wood", s * 1.35f, .3f, -2.45f, .95f, .32f, .55f);
            for (int i = 0; i < 3; i++)
                Ball(m, "Fruit", s < 0 ? "Mat_FruitRed" : "Mat_FruitOrange", s * 1.35f + (i - 1) * .29f, .52f, -2.45f, .3f);
        }
    }

    static void ClothingDisplay(Transform m)
    {
        foreach (int s in new[] { -1, 1 })
        {
            Cyl(m, "Stand", "Mat_Dark", s * 1.4f, .2f, -2.45f, .45f, .08f);
            Cyl(m, "Pole", "Mat_Dark", s * 1.4f, .45f, -2.45f, .07f, .56f);
            Prim(m, PrimitiveType.Capsule, "Dress", s < 0 ? "Mat_Yellow" : "Mat_Accent_Clothing", new Vector3(s * 1.4f, .92f, -2.45f), new Vector3(.42f, .4f, .3f));
            Ball(m, "Head", "Mat_White", s * 1.4f, 1.42f, -2.45f, .24f);
        }
    }

    static void ShoeDisplay(Transform m)
    {
        foreach (int s in new[] { -1, 1 })
        {
            Box(m, "Table", "Mat_White", s * 1.4f, .3f, -2.5f, 1f, .4f, .6f);
            Sneaker(m, s < 0 ? "Mat_CarBlue" : "Mat_FruitRed", new Vector3(s * 1.4f, .5f, -2.5f), .42f, 25f * s);
        }
        string[] boxes = { "Mat_Accent_Shoes", "Mat_White", "Mat_CarBlue" };
        for (int i = 0; i < 3; i++) Box(m, "ShoeBox", boxes[i], -1.2f + (i % 2) * .08f, 2.6f + i * .26f, 1.1f, .9f, .24f, .55f);
    }

    static void CoffeeDisplay(Transform m)
    {
        // Two small tables outside, a cup on each, and a big cup on the roof
        foreach (int s in new[] { -1, 1 })
        {
            Cyl(m, "Table", "Mat_White", s * 1.4f, .5f, -2.5f, .85f, .07f);
            Cyl(m, "TableLeg", "Mat_Dark", s * 1.4f, .3f, -2.5f, .1f, .4f);
            CoffeeCup(m, s < 0 ? "Mat_FruitRed" : "Mat_White", new Vector3(s * 1.4f, .54f, -2.5f), .2f, s * 30f);
        }
        CoffeeCup(m, "Mat_White", new Vector3(-1.15f, 2.5f, 1.05f), .42f, 200f);
    }

    static void FoodDisplay(Transform m)
    {
        foreach (int s in new[] { -1, 1 })
        {
            Cyl(m, "Table", "Mat_White", s * 1.4f, .5f, -2.5f, .9f, .07f);
            Cyl(m, "TableLeg", "Mat_Dark", s * 1.4f, .3f, -2.5f, .1f, .4f);
        }
        Burger(m, new Vector3(-1.4f, .54f, -2.5f), .3f);
        Drink(m, new Vector3(1.5f, .54f, -2.42f), .3f);
        Fries(m, new Vector3(1.22f, .54f, -2.6f), .3f);
        Burger(m, new Vector3(-1.1f, 2.48f, 1.05f), .58f);
    }

    /// Burger, bottom at pos, about two units wide at scale 1.
    static Transform Burger(Transform p, Vector3 pos, float scale)
    {
        var t = Group(p, "Burger"); t.localPosition = pos; t.localScale = Vector3.one * scale;
        Cyl(t, "BunLow", "Mat_Bun", 0, .18f, 0, 1.95f, .36f);
        Cyl(t, "Patty", "Mat_Patty", 0, .5f, 0, 2.1f, .3f);
        Prim(t, PrimitiveType.Cube, "Cheese", "Mat_Cheese", new Vector3(0, .68f, 0), new Vector3(1.75f, .08f, 1.75f), new Vector3(0, 40, 0));
        Cyl(t, "Tomato", "Mat_FruitRed", 0, .78f, 0, 1.95f, .14f);
        Cyl(t, "Lettuce", "Mat_Lettuce", 0, .92f, 0, 2.2f, .14f);
        Prim(t, PrimitiveType.Sphere, "BunTop", "Mat_Bun", new Vector3(0, 1.02f, 0), new Vector3(2.05f, 1.35f, 2.05f));
        for (int i = 0; i < 9; i++)
        {
            // Sesame seeds on the round top
            float a = i * 2.4f, r = .2f + (i % 3) * .22f;
            Ball(t, "Seed", "Mat_Cream", Mathf.Cos(a) * r, 1.02f + .675f * Mathf.Sqrt(1f - r * r / 1.05f), Mathf.Sin(a) * r, .11f);
        }
        return t;
    }

    static void Drink(Transform p, Vector3 pos, float scale)
    {
        var t = Group(p, "Drink"); t.localPosition = pos; t.localScale = Vector3.one * scale;
        Cyl(t, "Cup", "Mat_Accent_Food", 0, .7f, 0, .95f, 1.4f);
        Cyl(t, "Band", "Mat_White", 0, .7f, 0, .98f, .4f);
        Cyl(t, "Lid", "Mat_White", 0, 1.44f, 0, 1.05f, .12f);
        Cyl(t, "Straw", "Mat_CarBlue", .15f, 1.8f, 0, .12f, .8f);
    }

    static void Fries(Transform p, Vector3 pos, float scale)
    {
        var t = Group(p, "Fries"); t.localPosition = pos; t.localScale = Vector3.one * scale;
        Box(t, "Box", "Mat_Accent_Food", 0, .45f, 0, 1f, .9f, .6f);
        Box(t, "Mark", "Mat_White", 0, .45f, -.31f, .4f, .4f, .03f);
        for (int i = 0; i < 10; i++) Box(t, "Stick", "Mat_Yellow", -.38f + (i % 5) * .19f, 1.05f + (i * 7 % 4) * .1f, i < 5 ? -.14f : .14f, .13f, .8f, .13f);
    }

    /// Cup on a saucer, bottom at pos, about two units wide at scale 1.
    static Transform CoffeeCup(Transform p, string color, Vector3 pos, float scale, float yaw)
    {
        var t = Group(p, "CoffeeCup"); t.localPosition = pos; t.localScale = Vector3.one * scale; t.localEulerAngles = new Vector3(0, yaw, 0);
        Cyl(t, "Saucer", color, 0, .06f, 0, 3f, .12f);
        Cyl(t, "Foot", color, 0, .2f, 0, 1.3f, .2f);
        Cyl(t, "Bottom", color, 0, .45f, 0, 1.75f, .4f);
        Cyl(t, "Cup", color, 0, 1.15f, 0, 2.05f, 1.1f);
        Cyl(t, "Band", "Mat_Accent_Coffee", 0, 1.05f, 0, 2.09f, .3f);
        Cyl(t, "Coffee", "Mat_Coffee", 0, 1.71f, 0, 1.8f, .04f);
        Cyl(t, "Foam", "Mat_Cream", .1f, 1.74f, .05f, .95f, .03f);
        Box(t, "HandleTop", color, 1.28f, 1.45f, 0, .6f, .18f, .24f);
        Box(t, "HandleSide", color, 1.5f, 1.12f, 0, .18f, .8f, .24f);
        Box(t, "HandleLow", color, 1.28f, .8f, 0, .6f, .18f, .24f);
        return t;
    }

    /// Sneaker with its sole at pos, about two units long at scale 1, toe pointing along +X.
    static Transform Sneaker(Transform p, string color, Vector3 pos, float scale, float yaw)
    {
        var t = Group(p, "Sneaker"); t.localPosition = pos; t.localScale = Vector3.one * scale; t.localEulerAngles = new Vector3(0, yaw, 0);
        Box(t, "Sole", "Mat_White", 0, .12f, 0, 2f, .24f, .8f);
        Prim(t, PrimitiveType.Sphere, "Toe", color, new Vector3(.55f, .34f, 0), new Vector3(1f, .62f, .78f));
        Box(t, "Body", color, -.35f, .5f, 0, 1.1f, .56f, .7f);
        Prim(t, PrimitiveType.Cylinder, "Collar", color, new Vector3(-.55f, .85f, 0), new Vector3(.75f, .22f, .66f));
        Cyl(t, "Opening", "Mat_Dark", -.55f, 1.05f, 0, .5f, .06f);
        for (int i = 0; i < 3; i++)
            Prim(t, PrimitiveType.Cube, "Lace", "Mat_White", new Vector3(-.05f + i * .2f, .8f - i * .08f, 0), new Vector3(.08f, .06f, .5f), new Vector3(0, 0, -22));
        foreach (int s in new[] { -1, 1 })
            Prim(t, PrimitiveType.Cube, "Stripe", "Mat_White", new Vector3(-.3f, .5f, s * .36f), new Vector3(.7f, .12f, .03f), new Vector3(0, 0, 18));
        return t;
    }

    static void BuildCustomerPrefab()
    {
        string path = G + "Prefabs/Characters/Customer_Normal.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        var mr = root.GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;

        var m = Fresh(root.transform, "Model");
        // Model is authored with feet at y=0; the capsule pivot sits one unit up
        m.localPosition = new Vector3(0, mr != null ? -1f : 0f, 0);
        // Limbs hang from a joint object, so the walk cycle swings them from the hip and shoulder
        Transform Limb(string n, string mat, float x, float y, float len, Vector3 scale, float rz)
        {
            var j = Group(m, n); j.localPosition = new Vector3(x, y, 0); j.localEulerAngles = new Vector3(0, 0, rz);
            Prim(j, PrimitiveType.Capsule, "Mesh", mat, new Vector3(0, -len, 0), scale);
            return j;
        }
        var legL = Limb("LegL", "Mat_Pants", -.16f, .7f, .35f, new Vector3(.24f, .35f, .26f), 0);
        var legR = Limb("LegR", "Mat_Pants", .16f, .7f, .35f, new Vector3(.24f, .35f, .26f), 0);
        var body = Prim(m, PrimitiveType.Capsule, "Body", "Mat_Shirt", new Vector3(0, .98f, 0), new Vector3(.62f, .46f, .46f));
        var armL = Limb("ArmL", "Mat_Shirt", -.31f, 1.3f, .3f, new Vector3(.17f, .33f, .2f), -12);
        var armR = Limb("ArmR", "Mat_Shirt", .31f, 1.3f, .3f, new Vector3(.17f, .33f, .2f), 12);
        var head = Prim(m, PrimitiveType.Sphere, "Head", "Mat_Skin", new Vector3(0, 1.66f, 0), Vector3.one * .56f);
        var hair = Prim(m, PrimitiveType.Sphere, "Hair", "Mat_Hair", new Vector3(0, 1.76f, -.05f), new Vector3(.6f, .48f, .6f));
        var bag = Prim(armR, PrimitiveType.Cube, "Bag", "Mat_Yellow", new Vector3(.03f, -.75f, 0), new Vector3(.12f, .34f, .3f));
        Set(root.GetComponent<CustomerController>(), "bag", bag);
        // Takes the place of the bag after a meal
        var meal = Group(armR, "Meal"); meal.localPosition = new Vector3(.05f, -.74f, .06f);
        Box(meal, "Box", "Mat_Accent_Food", 0, 0, 0, .3f, .24f, .34f);
        Box(meal, "Stripe", "Mat_White", 0, 0, 0, .31f, .08f, .35f);
        for (int i = 0; i < 4; i++) Box(meal, "Fries", "Mat_Yellow", -.09f + i * .06f, .17f + (i % 2) * .03f, .02f, .04f, .16f, .05f);
        meal.gameObject.SetActive(false);
        Set(root.GetComponent<CustomerController>(), "meal", meal.gameObject);

        // Shown after a visit to a coffee shop
        var cup = Group(armL, "Cup"); cup.localPosition = new Vector3(-.02f, -.68f, .12f);
        Cyl(cup, "Paper", "Mat_White", 0, 0, 0, .2f, .28f);
        Cyl(cup, "Sleeve", "Mat_Accent_Coffee", 0, -.01f, 0, .215f, .13f);
        Cyl(cup, "Lid", "Mat_Dark", 0, .16f, 0, .22f, .05f);
        cup.gameObject.SetActive(false);
        Set(root.GetComponent<CustomerController>(), "cup", cup.gameObject);

        var crown = Group(m, "Crown"); crown.localPosition = new Vector3(0, 2.02f, 0);
        Cyl(crown, "Band", "Mat_Yellow", 0, 0, 0, .5f, .16f);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * .4f;
            Box(crown, "Spike", "Mat_Yellow", Mathf.Cos(a) * .2f, .15f, Mathf.Sin(a) * .2f, .1f, .2f, .1f);
        }
        crown.gameObject.SetActive(false);
        Set(root.GetComponent<CustomerController>(), "crown", crown.gameObject);

        // The capsule pivot is one unit above the feet, so the agent has to carry it at that height
        var agent = root.GetComponent<UnityEngine.AI.NavMeshAgent>();
        agent.baseOffset = mr != null ? 1f : 0f;
        agent.speed = 4f; agent.stoppingDistance = .4f; agent.angularSpeed = 400f; agent.acceleration = 16f;

        var look = root.GetComponent<CustomerLook>();
        if (look == null) look = root.AddComponent<CustomerLook>();
        Renderer Rn(GameObject g) => g.GetComponent<Renderer>();
        Set(look, "shirt", new[] { Rn(body), Rn(armL.GetChild(0).gameObject), Rn(armR.GetChild(0).gameObject) });
        Set(look, "skin", new[] { Rn(head) });
        Set(look, "hair", new[] { Rn(hair) });
        Set(look, "model", m); Set(look, "legL", legL); Set(look, "legR", legR); Set(look, "armL", armL); Set(look, "armR", armR);
        Set(look, "shirtColors", new[] { Hex("#4A90D9"), Hex("#F0524F"), Hex("#2FB56B"), Hex("#FFB02E"), Hex("#8B5CF6"), Hex("#EC5FA3") });
        Set(look, "skinColors", new[] { Hex("#F6CFA8"), Hex("#DDA678"), Hex("#A8714A"), Hex("#6F4A33") });
        Set(look, "hairColors", new[] { Hex("#2B1D16"), Hex("#5A3825"), Hex("#C08A3E"), Hex("#3A3A46") });
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    // ── Level scenes ─────────────────────────────────────────

    static void BuildLevel(int index, string path)
    {
        var scene = EditorSceneManager.OpenScene(path);
        LevelCatalog catalog = Catalog();
        LevelData level = catalog.levels[index];
        string trim = $"Mat_Trim_0{index + 1}";

        var lm = Object.FindFirstObjectByType<LevelManager>();
        Set(lm, "levelData", level); Set(lm, "catalog", catalog);

        // Level_01 had a second spawner on SpawnPoint, which doubled every spawn
        var spawners = Object.FindObjectsByType<CustomerSpawner>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var s in spawners)
            if (spawners.Length > 1 && s.name == "SpawnPoint") Object.DestroyImmediate(s);

        var grid = Object.FindFirstObjectByType<GridManager>();
        float half = level.maxShops > 14 ? 48f : level.maxShops > 12 ? 44f : level.maxShops > 9 ? 40f : level.maxShops > 6 ? 34f : 28f;
        Layout layout = LayoutFor(index, half);
        if (layout.Plots.Length != level.maxShops) Debug.LogError($"[MallBuilder] Level {index + 1}: {layout.Plots.Length} plots for {level.maxShops} shops");
        Set(grid, "plots", layout.Plots);
        Transform env = GameObject.Find("--- Environment ---").transform;
        BuildWorld(env, layout, index, half);
        BuildGate(env, half, trim);
        BuildRides(env, half, -half - 15f, trim);
        BuildStreetNetwork(env, layout, half);

        // Light and camera
        var sun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
        sun.color = Hex("#FFF3DC"); sun.intensity = 0.95f; sun.shadows = LightShadows.Soft; sun.shadowStrength = .55f;
        sun.transform.eulerAngles = new Vector3(52, -32, 0);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex("#8593B0");

        var cam = Object.FindFirstObjectByType<CameraInputHandler>();
        var camera = cam.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Hex("#8CCB6A");
        Set(cam, "panSpeed", 1f); Set(cam, "panZMin", -half - 26f); Set(cam, "panZMax", half - 30f); Set(cam, "panXMin", -half + 6f); Set(cam, "panXMax", half - 6f);
        Set(cam, "zoomMin", 8f); Set(cam, "zoomMax", index < 2 ? 34f : 38f);
        var vc = Object.FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(v => v.name == "VC_Gameplay");
        vc.transform.position = new Vector3(0, 20, -21f);
        var lens = vc.Lens; lens.OrthographicSize = index < 2 ? 18f : 19.5f; lens.FarClipPlane = 200f;
        lens.NearClipPlane = -60f;  // zoomed out, the lower screen edge starts below the ground
        vc.Lens = lens;

        BuildManagers(GameObject.Find("--- Managers ---").transform);
        BakeNavMesh(path, layout, half);
        BuildGameUI();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildManagers(Transform parent)
    {
        var audio = Fresh(parent, "AudioManager").gameObject;
        var src = audio.AddComponent<AudioSource>();
        src.playOnAwake = false;
        var am = audio.AddComponent<AudioManager>();
        Set(am, "source", src);
        Set(am, "clips", Directory.GetFiles(G + "Audio", "sfx_*.wav").Select(p => AssetDatabase.LoadAssetAtPath<AudioClip>(p.Replace('\\', '/'))).ToArray());
        var bgm = audio.AddComponent<AudioSource>();
        bgm.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(G + "Audio/bgm_mall.wav");
        bgm.playOnAwake = false; bgm.loop = true; bgm.volume = .32f;
        Set(am, "music", bgm);
        Fresh(parent, "RunSave").gameObject.AddComponent<RunSave>();
        Fresh(parent, "RushHourManager").gameObject.AddComponent<RushHourManager>();
    }
}

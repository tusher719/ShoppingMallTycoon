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
        Mat("Mat_Wall", "#F7F2EA"); Mat("Mat_Trim_01", "#3B82F0"); Mat("Mat_Trim_02", "#D9559B");
        Mat("Mat_Grass", "#8CCB6A", 0f); Mat("Mat_Path", "#D9CDBB"); Mat("Mat_Road", "#5B6278");
        Mat("Mat_Pad", "#CFE0FA"); Mat("Mat_PadEdge", "#8FB4F2");
        Mat("Mat_Leaf", "#4FAE5B", 0f); Mat("Mat_LeafLight", "#74C96A", 0f); Mat("Mat_Wood", "#A9754A"); Mat("Mat_Pot", "#F2F4FA");
        Mat("Mat_ShopWall", "#FBF7F0"); Mat("Mat_Glass", "#9ED8FF", .8f, null, null, .25f); Mat("Mat_Dark", "#39415E");
        Mat("Mat_Roof", "#C3CEE6"); Mat("Mat_White", "#FFFFFF");
        Mat("Mat_Accent_Grocery", "#2FA866"); Mat("Mat_Accent_Clothing", "#E2488F");
        Mat("Mat_FruitRed", "#F0524F"); Mat("Mat_FruitOrange", "#FFA52E"); Mat("Mat_Yellow", "#FFCB3D");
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
    static GameObject BuildShopPrefab(string path, ShopData data, string sign, bool grocery)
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

        var m = Fresh(root.transform, "Model");
        string acc = grocery ? "Mat_Accent_Grocery" : "Mat_Accent_Clothing";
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

        if (grocery)
            foreach (int s in new[] { -1, 1 })
            {
                Box(m, "Crate", "Mat_Wood", s * 1.35f, .3f, -2.45f, .95f, .32f, .55f);
                for (int i = 0; i < 3; i++)
                    Prim(m, PrimitiveType.Sphere, "Fruit", s < 0 ? "Mat_FruitRed" : "Mat_FruitOrange",
                        new Vector3(s * 1.35f + (i - 1) * .29f, .52f, -2.45f), Vector3.one * .3f);
            }
        else
            foreach (int s in new[] { -1, 1 })
            {
                Prim(m, PrimitiveType.Cylinder, "Stand", "Mat_Dark", new Vector3(s * 1.4f, .2f, -2.45f), new Vector3(.45f, .04f, .45f));
                Prim(m, PrimitiveType.Cylinder, "Pole", "Mat_Dark", new Vector3(s * 1.4f, .45f, -2.45f), new Vector3(.07f, .28f, .07f));
                Prim(m, PrimitiveType.Capsule, "Dress", s < 0 ? "Mat_Yellow" : acc, new Vector3(s * 1.4f, .92f, -2.45f), new Vector3(.42f, .4f, .3f));
                Prim(m, PrimitiveType.Sphere, "Head", "Mat_White", new Vector3(s * 1.4f, 1.42f, -2.45f), Vector3.one * .24f);
            }

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        return prefab;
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
        var legL = Prim(m, PrimitiveType.Capsule, "LegL", "Mat_Pants", new Vector3(-.16f, .35f, 0), new Vector3(.24f, .35f, .26f));
        Prim(m, PrimitiveType.Capsule, "LegR", "Mat_Pants", new Vector3(.16f, .35f, 0), new Vector3(.24f, .35f, .26f));
        var body = Prim(m, PrimitiveType.Capsule, "Body", "Mat_Shirt", new Vector3(0, .98f, 0), new Vector3(.62f, .46f, .46f));
        var armL = Prim(m, PrimitiveType.Capsule, "ArmL", "Mat_Shirt", new Vector3(-.38f, 1f, 0), new Vector3(.17f, .33f, .2f), new Vector3(0, 0, -12));
        var armR = Prim(m, PrimitiveType.Capsule, "ArmR", "Mat_Shirt", new Vector3(.38f, 1f, 0), new Vector3(.17f, .33f, .2f), new Vector3(0, 0, 12));
        var head = Prim(m, PrimitiveType.Sphere, "Head", "Mat_Skin", new Vector3(0, 1.66f, 0), Vector3.one * .56f);
        var hair = Prim(m, PrimitiveType.Sphere, "Hair", "Mat_Hair", new Vector3(0, 1.76f, -.05f), new Vector3(.6f, .48f, .6f));
        Prim(m, PrimitiveType.Cube, "Bag", "Mat_Yellow", new Vector3(.5f, .58f, .05f), new Vector3(.12f, .34f, .3f));

        var look = root.GetComponent<CustomerLook>();
        if (look == null) look = root.AddComponent<CustomerLook>();
        Renderer Rn(GameObject g) => g.GetComponent<Renderer>();
        Set(look, "shirt", new[] { Rn(body), Rn(armL), Rn(armR) });
        Set(look, "skin", new[] { Rn(head) });
        Set(look, "hair", new[] { Rn(hair) });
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
        const float tileX = 5f, rowZ = 8f;
        int rows = Mathf.CeilToInt(level.maxShops / 3f);
        var origin = new Vector3(-5f, 0f, 0f);
        Set(grid, "columns", 3); Set(grid, "rows", rows); Set(grid, "tileSize", tileX); Set(grid, "rowSpacing", rowZ); Set(grid, "gridOrigin", origin);

        // Surfaces
        var env = GameObject.Find("--- Environment ---").transform;
        env.Find("Floor").GetComponent<Renderer>().sharedMaterial = Mat($"Mat_Floor_0{index + 1}");
        foreach (Transform t in env)
            if (t.name.StartsWith("Wall_")) t.GetComponent<Renderer>().sharedMaterial = Mat("Mat_Wall");

        var d = Fresh(env, "Decor");
        Box(d, "Grass", "Mat_Grass", 0, -.3f, 0, 160, .4f, 160);
        Box(d, "Path", "Mat_Path", 0, -.08f, -27, 8, .1f, 14);
        Box(d, "Road", "Mat_Road", 0, -.07f, -38, 160, .1f, 9);
        for (int i = -8; i <= 8; i++) Box(d, "RoadLine", "Mat_White", i * 6, -.01f, -38, 2.6f, .02f, .3f);
        Box(d, "TrimN", trim, 0, 3.1f, 20, 41, .3f, 1.3f);
        Box(d, "TrimW", trim, -20, 3.1f, 0, 1.3f, .3f, 41);
        Box(d, "TrimE", trim, 20, 3.1f, 0, 1.3f, .3f, 41);
        Box(d, "TrimSL", trim, -12, 3.1f, -20, 16.6f, .3f, 1.3f);
        Box(d, "TrimSR", trim, 12, 3.1f, -20, 16.6f, .3f, 1.3f);

        // Entrance gate
        Box(d, "GateL", trim, -4.4f, 2.4f, -20, 1f, 4.8f, 1.4f);
        Box(d, "GateR", trim, 4.4f, 2.4f, -20, 1f, 4.8f, 1.4f);
        Box(d, "GateTop", trim, 0, 5.2f, -20, 9.8f, 1.6f, 1.4f);
        Sign(d, "MALL", new Vector3(0, 5.2f, -20.75f), 14f, Color.white, 0f, new Vector2(9, 2));
        Box(d, "CarpetEdge", "Mat_Yellow", 0, .02f, -14.5f, 2.9f, .03f, 9.4f);
        Box(d, "Carpet", trim, 0, .03f, -14.5f, 2.5f, .03f, 9f);

        // A pad marks every slot where a shop can be built
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < 3 && r * 3 + c < level.maxShops; c++)
            {
                Vector3 p = origin + new Vector3(c * tileX, 0, r * rowZ);
                Box(d, "PadEdge", "Mat_PadEdge", p.x, .015f, p.z, 4.6f, .03f, 4.6f);
                Box(d, "Pad", "Mat_Pad", p.x, .025f, p.z, 4.2f, .04f, 4.2f);
                Box(d, "PlusA", "Mat_White", p.x, .05f, p.z, 1.3f, .03f, .32f);
                Box(d, "PlusB", "Mat_White", p.x, .05f, p.z, .32f, .03f, 1.3f);
            }

        void Tree(float x, float z, float s)
        {
            Prim(d, PrimitiveType.Cylinder, "Trunk", "Mat_Wood", new Vector3(x, .8f * s, z), new Vector3(.4f, .8f, .4f) * s);
            Prim(d, PrimitiveType.Sphere, "Leaf", "Mat_Leaf", new Vector3(x, 2.4f * s, z), new Vector3(2.4f, 2.2f, 2.4f) * s);
            Prim(d, PrimitiveType.Sphere, "Leaf", "Mat_LeafLight", new Vector3(x + .5f * s, 3.1f * s, z - .3f * s), Vector3.one * 1.5f * s);
        }
        void Planter(float x, float z)
        {
            Box(d, "Pot", "Mat_Pot", x, .4f, z, 1.3f, .8f, 1.3f);
            Prim(d, PrimitiveType.Sphere, "Bush", "Mat_Leaf", new Vector3(x, 1.2f, z), Vector3.one * 1.4f);
            Prim(d, PrimitiveType.Sphere, "Bush", "Mat_LeafLight", new Vector3(x + .25f, 1.6f, z - .2f), Vector3.one * .8f);
        }
        void Bench(float x, float z)
        {
            Box(d, "Seat", "Mat_Wood", x, .55f, z, 2.4f, .14f, .8f);
            Box(d, "Back", "Mat_Wood", x, 1.05f, z + .38f, 2.4f, .6f, .12f);
            Box(d, "Leg", "Mat_Dark", x - .95f, .26f, z, .14f, .5f, .7f);
            Box(d, "Leg", "Mat_Dark", x + .95f, .26f, z, .14f, .5f, .7f);
        }
        foreach (int s in new[] { -1, 1 })
        {
            for (int i = 0; i < 5; i++) Tree(s * (24f + (i % 2) * 2.5f), -16f + i * 9f, 1f + (i % 3) * .15f);
            Tree(s * 8f, -26f, 1.1f); Tree(s * 14f, -28f, .95f);
            Planter(s * 3.4f, -17.2f); Planter(s * 8.6f, -7f); Planter(s * 8.6f, 4f); Planter(s * 17.5f, 17f);
            Bench(s * 5.6f, -8.5f); Bench(s * 11.5f, -14f);
        }
        for (int i = -2; i <= 2; i++) Tree(i * 9f, 25f, 1.15f);
        foreach (var r in d.GetComponentsInChildren<Transform>()) r.gameObject.isStatic = true;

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
        Set(cam, "panSpeed", 1f); Set(cam, "panZMin", -34f); Set(cam, "panZMax", 0f); Set(cam, "panXMin", -12f); Set(cam, "panXMax", 12f);
        Set(cam, "zoomMin", 8f); Set(cam, "zoomMax", 22f);
        var vc = Object.FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(v => v.name == "VC_Gameplay");
        vc.transform.position = new Vector3(0, 20, index == 0 ? -24.5f : -17f);
        var lens = vc.Lens; lens.OrthographicSize = 14.5f; lens.FarClipPlane = 200f; vc.Lens = lens;

        BuildGameUI();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}

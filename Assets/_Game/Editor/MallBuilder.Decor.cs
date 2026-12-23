// Assets/_Game/Editor/MallBuilder.Decor.cs
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

public static partial class MallBuilder
{
    /// Mall shell, plaza and street. "half" is half the side length of the square floor.
    static void BuildWorld(Transform env, Layout layout, int index, float half)
    {
        string trim = $"Mat_Trim_0{index + 1}";
        const float gate = 5f;                       // half width of the entrance
        float wallLen = half - gate, wallMid = gate + wallLen / 2f;

        void Place(string n, float x, float y, float z, float sx, float sy, float sz, string mat)
        {
            var t = env.Find(n);
            t.localPosition = new Vector3(x, y, z); t.localScale = new Vector3(sx, sy, sz);
            t.GetComponent<Renderer>().sharedMaterial = Mat(mat);
        }
        Place("Floor", 0, 0, 0, half / 5f, 1, half / 5f, $"Mat_Floor_0{index + 1}");
        Place("Wall_North", 0, 1.5f, half, half * 2, 3, 1, "Mat_Wall");
        Place("Wall_West", -half, 1.5f, 0, 1, 3, half * 2, "Mat_Wall");
        Place("Wall_East", half, 1.5f, 0, 1, 3, half * 2, "Mat_Wall");
        Place("Wall_South_Left", -wallMid, 1.5f, -half, wallLen, 3, 1, "Mat_Wall");
        Place("Wall_South_Right", wallMid, 1.5f, -half, wallLen, 3, 1, "Mat_Wall");
        env.Find("SpawnPoint").localPosition = new Vector3(0, 0, -half - 7f);

        var d = Fresh(env, "Decor");
        var ground = Group(d, "Ground");
        float roadZ = -half - 15f;
        Box(ground, "Grass", "Mat_Grass", 0, -.3f, 0, 220, .4f, 220);
        Box(ground, "Path", "Mat_Path", 0, -.05f, -half - 5.5f, 10, .1f, 10);
        Box(ground, "Sidewalk", "Mat_Path", 0, -.055f, roadZ + 6f, 220, .1f, 3f);
        Box(ground, "SidewalkCurb", "Mat_White", 0, -.05f, roadZ + 4.5f, 220, .1f, .2f);
        Box(ground, "Road", "Mat_Road", 0, -.08f, roadZ, 220, .1f, 9);
        for (int i = -14; i <= 14; i++) Box(ground, "RoadLine", "Mat_White", i * 6, -.02f, roadZ, 2.6f, .02f, .3f);
        for (int i = -4; i <= 4; i++) Box(ground, "Zebra", "Mat_White", i * 1.1f, -.02f, roadZ, .6f, .025f, 7.5f);

        var trims = Group(d, "Trim");
        Box(trims, "N", trim, 0, 3.1f, half, half * 2 + 1, .3f, 1.3f);
        Box(trims, "W", trim, -half, 3.1f, 0, 1.3f, .3f, half * 2 + 1);
        Box(trims, "E", trim, half, 3.1f, 0, 1.3f, .3f, half * 2 + 1);
        Box(trims, "SL", trim, -wallMid, 3.1f, -half, wallLen + .6f, .3f, 1.3f);
        Box(trims, "SR", trim, wallMid, 3.1f, -half, wallLen + .6f, .3f, 1.3f);

        var g = Group(d, "Gate");
        Box(g, "L", trim, -gate - .4f, 2.6f, -half, 1.2f, 5.2f, 1.6f);
        Box(g, "R", trim, gate + .4f, 2.6f, -half, 1.2f, 5.2f, 1.6f);
        Box(g, "Top", trim, 0, 5.7f, -half, 12f, 1.8f, 1.6f);
        Box(g, "Gold", "Mat_Yellow", 0, 6.7f, -half, 12.4f, .22f, 1.9f);
        Sign(g, "MALL", new Vector3(0, 5.7f, -half - .85f), 16f, Color.white, 0f, new Vector2(11, 2));
        Box(g, "CarpetEdge", "Mat_Yellow", 0, .06f, -half + 1.2f, 4.6f, .03f, 4.4f);
        Box(g, "Carpet", trim, 0, .07f, -half + 1.2f, 4.2f, .03f, 4f);

        BuildStreets(d, layout, half);
        BuildPlots(d, layout);

        // Attractions. "taken" keeps the garden away from them: x, z, radius
        var taken = new System.Collections.Generic.List<Vector3>();
        if (index == 2) ShoeStatue(d, 0, PLAZA_Z, trim);
        else if (index == 4) BurgerStatue(d, 0, PLAZA_Z, trim);
        else if (index == 3) CupStatue(d, 0, PLAZA_Z, trim);
        else Fountain(d, 0, PLAZA_Z, trim);

        Vector3 cafe = layout.cafe;
        Kiosk(d, cafe.x, cafe.z + 2.8f, index == 3 ? "BAKERY" : index == 4 ? "JUICE BAR" : "COFFEE", index == 4 ? "Mat_FruitOrange" : "Mat_Wood"); taken.Add(new Vector3(cafe.x, cafe.z + 2.8f, 3f));
        for (int i = -1; i <= 1; i++)
        {
            CafeTable(d, cafe.x + i * 3.3f, cafe.z - .7f, i == 0 ? "Mat_Yellow" : "Mat_FruitRed");
            taken.Add(new Vector3(cafe.x + i * 3.3f, cafe.z - .7f, 2f));
        }
        Playground(d, layout.playground.x, layout.playground.z); taken.Add(new Vector3(layout.playground.x, layout.playground.z, 7.4f));
        Kiosk(d, layout.iceCream.x, layout.iceCream.z, "ICE CREAM", "Mat_Accent_Clothing"); taken.Add(new Vector3(layout.iceCream.x, layout.iceCream.z, 3f));
        Kiosk(d, -9f, PLAZA_Z - 6f, "INFO", trim); taken.Add(new Vector3(-9f, PLAZA_Z - 6f, 3.4f));
        for (int i = 0; i < 3; i++) { Balloons(d, 7f + i * 3.5f, PLAZA_Z - 5.5f); taken.Add(new Vector3(7f + i * 3.5f, PLAZA_Z - 5.5f, 1.4f)); }
        if (index == 3) { BeanGarden(d, 24f, 20.6f); taken.Add(new Vector3(24f, 20.6f, 4.2f)); }
        if (index == 4)
        {
            // Food trucks on the left, a picnic lawn on the right
            string[] trucks = { "TACOS", "PIZZA", "DONUTS" }, paint = { "Mat_CarBlue", "Mat_Accent_Grocery", "Mat_Accent_Clothing" };
            for (int i = 0; i < 3; i++) { FoodTruck(d, -39.5f, -6f + i * 10f, trucks[i], paint[i]); taken.Add(new Vector3(-39.5f, -6.6f + i * 10f, 4.4f)); }
            Picnic(d, 39.5f, 4f); taken.Add(new Vector3(39.5f, 4f, 6.3f));
        }
        Scatter(d, layout, half, taken, 40 + index);

        // Parking on both sides of the entrance path
        foreach (int s in new[] { -1, 1 })
        {
            var lot = Group(d, "Parking");
            Box(lot, "Asphalt", "Mat_Asphalt", s * 23.5f, -.05f, -half - 4.4f, 22, .1f, 5.8f);
            for (int i = 0; i <= 6; i++) Box(lot, "Line", "Mat_White", s * (14f + i * 3.2f), .01f, -half - 4.4f, .15f, .02f, 5f);
            string[] paint = { "Mat_CarRed", "Mat_CarBlue", "Mat_White", "Mat_CarYellow" };
            for (int i = 0; i < 6; i++)
                if ((i + (s > 0 ? 1 : 0)) % 3 != 2)
                    Car(lot, paint[(i + (s > 0 ? 2 : 0)) % 4], new Vector3(s * (15.6f + i * 3.2f), 0, -half - 4.4f), 90);
        }

        foreach (float x in BAYS) BusStop(d, x, roadZ + 8.4f, trim);

        // City around the mall
        string[] walls = { "Mat_BldA", "Mat_BldB", "Mat_BldC", "Mat_BldD" };
        for (int i = 0; i < 9; i++) Building(d, -52 + i * 13, half + 15f, 9f, 7f + (i * 5 % 4) * 2.2f, walls[i % 4]);
        foreach (int s in new[] { -1, 1 })
            for (int i = 0; i < 5; i++) Building(d, s * (half + 16f), -half + 6f + i * 14f, 9f, 6f + (i * 3 % 4) * 2f, walls[(i + (s > 0 ? 2 : 0)) % 4]);
        foreach (int s in new[] { -1, 1 })
            for (float z = -half; z <= half; z += 7f) Tree(d, s * (half + 5f + (Mathf.RoundToInt(z) % 2) * 1.5f), z, 1.05f);
        for (float x = -half; x <= half; x += 7.5f) Tree(d, x, half + 5f, 1.15f);
        for (int i = -6; i <= 6; i++) if (i != 0) Tree(d, i * 8f, roadZ - 7.5f, 1f);

        foreach (var r in d.GetComponentsInChildren<Transform>()) r.gameObject.isStatic = true;
        // Static batching stores a copy of every mesh in the scene file. Spheres have 500+ vertices, so they stay out of it
        foreach (var f in d.GetComponentsInChildren<MeshFilter>())
            if (f.sharedMesh != null && f.sharedMesh.vertexCount > 100)
                GameObjectUtility.SetStaticEditorFlags(f.gameObject, GameObjectUtility.GetStaticEditorFlags(f.gameObject) & ~StaticEditorFlags.BatchingStatic);
        // Flat ground only receives shadows, which saves draw calls on the phone
        foreach (string n in new[] { "Ground", "Streets", "BuildPads" })
            foreach (var r in d.Find(n).GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        env.Find("Floor").GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // Far lane: traffic that only passes by. The near lane belongs to RideManager.
        var traffic = Group(d, "Traffic");
        string[] tc = { "Mat_CarBlue", "Mat_White", "Mat_CarRed" };
        for (int i = 0; i < tc.Length; i++)
        {
            var car = Car(traffic, tc[i], new Vector3(-60 + i * 41, 0, roadZ - 2.2f), 0);
            Set(car.gameObject.AddComponent<CarMover>(), "speed", 9f);
        }
    }

    static Transform Group(Transform p, string n)
    {
        var t = new GameObject(n).transform;
        t.SetParent(p, false);
        return t;
    }

    static GameObject Cyl(Transform p, string n, string mat, float x, float y, float z, float dia, float h)
        => Prim(p, PrimitiveType.Cylinder, n, mat, new Vector3(x, y, z), new Vector3(dia, h / 2f, dia));
    static GameObject Ball(Transform p, string n, string mat, float x, float y, float z, float s)
        => Prim(p, PrimitiveType.Sphere, n, mat, new Vector3(x, y, z), Vector3.one * s);

    static void Tree(Transform p, float x, float z, float s)
    {
        var t = Group(p, "Tree"); t.localPosition = new Vector3(x, 0, z); t.localScale = Vector3.one * s;
        Cyl(t, "Trunk", "Mat_Wood", 0, .8f, 0, .4f, 1.6f);
        Prim(t, PrimitiveType.Sphere, "Leaf", "Mat_Leaf", new Vector3(0, 2.4f, 0), new Vector3(2.4f, 2.2f, 2.4f));
        Ball(t, "LeafTop", "Mat_LeafLight", .5f, 3.1f, -.3f, 1.5f);
    }

    static void Planter(Transform p, float x, float z)
    {
        var t = Group(p, "Planter"); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Pot", "Mat_Pot", 0, .4f, 0, 1.3f, .8f, 1.3f);
        Ball(t, "Bush", "Mat_Leaf", 0, 1.2f, 0, 1.4f);
        Ball(t, "Flower", "Mat_FruitRed", -.35f, 1.7f, -.35f, .3f);
        Ball(t, "Flower", "Mat_Yellow", .35f, 1.75f, -.3f, .3f);
        Ball(t, "Flower", "Mat_White", 0, 1.9f, .1f, .28f);
    }

    static void Bench(Transform p, float x, float z)
    {
        var t = Group(p, "Bench"); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Seat", "Mat_Wood", 0, .55f, 0, 2.4f, .14f, .8f);
        Box(t, "Back", "Mat_Wood", 0, 1.05f, .38f, 2.4f, .6f, .12f);
        Box(t, "LegL", "Mat_Dark", -.95f, .26f, 0, .14f, .5f, .7f);
        Box(t, "LegR", "Mat_Dark", .95f, .26f, 0, .14f, .5f, .7f);
    }

    static void Lamp(Transform p, float x, float z)
    {
        var t = Group(p, "Lamp"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Foot", "Mat_Dark", 0, .1f, 0, .6f, .2f);
        Cyl(t, "Pole", "Mat_Dark", 0, 1.7f, 0, .14f, 3.2f);
        Ball(t, "Globe", "Mat_Lamp", 0, 3.5f, 0, .7f);
    }

    static void Fountain(Transform p, float x, float z, string trim)
    {
        var t = Group(p, "Fountain"); t.localPosition = new Vector3(x, 0, z);
        var mod = t.gameObject.AddComponent<NavMeshModifier>(); mod.overrideArea = true; mod.area = 1;  // nobody walks on top
        Cyl(t, "Rim", "Mat_Stone", 0, .35f, 0, 5f, .7f);
        Cyl(t, "Water", "Mat_Water", 0, .68f, 0, 4.4f, .1f);
        Cyl(t, "Column", "Mat_Stone", 0, 1f, 0, .7f, 1.4f);
        Cyl(t, "Bowl", trim, 0, 1.75f, 0, 2.1f, .25f);
        Cyl(t, "BowlWater", "Mat_Water", 0, 1.88f, 0, 1.8f, .06f);
        Ball(t, "Top", "Mat_Yellow", 0, 2.2f, 0, .6f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            Ball(t, "Drop", "Mat_Water", Mathf.Cos(a) * 1.45f, 1.25f, Mathf.Sin(a) * 1.45f, .28f);
        }
    }

    static void ShoeStatue(Transform p, float x, float z, string trim)
    {
        var t = Group(p, "ShoeStatue"); t.localPosition = new Vector3(x, 0, z);
        var mod = t.gameObject.AddComponent<NavMeshModifier>(); mod.overrideArea = true; mod.area = 1;
        Cyl(t, "Base", "Mat_Stone", 0, .3f, 0, 5f, .6f);
        Cyl(t, "Ring", "Mat_Yellow", 0, .66f, 0, 4.4f, .12f);
        Cyl(t, "Pedestal", trim, 0, 1f, 0, 3.6f, .7f);
        Sneaker(t, "Mat_Accent_Shoes", new Vector3(.1f, 1.35f, 0), 1.7f, -20f);
    }

    static void CupStatue(Transform p, float x, float z, string trim)
    {
        var t = Group(p, "CupStatue"); t.localPosition = new Vector3(x, 0, z);
        var mod = t.gameObject.AddComponent<NavMeshModifier>(); mod.overrideArea = true; mod.area = 1;
        Cyl(t, "Base", "Mat_Stone", 0, .3f, 0, 5f, .6f);
        Cyl(t, "Ring", "Mat_Yellow", 0, .66f, 0, 4.4f, .12f);
        Cyl(t, "Pedestal", trim, 0, .9f, 0, 4f, .5f);
        CoffeeCup(t, "Mat_White", new Vector3(-.15f, 1.15f, 0), 1.25f, 20f);
        for (int i = 0; i < 8; i++) Bean(t, Mathf.Cos(i * .785f) * 2.25f, .72f, Mathf.Sin(i * .785f) * 2.25f, .42f, i * 50f);
    }

    static void BurgerStatue(Transform p, float x, float z, string trim)
    {
        var t = Group(p, "BurgerStatue"); t.localPosition = new Vector3(x, 0, z);
        var mod = t.gameObject.AddComponent<NavMeshModifier>(); mod.overrideArea = true; mod.area = 1;
        Cyl(t, "Base", "Mat_Stone", 0, .3f, 0, 5f, .6f);
        Cyl(t, "Ring", "Mat_Yellow", 0, .66f, 0, 4.4f, .12f);
        Cyl(t, "Pedestal", trim, 0, .9f, 0, 4f, .5f);
        Cyl(t, "Plate", "Mat_White", 0, 1.2f, 0, 3.8f, .12f);
        Burger(t, new Vector3(0, 1.26f, 0), 1.45f);
        // Flag on a toothpick
        Cyl(t, "Pick", "Mat_Wood", 0, 4.1f, 0, .1f, 1.6f);
        Box(t, "Flag", "Mat_Yellow", .48f, 4.6f, 0, .9f, .55f, .05f);
    }

    static void FoodTruck(Transform p, float x, float z, string label, string mat)
    {
        var t = Group(p, "FoodTruck " + label); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Body", mat, -.3f, 1.55f, 0, 4.6f, 2.1f, 2.2f);
        Box(t, "Top", "Mat_White", -.3f, 2.68f, 0, 4.7f, .2f, 2.3f);
        Box(t, "Cab", mat, 2.65f, 1.2f, 0, 1.4f, 1.4f, 2.1f);
        Box(t, "CabGlass", "Mat_Glass", 2.95f, 1.64f, 0, .85f, .6f, 2.14f);
        Box(t, "Hatch", "Mat_Dark", -.5f, 1.75f, -1.11f, 2.9f, 1f, .06f);
        Box(t, "Counter", "Mat_White", -.5f, 1.2f, -1.35f, 3.1f, .1f, .55f);
        for (int i = 0; i < 6; i++) Box(t, "Awning", i % 2 == 0 ? "Mat_White" : mat, -1.75f + i * .5f, 2.4f, -1.5f, .5f, .07f, .95f, -24f);
        Box(t, "Board", "Mat_Dark", -.5f, 3.2f, -.75f, 3.3f, .75f, .12f, 20f);
        Sign(t, label, new Vector3(-.5f, 3.23f, -.84f), 5f, Color.white, 20f, new Vector2(3.1f, .7f));
        foreach (float wx in new[] { -1.8f, 2.4f })
            foreach (int s in new[] { -1, 1 })
                Prim(t, PrimitiveType.Cylinder, "Wheel", "Mat_Dark", new Vector3(wx, .45f, s * 1.02f), new Vector3(.9f, .14f, .9f), new Vector3(90, 0, 0));
        for (int i = -1; i <= 1; i += 2)
        {
            Cyl(t, "Table", "Mat_White", -.5f + i * 1.6f, .75f, -3.3f, 1.1f, .1f);
            Cyl(t, "TableLeg", "Mat_Dark", -.5f + i * 1.6f, .4f, -3.3f, .12f, .7f);
        }
    }

    static void Picnic(Transform p, float x, float z)
    {
        var t = Group(p, "Picnic"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Lawn", "Mat_Lawn", 0, .03f, 0, 11.6f, .06f);
        string[] cloth = { "Mat_FruitRed", "Mat_CarBlue", "Mat_Yellow" };
        for (int i = 0; i < 3; i++)
        {
            float a = i * 2.094f + .5f;
            var b = Group(t, "Blanket"); b.localPosition = new Vector3(Mathf.Cos(a) * 3f, 0, Mathf.Sin(a) * 3f); b.localEulerAngles = new Vector3(0, i * 25f - 20f, 0);
            for (int k = 0; k < 9; k++) Box(b, "Square", k % 2 == 0 ? cloth[i] : "Mat_White", (k % 3 - 1) * .85f, .08f, (k / 3 - 1) * .85f, .85f, .05f, .85f);
            Box(b, "Basket", "Mat_Wood", -.6f, .32f, .5f, .8f, .45f, .55f);
            if (i == 0) Burger(b, new Vector3(.45f, .12f, -.2f), .34f);
            else if (i == 1) Fries(b, new Vector3(.45f, .12f, -.2f), .45f);
            else Drink(b, new Vector3(.45f, .12f, -.2f), .45f);
        }
        Tree(t, 0, 0, 1f);
    }

    /// Coffee bean, about one unit long at scale 1.
    static void Bean(Transform p, float x, float y, float z, float s, float yaw)
    {
        var t = Group(p, "Bean"); t.localPosition = new Vector3(x, y, z); t.localScale = Vector3.one * s; t.localEulerAngles = new Vector3(0, yaw, 0);
        Prim(t, PrimitiveType.Sphere, "Body", "Mat_Bean", new Vector3(0, .28f, 0), new Vector3(1f, .56f, .7f));
        Prim(t, PrimitiveType.Sphere, "Split", "Mat_Coffee", new Vector3(0, .34f, 0), new Vector3(.86f, .5f, .1f));
    }

    static void BeanGarden(Transform p, float x, float z)
    {
        var t = Group(p, "BeanGarden"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Soil", "Mat_Wood", 0, .05f, 0, 7.4f, .1f);
        Cyl(t, "Lawn", "Mat_Lawn", 0, .08f, 0, 6.9f, .1f);
        Bean(t, -1.2f, .1f, .9f, 2.6f, 25f); Bean(t, 1.5f, .1f, 1.2f, 2f, -35f); Bean(t, .6f, .1f, -.9f, 1.5f, 70f);
        for (int i = 0; i < 3; i++)
        {
            // Open sacks full of beans
            float sx = -2.3f + i * 1.15f, sz = -1.5f - (i % 2) * .5f;
            Cyl(t, "Sack", "Mat_Sack", sx, .55f, sz, 1f, .9f);
            Cyl(t, "SackRim", "Mat_Cream", sx, 1f, sz, 1.08f, .14f);
            Prim(t, PrimitiveType.Sphere, "SackBeans", "Mat_Bean", new Vector3(sx, 1.03f, sz), new Vector3(.86f, .36f, .86f));
        }
        for (int i = 0; i < 4; i++)
        {
            // Coffee bushes with red cherries
            float a = .5f + i * .75f, bx = Mathf.Cos(a) * 2.8f, bz = Mathf.Sin(a) * 2.8f;
            Ball(t, "Bush", "Mat_Leaf", bx, .6f, bz, 1.1f);
            for (int k = 0; k < 3; k++) Ball(t, "Cherry", "Mat_FruitRed", bx - .3f + k * .3f, .85f + (k % 2) * .15f, bz - .42f, .2f);
        }
    }

    static void Kiosk(Transform p, float x, float z, string label, string mat)
    {
        var t = Group(p, "Kiosk " + label); t.localPosition = new Vector3(x, 0, z);
        var mod = t.gameObject.AddComponent<NavMeshModifier>(); mod.overrideArea = true; mod.area = 1;  // nobody walks on top
        Box(t, "Counter", mat, 0, .6f, -.9f, 4f, 1.2f, .7f);
        Box(t, "Top", "Mat_White", 0, 1.24f, -.95f, 4.2f, .1f, .9f);
        Box(t, "Back", "Mat_ShopWall", 0, 1.3f, 1f, 4f, 2.6f, .3f);
        Box(t, "PostL", "Mat_Dark", -1.9f, 1.3f, -.9f, .12f, 2.6f, .12f);
        Box(t, "PostR", "Mat_Dark", 1.9f, 1.3f, -.9f, .12f, 2.6f, .12f);
        for (int i = 0; i < 6; i++) Box(t, "Roof", i % 2 == 0 ? mat : "Mat_White", -1.8f + i * .72f, 2.7f, 0, .72f, .14f, 2.9f);
        Box(t, "Board", mat, 0, 3.15f, -1.2f, 3.6f, .8f, .14f, 20f);
        Sign(t, label, new Vector3(0, 3.18f, -1.3f), 5f, Color.white, 20f, new Vector2(3.4f, .8f));
    }

    static void CafeTable(Transform p, float x, float z, string mat)
    {
        var t = Group(p, "CafeTable"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Table", "Mat_White", 0, .8f, 0, 1.5f, .1f);
        Cyl(t, "Pole", "Mat_Dark", 0, 1.3f, 0, .12f, 2.6f);
        Cyl(t, "Umbrella", mat, 0, 2.6f, 0, 3f, .14f);
        Cyl(t, "UmbrellaTop", "Mat_White", 0, 2.72f, 0, 1.5f, .14f);
        foreach (int s in new[] { -1, 1 }) Cyl(t, "Stool", "Mat_Wood", s * 1.25f, .3f, 0, .65f, .6f);
    }

    static void Playground(Transform p, float x, float z)
    {
        var t = Group(p, "Playground"); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Mat", "Mat_Play", 0, .03f, 0, 11f, .05f, 11f);
        Box(t, "Tower", "Mat_CarBlue", -2.5f, 1.2f, 2.5f, 2f, 2.4f, 2f);
        Box(t, "TowerRoof", "Mat_Yellow", -2.5f, 2.6f, 2.5f, 2.6f, .3f, 2.6f);
        Box(t, "Slide", "Mat_CarRed", -2.5f, 1.05f, -.2f, 1.1f, .15f, 4.2f, -30f);
        Cyl(t, "BallPit", "Mat_CarBlue", 2.6f, .3f, 2.4f, 4f, .6f);
        string[] c = { "Mat_FruitRed", "Mat_Yellow", "Mat_Accent_Grocery", "Mat_Accent_Clothing" };
        for (int i = 0; i < 12; i++)
        {
            float a = i * 2.4f, r = .35f + .11f * i;
            Ball(t, "Ball", c[i % 4], 2.6f + Mathf.Cos(a) * r, .7f, 2.4f + Mathf.Sin(a) * r, .55f);
        }
        for (int i = 0; i < 3; i++) Box(t, "Block", c[i], 1f + i * 1.5f, .5f, -3f, 1f, 1f, 1f);
        Box(t, "BlockTop", c[3], 1.75f, 1.5f, -3f, 1f, 1f, 1f);
    }

    static void Balloons(Transform p, float x, float z)
    {
        var t = Group(p, "Balloons"); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Weight", "Mat_Dark", 0, .15f, 0, .4f, .3f, .4f);
        Cyl(t, "String", "Mat_White", 0, 1.3f, 0, .04f, 2.2f);
        Ball(t, "A", "Mat_FruitRed", 0, 2.9f, 0, .95f);
        Ball(t, "B", "Mat_Yellow", -.6f, 2.5f, .1f, .85f);
        Ball(t, "C", "Mat_CarBlue", .6f, 2.45f, -.1f, .85f);
    }

    static Transform Car(Transform p, string paint, Vector3 pos, float yaw)
    {
        var t = Group(p, "Car"); t.localPosition = pos; t.localEulerAngles = new Vector3(0, yaw, 0);
        Box(t, "Body", paint, 0, .65f, 0, 3.8f, .7f, 1.8f);
        Box(t, "Cabin", "Mat_Glass", -.2f, 1.25f, 0, 2f, .6f, 1.55f);
        Box(t, "Roof", paint, -.2f, 1.6f, 0, 1.9f, .12f, 1.6f);
        foreach (int sx in new[] { -1, 1 })
        {
            foreach (int sz in new[] { -1, 1 })
                Prim(t, PrimitiveType.Cylinder, "Wheel", "Mat_Dark", new Vector3(sx * 1.2f, .35f, sz * .85f), new Vector3(.7f, .12f, .7f), new Vector3(90, 0, 0));
        }
        Box(t, "Lights", "Mat_Lamp", 1.92f, .7f, 0, .06f, .22f, 1.5f);
        return t;
    }

    static void Building(Transform p, float x, float z, float w, float h, string mat)
    {
        var t = Group(p, "Building"); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Body", mat, 0, h / 2f, 0, w, h, w * .8f);
        Box(t, "Cap", "Mat_White", 0, h + .15f, 0, w + .5f, .3f, w * .8f + .5f);
        Box(t, "RoofUnit", "Mat_Roof", w * .2f, h + .8f, 0, 2f, 1.1f, 2f);
        for (float y = 1.8f; y < h - 1f; y += 2.2f)
            for (int i = -1; i <= 1; i++)
                Box(t, "Window", "Mat_Glass", i * w * .3f, y, -w * .4f - .03f, w * .18f, 1.2f, .06f);
    }

    static void BakeNavMesh(string scenePath, Layout layout, float half)
    {
        var surface = Object.FindFirstObjectByType<NavMeshSurface>();
        surface.RemoveData();
        surface.navMeshData = BakeStreets(surface, layout, half);
        surface.AddData();
        CheckRoutes(layout, half);

        string dir = scenePath.Replace(".unity", "");
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder(Path.GetDirectoryName(dir).Replace('\\', '/'), Path.GetFileName(dir));
        string file = dir + "/NavMesh-Floor.asset";
        AssetDatabase.DeleteAsset(file);
        AssetDatabase.CreateAsset(surface.navMeshData, file);
        EditorUtility.SetDirty(surface);
    }
}

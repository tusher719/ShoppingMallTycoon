// Assets/_Game/Editor/MallBuilder.Streets.cs
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

/// Streets, building plots and the traffic that brings visitors.
public static partial class MallBuilder
{
    const float FIRST = 6f, SECOND = 15.5f, THIRD = 25f;    // distance of the plots from the main road
    const float PLAZA_Z = -12f, PLAZA_R = 6f;
    const float AVENUE = 2.6f, STREET = 1.8f;               // half widths
    const float SHOP_TO_STREET = 4.2f;                      // shops face south, their street runs in front of them

    /// A side street with its shops. Side is -1 (left) or 1 (right).
    class Branch
    {
        public int side; public float shopZ; public float[] plots;
        public Branch(int side, float shopZ, params float[] plots) { this.side = side; this.shopZ = shopZ; this.plots = plots; }
        public float StreetZ => shopZ - SHOP_TO_STREET;
    }

    class Layout
    {
        public Branch[] branches;
        public float ring;                  // x of the road that links the side streets
        public Vector3 cafe, playground, iceCream;
        public readonly List<Rect> roads = new();   // x and z
        public readonly List<Rect> outside = new(); // sidewalk and entrance
        public Vector3[] Plots => branches.SelectMany(b => b.plots.Select(x => new Vector3(b.side * x, 0, b.shopZ)))
            .OrderBy(p => Mathf.Abs(p.x)).ThenBy(p => p.z).ToArray();
    }

    static Layout LayoutFor(int index, float half)
    {
        var l = index switch
        {
            0 => new Layout
            {
                ring = 20.5f,
                branches = new[] { new Branch(-1, 0, FIRST, SECOND), new Branch(1, 4, FIRST, SECOND), new Branch(-1, 14, FIRST), new Branch(1, 18, FIRST) },
                cafe = new Vector3(-SECOND, 0, 14), playground = new Vector3(SECOND, 0, 21.6f), iceCream = new Vector3(-6, 0, 23)
            },
            1 => new Layout
            {
                ring = 20.5f,
                branches = new[] { new Branch(-1, 0, FIRST, SECOND), new Branch(1, 4, FIRST, SECOND), new Branch(-1, 14, FIRST, SECOND), new Branch(1, 18, FIRST, SECOND), new Branch(-1, 28, FIRST) },
                cafe = new Vector3(-SECOND, 0, 28), playground = new Vector3(SECOND, 0, 27.4f), iceCream = new Vector3(6, 0, 27)
            },
            3 => new Layout
            {
                ring = 30f,
                branches = new[] { new Branch(-1, 0, FIRST, SECOND, THIRD), new Branch(1, 4, FIRST, SECOND, THIRD), new Branch(-1, 14, FIRST, SECOND), new Branch(1, 18, FIRST, SECOND), new Branch(-1, 28, FIRST, SECOND), new Branch(1, 32, FIRST, SECOND) },
                cafe = new Vector3(-23.6f, 0, 14), playground = new Vector3(-26f, 0, 34.8f), iceCream = new Vector3(THIRD, 0, 33.5f)
            },
            4 => new Layout
            {
                ring = 30f,
                branches = new[] { new Branch(-1, 0, FIRST, SECOND, THIRD), new Branch(1, 4, FIRST, SECOND, THIRD), new Branch(-1, 14, FIRST, SECOND, THIRD), new Branch(1, 18, FIRST, SECOND, THIRD), new Branch(-1, 28, FIRST, SECOND), new Branch(1, 32, FIRST, SECOND) },
                cafe = new Vector3(-25f, 0, 28.6f), playground = new Vector3(26f, 0, 37.5f), iceCream = new Vector3(-6f, 0, 35.5f)
            },
            _ => new Layout
            {
                ring = 30f,
                branches = new[] { new Branch(-1, 0, FIRST, SECOND, THIRD), new Branch(1, 4, FIRST, SECOND, THIRD), new Branch(-1, 14, FIRST, SECOND), new Branch(1, 18, FIRST, SECOND), new Branch(-1, 28, FIRST, SECOND) },
                cafe = new Vector3(-23.6f, 0, 14), playground = new Vector3(THIRD, 0, 21.6f), iceCream = new Vector3(6, 0, 29)
            }
        };

        float top = l.branches.Max(b => b.StreetZ) + STREET;
        l.roads.Add(Rect.MinMaxRect(-AVENUE, -half - 1f, AVENUE, top));
        foreach (var b in l.branches) l.roads.Add(Side(b.side, 0, l.ring + STREET, b.StreetZ));
        foreach (int s in new[] { -1, 1 })
        {
            l.roads.Add(Side(s, 0, l.ring + STREET, PLAZA_Z));
            float x = s * l.ring, end = l.branches.Where(b => b.side == s).Max(b => b.StreetZ) + STREET;
            l.roads.Add(Rect.MinMaxRect(x - STREET, PLAZA_Z - STREET, x + STREET, end));
        }
        float w = half + 18f;
        l.outside.Add(Rect.MinMaxRect(-5f, -half - 10.5f, 5f, -half + .5f));
        l.outside.Add(Rect.MinMaxRect(-w, -half - 10.5f, w, -half - 7.5f));
        return l;
    }

    static Rect Side(int s, float from, float to, float z) =>
        Rect.MinMaxRect(Mathf.Min(s * from, s * to), z - STREET, Mathf.Max(s * from, s * to), z + STREET);

    // ── Road surface ─────────────────────────────────────────

    static void Slab(Transform p, string n, string mat, Rect r, float grow, float top)
        => Box(p, n, mat, r.center.x, top / 2f, r.center.y, r.width + grow * 2, top, r.height + grow * 2);

    static void BuildStreets(Transform d, Layout l, float half)
    {
        var t = Group(d, "Streets");
        // The curb lies lower than the road, so crossings merge without a visible seam
        foreach (var r in l.roads) { Slab(t, "Curb", "Mat_White", r, .28f, .03f); Slab(t, "Road", "Mat_Street", r, 0, .05f); }
        Cyl(t, "PlazaCurb", "Mat_White", 0, .015f, PLAZA_Z, PLAZA_R * 2 + .56f, .03f);
        Cyl(t, "Plaza", "Mat_Street", 0, .025f, PLAZA_Z, PLAZA_R * 2, .05f);

        // Dashed center lines, left out where streets meet
        foreach (var r in l.roads)
        {
            bool vertical = r.height > r.width;
            float from = vertical ? r.yMin : r.xMin, to = vertical ? r.yMax : r.xMax;
            for (float a = from + 1.4f; a < to - 1f; a += 2.6f)
            {
                var c = vertical ? new Vector2(r.center.x, a) : new Vector2(a, r.center.y);
                if (Vector2.Distance(c, new Vector2(0, PLAZA_Z)) < PLAZA_R + .5f) continue;
                if (!vertical && Mathf.Abs(c.x) < AVENUE + 2.2f) continue;  // zebra
                if (l.roads.Any(o => o != r && Grow(o, .7f).Contains(c))) continue;
                Box(t, "Dash", "Mat_Yellow", c.x, .055f, c.y, vertical ? .16f : 1.2f, .02f, vertical ? 1.2f : .16f);
            }
        }
        // Zebra stripes where the side streets leave the main road
        foreach (var b in l.branches)
            for (int i = -2; i <= 2; i++)
                Box(t, "Zebra", "Mat_White", b.side * (AVENUE + .9f), .06f, b.StreetZ + i * .7f, 1.1f, .02f, .36f);
    }

    static Rect Grow(Rect r, float by) => Rect.MinMaxRect(r.xMin - by, r.yMin - by, r.xMax + by, r.yMax + by);

    static void BuildPlots(Transform d, Layout l)
    {
        var pads = Group(d, "BuildPads");
        foreach (var p in l.Plots)
        {
            Box(pads, "Lawn", "Mat_Lawn", p.x, .01f, p.z + .5f, 6.6f, .02f, 5.6f);
            Box(pads, "Edge", "Mat_PadEdge", p.x, .03f, p.z, 4.6f, .06f, 4.6f);
            Box(pads, "Pad", "Mat_Pad", p.x, .045f, p.z, 4.2f, .09f, 4.2f);
            Box(pads, "PlusA", "Mat_White", p.x, .1f, p.z, 1.3f, .03f, .32f);
            Box(pads, "PlusB", "Mat_White", p.x, .1f, p.z, .32f, .03f, 1.3f);
        }
    }

    // ── Greenery between the streets ─────────────────────────

    /// Fills the space that streets, plots and attractions leave free. Same result on every rebuild.
    static void Scatter(Transform d, Layout l, float half, List<Vector3> taken, int seed)
    {
        var rng = new System.Random(seed);
        float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
        bool Free(float x, float z, float r)
        {
            if (Mathf.Abs(x) > half - 1.5f - r || Mathf.Abs(z) > half - 1.5f - r) return false;
            if (l.roads.Any(o => Grow(o, r + .3f).Contains(new Vector2(x, z)))) return false;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(0, PLAZA_Z)) < PLAZA_R + r + .4f) return false;
            // Nothing right in front of a shop or its sign
            if (l.Plots.Any(p => Mathf.Abs(x - p.x) < 2.6f + r && z > p.z - 4f && z < p.z + 2.6f + r)) return false;
            return !taken.Any(t => Vector2.Distance(new Vector2(x, z), new Vector2(t.x, t.y)) < t.z + r);
        }

        var g = Group(d, "Garden");
        // Street lamps on both sides of the main road
        for (float z = -half + 3f; z < half - 3f; z += 7f)
            foreach (int s in new[] { -1, 1 })
                if (Free(s * (AVENUE + .75f), z, .2f)) { Lamp(g, s * (AVENUE + .75f), z); taken.Add(new Vector3(s * (AVENUE + .75f), z, .6f)); }

        for (int i = 0; i < 900; i++)
        {
            float x = R(-half, half), z = R(-half, half), kind = R(0, 1);
            float r = kind < .4f ? 1.5f : kind < .65f ? 1f : kind < .8f ? 1.5f : 1.2f;
            if (!Free(x, z, r)) continue;
            if (kind < .4f) { Cyl(g, "Grass", "Mat_Lawn", x, .012f, z, 3.4f, .024f); Tree(g, x, z, R(.7f, .95f)); }
            else if (kind < .65f) Planter(g, x, z);
            else if (kind < .8f) Bench(g, x, z);
            else FlowerBed(g, x, z, rng.Next(3));
            taken.Add(new Vector3(x, z, r + .9f));
        }
    }

    static void FlowerBed(Transform p, float x, float z, int color)
    {
        var t = Group(p, "FlowerBed"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Soil", "Mat_Leaf", 0, .1f, 0, 2.2f, .2f);
        string[] c = { "Mat_FruitRed", "Mat_Yellow", "Mat_Accent_Clothing" };
        for (int i = 0; i < 6; i++) Ball(t, "Flower", c[(i % 2 + color) % 3], Mathf.Cos(i * 1.05f) * .7f, .35f, Mathf.Sin(i * 1.05f) * .7f, .42f);
        Ball(t, "Center", "Mat_White", 0, .4f, 0, .5f);
    }

    // ── Outside: stops and vehicles ──────────────────────────

    static readonly float[] BAYS = { -8.5f, 8.5f };

    static void BusStop(Transform d, float x, float z, string trim)
    {
        var t = Group(d, "BusStop"); t.localPosition = new Vector3(x, 0, z);
        Box(t, "Bay", "Mat_Yellow", 0, -.02f, -4.2f, 7f, .03f, .18f);
        Box(t, "Back", "Mat_Glass", 0, 1.2f, .5f, 4.2f, 1.7f, .08f);
        foreach (int s in new[] { -1, 1 }) Box(t, "Post", "Mat_Dark", s * 2.1f, 1.2f, .5f, .14f, 2.4f, .14f);
        Box(t, "Roof", trim, 0, 2.45f, 0, 4.8f, .16f, 1.7f);
        Box(t, "Seat", "Mat_Wood", 0, .5f, .15f, 3.2f, .12f, .5f);
        Sign(t, "TAXI & BUS", new Vector3(0, 2.6f, -.2f), 4.4f, Color.white, 60f, new Vector2(4.6f, .8f));
    }

    static Transform Bus(Transform p, string paint)
    {
        var t = Group(p, "Bus");
        Box(t, "Body", paint, 0, 1.2f, 0, 8.4f, 1.7f, 2.2f);
        Box(t, "Glass", "Mat_Glass", 0, 1.75f, 0, 8.1f, .7f, 2.26f);
        Box(t, "Top", "Mat_White", 0, 2.25f, 0, 8.4f, .4f, 2.2f);
        for (int i = -3; i <= 3; i++) Box(t, "Pillar", paint, i * 1.35f, 1.75f, 0, .16f, .7f, 2.3f);
        Box(t, "Hatch", "Mat_Roof", 1.5f, 2.55f, 0, 1.6f, .2f, 1.1f);
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
                Prim(t, PrimitiveType.Cylinder, "Wheel", "Mat_Dark", new Vector3(sx * 2.7f, .45f, sz * 1.02f), new Vector3(.9f, .14f, .9f), new Vector3(90, 0, 0));
        Box(t, "Lights", "Mat_Lamp", 4.22f, .8f, 0, .06f, .25f, 1.7f);
        return t;
    }

    static void BuildRides(Transform env, float half, float roadZ, string trim)
    {
        var root = Fresh(env, "Rides");
        var templates = Group(root, "Templates");
        var taxi = Car(templates, "Mat_CarYellow", Vector3.zero, 0);
        taxi.name = "Taxi";
        Box(taxi, "TaxiSign", "Mat_Lamp", -.2f, 1.8f, 0, .5f, .26f, .9f);
        Box(taxi, "Checker", "Mat_Dark", 0, .75f, 0, 2.6f, .14f, 1.84f);
        var red = Car(templates, "Mat_CarRed", Vector3.zero, 0);
        var blue = Car(templates, "Mat_CarBlue", Vector3.zero, 0);
        var limo = Car(templates, "Mat_Dark", Vector3.zero, 0);
        limo.name = "Limo"; limo.localScale = new Vector3(1.3f, 1f, 1.05f);
        Box(limo, "GoldLine", "Mat_Yellow", 0, .72f, 0, 3.84f, .1f, 1.84f);
        var bus = Bus(templates, trim);
        foreach (Transform t in templates) t.gameObject.SetActive(false);

        var rides = root.gameObject.AddComponent<RideManager>();
        Set(rides, "carTemplates", new[] { taxi.gameObject, red.gameObject, blue.gameObject });
        Set(rides, "limoTemplate", limo.gameObject);
        Set(rides, "busTemplate", bus.gameObject);
        Set(rides, "laneZ", roadZ + 2.6f);
        Set(rides, "curbZ", roadZ + 5.2f);
        Set(rides, "startX", half + 24f);
        Set(rides, "bays", BAYS);
    }

    // ── Walkable area ────────────────────────────────────────

    static void BuildStreetNetwork(Transform env, Layout l, float half)
    {
        var points = new List<Vector3>();
        foreach (var r in l.roads)
        {
            bool vertical = r.height > r.width;
            float from = Mathf.Max(vertical ? r.yMin : r.xMin, vertical ? -half + 6f : -half), to = vertical ? r.yMax : r.xMax;
            for (float a = from + 1.5f; a < to - 1f; a += 3f)
            {
                float side = (points.Count % 3 - 1) * .8f;
                var p = vertical ? new Vector3(r.center.x + side, 0, a) : new Vector3(a, 0, r.center.y + side);
                if (Vector3.Distance(p, new Vector3(0, 0, PLAZA_Z)) > PLAZA_R) points.Add(p);
            }
        }
        for (int i = 0; i < 10; i++) points.Add(new Vector3(Mathf.Cos(i * .628f) * 4.4f, 0, PLAZA_Z + Mathf.Sin(i * .628f) * 4.4f));

        var net = Fresh(env, "StreetNetwork").gameObject.AddComponent<StreetNetwork>();
        Set(net, "strollPoints", points.ToArray());
        Set(net, "sidewalkEnds", new[] { new Vector3(-half - 16f, 0, -half - 9f), new Vector3(half + 16f, 0, -half - 9f) });
        Set(net, "gateZ", -half);
    }

    /// Only streets, sidewalk and entrance become walkable, so nobody leaves the road.
    static NavMeshData BakeStreets(NavMeshSurface surface, Layout l, float half)
    {
        var sources = new List<NavMeshBuildSource>();
        void Add(NavMeshBuildSourceShape shape, Vector3 center, Vector3 size, int area) => sources.Add(new NavMeshBuildSource
        { shape = shape, transform = Matrix4x4.Translate(center), size = size, area = area });
        foreach (var r in l.roads.Concat(l.outside))
            Add(NavMeshBuildSourceShape.Box, new Vector3(r.center.x, -.05f, r.center.y), new Vector3(r.width, .1f, r.height), 0);

        var temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        sources.Add(new NavMeshBuildSource
        {
            shape = NavMeshBuildSourceShape.Mesh, sourceObject = temp.GetComponent<MeshFilter>().sharedMesh, area = 0,
            transform = Matrix4x4.TRS(new Vector3(0, -.05f, PLAZA_Z), Quaternion.identity, new Vector3(PLAZA_R * 2, .05f, PLAZA_R * 2))
        });
        Object.DestroyImmediate(temp);
        Add(NavMeshBuildSourceShape.ModifierBox, new Vector3(0, 1, PLAZA_Z), new Vector3(4.6f, 4, 4.6f), 1);   // fountain

        Transform s = surface.transform;
        var bounds = new Bounds(new Vector3(0, 1, -5) - s.position, new Vector3(half * 2 + 40, 6, half * 2 + 16));
        return NavMeshBuilder.BuildNavMeshData(surface.GetBuildSettings(), sources, bounds, s.position, s.rotation);
    }

    /// Every plot and both sidewalk ends must be reachable from the gate.
    static void CheckRoutes(Layout l, float half)
    {
        var targets = l.Plots.Select(p => p + Vector3.back * 3.3f).Append(new Vector3(-half - 16f, 0, -half - 9f)).Append(new Vector3(half + 16f, 0, -half - 9f));
        NavMesh.SamplePosition(new Vector3(0, 0, -half - 7f), out var gate, 2f, NavMesh.AllAreas);
        int bad = 0;
        foreach (var target in targets)
        {
            var path = new NavMeshPath();
            bool ok = NavMesh.SamplePosition(target, out var hit, .6f, NavMesh.AllAreas)
                && NavMesh.CalculatePath(gate.position, hit.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
            if (!ok) { bad++; Debug.LogError($"[MallBuilder] No street reaches {target}"); }
        }
        // A point between the streets must not be walkable
        if (NavMesh.SamplePosition(new Vector3(10.5f, 0, 5f), out _, .5f, NavMesh.AllAreas)) { bad++; Debug.LogError("[MallBuilder] Ground beside the streets is walkable"); }
        Debug.Log($"[MallBuilder] Routes checked, problems: {bad}");
    }
}

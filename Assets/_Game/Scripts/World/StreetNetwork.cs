// Assets/_Game/Scripts/World/StreetNetwork.cs
using UnityEngine;

/// Points on the streets that customers can walk to. Filled in by MallBuilder.
public class StreetNetwork : MonoBehaviour
{
    public static StreetNetwork Instance { get; private set; }

    [SerializeField] private Vector3[] strollPoints;
    [Tooltip("Both ends of the sidewalk outside")]
    [SerializeField] private Vector3[] sidewalkEnds;
    [SerializeField] private float gateZ;

    void Awake() => Instance = this;

    public bool IsInside(Vector3 p) => p.z > gateZ;
    public Vector3 RandomPoint() => strollPoints[Random.Range(0, strollPoints.Length)];
    public Vector3 RandomSidewalkEnd() => sidewalkEnds[Random.Range(0, sidewalkEnds.Length)] + new Vector3(0f, 0f, Random.Range(-0.7f, 0.7f));

    /// A street point within walking distance, so visitors do not cross the whole mall every time.
    public Vector3 RandomPointNear(Vector3 from, float range)
    {
        Vector3 best = strollPoints[0];
        float bestDist = float.MaxValue;
        for (int i = 0; i < 12; i++)
        {
            Vector3 p = RandomPoint();
            float d = Vector3.Distance(from, p);
            if (d <= range && d > 3f) return p;
            if (d < bestDist) { bestDist = d; best = p; }
        }
        return best;
    }
}

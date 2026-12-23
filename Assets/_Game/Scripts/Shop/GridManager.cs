// Assets/_Game/Scripts/Shop/GridManager.cs
using UnityEngine;

/// Hands out the building plots along the streets, in order. MallBuilder places the plots.
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [SerializeField] private Vector3[] plots;

    private int _next;

    public int MaxShops => plots.Length;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // পরবর্তী ফাঁকা plot-এর world position return করে
    public bool TryGetNextTile(out Vector3 worldPos)
    {
        worldPos = Vector3.zero;
        if (_next >= plots.Length) return false;
        worldPos = plots[_next++];
        return true;
    }

    public bool PlaceShop(ShopData data, int level = 1)
    {
        if (!TryGetNextTile(out Vector3 pos)) return false;
        GameObject mall = GameObject.Find("--- Mall ---");
        GameObject go = Instantiate(data.shopPrefab, pos, Quaternion.identity, mall != null ? mall.transform : null);
        go.GetComponent<ShopController>().Build(level);
        return true;
    }
}

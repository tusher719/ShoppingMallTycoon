// Assets/_Game/Scripts/Shop/ShopClickHandler.cs
using UnityEngine;

public class ShopClickHandler : MonoBehaviour
{
    private const float TAP_MAX_MOVE = 0.02f;  // fraction of screen height

    private ShopController _shop;
    private Vector2 _downPos;
    private bool _tracking;

    void Awake()
    {
        _shop = GetComponentInParent<ShopController>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _downPos = Input.mousePosition;
            _tracking = !UIPointer.IsOverUI(_downPos);
        }

        // Open on release, so dragging the camera across a shop does not open it
        if (!Input.GetMouseButtonUp(0) || !_tracking) return;
        _tracking = false;
        if (Vector2.Distance(_downPos, Input.mousePosition) > Screen.height * TAP_MAX_MOVE) return;
        if (!IsFrontmostShop(Input.mousePosition)) return;

        var camHandler = FindFirstObjectByType<CameraInputHandler>();
        camHandler?.CenterOnTarget(_shop.transform.position);

        var ui = FindFirstObjectByType<UpgradeUI>(FindObjectsInactive.Include);
        ui?.OpenPanel(_shop);
    }

    private bool IsFrontmostShop(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        ShopClickHandler nearest = null;
        float best = float.MaxValue;
        foreach (var hit in Physics.RaycastAll(ray))
        {
            if (hit.distance >= best) continue;
            var handler = hit.collider.GetComponent<ShopClickHandler>();
            if (handler == null) continue;
            best = hit.distance;
            nearest = handler;
        }
        return nearest == this;
    }
}

// Assets/_Game/Scripts/Shop/ShopClickHandler.cs
using UnityEngine;

/// Opens the upgrade sheet when a shop or the gate is tapped.
public class ShopClickHandler : MonoBehaviour
{
    private const float TAP_MAX_MOVE = 0.02f;  // fraction of screen height

    private IUpgradeTarget _target;
    private Vector2 _downPos;
    private bool _tracking;

    void Awake()
    {
        _target = GetComponentInParent<IUpgradeTarget>();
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

        var ui = FindFirstObjectByType<UpgradeUI>(FindObjectsInactive.Include);
        ui?.OpenPanel(_target);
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

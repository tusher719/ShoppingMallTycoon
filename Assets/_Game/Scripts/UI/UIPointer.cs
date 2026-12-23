// Assets/_Game/Scripts/UI/UIPointer.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// True when a screen point is over canvas UI. Ignores PhysicsRaycaster hits (3D shops).
public static class UIPointer
{
    private static readonly List<RaycastResult> _results = new();

    public static bool IsOverUI(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;
        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        _results.Clear();
        EventSystem.current.RaycastAll(data, _results);
        foreach (var r in _results)
            if (r.module is GraphicRaycaster) return true;
        return false;
    }
}

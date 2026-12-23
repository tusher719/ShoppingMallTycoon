// Assets/_Game/Scripts/Character/CustomerLook.cs
using UnityEngine;

/// Gives each spawned customer random clothes, skin and hair colors.
public class CustomerLook : MonoBehaviour
{
    [SerializeField] private Renderer[] shirt;
    [SerializeField] private Renderer[] skin;
    [SerializeField] private Renderer[] hair;
    [SerializeField] private Color[] shirtColors;
    [SerializeField] private Color[] skinColors;
    [SerializeField] private Color[] hairColors;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    void Start()
    {
        Paint(shirt, shirtColors);
        Paint(skin, skinColors);
        Paint(hair, hairColors);
    }

    private static void Paint(Renderer[] targets, Color[] colors)
    {
        if (colors.Length == 0) return;
        var block = new MaterialPropertyBlock();
        block.SetColor(BaseColor, colors[Random.Range(0, colors.Length)]);
        foreach (var r in targets) r.SetPropertyBlock(block);
    }
}

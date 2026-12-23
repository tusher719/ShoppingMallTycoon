// Assets/_Game/Scripts/Character/CustomerLook.cs
using UnityEngine;
using UnityEngine.AI;

/// Random clothes, skin and hair colors, plus a simple walk cycle.
public class CustomerLook : MonoBehaviour
{
    [SerializeField] private Renderer[] shirt;
    [SerializeField] private Renderer[] skin;
    [SerializeField] private Renderer[] hair;
    [SerializeField] private Color[] shirtColors;
    [SerializeField] private Color[] skinColors;
    [SerializeField] private Color[] hairColors;

    [Header("Walk Cycle")]
    [SerializeField] private Transform model;
    [SerializeField] private Transform legL, legR, armL, armR;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private NavMeshAgent _agent;
    private Vector3 _modelPos;
    private float _phase;

    public bool Sitting { get; set; }

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _modelPos = model.localPosition;
        _phase = Random.value * 10f;
        Paint(shirt, shirtColors);
        Paint(skin, skinColors);
        Paint(hair, hairColors);
    }

    void Update()
    {
        if (Sitting)
        {
            legL.localRotation = legR.localRotation = Quaternion.Euler(-80f, 0f, 0f);
            armL.localRotation = Quaternion.Euler(-35f, 0f, -12f);
            armR.localRotation = Quaternion.Euler(-35f, 0f, 12f);
            model.localPosition = _modelPos + Vector3.down * 0.2f;
            return;
        }
        float speed = _agent.enabled ? _agent.velocity.magnitude : 3f;  // no agent while getting into a car
        _phase += Time.deltaTime * (speed > 0.2f ? speed * 3f : 2f);
        float swing = speed > 0.2f ? Mathf.Sin(_phase) * 32f : 0f;
        legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
        legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        armL.localRotation = Quaternion.Euler(-swing, 0f, -12f);
        armR.localRotation = Quaternion.Euler(swing, 0f, 12f);
        float bob = speed > 0.2f ? Mathf.Abs(Mathf.Sin(_phase)) * 0.12f : Mathf.Sin(_phase) * 0.02f;
        model.localPosition = _modelPos + Vector3.up * bob;
    }

    private static void Paint(Renderer[] targets, Color[] colors)
    {
        if (colors.Length == 0) return;
        var block = new MaterialPropertyBlock();
        block.SetColor(BaseColor, colors[Random.Range(0, colors.Length)]);
        foreach (var r in targets) r.SetPropertyBlock(block);
    }
}

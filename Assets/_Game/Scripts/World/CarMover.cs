// Assets/_Game/Scripts/World/CarMover.cs
using UnityEngine;

/// Drives a car along X and wraps it around at the end of the road.
public class CarMover : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float limit = 70f;

    void Update()
    {
        Vector3 p = transform.localPosition;
        p.x += speed * Time.deltaTime;
        if (Mathf.Abs(p.x) > limit) p.x = -Mathf.Sign(speed) * limit;
        transform.localPosition = p;
    }
}

// Assets/_Game/Scripts/Camera/CameraInputHandler.cs
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Collections;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class CameraInputHandler : MonoBehaviour
{
    [Header("Pan Settings")]
    [Tooltip("1 = the ground follows the finger exactly")]
    [SerializeField] private float panSpeed = 1f;
    [SerializeField] private float panXMin = -15f, panXMax = 15f;
    [SerializeField] private float panZMin = -15f, panZMax = 15f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 0.05f;
    [SerializeField] private float zoomMin = 5f, zoomMax = 20f;

    [Header("Centering")]
    [Tooltip("Camera Z relative to a tapped shop; keeps the shop above the upgrade sheet")]
    [SerializeField] private float centerZOffset = -25f;

    [Header("Target")]
    [SerializeField] private CinemachineCamera vc_Gameplay;

    [Header("Level Intro")]
    [Tooltip("Starts zoomed out to show the whole mall, then moves in")]
    [SerializeField] private float introDuration = 2.2f;

    private float _introTime, _gameplaySize;
    private bool _introActive;

    private Vector2 _lastPanPos;
    private bool _isPanning;
    private bool _isCentering; // centering চলাকালীন pan block করবো

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        ShopController.OnShopBuilt += ShowNewShop;
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        ShopController.OnShopBuilt -= ShowNewShop;
    }

    // Shops are spread over the mall, so a new one can be off screen
    private void ShowNewShop(ShopController shop)
    {
        if (RunSave.Restoring) return;
        Vector3 v = GetComponent<Camera>().WorldToViewportPoint(shop.transform.position);
        if (v.x < 0.15f || v.x > 0.85f || v.y < 0.3f || v.y > 0.8f) CenterOnTarget(shop.transform.position, 0.7f);
    }

    void Start()
    {
        if (vc_Gameplay == null || introDuration <= 0f) return;
        _gameplaySize = vc_Gameplay.Lens.OrthographicSize;
        _introActive = true;
        SetZoom(zoomMax);
    }

    void Update()
    {
        if (_introActive)
        {
            _introTime += Mathf.Min(Time.deltaTime, 0.05f) / introDuration;  // a slow first frame must not skip it
            SetZoom(Mathf.SmoothStep(zoomMax, _gameplaySize, _introTime));
            if (_introTime >= 1f) _introActive = false;
        }

        if (_isCentering) return; // smooth center চলাকালীন input নেবে না
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    void HandleMouseInput()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            _lastPanPos = mouse.position.ReadValue();
            _isPanning = !UIPointer.IsOverUI(_lastPanPos);
        }
        if (mouse.leftButton.wasReleasedThisFrame) _isPanning = false;

        if (_isPanning)
        {
            Vector2 delta = mouse.position.ReadValue() - _lastPanPos;
            PanByPixels(delta);
            _lastPanPos = mouse.position.ReadValue();
        }

        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f) Zoom(-scroll * 0.01f);
    }

    void HandleTouchInput()
    {
        var touches = Touch.activeTouches;

        if (touches.Count == 1)
        {
            var t = touches[0];
            if (t.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                _lastPanPos = t.screenPosition;
                _isPanning = !UIPointer.IsOverUI(_lastPanPos);
            }
            if (t.phase == UnityEngine.InputSystem.TouchPhase.Ended) _isPanning = false;

            if (_isPanning && t.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                Vector2 delta = t.screenPosition - _lastPanPos;
                PanByPixels(delta);
                _lastPanPos = t.screenPosition;
            }
        }
        else if (touches.Count == 2)
        {
            _isPanning = false;
            var t0 = touches[0];
            var t1 = touches[1];

            float prevDist = Vector2.Distance(
                t0.screenPosition - t0.delta,
                t1.screenPosition - t1.delta);
            float currDist = Vector2.Distance(t0.screenPosition, t1.screenPosition);
            Zoom((prevDist - currDist) * zoomSpeed);
        }
    }

    // Converts screen pixels to world units, so panning feels the same on every screen and zoom level
    void PanByPixels(Vector2 delta)
    {
        if (vc_Gameplay == null) return;
        float unitsPerPixel = 2f * vc_Gameplay.Lens.OrthographicSize / Screen.height * panSpeed;
        float tilt = Mathf.Sin(vc_Gameplay.transform.eulerAngles.x * Mathf.Deg2Rad);
        Pan(-delta.x * unitsPerPixel, -delta.y * unitsPerPixel / Mathf.Max(0.1f, tilt));
    }

    void Pan(float dx, float dz)
    {
        if (vc_Gameplay == null) return;
        Vector3 pos = vc_Gameplay.transform.position;
        pos.x = Mathf.Clamp(pos.x + dx, panXMin, panXMax);
        pos.z = Mathf.Clamp(pos.z + dz, panZMin, panZMax);
        vc_Gameplay.transform.position = pos;
    }

    void Zoom(float delta)
    {
        if (vc_Gameplay == null) return;
        _introActive = false;  // the player took over
        SetZoom(Mathf.Clamp(vc_Gameplay.Lens.OrthographicSize + delta, zoomMin, zoomMax));
    }

    void SetZoom(float size)
    {
        var lens = vc_Gameplay.Lens;
        lens.OrthographicSize = size;
        vc_Gameplay.Lens = lens;
    }

    // ── Shop click করলে camera smooth center ──────────────────
    public void CenterOnTarget(Vector3 worldPos, float duration = 0.4f)
    {
        StopAllCoroutines();
        StartCoroutine(SmoothCenter(worldPos, duration));
    }

    private IEnumerator SmoothCenter(Vector3 target, float duration)
    {
        _isCentering = true;
        _isPanning = false;

        Vector3 start = vc_Gameplay.transform.position;
        // camera height (Y) এবং Z offset ঠিক রেখে X/Z সরাও
        Vector3 end = new Vector3(
            Mathf.Clamp(target.x, panXMin, panXMax),
            start.y,
            Mathf.Clamp(target.z + centerZOffset, panZMin, panZMax)
        );

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            vc_Gameplay.transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }
        vc_Gameplay.transform.position = end;
        _isCentering = false;
    }
}

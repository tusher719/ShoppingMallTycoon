// Assets/_Game/Scripts/UI/UIHold.cs
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Button that acts once per tap and keeps going while it is held down.
[RequireComponent(typeof(Button))]
public class UIHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    [SerializeField] private float delay = 0.45f;
    [SerializeField] private float interval = 0.14f;

    public event Action OnAct;

    private Button _button;
    private PointerEventData _press;
    private float _next;
    private bool _repeated;

    void Awake() => _button = GetComponent<Button>();
    void OnDisable() => _press = null;

    public void OnPointerDown(PointerEventData e)
    {
        _press = e;
        _repeated = false;
        _next = Time.unscaledTime + delay;
    }

    public void OnPointerUp(PointerEventData e) => _press = null;

    public void OnPointerClick(PointerEventData e)
    {
        // Letting go after a long press must not add one more
        if (!_repeated && _button.interactable) OnAct?.Invoke();
        _repeated = false;
    }

    void Update()
    {
        if (_press == null || Time.unscaledTime < _next) return;
        if (_press.dragging || !_button.interactable) { _press = null; return; }   // scrolling a list, or out of money
        _repeated = true;
        _next = Time.unscaledTime + interval;
        OnAct?.Invoke();
    }
}

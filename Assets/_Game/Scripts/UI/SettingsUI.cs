// Assets/_Game/Scripts/UI/SettingsUI.cs
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Music, sound and vibration switches, and the way back to story and guide.
public class SettingsUI : MonoBehaviour
{
    [SerializeField] private GameObject window;
    [SerializeField] private Button btnOpen;
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnHelp;    // TutorialManager starts the guide
    [Tooltip("Music, sound, vibration")]
    [SerializeField] private Button[] switches;
    [SerializeField] private Sprite spriteOn;
    [SerializeField] private Sprite spriteOff;

    void Start()
    {
        btnOpen.onClick.AddListener(() => window.SetActive(true));
        btnClose.onClick.AddListener(() => window.SetActive(false));
        btnHelp.onClick.AddListener(() => window.SetActive(false));
        var audio = AudioManager.Instance;
        Connect(switches[0], () => audio.MusicOn, on => audio.MusicOn = on);
        Connect(switches[1], () => !audio.Muted, on => audio.SetMuted(!on));
        Connect(switches[2], () => Haptics.Enabled, on => { Haptics.Enabled = on; Haptics.Tap(); });
        window.SetActive(false);
    }

    private void Connect(Button button, Func<bool> get, Action<bool> set)
    {
        var label = button.GetComponentInChildren<TextMeshProUGUI>();
        void Refresh()
        {
            button.image.sprite = get() ? spriteOn : spriteOff;
            label.text = get() ? "On" : "Off";
        }
        button.onClick.AddListener(() => { set(!get()); Refresh(); });
        Refresh();
    }
}

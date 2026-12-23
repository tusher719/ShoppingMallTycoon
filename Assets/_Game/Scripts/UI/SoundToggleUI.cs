// Assets/_Game/Scripts/UI/SoundToggleUI.cs
using UnityEngine;
using UnityEngine.UI;

public class SoundToggleUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;

    void Start()
    {
        button.onClick.AddListener(() =>
        {
            AudioManager.Instance.SetMuted(!AudioManager.Instance.Muted);
            Refresh();
        });
        Refresh();
    }

    private void Refresh() => icon.sprite = AudioManager.Instance.Muted ? soundOff : soundOn;
}

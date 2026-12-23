// Assets/_Game/Scripts/UI/LevelNode.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// One mall on the city map.
public class LevelNode : MonoBehaviour
{
    public Button button;
    [SerializeField] private Image building;
    [SerializeField] private Image plate;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtLocked;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite starOn;
    [SerializeField] private Sprite starOff;
    [SerializeField] private GameObject lockIcon;
    [Tooltip("Dots on the road that leads here")]
    [SerializeField] private Image[] road;
    [SerializeField] private Color roadOpen = Color.yellow;
    [SerializeField] private Color roadClosed = Color.white;
    [SerializeField] private Color lockedTint = Color.grey;
    [SerializeField] private Color selectedPlate = Color.yellow;

    public Sprite Picture => building.sprite;

    public void Setup(LevelData level, bool playable, int starCount)
    {
        txtName.text = $"{level.levelNumber}. {level.levelName}";
        building.color = playable ? Color.white : lockedTint;
        lockIcon.SetActive(!playable);
        txtLocked.gameObject.SetActive(!playable);
        txtLocked.text = level.comingSoon ? "Coming soon" : "Locked";
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].gameObject.SetActive(playable);
            stars[i].sprite = i < starCount ? starOn : starOff;
        }
        foreach (Image dot in road) dot.color = playable ? roadOpen : roadClosed;
    }

    public void Select(bool on)
    {
        plate.color = on ? selectedPlate : Color.white;
        transform.localScale = Vector3.one * (on ? 1.08f : 1f);
    }
}

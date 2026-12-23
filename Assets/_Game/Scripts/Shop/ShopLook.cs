// Assets/_Game/Scripts/Shop/ShopLook.cs
using TMPro;
using UnityEngine;

/// Shows the shop's level on the building: a lamp per level, a new building part every five levels.
public class ShopLook : MonoBehaviour
{
    [SerializeField] private GameObject[] stages;   // levels 5, 10, 15, 20
    [SerializeField] private GameObject[] lamps;    // progress to the next stage
    [SerializeField] private GameObject[] chairs;
    [SerializeField] private TextMeshPro signText;
    [SerializeField] private TextMeshPro levelText;

    public void SetName(string shopName) => signText.text = shopName.ToUpperInvariant();

    public void Show(int level)
    {
        int stage = ShopData.Stage(level);
        for (int i = 0; i < stages.Length; i++) stages[i].SetActive(i < stage);
        int lit = level >= ShopData.MAX_LEVEL ? lamps.Length : level % ShopData.MILESTONE;
        for (int i = 0; i < lamps.Length; i++) lamps[i].SetActive(i < lit);
        for (int i = 0; i < chairs.Length; i++) chairs[i].SetActive(i < ShopData.Seats(level));
        levelText.text = level >= ShopData.MAX_LEVEL ? "MAX" : level.ToString();
    }

    public Vector3 ChairPoint(int seat) => chairs[seat].transform.position;
}

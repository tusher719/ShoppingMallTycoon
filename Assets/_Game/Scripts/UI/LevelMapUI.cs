// Assets/_Game/Scripts/UI/LevelMapUI.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelMapUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button btnOpen;
    [SerializeField] private Button btnClose;
    [SerializeField] private RectTransform content;
    [SerializeField] private LevelTile tileTemplate;

    private readonly List<LevelTile> _tiles = new();

    void Start()
    {
        btnOpen.onClick.AddListener(Open);
        btnClose.onClick.AddListener(() => panel.SetActive(false));
        tileTemplate.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    public void Open()
    {
        LevelCatalog catalog = LevelManager.Instance.Catalog;
        for (int i = 0; i < catalog.levels.Length; i++)
        {
            if (i >= _tiles.Count)
            {
                LevelTile tile = Instantiate(tileTemplate, content);
                tile.gameObject.SetActive(true);
                _tiles.Add(tile);
            }
            _tiles[i].Setup(catalog.levels[i], catalog.IsPlayable(i),
                i == LevelManager.Instance.CurrentLevelIndex, LevelCatalog.GetStars(i));
        }
        panel.SetActive(true);
    }
}

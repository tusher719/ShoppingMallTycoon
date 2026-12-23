// Assets/_Game/Scripts/Economy/EconomyManager.cs
using UnityEngine;
using System;

public class EconomyManager : MonoBehaviour
{
  public static EconomyManager Instance { get; private set; }

  [Header("Settings")]
  [SerializeField] private float startingCoins = 500f;
  [SerializeField] private int startingGems = 0;

  private const string KEY_GEMS = "save_gems";

  public float CurrentCoins { get; private set; }
  public int CurrentGems { get; private set; }

  public static event Action<float> OnMoneyChanged;
  public static event Action<float> OnMoneyAdded;
  public static event Action<int> OnGemsChanged;

  void Awake()
  {
    if (Instance == null) Instance = this;
    else { Destroy(gameObject); return; }
    CurrentGems = PlayerPrefs.GetInt(KEY_GEMS, startingGems);  // gems carry over between levels
  }

  void Start()
  {
    LevelData level = LevelManager.Instance != null ? LevelManager.Instance.Data : null;
    CurrentCoins = RunSave.Loaded != null ? RunSave.Loaded.coins : level != null ? level.startingCoins : startingCoins;
    OnMoneyChanged?.Invoke(CurrentCoins);
    OnGemsChanged?.Invoke(CurrentGems);
  }

  public void AddMoney(float amount)
  {
    if (amount <= 0f) return;
    CurrentCoins += amount;
    OnMoneyAdded?.Invoke(amount);
    OnMoneyChanged?.Invoke(CurrentCoins);
  }

  public bool SpendMoney(float amount)
  {
    if (CurrentCoins < amount) return false;
    CurrentCoins -= amount;
    OnMoneyChanged?.Invoke(CurrentCoins);
    return true;
  }

  public void AddGems(int amount)
  {
    if (amount <= 0) return;
    CurrentGems += amount;
    SaveGems();
    OnGemsChanged?.Invoke(CurrentGems);
  }

  public bool SpendGems(int amount)
  {
    if (CurrentGems < amount) return false;
    CurrentGems -= amount;
    SaveGems();
    OnGemsChanged?.Invoke(CurrentGems);
    return true;
  }

  private void SaveGems()
  {
    PlayerPrefs.SetInt(KEY_GEMS, CurrentGems);
    PlayerPrefs.Save();
  }
}

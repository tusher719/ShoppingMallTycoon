// Assets/_Game/Scripts/Audio/AudioManager.cs
using System.Collections.Generic;
using UnityEngine;

/// Plays sound effects by clip name, e.g. PlaySFX("sfx_coin"). Mute is saved in vol_sfx.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioSource source;

    private readonly Dictionary<string, AudioClip> _map = new();
    private readonly Dictionary<string, float> _lastPlayed = new();

    public bool Muted { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
        foreach (var c in clips) if (c != null) _map[c.name] = c;
        Muted = PlayerPrefs.GetFloat("vol_sfx", 1f) <= 0f;
    }

    void OnEnable()
    {
        ShopController.OnShopBuilt += OnBuilt;
        ShopController.OnShopUpgraded += OnUpgraded;
        GemManager.OnGemEarned += OnGem;
        LevelManager.OnLevelComplete += OnComplete;
    }

    void OnDisable()
    {
        ShopController.OnShopBuilt -= OnBuilt;
        ShopController.OnShopUpgraded -= OnUpgraded;
        GemManager.OnGemEarned -= OnGem;
        LevelManager.OnLevelComplete -= OnComplete;
    }

    private void OnBuilt(ShopController s) => PlaySFX("sfx_build");
    private void OnUpgraded(ShopController s) => PlaySFX("sfx_upgrade");
    private void OnGem(int amount) => PlaySFX("sfx_gem");
    private void OnComplete(int stars) => PlaySFX("sfx_win");

    public void PlaySFX(string key, float pitch = 1f, float volume = 1f)
    {
        if (Muted || !_map.TryGetValue(key, out var clip)) return;
        // Many customers can trigger the same sound at once; keep it from stacking up
        if (_lastPlayed.TryGetValue(key, out float t) && Time.unscaledTime - t < 0.05f) return;
        _lastPlayed[key] = Time.unscaledTime;
        source.pitch = pitch;
        source.PlayOneShot(clip, volume);
    }

    public void SetMuted(bool muted)
    {
        Muted = muted;
        PlayerPrefs.SetFloat("vol_sfx", muted ? 0f : 1f);
        PlayerPrefs.Save();
    }
}

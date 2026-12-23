// Assets/_Game/Scripts/Audio/AudioManager.cs
using System.Collections.Generic;
using UnityEngine;

/// Plays the music loop and sound effects by clip name, e.g. PlaySFX("sfx_coin"). Saved in vol_bgm and vol_sfx.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioSource music;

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

    void Start() { if (MusicOn) music.Play(); }

    public bool MusicOn
    {
        get => PlayerPrefs.GetFloat("vol_bgm", 1f) > 0f;
        set
        {
            PlayerPrefs.SetFloat("vol_bgm", value ? 1f : 0f);
            PlayerPrefs.Save();
            if (value) music.Play(); else music.Stop();
        }
    }

    // Rush hour sounds as busy as it looks
    private void OnRushStart(float duration) => music.pitch = 1.12f;
    private void OnRushEnd() => music.pitch = 1f;

    void OnEnable()
    {
        ShopController.OnShopBuilt += OnBuilt;
        ShopController.OnShopUpgraded += OnUpgraded;
        GemManager.OnGemEarned += OnGem;
        GateController.OnGateUpgraded += OnGate;
        LevelObjectiveManager.OnMissionClaimed += OnMission;
        LevelManager.OnLevelComplete += OnComplete;
        RushHourManager.OnRushStart += OnRushStart;
        RushHourManager.OnRushEnd += OnRushEnd;
    }

    void OnDisable()
    {
        ShopController.OnShopBuilt -= OnBuilt;
        ShopController.OnShopUpgraded -= OnUpgraded;
        GemManager.OnGemEarned -= OnGem;
        GateController.OnGateUpgraded -= OnGate;
        LevelObjectiveManager.OnMissionClaimed -= OnMission;
        LevelManager.OnLevelComplete -= OnComplete;
        RushHourManager.OnRushStart -= OnRushStart;
        RushHourManager.OnRushEnd -= OnRushEnd;
    }

    private void OnBuilt(ShopController s) { if (!RunSave.Restoring) { PlaySFX("sfx_build"); Haptics.Tap(25); } }
    // A milestone level gets the bigger fanfare
    private void OnUpgraded(ShopController s)
    {
        bool milestone = s.Level % ShopData.MILESTONE == 0;
        PlaySFX(milestone ? "sfx_rush" : "sfx_upgrade");
        Haptics.Tap(milestone ? 45 : 15);
    }
    private void OnGate() => PlaySFX("sfx_upgrade");
    private void OnMission() { PlaySFX("sfx_gem"); Haptics.Tap(25); }
    private void OnGem(int amount) => PlaySFX("sfx_gem");
    private void OnComplete(int stars) { PlaySFX("sfx_win"); Haptics.Tap(80); }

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

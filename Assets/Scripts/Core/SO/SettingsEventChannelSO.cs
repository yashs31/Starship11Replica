using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Settings Event Channel")]
public class SettingsEventChannelSO : ScriptableObject
{
    public event Action<bool> OnMusicChanged;
    public event Action<bool> OnSfxChanged;

    public bool MusicEnabled { get; private set; } = true;
    public bool SfxEnabled { get; private set; } = true;

    public void Initialize(bool musicEnabled, bool sfxEnabled)
    {
        MusicEnabled = musicEnabled;
        SfxEnabled = sfxEnabled;
        OnMusicChanged?.Invoke(musicEnabled);
        OnSfxChanged?.Invoke(sfxEnabled);
    }

    public void SetMusic(bool enabled)
    {
        MusicEnabled = enabled;
        OnMusicChanged?.Invoke(enabled);
    }

    public void SetSfx(bool enabled)
    {
        SfxEnabled = enabled;
        OnSfxChanged?.Invoke(enabled);
    }
}

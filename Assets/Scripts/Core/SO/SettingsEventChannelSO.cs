using System;
using UnityEngine;

public struct SettingsData
{
    public bool MusicEnabled;
    public bool SfxEnabled;
    public float Sensitivity;
}

[CreateAssetMenu(menuName = "Events/Settings Event Channel")]
public class SettingsEventChannelSO : ScriptableObject
{
    public event Action<bool> OnMusicChanged;
    public event Action<bool> OnSfxChanged;
    public event Action<float> OnSensitivityChanged;

    public bool MusicEnabled { get; private set; } = true;
    public bool SfxEnabled { get; private set; } = true;
    public float Sensitivity { get; private set; } = 1f;
    public void Initialize(SettingsData data)
    {
        MusicEnabled = data.MusicEnabled;
        SfxEnabled = data.SfxEnabled;
        Sensitivity = data.Sensitivity;

        OnMusicChanged?.Invoke(MusicEnabled);
        OnSfxChanged?.Invoke(SfxEnabled);
        OnSensitivityChanged?.Invoke(Sensitivity);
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
    public void SetSensitivity(float sensitivity)
    {
        Sensitivity = sensitivity;
        OnSensitivityChanged?.Invoke(sensitivity);
    }
}

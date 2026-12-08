using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/UI Event Channel")]
public class UIEventChannelSO : ScriptableObject
{
    public event Action OnTogglePauseRequested;
    public event Action<bool> OnPauseChanged;
    public event Action OnOpenSettingsRequested;
    public event Action OnCloseSettingsRequested;

    public void RequestTogglePause() => OnTogglePauseRequested?.Invoke();
    public void RaisePauseChanged(bool isPaused) => OnPauseChanged?.Invoke(isPaused);
    public void RequestOpenSettings() => OnOpenSettingsRequested?.Invoke();
    public void RequestCloseSettings() => OnCloseSettingsRequested?.Invoke();
}

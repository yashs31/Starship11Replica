using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Game Event Channel")]
public class GameEventChannelSO : ScriptableObject
{
    public event Action OnRestartRequested;
    public event Action<string> OnLoadLevelRequested;
    public event Action OnPlayerDied;

    public event Action OnNextLevelRequested;

    public void RequestRestart() => OnRestartRequested?.Invoke();
    public void RequestLoadLevel(string sceneName) => OnLoadLevelRequested?.Invoke(sceneName);
    public void RaisePlayerDied() => OnPlayerDied?.Invoke();

    public void RequestNextLevel() => OnNextLevelRequested?.Invoke();
}

using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Game Event Channel")]
public class GameEventChannelSO : ScriptableObject
{
    public event Action OnRestartRequested;
    public event Action<string, float> OnLoadLevelRequested;
    public event Action OnPlayerDied;
    public event Action OnLevelWon;
    public event Action OnNextLevelRequested;
    public int CurrentLevel { get; private set; }
    public event Action<int> OnLevelChanged;

    public void RequestRestart() => OnRestartRequested?.Invoke();
    public void RequestLoadLevel(string sceneName, float delay = 0f) => OnLoadLevelRequested?.Invoke(sceneName, delay);
    public void RaisePlayerDied() => OnPlayerDied?.Invoke();
    public void RaiseLevelWon() => OnLevelWon?.Invoke();
    public void RequestNextLevel() => OnNextLevelRequested?.Invoke();

    public void SetCurrentLevel(int levelIndex)
    {
        CurrentLevel = levelIndex;
        OnLevelChanged?.Invoke(levelIndex);
    }
}

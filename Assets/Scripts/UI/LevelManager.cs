using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO gameChannel;
    [SerializeField] private int levelIndex = 1;

    private void OnEnable()
    {
        gameChannel.OnNextLevelRequested += LoadNextLevel;
    }

    private void OnDisable()
    {
        gameChannel.OnNextLevelRequested -= LoadNextLevel;
    }

    private void LoadNextLevel()
    {
        string nextScene = $"Level{levelIndex + 1}";
        gameChannel.RequestLoadLevel(nextScene);
    }
}

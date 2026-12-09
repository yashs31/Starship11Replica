using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO gameChannel;
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private float nextLevelDelay = 1.5f;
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
        gameChannel.RequestLoadLevel(nextScene, nextLevelDelay);
    }
}

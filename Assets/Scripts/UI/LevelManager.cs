using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO gameChannel;
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private int maxLevel = 3;
    [SerializeField] private float nextLevelDelay = 1.5f;

    private void Awake()
    {
        gameChannel.SetCurrentLevel(levelIndex);
    }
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
        string nextScene;
        if(levelIndex >= maxLevel)
        {
            nextScene = "MainMenu";
        }
        else
        {
            nextScene = $"Level{levelIndex + 1}";
        }

        gameChannel.RequestLoadLevel(nextScene, nextLevelDelay);
    }
}

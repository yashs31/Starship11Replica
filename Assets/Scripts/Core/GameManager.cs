using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO gameChannel;
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
    private void OnEnable()
    {
        gameChannel.OnRestartRequested += RestartLevel;
        gameChannel.OnLoadLevelRequested += LoadLevel;
        gameChannel.OnPlayerDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        gameChannel.OnRestartRequested -= RestartLevel;
        gameChannel.OnLoadLevelRequested -= LoadLevel;
        gameChannel.OnPlayerDied -= HandlePlayerDied;
    }
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private void HandlePlayerDied()
    {
        // Trigger Game Over UI, or Invoke(nameof(RestartLevel), 1.5f);
        RestartLevel();
    }
}

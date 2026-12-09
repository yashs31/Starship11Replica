using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO gameChannel;
    [SerializeField] private float deathRestartDelay = 2f;
    public static GameManager Instance { get; private set; }
    private Coroutine transitionCoroutine;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
            int refreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
            Application.targetFrameRate = Mathf.Max(60, refreshRate);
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

    public void LoadLevel(string sceneName,float delay)
    {
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        if (delay <= 0f)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            transitionCoroutine = StartCoroutine(LoadLevelAfterDelay(sceneName, delay));
        }
    }
    private IEnumerator LoadLevelAfterDelay(string sceneName, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
    private IEnumerator RestartAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        RestartLevel();
    }
    private void HandlePlayerDied()
    {
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(RestartAfterDelay(deathRestartDelay));
    }
}

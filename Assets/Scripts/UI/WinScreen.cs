using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScreen : MonoBehaviour
{
    [Header("Channels")]
    [SerializeField] private GameEventChannelSO gameChannel;

    [Header("Buttons")]
    [SerializeField] private Button proceedButton;
    [SerializeField] private Button mainMenuButton;

    [Header("UI")]
    [SerializeField] private Canvas winCanvas;
    [SerializeField] private Animator animator; // Optional, matches PauseScreen

    [Header("Scene Settings")]
    [Tooltip("Leave empty to automatically load the next scene in Build Settings.")]
    [SerializeField] private string nextLevelSceneName;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        if (winCanvas != null)
            winCanvas.enabled = false;
    }

    private void OnEnable()
    {
        proceedButton.onClick.AddListener(OnProceedClicked);
        mainMenuButton.onClick.AddListener(OnMainMenuClicked);
    }

    private void OnDisable()
    {
        proceedButton.onClick.RemoveListener(OnProceedClicked);
        mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
    }

    public void Open()
    {
        if (winCanvas != null)
            winCanvas.enabled = true;

        if (animator != null)
            animator.SetTrigger(UniversalConstants.AnimationHashes.OpenAnimHash);

        Time.timeScale = 0f;
    }

    public void Close()
    {
        if (animator != null)
            animator.SetTrigger(UniversalConstants.AnimationHashes.CloseAnimHash);
        else if (winCanvas != null)
            winCanvas.enabled = false;
    }

    public void OnCloseAnimationComplete()
    {
        if (winCanvas != null)
            winCanvas.enabled = false;
    }

    private void OnProceedClicked()
    {
        string targetScene = nextLevelSceneName;

        // If no scene name is specified, get the next scene from Build Settings
        if (string.IsNullOrEmpty(targetScene))
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                string scenePath = SceneUtility.GetScenePathByBuildIndex(nextIndex);
                targetScene = Path.GetFileNameWithoutExtension(scenePath);
            }
            else
            {
                // Fallback to MainMenu if this was the last level
                targetScene = mainMenuSceneName;
            }
        }

        LoadScene(targetScene);
    }

    private void OnMainMenuClicked()
    {
        LoadScene(mainMenuSceneName);
    }

    private void LoadScene(string sceneName)
    {
        if (gameChannel != null)
        {
            // GameManager.LoadLevel resets Time.timeScale = 1f before loading
            gameChannel.RequestLoadLevel(sceneName);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}

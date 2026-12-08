using UnityEngine;
using UnityEngine.UI;
public class PauseScreen : MonoBehaviour
{
    [Header("Channels")]
    [SerializeField] private UIEventChannelSO uiChannel;
    [SerializeField] private GameEventChannelSO gameChannel;

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;

    [SerializeField] private Canvas pauseCanvas;
    [SerializeField] private Animator animator;

    private void Awake()
    {
        pauseCanvas.enabled = false;
    }
    private void OnEnable()
    {
        resumeButton.onClick.AddListener(OnResumeClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        mainMenuButton.onClick.AddListener(OnMainMenuClicked);
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveListener(OnResumeClicked);
        restartButton.onClick.RemoveListener(OnRestartClicked);
        settingsButton.onClick.RemoveListener(OnSettingsClicked);
        mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
    }

    private void Start()
    {
        
    }
    public void Open()
    {
        pauseCanvas.enabled = true;
        animator.SetTrigger(UniversalConstants.AnimationHashes.OpenAnimHash);
    }

    public void Close()
    {
        animator.SetTrigger(UniversalConstants.AnimationHashes.CloseAnimHash);
    }
    public void OnCloseAnimationComplete()
    {
        pauseCanvas.enabled = false;
    }
    private void OnResumeClicked()
    {
        uiChannel.RequestTogglePause();
    }

    private void OnSettingsClicked()
    {
        uiChannel.RequestOpenSettings();
    }

    private void OnMainMenuClicked()
    {
        // GameManager.LoadLevel resets Time.timeScale = 1f before loading
        gameChannel.RequestLoadLevel("MainMenu");
    }
    private void OnRestartClicked()
    {
        gameChannel.RequestLoadLevel(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}

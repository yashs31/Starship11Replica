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

    private void OnProceedClicked() => gameChannel.RequestNextLevel();
    private void OnMainMenuClicked() => gameChannel.RequestLoadLevel("MainMenu");
}

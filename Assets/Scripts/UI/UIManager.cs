using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Channels")]
    [SerializeField] private UIEventChannelSO uiChannel;
    [SerializeField] private GameEventChannelSO gameChannel;

    [Header("UI References")]
    [SerializeField] private PauseScreen pauseScreen;
    [SerializeField] private SettingsScreen settingsScreen;
    [SerializeField] private WinScreen winScreen;
    private bool isPaused;

    private void Awake()
    {

    }

    private void OnEnable()
    {
        if (uiChannel == null) return;

        uiChannel.OnTogglePauseRequested += TogglePause;
        uiChannel.OnOpenSettingsRequested += OpenSettings;
        uiChannel.OnCloseSettingsRequested += CloseSettings;
        gameChannel.OnLevelWon += OpenWinScreen;
    }

    private void OnDisable()
    {
        if (uiChannel == null) return;

        uiChannel.OnTogglePauseRequested -= TogglePause;
        uiChannel.OnOpenSettingsRequested -= OpenSettings;
        uiChannel.OnCloseSettingsRequested -= CloseSettings;
        gameChannel.OnLevelWon -= OpenWinScreen;
    }

    public void TogglePause()
    {
        SetPaused(!isPaused);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
        if(isPaused)
            pauseScreen.Open();
        else
            pauseScreen.Close();
        Time.timeScale = isPaused ? 0f : 1f;
        uiChannel?.RaisePauseChanged(isPaused);
    }

    public void OpenSettings()
    {
        if (settingsScreen != null)
            settingsScreen.Open();
    }

    public void CloseSettings()
    {
        if (settingsScreen != null)
            settingsScreen.Close();
    }
    private void OpenWinScreen()
    {
        if (winScreen != null)
            winScreen.Open();
    }
}

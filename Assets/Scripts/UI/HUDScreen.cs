using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HUDScreen : MonoBehaviour
{
    [Header("Channels")]
    [SerializeField] private UIEventChannelSO uiChannel;
    [SerializeField] private GameEventChannelSO gameChannel;

    [Header("Buttons")]
    [SerializeField] private Canvas hudCanvas;
    [SerializeField] private Button pauseButton;

    [Header("Display Texts")]
    [SerializeField] private TMP_Text levelText;
    private void OnEnable()
    {
        pauseButton.onClick.AddListener(OnPauseClicked);
        uiChannel.OnPauseChanged += HandlePauseChanged;
        gameChannel.OnLevelChanged += UpdateLevelText;
        if (gameChannel.CurrentLevel > 0)
            UpdateLevelText(gameChannel.CurrentLevel);
    }

    private void OnDisable()
    {
        pauseButton.onClick.RemoveListener(OnPauseClicked);
        uiChannel.OnPauseChanged -= HandlePauseChanged;
        gameChannel.OnLevelChanged -= UpdateLevelText;
    }
    private void HandlePauseChanged(bool isPaused)
    {
        hudCanvas.enabled = !isPaused;
    }
    private void OnPauseClicked()
    {
        uiChannel.RequestTogglePause();
    }
    private void UpdateLevelText(int level)
    {
        levelText.text = $"Level {level}";
    }
}

using UnityEngine;
using UnityEngine.UI;
public class HUDScreen : MonoBehaviour
{
    [Header("Channels")]
    [SerializeField] private UIEventChannelSO uiChannel;

    [Header("Buttons")]
    [SerializeField] private Canvas hudCanvas;
    [SerializeField] private Button pauseButton;
    private void OnEnable()
    {
        pauseButton.onClick.AddListener(OnPauseClicked);
        uiChannel.OnPauseChanged += HandlePauseChanged;
    }

    private void OnDisable()
    {
        pauseButton.onClick.RemoveListener(OnPauseClicked);
        uiChannel.OnPauseChanged -= HandlePauseChanged;
    }
    private void HandlePauseChanged(bool isPaused)
    {
        hudCanvas.enabled = !isPaused;
    }
    private void OnPauseClicked()
    {
        uiChannel.RequestTogglePause();
    }
}

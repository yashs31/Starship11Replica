using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private SettingsEventChannelSO settingsChannel;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button sfxButton;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TextMeshProUGUI sensiText;
    [SerializeField] private Color onColor = Color.white;
    [SerializeField] private Color offColor = Color.gray;

    [Header("UI & Animation")]
    [SerializeField] private Canvas settingsCanvas;
    [SerializeField] private Animator animator;
    private void Awake()
    {
        settingsCanvas.enabled = false;
        SettingsData data = new SettingsData
        {
            MusicEnabled = PlayerPrefs.GetInt(UniversalConstants.PlayerPrefsKeys.MusicKey, 1) == 1,
            SfxEnabled = PlayerPrefs.GetInt(UniversalConstants.PlayerPrefsKeys.SfxKey, 1) == 1,
            Sensitivity = PlayerPrefs.GetFloat(UniversalConstants.PlayerPrefsKeys.SensitivityKey, 1f)
        };
        settingsChannel.Initialize(data);
        UpdateButtonColor(musicButton, data.MusicEnabled);
        UpdateButtonColor(sfxButton, data.SfxEnabled);
        sensitivitySlider.SetValueWithoutNotify(data.Sensitivity);
        sensiText.SetText($"Sensitivity: {data.Sensitivity:F2}");
    }
    private void OnEnable()
    {
        musicButton.onClick.AddListener(ToggleMusic);
        sfxButton.onClick.AddListener(ToggleSfx);
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }

    private void OnDisable()
    {
        musicButton.onClick.RemoveListener(ToggleMusic);
        sfxButton.onClick.RemoveListener(ToggleSfx);
        sensitivitySlider.onValueChanged.RemoveListener(OnSensitivityChanged);
    }
    public void Open()
    {
        settingsCanvas.enabled = true;
        animator.SetTrigger(UniversalConstants.AnimationHashes.OpenAnimHash);
    }

    public void Close()
    {
        animator.SetTrigger(UniversalConstants.AnimationHashes.CloseAnimHash);
    }
    public void OnCloseAnimationComplete()
    {
        settingsCanvas.enabled = false;
    }
    private void ToggleMusic()
    {
        ApplySetting(UniversalConstants.PlayerPrefsKeys.MusicKey, !settingsChannel.MusicEnabled, musicButton, settingsChannel.SetMusic);
    }
    private void ToggleSfx()
    {
        ApplySetting(UniversalConstants.PlayerPrefsKeys.SfxKey, !settingsChannel.SfxEnabled, sfxButton, settingsChannel.SetSfx);
    }
    private void OnSensitivityChanged(float value)
    {
        settingsChannel.SetSensitivity(value);
        sensiText.SetText($"Sensitivity: {value:F2}");
        PlayerPrefs.SetFloat(UniversalConstants.PlayerPrefsKeys.SensitivityKey, value);
        PlayerPrefs.Save();
    }
    private void ApplySetting(string key, bool isOn, Button button, Action<bool> notifyChannel)
    {
        notifyChannel(isOn);
        UpdateButtonColor(button, isOn);
        PlayerPrefs.SetInt(key, isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    private void UpdateButtonColor(Button button, bool isOn)
    {
        button.image.color = isOn ? onColor : offColor;
    }
}

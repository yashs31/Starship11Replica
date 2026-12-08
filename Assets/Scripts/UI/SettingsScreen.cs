using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
    private const string MusicKey = "Settings_Music";
    private const string SfxKey = "Settings_SFX";

    private static readonly int OpenAnimHash = Animator.StringToHash("Entry");
    private static readonly int CloseAnimHash = Animator.StringToHash("Exit");

    [Header("Settings")]
    [SerializeField] private SettingsEventChannelSO settingsChannel;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button sfxButton;
    [SerializeField] private Color onColor = Color.white;
    [SerializeField] private Color offColor = Color.gray;

    [Header("UI & Animation")]
    [SerializeField] private GameObject settingsContainer;
    [SerializeField] private Animator animator;
    private void Awake()
    {
        bool musicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        bool sfxOn = PlayerPrefs.GetInt(SfxKey, 1) == 1;

        settingsChannel.Initialize(musicOn, sfxOn);
        UpdateButtonColor(musicButton, musicOn);
        UpdateButtonColor(sfxButton, sfxOn);
    }
    private void OnEnable()
    {
        musicButton.onClick.AddListener(ToggleMusic);
        sfxButton.onClick.AddListener(ToggleSfx);
    }

    private void OnDisable()
    {
        musicButton.onClick.RemoveListener(ToggleMusic);
        sfxButton.onClick.RemoveListener(ToggleSfx);
    }
    public void Open()
    {
        settingsContainer.SetActive(true);
        animator.SetTrigger(OpenAnimHash);
    }

    public void Close()
    {
        animator.SetTrigger(CloseAnimHash);
    }
    public void OnCloseAnimationComplete()
    {
        settingsContainer.SetActive(false);
    }
    private void ToggleMusic()
    {
        ApplySetting(MusicKey, !settingsChannel.MusicEnabled, musicButton, settingsChannel.SetMusic);
    }
    private void ToggleSfx()
    {
        ApplySetting(SfxKey, !settingsChannel.SfxEnabled, sfxButton, settingsChannel.SetSfx);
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

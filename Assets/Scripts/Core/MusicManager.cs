using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Channels")]
    [SerializeField] private SettingsEventChannelSO settingsChannel;

    [Header("Tracks")]
    [SerializeField] private AudioClip mainMenuTrack;
    [SerializeField] private AudioClip levelTrack;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Playback")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
    [SerializeField] private float fadeDuration = 0.5f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;

        if (settingsChannel != null)
            settingsChannel.OnMusicChanged += HandleMusicSettingChanged;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        if (settingsChannel != null)
            settingsChannel.OnMusicChanged -= HandleMusicSettingChanged;
    }

    private void Start()
    {
        bool musicEnabled;
        if (settingsChannel != null)
        {
            musicEnabled = settingsChannel.MusicEnabled;
        }
        else
        {
            musicEnabled = PlayerPrefs.GetInt(UniversalConstants.PlayerPrefsKeys.MusicKey, 1) == 1; 
        }

        HandleMusicSettingChanged(musicEnabled);
        PlayTrackForScene(SceneManager.GetActiveScene().name);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayTrackForScene(scene.name);
    }

    private void HandleMusicSettingChanged(bool isEnabled)
    {
        audioSource.mute = !isEnabled;
    }

    public void PlayTrackForScene(string sceneName)
    {
        AudioClip targetClip;
        if(sceneName == mainMenuSceneName)
        {
            targetClip = mainMenuTrack;
        }
        else
        {
            targetClip = levelTrack;
        }
        PlayTrack(targetClip);
    }

    public void PlayTrack(AudioClip clip)
    {
        if (clip == null) 
            return;
        if (audioSource.clip == clip && audioSource.isPlaying) 
            return;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        if (fadeDuration <= 0f || !audioSource.isPlaying)
        {
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.Play();
            return;
        }

        fadeCoroutine = StartCoroutine(CrossfadeToTrack(clip));
    }

    private IEnumerator CrossfadeToTrack(AudioClip nextClip)
    {
        float startVolume = audioSource.volume;
        float halfDuration = fadeDuration * 0.5f;

        for (float t = 0f; t < halfDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / halfDuration);
            yield return null;
        }

        audioSource.clip = nextClip;
        audioSource.Play();

        for (float t = 0f; t < halfDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, volume, t / halfDuration);
            yield return null;
        }

        audioSource.volume = volume;
        fadeCoroutine = null;
    }
}

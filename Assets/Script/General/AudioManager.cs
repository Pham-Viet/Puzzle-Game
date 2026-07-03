using UnityEngine;
using UnityEngine.UI;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [Header("=== Audio Sources ===")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [Header("=== UI Controls ===")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Toggle muteToggle;
    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private bool isMuted = false;
    private const string MUSIC_VOL_KEY = "MusicVolume";
    private const string SFX_VOL_KEY = "SFXVolume";
    private const string MUTE_KEY = "IsMuted";
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        LoadSettings();
        if (masterSlider != null)
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        if (muteToggle != null)
            muteToggle.onValueChanged.AddListener(SetMute);
    }
    public void SetMasterVolume(float value)
    {
        musicVolume = value;
        sfxVolume = value;
         if (!isMuted)
        {
            if (musicSource) musicSource.volume = musicVolume;
            if (sfxSource) sfxSource.volume = sfxVolume;
        }
        PlayerPrefs.SetFloat(MUSIC_VOL_KEY, musicVolume);
        PlayerPrefs.SetFloat(SFX_VOL_KEY, sfxVolume);
    }
    public void SetMute(bool mute)
    {
        isMuted = mute;
        PlayerPrefs.SetInt(MUTE_KEY, mute ? 1 : 0);
        if (mute)
        {
            if (musicSource) musicSource.volume = 0;
            if (sfxSource) sfxSource.volume = 0;
        }
        else
        {
            if (musicSource) musicSource.volume = musicVolume;
            if (sfxSource) sfxSource.volume = sfxVolume;
        }
    }
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource == null || clip == null) return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = isMuted ? 0 : musicVolume;
        musicSource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip, isMuted ? 0 : sfxVolume);
    }
    public void StopMusic()
    {
        if (musicSource) musicSource.Stop();
    }
    private void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SFX_VOL_KEY, 1f);
        isMuted = PlayerPrefs.GetInt(MUTE_KEY, 0) == 1;
        if (masterSlider != null)
            masterSlider.value = musicVolume;
        if (muteToggle != null)
            muteToggle.isOn = isMuted;
        if (musicSource) musicSource.volume = isMuted ? 0 : musicVolume;
        if (sfxSource) sfxSource.volume = isMuted ? 0 : sfxVolume;
    }
}
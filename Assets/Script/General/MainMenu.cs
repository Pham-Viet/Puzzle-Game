using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("=== Panels ===")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("=== Level Buttons ===")]
    [SerializeField] private Button[] levelButtons;

    [Header("=== Options UI ===")]
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Slider volumeSlider;

    private const string VOLUME_KEY = "MasterVolume";
    private const string FULLSCREEN_KEY = "Fullscreen";

    private void Start()
    {
        ShowMainPanel();
        LoadOptions();
        Invoke("UpdateLevelButtons", 0.3f);
    }

    public void UpdateLevelButtons()
    {
        if (LevelManager.Instance == null) return;
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool unlocked = LevelManager.Instance.IsLevelUnlocked(level);
            levelButtons[i].interactable = unlocked;
        }
    }

    public void OpenLevelSelect()
    {
        HideAllPanels();
        levelSelectPanel.SetActive(true);
        UpdateLevelButtons();
    }

    public void OpenOptions() { HideAllPanels(); optionsPanel.SetActive(true); }
    public void OpenTutorial() { HideAllPanels(); tutorialPanel.SetActive(true); }
    public void OpenCredits() { HideAllPanels(); creditsPanel.SetActive(true); }
    public void BackToMain()
    {
        HideAllPanels();
        mainPanel.SetActive(true);
    }

    private void ShowMainPanel()
    {
        HideAllPanels();
        mainPanel.SetActive(true);
    }

    private void HideAllPanels()
    {
        mainPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        optionsPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }
    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ResetProgress();
        }
        LoadOptions();
        UpdateLevelButtons();
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.ResetDifficultyProgress();
        }
    }
    #region Options
    private void LoadOptions()
    {
        bool fullscreen = PlayerPrefs.GetInt(FULLSCREEN_KEY, 1) == 1;
        float volume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);

        Screen.fullScreen = fullscreen;
        AudioListener.volume = volume;

        if (fullscreenToggle != null) fullscreenToggle.isOn = fullscreen;
        if (volumeSlider != null) volumeSlider.value = volume;
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt(FULLSCREEN_KEY, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VOLUME_KEY, value);
        PlayerPrefs.Save();
    }
    #endregion

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
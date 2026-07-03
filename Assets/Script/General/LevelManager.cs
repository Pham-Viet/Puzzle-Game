using UnityEngine;
public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;
    public static LevelManager Instance => instance;
    private const string HIGHEST_LEVEL_KEY = "HighestUnlockedLevel";
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            ResetProgress();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public bool IsLevelUnlocked(int level)
    {
        int highest = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);
        return level <= highest;
    }
    public void CompleteLevel(int level)
    {
        int highest = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);
        if (level >= highest)
        {
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, level + 1);
            PlayerPrefs.Save();
        }
    }
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(HIGHEST_LEVEL_KEY);
        PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, 1); 
        PlayerPrefs.Save();
    }
}
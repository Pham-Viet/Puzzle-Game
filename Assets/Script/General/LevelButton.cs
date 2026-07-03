using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int level;
    public Image[] stars;
    public Sprite emptyStar;
    public Sprite fullStar;

    private Button button;

    void Start()
    {
        button = GetComponent<Button>();

        if (LevelManager.Instance == null) return;

        bool unlocked = LevelManager.Instance.IsLevelUnlocked(level);
        button.interactable = unlocked;
    }
}
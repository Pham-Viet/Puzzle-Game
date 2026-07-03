using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("=== Cài đặt Puzzle ===")]
    [SerializeField][Range(2, 5)] private int size = 4;
    [SerializeField][Range(0, 0.1f)] private float gapThickness = 0.02f;

    [Header("=== Prefab & Parent ===")]
    [SerializeField] private Transform gameTransform;
    [SerializeField] private Transform piecePrefab;

    [Header("=== UI Panels ===")]
    [SerializeField] private GameObject victoryPanel;

    [Header("=== Difficulty UI (Victory Panel) ===")]
    [SerializeField] private Slider difficultySlider;
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Button downgradeButton;

    [Header("=== Scene Management ===")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string nextLevelSceneName = "Level2";

    [Header("=== Cấu hình Giới hạn Độ khó ===")]
    [SerializeField][Range(2, 5)] private int minDifficultySize = 2;

    [Header("=== Level System ===")]
    [SerializeField] private int levelIndex = 1;

    private List<Transform> pieces = new List<Transform>();
    private int emptyLocation;
    private bool shuffling = false;
    private int currentSize = 4;
    private int maxUnlockedSize = 4;
    private const string UNLOCKED_SIZE_KEY = "MaxUnlockedSize";
    private bool gameCompleted = false;

    private void OnVictory()
    {
        victoryPanel.SetActive(true);
        gameCompleted = true;
        if (currentSize >= maxUnlockedSize && currentSize < 5)
        {
            maxUnlockedSize = currentSize + 1;
            PlayerPrefs.SetInt(UNLOCKED_SIZE_KEY, maxUnlockedSize);
            PlayerPrefs.Save();
        }
        if (LevelManager.Instance != null)
            LevelManager.Instance.CompleteLevel(levelIndex);
        UpdateDifficultyUI();
    }
    void Start()
    {
        LoadProgress();
        currentSize = Mathf.Clamp(size, minDifficultySize, maxUnlockedSize);
        size = currentSize;
        UpdateDifficultyUI();
        CreateGamePieces(gapThickness);
        Shuffle();
        victoryPanel.SetActive(false);
    }
    private void LoadProgress()
    {
        maxUnlockedSize = PlayerPrefs.GetInt(UNLOCKED_SIZE_KEY, minDifficultySize);
        if (maxUnlockedSize < minDifficultySize)
            maxUnlockedSize = minDifficultySize;
    }

    public void UpdateDifficultyUI()
    {
        if (difficultySlider != null)
        {
            difficultySlider.minValue = minDifficultySize;
            difficultySlider.maxValue = maxUnlockedSize;
            difficultySlider.value = currentSize;
        }

        if (difficultyText != null)
            difficultyText.text = $"{currentSize} × {currentSize}";

        upgradeButton.interactable = currentSize < maxUnlockedSize && currentSize < 5;

        if (downgradeButton != null)
            downgradeButton.interactable = currentSize > minDifficultySize;
    }

    public void UpgradeDifficulty()
    {
        if (currentSize < maxUnlockedSize && currentSize < 5)
        {
            currentSize++;
            ChangeDifficulty(currentSize);
        }
    }

    public void DowngradeDifficulty()
    {
        if (currentSize > minDifficultySize)
        {
            currentSize--;
            ChangeDifficulty(currentSize);
        }
    }

    private void ChangeDifficulty(int newSize)
    {
        currentSize = Mathf.Clamp(newSize, minDifficultySize, 5);
        size = currentSize;
        victoryPanel.SetActive(false);
        gameCompleted = false;        // Reset trạng thái thắng
        NewGame();
        UpdateDifficultyUI();
    }

    private bool CheckCompletion()
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].name != i.ToString())
                return false;
        }
        return true;
    }

    public void RestartGame()
    {
        victoryPanel.SetActive(false);
        gameCompleted = false;
        NewGame();
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void NextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelSceneName))
            SceneManager.LoadScene(nextLevelSceneName);
    }

    public void NewGame()
    {
        CreateGamePieces(gapThickness);
        Shuffle();
    }

    private void CreateGamePieces(float gap)
    {
        pieces.Clear();
        foreach (Transform child in gameTransform)
            Destroy(child.gameObject);

        float width = 1f / size;
        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                Transform piece = Instantiate(piecePrefab, gameTransform);
                pieces.Add(piece);
                piece.localPosition = new Vector3(-1 + (2 * width * col) + width,
                                                  1 - (2 * width * row) - width, 0);
                piece.localScale = Vector3.one * (2 * width - gap);
                piece.name = $"{(row * size) + col}";

                if (row == size - 1 && col == size - 1)
                {
                    emptyLocation = pieces.Count - 1;
                    piece.gameObject.SetActive(false);
                }
                else
                {
                    SetupPieceUV(piece, row, col, width, gap);
                }
            }
        }
    }

    private void SetupPieceUV(Transform piece, int row, int col, float width, float gap)
    {
        Mesh mesh = piece.GetComponent<MeshFilter>()?.mesh;
        if (mesh == null) return;

        float g = gap / 2f;
        Vector2[] uv = new Vector2[4];
        uv[0] = new Vector2(col * width + g, 1 - (row + 1) * width + g);
        uv[1] = new Vector2((col + 1) * width - g, 1 - (row + 1) * width + g);
        uv[2] = new Vector2(col * width + g, 1 - row * width - g);
        uv[3] = new Vector2((col + 1) * width - g, 1 - row * width - g);
        mesh.uv = uv;
    }

    void Update()
    {
        if (shuffling || gameCompleted) return;  
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.W))
        {
            AutoWin();
            return;
        }
#endif
        if (!gameCompleted && CheckCompletion())
        {
            gameCompleted = true;
            OnVictory();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Transform clickedPiece = hit.transform;
                int index = pieces.IndexOf(clickedPiece);
                if (index != -1)
                {
                    if (SwapIfValid(index, -size, size)) return;
                    if (SwapIfValid(index, size, size)) return;
                    if (SwapIfValid(index, -1, 0)) return;
                    if (SwapIfValid(index, 1, size - 1)) return;
                }
            }
        }
    }

    private void AutoWin()
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i] != null)
            {
                int correctIndex = int.Parse(pieces[i].name);
                int row = correctIndex / size;
                int col = correctIndex % size;
                float width = 1f / size;
                Vector3 correctPos = new Vector3(-1 + (2 * width * col) + width,
                                               1 - (2 * width * row) - width, 0);
                pieces[i].localPosition = correctPos;
            }
        }
        emptyLocation = pieces.Count - 1;
        gameCompleted = true;
        OnVictory();
    }

    private bool SwapIfValid(int i, int offset, int colCheck)
    {
        if (i % size == colCheck) return false;
        if (i + offset == emptyLocation)
        {
            (pieces[i].localPosition, pieces[i + offset].localPosition) =
                (pieces[i + offset].localPosition, pieces[i].localPosition);
            (pieces[i], pieces[i + offset]) = (pieces[i + offset], pieces[i]);
            emptyLocation = i;
            return true;
        }
        return false;
    }

    private void Shuffle()
    {
        shuffling = true;
        int count = 0;
        int last = 0;
        int shuffleMoves = Mathf.Max(size * size * size, 20);

        while (count < shuffleMoves)
        {
            int rnd = Random.Range(0, size * size);
            if (rnd == last) continue;
            last = emptyLocation;

            if (SwapIfValid(rnd, -size, size) || SwapIfValid(rnd, size, size) ||
                SwapIfValid(rnd, -1, 0) || SwapIfValid(rnd, 1, size - 1))
            {
                count++;
            }
        }

        shuffling = false;
        if (CheckCompletion())
            Shuffle();
        else
            gameCompleted = false;
    }

    public void ResetDifficultyProgress()
    {
        maxUnlockedSize = minDifficultySize;
        currentSize = minDifficultySize;
        size = currentSize;
        gameCompleted = false;
        PlayerPrefs.DeleteKey(UNLOCKED_SIZE_KEY);
        PlayerPrefs.Save();
        UpdateDifficultyUI();
    }
}
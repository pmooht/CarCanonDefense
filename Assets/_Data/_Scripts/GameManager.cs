using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Current;

    [SerializeField] protected GameplayData gameplayData;
    [SerializeField] protected Contents contents;

    public Camera m_MainCamera;
    public GridManager gridManager;

    [Header("UI Panels")]
    [SerializeField] private GameObject winUI;
    [SerializeField] private GameObject loseUI;

    private int m_GameState = 0; // 0 = Playing, 1 = Win, 2 = Lose
    private bool m_GamePaused = false;

    void Awake()
    {
        Current = this;
    }

    void Start()
    {
        m_GamePaused = false;

        // Ẩn Win/Lose UI lúc đầu
        if (winUI != null)  winUI.SetActive(false);
        if (loseUI != null) loseUI.SetActive(false);

        // Load level prefab tương ứng với level đã chọn
        if (gameplayData != null && contents != null)
        {
            int levelIndex = Mathf.Clamp(gameplayData.LevelNumber, 0, contents.m_Levels.Length - 1);
            gameplayData.LevelNumber = levelIndex;
            Instantiate(contents.m_Levels[levelIndex].m_LevelPrefab);
            Debug.Log($"[GameManager] Loaded level {levelIndex + 1}");
        }

        // Tìm GridManager sau khi level prefab được spawn
        if (gridManager == null)
            gridManager = FindObjectOfType<GridManager>();
    }

    // ── Game State ───────────────────────────────────────────

    public bool IsGamePaused() => m_GamePaused;

    public void HandleWin()
    {
        if (m_GameState != 0) return;
        StartCoroutine(Co_HandleWin());
    }

    private IEnumerator Co_HandleWin()
    {
        m_GameState = 1;
        m_GamePaused = true;

        yield return new WaitForSecondsRealtime(1f);

        if (winUI != null) winUI.SetActive(true);
    }

    public void HandleLose()
    {
        if (m_GameState != 0) return;
        StartCoroutine(Co_HandleLose());
    }

    private IEnumerator Co_HandleLose()
    {
        m_GameState = 2;
        m_GamePaused = true;

        yield return new WaitForSecondsRealtime(1f);

        if (loseUI != null) loseUI.SetActive(true);
    }

    public void ResumeGame()
    {
        m_GamePaused = false;
        m_GameState = 0;
        if (winUI != null)  winUI.SetActive(false);
        if (loseUI != null) loseUI.SetActive(false);
    }

    // ── Buttons ──────────────────────────────────────────────

    public void BtnExit()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void BtnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BtnShuffle()
    {
        if (gridManager != null)
            gridManager.ReshuffleCars();
        else
            Debug.LogError("GridManager not found!");
    }

    public void BtnAddSlot()
    {
        if (gridManager != null && gridManager.CanAddSlot)
            gridManager.AddSlot();
    }

    /// <summary>Nút Continue ở WinUI — sang level tiếp theo</summary>
    public void Continue()
    {
        gameplayData.LevelNumber++;
        if (gameplayData.LevelNumber > contents.m_Levels.Length - 1)
            gameplayData.LevelNumber = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

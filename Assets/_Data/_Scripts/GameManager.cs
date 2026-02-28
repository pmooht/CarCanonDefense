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
    [SerializeField] private TMPro.TextMeshProUGUI levelNameText;
    [SerializeField] private TMPro.TextMeshProUGUI messageText;

    private int m_GameState = 0; // 0 = Playing, 1 = Win, 2 = Lose
    private bool m_GamePaused = false;

    void Awake()
    {
        Current = this;
    }

    void Start()
    {
        m_GamePaused = false;

        if (winUI != null)  winUI.SetActive(false);
        if (loseUI != null) loseUI.SetActive(false);

        if (gameplayData != null && contents != null)
        {
            int levelIndex = Mathf.Clamp(gameplayData.LevelNumber, 0, contents.m_Levels.Length - 1);
            gameplayData.LevelNumber = levelIndex;
            Instantiate(contents.m_Levels[levelIndex].m_LevelPrefab);

            if (levelNameText != null)
                levelNameText.text = $"Level {levelIndex + 1}";

            Debug.Log($"[GameManager] Loaded level {levelIndex + 1}");
        }

        if (gridManager == null)
            gridManager = FindObjectOfType<GridManager>();
    }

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

    public void Continue()
    {
        gameplayData.LevelNumber++;
        if (gameplayData.LevelNumber > contents.m_Levels.Length - 1)
            gameplayData.LevelNumber = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowMessage(string message, float duration = 1f)
    {
        if (messageText == null) return;
        StopCoroutine(nameof(Co_ShowMessage));
        StartCoroutine(Co_ShowMessage(message, duration));
    }

    private IEnumerator Co_ShowMessage(string message, float duration, float fadeDuration = 0.8f)
    {
        messageText.gameObject.SetActive(true);
        messageText.text = message;

        Color c = messageText.color;
        c.a = 1f;
        messageText.color = c;

        yield return new WaitForSecondsRealtime(duration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            messageText.color = c;
            yield return null;
        }

        c.a = 0f;
        messageText.color = c;
        messageText.gameObject.SetActive(false);

        c.a = 1f;
        messageText.color = c;
    }
}

// Assets/Scripts/Core/GameManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton game manager that owns the game state machine,
/// tracks deaths, and coordinates high-level flow.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ───────── Singleton ─────────
    public static GameManager Instance { get; private set; }

    // ───────── State ─────────
    /// <summary>Current game state.</summary>
    public GameState State { get; private set; } = GameState.Menu;

    [Header("Ad Frequency")]
    [SerializeField] private int deathsPerInterstitial = 5;

    private int deathCount;

    // ───────── Lifecycle ─────────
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

    private void OnEnable()
    {
        EventBus.OnGameStart += HandleGameStart;
        EventBus.OnGameOver  += HandleGameOver;
        EventBus.OnRestart   += HandleRestart;
    }

    private void OnDisable()
    {
        EventBus.OnGameStart -= HandleGameStart;
        EventBus.OnGameOver  -= HandleGameOver;
        EventBus.OnRestart   -= HandleRestart;
    }

    // ───────── Handlers ─────────

    /// <summary>Transition to Playing state.</summary>
    private void HandleGameStart()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    /// <summary>Transition to GameOver, persist high score, and check ad trigger.</summary>
    private void HandleGameOver()
    {
        State = GameState.GameOver;

        // Persist high score
        int currentScore = ScoreManager.Instance != null ? ScoreManager.Instance.DisplayScore : 0;
        int bestScore = PlayerPrefs.GetInt("HighScore", 0);
        if (currentScore > bestScore)
        {
            PlayerPrefs.SetInt("HighScore", currentScore);
            PlayerPrefs.Save();
        }

        // Death-count driven interstitial
        deathCount++;
        if (deathCount % deathsPerInterstitial == 0 && AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitial();
        }
    }

    /// <summary>Reload the game scene to reset all runtime state.</summary>
    private void HandleRestart()
    {
        State = GameState.Menu;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

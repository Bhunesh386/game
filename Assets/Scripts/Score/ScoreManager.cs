// Assets/Scripts/Score/ScoreManager.cs
using UnityEngine;

/// <summary>
/// Tracks the runner's survival time as the score.
/// Broadcasts updates at fixed intervals to avoid per-frame overhead.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    [SerializeField] private float broadcastInterval = 0.5f;

    private float currentScore;
    private float multiplier = 1f;
    private int highScore;
    private float broadcastTimer;

    /// <summary>Score floored to int for display.</summary>
    public int DisplayScore => Mathf.FloorToInt(currentScore);

    /// <summary>All-time high score from PlayerPrefs.</summary>
    public int HighScore => highScore;

    private void Awake()
    {
        Instance = this;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void OnEnable()
    {
        EventBus.OnGameStart += HandleGameStart;
        EventBus.OnGameOver  += HandleGameOver;
    }

    private void OnDisable()
    {
        EventBus.OnGameStart -= HandleGameStart;
        EventBus.OnGameOver  -= HandleGameOver;
    }

    private void HandleGameStart()
    {
        currentScore = 0f;
        multiplier = 1f;
        broadcastTimer = 0f;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void HandleGameOver()
    {
        // Final high score check
        if (DisplayScore > highScore)
        {
            highScore = DisplayScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        // Final broadcast
        EventBus.ScoreUpdate(currentScore);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        currentScore += Time.deltaTime * multiplier;

        broadcastTimer += Time.deltaTime;
        if (broadcastTimer >= broadcastInterval)
        {
            broadcastTimer = 0f;
            EventBus.ScoreUpdate(currentScore);
        }
    }

    /// <summary>Add bonus seconds to the score (e.g. from rewarded ad).</summary>
    public void AddBonus(float seconds)
    {
        currentScore += seconds;
        EventBus.ScoreUpdate(currentScore);
    }
}

// Assets/Scripts/UI/UIManager.cs
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the three main UI panels (MainMenu, HUD, GameOver)
/// and listens to EventBus to keep UI in sync with game state.
/// </summary>
public class UIManager : MonoBehaviour
{
    // ───────── Panel References ─────────
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject gameOverPanel;

    // ───────── Main Menu ─────────
    [Header("Main Menu")]
    [SerializeField] private Text highScoreText;
    [SerializeField] private Button playButton;

    // ───────── HUD ─────────
    [Header("HUD")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Image[] chargeIcons;

    // ───────── Game Over ─────────
    [Header("Game Over")]
    [SerializeField] private Text finalScoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button continueButton;

    // ───────── Lifecycle ─────────

    private void Awake()
    {
        // Wire buttons
        if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
        if (retryButton != null) retryButton.onClick.AddListener(OnRetryClicked);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);
    }

    private void OnEnable()
    {
        EventBus.OnGameStart          += HandleGameStart;
        EventBus.OnGameOver           += HandleGameOver;
        EventBus.OnScoreUpdated       += HandleScoreUpdated;
        EventBus.OnObstacleChargeBurned += HandleChargeBurned;
    }

    private void OnDisable()
    {
        EventBus.OnGameStart          -= HandleGameStart;
        EventBus.OnGameOver           -= HandleGameOver;
        EventBus.OnScoreUpdated       -= HandleScoreUpdated;
        EventBus.OnObstacleChargeBurned -= HandleChargeBurned;
    }

    private void Start()
    {
        ShowMainMenu();
    }

    // ───────── Panel Switching ─────────

    /// <summary>Show only the main menu panel.</summary>
    private void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        hudPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        int best = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
            highScoreText.text = "BEST: " + best;
    }

    private void HandleGameStart()
    {
        mainMenuPanel.SetActive(false);
        hudPanel.SetActive(true);
        gameOverPanel.SetActive(false);

        if (scoreText != null)
            scoreText.text = "0";

        // Reset charge icons to full
        UpdateChargeIcons(chargeIcons != null ? chargeIcons.Length : 3);
    }

    private void HandleGameOver()
    {
        hudPanel.SetActive(false);
        gameOverPanel.SetActive(true);

        int score = ScoreManager.Instance != null ? ScoreManager.Instance.DisplayScore : 0;
        int best  = ScoreManager.Instance != null ? ScoreManager.Instance.HighScore : 0;

        if (finalScoreText != null)
            finalScoreText.text = "RUNNER SURVIVED: " + score + "s";
        if (bestScoreText != null)
            bestScoreText.text = "YOUR BEST: " + best + "s";
    }

    // ───────── Live Updates ─────────

    private void HandleScoreUpdated(float score)
    {
        if (scoreText != null)
            scoreText.text = Mathf.FloorToInt(score).ToString();
    }

    private void HandleChargeBurned(int remaining)
    {
        UpdateChargeIcons(remaining);
    }

    /// <summary>Update charge icon fill amounts based on ObstacleSpawner progress.</summary>
    private void UpdateChargeIcons(int remaining)
    {
        if (chargeIcons == null) return;

        for (int i = 0; i < chargeIcons.Length; i++)
        {
            if (chargeIcons[i] == null) continue;

            if (ObstacleSpawner.Instance != null && i < ObstacleSpawner.Instance.ChargeRechargeProgress.Length)
            {
                chargeIcons[i].fillAmount = ObstacleSpawner.Instance.ChargeRechargeProgress[i];
            }
            else
            {
                chargeIcons[i].fillAmount = i < remaining ? 1f : 0f;
            }
        }
    }

    private void LateUpdate()
    {
        // Continuously update charge icon fill for smooth recharge animation
        if (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
        {
            if (chargeIcons != null && ObstacleSpawner.Instance != null)
            {
                for (int i = 0; i < chargeIcons.Length; i++)
                {
                    if (chargeIcons[i] != null && i < ObstacleSpawner.Instance.ChargeRechargeProgress.Length)
                    {
                        chargeIcons[i].fillAmount = ObstacleSpawner.Instance.ChargeRechargeProgress[i];
                    }
                }
            }
        }
    }

    // ───────── Button Handlers ─────────

    /// <summary>Play button pressed — start the game.</summary>
    private void OnPlayClicked()
    {
        EventBus.GameStart();
    }

    /// <summary>Retry button pressed — restart the game.</summary>
    private void OnRetryClicked()
    {
        EventBus.Restart();
    }

    /// <summary>Continue button — show rewarded ad, then add bonus + restart.</summary>
    private void OnContinueClicked()
    {
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowRewarded(() =>
            {
                // Grant 5 bonus seconds
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.AddBonus(5f);

                EventBus.Restart();
            });
        }
        else
        {
            EventBus.Restart();
        }
    }
}

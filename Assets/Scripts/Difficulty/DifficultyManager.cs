// Assets/Scripts/Difficulty/DifficultyManager.cs
using UnityEngine;

/// <summary>
/// Scales speed, AI re-eval interval, and auto-spawn rate over time.
/// Also auto-spawns obstacles in random lanes to maintain pressure.
/// </summary>
public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private RunnerController runner;
    [SerializeField] private RunnerAI runnerAI;

    [Header("Speed Curve")]
    [SerializeField] private float speedT0 = 5f;
    [SerializeField] private float speedT1 = 8f;
    [SerializeField] private float speedT2 = 14f;
    [SerializeField] private float speedT3 = 19f;
    [SerializeField] private float speedT4 = 22f;

    [Header("AI Re-eval Intervals")]
    [SerializeField] private float aiIntervalT0 = 0.5f;
    [SerializeField] private float aiIntervalT1 = 0.3f;
    [SerializeField] private float aiIntervalT2 = 0.15f;
    [SerializeField] private float aiIntervalT3 = 0.1f;

    [Header("Auto-Spawn Intervals")]
    [SerializeField] private float spawnIntervalT0 = 2.0f;
    [SerializeField] private float spawnIntervalT1 = 1.2f;
    [SerializeField] private float spawnIntervalT2 = 0.8f;
    [SerializeField] private float spawnIntervalT3 = 0.6f;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnAheadDistance = 20f;
    [SerializeField] private float laneWidth = 2.5f;

    /// <summary>Normalized difficulty 0 (start) → 1 (max).</summary>
    public float NormalizedDifficulty { get; private set; }

    private float gameTime;
    private float autoSpawnTimer;
    private float currentSpawnInterval;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        EventBus.OnGameStart += HandleGameStart;
    }

    private void OnDisable()
    {
        EventBus.OnGameStart -= HandleGameStart;
    }

    private void HandleGameStart()
    {
        gameTime = 0f;
        autoSpawnTimer = 0f;

        if (runner == null)
            runner = RunnerController.Instance;
        if (runnerAI == null)
            runnerAI = FindObjectOfType<RunnerAI>();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        gameTime += Time.deltaTime;
        NormalizedDifficulty = Mathf.Clamp01(gameTime / 40f);

        ApplyDifficulty();
        HandleAutoSpawn();
    }

    // ───────── Difficulty Application ─────────

    private void ApplyDifficulty()
    {
        // ── Speed ──
        float speed;
        float aiInterval;

        if (gameTime < 10f)
        {
            float t = gameTime / 10f;
            speed = Mathf.Lerp(speedT0, speedT1, t);
            aiInterval = Mathf.Lerp(aiIntervalT0, aiIntervalT1, t);
            currentSpawnInterval = Mathf.Lerp(spawnIntervalT0, spawnIntervalT1, t);
        }
        else if (gameTime < 25f)
        {
            float t = (gameTime - 10f) / 15f;
            speed = Mathf.Lerp(speedT1, speedT2, t);
            aiInterval = Mathf.Lerp(aiIntervalT1, aiIntervalT2, t);
            currentSpawnInterval = Mathf.Lerp(spawnIntervalT1, spawnIntervalT2, t);
        }
        else if (gameTime < 40f)
        {
            float t = (gameTime - 25f) / 15f;
            speed = Mathf.Lerp(speedT2, speedT3, t);
            aiInterval = Mathf.Lerp(aiIntervalT2, aiIntervalT3, t);
            currentSpawnInterval = Mathf.Lerp(spawnIntervalT2, spawnIntervalT3, t);
        }
        else
        {
            float t = Mathf.Clamp01((gameTime - 40f) / 20f);
            speed = Mathf.Lerp(speedT3, speedT4, t);
            aiInterval = aiIntervalT3;
            currentSpawnInterval = spawnIntervalT3;
        }

        if (runner != null) runner.speed = speed;
        if (runnerAI != null) runnerAI.evaluationInterval = aiInterval;
    }

    // ───────── Auto-Spawn ─────────

    private void HandleAutoSpawn()
    {
        autoSpawnTimer += Time.deltaTime;
        if (autoSpawnTimer < currentSpawnInterval)
            return;

        autoSpawnTimer = 0f;

        if (ObstaclePool.Instance == null) return;

        // Random lane
        int lane = Random.Range(-1, 2); // -1, 0, or 1

        // Random type (mostly static)
        ObstacleType type = Random.value < 0.7f ? ObstacleType.Static : ObstacleType.Moving;

        ObstacleBase obs = ObstaclePool.Instance.GetObstacle(type);
        if (obs == null) return;

        float spawnZ = runner != null ? runner.transform.position.z + spawnAheadDistance : spawnAheadDistance;
        obs.transform.position = new Vector3(lane * laneWidth, 0f, spawnZ);
        obs.transform.rotation = Quaternion.identity;
    }
}

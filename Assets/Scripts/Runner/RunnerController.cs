// Assets/Scripts/Runner/RunnerController.cs
using UnityEngine;

/// <summary>
/// Controls the runner's forward movement and lane-switching.
/// Speed and lane targets are driven externally by RunnerAI and DifficultyManager.
/// </summary>
[RequireComponent(typeof(Collider))]
public class RunnerController : MonoBehaviour
{
    // ───────── Singleton-style reference (one runner in scene) ─────────
    public static RunnerController Instance { get; private set; }

    [Header("Movement")]
    [SerializeField] private float startSpeed = 5f;
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private float laneSwitchSmoothing = 10f;
    [SerializeField] private float speedIncreaseRate = 0.02f;
    [SerializeField] private float maxSpeed = 22f;

    /// <summary>Current forward speed (writable by DifficultyManager).</summary>
    [HideInInspector] public float speed;

    private int currentLane;   // -1, 0, 1
    private int targetLane;

    // ───────── Lifecycle ─────────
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
        speed = startSpeed;
        currentLane = 0;
        targetLane = 0;
        transform.position = Vector3.zero;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        // Forward movement
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);

        // Passive speed increase
        if (speed < maxSpeed)
        {
            speed += speedIncreaseRate * Time.deltaTime;
            if (speed > maxSpeed) speed = maxSpeed;
        }

        // Lateral lane lerp
        float targetX = targetLane * laneWidth;
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, targetX, laneSwitchSmoothing * Time.deltaTime);
        transform.position = pos;

        currentLane = targetLane;
    }

    // ───────── Public API ─────────

    /// <summary>Set the target lane (-1, 0, or 1). Called by RunnerAI.</summary>
    public void SetTargetLane(int lane)
    {
        targetLane = Mathf.Clamp(lane, -1, 1);
    }

    /// <summary>Get runner's current lane.</summary>
    public int GetCurrentLane() => currentLane;

    // ───────── Collision ─────────

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            EventBus.GameOver();
        }
    }
}

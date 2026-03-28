// Assets/Scripts/Input/TouchInputHandler.cs
using UnityEngine;

/// <summary>
/// Handles mobile touch input (tap / hold) and editor keyboard fallback.
/// Routes spawn requests directly to ObstacleSpawner (latency-sensitive path).
/// </summary>
public class TouchInputHandler : MonoBehaviour
{
    [Header("Hold Detection")]
    [SerializeField] private float holdThreshold = 0.4f;

    // Per-finger tracking (up to 2 simultaneous touches)
    private float[] touchStartTimes = new float[10];
    private bool[] touchHandled = new bool[10];

    // Editor keyboard hold tracking
    private float keyQHoldTime;
    private float keyEHoldTime;
    private bool keyQHandled;
    private bool keyEHandled;

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        HandleTouchInput();
        HandleKeyboardFallback();
    }

    // ───────── Touch Input (Android) ─────────

    private void HandleTouchInput()
    {
        for (int i = 0; i < UnityEngine.Input.touchCount; i++)
        {
            Touch touch = UnityEngine.Input.GetTouch(i);
            int id = touch.fingerId;
            if (id >= touchStartTimes.Length) continue;

            bool isLeftSide = touch.position.x < Screen.width * 0.5f;
            int lane = isLeftSide ? -1 : 1;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStartTimes[id] = Time.time;
                    touchHandled[id] = false;
                    break;

                case TouchPhase.Stationary:
                case TouchPhase.Moved:
                    // Check for hold
                    if (!touchHandled[id] && (Time.time - touchStartTimes[id]) >= holdThreshold)
                    {
                        touchHandled[id] = true;
                        SpawnObstacle(lane, ObstacleType.Moving);
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (!touchHandled[id])
                    {
                        // Quick tap — static obstacle
                        SpawnObstacle(lane, ObstacleType.Static);
                    }
                    touchHandled[id] = false;
                    break;
            }
        }
    }

    // ───────── Keyboard Fallback (Editor) ─────────

    private void HandleKeyboardFallback()
    {
        // A = left tap
        if (UnityEngine.Input.GetKeyDown(KeyCode.A))
            SpawnObstacle(-1, ObstacleType.Static);

        // D = right tap
        if (UnityEngine.Input.GetKeyDown(KeyCode.D))
            SpawnObstacle(1, ObstacleType.Static);

        // Q = left hold
        if (UnityEngine.Input.GetKey(KeyCode.Q))
        {
            keyQHoldTime += Time.deltaTime;
            if (!keyQHandled && keyQHoldTime >= holdThreshold)
            {
                keyQHandled = true;
                SpawnObstacle(-1, ObstacleType.Moving);
            }
        }
        if (UnityEngine.Input.GetKeyUp(KeyCode.Q))
        {
            keyQHoldTime = 0f;
            keyQHandled = false;
        }

        // E = right hold
        if (UnityEngine.Input.GetKey(KeyCode.E))
        {
            keyEHoldTime += Time.deltaTime;
            if (!keyEHandled && keyEHoldTime >= holdThreshold)
            {
                keyEHandled = true;
                SpawnObstacle(1, ObstacleType.Moving);
            }
        }
        if (UnityEngine.Input.GetKeyUp(KeyCode.E))
        {
            keyEHoldTime = 0f;
            keyEHandled = false;
        }
    }

    // ───────── Spawn Helper ─────────

    /// <summary>Forward spawn request to ObstacleSpawner.</summary>
    private void SpawnObstacle(int lane, ObstacleType type)
    {
        if (ObstacleSpawner.Instance != null)
        {
            ObstacleSpawner.Instance.TrySpawnObstacle(lane, type);
        }
    }
}

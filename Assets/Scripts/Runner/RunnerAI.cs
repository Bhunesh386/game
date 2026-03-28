// Assets/Scripts/Runner/RunnerAI.cs
using UnityEngine;

/// <summary>
/// Threat-avoidance AI that scans lanes ahead of the runner and chooses the safest one.
/// Re-evaluation frequency scales with difficulty via DifficultyManager.
/// </summary>
public class RunnerAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RunnerController runner;

    [Header("Detection")]
    [SerializeField] private float scanDistance = 15f;
    [SerializeField] private float scanRadius = 1f;
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Lane Scoring")]
    [SerializeField] private float occupiedPenalty = -100f;
    [SerializeField] private float emptyBonus = 10f;
    [SerializeField] private float inertiaBonusValue = 5f;

    [Header("Timing")]
    [SerializeField] private float telegraphDelay = 0.2f;

    /// <summary>Current re-evaluation interval (set by DifficultyManager).</summary>
    [HideInInspector] public float evaluationInterval = 0.5f;

    private float evaluationTimer;
    private int pendingLane;
    private bool isTelegraphing;
    private float telegraphTimer;

    private Animator animator;

    private void Awake()
    {
        if (runner == null)
            runner = GetComponent<RunnerController>();

        animator = GetComponent<Animator>();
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
        evaluationTimer = 0f;
        isTelegraphing = false;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        // Telegraph countdown
        if (isTelegraphing)
        {
            telegraphTimer -= Time.deltaTime;
            if (telegraphTimer <= 0f)
            {
                runner.SetTargetLane(pendingLane);
                isTelegraphing = false;
            }
            return; // don't re-evaluate during telegraph
        }

        // Periodic evaluation
        evaluationTimer -= Time.deltaTime;
        if (evaluationTimer <= 0f)
        {
            evaluationTimer = evaluationInterval;
            EvaluateLanes();
        }
    }

    // ───────── Core AI ─────────

    /// <summary>
    /// Scan each lane, score them, and pick the safest one.
    /// </summary>
    private void EvaluateLanes()
    {
        int bestLane = 0;
        float bestScore = float.MinValue;
        float bestObstacleDistance = 0f;

        for (int lane = -1; lane <= 1; lane++)
        {
            float laneX = lane * laneWidth;

            Vector3 origin = new Vector3(laneX, transform.position.y, transform.position.z);
            Vector3 direction = Vector3.forward;

            float score = emptyBonus;
            float closestObstacle = scanDistance;

            // SphereCast to detect obstacles ahead in this lane
            RaycastHit[] hits = Physics.SphereCastAll(origin, scanRadius, direction, scanDistance, obstacleLayer);

            if (hits.Length > 0)
            {
                score = occupiedPenalty;

                // Track closest obstacle for "all blocked" fallback
                for (int i = 0; i < hits.Length; i++)
                {
                    float dist = hits[i].distance;
                    if (dist < closestObstacle)
                        closestObstacle = dist;
                }
            }

            // Inertia bonus — prefer staying in current lane
            if (lane == runner.GetCurrentLane())
            {
                score += inertiaBonusValue;
            }

            // Pick best lane (highest score, or on tie pick furthest obstacle)
            if (score > bestScore || (Mathf.Approximately(score, bestScore) && closestObstacle > bestObstacleDistance))
            {
                bestScore = score;
                bestLane = lane;
                bestObstacleDistance = closestObstacle;
            }
        }

        // If best lane is already the current lane, no switch needed
        if (bestLane == runner.GetCurrentLane())
            return;

        // Telegraph: announce intent then actually switch after delay
        pendingLane = bestLane;
        isTelegraphing = true;
        telegraphTimer = telegraphDelay;

        if (animator != null)
        {
            animator.SetTrigger("PrepareSwitching");
        }
    }
}

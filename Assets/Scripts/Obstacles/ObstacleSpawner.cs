// Assets/Scripts/Obstacles/ObstacleSpawner.cs
using UnityEngine;

/// <summary>
/// Handles player-driven obstacle placement with a charge system.
/// Touch input is forwarded by TouchInputHandler.
/// </summary>
public class ObstacleSpawner : MonoBehaviour
{
    public static ObstacleSpawner Instance { get; private set; }

    [Header("Charge System")]
    [SerializeField] private int maxCharges = 3;
    [SerializeField] private float rechargeTime = 3.5f;

    [Header("Spawn Offset")]
    [SerializeField] private float spawnAheadDistance = 18f;
    [SerializeField] private float laneWidth = 2.5f;

    private int currentCharges;
    private float[] chargeTimers;

    /// <summary>Per-charge recharge progress (0–1), readable by UI.</summary>
    public float[] ChargeRechargeProgress { get; private set; }

    private void Awake()
    {
        Instance = this;
        currentCharges = maxCharges;
        chargeTimers = new float[maxCharges];
        ChargeRechargeProgress = new float[maxCharges];

        for (int i = 0; i < maxCharges; i++)
            ChargeRechargeProgress[i] = 1f;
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
        currentCharges = maxCharges;
        for (int i = 0; i < maxCharges; i++)
        {
            chargeTimers[i] = 0f;
            ChargeRechargeProgress[i] = 1f;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        // Recharge logic
        for (int i = 0; i < maxCharges; i++)
        {
            if (ChargeRechargeProgress[i] < 1f)
            {
                chargeTimers[i] += Time.deltaTime;
                ChargeRechargeProgress[i] = Mathf.Clamp01(chargeTimers[i] / rechargeTime);

                if (ChargeRechargeProgress[i] >= 1f)
                {
                    currentCharges++;
                }
            }
        }
    }

    /// <summary>
    /// Attempt to spawn an obstacle in the given lane.
    /// </summary>
    /// <param name="lane">-1 (left) or 1 (right).</param>
    /// <param name="type">Static or Moving.</param>
    /// <returns>True if spawned; false if no charges.</returns>
    public bool TrySpawnObstacle(int lane, ObstacleType type)
    {
        if (currentCharges <= 0)
        {
            // No charge — play feedback
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayNoCharge();
            Handheld.Vibrate();
            return false;
        }

        ObstacleBase obs = ObstaclePool.Instance.GetObstacle(type);
        if (obs == null) return false;

        // Position obstacle ahead of runner in the specified lane
        RunnerController runner = RunnerController.Instance;
        float spawnZ = runner != null ? runner.transform.position.z + spawnAheadDistance : spawnAheadDistance;
        float spawnX = lane * laneWidth;

        obs.transform.position = new Vector3(spawnX, 0f, spawnZ);
        obs.transform.rotation = Quaternion.identity;

        // Deduct charge
        currentCharges--;
        int chargeIndex = FindRechargeSlot();
        if (chargeIndex >= 0)
        {
            chargeTimers[chargeIndex] = 0f;
            ChargeRechargeProgress[chargeIndex] = 0f;
        }

        // Play tap SFX + haptic
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTap();
        Handheld.Vibrate();

        EventBus.ChargeBurned(currentCharges);
        return true;
    }

    /// <summary>Find the first fully-charged slot to start recharging.</summary>
    private int FindRechargeSlot()
    {
        for (int i = 0; i < maxCharges; i++)
        {
            if (ChargeRechargeProgress[i] >= 1f)
                return i;
        }
        return -1;
    }
}

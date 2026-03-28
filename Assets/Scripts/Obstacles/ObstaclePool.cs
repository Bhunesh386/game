// Assets/Scripts/Obstacles/ObstaclePool.cs
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Enum to differentiate obstacle types in the pool.
/// </summary>
public enum ObstacleType
{
    Static,
    Moving
}

/// <summary>
/// Singleton object pool for obstacles. Pre-warms on Awake.
/// Never calls Instantiate or Destroy after initialization.
/// </summary>
public class ObstaclePool : MonoBehaviour
{
    public static ObstaclePool Instance { get; private set; }

    [Header("Pool Settings")]
    [SerializeField] private int poolSize = 30;
    [SerializeField] private float staticRatio = 0.7f;

    [Header("Prefabs")]
    [SerializeField] private ObstacleBase staticPrefab;
    [SerializeField] private ObstacleBase movingPrefab;

    private Queue<ObstacleBase> staticPool = new Queue<ObstacleBase>();
    private Queue<ObstacleBase> movingPool = new Queue<ObstacleBase>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        WarmPool();
    }

    /// <summary>Pre-instantiate all pool objects and deactivate them.</summary>
    private void WarmPool()
    {
        int staticCount = Mathf.RoundToInt(poolSize * staticRatio);
        int movingCount = poolSize - staticCount;

        for (int i = 0; i < staticCount; i++)
        {
            ObstacleBase obj = Instantiate(staticPrefab, transform);
            obj.gameObject.SetActive(false);
            staticPool.Enqueue(obj);
        }

        for (int i = 0; i < movingCount; i++)
        {
            ObstacleBase obj = Instantiate(movingPrefab, transform);
            obj.gameObject.SetActive(false);
            movingPool.Enqueue(obj);
        }
    }

    /// <summary>
    /// Get an inactive obstacle from the pool. Returns null if pool is exhausted.
    /// </summary>
    public ObstacleBase GetObstacle(ObstacleType type)
    {
        Queue<ObstacleBase> pool = type == ObstacleType.Static ? staticPool : movingPool;

        if (pool.Count == 0)
        {
            Debug.LogWarning($"[ObstaclePool] No available {type} obstacles in pool.");
            return null;
        }

        ObstacleBase obs = pool.Dequeue();
        obs.gameObject.SetActive(true);
        obs.OnSpawn();
        return obs;
    }

    /// <summary>
    /// Return an obstacle to the pool and deactivate it.
    /// </summary>
    public void ReturnObstacle(ObstacleBase obs)
    {
        obs.OnDespawn();
        obs.gameObject.SetActive(false);

        if (obs is MovingObstacle)
            movingPool.Enqueue(obs);
        else
            staticPool.Enqueue(obs);
    }
}

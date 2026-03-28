// Assets/Scripts/Obstacles/ObstacleBase.cs
using UnityEngine;

/// <summary>
/// Base class for all obstacle types. Handles auto-despawn and near-miss detection.
/// </summary>
public class ObstacleBase : MonoBehaviour
{
    [Header("Near Miss")]
    [SerializeField] private float nearMissThreshold = 1.5f;

    private bool nearMissFired;

    /// <summary>Called by the pool when this obstacle is activated.</summary>
    public virtual void OnSpawn()
    {
        nearMissFired = false;
    }

    /// <summary>Called by the pool when this obstacle is deactivated.</summary>
    public virtual void OnDespawn() { }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        // Runner reference
        RunnerController runner = RunnerController.Instance;
        if (runner == null) return;

        // Auto-despawn when behind runner
        if (transform.position.z < runner.transform.position.z - 10f)
        {
            ObstaclePool.Instance.ReturnObstacle(this);
            return;
        }

        // Near-miss detection
        if (!nearMissFired)
        {
            float dist = Vector3.Distance(transform.position, runner.transform.position);
            bool isPastRunner = transform.position.z < runner.transform.position.z;

            if (dist < nearMissThreshold && isPastRunner)
            {
                nearMissFired = true;
                EventBus.NearMiss();
            }
        }
    }
}

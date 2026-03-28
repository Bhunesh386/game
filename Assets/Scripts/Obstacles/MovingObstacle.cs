// Assets/Scripts/Obstacles/MovingObstacle.cs
using UnityEngine;

/// <summary>
/// Moving obstacle — oscillates left/right between adjacent lanes using Mathf.Sin.
/// Period defaults to 2 seconds.
/// </summary>
public class MovingObstacle : ObstacleBase
{
    [Header("Oscillation")]
    [SerializeField] private float oscillateAmplitude = 2.5f;
    [SerializeField] private float oscillatePeriod = 2f;

    private float spawnX;
    private float oscillateTimer;

    public override void OnSpawn()
    {
        base.OnSpawn();
        spawnX = transform.position.x;
        oscillateTimer = 0f;
    }

    private void LateUpdate()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        oscillateTimer += Time.deltaTime;
        float offsetX = Mathf.Sin((oscillateTimer / oscillatePeriod) * Mathf.PI * 2f) * oscillateAmplitude;

        Vector3 pos = transform.position;
        pos.x = spawnX + offsetX;
        transform.position = pos;
    }
}

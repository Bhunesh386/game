// Assets/Scripts/Feedback/CameraShake.cs
using System.Collections;
using UnityEngine;

/// <summary>
/// Coroutine-based camera shake triggered by near-misses and death events.
/// Attach to the Main Camera.
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Near Miss Shake")]
    [SerializeField] private float nearMissMagnitude = 0.15f;
    [SerializeField] private float nearMissDuration = 0.2f;

    [Header("Death Shake")]
    [SerializeField] private float deathMagnitude = 0.4f;
    [SerializeField] private float deathDuration = 0.5f;

    private Vector3 originalLocalPos;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        Instance = this;
        originalLocalPos = transform.localPosition;
    }

    private void OnEnable()
    {
        EventBus.OnNearMiss += HandleNearMiss;
        EventBus.OnGameOver += HandleDeath;
        EventBus.OnGameStart += HandleGameStart;
    }

    private void OnDisable()
    {
        EventBus.OnNearMiss -= HandleNearMiss;
        EventBus.OnGameOver -= HandleDeath;
        EventBus.OnGameStart -= HandleGameStart;
    }

    private void HandleGameStart()
    {
        transform.localPosition = originalLocalPos;
    }

    private void HandleNearMiss()
    {
        Shake(nearMissMagnitude, nearMissDuration);
    }

    private void HandleDeath()
    {
        Shake(deathMagnitude, deathDuration);
    }

    /// <summary>Trigger a camera shake with the given magnitude and duration.</summary>
    public void Shake(float magnitude, float duration)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine(magnitude, duration));
    }

    private IEnumerator ShakeRoutine(float magnitude, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalLocalPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;

            // Fade out magnitude over time
            magnitude = Mathf.Lerp(magnitude, 0f, elapsed / duration);

            yield return null;
        }

        transform.localPosition = originalLocalPos;
        shakeCoroutine = null;
    }
}

// Assets/Scripts/Feedback/AudioManager.cs
using UnityEngine;

/// <summary>
/// Simple singleton audio manager with separate SFX and UI AudioSources.
/// Loads clips from Resources/Audio/ at startup.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;

    [Header("Clips (auto-loaded from Resources/Audio/)")]
    private AudioClip tapClip;
    private AudioClip nearMissClip;
    private AudioClip deathClip;
    private AudioClip noChargeClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Create audio sources if not assigned
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        if (uiSource == null)
        {
            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.playOnAwake = false;
        }

        // Load clips from Resources/Audio/
        tapClip      = Resources.Load<AudioClip>("Audio/Tap");
        nearMissClip = Resources.Load<AudioClip>("Audio/NearMiss");
        deathClip    = Resources.Load<AudioClip>("Audio/Death");
        noChargeClip = Resources.Load<AudioClip>("Audio/NoCharge");
    }

    private void OnEnable()
    {
        EventBus.OnNearMiss += HandleNearMiss;
        EventBus.OnGameOver += HandleDeath;
    }

    private void OnDisable()
    {
        EventBus.OnNearMiss -= HandleNearMiss;
        EventBus.OnGameOver -= HandleDeath;
    }

    private void HandleNearMiss()
    {
        PlayNearMiss();
    }

    private void HandleDeath()
    {
        PlayDeath();
        Handheld.Vibrate();
    }

    /// <summary>Play short tap SFX.</summary>
    public void PlayTap()
    {
        if (tapClip != null)
            uiSource.PlayOneShot(tapClip);
    }

    /// <summary>Play whoosh near-miss SFX.</summary>
    public void PlayNearMiss()
    {
        if (nearMissClip != null)
            sfxSource.PlayOneShot(nearMissClip);
    }

    /// <summary>Play crunch/impact death SFX.</summary>
    public void PlayDeath()
    {
        if (deathClip != null)
            sfxSource.PlayOneShot(deathClip);
    }

    /// <summary>Play dull thud for no-charge attempt.</summary>
    public void PlayNoCharge()
    {
        if (noChargeClip != null)
            uiSource.PlayOneShot(noChargeClip);
        Handheld.Vibrate();
    }
}

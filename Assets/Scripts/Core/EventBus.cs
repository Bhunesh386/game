// Assets/Scripts/Core/EventBus.cs
using System;

/// <summary>
/// Lightweight static event bus for decoupled communication between game systems.
/// </summary>
public static class EventBus
{
    /// <summary>Fired when the game transitions from Menu to Playing.</summary>
    public static event Action OnGameStart;

    /// <summary>Fired when the runner is killed and the game ends.</summary>
    public static event Action OnGameOver;

    /// <summary>Fired when the player requests a restart.</summary>
    public static event Action OnRestart;

    /// <summary>Fired periodically with the current score value.</summary>
    public static event Action<float> OnScoreUpdated;

    /// <summary>Fired when an obstacle charge is consumed; passes remaining charges.</summary>
    public static event Action<int> OnObstacleChargeBurned;

    /// <summary>Fired on a near-miss event (obstacle passes very close to runner).</summary>
    public static event Action OnNearMiss;

    /// <summary>Trigger game start event.</summary>
    public static void GameStart() => OnGameStart?.Invoke();

    /// <summary>Trigger game over event.</summary>
    public static void GameOver() => OnGameOver?.Invoke();

    /// <summary>Trigger restart event.</summary>
    public static void Restart() => OnRestart?.Invoke();

    /// <summary>Broadcast updated score.</summary>
    public static void ScoreUpdate(float s) => OnScoreUpdated?.Invoke(s);

    /// <summary>Broadcast remaining obstacle charges.</summary>
    public static void ChargeBurned(int r) => OnObstacleChargeBurned?.Invoke(r);

    /// <summary>Broadcast a near-miss event.</summary>
    public static void NearMiss() => OnNearMiss?.Invoke();
}

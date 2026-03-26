using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Simple score manager singleton. Use `AddScore` to increase player score.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int startingScore = 0; // Serialized for inspector


    [SerializeField] private UnityEvent<int> onScoreChanged; // Broadcasts new score

    private int currentScore;

    // Public C# event for programmatic subscriptions
    public event Action<int> OnScoreChanged;

    // Singleton instance for easy access from collectibles
    public static ScoreManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        currentScore = startingScore;
        OnScoreChanged?.Invoke(currentScore);
    }

    /// <summary>
    /// Adds `amount` to the current score and broadcasts the change.
    /// </summary>
    public void AddScore(int amount)
    {
        if (amount <= 0) return;
        currentScore += amount;
        onScoreChanged?.Invoke(currentScore);
        OnScoreChanged?.Invoke(currentScore);
        Debug.Log($"Score increased by {amount}. Current score: {currentScore}");
    }

    public int GetScore() => currentScore;
}

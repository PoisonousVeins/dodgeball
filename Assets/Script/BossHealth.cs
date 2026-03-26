using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Simple boss health component. Call `TakeDamage(int)` to reduce boss HP.
/// </summary>
public class BossHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100; // Serialized for tuning

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onHealthChanged; // Broadcasts current health
    [SerializeField] private UnityEvent onBossDefeated;

    // Public C# event for programmatic subscriptions (preferred for code).
    public event Action<int> OnHealthChanged;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth);
        OnHealthChanged?.Invoke(currentHealth);
    }

    /// <summary>
    /// Reduces boss health by `amount`. If health reaches zero, triggers defeat event.
    /// </summary>
    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        onHealthChanged?.Invoke(currentHealth);
        OnHealthChanged?.Invoke(currentHealth);
        Debug.Log($"Boss took {amount} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Defeated();
        }
    }

    private void Defeated()
    {
        Debug.Log("Boss defeated!");
        onBossDefeated?.Invoke();
        // Add additional defeat behaviour here (animations, drop loot, etc.)
    }

    public int GetCurrentHealth() => currentHealth;

    public int GetMaxHealth() => maxHealth;
}

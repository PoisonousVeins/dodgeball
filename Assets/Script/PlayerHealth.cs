using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manages player health and death state
/// Player starts with 5 HP and loses when reaching 0 HP
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;
    private bool isDead;

    [Header("Events")]
    [SerializeField] public UnityEvent<int> onHealthChanged; // Broadcasts current health
    [SerializeField] public UnityEvent onPlayerHit;
    [SerializeField] public UnityEvent onPlayerDeath;

    // Public C# event for programmatic subscriptions
    public event Action<int> OnHealthChanged;

    private void Start()
    {
        // Initialize health
        currentHealth = maxHealth;
        isDead = false;
        
        // Broadcast initial health
        onHealthChanged?.Invoke(currentHealth);
        OnHealthChanged?.Invoke(currentHealth);
        
        Debug.Log($"Player Health initialized: {currentHealth}/{maxHealth} HP");
    }

    /// <summary>
    /// Damages the player by specified amount (default 1 HP)
    /// Triggers death when health reaches 0
    /// </summary>
    public void TakeDamage(int damageAmount = 1)
    {
        // Prevent taking damage if already dead
        if (isDead)
            return;

        // Reduce health by damageAmount and clamp at 0 to avoid negative health values.
        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0, currentHealth);
        
        // Broadcast that player was hit
        onPlayerHit?.Invoke();
        
        // Broadcast updated health
        onHealthChanged?.Invoke(currentHealth);
        OnHealthChanged?.Invoke(currentHealth);

        Debug.Log($"Player hit! Health: {currentHealth}/{maxHealth} HP");

        // Check if player is dead
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Handles player death
    /// Disables player movement and triggers death event
    /// </summary>
    private void Die()
    {
        isDead = true;
        
        // Disable player movement
        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Trigger death event for game manager or UI to handle
        onPlayerDeath?.Invoke();
        // Also broadcast death as 0 health via C# event
        OnHealthChanged?.Invoke(currentHealth);

        Debug.Log("Player has been defeated!");
    }

    /// <summary>
    /// Restores health by specified amount (capped at max health)
    /// </summary>
    public void Heal(int amount)
    {
        if (isDead)
            return;
        // Increase health by amount, clamped to maxHealth.
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        onHealthChanged?.Invoke(currentHealth);
        OnHealthChanged?.Invoke(currentHealth);

        Debug.Log($"Player healed! Health: {currentHealth}/{maxHealth} HP");
    }

    /// <summary>
    /// Getter methods for health info
    /// </summary>
    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;
    public bool IsDead() => isDead;
}

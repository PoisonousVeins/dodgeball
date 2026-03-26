using UnityEngine;

/// <summary>
/// Handles collision damage when player touches the boss
/// Deals 5 damage to player on contact
/// </summary>
public class BossCollision : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int contactDamage = 5;
    [SerializeField] private float damageCooldown = 1f; // Prevent repeated damage from same collision
    
    private float lastDamageTime = -999f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if colliding object is the player
        if (collision.CompareTag("Player"))
        {
            // Check cooldown to prevent multiple damage ticks from same collision
            if (Time.time - lastDamageTime >= damageCooldown)
            {
                PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(contactDamage);
                    lastDamageTime = Time.time;
                    Debug.Log($"Boss dealt {contactDamage} damage to player on contact!");
                }
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        // Continue dealing damage while in contact (based on cooldown)
        if (collision.CompareTag("Player"))
        {
            if (Time.time - lastDamageTime >= damageCooldown)
            {
                PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(contactDamage);
                    lastDamageTime = Time.time;
                    Debug.Log($"Boss dealt {contactDamage} damage to player during contact!");
                }
            }
        }
    }
}

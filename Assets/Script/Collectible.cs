using UnityEngine;

/// <summary>
/// Collectible behaviour attached to collectible prefabs.
/// When the player collides with the collectible it applies its effect
/// and destroys itself. The manager is notified so spawn grid cells are freed.
/// </summary>
public class Collectible : MonoBehaviour
{
    public enum CollectibleType { Score, BossDamage, Heal }

    [Header("Collectible Type")]
    [SerializeField] private CollectibleType type = CollectibleType.Score; // Serialized to select in prefab

    [Header("Type Values")]
    [SerializeField] private int amount = 10; // "amount" for score type
    [SerializeField] private int damage = 10; // "damage" for boss type
    [SerializeField] private int healAmount = 1; // "Health points" for heal type

    [Header("Despawn Settings")]
    [SerializeField] private float despawnTime = 10f; // Seconds until collectible disappears if not picked up

    [Header("Runtime (read-only)")]
    [SerializeField] private Vector2Int gridPosition; // Manager sets this when spawned

    private CollectibleManager manager;
    private float spawnTime;

    private void Awake()
    {
        // Cache a reference to the manager (there should be one in the scene)
        manager = FindFirstObjectByType<CollectibleManager>();

        // Ensure this GameObject has a Rigidbody2D for trigger detection to work
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic; // Don't apply physics, just enable trigger detection
            Debug.Log($"Added Rigidbody2D to collectible '{gameObject.name}' for trigger detection");
        }

        spawnTime = Time.time;
    }

    private void Update()
    {
        // Check if collectible has exceeded despawn time without being picked up
        if (Time.time - spawnTime >= despawnTime)
        {
            Debug.Log($"Collectible '{gameObject.name}' despawned due to timeout");
            if (manager != null)
            {
                manager.UnregisterPosition(gridPosition);
            }
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Called by the spawner to record the grid cell this collectible occupies.
    /// </summary>
    public void SetGridPosition(Vector2Int pos)
    {
        gridPosition = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Collectible OnTriggerEnter2D: {other.gameObject.name}, Tag: {other.tag}");

        // Only players should collect (player GameObject should be tagged "Player")
        if (!other.CompareTag("Player"))
        {
            Debug.Log($"Not a player, skipping collection");
            return;
        }

        Debug.Log($"Player collision detected! Applying {type} effect");

        // Try to apply effect depending on type
        switch (type)
        {
            case CollectibleType.Score:
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(amount);
                    Debug.Log($"Score collectible: +{amount}");
                }
                else Debug.LogWarning("ScoreManager.Instance is null!");
                break;
            case CollectibleType.BossDamage:
                BossHealth boss = FindFirstObjectByType<BossHealth>();
                if (boss != null)
                {
                    boss.TakeDamage(damage);
                    Debug.Log($"Boss damage collectible: -{damage} HP");
                }
                else Debug.LogWarning("BossHealth not found in scene!");
                break;
            case CollectibleType.Heal:
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.Heal(healAmount);
                    Debug.Log($"Heal collectible: +{healAmount} HP");
                }
                else Debug.LogWarning("PlayerHealth component not found on player!");
                break;
        }

        // Notify manager to free the grid cell (if manager exists)
        if (manager != null)
        {
            manager.UnregisterPosition(gridPosition);
        }

        // Destroy the collectible after collection
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        // Ensure cell is freed if destroyed by other means
        if (manager != null)
        {
            manager.UnregisterPosition(gridPosition);
        }
    }
}

using UnityEngine;

/// <summary>
/// Represents a projectile spawned by the boss
/// Handles movement, bouncing, collision detection, and damage
/// </summary>
public class BossProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool canBounce = true;
    [SerializeField] private int maxBounces = 3;

    private Vector2 direction;
    private int bounceCount = 0;
    private Rigidbody2D rb;
    private bool hasHitPlayer = false;
    // Cache this projectile's collider to avoid repeated GetComponent calls.
    private Collider2D ownCollider;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("BossProjectile requires a Rigidbody2D component!");
        }

        // Cache collider and disable collisions against other projectiles.
        // Doing this in Start avoids per-frame overhead. We cache our own
        // collider reference and only call GetComponent on other projectiles once.
        ownCollider = GetComponent<Collider2D>();
        if (ownCollider != null)
        {
            BossProjectile[] allProjectiles = FindObjectsByType<BossProjectile>(FindObjectsSortMode.None);
            foreach (BossProjectile otherProjectile in allProjectiles)
            {
                if (otherProjectile == this) continue;
                Collider2D otherCol = otherProjectile.GetComponent<Collider2D>();
                if (otherCol != null)
                    Physics2D.IgnoreCollision(ownCollider, otherCol);
            }
        }
    }

    private void FixedUpdate()
    {
        // Apply movement using the Rigidbody2D velocity. We check rb for null
        // because Initialize may be called before Start in some instantiate flows.
        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    /// <summary>
    /// Initializes the projectile with direction and settings
    /// </summary>
    public void Initialize(Vector2 moveDirection, float moveSpeed, bool shouldBounce, int bounces)
    {
        direction = moveDirection.normalized;
        speed = moveSpeed;
        canBounce = shouldBounce;
        maxBounces = bounces;
        bounceCount = 0;
        hasHitPlayer = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Hit player - deal damage and destroy
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null && !hasHitPlayer)
            {
                playerHealth.TakeDamage();
                hasHitPlayer = true;
                Destroy(gameObject);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Hit player with non-trigger collider
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null && !hasHitPlayer)
            {
                playerHealth.TakeDamage();
                hasHitPlayer = true;
                Destroy(gameObject);
                return;
            }
        }

        // Bounce off other colliders if bouncing is enabled
        if (canBounce && bounceCount < maxBounces)
        {
            // Reflect direction based on surface normal
            // Use the first contact normal to reflect the direction. Collisions
            // should provide at least one contact point for non-trigger collisions.
            direction = Vector2.Reflect(direction, collision.contacts[0].normal);

            bounceCount++;
            Debug.Log($"Projectile bounced! Bounce count: {bounceCount}/{maxBounces}");
        }
        else if (!canBounce || bounceCount >= maxBounces)
        {
            // Destroy if bouncing is disabled or max bounces reached
            Destroy(gameObject);
        }
    }
}

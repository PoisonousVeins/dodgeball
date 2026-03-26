using UnityEngine;
using System.Collections;

/// <summary>
/// Boss attack system that spawns projectile patterns
/// Supports 3 attack patterns: Fan, Rain, and Targeted
/// </summary>
public class BossAttack : MonoBehaviour
{
    // ---------------------- Projectile Settings ----------------------
    // Prefab used for all boss projectiles. Assign in inspector.
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;

    // Speed applied to spawned projectiles (units per second).
    [SerializeField] private float projectileSpeed = 5f;

    // How many times a bouncing projectile can bounce before being disabled.
    [SerializeField] private int maxBounces = 3;

    // Radius around the boss used when picking random spawn positions.
    [SerializeField] private float spawnRadius = 2f;

    // ---------------------- Pattern Selection -------------------------
    // Current attack pattern the boss will use when asked to perform an attack.
    [Header("Attack Patterns")]
    [SerializeField] private AttackPattern attackPattern = AttackPattern.Fan;

    // ---------------------- Fan Pattern ------------------------------
    // Number of projectiles to create for the fan pattern.
    [Header("Fan Pattern")]
    [SerializeField] private int fanProjectileCount = 8;

    // Spread angle (degrees) of the fan cone.
    [SerializeField] private float fanSpreadAngle = 90f;

    // Whether fan projectiles should bounce.
    [SerializeField] private bool fanCanBounce = false;

    // ---------------------- Rain Pattern -----------------------------
    // Number of projectiles to spawn for the rain pattern.
    [Header("Rain Pattern")]
    [SerializeField] private int rainProjectileCount = 10;

    // Width covered by the rain pattern (world units).
    [SerializeField] private float rainWidth = 5f;

    // Whether rain projectiles should bounce.
    [SerializeField] private bool rainCanBounce = true;

    // ---------------------- Targeted Pattern -------------------------
    // Number of projectiles fired when using the targeted pattern.
    [Header("Targeted Pattern")]
    [SerializeField] private int targetedProjectileCount = 5;

    // Angular spread (in degrees) applied to targeted shots for randomness.
    [SerializeField] private float targetedSpread = 0.2f;

    // Whether targeted projectiles should bounce.
    [SerializeField] private bool targetedCanBounce = false;

    // ---------------------- Timing ----------------------------------
    // Time in seconds between allowed attacks. Controlled externally
    // by the Perform* methods which consume the cooldown.
    [Header("Attack Timing")]
    [SerializeField] private float attackCooldown = 1f;

    // Cached reference to the player transform (target for targeted pattern).
    private Transform playerTarget;

    // Internal cooldown timer counting down to zero.
    private float attackCooldownTimer = 0f;

    // Enum used to pick a pattern in the inspector or via code.
    public enum AttackPattern
    {
        Fan,
        Rain,
        Targeted
    }

    // ---------------------- Unity Callbacks --------------------------
    private void Start()
    {
        // Cache the player's transform once at startup to avoid repeated Find calls.
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTarget = player.transform;
        }
        else
        {
            // Explicit error if player is not present; helps diagnose inspector/setup issues.
            Debug.LogError("BossAttack: Player not found! Make sure player is tagged 'Player'");
        }
    }

    private void Update()
    {
        // Decrement the cooldown timer each frame (clamp at zero).
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
            if (attackCooldownTimer < 0f) attackCooldownTimer = 0f;
        }
    }

    // ---------------------- Public API --------------------------------
    /// <summary>
    /// Perform the currently selected pattern if the cooldown allows it.
    /// </summary>
    public void PerformAttack()
    {
        // Use a helper to centralize the cooldown check and consumption.
        if (!TryConsumeCooldown()) return;

        switch (attackPattern)
        {
            case AttackPattern.Fan:
                AttackFan();
                break;
            case AttackPattern.Rain:
                AttackRain();
                break;
            case AttackPattern.Targeted:
                AttackTargeted();
                break;
        }
    }

    /// <summary>
    /// Phase 2 attack: pick between Rain and Fan patterns.
    /// </summary>
    public void PerformPhase2Attack()
    {
        if (!TryConsumeCooldown()) return;

        if (Random.value > 0.5f)
            AttackRain();
        else
            AttackFan();
    }

    /// <summary>
    /// Phase 3 attack: randomly choose among all three patterns.
    /// </summary>
    public void PerformPhase3Attack()
    {
        if (!TryConsumeCooldown()) return;

        int randomPattern = Random.Range(0, 3);
        switch (randomPattern)
        {
            case 0: AttackRain(); break;
            case 1: AttackFan(); break;
            default: AttackTargeted(); break;
        }
    }

    // ---------------------- Pattern Implementations --------------------
    /// <summary>
    /// Fan pattern: spawn a number of projectiles evenly spaced across a cone.
    /// The fan is centered pointing downwards (270 degrees), but the center
    /// is adjustable via `fanSpreadAngle`.
    /// </summary>
    private void AttackFan()
    {
        // Prevent division by zero if configured with zero projectiles.
        int count = Mathf.Max(1, fanProjectileCount);
        float angleStep = fanSpreadAngle / count;
        float startAngle = 270f - (fanSpreadAngle / 2f); // center at bottom

        // Spawn each projectile at a consistent offset below the boss.
        Vector3 baseSpawn = transform.position + Vector3.down * spawnRadius;

        for (int i = 0; i < count; i++)
        {
            float angle = startAngle + (angleStep * i);
            // Convert polar angle (degrees) into a direction vector.
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            SpawnProjectile(baseSpawn, direction, fanCanBounce);
        }
    }

    /// <summary>
    /// Rain pattern: spawn projectiles across a horizontal width above the boss
    /// that fall straight down. Spacing is computed to evenly fill the width.
    /// </summary>
    private void AttackRain()
    {
        int count = Mathf.Max(1, rainProjectileCount);
        float spacing = rainWidth / count;

        // Start X position so the spread is centered on the boss.
        float leftStart = transform.position.x - (rainWidth / 2f);

        for (int i = 0; i < count; i++)
        {
            float x = leftStart + (i * spacing) + (spacing / 2f);
            // Spawn a little above the boss so projectiles 'fall' into view.
            Vector3 spawnPosition = new Vector3(x, transform.position.y - 2f, transform.position.z);

            SpawnProjectile(spawnPosition, Vector2.down, rainCanBounce);
        }
    }

    /// <summary>
    /// Targeted pattern: spawn a set of projectiles aimed toward the player
    /// with a small angular spread for variability.
    /// </summary>
    private void AttackTargeted()
    {
        if (playerTarget == null)
        {
            Debug.LogWarning("BossAttack: No player target for targeted attack.");
            return;
        }

        int count = Mathf.Max(1, targetedProjectileCount);
        for (int i = 0; i < count; i++)
        {
            // Choose a spawn position near the boss to vary shot origins.
            Vector3 spawnPos = GetRandomSpawnPosition();

            // Direction from spawn to player.
            Vector2 baseDirection = (playerTarget.position - spawnPos).normalized;

            // Apply a small random angular offset (degrees) for spread.
            float randomAngle = Random.Range(-targetedSpread, targetedSpread);
            float angle = Mathf.Atan2(baseDirection.y, baseDirection.x) * Mathf.Rad2Deg + randomAngle;
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            SpawnProjectile(spawnPos, direction, targetedCanBounce);
        }
    }

    // ---------------------- Helpers -----------------------------------
    /// <summary>
    /// Returns a random position within `spawnRadius` of the boss on the XY plane.
    /// The method uses uniform random angle and radius; this produces a circular
    /// distribution.
    /// </summary>
    private Vector3 GetRandomSpawnPosition()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float randomDistance = Random.Range(0f, spawnRadius);

        Vector3 offset = new Vector3(
            Mathf.Cos(randomAngle) * randomDistance,
            Mathf.Sin(randomAngle) * randomDistance,
            0f
        );

        return transform.position + offset;
    }

    /// <summary>
    /// Instantiate a projectile and initialize it. This centralizes prefab checks
    /// and component lookups so we only maintain that logic in one place.
    /// </summary>
    private void SpawnProjectile(Vector3 position, Vector2 direction, bool canBounce)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("BossAttack: Projectile prefab not assigned!");
            return;
        }

        GameObject projectileInstance = Instantiate(projectilePrefab, position, Quaternion.identity);
        BossProjectile projectile = projectileInstance.GetComponent<BossProjectile>();

        if (projectile == null)
        {
            Debug.LogError("BossAttack: Spawned projectile missing BossProjectile component.");
            return;
        }

        // Use projectile's Initialize API rather than setting fields directly.
        projectile.Initialize(direction, projectileSpeed, canBounce, maxBounces);
    }

    /// <summary>
    /// Central helper that checks whether an attack can occur (cooldown), and
    /// if so consumes the cooldown timer and returns true. This avoids
    /// repeating the same cooldown logic in every Perform* method.
    /// </summary>
    private bool TryConsumeCooldown()
    {
        if (attackCooldownTimer > 0f)
        {
            // Intentionally keep logging minimal in release to avoid spam.
            return false;
        }

        attackCooldownTimer = attackCooldown;
        return true;
    }

    // ---------------------- Runtime Control ---------------------------
    /// <summary>
    /// Set the active attack pattern.
    /// </summary>
    public void SetAttackPattern(AttackPattern pattern)
    {
        attackPattern = pattern;
    }

    /// <summary>
    /// Get the current attack pattern.
    /// </summary>
    public AttackPattern GetCurrentPattern()
    {
        return attackPattern;
    }

    /// <summary>
    /// Configure phase two to pick between Rain and Fan randomly.
    /// Kept for compatibility with external phase logic.
    /// </summary>
    public void SetPhaseTwoPatterns()
    {
        SetAttackPattern(Random.value > 0.5f ? AttackPattern.Rain : AttackPattern.Fan);
    }

    /// <summary>
    /// Configure phase three to pick any pattern at random.
    /// </summary>
    public void SetPhaseThreePatterns()
    {
        int randomPattern = Random.Range(0, 3);
        SetAttackPattern((AttackPattern)randomPattern);
    }
}

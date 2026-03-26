using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manages boss phases and survival timer
/// Player must survive 5 minutes through 3 phases with escalating attacks
/// </summary>
public class BossPhaseManager : MonoBehaviour
{
    [Header("Phase Settings")]
    // Total time the player must survive to win (seconds).
    [SerializeField] private float totalSurvivalTime = 300f; // 5 minutes

    // Individual phase durations in seconds. The manager computes the
    // current phase by comparing elapsed time to these thresholds.
    [SerializeField] private float phase1Duration = 120f; // 2 minutes - Rain
    [SerializeField] private float phase2Duration = 120f; // 2 minutes - Rain + Fan
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0052:Remove unread private members")]
    [SerializeField] private float phase3Duration = 60f;  // 1 minute - Rain + Fan + Targeted

    [Header("Attack Timing")]
    [SerializeField] private float attackInterval = 1.5f;

    [Header("References")]
    [SerializeField] private BossAttack bossAttack;
    [Tooltip("The empty parent GameObject that contains the boss. This will be moved between phases.")]
    [SerializeField] private Transform bossParent;

    [Header("Phase Visuals")]
    [Tooltip("Tilemap or root GameObject used for phase 1 visuals")]
    [SerializeField] private GameObject phase1Tilemap;
    [Tooltip("Tilemap or root GameObject used for phase 2 visuals")]
    [SerializeField] private GameObject phase2Tilemap;
    [Tooltip("Tilemap or root GameObject used for phase 3 visuals")]
    [SerializeField] private GameObject phase3Tilemap;

    [Header("Boss Positions")]
    [Tooltip("Y position for the boss during phase 2")]
    [SerializeField] private float phase2BossY = 0f;
    [Tooltip("Y position for the boss during phase 3")]
    [SerializeField] private float phase3BossY = 0f;
    [Tooltip("Duration (seconds) for smooth movement to new phase position")]
    [SerializeField] private float bossMovementDuration = 1f;

    [Header("Events")]
    [SerializeField] public UnityEvent<int> onPhaseChanged;
    [SerializeField] private UnityEvent<float> onTimerUpdated;
    [SerializeField] private UnityEvent onSurvivalSuccess;
    // Public C# events for programmatic subscriptions
    public event Action<float> OnTimerUpdated;
    public event Action<int> OnPhaseChanged;

    private float elapsedTime = 0f;
    private float nextAttackTime = 0f;
    private int currentPhase = 1;
    private bool hasSurvived = false;

    public enum BossPhase
    {
        Phase1_Rain = 1,
        Phase2_RainFan = 2,
        Phase3_AllPatterns = 3,
        Complete = 4
    }

    private void Start()
    {
        if (bossAttack == null)
        {
            bossAttack = GetComponent<BossAttack>();
            if (bossAttack == null)
            {
                Debug.LogError("BossPhaseManager requires a BossAttack component!");
                return;
            }
        }
        // Initialize timers and state. We use elapsedTime relative timing
        // so nextAttackTime is an elapsedTime threshold for the next attack.
        elapsedTime = 0f;
        nextAttackTime = attackInterval;
        currentPhase = 1;
        hasSurvived = false;

        // Initialize to phase 1 visuals/attack configuration.
        SetPhase(BossPhase.Phase1_Rain);
        Debug.Log("=== BOSS BATTLE STARTED ===");
        Debug.Log($"Survive for {totalSurvivalTime} seconds!");
    }

    private void Update()
    {
        if (hasSurvived)
            return;

        // Increment timer
        elapsedTime += Time.deltaTime;

        // Broadcast timer updates
        float remainingTime = totalSurvivalTime - elapsedTime;
        onTimerUpdated?.Invoke(remainingTime);
        OnTimerUpdated?.Invoke(remainingTime);

        // Update phase based on elapsed time
        UpdatePhase();

        // Perform attacks on interval based on current phase
        if (elapsedTime >= nextAttackTime)
        {
            switch (currentPhase)
            {
                case 1:
                    bossAttack.PerformAttack();
                    break;
                case 2:
                    bossAttack.PerformPhase2Attack();
                    break;
                case 3:
                    bossAttack.PerformPhase3Attack();
                    break;
            }
            nextAttackTime += attackInterval;
        }

        // Check if player survived
        if (elapsedTime >= totalSurvivalTime)
        {
            SurvivalSuccess();
        }
    }

    /// <summary>
    /// Updates the boss phase based on elapsed time
    /// </summary>
    private void UpdatePhase()
    {
        int newPhase = 1;

        // Determine which phase the elapsedTime falls into by comparing
        // against the cumulative phase thresholds. This keeps the logic
        // explicit and easy to reason about.
        if (elapsedTime < phase1Duration)
            newPhase = 1;
        else if (elapsedTime < phase1Duration + phase2Duration)
            newPhase = 2;
        else
            newPhase = 3;

        // Change phase if different
        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;
            SetPhase((BossPhase)newPhase);
        }
    }

    /// <summary>
    /// Sets the boss to a specific phase and configures attacks
    /// </summary>
    private void SetPhase(BossPhase phase)
    {
        Debug.Log($"=== PHASE {(int)phase} START ===");
        onPhaseChanged?.Invoke((int)phase);
        OnPhaseChanged?.Invoke((int)phase);

        switch (phase)
        {
            case BossPhase.Phase1_Rain:
                bossAttack.SetAttackPattern(BossAttack.AttackPattern.Rain);
                Debug.Log("Pattern: Rain Only");
                break;

            case BossPhase.Phase2_RainFan:
                bossAttack.SetPhaseTwoPatterns();
                Debug.Log("Pattern: Rain + Fan");
                break;

            case BossPhase.Phase3_AllPatterns:
                bossAttack.SetPhaseThreePatterns();
                Debug.Log("Pattern: Rain + Fan + Targeted");
                break;

            case BossPhase.Complete:
                Debug.Log("Boss battle complete!");
                break;
        }

        // Apply visual changes and boss repositioning for the phase
        ApplyPhaseVisuals(phase);
    }

    /// <summary>
    /// Applies tilemap swapping and boss parent repositioning for the given phase
    /// </summary>
    private void ApplyPhaseVisuals(BossPhase phase)
    {
        // Tilemap visibility
        if (phase1Tilemap != null) phase1Tilemap.SetActive(phase == BossPhase.Phase1_Rain);
        if (phase2Tilemap != null) phase2Tilemap.SetActive(phase == BossPhase.Phase2_RainFan);
        if (phase3Tilemap != null) phase3Tilemap.SetActive(phase == BossPhase.Phase3_AllPatterns);

        // Boss parent repositioning (Y axis) with smooth transition
        if (bossParent != null)
        {
            float targetY = bossParent.position.y;

            switch (phase)
            {
                case BossPhase.Phase2_RainFan:
                    // Only override if a non-zero Y is provided; zero may be intended
                    // to mean 'use current position', so this preserves prior behavior.
                    targetY = phase2BossY != 0f ? phase2BossY : bossParent.position.y;
                    break;
                case BossPhase.Phase3_AllPatterns:
                    targetY = phase3BossY != 0f ? phase3BossY : bossParent.position.y;
                    break;
                default:
                    break;
            }

            // Start smooth movement coroutine
            StartCoroutine(MoveBossParentSmooth(targetY, bossMovementDuration));
        }
    }

    /// <summary>
    /// Smoothly moves the boss parent to the target Y position over a duration
    /// </summary>
    private IEnumerator MoveBossParentSmooth(float targetY, float duration)
    {
        Vector3 startPos = bossParent.position;
        Vector3 endPos = startPos;
        endPos.y = targetY;
        // Use a local variable name that doesn't shadow the class-level
        // `elapsedTime` field to avoid confusion and potential bugs.
        float timePassed = 0f;

        while (timePassed < duration)
        {
            timePassed += Time.deltaTime;
            float t = Mathf.Clamp01(timePassed / duration);
            bossParent.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        // Ensure final position is exact
        bossParent.position = endPos;
        Debug.Log($"Boss parent moved to Y: {targetY}");
    }

    /// <summary>
    /// Called when player survives all phases
    /// </summary>
    private void SurvivalSuccess()
    {
        hasSurvived = true;
        onSurvivalSuccess?.Invoke();
        Debug.Log("=== PLAYER SURVIVED! VICTORY! ===");
    }

    /// <summary>
    /// Gets the current phase
    /// </summary>
    public int GetCurrentPhase()
    {
        return currentPhase;
    }

    /// <summary>
    /// Gets elapsed time
    /// </summary>
    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    /// <summary>
    /// Gets remaining time
    /// </summary>
    public float GetRemainingTime()
    {
        return Mathf.Max(0f, totalSurvivalTime - elapsedTime);
    }

    /// <summary>
    /// Gets whether player has survived
    /// </summary>
    public bool HasSurvived()
    {
        return hasSurvived;
    }

    /// <summary>
    /// Formats time in MM:SS format
    /// </summary>
    public string GetFormattedTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}

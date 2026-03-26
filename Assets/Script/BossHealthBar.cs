using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using System;

/// <summary>
/// Displays the boss health as a visual bar (ProgressBar in UI Toolkit).
/// Automatically finds and caches the BossHealth reference.
/// Listens to BossHealth.onHealthChanged to update the bar efficiently.
/// </summary>
public class BossHealthBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)
    [SerializeField] private string healthBar = "BossHealthBar"; // Name of the ProgressBar element in UXML

    private ProgressBar healthBarElement;
    private BossHealth bossHealth; // Cache boss reference to avoid repeated FindObjectOfType
    private int maxHealth = 100;

    private void Start()
    {

        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindFirstObjectByType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("BossHealthBar: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("BossHealthBar: UIDocument not found!");
            return;
        }
        Debug.Log($"BossHealthBar: Found UIDocument on GameObject '{uiDocument.gameObject.name}'");

        var root = uiDocument.rootVisualElement;

        // Get the ProgressBar element from the UI
        healthBarElement = root.Q<ProgressBar>(healthBar);
        if (healthBarElement == null)
        {
            Debug.LogError($"BossHealthBar: ProgressBar '{healthBar}' not found in UXML!");
            return;
        }
        Debug.Log($"BossHealthBar: Found ProgressBar '{healthBar}'");

        // no health label used; only the progress bar is required

        // Cache the boss health reference (only search once)
        bossHealth = FindFirstObjectByType<BossHealth>();
        if (bossHealth != null)
        {
            Debug.Log($"BossHealthBar: Found BossHealth at Start on GameObject '{bossHealth.gameObject.name}'");
            maxHealth = bossHealth.GetMaxHealth();
            // Set bar properties
            healthBarElement.highValue = maxHealth;
            healthBarElement.value = bossHealth.GetCurrentHealth();
            Debug.Log($"BossHealthBar: Initialized bar. maxHealth={maxHealth}, value={healthBarElement.value}");

            // Subscribe to C# event if available (preferred). Also works if both are wired.
            bossHealth.OnHealthChanged += UpdateHealth;
            Debug.Log("BossHealthBar: Subscribed to BossHealth.OnHealthChanged at Start");
        }
        else
        {
            // Boss may be spawned later; wait for it to appear and subscribe when ready.
            Debug.LogWarning("BossHealthBar: BossHealth not found at Start — waiting for boss to spawn.");
            StartCoroutine(WaitForBossCoroutine());
        }
    }

    private IEnumerator WaitForBossCoroutine()
    {
        const float pollInterval = 0.2f;
        float waited = 0f;
        const float timeout = 10f; // avoid infinite waiting

        while (waited < timeout)
        {
            bossHealth = FindFirstObjectByType<BossHealth>();
            if (bossHealth != null)
            {
                Debug.Log($"BossHealthBar: Found BossHealth via coroutine on GameObject '{bossHealth.gameObject.name}'");
                maxHealth = bossHealth.GetMaxHealth();
                healthBarElement.highValue = maxHealth;
                healthBarElement.value = bossHealth.GetCurrentHealth();
                Debug.Log($"BossHealthBar: Initialized bar via coroutine. maxHealth={maxHealth}, value={healthBarElement.value}");
                bossHealth.OnHealthChanged += UpdateHealth;
                Debug.Log("BossHealthBar: Subscribed to BossHealth after spawn.");
                yield break;
            }

            yield return new WaitForSeconds(pollInterval);
            waited += pollInterval;
        }

        Debug.LogWarning("BossHealthBar: Timed out waiting for BossHealth to appear in scene.");
    }

    /// <summary>
    /// Called by BossHealth.onHealthChanged event (wire in inspector).
    /// Updates the progress bar efficiently without rebuilding.
    /// </summary>
    public void UpdateHealth(int currentHealth)
    {
        if (healthBarElement == null) return;

        // Clamp the value between 0 and highValue
        healthBarElement.value = Mathf.Clamp(currentHealth, 0, (int)healthBarElement.highValue);
        Debug.Log($"BossHealthBar: UpdateHealth called with {currentHealth}. Bar value set to {healthBarElement.value}/{(int)healthBarElement.highValue}");
    }

    // No label displayed for boss health — only updating the ProgressBar value.

    private void OnDestroy()
    {
        if (bossHealth != null)
        {
            try { bossHealth.OnHealthChanged -= UpdateHealth; } catch { }
        }
    }
}

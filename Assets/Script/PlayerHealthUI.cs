using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

/// <summary>
/// Displays player health with individual heart/hp images.
/// Creates health icons once and toggles images based on current health (efficient).
/// Listens to PlayerHealth.onHealthChanged to update the display.
/// </summary>
public class PlayerHealthUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)
    [SerializeField] private string healthContainer = "PlayerHealthContainer"; // Name of the container in UXML

    [Header("Health Display")]
    [SerializeField] private Sprite fullHealthImage; // Image for a full heart/hp
    [SerializeField] private Sprite emptyHealthImage; // Image for an empty heart/hp
    [SerializeField] private float healthIconSize = 32f; // Size of each health icon in pixels

    private VisualElement healthContainerElement;
    private List<Image> healthIcons = new List<Image>(); // Cache icons to avoid rebuilding
    private int maxHealth = 5;

    private void Start()
    {
        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("PlayerHealthUI: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("PlayerHealthUI: UIDocument not found!");
            return;
        }

        // Get the container element where health icons will be placed
        healthContainerElement = uiDocument.rootVisualElement.Q<VisualElement>(healthContainer);
        if (healthContainerElement == null)
        {
            Debug.LogError($"PlayerHealthUI: Container '{healthContainer}' not found in UXML!");
            return;
        }

        // Get player health to determine max
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            maxHealth = playerHealth.GetMaxHealth();

            // Subscribe to player's C# health change event if available
            playerHealth.OnHealthChanged += UpdateHealth;
        }

        // Build health icons once (efficient)
        BuildHealthIcons();

        // Initialize the display with current health
        UpdateHealth(maxHealth);
    }

    /// <summary>
    /// Builds all health icon images once. Called only during initialization.
    /// </summary>
    private void BuildHealthIcons()
    {
        healthIcons.Clear();
        healthContainerElement.Clear();

        // Create an icon for each max health point
        for (int i = 0; i < maxHealth; i++)
        {
            // Create a small image element for this health point
            Image healthIcon = new Image();
            healthIcon.style.width = healthIconSize;
            healthIcon.style.height = healthIconSize;
            healthIcon.style.marginRight = 4f; // Small gap between icons
            healthIcon.image = fullHealthImage != null ? fullHealthImage.texture : null; // Default to full

            healthContainerElement.Add(healthIcon);
            healthIcons.Add(healthIcon);
        }

        Debug.Log($"PlayerHealthUI: Built {maxHealth} health icons");
    }

    /// <summary>
    /// Called by PlayerHealth.onHealthChanged event (wire in inspector).
    /// Updates the health icon display by toggling images (efficient, no rebuild).
    /// </summary>
    public void UpdateHealth(int currentHealth)
    {
        if (healthIcons.Count == 0) return;

        // Toggle each icon's image based on whether it's active health
        for (int i = 0; i < healthIcons.Count; i++)
        {
            healthIcons[i].image = (i < currentHealth) ? (fullHealthImage != null ? fullHealthImage.texture : null) : (emptyHealthImage != null ? emptyHealthImage.texture : null);
        }

        Debug.Log($"PlayerHealthUI: Updated display to {currentHealth}/{maxHealth} HP");
    }
}

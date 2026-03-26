using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Handles the pause button UI.
/// Calls PauseManager.TogglePause() when clicked.
/// Can also update button text to show pause/resume state.
/// </summary>
public class PauseButton : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)
    [SerializeField] private string pauseButtonName = "PauseButton"; // Name of the Button element in UXML

    private Button pauseButton;
    private bool isPaused = false;

    private void Start()
    {
        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("PauseButton: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("PauseButton: UIDocument not found!");
            return;
        }

        // Get the button element from the UI
        pauseButton = uiDocument.rootVisualElement.Q<Button>(pauseButtonName);
        if (pauseButton == null)
        {
            Debug.LogError($"PauseButton: Button '{pauseButtonName}' not found in UXML!");
            return;
        }

        // Register click handler
        pauseButton.clicked += OnPauseButtonClicked;

        // Subscribe to pause state changes to update button text
        if (PauseManager.Instance != null)
        {
            // We'll update display when paused via the button click
            UpdateButtonDisplay();
        }
    }

    private void OnDestroy()
    {
        if (pauseButton != null)
            pauseButton.clicked -= OnPauseButtonClicked;
    }

    /// <summary>
    /// Called when the pause button is clicked.
    /// Toggles pause state and updates button display.
    /// </summary>
    private void OnPauseButtonClicked()
    {
        // Prefer the singleton instance, but fall back to searching the scene
        PauseManager manager = PauseManager.Instance;
        if (manager == null)
        {
            manager = FindObjectOfType<PauseManager>();
            if (manager != null)
                Debug.LogWarning("PauseButton: PauseManager.Instance was null — using PauseManager found in scene. Consider adding PauseManager to a persistent GameObject.");
        }

        if (manager == null)
        {
            Debug.LogError("PauseButton: PauseManager instance not found!");
            return;
        }

        manager.TogglePause();
        UpdateButtonDisplay();
    }

    /// <summary>
    /// Updates the button text to show current pause state.
    /// </summary>
    private void UpdateButtonDisplay()
    {
        if (pauseButton == null) return;

        PauseManager manager = PauseManager.Instance ?? FindObjectOfType<PauseManager>();
        if (manager == null)
        {
            // If no manager is present, leave the default text
            return;
        }

        isPaused = manager.IsPaused();
        pauseButton.text = isPaused ? "Resume" : "Pause";
    }
}

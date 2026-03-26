using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Displays a countdown timer in MM:SS format.
/// Automatically subscribes to BossPhaseManager.onTimerUpdated to receive remaining time updates.
/// </summary>
public class TimerUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)
    [SerializeField] private string timerLabel = "TimerLabel"; // Name of the Label element in UXML

    private Label timerDisplay;

    private void Start()
    {
        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("TimerUI: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("TimerUI: UIDocument not found!");
            return;
        }

        // Get the Label element from the UI
        timerDisplay = uiDocument.rootVisualElement.Q<Label>(timerLabel);
        if (timerDisplay == null)
        {
            Debug.LogError($"TimerUI: Label '{timerLabel}' not found in UXML!");
            return;
        }

        // Initialize display
        UpdateTimer(0f);
        // Try to subscribe to BossPhaseManager timer updates
        var bpm = FindObjectOfType<BossPhaseManager>();
        if (bpm != null)
        {
            bpm.OnTimerUpdated += UpdateTimer;
            // initialize display with current remaining time
            UpdateTimer(bpm.GetRemainingTime());
        }
    }

    /// <summary>
    /// Called by BossPhaseManager.onTimerUpdated event (wire in inspector).
    /// Converts float seconds to MM:SS format and displays it.
    /// </summary>
    public void UpdateTimer(float remainingSeconds)
    {
        if (timerDisplay == null) return;

        // Convert seconds to minutes and seconds
        int minutes = Mathf.FloorToInt(remainingSeconds / 60f);
        int seconds = Mathf.FloorToInt(remainingSeconds % 60f);

        // Format as MM:SS (e.g., "05:32")
        timerDisplay.text = $"Time Left : {minutes:00}:{seconds:00}";
    }
}

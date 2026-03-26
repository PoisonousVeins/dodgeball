using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Displays the current score on the UI.
/// Automatically subscribes to ScoreManager.onScoreChanged events to update the display.
/// </summary>
public class ScoreUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)
    [SerializeField] private string scoreLabel = "ScoreLabel"; // Name of the Label element in UXML

    private Label scoreDisplay;

    private void Start()
    {
        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("ScoreUI: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("ScoreUI: UIDocument not found!");
            return;
        }

        // Get the Label element from the UI
        scoreDisplay = uiDocument.rootVisualElement.Q<Label>(scoreLabel);
        if (scoreDisplay == null)
        {
            Debug.LogError($"ScoreUI: Label '{scoreLabel}' not found in UXML!");
            return;
        }

        // Auto-subscribe to score changes from ScoreManager
        if (ScoreManager.Instance != null)
        {
            // Subscribe to C# event if available
            ScoreManager.Instance.OnScoreChanged += UpdateScore;
            UpdateScore(ScoreManager.Instance.GetScore());
        }
    }

    /// <summary>
    /// Called by ScoreManager.onScoreChanged event (wire in inspector) or manually.
    /// Updates the display with the new score.
    /// </summary>
    public void UpdateScore(int newScore)
    {
        if (scoreDisplay == null) return;
        scoreDisplay.text = $"Score: {newScore}";
    }
}

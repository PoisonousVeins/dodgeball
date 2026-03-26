using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

/// <summary>
/// Displays a game over UI when the player dies.
/// Shows time survived, current score, and highest score.
/// Includes a restart button to reload the scene.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)

    [Header("Audio")]
    [SerializeField] private AudioClip gameOverSound; // Sound effect to play on game over
    [SerializeField] private float soundVolume = 0.7f; // Volume (0-1)
    
    private VisualElement gameOverOverlay;
    private Label timeSurvivedLabel;
    private Label scoreLabel;
    private Label highestScoreLabel;
    private Button restartButton;
    
    private float survivalTime = 0f;

    private void Start()
    {
        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("GameOverUI: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("GameOverUI: UIDocument not found!");
            return;
        }

        var root = uiDocument.rootVisualElement;

        // Get UI elements
        gameOverOverlay = root.Q<VisualElement>("GameOverOverlay");
        timeSurvivedLabel = root.Q<Label>("TimeSurvivedLabel");
        scoreLabel = root.Q<Label>("ScoreLabelGameOver");
        highestScoreLabel = root.Q<Label>("HighestScoreLabel");
        restartButton = root.Q<Button>("RestartButton");

        if (gameOverOverlay == null || timeSurvivedLabel == null || scoreLabel == null || highestScoreLabel == null || restartButton == null)
        {
            Debug.LogError("GameOverUI: One or more UI elements not found in UXML!");
            return;
        }

        // Ensure overlay is hidden at start
        gameOverOverlay.style.display = DisplayStyle.None;

        // Register restart button click
        restartButton.clicked += OnRestartClicked;

        // Subscribe to player death event
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.onPlayerDeath.AddListener(OnPlayerDeath);
        }

        // Subscribe to timer updates to track survival time
        BossPhaseManager bpm = FindObjectOfType<BossPhaseManager>();
        if (bpm != null)
        {
            bpm.OnTimerUpdated += UpdateSurvivalTime;
        }

        Debug.Log("GameOverUI: Initialized");
    }

    private void UpdateSurvivalTime(float remainingTime)
    {
        BossPhaseManager bpm = FindObjectOfType<BossPhaseManager>();
        if (bpm != null)
        {
            survivalTime = bpm.GetElapsedTime();
        }
    }

    private void OnPlayerDeath()
    {
        Debug.Log("GameOverUI: Player died. Showing game over screen.");
        ShowGameOverScreen();
    }

    private void ShowGameOverScreen()
    {
        // Show the overlay
        gameOverOverlay.style.display = DisplayStyle.Flex;

        // Pause the game
        Time.timeScale = 0f;

        // Play game over sound effect
        if (gameOverSound != null)
        {
            AudioSource.PlayClipAtPoint(gameOverSound, Camera.main.transform.position, soundVolume);
            Debug.Log("GameOverUI: Game over sound played");
        }
        else
        {
            Debug.LogWarning("GameOverUI: No game over sound assigned!");
        }

        // Update labels
        int minutes = Mathf.FloorToInt(survivalTime / 60f);
        int seconds = Mathf.FloorToInt(survivalTime % 60f);
        timeSurvivedLabel.text = $"Time Survived: {minutes:00}:{seconds:00}";

        int currentScore = ScoreManager.Instance != null ? ScoreManager.Instance.GetScore() : 0;
        scoreLabel.text = $"Score: {currentScore}";

        // Get highest score from PlayerPrefs
        int highestScore = PlayerPrefs.GetInt("HighestScore", 0);
        if (currentScore > highestScore)
        {
            highestScore = currentScore;
            PlayerPrefs.SetInt("HighestScore", highestScore);
            PlayerPrefs.Save();
        }
        highestScoreLabel.text = $"Highest Score: {highestScore}";
    }

    private void OnRestartClicked()
    {
        Debug.Log("GameOverUI: Restart button clicked. Reloading scene...");
        Time.timeScale = 1f; // Resume time before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.clicked -= OnRestartClicked;

        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            try { playerHealth.onPlayerDeath.RemoveListener(OnPlayerDeath); } catch { }
        }

        BossPhaseManager bpm = FindObjectOfType<BossPhaseManager>();
        if (bpm != null)
        {
            try { bpm.OnTimerUpdated -= UpdateSurvivalTime; } catch { }
        }
    }
}

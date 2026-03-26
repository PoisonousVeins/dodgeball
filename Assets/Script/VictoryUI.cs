using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class VictoryUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement victoryOverlay;
    private Label victoryTimeSurvivedLabel;
    private Label victoryScoreLabel;
    private Label victoryHighestScoreLabel;
    private Button victoryRestartButton;
    
    private BossHealth bossHealth;
    private BossPhaseManager bossPhaseManager;
    
    private bool victoryShown = false;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            uiDocument = FindFirstObjectByType<UIDocument>();
        }

        if (uiDocument != null)
        {
            victoryOverlay = uiDocument.rootVisualElement.Q<VisualElement>("VictoryOverlay");
            victoryTimeSurvivedLabel = uiDocument.rootVisualElement.Q<Label>("VictoryTimeSurvivedLabel");
            victoryScoreLabel = uiDocument.rootVisualElement.Q<Label>("VictoryScoreLabel");
            victoryHighestScoreLabel = uiDocument.rootVisualElement.Q<Label>("VictoryHighestScoreLabel");
            victoryRestartButton = uiDocument.rootVisualElement.Q<Button>("VictoryRestartButton");

            if (victoryRestartButton != null)
            {
                victoryRestartButton.clicked += OnRestartButtonClicked;
            }
        }

        bossHealth = FindFirstObjectByType<BossHealth>();
        if (bossHealth != null)
        {
            bossHealth.OnHealthChanged += CheckBossDefeated;
        }

        bossPhaseManager = FindFirstObjectByType<BossPhaseManager>();
    }

    private void OnDisable()
    {
        if (victoryRestartButton != null)
        {
            victoryRestartButton.clicked -= OnRestartButtonClicked;
        }

        if (bossHealth != null)
        {
            bossHealth.OnHealthChanged -= CheckBossDefeated;
        }
    }

    private void Update()
    {
        if (!victoryShown && bossPhaseManager != null && bossPhaseManager.HasSurvived())
        {
            ShowVictoryScreen("You survived!", true);
        }
    }

    private void CheckBossDefeated(int currentHealth)
    {
        if (!victoryShown && currentHealth <= 0)
        {
            ShowVictoryScreen("Boss defeated!", false);
        }
    }

    private void ShowVictoryScreen(string message, bool isSurvival)
    {
        victoryShown = true;

        if (victoryOverlay != null)
        {
            victoryOverlay.style.display = DisplayStyle.Flex;
        }

        Time.timeScale = 0f;

        float timeSurvived = 0f;
        if (bossPhaseManager != null)
        {
            timeSurvived = bossPhaseManager.GetElapsedTime();
        }

        int score = 0;
        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();
        if (scoreManager != null)
        {
            score = scoreManager.GetScore();
        }

        int minutes = Mathf.FloorToInt(timeSurvived / 60f);
        int seconds = Mathf.FloorToInt(timeSurvived % 60f);

        if (victoryTimeSurvivedLabel != null)
        {
            victoryTimeSurvivedLabel.text = $"Time Survived: {minutes:00}:{seconds:00}";
        }

        if (victoryScoreLabel != null)
        {
            victoryScoreLabel.text = $"Score: {score}";
        }

        int highestScore = PlayerPrefs.GetInt("HighestScore", 0);
        if (score > highestScore)
        {
            highestScore = score;
            PlayerPrefs.SetInt("HighestScore", highestScore);
        }

        if (victoryHighestScoreLabel != null)
        {
            victoryHighestScoreLabel.text = $"Highest Score: {highestScore}";
        }
    }

    private void OnRestartButtonClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

/// <summary>
/// Game Menu UI Controller
/// Manages the main menu with game mode selection, start, and exit buttons
/// </summary>
public class GameMenuUI : MonoBehaviour
{
    private UIDocument uiDocument;
    
    // UI Elements
    private Button gameModeButton;
    private Button startGameButton;
    private Button exitGameButton;
    private Button survivalModeButton;
    private Button obstacleModeButton;
    private VisualElement gameModePanel;
    private Label selectedModeLabel;
    
    // Game state
    private bool isModeSelected = false;
    private string selectedGameMode = "";

    private void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("GameMenuUI: UIDocument not found on same GameObject — using first active UIDocument in scene. Assign the reference in the inspector for clarity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("GameMenuUI requires a UIDocument component!");
            return;
        }

        if (uiDocument.panelSettings == null)
        {
            Debug.LogError("UIDocument must have PanelSettings assigned!");
            return;
        }

        InitializeUI();
        RegisterButtonCallbacks();
    }

    private void OnDisable()
    {
        UnregisterButtonCallbacks();
    }

    private void InitializeUI()
    {
        var root = uiDocument.rootVisualElement;

        // Get references to all UI elements
        gameModeButton = root.Q<Button>("GameModeButton");
        startGameButton = root.Q<Button>("StartGameButton");
        exitGameButton = root.Q<Button>("ExitGameButton");
        survivalModeButton = root.Q<Button>("SurvivalModeButton");
        obstacleModeButton = root.Q<Button>("ObstacleModeButton");
        gameModePanel = root.Q<VisualElement>("GameModePanel");
        selectedModeLabel = root.Q<Label>("SelectedModeLabel");

        // Validate all elements were found
        if (gameModeButton == null || startGameButton == null || exitGameButton == null ||
            survivalModeButton == null || obstacleModeButton == null || 
            gameModePanel == null || selectedModeLabel == null)
        {
            Debug.LogError("GameMenuUI: One or more UI elements not found in UXML!");
        }
        else
        {
            // Ensure start button cannot be used until a mode is selected.
            startGameButton.SetEnabled(false);
            startGameButton.AddToClassList("disabled");
        }
    }

    private void RegisterButtonCallbacks()
    {
        if (gameModeButton != null)
            gameModeButton.clicked += ToggleGameModePanel;

        if (startGameButton != null)
            startGameButton.clicked += StartGame;

        if (exitGameButton != null)
            exitGameButton.clicked += ExitGame;

        // Use named handlers instead of lambdas so we can unregister reliably.
        if (survivalModeButton != null)
            survivalModeButton.clicked += OnSurvivalModeClicked;

        if (obstacleModeButton != null)
            obstacleModeButton.clicked += OnObstacleModeClicked;
    }

    private void UnregisterButtonCallbacks()
    {
        if (gameModeButton != null)
            gameModeButton.clicked -= ToggleGameModePanel;

        if (startGameButton != null)
            startGameButton.clicked -= StartGame;

        if (exitGameButton != null)
            exitGameButton.clicked -= ExitGame;

        if (survivalModeButton != null)
            survivalModeButton.clicked -= OnSurvivalModeClicked;

        if (obstacleModeButton != null)
            obstacleModeButton.clicked -= OnObstacleModeClicked;
    }

    private void ToggleGameModePanel()
    {
        if (gameModePanel == null) return;

        if (gameModePanel.ClassListContains("hidden"))
        {
            gameModePanel.RemoveFromClassList("hidden");
        }
        else
        {
            gameModePanel.AddToClassList("hidden");
        }
    }

    private void SelectGameMode(string modeName)
    {
        selectedGameMode = modeName;
        isModeSelected = true;

        // Update the label to show selected mode
        if (selectedModeLabel != null)
        {
            selectedModeLabel.text = $"Selected: {modeName}";
        }

        // Enable the Start Game button
        if (startGameButton != null)
        {
            startGameButton.SetEnabled(true);
            startGameButton.RemoveFromClassList("disabled");
        }

        // Close the mode selection panel
        if (gameModePanel != null)
        {
            gameModePanel.AddToClassList("hidden");
        }

        Debug.Log($"Game Mode Selected: {modeName}");
    }

    // Named handlers for mode buttons so we can add/remove them easily.
    private void OnSurvivalModeClicked()
    {
        SelectGameMode("Survival Mode");
    }

    private void OnObstacleModeClicked()
    {
        SelectGameMode("Obstacle Mode");
    }

    private void StartGame()
    {
        if (!isModeSelected)
        {
            Debug.LogWarning("Cannot start game: No game mode selected!");
            return;
        }

        Debug.Log($"Starting game in {selectedGameMode}...");

        // Load the appropriate scene based on selected game mode
        if (selectedGameMode == "Survival Mode")
        {
            Debug.Log("Loading Sun scene for Survival Mode...");
            SceneManager.LoadScene("Sun");
        }
        else if (selectedGameMode == "Obstacle Mode")
        {
            Debug.Log("Loading Obstacle scene...");
            // TODO: Set the correct scene name for Obstacle Mode
            // SceneManager.LoadScene("ObstacleScene");
        }
    }

    private void ExitGame()
    {
        Debug.Log("Exiting game...");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

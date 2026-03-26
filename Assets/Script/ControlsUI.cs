using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

/// <summary>
/// Displays control instructions at game start.
/// Pauses the game and waits for player to press a key or click "START GAME" button.
/// </summary>
public class ControlsUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument; // Reference to UIDocument (if null, finds it automatically)
    
    private VisualElement controlsOverlay;
    private Button startGameButton;
    private bool hasStarted = false;

    private void Start()
    {
        // Find UIDocument if not assigned
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            uiDocument = FindObjectOfType<UIDocument>();
            if (uiDocument != null)
                Debug.LogWarning("ControlsUI: UIDocument not assigned on this GameObject — using first active UIDocument in scene. Assign in inspector to avoid ambiguity.");
        }

        if (uiDocument == null)
        {
            Debug.LogError("ControlsUI: UIDocument not found!");
            return;
        }

        var root = uiDocument.rootVisualElement;

        // Get UI elements
        controlsOverlay = root.Q<VisualElement>("ControlsOverlay");
        startGameButton = root.Q<Button>("StartGameButton");

        if (controlsOverlay == null || startGameButton == null)
        {
            Debug.LogError("ControlsUI: One or more UI elements not found in UXML!");
            return;
        }

        // Pause the game and show controls
        Time.timeScale = 0f;
        controlsOverlay.style.display = DisplayStyle.Flex;

        // Register button click
        startGameButton.clicked += OnStartGameClicked;

        Debug.Log("ControlsUI: Controls screen shown. Game paused.");
    }

    private void Update()
    {
        // Allow any key press to dismiss the controls screen
        if (!hasStarted && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            OnStartGameClicked();
        }
    }

    private void OnStartGameClicked()
    {
        if (hasStarted) return;
        hasStarted = true;

        // Hide controls overlay
        controlsOverlay.style.display = DisplayStyle.None;

        // Resume the game
        Time.timeScale = 1f;

        Debug.Log("ControlsUI: Game started. Controls dismissed.");
    }

    private void OnDestroy()
    {
        if (startGameButton != null)
            startGameButton.clicked -= OnStartGameClicked;
    }
}

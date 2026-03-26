using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manages game pause state. When paused, Time.timeScale is set to 0.
/// Other systems can subscribe to onPauseStateChanged to respond to pause/resume.
/// </summary>
public class PauseManager : MonoBehaviour
{
    [SerializeField] public UnityEvent<bool> onPauseStateChanged; // true = paused, false = playing

    private bool isPaused = false;

    // Singleton instance for easy access
    public static PauseManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Toggles between paused and playing states.
    /// </summary>
    public void TogglePause()
    {
        if (isPaused)
            Resume();
        else
            Pause();
    }

    /// <summary>
    /// Pauses the game by setting Time.timeScale to 0.
    /// </summary>
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        onPauseStateChanged?.Invoke(true);
        Debug.Log("Game Paused");
    }

    /// <summary>
    /// Resumes the game by setting Time.timeScale back to 1.
    /// </summary>
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        onPauseStateChanged?.Invoke(false);
        Debug.Log("Game Resumed");
    }

    public bool IsPaused() => isPaused;
}

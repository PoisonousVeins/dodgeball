using UnityEngine;

/// <summary>
/// Plays background music during gameplay.
/// Music loops continuously and pauses/resumes with the game.
/// </summary>
public class MusicPlayer : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip backgroundMusic; // Background music clip
    [SerializeField] private float musicVolume = 0.5f; // Volume (0-1)
    
    private AudioSource audioSource;
    private bool isPaused = false;

    private void Start()
    {
        // Create or get AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (backgroundMusic == null)
        {
            Debug.LogWarning("MusicPlayer: No background music assigned! Assign an AudioClip in the inspector.");
            return;
        }

        // Configure AudioSource for music
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.volume = musicVolume;
        audioSource.playOnAwake = false;

        // Start playing
        audioSource.Play();
        Debug.Log("MusicPlayer: Background music started");

        // Subscribe to pause events
        PauseManager pm = FindObjectOfType<PauseManager>();
        if (pm != null)
        {
            pm.onPauseStateChanged.AddListener(OnPauseStateChanged);
        }

        // Subscribe to player death to stop music
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.onPlayerDeath.AddListener(OnPlayerDeath);
        }
    }

    private void OnPlayerDeath()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
            Debug.Log("MusicPlayer: Music stopped on player death");
        }
    }

    private void OnPauseStateChanged(bool isPaused)
    {
        if (isPaused)
        {
            audioSource.Pause();
            this.isPaused = true;
            Debug.Log("MusicPlayer: Music paused");
        }
        else
        {
            audioSource.UnPause();
            this.isPaused = false;
            Debug.Log("MusicPlayer: Music resumed");
        }
    }

    public void SetVolume(float volume)
    {
        if (audioSource != null)
        {
            audioSource.volume = Mathf.Clamp01(volume);
        }
    }

    private void OnDestroy()
    {
        PauseManager pm = FindObjectOfType<PauseManager>();
        if (pm != null)
        {
            try { pm.onPauseStateChanged.RemoveListener(OnPauseStateChanged); } catch { }
        }

        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            try { playerHealth.onPlayerDeath.RemoveListener(OnPlayerDeath); } catch { }
        }
    }
}

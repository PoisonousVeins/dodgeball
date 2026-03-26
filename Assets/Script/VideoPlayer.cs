using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

public class VideoBackgroundController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private VideoClip videoClip;
    [SerializeField] private RenderTexture renderTexture;
    
    private VisualElement videoHolder;
    private VideoPlayer videoPlayer;
    // Keep reference to the created GameObject so we can clean it up.
    private GameObject videoPlayerObject;

    void OnEnable()
    {
        // Safety: ensure UIDocument is assigned.
        if (uiDocument == null)
        {
            Debug.LogError("VideoBackgroundController: uiDocument not assigned.");
            return;
        }

        // Get the root visual element and find the VideoHolder element
        var root = uiDocument.rootVisualElement;
        videoHolder = root.Q<VisualElement>("VideoHolder");

        if (videoHolder != null)
            SetupVideoPlayer();
    }

    void SetupVideoPlayer()
    {
        // If we already created a video player earlier, reuse and update it.
        if (videoPlayer != null)
        {
            videoPlayer.clip = videoClip;
            if (!videoPlayer.isPlaying) videoPlayer.Play();
            return;
        }

        // Create a GameObject for the VideoPlayer and parent it to this controller
        videoPlayerObject = new GameObject("BackgroundVideoPlayer");
        videoPlayerObject.transform.SetParent(transform);

        // Add and configure VideoPlayer component
        videoPlayer = videoPlayerObject.AddComponent<VideoPlayer>();
        videoPlayer.clip = videoClip;
        videoPlayer.isLooping = true;
        videoPlayer.playOnAwake = true;
        videoPlayer.renderMode = VideoRenderMode.RenderTexture;

        // Create or assign a render texture (resolution can be adjusted as needed)
        if (renderTexture == null)
        {
            renderTexture = new RenderTexture(1920, 1080, 0);
        }

        videoPlayer.targetTexture = renderTexture;

        // Apply the render texture as background to the VideoHolder
        videoHolder.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(renderTexture));

        // Start playback
        videoPlayer.Play();
    }

    void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
        // Destroy created player object to avoid duplicates when re-enabled
        if (videoPlayerObject != null)
        {
            Destroy(videoPlayerObject);
            videoPlayerObject = null;
            videoPlayer = null;
        }
    }
}
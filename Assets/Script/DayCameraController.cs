using UnityEngine;

/// <summary>
/// Camera controller that frames the entire current phase while zooming
/// based on the distance between the player and boss.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Transform bossTarget;

    [Header("Camera Settings")]
    // Smoothing factor for position and zoom adjustments.
    [SerializeField] private float smoothSpeed = 5f;
    
    // Vertical offset to center the midpoint between player and boss in frame.
    [SerializeField] private float verticalOffset = 2f;
    
    // Z position of the camera (distance from the scene).
    [SerializeField] private float cameraZDistance = -10f;

    [Header("Zoom Settings")]
    // Minimum and maximum orthographic sizes. Adjust based on phase dimensions.
    [SerializeField] private float minOrthographicSize = 5f;
    [SerializeField] private float maxOrthographicSize = 15f;
    
    // Determines how quickly the camera zoom responds to distance changes.
    // Higher = faster zoom response.
    [SerializeField] private float zoomSensitivity = 0.15f;

    [Header("Scene Bounds")]
    // Defines the horizontal width the camera should try to frame (phase width).
    [SerializeField] private float sceneWidth = 20f;

    private Camera mainCamera;
    
    // Store initial X to ensure camera stays centered horizontally.
    private float initialX;
    
    // Target orthographic size. Smoothly interpolates toward this value.
    private float targetOrthographicSize;

    private void Start()
    {
        // Cache the main camera component for orthographic size adjustments.
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            Debug.LogError("CameraController: Camera component not found!");
            return;
        }
        
        // Ensure the camera is in orthographic mode for 2D gameplay.
        if (!mainCamera.orthographic)
        {
            mainCamera.orthographic = true;
        }

        if (playerTarget == null)
        {
            Debug.LogError("CameraController: Player target not assigned!");
        }

        if (bossTarget == null)
        {
            Debug.LogWarning("CameraController: Boss target not assigned! Camera will follow only player.");
        }

        // Store initial X position (camera stays centered horizontally on the scene).
        initialX = transform.position.x;
        
        // Initialize target orthographic size.
        targetOrthographicSize = mainCamera.orthographicSize;
    }

    private void LateUpdate()
    {
        if (playerTarget == null || mainCamera == null)
            return;

        // Calculate the vertical position (midpoint between player and boss if boss exists).
        float targetY = CalculateTargetYPosition();

        // Calculate the required orthographic size to frame both player and boss.
        float requiredZoom = CalculateRequiredZoom();

        // Create target position (X stays fixed, Y adjusts, Z is constant).
        Vector3 targetPosition = new Vector3(
            initialX,
            targetY + verticalOffset,
            cameraZDistance
        );

        // Smoothly move camera to target position.
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // Smoothly adjust orthographic size toward the required zoom.
        mainCamera.orthographicSize = Mathf.Lerp(
            mainCamera.orthographicSize,
            targetOrthographicSize,
            smoothSpeed * Time.deltaTime
        );
    }

    /// <summary>
    /// Calculates the Y position the camera should focus on.
    /// If boss exists, focuses on the midpoint between player and boss.
    /// Otherwise, focuses on the player.
    /// </summary>
    private float CalculateTargetYPosition()
    {
        if (bossTarget != null)
        {
            // Focus on midpoint between player and boss.
            float playerY = playerTarget.position.y;
            float bossY = bossTarget.position.y;
            return (playerY + bossY) / 2f;
        }
        else
        {
            // Focus only on player.
            return playerTarget.position.y;
        }
    }

    /// <summary>
    /// Calculates the required orthographic size to frame both the entire scene
    /// and the distance between player and boss. Uses the larger of:
    /// 1. The size needed to fit the phase width.
    /// 2. The size needed to frame player and boss with padding.
    /// </summary>
    private float CalculateRequiredZoom()
    {
        // Minimum zoom to frame the entire scene width.
        float sceneZoom = sceneWidth / (2f * mainCamera.aspect);

        // If no boss, just use scene zoom.
        if (bossTarget == null)
        {
            targetOrthographicSize = Mathf.Clamp(sceneZoom, minOrthographicSize, maxOrthographicSize);
            return targetOrthographicSize;
        }

        // Calculate the vertical distance between player and boss.
        float verticalDistance = Mathf.Abs(playerTarget.position.y - bossTarget.position.y);

        // Determine zoom based on distance: further apart = larger orthographic size.
        // Add padding (20% extra) to ensure both fit comfortably in frame.
        float requiredZoom = sceneZoom;
        if (verticalDistance > 0f)
        {
            // Calculate the orthographic size needed to fit the distance with padding.
            float distanceZoom = (verticalDistance / 2f) * (1f + zoomSensitivity);
            requiredZoom = Mathf.Max(sceneZoom, distanceZoom);
        }

        // Clamp to min/max zoom limits.
        targetOrthographicSize = Mathf.Clamp(requiredZoom, minOrthographicSize, maxOrthographicSize);
        return targetOrthographicSize;
    }

    /// <summary>
    /// Sets the boss target (call this when boss spawns)
    /// </summary>
    public void SetBossTarget(Transform boss)
    {
        bossTarget = boss;
    }

    /// <summary>
    /// Sets the player target
    /// </summary>
    public void SetPlayerTarget(Transform player)
    {
        playerTarget = player;
    }

    /// <summary>
    /// Clears the boss target (call this when boss is defeated)
    /// </summary>
    public void ClearBossTarget()
    {
        bossTarget = null;
    }
}

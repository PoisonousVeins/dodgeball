using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 2D Platformer Player Controller
/// Handles movement, jumping, double jumping, and freeze mechanics
/// Supports arcade machine inputs (joystick + arcade buttons)
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float fallGravityScale = 2f;

    [Header("Ground Force")]
    [SerializeField] private float groundForceStrength = 15f; // Downward force to quickly ground
    [SerializeField] private float groundForceCooldown = 0.5f; // Cooldown between uses

    [Header("Ground Check")]
    [SerializeField] private float groundDragDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Arcade Input")]
    [SerializeField] private float arcadeDeadzone = 0.5f; // Deadzone for arcade joystick

    // State variables
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool canDoubleJump;
    private bool isFrozen;
    private Vector2 moveInput;
    private float groundForceTimer = 0f;

    // Note: We use Rigidbody2D.linearVelocity for 2D physics.

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (rb == null)
        {
            Debug.LogError("PlayerController requires a Rigidbody2D component!");
            return;
        }

        // Configure Rigidbody2D for proper physics behavior
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Prevent spinning
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // Better collision detection
    }

    private void Update()
    {
        // Get input
        HandleInput();
        
        // Check if grounded
        CheckGrounded();

        // Update ground force cooldown
        if (groundForceTimer > 0)
        {
            groundForceTimer -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        // Apply movement and physics
        ApplyMovement();
        ApplyGravity();
        HandleFreeze();
    }

    /// <summary>
    /// Handles all player input (movement, jumping, freeze, ground force)
    /// Arcade machine layout:
    /// - Joystick: Left/Right movement (D-Pad or analog stick)
    /// - Button 1 (South/Cross): Jump
    /// - Button 2 (East/Circle): Ground Force
    /// - Button 3 (North/Triangle): Freeze (hold)
    /// </summary>
    private void HandleInput()
    {
        float horizontalInput = 0f;
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;
        
        // Arcade joystick movement - prefer D-Pad for discrete arcade feel
        if (gamepad != null)
        {
            // D-Pad (classic arcade joystick simulation)
            if (gamepad.dpad.left.isPressed)
                horizontalInput = -1f;
            if (gamepad.dpad.right.isPressed)
                horizontalInput = 1f;

            // Fallback to analog stick if D-Pad not pressed
            if (horizontalInput == 0f)
            {
                float joystickX = gamepad.leftStick.x.ReadValue();
                if (Mathf.Abs(joystickX) > arcadeDeadzone)
                {
                    horizontalInput = joystickX > 0 ? 1f : -1f;
                }
            }
        }

        // Keyboard fallback (for testing without arcade cabinet)
        if (keyboard != null && horizontalInput == 0f)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                horizontalInput = -1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                horizontalInput = 1f;
        }

        moveInput = new Vector2(horizontalInput, 0f);

        // Jump input (Arcade Button 1 - South/Cross)
        bool jumpPressed = false;
        if (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame)
            jumpPressed = true;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            jumpPressed = true;

        if (jumpPressed)
            Jump();

        // Ground Force input (Arcade Button 2 - East/Circle)
        bool groundForcePressed = false;
        if (gamepad != null && gamepad.buttonEast.wasPressedThisFrame)
            groundForcePressed = true;
        if (keyboard != null && keyboard.sKey.wasPressedThisFrame)
            groundForcePressed = true;

        if (groundForcePressed)
            ApplyGroundForce();

        // Freeze input (Arcade Button 3 - North/Triangle, hold to freeze)
        bool freezePressed = false;
        if (gamepad != null && gamepad.buttonNorth.isPressed)
            freezePressed = true;
        if (keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed))
            freezePressed = true;

        isFrozen = freezePressed;
    }

    /// <summary>
    /// Checks if the player is grounded using a raycast
    /// </summary>
    private void CheckGrounded()
    {
        // Cast a ray downward to check for ground
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundDragDistance,
            groundLayer
        );

        isGrounded = hit.collider != null;

        // Reset double jump when grounded
        if (isGrounded)
        {
            canDoubleJump = true;
        }
    }

    /// <summary>
    /// Handles player jump and double jump logic
    /// </summary>
    private void Jump()
    {
        // Only allow jumping if grounded OR if we have a double jump available and aren't frozen
        if (isGrounded && !isFrozen)
        {
            // Ground jump
            PerformJump();
        }
        else if (canDoubleJump && !isFrozen)
        {
            // Double jump (only once while airborne)
            PerformJump();
            canDoubleJump = false; // Consume double jump
        }
    }

    /// <summary>
    /// Performs the actual jump by applying upward velocity
    /// </summary>
    private void PerformJump()
    {
        // Apply upward force
        // Directly set the vertical velocity to the jump force. This provides
        // consistent, frame-rate-independent jumps.
        Vector2 v = rb.linearVelocity;
        v.y = jumpForce;
        rb.linearVelocity = v;
    }

    /// <summary>
    /// Applies horizontal movement to the player
    /// </summary>
    private void ApplyMovement()
    {
        if (isFrozen)
            return;

        // Apply horizontal velocity based on input
        float targetVelocity = moveInput.x * moveSpeed;
        rb.linearVelocity = new Vector2(targetVelocity, rb.linearVelocity.y);
    }

    /// <summary>
    /// Handles gravity and falling physics
    /// Applies increased gravity when falling to make jumps feel snappier
    /// </summary>
    private void ApplyGravity()
    {
        if (isFrozen)
            return;

        // Apply stronger gravity when falling (faster fall)
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector2.down * Physics2D.gravity.magnitude * (fallGravityScale - 1f) * Time.fixedDeltaTime;
        }
    }

    /// <summary>
    /// Handles the freeze mechanic - stops all movement and gravity
    /// </summary>
    private void HandleFreeze()
    {
        if (isFrozen)
        {
            // Stop all velocity
            rb.linearVelocity = Vector2.zero;
            
            // Disable gravity by setting gravity scale to 0
            rb.gravityScale = 0f;
        }
        else
        {
            // Resume normal gravity
            rb.gravityScale = 1f;
        }
    }

    /// <summary>
    /// Applies downward force to quickly ground the player
    /// </summary>
    private void ApplyGroundForce()
    {
        // Check if ability is on cooldown
        if (groundForceTimer > 0)
        {
            Debug.Log("Ground Force on cooldown!");
            return;
        }

        // Can only use if not frozen
        if (isFrozen)
        {
            return;
        }

        // Apply downward velocity
        Vector2 v = rb.linearVelocity;
        v.y = -groundForceStrength;
        rb.linearVelocity = v;
        
        // Reset cooldown
        groundForceTimer = groundForceCooldown;
        
        Debug.Log("Ground Force applied!");
    }

    // Push-out behavior removed: player will no longer be forced upward when overlapping tilemap colliders.

    /// <summary>
    /// Returns the current state of the player for debugging or UI purposes
    /// </summary>
    public PlayerState GetCurrentState()
    {
        return new PlayerState
        {
            isGrounded = this.isGrounded,
            isAirborne = !this.isGrounded,
            canDoubleJump = this.canDoubleJump,
            isFrozen = this.isFrozen,
            currentVelocity = rb.linearVelocity
        };
    }
}

/// <summary>
/// Data structure to represent the current state of the player
/// Useful for debugging and UI updates
/// </summary>
public struct PlayerState
{
    public bool isGrounded;
    public bool isAirborne;
    public bool canDoubleJump;
    public bool isFrozen;
    public Vector2 currentVelocity;
}

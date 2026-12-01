using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 1.5f;
    public float gravity = -15f;

    [Tooltip("Grace period (seconds) after leaving the ground where a jump still works")]
    public float coyoteTime = 0.1f;

    [Header("Playtest changes")]
    [Tooltip("Hold Left Shift to move this many times faster")]
    public float sprintMultiplier = 1.6f;
    [Tooltip("Pressing jump this long before landing still jumps when you land")]
    public float jumpBufferTime = 0.15f;
    [Tooltip("Letting go of jump early cuts the jump short, for small hops")]
    public float shortHopMultiplier = 0.5f;
    [Tooltip("How quickly the diver turns to face where they are moving")]
    public float turnSpeed = 12f;
    [Tooltip("How quickly the push from being hit wears off")]
    public float knockbackDrag = 18f;

    [Header("Water feel")]
    [Tooltip("How quickly the diver speeds up on the ground")]
    public float groundAcceleration = 35f;
    [Tooltip("How quickly the diver speeds up or changes direction in the air")]
    public float airAcceleration = 20f;
    [Tooltip("How quickly the water slows the diver down when no key is held")]
    public float waterDrag = 25f;

    [Header("Crouch (Left Ctrl)")]
    [Tooltip("Speed while crouching, compared to walking")]
    public float crouchSpeedMultiplier = 0.5f;
    [Tooltip("Height while crouching, compared to standing")]
    public float crouchHeightScale = 0.6f;

    private CharacterController controller;
    private float verticalSpeed;
    private float lastGroundedTime = -999f;
    private float jumpPressedTime = -999f;
    private bool wasGrounded = true;
    private float fallSpeed;
    private bool risingFromOwnJump; // jump pads shouldn't be cut short

    // Grounded state from THIS script's own Move call.
    // controller.isGrounded can't be trusted on its own, because other scripts
    // (e.g. PlayerPlatformContact carrying the player on a moving platform)
    // call controller.Move afterwards and overwrite it.
    public bool IsGrounded { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsCrouching { get; private set; }
    private float standingScaleY;

    // Slippery platforms (SlipperyPlatform): speed changes slowly so you slide
    private Vector3 horizontalVelocity;

    // Push from getting hit (PlayerHealth), fades out over a moment
    private Vector3 knockbackVelocity;
    private int slipperyFrame = -10;
    private float slipperyGrip = 5f;

    // Sticky trash (StickyTrash): slower and lower jumps for a while
    private float slowUntil;
    private float slowMoveMultiplier = 1f;
    private float slowJumpMultiplier = 1f;
    public bool IsSlowed => Time.time < slowUntil;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        standingScaleY = transform.localScale.y;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // paused / menu open

        Vector2 input = Vector2.zero;
        Keyboard keys = Keyboard.current;

        if (keys != null)
        {
            if (keys.wKey.isPressed) input.y += 1;
            if (keys.sKey.isPressed) input.y -= 1;
            if (keys.aKey.isPressed) input.x -= 1;
            if (keys.dKey.isPressed) input.x += 1;
        }

        // WASD turns with the camera, so W always moves away from the camera
        Vector3 movement = CameraFollow.ControlRotation * new Vector3(input.x, 0, input.y).normalized;

        // Crouch while Left Ctrl is held. Only stand back up if there's room above.
        bool wantsCrouch = keys != null && keys.leftCtrlKey.isPressed;
        if (wantsCrouch && !IsCrouching) Crouch();
        else if (!wantsCrouch && IsCrouching && HasRoomToStand()) StandUp();

        if (IsGrounded && verticalSpeed < 0)
            verticalSpeed = -2f;

        // Remember jump presses for a moment, so pressing just before landing still works
        if (keys != null && keys.spaceKey.wasPressedThisFrame)
            jumpPressedTime = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool wantsJump = Time.time - jumpPressedTime <= jumpBufferTime;

        if (wantsJump && canJump)
        {
            float jumpScale = IsSlowed ? slowJumpMultiplier : 1f;
            verticalSpeed = Mathf.Sqrt(jumpHeight * jumpScale * -2f * gravity);
            lastGroundedTime = -999f; // prevent a double jump within the grace window
            jumpPressedTime = -999f;
            risingFromOwnJump = true;
        }

        // Let go of jump early for a smaller hop
        if (keys != null && keys.spaceKey.wasReleasedThisFrame && verticalSpeed > 0f && risingFromOwnJump)
        {
            verticalSpeed *= shortHopMultiplier;
            risingFromOwnJump = false;
        }
        if (verticalSpeed <= 0f) risingFromOwnJump = false;

        verticalSpeed += gravity * Time.deltaTime;

        IsSprinting = keys != null && keys.leftShiftKey.isPressed && movement.sqrMagnitude > 0.01f && !IsSlowed && !IsCrouching;
        float speedScale = IsSlowed ? slowMoveMultiplier : 1f;
        if (IsSprinting) speedScale *= sprintMultiplier;
        if (IsCrouching) speedScale *= crouchSpeedMultiplier;
        Vector3 targetVelocity = movement * moveSpeed * speedScale;

        // Water resistance: speed builds up and fades away instead of changing instantly
        bool onSlipperyGround = Time.frameCount - slipperyFrame <= 2;
        float change;
        if (onSlipperyGround) change = slipperyGrip;
        else if (movement.sqrMagnitude < 0.01f) change = waterDrag;
        else change = IsGrounded ? groundAcceleration : airAcceleration;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, change * Time.deltaTime);

        // Turn the diver to face the way they are moving
        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion facing = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }

        knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, knockbackDrag * Time.deltaTime);

        movement = horizontalVelocity + knockbackVelocity;
        movement.y = verticalSpeed;

        if (!IsGrounded) fallSpeed = Mathf.Min(fallSpeed, verticalSpeed);

        CollisionFlags flags = controller.Move(movement * Time.deltaTime);

        IsGrounded = (flags & CollisionFlags.Below) != 0;
        if (IsGrounded) lastGroundedTime = Time.time;

        // Small puff of sand when landing from a big fall
        // and a thud of camera shake, bigger the further you fell
        if (IsGrounded && !wasGrounded && fallSpeed < -9f)
        {
            DashKillable.Pop(transform.position + Vector3.down * 0.9f, new Color(0.85f, 0.8f, 0.65f));
            float impact = Mathf.Clamp01((-fallSpeed - 9f) / 10f);
            CameraFollow.Shake(0.08f + 0.12f * impact, 0.15f);
        }
        if (IsGrounded) fallSpeed = 0f;
        wasGrounded = IsGrounded;
    }

    // Used by jump pads (launch upwards) and respawning / air dash (pass 0 to stop falling)
    public void Launch(float upwardSpeed)
    {
        risingFromOwnJump = false;
        verticalSpeed = upwardSpeed;
    }

    // Used by PlayerHealth when hit: push sideways and pop up a little
    public void Knockback(Vector3 push, float upwardSpeed)
    {
        knockbackVelocity = push;
        risingFromOwnJump = false;
        verticalSpeed = Mathf.Max(verticalSpeed, upwardSpeed);
    }

    // Used when respawning, so you don't get pushed off the checkpoint
    public void ClearKnockback()
    {
        knockbackVelocity = Vector3.zero;
        horizontalVelocity = Vector3.zero;
    }

    // Squash down from the top, keeping the feet where they are
    void Crouch()
    {
        IsCrouching = true;
        SetHeight(crouchHeightScale);
    }

    void StandUp()
    {
        IsCrouching = false;
        SetHeight(1f);
    }

    void SetHeight(float scale)
    {
        float oldHeight = controller.height * transform.localScale.y;
        Vector3 size = transform.localScale;
        size.y = standingScaleY * scale;

        controller.enabled = false; // let us move the player directly
        transform.localScale = size;
        transform.position += Vector3.up * (controller.height * size.y - oldHeight) * 0.5f;
        controller.enabled = true;
    }

    // Is there space above the head to stand up again?
    bool HasRoomToStand()
    {
        float crouchedHeight = controller.height * transform.localScale.y;
        float standingHeight = controller.height * standingScaleY;
        Vector3 top = transform.position + Vector3.up * (crouchedHeight * 0.5f - 0.05f);
        return !Physics.SphereCast(top, controller.radius * 0.9f, Vector3.up, out _,
            standingHeight - crouchedHeight + 0.05f, ~0, QueryTriggerInteraction.Ignore);
    }

    // Called by PlayerPlatformContact every frame the player stands on a slippery platform
    public void SetOnSlipperyGround(float grip)
    {
        slipperyFrame = Time.frameCount;
        slipperyGrip = grip;
    }

    // Used by sticky trash: multiply speed and jump height for a few seconds
    public void ApplySlow(float moveMultiplier, float jumpMultiplier, float duration)
    {
        slowMoveMultiplier = moveMultiplier;
        slowJumpMultiplier = jumpMultiplier;
        slowUntil = Mathf.Max(slowUntil, Time.time + duration);
    }
}

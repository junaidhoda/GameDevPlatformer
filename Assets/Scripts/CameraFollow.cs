
using UnityEngine;
using UnityEngine.InputSystem;

// Follows the player from behind and above.
// The camera can be turned around the player with the Left / Right arrow keys,
// or by holding the left mouse button and moving the mouse.
// Movement and dashing follow the camera (see ControlRotation), and the
// signs in the level turn with it so they stay readable.
public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 5f;

    [Header("Turning the camera")]
    [Tooltip("Degrees per second when holding an arrow key")]
    public float keyTurnSpeed = 110f;
    [Tooltip("Degrees turned per pixel the mouse moves while the left button is held")]
    public float mouseTurnSpeed = 0.25f;
    [Tooltip("How quickly the camera catches up with the turn")]
    public float turnSmoothing = 10f;

    // How far the camera has been turned from its starting angle.
    // PlayerMovement and PlayerDash turn the WASD directions by this,
    // so W always means "away from the camera" the way it did at the start.
    public static Quaternion ControlRotation { get; private set; } = Quaternion.identity;

    private Vector3 offset;
    private Vector3 pivot;
    private Quaternion startRotation;
    private float targetYaw;
    private float yaw;

    private TextMesh[] signs;
    private Quaternion[] signRotations;

    // Camera shake (used by jump pads)
    private static float shakeStrength;
    private static float shakeEndTime;
    private static float shakeLength = 0.01f;

    void Start()
    {
        // Remember the camera's starting position relative to the player
        offset = transform.position - player.position;
        pivot = player.position;
        startRotation = transform.rotation;
        ControlRotation = Quaternion.identity;

        // Signs built into the level, so they can turn to face the camera
        signs = FindObjectsByType<TextMesh>(FindObjectsSortMode.None);
        signRotations = new Quaternion[signs.Length];
        for (int i = 0; i < signs.Length; i++)
            signRotations[i] = signs[i].transform.rotation;
    }

    // Shake the camera for a moment. Strength is how far it moves, in units.
    // A weaker shake never cuts a stronger one short.
    // Uses real time, so the camera keeps shaking during a hitstop freeze.
    public static void Shake(float strength, float duration)
    {
        float timeLeft = shakeEndTime - Time.unscaledTime;
        float current = timeLeft > 0f ? shakeStrength * (timeLeft / shakeLength) : 0f;
        if (strength < current) return;

        shakeStrength = strength;
        shakeLength = Mathf.Max(0.01f, duration);
        shakeEndTime = Time.unscaledTime + duration;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // paused / menu open

        Keyboard keys = Keyboard.current;
        if (keys != null)
        {
            if (keys.leftArrowKey.isPressed) targetYaw += keyTurnSpeed * Time.deltaTime;
            if (keys.rightArrowKey.isPressed) targetYaw -= keyTurnSpeed * Time.deltaTime;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.isPressed)
            targetYaw += mouse.delta.ReadValue().x * mouseTurnSpeed;
    }

    void LateUpdate()
    {
        // Ease the turn so the camera glides round instead of snapping
        yaw = Mathf.Lerp(yaw, targetYaw, 1f - Mathf.Exp(-turnSmoothing * Time.deltaTime));
        Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
        ControlRotation = turn;

        // Follow the player while keeping the same camera angle
        pivot = Vector3.Lerp(pivot, player.position, smoothSpeed * Time.deltaTime);

        // Shake fades out over its duration
        Vector3 shake = Vector3.zero;
        float timeLeft = shakeEndTime - Time.unscaledTime;
        if (timeLeft > 0f && Time.timeScale > 0f) // no shaking behind the pause / game over menus
            shake = Random.insideUnitSphere * shakeStrength * (timeLeft / shakeLength);

        transform.position = pivot + turn * offset + shake;
        transform.rotation = turn * startRotation;

        for (int i = 0; i < signs.Length; i++)
            if (signs[i] != null) signs[i].transform.rotation = turn * signRotations[i];
    }
}

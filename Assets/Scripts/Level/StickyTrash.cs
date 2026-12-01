using UnityEngine;

// A pile of sticky rubbish. Two kinds:
// - Weight: gums up the diver's suit. For a few seconds they walk slower and
//   can't jump as high (too low to climb a step).
// - Vision: a cloud of muck covers the visor and the screen goes dark and
//   blurry for a few seconds (see VisionMurk). Drawn darker so it can be told apart.
// Needs a trigger collider.
public class StickyTrash : MonoBehaviour
{
    public enum Effect { Weight, Vision }
    public Effect effect = Effect.Weight;

    [Header("Weight")]
    [Range(0.1f, 1f)] public float moveMultiplier = 0.45f;
    [Range(0.1f, 1f)] public float jumpMultiplier = 0.5f;
    public float stickTime = 3f;

    [Header("Vision")]
    public float blindTime = 3.5f;
    public Color visionTrashColour = new Color(0.12f, 0.1f, 0.08f);

    private float nextVisionTime;

    void Start()
    {
        if (effect != Effect.Vision) return;

        // Darker, oily look for the vision kind
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.material.color = Color.Lerp(r.material.color, visionTrashColour, 0.75f);
    }

    void OnTriggerEnter(Collider other) { Stick(other); }
    void OnTriggerStay(Collider other) { Stick(other); }

    void Stick(Collider other)
    {
        PlayerMovement movement = other.GetComponent<PlayerMovement>();
        if (movement == null) return;

        if (effect == Effect.Weight)
        {
            movement.ApplySlow(moveMultiplier, jumpMultiplier, stickTime);
            HUDMessage.Show("STUCK IN STICKY TRASH!", 1f, new Color(0.95f, 0.8f, 0.35f));
        }
        else if (Time.time >= nextVisionTime)
        {
            nextVisionTime = Time.time + 1f; // don't restart the effect every frame
            VisionMurk.Show(blindTime);
            HUDMessage.Show("TRASH ON YOUR VISOR!", 1.2f, new Color(0.75f, 0.7f, 0.55f));
        }
    }
}

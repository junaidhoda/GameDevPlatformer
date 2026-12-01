using UnityEngine;

// Invisible area on a safe platform. When the player walks in, this spot
// becomes the place they come back to after falling.
// Place the object about 1.2 units above the platform surface.
// A ring on the platform shows where the checkpoint is: dim until it's reached,
// then it glows (and the last checkpoint goes dim again).
public class RespawnPoint : MonoBehaviour
{
    public Color dimColour = new Color(0.25f, 0.45f, 0.55f);
    public Color activeColour = new Color(0.3f, 1f, 0.85f);

    static RespawnPoint current;

    private Renderer ring;

    void Start()
    {
        // Flat disc on the platform surface, no collision
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(disc.GetComponent<Collider>());
        disc.name = "CheckpointRing";
        disc.transform.SetParent(transform, false);
        disc.transform.localPosition = new Vector3(0f, -1.17f, 0f);
        disc.transform.localScale = new Vector3(1.6f, 0.02f, 1.6f);
        ring = disc.GetComponent<Renderer>();
        ring.material.color = dimColour;
    }

    void Update()
    {
        if (ring == null) return;

        // Gentle pulse while this is the active checkpoint
        if (current == this)
        {
            float pulse = 0.85f + 0.15f * Mathf.Sin(Time.time * 4f);
            ring.material.color = activeColour * pulse;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null) return;
        KillZone.SetRespawn(transform.position);
        Activate();
    }

    void Activate()
    {
        if (current == this) return;

        if (current != null && current.ring != null) current.ring.material.color = current.dimColour;
        current = this;
        if (ring != null) DashKillable.Pop(ring.transform.position + Vector3.up * 0.3f, activeColour);
    }
}

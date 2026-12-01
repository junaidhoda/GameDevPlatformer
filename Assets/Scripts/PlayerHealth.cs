
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Slider healthBar;
    public TextMeshProUGUI healthText;

    [Tooltip("After a hit, the player can't be hurt again for this long")]
    public float hitSafeTime = 0.6f;
    public Color hitColour = new Color(1f, 0.25f, 0.25f);

    [Header("Hit feel")]
    [Tooltip("How hard a hit pushes the diver away from whatever hurt them")]
    public float knockbackStrength = 7f;
    [Tooltip("Small hop upwards when hit")]
    public float knockbackUp = 4f;
    [Tooltip("Tiny freeze when hit, so the hit really lands")]
    public float hitStopTime = 0.08f;
    public Color screenFlashColour = new Color(1f, 0.1f, 0.1f);

    private float lastHitTime = -999f;
    private Renderer bodyRenderer;

    void Start()
    {
        bodyRenderer = GetComponent<Renderer>();
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;

        UpdateHealthUI();
    }

    // hitFrom: where the hit came from, so the diver is knocked away from it.
    // Leave it out for damage with no source (running out of air, falling).
    public void TakeDamage(int damage, Vector3? hitFrom = null)
    {
        // No damage while dashing
        PlayerDash dash = GetComponent<PlayerDash>();
        if (dash != null && dash.IsInvulnerable) return;

        // Stops two things hitting at once from taking a huge chunk of health
        if (Time.time - lastHitTime < hitSafeTime) return;
        lastHitTime = Time.time;

        if (bodyRenderer != null && currentHealth > 0) StartCoroutine(HitFlash());

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        UpdateHealthUI();
        HitFeel(hitFrom);

        Debug.Log("Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Game Over!");
        }
    }

    void HitFeel(Vector3? hitFrom)
    {
        bool dead = currentHealth <= 0;

        GameFeel.HitStop(hitStopTime);
        CameraFollow.Shake(dead ? 0.5f : 0.3f, 0.3f);
        GameFeel.Flash(screenFlashColour, dead ? 0.85f : 0.55f, 0.45f);

        if (!hitFrom.HasValue || dead) return;

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement == null) return;

        Vector3 away = transform.position - hitFrom.Value;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = -transform.forward;
        movement.Knockback(away.normalized * knockbackStrength, knockbackUp);
    }

    public void Heal(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthUI();
    }

    IEnumerator HitFlash()
    {
        Color before = bodyRenderer.material.color;
        for (int i = 0; i < 3; i++)
        {
            bodyRenderer.material.color = hitColour;
            yield return new WaitForSeconds(0.08f);
            bodyRenderer.material.color = before;
            yield return new WaitForSeconds(0.08f);
        }
    }

    void UpdateHealthUI()
    {
        healthBar.value = currentHealth;
        healthText.text = currentHealth + " / " + maxHealth + " HP";
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Game feel helpers from the polish pass:
// - HitStop: freezes the game for a split second on big hits, so they feel heavy
// - Flash:   tints the edges of the screen for a moment (red when hurt, cyan when dashing)
// It creates itself the first time it's used, so nothing needs adding to the scenes.
public class GameFeel : MonoBehaviour
{
    // Time scale during a hitstop. Not exactly 0, so it can be told apart from the
    // pause / game over / level complete menus, which set the time scale to 0.
    const float HitStopScale = 0.02f;

    static GameFeel instance;

    private Coroutine hitStopRoutine;
    private float hitStopUntil; // real time

    private Image flashImage;
    private Color flashColour;
    private float flashAlpha;
    private float flashFadeSpeed;

    static GameFeel Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameObject("GameFeel").AddComponent<GameFeel>();
                instance.BuildFlash();
            }
            return instance;
        }
    }

    // ---------- Hitstop ----------

    public static void HitStop(float duration)
    {
        if (duration <= 0f) return;
        if (Time.timeScale == 0f) return; // a menu is open

        GameFeel feel = Instance;
        feel.hitStopUntil = Mathf.Max(feel.hitStopUntil, Time.unscaledTime + duration);
        if (feel.hitStopRoutine == null)
            feel.hitStopRoutine = feel.StartCoroutine(feel.HitStopRoutine());
    }

    IEnumerator HitStopRoutine()
    {
        Time.timeScale = HitStopScale;

        while (Time.unscaledTime < hitStopUntil)
        {
            // A menu (pause, game over) took over the time scale, so leave it alone
            if (Time.timeScale != HitStopScale) break;
            yield return null;
        }

        if (Time.timeScale == HitStopScale) Time.timeScale = 1f;
        hitStopRoutine = null;
    }

    // ---------- Screen flash ----------

    // strength: how strong the tint starts (0 to 1). duration: seconds to fade out.
    public static void Flash(Color colour, float strength, float duration)
    {
        GameFeel feel = Instance;

        // A weaker flash doesn't cover up a stronger one that is still showing
        if (strength < feel.flashAlpha) return;

        feel.flashColour = colour;
        feel.flashAlpha = strength;
        feel.flashFadeSpeed = strength / Mathf.Max(0.01f, duration);
    }

    void Update()
    {
        if (flashImage == null || flashAlpha <= 0f) return;

        flashAlpha = Mathf.Max(0f, flashAlpha - flashFadeSpeed * Time.unscaledDeltaTime);
        flashImage.color = new Color(flashColour.r, flashColour.g, flashColour.b, flashAlpha);
    }

    void OnDestroy()
    {
        // Never leave the game stuck in slow motion (e.g. a scene change mid-freeze)
        if (Time.timeScale == HitStopScale) Time.timeScale = 1f;
        if (instance == this) instance = null;
    }

    void BuildFlash()
    {
        GameObject canvasObject = new GameObject("ScreenFlash");
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 4; // under the HUD (5), so the numbers stay readable

        GameObject imageObject = new GameObject("Flash", typeof(RectTransform));
        imageObject.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = (RectTransform)imageObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        flashImage = imageObject.AddComponent<Image>();
        flashImage.sprite = MakeVignette();
        flashImage.raycastTarget = false;
        flashImage.color = Color.clear;
    }

    // White at the edges, see-through in the middle, so the flash frames the screen
    static Sprite MakeVignette()
    {
        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.2f, distance));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}

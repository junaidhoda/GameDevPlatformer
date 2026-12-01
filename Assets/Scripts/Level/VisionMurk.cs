using UnityEngine;
using UnityEngine.UI;

// Covers the screen in murky water for a few seconds: the screen darkens and
// soft blotches of muck drift over it, so the player can only half see.
// Used by vision trash (StickyTrash). Creates itself the first time it's used.
public class VisionMurk : MonoBehaviour
{
    static VisionMurk instance;

    const int BlobCount = 9;
    const float FadeIn = 0.25f;
    const float FadeOut = 1.2f;

    private CanvasGroup group;
    private RectTransform[] blobs;
    private Vector2[] blobStart;
    private float[] blobSpeed;
    private float endTime;

    public static void Show(float duration)
    {
        if (instance == null) instance = new GameObject("VisionMurk").AddComponent<VisionMurk>();
        instance.endTime = Mathf.Max(instance.endTime, Time.time + duration);
    }

    void Awake()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 4; // above the world, under the HUD text

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        // Dark wash over the whole screen
        Image wash = NewImage("Wash", null, new Color(0.08f, 0.1f, 0.06f, 0.55f));
        wash.rectTransform.anchorMin = Vector2.zero;
        wash.rectTransform.anchorMax = Vector2.one;
        wash.rectTransform.offsetMin = wash.rectTransform.offsetMax = Vector2.zero;

        // Soft blotches of muck
        Sprite soft = SoftCircle();
        blobs = new RectTransform[BlobCount];
        blobStart = new Vector2[BlobCount];
        blobSpeed = new float[BlobCount];
        for (int i = 0; i < BlobCount; i++)
        {
            Image blob = NewImage("Muck" + i, soft, new Color(0.14f, 0.13f, 0.08f, 0.9f));
            float size = Random.Range(500f, 900f);
            blob.rectTransform.sizeDelta = new Vector2(size, size * Random.Range(0.7f, 1f));
            blobStart[i] = new Vector2(Random.Range(-800f, 800f), Random.Range(-450f, 450f));
            blobSpeed[i] = Random.Range(0.3f, 0.7f);
            blobs[i] = blob.rectTransform;
        }
    }

    void Update()
    {
        float now = Time.time;
        float alpha;
        if (now < endTime) alpha = Mathf.MoveTowards(group.alpha, 1f, Time.deltaTime / FadeIn);
        else alpha = Mathf.MoveTowards(group.alpha, 0f, Time.deltaTime / FadeOut);
        group.alpha = alpha;
        if (alpha <= 0f) return;

        // Muck slowly drifts around
        for (int i = 0; i < blobs.Length; i++)
        {
            float t = now * blobSpeed[i] + i;
            blobs[i].anchoredPosition = blobStart[i] + new Vector2(Mathf.Sin(t) * 60f, Mathf.Cos(t * 0.8f) * 40f);
        }
    }

    Image NewImage(string name, Sprite sprite, Color colour)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        Image image = go.AddComponent<Image>();
        image.sprite = sprite;
        image.color = colour;
        image.raycastTarget = false;
        return image;
    }

    // A white circle that fades out towards its edge, made in code
    static Sprite SoftCircle()
    {
        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float fade = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, fade * fade));
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}

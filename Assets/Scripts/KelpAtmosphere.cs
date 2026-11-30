
using UnityEngine;

public class KelpAtmosphere : MonoBehaviour
{
    public Color kelpColor = new Color(0.08f, 0.32f, 0.25f);
    public float fogStart = 8f;
    public float fogEnd = 45f;

    private bool originalFog;
    private Color originalFogColor;
    private FogMode originalFogMode;
    private float originalFogStart;
    private float originalFogEnd;

    private Camera mainCamera;
    private Color originalBackground;
    private CameraClearFlags originalClearFlags;

    private bool atmosphereActive = false;

    void Start()
    {
        mainCamera = Camera.main;

        originalFog = RenderSettings.fog;
        originalFogColor = RenderSettings.fogColor;
        originalFogMode = RenderSettings.fogMode;
        originalFogStart = RenderSettings.fogStartDistance;
        originalFogEnd = RenderSettings.fogEndDistance;

        if (mainCamera != null)
        {
            originalBackground = mainCamera.backgroundColor;
            originalClearFlags = mainCamera.clearFlags;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            ActivateKelpAtmosphere();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            RestoreAtmosphere();
        }
    }

    void ActivateKelpAtmosphere()
    {
        atmosphereActive = true;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = kelpColor;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;

        if (mainCamera != null)
        {
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = kelpColor;
        }
    }

    void RestoreAtmosphere()
    {
        if (!atmosphereActive) return;

        atmosphereActive = false;

        RenderSettings.fog = originalFog;
        RenderSettings.fogColor = originalFogColor;
        RenderSettings.fogMode = originalFogMode;
        RenderSettings.fogStartDistance = originalFogStart;
        RenderSettings.fogEndDistance = originalFogEnd;

        if (mainCamera != null)
        {
            mainCamera.backgroundColor = originalBackground;
            mainCamera.clearFlags = originalClearFlags;
        }
    }

    void OnDisable()
    {
        RestoreAtmosphere();
    }
}

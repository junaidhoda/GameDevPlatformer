
using UnityEngine;
using System.Collections.Generic;

public class LevelThemeGenerator : MonoBehaviour
{
    public int decorationsPerLevel = 35;
    public float minDistance = 4f;
    public float maxDistance = 10f;

    [ContextMenu("Generate Level Themes")]
    public void GenerateThemes()
    {
        GenerateLevel("Level2", true);
        GenerateLevel("Level3", false);

        Debug.Log("Level decorations generated!");
    }

    void GenerateLevel(string levelName, bool kelpTheme)
    {
        GameObject level = GameObject.Find("Levels2And3/" + levelName);

        if (level == null)
        {
            Debug.LogWarning("Could not find " + levelName);
            return;
        }

        Transform old = level.transform.Find("GeneratedDecorations");

        if (old != null)
            DestroyImmediate(old.gameObject);

        GameObject folder = new GameObject("GeneratedDecorations");
        folder.transform.SetParent(level.transform, false);

        List<Renderer> platforms = new List<Renderer>();

        foreach (Renderer r in level.GetComponentsInChildren<Renderer>())
        {
            if (r.gameObject.GetComponent<Collider>() != null &&
    r.gameObject.name != "Treasure" &&
    !r.gameObject.name.ToLower().Contains("jellyfish"))
            {
                platforms.Add(r);
            }
        }

        if (platforms.Count == 0)
        {
            Debug.LogWarning("No platforms found in " + levelName);
            return;
        }

        Random.InitState(kelpTheme ? 1234 : 5678);

        for (int i = 0; i < decorationsPerLevel; i++)
        {
            Renderer platform = platforms[Random.Range(0, platforms.Count)];

            Vector3 centre = platform.bounds.center;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(minDistance, maxDistance);

            Vector3 pos = centre + new Vector3(
                Mathf.Cos(angle) * distance,
                -Random.Range(3f, 7f),
                Mathf.Sin(angle) * distance
            );

            if (kelpTheme)
            {
                if (i % 3 == 0)
                    CreateRock(folder.transform, pos);
                else
                    CreateKelp(folder.transform, pos);
            }
            else
            {
                if (i % 3 == 0)
                    CreateBarrel(folder.transform, pos);
                else
                    CreateWreckage(folder.transform, pos);
            }
        }
    }

    GameObject MakeShape(
        PrimitiveType type,
        string name,
        Transform parent,
        Vector3 position,
        Vector3 scale,
        Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = scale;

        Collider col = obj.GetComponent<Collider>();
        if (col != null) DestroyImmediate(col);

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        obj.GetComponent<Renderer>().sharedMaterial = mat;

        return obj;
    }

    void CreateKelp(Transform parent, Vector3 pos)
    {
        float height = Random.Range(3f, 7f);

        GameObject kelp = MakeShape(
            PrimitiveType.Cylinder,
            "Tall Seaweed",
            parent,
            pos + Vector3.up * height / 2f,
            new Vector3(0.15f, height / 2f, 0.15f),
            new Color(0.08f, Random.Range(0.3f, 0.6f), 0.2f)
        );

        kelp.transform.rotation = Quaternion.Euler(
            Random.Range(-12f, 12f), 0,
            Random.Range(-12f, 12f)
        );
    }

    void CreateRock(Transform parent, Vector3 pos)
    {
        MakeShape(
            PrimitiveType.Sphere,
            "Underwater Rock",
            parent,
            pos,
            new Vector3(
                Random.Range(2f, 4f),
                Random.Range(1f, 2f),
                Random.Range(2f, 4f)
            ),
            new Color(0.12f, 0.24f, 0.25f)
        );
    }

    void CreateWreckage(Transform parent, Vector3 pos)
    {
        GameObject beam = MakeShape(
            PrimitiveType.Cube,
            "Broken Ship Beam",
            parent,
            pos,
            new Vector3(0.6f, 0.5f, Random.Range(4f, 9f)),
            new Color(0.32f, 0.17f, 0.09f)
        );

        beam.transform.rotation = Quaternion.Euler(
            Random.Range(-30f, 30f),
            Random.Range(0f, 360f),
            Random.Range(-30f, 30f)
        );
    }

    void CreateBarrel(Transform parent, Vector3 pos)
    {
        MakeShape(
            PrimitiveType.Cylinder,
            "Shipwreck Barrel",
            parent,
            pos,
            new Vector3(1f, 0.8f, 1f),
            new Color(0.4f, 0.22f, 0.1f)
        );
    }
}

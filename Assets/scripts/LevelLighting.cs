using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Serializable per-scene lighting preset (row 0 = MainMenu, rows 1-5 = Level01..Level05).
/// </summary>
[Serializable]
public struct LevelLook
{
    public string mood;
    public Color sunColor;
    public float sunIntensity;
    public Color ambientColor;
    public Color fogColor;
    public float fogDensity;
}

/// <summary>
/// Applies the active scene's LevelLook in Awake using Flat ambient and ExponentialSquared fog.
/// </summary>
public class LevelLighting : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] LevelLook[] looks = DefaultLooks();

    public Light Sun => sun;
    public float TargetSunIntensity { get; private set; }

    void Awake()
    {
        if (looks == null || looks.Length == 0)
            looks = DefaultLooks();

        int idx = SceneManager.GetActiveScene().buildIndex;
        if (idx < 0 || idx >= looks.Length)
            idx = 0;

        LevelLook look = looks[idx];
        TargetSunIntensity = look.sunIntensity;

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambientColor;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fogColor;
        RenderSettings.fogDensity = look.fogDensity;

        if (sun == null)
            sun = RenderSettings.sun;
        if (sun == null)
            sun = FindFirstObjectByType<Light>();

        if (sun != null)
        {
            sun.color = look.sunColor;
            sun.intensity = look.sunIntensity;
        }
    }

    public void SetSunIntensity(float intensity)
    {
        if (sun != null)
            sun.intensity = intensity;
    }

    public static LevelLook[] DefaultLooks()
    {
        return new LevelLook[]
        {
            new LevelLook
            {
                mood = "clear",
                sunColor = Hex("#FFFFFF"),
                sunIntensity = 0.60f,
                ambientColor = Hex("#4A5568"),
                fogColor = Color.black,
                fogDensity = 0.000f
            },
            new LevelLook
            {
                mood = "crisp",
                sunColor = Hex("#FFF7E6"),
                sunIntensity = 1.10f,
                ambientColor = Hex("#3E5266"),
                fogColor = Hex("#C8DCEB"),
                fogDensity = 0.000f
            },
            new LevelLook
            {
                mood = "amber",
                sunColor = Hex("#FFC988"),
                sunIntensity = 0.90f,
                ambientColor = Hex("#3A2D38"),
                fogColor = Hex("#6E5648"),
                fogDensity = 0.006f
            },
            new LevelLook
            {
                mood = "hazy",
                sunColor = Hex("#FF9B6A"),
                sunIntensity = 0.58f,
                ambientColor = Hex("#2B2538"),
                fogColor = Hex("#4A3844"),
                fogDensity = 0.014f
            },
            new LevelLook
            {
                mood = "moody",
                sunColor = Hex("#7EA6E0"),
                sunIntensity = 0.28f,
                ambientColor = Hex("#162033"),
                fogColor = Hex("#1A2639"),
                fogDensity = 0.022f
            },
            new LevelLook
            {
                mood = "dramatic",
                sunColor = Hex("#FFD0A8"),
                sunIntensity = 0.48f,
                ambientColor = Hex("#231C2B"),
                fogColor = Hex("#362638"),
                fogDensity = 0.028f
            }
        };
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}

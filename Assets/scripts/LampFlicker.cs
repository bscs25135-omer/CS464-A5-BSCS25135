using UnityEngine;

/// <summary>
/// Smooth deterministic lamp flicker driven by Perlin noise (zero allocations in Update).
/// </summary>
[RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    [SerializeField] float baseIntensity = 2.4f;
    [SerializeField] float amplitude = 0.35f;
    [SerializeField] float speed = 4.5f;
    [SerializeField] float seed = 13.7f;

    Light targetLight;

    void Awake()
    {
        targetLight = GetComponent<Light>();
        if (targetLight != null && baseIntensity <= 0f)
            baseIntensity = targetLight.intensity;
    }

    void Update()
    {
        if (targetLight == null) return;
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        targetLight.intensity = Mathf.Max(0f, baseIntensity + noise * amplitude);
    }
}

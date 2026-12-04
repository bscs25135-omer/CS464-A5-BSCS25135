using System.Collections;
using UnityEngine;

/// <summary>
/// Non-blocking level intro: ramps sun intensity 0 -> target over 1.5 s and opens the door at 0.9 s.
/// </summary>
public class LevelIntro : MonoBehaviour
{
    [SerializeField] LevelLighting levelLighting;
    [SerializeField] DoorController door;
    [SerializeField] float sunRampSeconds = 1.5f;
    [SerializeField] float doorAtSeconds = 0.9f;

    void Start()
    {
        if (levelLighting == null)
            levelLighting = FindFirstObjectByType<LevelLighting>();
        if (door == null)
            door = FindFirstObjectByType<DoorController>();

        if (levelLighting != null)
        {
            levelLighting.SetSunIntensity(0f);
            StartCoroutine(RampSun());
        }

        if (door != null)
        {
            StartCoroutine(OpenDoorAfterDelay());
        }
    }

    IEnumerator RampSun()
    {
        float target = levelLighting.TargetSunIntensity;
        float elapsed = 0f;
        while (elapsed < sunRampSeconds)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / sunRampSeconds);
            levelLighting.SetSunIntensity(Mathf.SmoothStep(0f, target, t));
            yield return null;
        }
        levelLighting.SetSunIntensity(target);
    }

    IEnumerator OpenDoorAfterDelay()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true);
    }
}

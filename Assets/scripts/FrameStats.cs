using System.Text;
using Unity.Profiling;
using UnityEngine;
using TMPro;

/// <summary>
/// Development-build HUD overlay displaying frame time (ms), Batches Count, and GC Allocated In Frame.
/// Updates 4 times per second using a reused StringBuilder with zero per-frame allocations.
/// </summary>
public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text statsText;
    [SerializeField] float updateInterval = 0.25f;

    ProfilerRecorder batchesRecorder;
    ProfilerRecorder gcRecorder;
    readonly StringBuilder sb = new StringBuilder(96);
    float timer;
    float accumMs;
    int accumFrames;

    void Awake()
    {
        if (!Debug.isDebugBuild)
        {
            gameObject.SetActive(false);
            return;
        }

        if (statsText == null)
            statsText = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        if (!Debug.isDebugBuild) return;
        batchesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batchesRecorder.Dispose();
        gcRecorder.Dispose();
    }

    void Update()
    {
        if (!Debug.isDebugBuild || statsText == null) return;

        accumMs += Time.unscaledDeltaTime * 1000f;
        accumFrames++;
        timer += Time.unscaledDeltaTime;

        if (timer < updateInterval) return;

        float avgMs = accumFrames > 0 ? accumMs / accumFrames : 0f;
        long batches = batchesRecorder.Valid ? batchesRecorder.LastValue : 0;
        long gcBytes = gcRecorder.Valid ? gcRecorder.LastValue : 0;

        sb.Clear();
        sb.Append("Frame: ");
        AppendOneDecimal(sb, avgMs);
        sb.Append(" ms\nBatches: ");
        sb.Append(batches);
        sb.Append("\nGC: ");
        sb.Append(gcBytes);
        sb.Append(" B");

        statsText.SetText(sb);

        timer = 0f;
        accumMs = 0f;
        accumFrames = 0;
    }

    static void AppendOneDecimal(StringBuilder target, float value)
    {
        int tenths = Mathf.RoundToInt(value * 10f);
        target.Append(tenths / 10);
        target.Append('.');
        target.Append(Mathf.Abs(tenths % 10));
    }
}

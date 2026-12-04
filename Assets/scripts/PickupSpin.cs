using UnityEngine;

/// <summary>
/// Lightweight procedural spin and sine-wave bob for coins and pickups (zero allocations).
/// </summary>
public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;
    [SerializeField] float bobPhase;

    Vector3 baseLocalPos;

    void Awake()
    {
        if (visual == null) visual = transform;
        baseLocalPos = visual.localPosition;
    }

    public void SetPhase(float phase) => bobPhase = phase;

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float y = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = new Vector3(baseLocalPos.x, baseLocalPos.y + y, baseLocalPos.z);
    }
}

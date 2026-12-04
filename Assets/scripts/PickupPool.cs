using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stack-based object pool for PickupSpin instances, prewarmed at Start to avoid Instantiate/Destroy spikes.
/// </summary>
public class PickupPool : MonoBehaviour
{
    [SerializeField] PickupSpin prefab;
    [SerializeField] int prewarmCount = 12;

    readonly Stack<PickupSpin> free = new Stack<PickupSpin>();

    void Start()
    {
        if (prefab == null) return;
        for (int i = 0; i < prewarmCount; i++)
        {
            PickupSpin item = Make();
            item.gameObject.SetActive(false);
            free.Push(item);
        }
    }

    PickupSpin Make()
    {
        PickupSpin item = Instantiate(prefab, transform);
        return item;
    }

    public PickupSpin Rent(Vector3 position, float phase = 0f)
    {
        PickupSpin item = free.Count > 0 ? free.Pop() : Make();
        item.transform.SetPositionAndRotation(position, Quaternion.identity);
        item.SetPhase(phase);
        item.gameObject.SetActive(true);
        return item;
    }

    public void Return(PickupSpin item)
    {
        if (item == null) return;
        item.gameObject.SetActive(false);
        free.Push(item);
    }
}

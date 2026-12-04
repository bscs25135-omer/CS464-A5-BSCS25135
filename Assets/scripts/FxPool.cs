using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight pool for one-shot pickup VFX so collecting coins/pickups never allocates via Instantiate/Destroy.
/// </summary>
public class FxPool : MonoBehaviour
{
    static readonly Dictionary<GameObject, Stack<GameObject>> Pools = new Dictionary<GameObject, Stack<GameObject>>();

    public static void Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;

#if A5_BEFORE
        Instantiate(prefab, position, Quaternion.identity);
#else
        if (!Pools.TryGetValue(prefab, out Stack<GameObject> stack))
        {
            stack = new Stack<GameObject>();
            Pools[prefab] = stack;
        }

        GameObject fx = null;
        while (stack.Count > 0 && fx == null)
            fx = stack.Pop();

        if (fx == null)
        {
            fx = Instantiate(prefab, position, Quaternion.identity);
            PooledFxReturn ret = fx.GetComponent<PooledFxReturn>();
            if (ret == null) ret = fx.AddComponent<PooledFxReturn>();
            ret.Init(stack);
        }
        else
        {
            fx.transform.SetPositionAndRotation(position, Quaternion.identity);
            fx.SetActive(true);
        }

        if (fx.TryGetComponent(out ParticleSystem ps))
            ps.Play(true);
#endif
    }

    public static void ClearAll()
    {
        Pools.Clear();
    }
}

public class PooledFxReturn : MonoBehaviour
{
    Stack<GameObject> pool;
    ParticleSystem ps;
    float disableAt;

    public void Init(Stack<GameObject> ownerPool)
    {
        pool = ownerPool;
        ps = GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        float life = ps != null ? ps.main.duration + ps.main.startLifetime.constantMax : 1.0f;
        disableAt = Time.time + life;
    }

    void Update()
    {
        if (Time.time >= disableAt)
        {
            gameObject.SetActive(false);
            if (pool != null) pool.Push(gameObject);
        }
    }
}

using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] GameObject fxPrefab;
    [SerializeField] AudioClip clip;

    bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        Collect();
    }

    public void Collect()
    {
        if (collected) return;
        collected = true;

        FxPool.Spawn(fxPrefab, transform.position);

        if (SfxPlayer.Instance != null && clip != null)
        {
            SfxPlayer.Instance.Play(clip);
        }

#if A5_BEFORE
        Destroy(gameObject);
#else
        gameObject.SetActive(false);
#endif
    }
}

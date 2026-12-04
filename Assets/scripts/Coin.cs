using UnityEngine;

public enum CoinType { Normal, Red, Blue }

public class Coin : MonoBehaviour
{
    [SerializeField] CoinType type = CoinType.Normal;
    [SerializeField] int value = 1;
    [SerializeField] GameObject fxPrefab;
    [SerializeField] AudioClip clip;
    bool collected;
    PickupPool ownerPool;
    PickupSpin spin;

    void Awake() => spin = GetComponent<PickupSpin>();

    public void SetOwnerPool(PickupPool pool) => ownerPool = pool;

    public void ResetCoin()
    {
        collected = false;
        gameObject.SetActive(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;

        FxPool.Spawn(fxPrefab, transform.position);

        if (SfxPlayer.Instance != null && clip != null)
        {
            SfxPlayer.Instance.Play(clip);
        }

        if (GameManager.Instance != null)
        {
            switch (type)
            {
                case CoinType.Normal: GameManager.Instance.AddScore(value); break;
                case CoinType.Red: GameManager.Instance.CollectRedCoin(other.transform.position); break;
                case CoinType.Blue: GameManager.Instance.CollectBlueCoin(); break;
            }
        }

#if !A5_BEFORE
        if (ownerPool != null && spin != null)
        {
            collected = false;
            ownerPool.Return(spin);
            return;
        }
#endif
        gameObject.SetActive(false);
    }
}

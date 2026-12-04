using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Controls a hinged door via Animator bool "Open" and plays audio solely from Animation Events.
/// </summary>
public class DoorController : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] float interactRange = 3f;
    [SerializeField] float closeDelay = 1.5f;
    [SerializeField] AudioClip doorOpenClip;
    [SerializeField] AudioClip doorShutClip;

    public bool IsOpen { get; private set; }

    Transform player;
    AudioSource localSource;
    float leftAt = -1f;
    float rangeSqr;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        localSource = GetComponent<AudioSource>();
        rangeSqr = interactRange * interactRange;
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        if (animator != null)
            animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (PauseMenu.IsPaused || player == null) return;

        Vector3 d = player.position - transform.position;
        d.y = 0f;
        bool inRange = d.sqrMagnitude <= rangeSqr;

        if (inRange)
        {
            leftAt = -1f;
            if (WasInteractPressed())
                SetOpen(!IsOpen);
        }
        else if (IsOpen)
        {
            if (leftAt < 0f)
                leftAt = Time.time;
            else if (Time.time - leftAt >= closeDelay)
                SetOpen(false);
        }
    }

    static bool WasInteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER || !ENABLE_INPUT_SYSTEM
        if (Input.GetKeyDown(KeyCode.E))
            return true;
#endif
        return false;
    }

    /// <summary>
    /// Invoked exclusively by Animation Events on Door_Open (0.02 s) and Door_Close (0.58 s).
    /// </summary>
    public void PlayDoorSound(string id)
    {
        AudioClip clip = id == "door-open" ? doorOpenClip : (id == "door-shut" ? doorShutClip : null);
        if (clip == null) return;

        if (SfxPlayer.Instance != null)
            SfxPlayer.Instance.Play(clip);
        else if (localSource != null)
            localSource.PlayOneShot(clip);
    }
}

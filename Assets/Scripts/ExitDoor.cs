using UnityEngine;

/// <summary>
/// The level exit. It is red/locked until five coins are collected, then turns green.
/// Touching it while unlocked asks the GameManager to trigger victory.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ExitDoor : MonoBehaviour
{
    [SerializeField] private Color lockedColor = new Color(0.85f, 0.2f, 0.2f);
    [SerializeField] private Color unlockedColor = new Color(0.2f, 0.85f, 0.3f);

    private SpriteRenderer doorRenderer;
    private GameManager manager;

    public bool IsUnlocked => GameManager.Instance != null && GameManager.Instance.IsExitUnlocked;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        doorRenderer = GetComponentInChildren<SpriteRenderer>();

        manager = GameManager.Instance;
        if (manager != null)
        {
            manager.ExitUnlocked += RefreshVisual;
        }

        RefreshVisual();
    }

    private void OnDestroy()
    {
        if (manager != null)
        {
            manager.ExitUnlocked -= RefreshVisual;
        }
    }

    /// <summary>Colours the door green when unlocked, red when locked.</summary>
    public void RefreshVisual()
    {
        if (doorRenderer != null)
        {
            doorRenderer.color = IsUnlocked ? unlockedColor : lockedColor;
        }
    }

    /// <summary>Player enters the door. Returns true if this triggered victory.</summary>
    public bool TryEnter()
    {
        if (GameManager.Instance == null)
        {
            return false;
        }

        return GameManager.Instance.TryWin();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            TryEnter();
        }
    }

    // Stay covers the case where the exit unlocks while the player is already inside it.
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            TryEnter();
        }
    }
}

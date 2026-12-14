using UnityEngine;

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

    public void RefreshVisual()
    {
        if (doorRenderer != null)
        {
            doorRenderer.color = IsUnlocked ? unlockedColor : lockedColor;
        }
    }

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

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            TryEnter();
        }
    }
}

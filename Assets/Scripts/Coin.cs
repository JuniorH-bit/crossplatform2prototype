using UnityEngine;

/// <summary>
/// A collectable coin. Uses a trigger collider: when the player touches it,
/// the coin tells the GameManager to add score, then removes itself.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 3f;

    public int ScoreValue => scoreValue;
    public bool IsCollected { get; private set; }

    private Collider2D coinCollider;
    private Vector3 startPosition;

    private void Awake()
    {
        coinCollider = GetComponent<Collider2D>();
        coinCollider.isTrigger = true; // Coins must be triggers so the player passes through them.
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    // Gentle up-and-down animation so coins are easy to spot.
    private void Update()
    {
        if (IsCollected) return;
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            Collect();
        }
    }

    /// <summary>
    /// Collects the coin. Returns false if it was already collected, which is what
    /// prevents the same coin from being counted twice.
    /// </summary>
    public bool Collect()
    {
        if (IsCollected)
        {
            return false;
        }

        IsCollected = true;
        coinCollider.enabled = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCoin(scoreValue);
        }

        Destroy(gameObject);
        return true;
    }
}

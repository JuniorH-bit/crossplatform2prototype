using UnityEngine;

/// <summary>
/// Handles player movement (A/D or Left/Right arrows) and jumping (Space).
/// Uses Rigidbody2D for physics and a small box check under the feet so the
/// player can only jump while standing on something solid.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpVelocity = 13f;
    [SerializeField] private float gravityScale = 3f;

    [Header("Input")]
    [Tooltip("Tests switch this off and drive the player through SetHorizontalInput / TryJump.")]
    [SerializeField] private bool useKeyboardInput = true;

    // How far below the feet we look for ground.
    private const float GroundCheckDistance = 0.08f;

    private Rigidbody2D body;
    private BoxCollider2D box;

    public float MoveSpeed => moveSpeed;
    public float JumpVelocity => jumpVelocity;
    public float HorizontalInput { get; private set; }

    public bool UseKeyboardInput
    {
        get => useKeyboardInput;
        set => useKeyboardInput = value;
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();

        // Configure the physics body in code so it is identical in every scene and test.
        body.gravityScale = gravityScale;
        body.freezeRotation = true;                                  // Player must not tip over.
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;   // Smooth movement.
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;            // Keep trigger events reliable.

        // Zero friction so the player does not stick to walls or platform edges.
        PhysicsMaterial2D slippery = new PhysicsMaterial2D("PlayerNoFriction")
        {
            friction = 0f,
            bounciness = 0f
        };
        box.sharedMaterial = slippery;
    }

    private void Update()
    {
        if (!useKeyboardInput)
        {
            return;
        }

        // Ignore input once the game is won or lost.
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            HorizontalInput = 0f;
            return;
        }

        float input = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input += 1f;
        HorizontalInput = input;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryJump();
        }

        // Releasing Space early cuts the jump short, giving a variable jump height.
        if (Input.GetKeyUp(KeyCode.Space) && body.linearVelocity.y > 0f)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * 0.5f);
        }
    }

    private void FixedUpdate()
    {
        // Horizontal speed comes from input; vertical speed is left to gravity/jumping.
        body.linearVelocity = new Vector2(HorizontalInput * moveSpeed, body.linearVelocity.y);
    }

    /// <summary>Sets left/right input (-1 to 1). Used by tests; keyboard code uses it too.</summary>
    public void SetHorizontalInput(float value)
    {
        HorizontalInput = Mathf.Clamp(value, -1f, 1f);
    }

    /// <summary>Jumps if grounded. Returns true if a jump happened.</summary>
    public bool TryJump()
    {
        // Already moving upwards means a jump is in progress.
        if (body.linearVelocity.y > 0.5f)
        {
            return false;
        }

        if (!IsGrounded())
        {
            return false;
        }

        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpVelocity);
        return true;
    }

    /// <summary>True when a solid (non-trigger) collider is directly under the feet.</summary>
    public bool IsGrounded()
    {
        Bounds b = box.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - GroundCheckDistance * 0.5f);
        Vector2 size = new Vector2(b.size.x * 0.9f, GroundCheckDistance);

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit == box || hit.isTrigger)
            {
                continue; // Ignore ourselves and triggers (coins, spikes, exit).
            }

            return true;
        }

        return false;
    }
}

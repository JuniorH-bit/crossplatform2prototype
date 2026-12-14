using UnityEngine;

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

        body.gravityScale = gravityScale;
        body.freezeRotation = true;                              
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;  
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;           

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

        if (Input.GetKeyUp(KeyCode.Space) && body.linearVelocity.y > 0f)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * 0.5f);
        }
    }

    private void FixedUpdate()
    {
        body.linearVelocity = new Vector2(HorizontalInput * moveSpeed, body.linearVelocity.y);
    }

    public void SetHorizontalInput(float value)
    {
        HorizontalInput = Mathf.Clamp(value, -1f, 1f);
    }

    public bool TryJump()
    {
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
                continue; 
            }

            return true;
        }

        return false;
    }
}

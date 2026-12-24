using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PatrolController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;

    [Header("Sensors")]
    [SerializeField] private Vector2 edgeCheckOffset = new Vector2(0.45f, 0.1f);
    [SerializeField] private float edgeCheckDistance = 0.3f;
    [SerializeField] private Vector2 wallCheckOffset = new Vector2(0.45f, 0.45f);
    [SerializeField] private float wallCheckDistance = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private int direction = 1;

    private Vector2 EdgeOrigin => (Vector2)transform.position
        + new Vector2(edgeCheckOffset.x * direction, edgeCheckOffset.y);
    private Vector2 WallOrigin => (Vector2)transform.position
        + new Vector2(wallCheckOffset.x * direction, wallCheckOffset.y);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.flipX = direction > 0;   // the frames face left; it starts walking right
    }

    void FixedUpdate()
    {
        bool groundAhead = Physics2D.Raycast(
            EdgeOrigin, Vector2.down, edgeCheckDistance, groundLayer).collider != null;
        bool wallAhead = Physics2D.Raycast(
            WallOrigin, Vector2.right * direction, wallCheckDistance, groundLayer).collider != null;

        if (!groundAhead || wallAhead)
        {
            Flip();
        }

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private void Flip()
    {
        direction *= -1;
        spriteRenderer.flipX = direction > 0;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // Feet above our middle: the player came down on top of us.
        if (collision.transform.position.y > transform.position.y + 0.5f)
        {
            Rigidbody2D playerBody = collision.rigidbody;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(100);
            AudioManager.Instance.PlaySfx(stompClip);
            Destroy(gameObject);
        }
        else
        {
            //GameManager.Instance.PlayerDied();
            GameManager.Instance.TakeDamage();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(EdgeOrigin, EdgeOrigin + Vector2.down * edgeCheckDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(WallOrigin, WallOrigin + Vector2.right * direction * wallCheckDistance);
    }
}

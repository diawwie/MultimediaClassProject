using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HopperController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float hopVelocity = 11f;
    [SerializeField] private float hopInterval = 1.2f;

    [Header("Ground check")]
    [SerializeField] private float groundCheckDistance = 0.58f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stomp")]
    [SerializeField] private int stompPoints = 200;
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private float hopTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hopTimer = hopInterval;   // hop soon after the level starts
    }

    void FixedUpdate()
    {
        bool grounded = Physics2D.Raycast(
            transform.position, Vector2.down, groundCheckDistance, groundLayer).collider != null;

        if (grounded)
        {
            hopTimer -= Time.fixedDeltaTime;
            if (hopTimer <= 0f)
            {
                rb.linearVelocity = new Vector2(0f, hopVelocity);
                hopTimer = hopInterval;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // The player's feet are above our middle: they landed on top of us.
        if (collision.transform.position.y > transform.position.y + 0.15f)
        {
            Rigidbody2D playerBody = collision.rigidbody;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(stompPoints);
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}

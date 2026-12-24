
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private GrapplingHook grapplingHook;
    private Animator animator;

    private bool isGrounded;
    private float horizontal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        grapplingHook = GetComponent<GrapplingHook>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (grapplingHook != null && grapplingHook.IsHooked)
            return;

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                0.2f,
                groundLayer
            );
        }

        // Запуск анимации прыжка
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            if (animator != null)
                animator.SetTrigger("Jump");

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }
    }

    void FixedUpdate()
    {
        if (grapplingHook != null && grapplingHook.IsHooked)
            return;

        rb.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rb.linearVelocity.y
        );
    }
}

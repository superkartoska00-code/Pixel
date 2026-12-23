
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private GrapplingHook grapplingHook;

    private bool isGrounded;
    private float horizontal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        grapplingHook = GetComponent<GrapplingHook>();
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        // Пока используем крюк, не прыгаем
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

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }
    }

    void FixedUpdate()
    {
        // Не мешаем крюку притягивать игрока
        if (grapplingHook != null && grapplingHook.IsHooked)
            return;

        rb.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rb.linearVelocity.y
        );
    }
}

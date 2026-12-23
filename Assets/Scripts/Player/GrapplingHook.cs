
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GrapplingHook : MonoBehaviour
{
    public float hookDistance = 8f;
    public float pullSpeed = 12f;
    public float jumpForce = 10f;

    public LayerMask hookLayer;
    public Camera playerCamera;

    private Rigidbody2D rb;
    private LineRenderer line;

    private bool isHooked;
    private Vector2 hookPoint;

    private float originalGravity;

    public bool IsHooked => isHooked;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;

        if (playerCamera == null)
            playerCamera = Camera.main;

        line = gameObject.AddComponent<LineRenderer>();

        line.material = new Material(
            Shader.Find("Sprites/Default")
        );

        line.startWidth = 0.06f;
        line.endWidth = 0.04f;
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.sortingOrder = 20;
        line.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isHooked)
                ReleaseHook();
            else
                TryHook();
        }

        // Прыжок автоматически отпускает крюк
        if (isHooked && Input.GetKeyDown(KeyCode.Space))
        {
            ReleaseHook();

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }

        if (isHooked)
        {
            line.SetPosition(0, transform.position);
            line.SetPosition(1, hookPoint);
        }
    }

    void FixedUpdate()
    {
        if (!isHooked)
            return;

        Vector2 direction = hookPoint - rb.position;

        // Игрок достиг точки притяжения
        if (direction.magnitude < 0.8f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Подтягиваем игрока
        rb.linearVelocity = direction.normalized * pullSpeed;
    }

    void TryHook()
    {
        if (playerCamera == null)
            return;

        Vector3 mousePosition =
            playerCamera.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction =
            ((Vector2)mousePosition - rb.position).normalized;

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            rb.position,
            direction,
            hookDistance,
            hookLayer
        );

        RaycastHit2D closestHit = default;
        float closestDistance = hookDistance;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            if (hit.collider.transform.IsChildOf(transform))
                continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestHit = hit;
            }
        }

        if (closestHit.collider == null)
            return;

        // Фиксируем точку зацепления
        hookPoint = closestHit.point;

        isHooked = true;

        rb.gravityScale = 0f;
        line.enabled = true;

        Debug.Log("Крюк закреплён!");
    }

    public void ReleaseHook()
    {
        if (!isHooked)
            return;

        isHooked = false;

        rb.gravityScale = originalGravity;

        line.enabled = false;
    }
}

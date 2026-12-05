using UnityEngine;

[RequireComponent (typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 14f;

    [Header("Проверка Земли")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLauer;

    private Rigidbody2D rb;
    private Animator animator;
    [SerializeField] private float baseWalkSpeed = 7f;
    private float moveInput;
    private bool isGrounded;
    private bool facingRight = false;

    private const float coyoteTime = 0.1f;
    private const float jumpBufferTime = 0.1f;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        rb = GetComponent<Rigidbody2D>();

        if (groundCheck == null)
            Debug.LogError("PlayerController: не назначен GroundCheck!", this);
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (animator != null)
            animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetFloat("WalkMultiplier", moveSpeed / baseWalkSpeed);

        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLauer);

        coyoteCounter = isGrounded ? coyoteTime : coyoteCounter - Time.deltaTime;

        if (Input.GetButtonDown("Jump"))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);

        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocityY);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}

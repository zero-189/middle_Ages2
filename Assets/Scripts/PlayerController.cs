using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private int extraJumps = 1;               // сколько прыжков в воздухе (1 = двойной прыжок)
    [SerializeField] private float extraJumpMultiplier = 0.9f; // сила воздушного прыжка относительно обычного

    [Header("Проверка земли")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private PlayerAttack attack;
    private float moveInput;
    private bool isGrounded;
    private bool facingRight = true;

    private const float coyoteTime = 0.1f;
    private const float jumpBufferTime = 0.1f;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private int extraJumpsLeft;

    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        attack = GetComponent<PlayerAttack>();

        if (groundCheck == null)
            Debug.LogError("PlayerController: не назначен GroundCheck!", this);
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        isGrounded = groundCheck != null &&
            Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        coyoteCounter = isGrounded ? coyoteTime : coyoteCounter - Time.deltaTime;

        // На земле воздушные прыжки восстанавливаются
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
            extraJumpsLeft = extraJumps;

        if (Input.GetButtonDown("Jump"))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f)
        {
            if (coyoteCounter > 0f)
            {
                // Обычный прыжок с земли
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }
            else if (extraJumpsLeft > 0)
            {
                // Прыжок в воздухе
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * extraJumpMultiplier);
                extraJumpsLeft--;
                jumpBufferCounter = 0f;
            }
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);

        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();

        if (animator != null)
        {
            animator.SetBool("IsRunning", Mathf.Abs(moveInput) > 0.1f);
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetFloat("VelocityY", rb.linearVelocity.y);
        }
    }

    private void FixedUpdate()
    {
        float multiplier = attack != null ? attack.SpeedMultiplier : 1f;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed * multiplier, rb.linearVelocity.y);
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
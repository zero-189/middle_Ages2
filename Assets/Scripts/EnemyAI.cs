using UnityEngine;

public enum AIBehaviour
{
    Patrol,          // ходит туда-сюда, не преследует
    PatrolAndChase,  // патрулирует, заметил игрока — гонится
    Guard            // стоит на посту, заметил — гонится, потерял — возвращается
}

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [Header("Поведение")]
    [SerializeField] private AIBehaviour behaviour = AIBehaviour.PatrolAndChase;
    [SerializeField] private bool flying = false;
    [Tooltip("Используется, только если на враге нет EnemyMeleeAttack")]
    [SerializeField] private bool spriteFacesRight = true;

    [Header("Скорость")]
    [SerializeField] private float patrolSpeed = 1.5f;
    [SerializeField] private float chaseSpeed = 3f;

    [Header("Патруль")]
    [SerializeField] private float patrolDistance = 3f;   // в каждую сторону от стартовой точки
    [SerializeField] private float waitAtEnd = 0.5f;

    [Header("Обнаружение")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float loseRange = 8f;
    [SerializeField] private float maxVerticalDistance = 2f;  // для наземных врагов

    [Header("Препятствия (для наземных)")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float ledgeCheckOffset = 0.6f;
    [SerializeField] private float ledgeCheckDepth = 1.5f;
    [SerializeField] private float wallCheckDistance = 0.6f;

    [Header("Реакция на урон")]
    [SerializeField] private float hurtStun = 0.3f;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private Rigidbody2D rb;
    private Health health;
    private Animator animator;
    private SpriteRenderer sprite;
    private EnemyMeleeAttack attack;
    private Transform player;
    private Health playerHealth;

    private Vector2 homePos;
    private int patrolDir = 1;
    private float waitUntil;
    private float stunUntil;
    private bool chasing;
    private bool hasIsMoving;

    public bool IsFlying => flying;

    private bool FacesRight => attack != null ? attack.SpriteFacesRight : spriteFacesRight;
    private bool PlayerAlive => player != null && playerHealth != null && playerHealth.Current > 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        attack = GetComponent<EnemyMeleeAttack>();

        homePos = transform.position;
        hasIsMoving = HasBoolParam("IsMoving");

        if (flying)
            rb.gravityScale = 0f;

        health.OnHealthChanged += OnHealthChanged;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<Health>();
        }
    }

    private void OnDestroy()
    {
        if (health != null)
            health.OnHealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(int current, int max)
    {
        if (current <= 0) return;

        // Короткое оглушение: не перебиваем скорость, чтобы сработало отбрасывание
        stunUntil = Time.time + hurtStun;

        // Если ударили со спины — начинает преследовать
        if (behaviour != AIBehaviour.Patrol && PlayerAlive)
            chasing = true;
    }

    private void FixedUpdate()
    {
        if (health.Current <= 0) return;
        if (Time.time < stunUntil) return;

        UpdateChaseState();

        // Во время удара враг стоит и не поворачивается
        if (attack != null && attack.IsAttacking)
        {
            Move(Vector2.zero);
            return;
        }

        Vector2 velocity = chasing ? ChaseVelocity() : IdleVelocity();
        Move(velocity);
    }

    private void UpdateChaseState()
    {
        if (behaviour == AIBehaviour.Patrol || !PlayerAlive)
        {
            chasing = false;
            return;
        }

        Vector2 diff = player.position - transform.position;
        float dist = diff.magnitude;
        float dy = Mathf.Abs(diff.y);

        if (!chasing)
        {
            if (dist <= detectionRange && (flying || dy <= maxVerticalDistance))
                chasing = true;
        }
        else
        {
            if (dist > loseRange || (!flying && dy > maxVerticalDistance * 2f))
                chasing = false;
        }
    }

    private Vector2 ChaseVelocity()
    {
        Vector2 diff = player.position - transform.position;
        Face(diff.x);

        float stopDistance = attack != null ? attack.AttackRange * 0.8f : 0.8f;
        float gap = flying ? diff.magnitude : Mathf.Abs(diff.x);
        if (gap <= stopDistance) return Vector2.zero;

        if (!flying && Blocked(diff.x > 0f ? 1 : -1)) return Vector2.zero;

        Vector2 dir = flying ? diff.normalized : new Vector2(Mathf.Sign(diff.x), 0f);
        return dir * chaseSpeed;
    }

    private Vector2 IdleVelocity()
    {
        if (behaviour == AIBehaviour.Guard)
            return MoveToward(homePos, patrolSpeed);

        // Патруль
        if (Time.time < waitUntil) return Vector2.zero;

        float x = transform.position.x;
        bool atRightEnd = patrolDir > 0 && x >= homePos.x + patrolDistance;
        bool atLeftEnd = patrolDir < 0 && x <= homePos.x - patrolDistance;

        if (atRightEnd || atLeftEnd || Blocked(patrolDir))
        {
            patrolDir = -patrolDir;
            waitUntil = Time.time + waitAtEnd;
            return Vector2.zero;
        }

        Face(patrolDir);
        Vector2 vel = new Vector2(patrolDir * patrolSpeed, 0f);

        // Летающий возвращается на свою высоту
        if (flying)
            vel.y = Mathf.Clamp((homePos.y - transform.position.y) * 2f, -patrolSpeed, patrolSpeed);

        return vel;
    }

    private Vector2 MoveToward(Vector2 target, float speed)
    {
        Vector2 diff = target - (Vector2)transform.position;
        if (!flying) diff.y = 0f;
        if (diff.magnitude < 0.1f) return Vector2.zero;

        Face(diff.x);
        if (!flying && Blocked(diff.x > 0f ? 1 : -1)) return Vector2.zero;

        return diff.normalized * speed;
    }

    private bool Blocked(int dir)
    {
        if (flying || groundLayer.value == 0) return false;

        Vector2 pos = transform.position;

        // Стена впереди
        if (Physics2D.Raycast(pos, Vector2.right * dir, wallCheckDistance, groundLayer))
            return true;

        // Обрыв впереди
        Vector2 ledgeOrigin = pos + new Vector2(dir * ledgeCheckOffset, 0f);
        return !Physics2D.Raycast(ledgeOrigin, Vector2.down, ledgeCheckDepth, groundLayer);
    }

    private void Move(Vector2 velocity)
    {
        rb.linearVelocity = flying ? velocity : new Vector2(velocity.x, rb.linearVelocity.y);

        if (animator != null && hasIsMoving)
            animator.SetBool(IsMovingHash, velocity.sqrMagnitude > 0.01f);
    }

    private void Face(float dx)
    {
        if (sprite == null || Mathf.Abs(dx) < 0.05f) return;
        if (attack != null && attack.IsAttacking) return;   // во время удара сторону менять нельзя

        bool right = dx > 0f;
        sprite.flipX = FacesRight ? !right : right;
    }

    private bool HasBoolParam(string paramName)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;

        foreach (AnimatorControllerParameter p in animator.parameters)
            if (p.name == paramName && p.type == AnimatorControllerParameterType.Bool)
                return true;

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 home = Application.isPlaying ? (Vector3)homePos : transform.position;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(home + Vector3.left * patrolDistance, home + Vector3.right * patrolDistance);

        Gizmos.color = new Color(1f, 0.6f, 0f);
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = new Color(1f, 0f, 0f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, loseRange);

        if (flying) return;

        Gizmos.color = Color.magenta;
        foreach (int dir in new[] { -1, 1 })
        {
            Vector3 pos = transform.position;
            Gizmos.DrawLine(pos, pos + Vector3.right * dir * wallCheckDistance);
            Vector3 ledge = pos + new Vector3(dir * ledgeCheckOffset, 0f, 0f);
            Gizmos.DrawLine(ledge, ledge + Vector3.down * ledgeCheckDepth);
        }
    }
}
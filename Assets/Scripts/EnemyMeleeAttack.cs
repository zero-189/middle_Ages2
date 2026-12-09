using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyMeleeAttack : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float cooldown = 1.2f;
    [SerializeField] private float hitDelay = 0.3f;        // через сколько после начала замаха наносится урон
    [SerializeField] private float attackRecovery = 0.3f;  // сколько ещё враг стоит, не поворачиваясь, после удара
    [SerializeField] private bool spriteFacesRight = true;

    private Transform player;
    private Health playerHealth;
    private Health ownHealth;
    private Animator animator;
    private SpriteRenderer sprite;
    private bool hasAI;
    private float nextAttackTime;
    private float attackLockUntil;
    private int attackFacing = 1;

    // Пока true — враг не меняет сторону и не двигается
    public bool IsAttacking => Time.time < attackLockUntil;
    public float AttackRange => attackRange;
    public bool SpriteFacesRight => spriteFacesRight;

    private void Start()
    {
        ownHealth = GetComponent<Health>();
        animator = GetComponent<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        hasAI = GetComponent<EnemyAI>() != null;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            Debug.LogError("EnemyMeleeAttack: не найден объект с тегом Player!", this);
            enabled = false;
            return;
        }

        player = playerObj.transform;
        playerHealth = playerObj.GetComponent<Health>();
    }

    private void Update()
    {
        if (player == null || playerHealth == null) return;
        if (ownHealth.Current <= 0 || playerHealth.Current <= 0) return;

        // Без EnemyAI враг сам смотрит на игрока, но не во время удара
        if (!hasAI && !IsAttacking)
            FacePlayer();

        if (IsAttacking) return;

        int facing = GetFacing();
        float dx = player.position.x - transform.position.x;
        bool playerInFront = dx * facing >= 0f;

        float distance = Vector2.Distance(transform.position, player.position);
        if (playerInFront && distance <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldown;
            attackFacing = facing;                                   // сторона фиксируется на время удара
            attackLockUntil = Time.time + hitDelay + attackRecovery;

            if (animator != null)
                animator.SetTrigger("Attack");

            Invoke(nameof(DealDamage), hitDelay);
        }
    }

    private int GetFacing()
    {
        if (sprite == null) return 1;
        bool facingRight = spriteFacesRight ? !sprite.flipX : sprite.flipX;
        return facingRight ? 1 : -1;
    }

    private void FacePlayer()
    {
        if (sprite == null) return;

        bool playerOnRight = player.position.x > transform.position.x;
        sprite.flipX = spriteFacesRight ? !playerOnRight : playerOnRight;
    }

    private void DealDamage()
    {
        if (player == null || playerHealth == null || ownHealth.Current <= 0) return;

        // Игрок оказался за спиной врага (оббежал) — удар уходит в пустоту
        float dx = player.position.x - transform.position.x;
        if (dx * attackFacing < 0f) return;

        // Игрок мог отойти за время замаха
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= attackRange * 1.2f)
            playerHealth.TakeDamage(damage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
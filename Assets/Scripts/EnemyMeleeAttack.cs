using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyMeleeAttack : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float cooldown = 1.2f;
    [SerializeField] private float hitDelay = 0.3f;
    [SerializeField] private bool spriteFacesRight = true;

    private Transform player;
    private Health playerHealth;
    private Health ownHealth;
    private Animator animator;
    private SpriteRenderer sprite;
    private float nextAttackTime;

    private void Start()
    {
        ownHealth = GetComponent<Health>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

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

        FacePlayer();

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldown;

            if (animator != null)
                animator.SetTrigger("Attack");

            Invoke(nameof(DealDamage), hitDelay);
        }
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

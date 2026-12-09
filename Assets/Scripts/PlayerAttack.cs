using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponData weapon;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;

    private Animator animator;
    private PlayerController controller;
    private float nextAttackTime;

    public WeaponData CurrentWeapon => weapon;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();

        if (weapon == null)
            Debug.LogError("PlayerAttack: не назначено оружие!", this);
        if (attackPoint == null)
            Debug.LogError("PlayerAttack: не назначен AttackPoint!", this);
    }

    private void Update()
    {
        if (weapon == null || attackPoint == null) return;

        bool grounded = controller == null || controller.IsGrounded;

        if (Input.GetButtonDown("Fire1") && grounded && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + weapon.attackCooldown;
            Attack();
        }
    }

    private void Attack()
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position, weapon.range * 0.5f, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(weapon.damage);

            Rigidbody2D enemyRb = hit.GetComponent<Rigidbody2D>();
            if (enemyRb != null)
            {
                float dir = Mathf.Sign(hit.transform.position.x - transform.position.x);
                enemyRb.AddForce(new Vector2(dir, 0.3f) * weapon.knockback, ForceMode2D.Impulse);
            }
        }
    }

    public void SetWeapon(WeaponData newWeapon)
    {
        if (newWeapon != null)
            weapon = newWeapon;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null || weapon == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weapon.range * 0.5f);
    }
}
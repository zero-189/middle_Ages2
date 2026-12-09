using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponData weapon;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;

    private Animator animator;
    private PlayerController controller;
    private float nextAttackTime;
    private float slowUntil;

    public WeaponData CurrentWeapon => weapon;

    // Итоговый множитель скорости: от оружия + замедление во время удара
    public float SpeedMultiplier
    {
        get
        {
            if (weapon == null) return 1f;
            float m = weapon.moveSpeedMultiplier;
            if (Time.time < slowUntil) m *= weapon.attackSlowMultiplier;
            return m;
        }
    }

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

        slowUntil = Time.time + weapon.attackSlowDuration;

        // Овальная зона удара: ширина = range, высота = attackHeight
        Collider2D[] hits = Physics2D.OverlapCapsuleAll(
            attackPoint.position,
            new Vector2(weapon.range, weapon.attackHeight),
            CapsuleDirection2D.Horizontal,
            0f,
            enemyLayer);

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

        Vector3 c = attackPoint.position;
        float r = weapon.attackHeight * 0.5f;
        float s = Mathf.Max(0f, (weapon.range - weapon.attackHeight) * 0.5f);

        const int seg = 16;
        Vector3 first = c + new Vector3(s, -r, 0);
        Vector3 prev = first;

        for (int i = 1; i <= seg; i++)
        {
            float a = Mathf.Lerp(-90f, 90f, i / (float)seg) * Mathf.Deg2Rad;
            Vector3 p = c + new Vector3(s + Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0);
            Gizmos.DrawLine(prev, p);
            prev = p;
        }

        for (int i = 0; i <= seg; i++)
        {
            float a = Mathf.Lerp(90f, 270f, i / (float)seg) * Mathf.Deg2Rad;
            Vector3 p = c + new Vector3(-s + Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0);
            Gizmos.DrawLine(prev, p);
            prev = p;
        }

        Gizmos.DrawLine(prev, first);
    }
}
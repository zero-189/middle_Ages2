using System;
using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponData weapon;
    [SerializeField] private Transform attackPoint; // начало удара: примерно у кра€ тела игрока
    [SerializeField] private LayerMask enemyLayer;

    private Animator animator;
    private PlayerController controller;
    private float nextAttackTime;
    private float slowUntil;

    public event Action<WeaponData> OnWeaponChanged;

    public void SetWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return;

        weapon = newWeapon;
        WeaponCollection.Unlock(weapon);
        OnWeaponChanged?.Invoke(weapon);
    }

    public WeaponData CurrentWeapon => weapon;

    // »тоговый множитель скорости: от оружи€ + замедление во врем€ удара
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
        if (weapon != null)
            WeaponCollection.Unlock(weapon);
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
        // «апоминаем оружие, чтобы смена оружи€ посреди удара ничего не сломала
        WeaponData usedWeapon = weapon;

        if (animator != null)
        {
            animator.SetFloat("AttackSpeed", usedWeapon.attackAnimSpeed);
            animator.CrossFadeInFixedTime(usedWeapon.attackAnimation.ToString(), 0.05f, 0, 0f);
        }

        slowUntil = Time.time + usedWeapon.attackSlowDuration;

        StartCoroutine(DealDamageAfterDelay(usedWeapon));
    }

    private IEnumerator DealDamageAfterDelay(WeaponData usedWeapon)
    {
        if (usedWeapon.hitDelay > 0f)
            yield return new WaitForSeconds(usedWeapon.hitDelay);

        if (!enabled) yield break; // игрок умер за врем€ замаха

        // ќвальна€ зона удара вперЄд от AttackPoint: длина = range, высота = attackHeight
        Collider2D[] hits = Physics2D.OverlapCapsuleAll(
            GetHitCenter(usedWeapon),
            new Vector2(usedWeapon.range, usedWeapon.attackHeight),
            CapsuleDirection2D.Horizontal,
            0f,
            enemyLayer);

        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(usedWeapon.damage);

            Rigidbody2D enemyRb = hit.GetComponent<Rigidbody2D>();
            if (enemyRb != null)
            {
                float dir = Mathf.Sign(hit.transform.position.x - transform.position.x);
                enemyRb.AddForce(new Vector2(dir, 0.3f) * usedWeapon.knockback, ForceMode2D.Impulse);
            }
        }
    }

    // ÷ентр зоны удара: сдвинут от AttackPoint вперЄд на половину дальности,
    // поэтому AttackPoint Ч это "начало" удара, а range Ч как далеко он достаЄт
    private Vector3 GetHitCenter(WeaponData w)
    {
        float facing = Mathf.Sign(transform.localScale.x);
        return attackPoint.position + Vector3.right * facing * (w.range * 0.5f);
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null || weapon == null) return;
        Gizmos.color = Color.red;

        Vector3 c = GetHitCenter(weapon);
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
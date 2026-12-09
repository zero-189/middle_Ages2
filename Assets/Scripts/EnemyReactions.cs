using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyReactions : MonoBehaviour
{
    [SerializeField] private float destroyDelay = 1.5f;

    private Health health;
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        health.OnHealthChanged += OnHealthChanged;
        health.OnDied += Die;
    }

    private void OnDestroy()
    {
        if (health == null) return;
        health.OnHealthChanged -= OnHealthChanged;
        health.OnDied -= Die;
    }

    private void OnHealthChanged(int current, int max)
    {
        if (current > 0 && animator != null)
            animator.SetTrigger("Hurt");
    }

    private void Die()
    {
        if (animator != null)
            animator.SetTrigger("Death");

        EnemyMeleeAttack attack = GetComponent<EnemyMeleeAttack>();
        if (attack != null) attack.enabled = false;

        // Труп не мешает и не падает сквозь пол
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}
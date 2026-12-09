using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyReactions : MonoBehaviour
{
    [SerializeField] private float destroyDelay = 1.5f;
    [SerializeField] private float flyingCorpseGravity = 2f;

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

        EnemyAI ai = GetComponent<EnemyAI>();
        bool flying = ai != null && ai.IsFlying;
        if (ai != null) ai.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;

            if (flying)
            {
                // Летающий труп падает на землю, но игроку не мешает
                rb.gravityScale = flyingCorpseGravity;
                IgnorePlayerCollision();
            }
            else
            {
                // Труп не мешает и не падает сквозь пол
                rb.bodyType = RigidbodyType2D.Static;
            }
        }

        if (!flying)
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }

        Destroy(gameObject, destroyDelay);
    }

    private void IgnorePlayerCollision()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return;

        Collider2D[] own = GetComponentsInChildren<Collider2D>();
        Collider2D[] others = playerObj.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D a in own)
            foreach (Collider2D b in others)
                Physics2D.IgnoreCollision(a, b, true);
    }
}
using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private float panelDelay = 1.5f;

    private Health health;
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        health.OnDied += Die;
        health.OnHealthChanged += OnHealthChanged;
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (health == null) return;
        health.OnDied -= Die;
        health.OnHealthChanged -= OnHealthChanged;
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

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;

        PlayerAttack attack = GetComponent<PlayerAttack>();
        if (attack != null) attack.enabled = false;

        if (rb != null)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        Invoke(nameof(ShowPanel), panelDelay);
    }

    private void ShowPanel()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
}
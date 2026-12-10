using UnityEngine;

// Повесь на объект в финальной комнате с Collider2D (Is Trigger = true)
[RequireComponent(typeof(Collider2D))]
public class FinishZone : MonoBehaviour
{
    private bool used;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        if (RunTimer.Instance != null)
            RunTimer.Instance.Finish();
    }
}
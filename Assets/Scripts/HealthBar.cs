using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health target;
    [SerializeField] private Image fill;

    private void Start()
    {
        if (target == null || fill == null)
        {
            Debug.LogError("HealthBar: не назначены Target или Fill!", this);
            return;
        }

        fill.fillAmount = (float)target.Current / target.Max;
        target.OnHealthChanged += UpdateBar;
    }

    private void OnDestroy()
    {
        if (target != null)
            target.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(int current, int max)
    {
        fill.fillAmount = (float)current / max;
    }
}
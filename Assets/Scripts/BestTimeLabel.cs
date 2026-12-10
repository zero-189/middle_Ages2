using TMPro;
using UnityEngine;

public class BestTimeLabel : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void Start()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        Refresh();
    }

    public void Refresh()
    {
        if (label == null) return;

        float best = RunTimer.BestTime;
        label.text = best > 0f ? "Record: " + RunTimer.Format(best) : "–екорд: Ч";
    }

    // ƒл€ кнопки Ђ—бросить рекордї
    public void ResetRecord()
    {
        RunTimer.ResetBest();
        Refresh();
    }
}

using TMPro;
using UnityEngine;

// Повесь на Canvas (или любой постоянный объект в сцене), панель назначь в инспекторе
public class ResultPanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text bestText;

    private void Start()
    {
        if (panel != null) panel.SetActive(false);

        if (RunTimer.Instance != null)
            RunTimer.Instance.OnFinished += Show;
    }

    private void OnDestroy()
    {
        if (RunTimer.Instance != null)
            RunTimer.Instance.OnFinished -= Show;
    }

    private void Show(float time, float previousBest, bool isNewRecord)
    {
        Time.timeScale = 0f;

        panel.SetActive(true);

        timeText.text = "Время: " + RunTimer.Format(time);

        if (previousBest > 0f)
            bestText.text = "Рекорд: " + RunTimer.Format(isNewRecord ? time : previousBest);
        else
            bestText.text = "Рекорд: " + RunTimer.Format(time);
    }
}
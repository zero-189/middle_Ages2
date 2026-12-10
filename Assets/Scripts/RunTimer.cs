using System;
using TMPro;
using UnityEngine;

public class RunTimer : MonoBehaviour
{
    private const string BestTimeKey = "BestRunTime";

    [SerializeField] private TMP_Text timerText; // необязательно: текст таймера в HUD

    public static RunTimer Instance { get; private set; }

    public float Elapsed { get; private set; }
    public bool IsRunning { get; private set; }

    // время забега, прошлый рекорд (0 если его не было), новый ли рекорд
    public event Action<float, float, bool> OnFinished;

    public static float BestTime
    {
        get
        {
            float v = PlayerPrefs.GetFloat(BestTimeKey, 0f);
            // Защита от мусора в сохранении
            return (float.IsNaN(v) || float.IsInfinity(v) || v < 0f) ? 0f : v;
        }
    }

    public static void ResetBest()
    {
        PlayerPrefs.DeleteKey(BestTimeKey);
        PlayerPrefs.Save();
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (!IsRunning) return;

        Elapsed += Time.deltaTime;
        if (timerText != null)
            timerText.text = Format(Elapsed);
    }

    public void StartTimer()
    {
        Elapsed = 0f;
        IsRunning = true;
    }

    public void Finish()
    {
        if (!IsRunning) return;
        IsRunning = false;

        float previousBest = BestTime;
        bool isNewRecord = previousBest <= 0f || Elapsed < previousBest;

        if (isNewRecord)
        {
            PlayerPrefs.SetFloat(BestTimeKey, Elapsed);
            PlayerPrefs.Save();
        }

        if (timerText != null)
            timerText.text = Format(Elapsed);

        OnFinished?.Invoke(Elapsed, previousBest, isNewRecord);
    }

    public static string Format(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        float rest = seconds - minutes * 60f;
        return string.Format("{0:00}:{1:00.00}", minutes, rest);
    }
}
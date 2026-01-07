using UnityEngine;
using TMPro;

public class TimeScoreManager : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI bestTimeText;

    private float timer;
    private bool isRunning = true;

    private const string BEST_TIME_KEY = "BestTime";

    void Start()
    {
        timer = 0f;

        // Load Best Time
        if (PlayerPrefs.HasKey(BEST_TIME_KEY))
        {
            float bestTime = PlayerPrefs.GetFloat(BEST_TIME_KEY);
            bestTimeText.text = "Best Time : " + bestTime.ToString("F2") + " s";
        }
        else
        {
            bestTimeText.text = "Best Time : --";
        }
    }

    void Update()
    {
        if (!isRunning) return;

        timer += Time.deltaTime;
        timeText.text = "Time Taken : " + timer.ToString("F2") + " s";
    }

    // Call this when game ends
    public void StopTimerAndSave()
    {
        isRunning = false;

        if (!PlayerPrefs.HasKey(BEST_TIME_KEY) || timer < PlayerPrefs.GetFloat(BEST_TIME_KEY))
        {
            PlayerPrefs.SetFloat(BEST_TIME_KEY, timer);
            PlayerPrefs.Save();

            bestTimeText.text = "Best Time : " + timer.ToString("F2") + " s";
        }
    }
}

using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public GameSettings settings;
    public GameEvent onTimerUpdated;
    public GameEvent onGameWin;

    private float timeRemaining;
    private bool isGameActive = false;

    private void Start()
    {
        timeRemaining = settings.gameDuration;
        isGameActive = true;
    }

    private void Update()
    {
        if (isGameActive)
        {
            timeRemaining -= Time.deltaTime;
            onTimerUpdated?.Raise();

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                isGameActive = false;
                onGameWin?.Raise();
            }
        }
    }

    public float GetTimeRemaining() => timeRemaining;
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }

    public GameEvent onScoreChanged;

    private void Start()
    {
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    public void AddScore(int amount)
    {
        CurrentScore += amount;
        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            PlayerPrefs.SetInt("HighScore", HighScore);
        }
        onScoreChanged?.Raise();
    }

    public void OnTrashCollected()
    {
        // Points are actually granted when deposited at collection points.
        // But for now, let's just have the boat deliver them.
    }
}
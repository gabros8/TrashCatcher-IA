using UnityEngine;
using TMPro;

public class GameEndUI : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI winScoreText;
    public TextMeshProUGUI loseScoreText;
    public ScoreManager scoreManager;

    public void ShowWin()
    {
        winPanel.SetActive(true);
        winScoreText.text = "Final Score: " + scoreManager.CurrentScore;
    }

    public void ShowLose()
    {
        losePanel.SetActive(true);
        loseScoreText.text = "Final Score: " + scoreManager.CurrentScore;
    }

    public void Restart() => GameManager.Instance.RestartGame();
    public void Quit() => Application.Quit();
}
using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public ScoreManager scoreManager;
    public TimerManager timerManager;
    public ContaminationManager contaminationManager;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI contaminationText;
    public TextMeshProUGUI cargoText;
    
    public BoatController boat;

    private void Update()
    {
        if (scoreText) scoreText.text = "Score: " + scoreManager.CurrentScore;
        if (timerText) timerText.text = timerManager.GetFormattedTime();
        if (contaminationText) contaminationText.text = "Contamination: " + contaminationManager.GetContaminationCount();
        // Placeholder for cargo UI
    }
}
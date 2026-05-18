using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool IsGameOver { get; private set; } = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void WinGame()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Debug.Log("Game Won!");
        // Logic for win screen
    }

    public void LoseGame()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Debug.Log("Game Over!");
        // Logic for lose screen
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        // Load menu scene
    }
}
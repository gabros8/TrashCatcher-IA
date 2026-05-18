using UnityEngine;

public class ContaminationManager : MonoBehaviour
{
    public GameSettings settings;
    public GameEvent onContaminationChanged;
    public GameEvent onGameOver;

    private int contaminationCount = 0;

    public void OnTrashSunk()
    {
        contaminationCount++;
        onContaminationChanged?.Raise();

        if (contaminationCount >= settings.maxContamination)
        {
            onGameOver?.Raise();
        }
    }

    public int GetContaminationCount() => contaminationCount;
}
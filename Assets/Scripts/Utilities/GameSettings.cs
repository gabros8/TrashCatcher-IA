using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Game/Settings")]
public class GameSettings : ScriptableObject
{
    [Header("Boat Settings")]
    public float boatSpeed = 5f;
    public int maxCargo = 4;

    [Header("Game Rules")]
    public float gameDuration = 180f;
    public int maxContamination = 5;

    [Header("Spawning")]
    public float initialSpawnInterval = 2f;
    public float spawnIntervalDecrease = 0.1f;
    public float minSpawnInterval = 0.5f;
    public float difficultyIncreaseInterval = 30f;
}
using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public GameSettings settings;
    public List<TrashData> trashTypes;
    [SerializeField] private float screenPadding = 1f;

    private float currentSpawnInterval;
    private float nextSpawnTime;
    private float nextDifficultyIncreaseTime;
    private float spawnerSpeed = 2f;
    private int moveDirection = 1;
    private float leftBound;
    private float rightBound;

    private void Start()
    {
        currentSpawnInterval = settings.initialSpawnInterval;
        nextSpawnTime = Time.time + currentSpawnInterval;
        nextDifficultyIncreaseTime = Time.time + settings.difficultyIncreaseInterval;

        float camHeight = Camera.main.orthographicSize;
        float camWidth = camHeight * Camera.main.aspect;
        leftBound = -camWidth + screenPadding;
        rightBound = camWidth - screenPadding;
    }

    private void Update()
    {
        MoveSpawner();
        
        if (Time.time >= nextSpawnTime)
        {
            SpawnTrash();
            nextSpawnTime = Time.time + currentSpawnInterval;
        }

        if (Time.time >= nextDifficultyIncreaseTime)
        {
            IncreaseDifficulty();
            nextDifficultyIncreaseTime = Time.time + settings.difficultyIncreaseInterval;
        }
    }

    private void MoveSpawner()
    {
        transform.Translate(Vector3.right * moveDirection * spawnerSpeed * Time.deltaTime);

        if (transform.position.x <= leftBound || transform.position.x >= rightBound)
        {
            moveDirection *= -1;
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, leftBound, rightBound), transform.position.y, transform.position.z);
        }

        if (Random.value < 0.01f) // Randomly change direction
        {
            moveDirection *= -1;
        }
    }

    private void SpawnTrash()
    {
        TrashData randomTrash = trashTypes[Random.Range(0, trashTypes.Count)];
        GameObject trashObj = ObjectPooler.Instance.SpawnFromPool("Trash", transform.position, Quaternion.identity);
        if (trashObj != null)
        {
            trashObj.GetComponent<TrashController>().Initialize(randomTrash);
        }
    }

    private void IncreaseDifficulty()
    {
        currentSpawnInterval = Mathf.Max(settings.minSpawnInterval, currentSpawnInterval - settings.spawnIntervalDecrease);
        spawnerSpeed += 0.5f;
    }
}
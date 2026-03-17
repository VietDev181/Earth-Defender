using UnityEngine;
using System.Collections;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameController gameController;
    [SerializeField] private Transform earthTransform;
    [SerializeField] private GameObject asteroidPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 18f;
    [SerializeField] private float baseAsteroidSpeed = 4f;
    [SerializeField] private float maxAsteroidSpeed = 12f;
    [SerializeField] private int baseScorePerAsteroid = 10;

    private Coroutine spawnCoroutine;
    private bool isRunning = false;

    private void Start()
    {
        StartSpawning();
    }

    public void StartSpawning()
    {
        isRunning = true;

        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);

        spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        isRunning = false;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (isRunning)
        {
            float interval = gameController.GetSpawnInterval();
            yield return new WaitForSeconds(interval);

            if (isRunning)
                SpawnAsteroid();
        }
    }

    private void SpawnAsteroid()
    {
        // 🎲 Random scale
        float scale = Random.Range(1f, 5f);
        
        float safeRadius = spawnRadius + scale;

        Vector3 spawnPos = earthTransform.position + Random.onUnitSphere * safeRadius;

        if (AsteroidPool.Instance == null)
        {
            Debug.LogError("AsteroidPool chưa tồn tại!");
            return;
        }

        GameObject obj = AsteroidPool.Instance.SpawnFromPool(
            "Asteroid",
            spawnPos,
            Random.rotation
        );

        if (obj == null) return;

        Asteroid asteroid = obj.GetComponent<Asteroid>();

        if (asteroid == null)
        {
            Debug.LogError("Prefab thiếu Asteroid component!");
            return;
        }

        obj.transform.localScale = Vector3.one * scale;
        obj.transform.position = spawnPos;

        // 🎯 Difficulty scaling
        float t = 1f - Mathf.Clamp01((gameController.GetSpawnInterval() - 0.5f) / 1.5f);
        float baseSpeed = Mathf.Lerp(baseAsteroidSpeed, maxAsteroidSpeed, t);

        float speed = baseSpeed;
        int score = Mathf.RoundToInt(baseScorePerAsteroid * scale);

        asteroid.Initialize(earthTransform, gameController, speed, score);
    }
}
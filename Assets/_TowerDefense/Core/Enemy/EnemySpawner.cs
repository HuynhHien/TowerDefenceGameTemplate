using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Spawns enemy waves from configurable spawn points.
/// Each wave defines which prefab to spawn, how many, and at what interval.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class Wave
    {
        public GameObject EnemyPrefab;
        public int EnemyCount = 5;
        public float SpawnInterval = 1f;
    }

    [Header("Waves")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 5f;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    // ── Events ───────────────────────────────────────────────────────────────
    public event Action<int> OnWaveStarted;       // wave index
    public event Action      OnAllWavesComplete;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    private void Start() => StartCoroutine(SpawnRoutine());

    // ── Wave loop ────────────────────────────────────────────────────────────
    private IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            OnWaveStarted?.Invoke(i);
            yield return StartCoroutine(SpawnWave(waves[i]));
            yield return new WaitForSeconds(timeBetweenWaves);
        }
        OnAllWavesComplete?.Invoke();
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        for (int i = 0; i < wave.EnemyCount; i++)
        {
            SpawnEnemy(wave.EnemyPrefab);
            yield return new WaitForSeconds(wave.SpawnInterval);
        }
    }

    private void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || spawnPoints == null || spawnPoints.Length == 0) return;
        Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        Instantiate(prefab, point.position, point.rotation);
    }
}

